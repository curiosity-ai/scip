using System.Runtime.CompilerServices;
using ScipSharp.Lean.Runtime.Compacted;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>Lean.CompactedRegion.read</c>/<c>free</c>: how <c>importModules</c> loads <c>.olean</c> files. A read maps the file,
/// materializes its root as persistent runtime objects, and returns it with a <c>CompactedRegion</c> structure:
/// objects <c>[filePath, root]</c>, then the <c>USize</c> fields <c>size</c>, <c>baseAddr</c>, <c>bufferOffset</c>, then
/// the <c>Bool</c> <c>isMemoryMapped</c> (Lean/CompactedRegion.lean, laid out as Lean's compiler does).
/// </summary>
public static class CompactedRegionPrims
{
    /// <summary>The mapped region behind each <c>CompactedRegion</c> structure, keyed by its root object.</summary>
    private static readonly ConditionalWeakTable<LeanObject, CompactedRegion> s_regions = new();

    /// <summary>
    /// Regions already read, by path (and the file's size and time, so a rebuilt file is read again). Materialized objects
    /// are persistent and never updated in place, so every import of a module can share them, as processes share a
    /// mapped <c>.olean</c>: importing <c>Std</c> after <c>Init</c> reuses <c>Init</c>'s objects instead of a second copy.
    /// </summary>
    private static readonly Dictionary<string, (long Length, DateTime Time, CompactedRegion Region, Value Data)> s_byPath = new(StringComparer.Ordinal);

    /// <summary>Forget the regions read so far (their objects stay alive while referenced).</summary>
    public static void ClearCache()
    {
        lock (s_byPath)
        {
            s_byPath.Clear();
        }
        ImportPrefetch.Clear();
    }

    /// <summary>Time spent mapping and materializing files read (diagnostics).</summary>
    public static readonly System.Diagnostics.Stopwatch ReadTime = new();

    private static readonly bool s_traceReads = Environment.GetEnvironmentVariable("SCIP_TRACE_READS") is not null;

    /// <summary><c>CompactedRegion.read fname depRegions</c>: <c>IO (α × CompactedRegion)</c>.</summary>
    [LeanExtern("lean_compacted_region_read")]
    private static Value Read(ReadOnlySpan<Value> a)
    {
        string path = a[^3].As<StringObject>().ToString();
        if (s_traceReads)
        {
            Console.Error.WriteLine($"[read] {path} deps={a[^2].As<ArrayObject>().Size}");
        }
        ReadTime.Start();
        try
        {
            ImportPrefetch.BeforeRead(path);
        }
        finally
        {
            ReadTime.Stop();
        }
        var info = new FileInfo(path);
        (long Length, DateTime Time) stamp = info.Exists ? (info.Length, info.LastWriteTimeUtc) : (-1, default);
        lock (s_byPath)
        {
            if (s_byPath.TryGetValue(path, out var hit) && hit.Length == stamp.Length && hit.Time == stamp.Time)
            {
                return Result(a[^3], hit.Region, hit.Data);
            }
        }
        var deps = new List<CompactedRegion>();
        foreach (Value d in a[^2].As<ArrayObject>().Items)
        {
            Value root = d.As<CtorObject>().Objs[1];
            if (root.Obj is { } r && s_regions.TryGetValue(r, out CompactedRegion? dep))
            {
                deps.Add(dep);
            }
        }
        CompactedRegion read;
        try
        {
            read = new CompactedRegion(path, deps);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return IoPrims.IoError(e, path);
        }
        catch (CompactedFormatException e)
        {
            return IoPrims.UserError($"failed to read file '{path}', invalid header: {e.Message}");
        }
        ReadTime.Start();
        Value data;
        try
        {
            data = read.MaterializeModule(read.Root);
        }
        finally
        {
            ReadTime.Stop();
        }
        Store(path, read, data, stamp);
        return Result(a[^3], read, data);
    }

    /// <summary>Remember a region read from <paramref name="path"/> (by Lean's thread or by <see cref="ImportPrefetch"/>).</summary>
    internal static void Store(string path, CompactedRegion read, Value data, (long Length, DateTime Time)? stamp = null)
    {
        if (stamp is null)
        {
            var info = new FileInfo(path);
            stamp = info.Exists ? (info.Length, info.LastWriteTimeUtc) : (-1, default);
        }
        if (data.Obj is { } obj)
        {
            s_regions.AddOrUpdate(obj, read);
        }
        lock (s_byPath)
        {
            s_byPath[path] = (stamp.Value.Length, stamp.Value.Time, read, data);
        }
    }

    private static Value Result(Value fname, CompactedRegion read, Value data)
    {
        var scalars = new byte[32];
        BitConverter.TryWriteBytes(scalars.AsSpan(0), (ulong)read.Length);
        BitConverter.TryWriteBytes(scalars.AsSpan(8), read.BaseAddress);
        BitConverter.TryWriteBytes(scalars.AsSpan(16), read.Root - read.BaseAddress);
        scalars[24] = 1;
        Rc.Inc(fname);
        var region = Value.Of(new CtorObject(0, [fname, data], scalars));
        return IoPrims.Ok(Value.Of(new CtorObject(0, [data, region])));
    }

    /// <summary>Freeing leaves the objects to the GC: materialized objects never point back into the mapping.</summary>
    [LeanExtern("lean_compacted_region_free")]
    private static Value Free(ReadOnlySpan<Value> a) => IoPrims.Ok(Value.Unit);
}
