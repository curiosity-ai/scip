using System.Collections.Concurrent;
using ScipSharp.Lean.Runtime.Compacted;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// Reads imported modules ahead of <c>importModules</c>, on the other cores. Lean reads a module's five parts
/// (<c>.olean</c>, <c>.olean.server</c>, <c>.olean.private</c>, <c>.ir.sig</c>, <c>.ir</c>) one module after another; the
/// first <c>.olean</c> read names the imports, so workers can walk the import graph and materialize whole modules into the
/// read cache while Lean is busy with earlier ones. A module is read entirely by one worker or entirely by Lean's thread
/// (which waits for a worker that has started it), so each module's objects are built once, with the same dependencies
/// Lean would give. <c>SCIP_LEAN_PREFETCH=0</c> turns it off.
/// </summary>
public static class ImportPrefetch
{
    /// <summary>Where modules are looked for (the session's search path, then the toolchain's <c>lib/lean</c>).</summary>
    public static string[] Roots { get; set; } = [];

    private static readonly bool s_enabled = Environment.GetEnvironmentVariable("SCIP_LEAN_PREFETCH") != "0";

    private static readonly int s_maxWorkers = Math.Max(1, Environment.ProcessorCount - 1);

    private sealed class Module
    {
        public int Owner; // 0 nobody yet, 1 a worker, 2 Lean's thread
        public int Discovered;
        public readonly TaskCompletionSource Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private static readonly ConcurrentDictionary<string, Module> s_modules = new(StringComparer.Ordinal);
    private static readonly ConcurrentQueue<string> s_queue = new();
    private static int s_workers;

    /// <summary>Modules read by workers, modules Lean's thread read itself, and reads that waited for a worker (diagnostics).</summary>
    public static int ByWorkers, ByLean, Waits;

    /// <summary>Forget what was prefetched (with <see cref="CompactedRegionPrims.ClearCache"/>).</summary>
    public static void Clear() => s_modules.Clear();

    /// <summary>The module a part's path belongs to (its path without the part's extension), or null.</summary>
    private static string? Key(string path)
    {
        foreach (string suffix in (string[])[".olean.server", ".olean.private", ".ir.sig", ".olean", ".ir"])
        {
            if (path.EndsWith(suffix, StringComparison.Ordinal))
            {
                return path[..^suffix.Length];
            }
        }
        return null;
    }

    /// <summary>Called by Lean's thread before it reads <paramref name="path"/>: waits for a worker reading that module, or claims it.</summary>
    internal static void BeforeRead(string path)
    {
        if (!s_enabled || Roots.Length == 0 || Key(path) is not { } key)
        {
            return;
        }
        Module m = s_modules.GetOrAdd(key, _ => new Module());
        int owner = Interlocked.CompareExchange(ref m.Owner, 2, 0);
        if (owner == 1)
        {
            if (!m.Done.Task.IsCompleted)
            {
                Interlocked.Increment(ref Waits);
            }
            m.Done.Task.Wait();
        }
        else if (owner == 0)
        {
            Interlocked.Increment(ref ByLean);
        }
        if (path.EndsWith(".olean", StringComparison.Ordinal))
        {
            Discover(key, m);
        }
    }

    /// <summary>
    /// Start reading <paramref name="module"/> (a module name such as <c>Init</c>) and its imports in the background, before
    /// anything imports it: a session does this for <c>Init</c>, which every file imports, while its initializers run.
    /// </summary>
    public static void Prefetch(string module)
    {
        if (!s_enabled || Resolve(Path.Combine(module.Split('.'))) is not { } path || Key(path) is not { } key)
        {
            return;
        }
        if (s_modules.TryAdd(key, new Module()))
        {
            s_queue.Enqueue(key);
            StartWorkers();
        }
    }

    /// <summary>Queue the imports of the module at <paramref name="key"/> (once).</summary>
    private static void Discover(string key, Module m, CompactedRegion? olean = null)
    {
        if (Interlocked.Exchange(ref m.Discovered, 1) != 0)
        {
            return;
        }
        try
        {
            CompactedRegion region = olean ?? new CompactedRegion([key + ".olean"]);
            try
            {
                foreach (string import in Imports(region))
                {
                    if (Resolve(import) is { } path && Key(path) is { } k && s_modules.TryAdd(k, new Module()))
                    {
                        s_queue.Enqueue(k);
                    }
                }
            }
            finally
            {
                if (olean is null)
                {
                    region.Dispose();
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or CompactedFormatException)
        {
            return; // Lean reports it when it gets there
        }
        StartWorkers();
    }

    private static void StartWorkers()
    {
        while (!s_queue.IsEmpty)
        {
            int n = Volatile.Read(ref s_workers);
            if (n >= s_maxWorkers)
            {
                break;
            }
            if (Interlocked.CompareExchange(ref s_workers, n + 1, n) == n)
            {
                new Thread(Work) { IsBackground = true, Name = "lean-import-prefetch" }.Start();
            }
        }
    }

    /// <summary>The module names a <c>ModuleData</c> root imports (field 0: <c>Array Import</c>, each with its name first), as relative paths.</summary>
    private static IEnumerable<string> Imports(CompactedRegion r)
    {
        ulong root = r.Root;
        if (CompactedRegion.IsScalar(root) || r.Tag(root) != 0 || r.NumObjs(root) != 5)
        {
            yield break;
        }
        ulong imports = r.Field(root, 0);
        if (CompactedRegion.IsScalar(imports) || r.Tag(imports) != CompactedRegion.TagArray)
        {
            yield break;
        }
        for (long i = 0; i < r.ArraySize(imports); i++)
        {
            ulong imp = r.ArrayElement(imports, i);
            if (!CompactedRegion.IsScalar(imp) && r.NumObjs(imp) >= 1 && RelativePath(r, r.Field(imp, 0)) is { } rel)
            {
                yield return rel;
            }
        }
    }

    private static string? RelativePath(CompactedRegion r, ulong name)
    {
        var parts = new List<string>();
        while (!CompactedRegion.IsScalar(name))
        {
            if (r.Tag(name) != 1)
            {
                return null; // a numeric component: not a module name
            }
            parts.Add(r.ReadString(r.Field(name, 1)));
            name = r.Field(name, 0);
        }
        parts.Reverse();
        return parts.Count == 0 ? null : Path.Combine([.. parts]);
    }

    private static string? Resolve(string relative)
    {
        foreach (string root in Roots)
        {
            string p = Path.Combine(root, relative + ".olean");
            if (File.Exists(p))
            {
                return p;
            }
        }
        return null;
    }

    private static void Work()
    {
        while (true)
        {
            while (s_queue.TryDequeue(out string? key))
            {
                Module m = s_modules.GetOrAdd(key, _ => new Module());
                if (Interlocked.CompareExchange(ref m.Owner, 1, 0) != 0)
                {
                    continue;
                }
                try
                {
                    ReadModule(key, m);
                    Interlocked.Increment(ref ByWorkers);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or CompactedFormatException)
                {
                    // Lean's thread reads it again and reports the error
                }
                finally
                {
                    m.Done.TrySetResult();
                }
            }
            Interlocked.Decrement(ref s_workers);
            // an item queued while this worker was leaving: stay if there is still room
            int n = Volatile.Read(ref s_workers);
            if (s_queue.IsEmpty || n >= s_maxWorkers || Interlocked.CompareExchange(ref s_workers, n + 1, n) != n)
            {
                return;
            }
        }
    }

    /// <summary>All parts of a module, each region given the earlier parts it may point into, as Lean reads them.</summary>
    private static void ReadModule(string key, Module m)
    {
        var olean = new List<CompactedRegion>();
        foreach (string suffix in (string[])[".olean", ".olean.server", ".olean.private"])
        {
            string path = key + suffix;
            if (!File.Exists(path))
            {
                break;
            }
            var region = new CompactedRegion(path, olean);
            if (suffix == ".olean")
            {
                Discover(key, m, region);
            }
            CompactedRegionPrims.Store(path, region, region.MaterializeModule(region.Root));
            olean.Add(region);
        }
        CompactedRegion? sig = null;
        foreach (string suffix in (string[])[".ir.sig", ".ir"])
        {
            string path = key + suffix;
            if (!File.Exists(path))
            {
                continue;
            }
            var region = new CompactedRegion(path, sig is null ? [] : [sig]);
            CompactedRegionPrims.Store(path, region, region.MaterializeModule(region.Root));
            sig ??= region;
        }
    }
}
