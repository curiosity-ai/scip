using System.Text.RegularExpressions;
using System.Diagnostics;
using ScipSharp.Lean.Kernel;
using Environment = ScipSharp.Lean.Kernel.Environment;

namespace ScipSharp.Lean.Kernel.Olean;

public sealed record OleanCheckFailure(Name Module, Name Name, string Kind, string Message, TimeSpan Elapsed, string? RaisedAt = null);

public sealed record OleanCheckProgress(Name Module, int ModuleIndex, int ModuleCount, int Done, int Total, Name Current, int Failed, TimeSpan Elapsed);

public sealed class OleanCheckOptions
{
    /// <summary>Also check every module the targets import, transitively. Otherwise imports are trusted and decoded on demand.</summary>
    public bool CheckImports { get; init; }
    public bool ContinueOnError { get; init; } = true;
    public bool CompareInductive { get; init; } = true;
    public TimeSpan SlowThreshold { get; init; } = TimeSpan.FromSeconds(1);
    public int Jobs { get; init; } = System.Environment.ProcessorCount;
    public int WorkerStackMb { get; init; } = 512;
    /// <summary>Drop decoded imported constants after each module, bounding memory at the cost of re-decoding.</summary>
    public bool EvictBetweenModules { get; init; } = true;
    public Action<OleanCheckProgress>? Progress { get; init; }
    /// <summary>Called with each unit's name just before it is checked (for locating a declaration that hangs or crashes).</summary>
    public Action<Name>? BeforeUnit { get; init; }
    /// <summary>Check only these constants (their units); everything else in the module is installed unchecked.</summary>
    public HashSet<Name>? Only { get; init; }

    /// <summary>How the kernel checks (limits, caching, divergences from Lean); see <see cref="KernelOptions"/>.</summary>
    public KernelOptions Kernel { get; init; } = KernelOptions.Default;

    /// <summary>
    /// Upper bound, in bytes, for the managed heap while checking; null (the default) means no bound. Past
    /// <see cref="MemoryBudgetTrimAt"/> of it the checker drops everything it can recompute (resolved constants,
    /// decoded-object caches, the type checkers' memo tables) and compacts; if the heap is still over, fewer declarations
    /// run at once, down to one. Nothing is skipped and no verdict changes: staying under the budget costs time. The
    /// mapped <c>.olean</c> files are not counted: they are file-backed pages the system reclaims on its own.
    /// </summary>
    public long? MemoryBudget { get; init; }

    /// <summary>The fraction of <see cref="MemoryBudget"/> at which caches are shed (default 0.75).</summary>
    public double MemoryBudgetTrimAt { get; init; } = 0.75;

    /// <summary>
    /// Also make <see cref="MemoryBudget"/> the garbage collector's hard heap limit for the process while checking (through
    /// <c>GCHeapHardLimit</c> and <see cref="GC.RefreshMemoryLimit"/>), restored afterwards. The heap then cannot grow past
    /// the budget at all: a declaration that needs more fails with <see cref="OutOfMemoryException"/> instead of being
    /// checked. It applies to the whole process, so leave it off in a host that does other work at the same time.
    /// </summary>
    public bool MemoryBudgetHardLimit { get; init; }
}

public sealed class OleanCheckResult
{
    public int ModulesChecked { get; internal set; }
    public int ModulesLoaded { get; internal set; }
    public int Checked { get; internal set; }
    /// <summary>Units not checked because they are helpers of Lean's old code generator (see <c>Replay.Unit.IsOldCodegenHelper</c>).</summary>
    public int SkippedOldCodegen { get; internal set; }
    public List<OleanCheckFailure> Failures { get; } = new();
    public List<(Name Module, Name Name, TimeSpan Elapsed)> Slow { get; } = new();
    public TimeSpan Elapsed { get; internal set; }
    /// <summary>Wall time spent decoding constants out of the mapped files, summed across workers.</summary>
    public TimeSpan DecodeTime { get; internal set; }
    /// <summary>Wall time spent in the kernel, summed across workers. Exceeds Elapsed when several jobs run.</summary>
    public TimeSpan KernelTime { get; internal set; }
    public string LeanVersion { get; internal set; } = "";
    public bool Success => Failures.Count == 0;

    /// <summary>The most memory the garbage collector held (committed) during the check; only measured with a memory budget.</summary>
    public long PeakCommittedBytes { get; internal set; }

    /// <summary>The most memory that survived a collection during the check; only measured with a memory budget.</summary>
    public long PeakLiveBytes { get; internal set; }

    /// <summary>Full compacting collections the memory budget asked for (not counting those that came with a shed).</summary>
    public int MemoryCollections { get; internal set; }

    /// <summary>How often caches were shed to stay under the memory budget.</summary>
    public int MemorySheds { get; internal set; }

    /// <summary>How often concurrency was halved because the heap stayed over the budget after shedding.</summary>
    public int MemoryThrottles { get; internal set; }

    /// <summary>The fewest declarations allowed to run at once (equals the job count when the budget never throttled).</summary>
    public int MinConcurrency { get; internal set; }

    /// <summary>Times the heap was still over the budget after shedding (with one job left, a declaration needed more than the budget).</summary>
    public int OverBudget { get; internal set; }
}

/// <summary>
/// Checks compiled Lean modules in place. Every module in the import closure is memory-mapped; constants of modules
/// that are not being checked are decoded on demand when the kernel looks them up. A module's own constants are
/// ordered by dependency, installed unchecked, and then checked concurrently with the rule that a constant may only
/// refer to constants earlier in that order or to imported modules, which is exactly the situation Lean's kernel was in
/// when it checked them.
/// </summary>
public sealed class OleanChecker : IDisposable
{
    private readonly LeanSearchPath _search;
    private readonly Dictionary<Name, OleanModule> _modules = new();

    private static readonly Regex UnknownConstant = new(@"^unknown constant '(?<n>[^']*)'$", RegexOptions.Compiled);

    /// <summary>
    /// Add context to a kernel message when the missing constant is in no loaded module. Lean realizes some names on
    /// demand (`.induct`, `.splitter` and other reserved names) and does not always store them, so a declaration that
    /// mentions one cannot be checked from module data by any kernel; that is a property of the files, not of the proof.
    /// </summary>
    private string Explain(string message)
    {
        Match m = UnknownConstant.Match(message);
        if (!m.Success)
        {
            return message;
        }
        Name n = Name.Parse(m.Groups["n"].Value);
        lock (_modules)
        {
            foreach (OleanModule mod in _modules.Values)
            {
                if (mod.Contains(n))
                {
                    return message;
                }
            }
        }
        return message + "\n  no loaded module stores this constant. Lean realizes some names on demand and does not\n"
             + "  always write them to the .olean, so no kernel can check this declaration from module data alone.";
    }
    private readonly Dictionary<Name, Name> _owner = new(); // constant -> module

    // Two modules may declare the same name when neither imports the other, which is ordinary in a project
    // holding several executables: verso has eight separate `Config` structures. Keyed by name alone, the
    // second one is lost and every reference to it silently resolves to the first, so the kernel compares a
    // term against a type from an unrelated program and reports a type mismatch that is not there. Verso
    // produced 33 such rejections against declarations Lean had just compiled.
    //
    // Only names with more than one declaring module go in here, which is a handful even in a large project,
    // and resolution consults it only for those names.
    private readonly Dictionary<Name, List<Name>> _ambiguous = new();

    // The module being checked. Its import closure decides which declaration an ambiguous name means, exactly
    // as it does for Lean: a module can only see what it imports.
    //
    // The closure is a bit set over module indices, computed on the first ambiguous lookup in a module and kept only
    // while that module is checked. Upstream cached a HashSet<Name> of the closure for every module checked: with
    // Mathlib's 626 ambiguous names (generated `congr_simp` and `eq_1` lemmas) that was 10,976 sets of up to ~10,000
    // names each, gigabytes that stayed live for the whole run.
    private Name? _scope;
    private System.Collections.BitArray? _scopeClosure;
    private readonly object _scopeLock = new();
    private readonly Dictionary<Name, int> _moduleIndex = new();
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Name, byte> _touched = new(); // modules decoded from since the last trim

    public OleanChecker(LeanSearchPath search) => _search = search;

    public IReadOnlyDictionary<Name, OleanModule> Modules => _modules;

    public void Dispose()
    {
        foreach (OleanModule m in _modules.Values)
        {
            m.Dispose();
        }
    }

    /// <summary>Map a module and its import closure; returns the modules in dependency order (imports first).</summary>
    public List<Name> Load(IEnumerable<(Name Module, string Path)> targets)
    {
        var order = new List<Name>();
        var visiting = new HashSet<Name>();
        foreach (var (module, path) in targets)
        {
            Visit(module, path, order, visiting);
        }
        return order;
    }

    private void Visit(Name module, string? path, List<Name> order, HashSet<Name> visiting)
    {
        if (_modules.ContainsKey(module))
        {
            return;
        }
        if (!visiting.Add(module))
        {
            throw new KernelException($"import cycle through module '{module}'");
        }
        path ??= _search.Find(module) ?? throw new FileNotFoundException($"cannot find module '{module}' in the search path:\n  " + string.Join("\n  ", _search.Roots), module.ToString());
        var m = new OleanModule(path);
        if (_modules.Count == 0)
        {
            _search.AddToolchainFor(m.LeanVersion);
        }
        foreach (Import imp in m.Imports)
        {
            Visit(imp.Module, null, order, visiting);
        }
        _modules[module] = m;
        foreach (Name c in m.ConstantNames)
        {
            if (!_owner.TryAdd(c, module))
            {
                // a second declaration of a name: remember every module that has one
                if (!_ambiguous.TryGetValue(c, out List<Name>? all))
                {
                    _ambiguous[c] = all = new List<Name> { _owner[c] };
                }
                if (!all.Contains(module))
                {
                    all.Add(module);
                }
            }
        }
        order.Add(module);
        visiting.Remove(module);
    }

    /// <summary>The import closure of <paramref name="targets"/> among the mapped modules, imports first.</summary>
    public List<Name> DependencyOrder(IEnumerable<Name> targets)
    {
        var order = new List<Name>();
        var seen = new HashSet<Name>();
        foreach (Name t in targets)
        {
            Visit(t);
        }
        return order;

        void Visit(Name m)
        {
            if (!seen.Add(m))
            {
                return;
            }
            if (!_modules.TryGetValue(m, out OleanModule? mod))
            {
                throw new KernelException($"module '{m}' is not mapped");
            }
            foreach (Import imp in mod.Imports)
            {
                Visit(imp.Module);
            }
            order.Add(m);
        }
    }

    /// <summary>
    /// Decode a constant from the module that the module under check can actually see.
    ///
    /// For all but a handful of names there is one declaring module and this is a dictionary lookup. For a
    /// name several modules declare, the one in scope wins: the module being checked if it declares the name
    /// itself, otherwise whichever declaring module is in its import closure. That is what the name means in
    /// that module, and resolving it any other way answers a question nobody asked.
    /// </summary>
    public ConstantInfo? Resolve(Name n)
    {
        if (_ambiguous.Count > 0 && _ambiguous.TryGetValue(n, out List<Name>? all))
        {
            Name? pick = PickInScope(n, all);
            if (pick is null)
            {
                return null;
            }
            _touched[pick] = 0;
            return _modules[pick].FindConstant(n);
        }
        if (!_owner.TryGetValue(n, out Name? m))
        {
            return null;
        }
        _touched[m] = 0;
        return _modules[m].FindConstant(n);
    }

    /// <summary>
    /// The axioms <paramref name="start"/> depends on (<see cref="Replay.AxiomsOf"/> over <see cref="Resolve"/>). The
    /// walk can reach hundreds of thousands of constants (a theorem stated over Mathlib reaches most of it); each module's
    /// decoded-object cache is dropped every <paramref name="trimEvery"/> constants, so memory stays bounded by what
    /// one stretch of the walk decodes rather than growing with everything it has seen.
    /// </summary>
    public (SortedSet<Name> Axioms, long Visited) AxiomsOf(Name start, int trimEvery = 20_000)
    {
        long resolved = 0;
        try
        {
            return Replay.AxiomsOf(n =>
            {
                if (++resolved % trimEvery == 0)
                {
                    TrimModuleCaches();
                }
                return Resolve(n);
            }, start);
        }
        finally
        {
            TrimModuleCaches();
        }
    }

    /// <summary>Drop every module's decoded names, levels and expressions; they are decoded again when needed.</summary>
    public void TrimModuleCaches()
    {
        foreach (OleanModule m in _modules.Values)
        {
            if (m.CachedObjectCount > 0)
            {
                m.TrimCaches();
            }
        }
    }

    /// <summary>Which of several declaring modules the module under check can see, nearest first.</summary>
    private Name? PickInScope(Name n, List<Name> all)
    {
        if (_scope is Name scope)
        {
            foreach (Name m in all)
            {
                if (m.Equals(scope))
                {
                    return m;      // the module's own declaration always wins
                }
            }
            System.Collections.BitArray? closure = ScopeClosure(scope);
            if (closure is not null)
            {
                foreach (Name m in all)
                {
                    if (_moduleIndex.TryGetValue(m, out int mi) && closure[mi])
                    {
                        return m;
                    }
                }
                // Nothing the scope imports declares it. Refusing is the honest answer: the name is not in
                // scope, and returning some other module's declaration is how the wrong type gets compared.
                return null;
            }
        }
        return all[0];
    }

    /// <summary>Check the following module in its own scope, so ambiguous names mean what they mean there.</summary>
    private void EnterScope(Name module)
    {
        lock (_scopeLock)
        {
            _scope = module;
            _scopeClosure = null;
        }
    }

    /// <summary>The import closure of <paramref name="scope"/> (itself included), computed once per module on demand.</summary>
    private System.Collections.BitArray? ScopeClosure(Name scope)
    {
        if (_ambiguous.Count == 0)
        {
            return null;
        }
        lock (_scopeLock)
        {
            if (_scopeClosure is null && scope.Equals(_scope))
            {
                if (_moduleIndex.Count != _modules.Count)
                {
                    _moduleIndex.Clear();
                    foreach (Name m in _modules.Keys)
                    {
                        _moduleIndex[m] = _moduleIndex.Count;
                    }
                }
                var bits = new System.Collections.BitArray(_moduleIndex.Count);
                var stack = new Stack<Name>();
                stack.Push(scope);
                while (stack.Count > 0)
                {
                    Name m = stack.Pop();
                    if (!_moduleIndex.TryGetValue(m, out int i) || bits[i])
                    {
                        continue;
                    }
                    bits[i] = true;
                    foreach (Import imp in _modules[m].Imports)
                    {
                        stack.Push(imp.Module);
                    }
                }
                _scopeClosure = bits;
            }
            return _scopeClosure;
        }
    }

    public OleanCheckResult Check(IReadOnlyList<Name> targets, OleanCheckOptions? options = null)
    {
        options ??= new OleanCheckOptions();
        var result = new OleanCheckResult { ModulesLoaded = _modules.Count };
        long kernelTicks = 0, decodeTicks = 0;
        var total = Stopwatch.StartNew();
        var env = new Environment(options.Kernel);
        env.SetResolver(Resolve);
        // Quotient reduction is enabled for any environment that contains the quotient constants.
        if (Resolve(Quot.QuotName) is QuotInfo && Resolve(Quot.QuotLift) is QuotInfo)
        {
            env.MarkQuotInitialized();
        }
        if (_modules.Count > 0)
        {
            result.LeanVersion = _modules.Values.First().LeanVersion;
            env.UseRulesOf(result.LeanVersion);
        }

        // Modules to check, in import order.
        List<Name> order = DependencyOrder(targets);
        var toCheck = new HashSet<Name>(targets);
        if (options.CheckImports)
        {
            toCheck.UnionWith(order);
        }
        var modulesInOrder = order.Where(toCheck.Contains).ToList();

        result.MinConcurrency = Math.Max(1, options.Jobs);
        using MemoryGovernor? governor = options.MemoryBudget is long budget and > 0
            ? new MemoryGovernor(budget, options.MemoryBudgetTrimAt, options.Jobs, () => Shed(env))
            : null;
        using HardLimitScope? hardLimit = options.MemoryBudget is long hl and > 0 && options.MemoryBudgetHardLimit ? new HardLimitScope(hl) : null;

        int mi = 0;
        foreach (Name module in modulesInOrder)
        {
            mi++;
            // Ambiguous names mean whatever this module can see, so resolution is scoped before anything in it
            // is decoded or checked.
            EnterScope(module);
            OleanModule m = _modules[module];
            long decodeStart = Stopwatch.GetTimestamp();
            var constants = m.DecodeAll().ToList();
            decodeTicks += Stopwatch.GetTimestamp() - decodeStart;
            List<Replay.Unit> units = Replay.GroupUnits(constants);
            List<Replay.Unit> ordered = OrderByDependency(units, module, out List<Replay.Unit> cyclic);
            var position = new Dictionary<Name, int>();
            for (int i = 0; i < ordered.Count; i++)
            {
                foreach (Name n in ordered[i].Names)
                {
                    position[n] = i;
                }
            }
            foreach (Replay.Unit u in cyclic)
            {
                result.Failures.Add(new OleanCheckFailure(module, u.Name, u.Kind, $"'{u.Name}' is part of a dependency cycle within module '{module}'", TimeSpan.Zero));
            }

            int done = 0;
            int checkedHere = 0;
            int skippedHere = 0;
            var sync = new object();
            using var cts = new CancellationTokenSource();
            int next = -1;
            RunWorkers(options, worker =>
            {
                while (!cts.IsCancellationRequested)
                {
                    governor?.Enter(worker, () => cts.IsCancellationRequested || Volatile.Read(ref next) + 1 >= ordered.Count);
                    int i = Interlocked.Increment(ref next);
                    if (i >= ordered.Count)
                    {
                        return;
                    }
                    Replay.Unit unit = ordered[i];
                    if (options.Only is not null && !unit.Names.Any(options.Only.Contains))
                    {
                        continue;
                    }
                    if (unit.IsOldCodegenHelper)
                    {
                        // Uncheckable by construction: see Replay.Unit.IsOldCodegenHelper. Counted, never checked.
                        Interlocked.Increment(ref skippedHere);
                        continue;
                    }
                    options.BeforeUnit?.Invoke(unit.Name);
                    var sw = Stopwatch.StartNew();
                    long kernelStart = Stopwatch.GetTimestamp();
                    try
                    {
                        CheckOrder(unit, i, position, module);
                        Replay.CheckUnit(env, unit, installed: true, compare: options.CompareInductive);
                        Interlocked.Increment(ref checkedHere);
                    }
                    catch (KernelException e)
                    {
                        lock (sync)
                        {
                            result.Failures.Add(new OleanCheckFailure(module, unit.Name, unit.Kind, Explain(e.Message), sw.Elapsed, e.RaisedAt));
                        }
                        if (!options.ContinueOnError)
                        {
                            cts.Cancel();
                        }
                    }
                    sw.Stop();
                    Interlocked.Add(ref kernelTicks, Stopwatch.GetTimestamp() - kernelStart);
                    if (sw.Elapsed >= options.SlowThreshold)
                    {
                        lock (sync)
                        {
                            result.Slow.Add((module, unit.Name, sw.Elapsed));
                        }
                    }
                    int n = Interlocked.Increment(ref done);
                    if (options.Progress is not null)
                    {
                        int failed;
                        lock (sync)
                        {
                            failed = result.Failures.Count;
                        }
                        options.Progress(new OleanCheckProgress(module, mi, modulesInOrder.Count, n, ordered.Count, unit.Name, failed, total.Elapsed));
                    }
                }
            });
            result.Checked += checkedHere;
            result.SkippedOldCodegen += skippedHere;
            result.ModulesChecked++;
            // With ambiguous names present the environment's cache has to be dropped between modules whatever
            // the caller asked for: a constant resolved in one module's scope is the wrong constant in the
            // next one's, and a cache that outlives the scope reintroduces exactly the bug this scoping fixes.
            if (options.EvictBetweenModules || _ambiguous.Count > 0)
            {
                env.EvictResolved();
                foreach (Name t in _touched.Keys)
                {
                    _modules[t].TrimCaches();
                }
                _touched.Clear();
                m.TrimCaches();
            }
            if (!options.ContinueOnError && result.Failures.Count > 0)
            {
                break;
            }
        }
        if (governor is not null)
        {
            result.PeakCommittedBytes = governor.PeakCommitted;
            result.PeakLiveBytes = governor.PeakLive;
            result.MemoryCollections = governor.Collections;
            result.MemorySheds = governor.Sheds;
            result.MemoryThrottles = governor.Throttles;
            result.MinConcurrency = governor.MinAllowed;
            result.OverBudget = governor.OverBudgetSamples;
        }
        // The decoded objects are recomputable; keeping them would hand the caller every expression the check decoded
        // (gigabytes for a Mathlib-sized closure), outside any budget.
        TrimModuleCaches();
        result.Elapsed = total.Elapsed;
        result.KernelTime = TimeSpan.FromSeconds((double)kernelTicks / Stopwatch.Frequency);
        result.DecodeTime = TimeSpan.FromSeconds((double)decodeTicks / Stopwatch.Frequency);
        return result;
    }

    /// <summary>
    /// Topologically order a module's units by the constants they use within the module. Units in a dependency cycle
    /// (other than the internal references of an inductive block) are reported separately.
    /// </summary>
    private static List<Replay.Unit> OrderByDependency(List<Replay.Unit> units, Name module, out List<Replay.Unit> cyclic)
    {
        var unitOf = new Dictionary<Name, int>();
        for (int i = 0; i < units.Count; i++)
        {
            foreach (Name n in units[i].Names)
            {
                unitOf[n] = i;
            }
        }
        var deps = new List<int>[units.Count];
        for (int i = 0; i < units.Count; i++)
        {
            var d = new HashSet<int>();
            foreach (ConstantInfo c in units[i].Constants)
            {
                foreach (Name used in Replay.UsedConstants(c))
                {
                    if (unitOf.TryGetValue(used, out int j) && j != i)
                    {
                        d.Add(j);
                    }
                }
            }
            deps[i] = d.ToList();
        }
        var state = new byte[units.Count]; // 0 new, 1 visiting, 2 done
        var order = new List<Replay.Unit>();
        var cyc = new List<Replay.Unit>();
        var onCycle = new HashSet<int>();
        for (int i = 0; i < units.Count; i++)
        {
            Dfs(i);
        }
        cyclic = cyc;
        return order;

        void Dfs(int i)
        {
            if (state[i] == 2)
            {
                return;
            }
            if (state[i] == 1)
            {
                onCycle.Add(i);
                return;
            }
            state[i] = 1;
            foreach (int j in deps[i])
            {
                Dfs(j);
            }
            state[i] = 2;
            if (onCycle.Contains(i))
            {
                cyc.Add(units[i]);
            }
            else
            {
                order.Add(units[i]);
            }
        }
    }

    /// <summary>A unit may use constants of its own module only if they come earlier in the dependency order.</summary>
    private static void CheckOrder(Replay.Unit unit, int index, Dictionary<Name, int> position, Name module)
    {
        foreach (ConstantInfo c in unit.Constants)
        {
            foreach (Name used in Replay.UsedConstants(c))
            {
                if (position.TryGetValue(used, out int p) && p > index)
                {
                    throw new KernelException($"'{unit.Name}' refers to '{used}', which depends on it (module '{module}')");
                }
            }
        }
    }

    /// <summary>Drop what can be recomputed: resolved constants and every module's decoded-object caches.</summary>
    private void Shed(Environment env)
    {
        env.EvictResolved();
        TrimModuleCaches();
    }

    /// <summary>Sets the GC's hard heap limit for the duration of a check and restores the previous setting.</summary>
    private sealed class HardLimitScope : IDisposable
    {
        private readonly object? _previous = AppContext.GetData("GCHeapHardLimit");

        public HardLimitScope(long bytes)
        {
            AppContext.SetData("GCHeapHardLimit", (ulong)bytes);
            GC.RefreshMemoryLimit();
        }

        public void Dispose()
        {
            AppContext.SetData("GCHeapHardLimit", _previous ?? 0UL);
            GC.RefreshMemoryLimit();
        }
    }

    private static void RunWorkers(OleanCheckOptions options, Action<int> body)
    {
        int jobs = Math.Max(1, options.Jobs);
        var threads = new Thread[jobs];
        var errors = new List<Exception>();
        for (int w = 0; w < jobs; w++)
        {
            int worker = w;
            threads[w] = new Thread(() =>
            {
                try
                {
                    body(worker);
                }
                catch (Exception e)
                {
                    lock (errors)
                    {
                        errors.Add(e);
                    }
                }
            }, Math.Max(1, options.WorkerStackMb) * 1024 * 1024)
            { IsBackground = true, Name = "lean-kernel-olean-" + w };
            threads[w].Start();
        }
        foreach (Thread t in threads)
        {
            t.Join();
        }
        if (errors.Count > 0)
        {
            throw errors.Count == 1 ? errors[0] : new AggregateException(errors);
        }
    }
}
