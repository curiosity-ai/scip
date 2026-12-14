using System.Diagnostics;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using Name = ScipSharp.Tenet.Kernel.Name;

namespace ScipSharp.Lean.Interpreter;

/// <summary>An initializer that failed: an IO error it returned, or an exception (a missing primitive, …).</summary>
public sealed record InitFailure(Name Module, Name Decl, Name InitFn, string Message);

/// <summary>What <see cref="ModuleInitializer.Run"/> did.</summary>
public sealed class InitReport
{
    public int Modules { get; internal set; }

    public int Initializers { get; internal set; }

    public List<InitFailure> Failures { get; } = [];

    public TimeSpan Elapsed { get; internal set; }

    public long Calls { get; internal set; }
}

/// <summary>
/// What <c>lean_initialize</c> does natively for the modules compiled into the Lean executable: each module's initializer,
/// imports first (in import order, each module once), then the module's own <c>[builtin_init]</c> and <c>[init]</c>
/// declarations in declaration order (<c>EmitC.emitDeclInit</c> with <c>builtin = true</c>): an <c>IO Unit</c> declaration
/// is run; a declaration with an initialization function gets that function's result as its value. Other nullary
/// declarations (closed terms) are evaluated on first use instead of eagerly. <c>IO.initializing</c> is true throughout.
/// The entries are the <c>Lean.builtinInitAttr</c>/<c>Lean.regularInitAttr</c> attribute entries, which keep declaration
/// order (<c>preserveOrder</c>), read from the modules' <c>.olean</c> parts and <c>.ir</c> files.
/// </summary>
public sealed class ModuleInitializer(IrInterpreter interpreter)
{
    private static readonly Name BuiltinInitAttr = Name.Of("Lean", "builtinInitAttr");
    private static readonly Name RegularInitAttr = Name.Of("Lean", "regularInitAttr");

    private readonly string _libRoot = interpreter.Library.LibRoot;
    private readonly HashSet<Name> _initialized = [];

    /// <summary>The modules initialized so far, in order.</summary>
    public List<Name> Initialized { get; } = [];

    /// <summary>Called after each module with its index and the module's name (for progress reporting).</summary>
    public Action<int, Name>? OnModule { get; set; }

    /// <summary>
    /// The modules <paramref name="roots"/> need, in initialization order: depth-first over imports, each module after
    /// everything it imports, as the generated <c>initialize_*</c> functions call each other.
    /// </summary>
    public List<Name> ModuleOrder(IEnumerable<Name> roots)
    {
        var order = new List<Name>();
        var seen = new HashSet<Name>();
        // iterative post-order: (module, its imports, next import index)
        var stack = new Stack<(Name Module, List<Name> Imports, int Next)>();
        foreach (Name root in roots)
        {
            if (!seen.Add(root))
            {
                continue;
            }
            stack.Push((root, ImportsOf(root), 0));
            while (stack.Count > 0)
            {
                var (m, imports, next) = stack.Pop();
                if (next < imports.Count)
                {
                    stack.Push((m, imports, next + 1));
                    Name dep = imports[next];
                    if (seen.Add(dep))
                    {
                        stack.Push((dep, ImportsOf(dep), 0));
                    }
                    continue;
                }
                order.Add(m);
            }
        }
        return order;
    }

    private List<Name> ImportsOf(Name module)
    {
        string olean = ModuleFiles.PathOf(_libRoot, module, ".olean");
        return File.Exists(olean) ? ModuleFiles.Imports(olean) : throw new FileNotFoundException($"no .olean for module {module} under {_libRoot}", olean);
    }

    /// <summary>
    /// A module's initialization entries <c>(declaration, init function or anonymous)</c>: builtin ones first, then the
    /// regular ones (stored partly in the <c>.olean</c>, partly in the <c>.ir</c>); duplicates across parts are dropped.
    /// </summary>
    public List<(Name Decl, Name InitFn)> EntriesOf(Name module)
    {
        string olean = ModuleFiles.PathOf(_libRoot, module, ".olean");
        var result = new List<(Name, Name)>();
        var seen = new HashSet<Name>();
        var fromOlean = ModuleFiles.NamePairEntries(olean, [BuiltinInitAttr, RegularInitAttr]);
        foreach (var e in fromOlean[0]
            .Concat(fromOlean[1])
            .Concat(interpreter.Library.IrNamePairEntries(module, RegularInitAttr)))
        {
            if (seen.Add(e.Key))
            {
                result.Add(e);
            }
        }
        return result;
    }

    /// <summary>
    /// Initialize <paramref name="roots"/> and everything they import (modules already initialized by this instance are
    /// skipped). Failures are collected; with <paramref name="stopOnError"/> the first one ends the run, as it does natively.
    /// </summary>
    public InitReport Run(IEnumerable<Name> roots, bool stopOnError = false)
    {
        var report = new InitReport();
        var sw = Stopwatch.StartNew();
        long calls0 = interpreter.Calls;
        bool wasInitializing = Host.Initializing;
        Host.Initializing = true;
        try
        {
            foreach (Name module in ModuleOrder(roots))
            {
                if (!_initialized.Add(module))
                {
                    continue;
                }
                foreach (var (decl, initFn) in EntriesOf(module))
                {
                    report.Initializers++;
                    string? error;
                    try
                    {
                        Value r = interpreter.RunInit(decl, initFn);
                        error = r.Obj is CtorObject { Tag: 0 } ? null : "IO error: " + Describe(r);
                    }
                    catch (Exception e) when (e is not LeanExitException)
                    {
                        IReadOnlyList<string> stack = IrInterpreter.LeanStackOf(e);
                        error = e.GetType().Name + ": " + e.Message + (stack.Count > 0 ? " (in " + string.Join(" < ", stack.Take(8)) + ")" : "");
                    }
                    if (error is not null)
                    {
                        report.Failures.Add(new InitFailure(module, decl, initFn, error));
                        if (stopOnError)
                        {
                            return report;
                        }
                    }
                }
                Initialized.Add(module);
                RegisterNativeInit(module);
                report.Modules++;
                OnModule?.Invoke(report.Modules, module);
            }
            return report;
        }
        finally
        {
            Host.Initializing = wasInitializing;
            report.Elapsed = sw.Elapsed;
            report.Calls = interpreter.Calls - calls0;
        }
    }

    /// <summary>The module's initializer symbols for every phase split (Lean's own <c>mkModuleInitializationFunctionName</c>, no package).</summary>
    private void RegisterNativeInit(Name module)
    {
        for (ulong phases = 0; phases < 3; phases++)
        {
            Value sym = interpreter.Call("Lean.mkModuleInitializationFunctionName", Marshal.FromName(module), Value.Box(0), Value.Box(phases));
            interpreter.NativeInitSymbols.Add(Marshal.ToStr(sym));
        }
    }

    /// <summary>An IO error's message, by Lean's own <c>IO.Error.toString</c> when that runs.</summary>
    private string Describe(Value ioResult)
    {
        Value err = ioResult.As<CtorObject>().Objs[0];
        try
        {
            Rc.Inc(err);
            return Marshal.ToStr(interpreter.Call("IO.Error.toString", err));
        }
        catch (Exception)
        {
            return err.ToString();
        }
    }
}
