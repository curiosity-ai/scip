using System.Buffers.Binary;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using Name = ScipSharp.Lean.Kernel.Name;

namespace ScipSharp.Lean.Interpreter;

/// <summary>A function the program calls that has neither an IR body nor a C# primitive.</summary>
public sealed class MissingFunctionException(string message) : Exception(message);

/// <summary>
/// Executes Lean IR (tier 0: a tree-walking interpreter over <see cref="FnBody"/>). Frames are arrays of
/// <see cref="Value"/> indexed by variable; join points are looked up by index and <c>jmp</c> continues in a loop; a call
/// in tail position (<c>let x := f ys; ret x</c>) replaces the frame instead of growing the C# stack, which is what turns
/// Lean's tail-recursive loops into loops here, as the C backend does. Nullary functions are closed terms: evaluated
/// once, marked persistent, cached. Primitives come from <see cref="PrimitiveRegistry"/>, by C symbol or declaration
/// name; a missing one fails when it is called, naming it.
/// </summary>
public sealed class IrInterpreter
{
    private readonly IrLibrary library;

    /// <summary>An interpreter over <paramref name="library"/>; it becomes the <see cref="Host"/> that primitives call back into.</summary>
    public IrInterpreter(IrLibrary library, LeanSessionOptions? options = null)
    {
        this.library = library;
        Options = options ?? LeanSessionOptions.Default;
        _profile = Options.Profile;
        _traceFrames = Options.TraceFrames;
        CompileThreshold = !Options.Compile || _profile || _traceFrames ? int.MaxValue : Options.CompileThreshold;
        if (Version.TryParse(library.LeanVersion.Split('-', '+')[0], out Version? v))
        {
            _version = v;
        }
        Activate();
    }

    private readonly Dictionary<string, object> _state = new();
    private readonly Version _version = new(4, 0, 0);

    /// <summary>
    /// Make this interpreter the <see cref="Host"/> that primitives call back into (closures, Lean calls, per-program
    /// state such as the std streams). The constructor does it; call it again before using this interpreter after
    /// another one was created.
    /// </summary>
    public void Activate()
    {
        Host.Apply = (f, args) => Apply(f, args);
        Host.Call = (fn, args) => Call(fn, args);
        Host.State = _state;
        Host.LeanVersion = _version;
        Host.DescribeStack = () => string.Join(" < ", CurrentFrames.Reverse().Take(12));
        Host.Diagnostics = Options.Runtime;
    }

    private readonly Dictionary<Name, Value> _closedTerms = new();
    private readonly IReadOnlyDictionary<string, Extern> _primitives = PrimitiveRegistry.All;
    private readonly Dictionary<Name, Callable> _callables = new();

    public IrLibrary Library => library;

    /// <summary>Statistics: function calls made (including tail calls).</summary>
    public long Calls { get; private set; }

    // ------------------------------------------------------------------ callables

    /// <summary>What a name calls: a body, a primitive, or the boxed wrapper (<c>f._boxed</c>) of either.</summary>
    internal abstract class Callable(Name name, int arity)
    {
        public Name Name { get; } = name;

        public int Arity { get; } = arity;

        public override string ToString() => Name.ToString();
    }

    internal sealed class Function(FDecl decl) : Callable(decl.Name, decl.Params.Length)
    {
        public FDecl Decl { get; } = decl;

        /// <summary>The value of a closed term compiled during the session (library closed terms are cached by name).</summary>
        public Value? Closed;

        /// <summary>A library closed term's value as <see cref="ClosedFor"/> last computed it (valid while its epoch is current).</summary>
        public Value ClosedValue;
        public IrInterpreter? ClosedFor;
        public int ClosedEpoch;

        /// <summary>The compiled body (tier 1), valid for <see cref="CompiledFor"/> only (it calls back into that interpreter).</summary>
        public Func<Value[], Value>? Compiled;
        public IrInterpreter? CompiledFor;

        /// <summary>The compiled body's typed entry (<c>LeanFn<i>n</i></c>), when it has one.</summary>
        public Delegate? Typed;

        /// <summary>Calls made while interpreted (counted towards compiling it); negative once compiling failed.</summary>
        public int Hits;
    }

    internal sealed class Primitive(ExternDecl decl, Extern impl) : Callable(decl.Name, decl.Params.Length)
    {
        public ExternDecl Decl { get; } = decl;

        public Extern Impl { get; } = impl;

        /// <summary>The positions of the arguments the C function takes: Lean's C backend drops erased (irrelevant) ones.</summary>
        public int[]? Kept { get; } = decl.Params.Any(p => p.Ty == IrType.Erased)
            ? Enumerable.Range(0, decl.Params.Length).Where(i => decl.Params[i].Ty != IrType.Erased).ToArray()
            : null;

        public Value Call(Value[] args)
        {
            if (Kept is null)
            {
                return Impl(args);
            }
            var c = new Value[Kept.Length];
            for (int i = 0; i < Kept.Length; i++)
            {
                c[i] = args[Kept[i]];
            }
            return Impl(c);
        }
    }

    /// <summary>
    /// <c>f._boxed</c>: what closures call. Every argument arrives boxed and owned; boxing is the identity here, so the
    /// wrapper only releases the arguments <c>f</c> borrows once it returns.
    /// </summary>
    /// <summary>
    /// An <c>@[extern]</c> declaration implemented by a Lean <c>@[export]</c> function. Callers follow the extern
    /// declaration's borrow annotations and the function its own, so arguments are adapted: one the caller lends but the
    /// function consumes is incremented first, one the caller gives but the function only borrows is released after.
    /// </summary>
    internal sealed class Exported(ExternDecl decl, Function target) : Callable(decl.Name, decl.Params.Length)
    {
        public ExternDecl Decl { get; } = decl;

        public Function Target { get; } = target;
    }

    /// <summary>
    /// Primitives that need the interpreter itself: running a declaration's initializer for <c>importModules</c>
    /// (<c>lean_run_init</c>), and asking for a module's native initializer, which never exists here (<c>lean_run_mod_init_core</c>).
    /// </summary>
    /// <summary>The C symbols this interpreter implements itself (see <see cref="HostPrimitive"/>).</summary>
    public static IReadOnlyList<string> HostSymbols { get; } =
    [
        "lean_run_init", "lean_eval_const", "lean_run_mod_init_core",
        "lean_add_decl", "lean_add_decl_without_checking", "lean_elab_add_decl", "lean_elab_add_decl_without_checking",
        "lean_kernel_whnf", "lean_kernel_is_def_eq", "lean_kernel_check", "lean_mk_cases_on",
    ];

    private Kernel.KernelBridge? _kernel;

    /// <summary>The kernel (ScipSharp.Lean.Kernel) the frontend's <c>addDecl</c> and kernel queries go to.</summary>
    public Kernel.KernelBridge Kernel => _kernel ??= new Kernel.KernelBridge(this);

    private Extern? HostPrimitive(string symbol) => symbol switch
    {
        "lean_run_init" => a => RunInit(Marshal.ToName(a[^3]), Marshal.ToName(a[^2]), a[^5]),
        "lean_eval_const" => a => EvalConst(Marshal.ToName(a[^1]), a[^3]),
        // addDeclCore env maxHeartbeats maxRecDepth decl cancelTk? / addDeclWithoutChecking env decl
        "lean_add_decl" => a => Kernel.AddDecl(a[0], a[3], check: true),
        "lean_add_decl_without_checking" => a => Kernel.AddDecl(a[0], a[1], check: false),
        "lean_elab_add_decl" => a => Kernel.ElabAddDecl(a[0], a[3], check: true),
        "lean_elab_add_decl_without_checking" => a => Kernel.ElabAddDecl(a[0], a[1], check: false),
        "lean_kernel_whnf" => a => Kernel.Whnf(a[0], a[1], a[2]),
        "lean_kernel_is_def_eq" => a => Kernel.IsDefEq(a[0], a[1], a[2], a[3]),
        "lean_kernel_check" => a => Kernel.Check(a[0], a[1], a[2]),
        "lean_mk_cases_on" => a => Kernel.MkCasesOn(a[0], a[1]),
        "lean_run_mod_init_core" => a => Value.Of(new CtorObject(0, [Value.Bool(NativeInitSymbols.Contains(a[^2].As<StringObject>().ToString()))])),
        _ => null,
    };

    /// <summary>
    /// <c>Environment.evalConst</c>: the value of a compiled declaration as an <c>Except String α</c> (<c>error</c> is
    /// constructor 0, <c>ok</c> 1). A nullary declaration evaluates to its (cached) value, a function to a closure over it.
    /// The declaration must be in this interpreter's IR library.
    /// </summary>
    public Value EvalConst(Name name, Value? env = null)
    {
        LeanObject? saved = t_env;
        if (env is { } e)
        {
            Rc.MarkPersistent(e);
            _evalEnv = e;
            t_env = e.Obj;
        }
        try
        {
            if (TryResolve(name) is not { } c)
            {
                return Value.Of(new CtorObject(0, [Marshal.Str($"unknown declaration '{name}' (no IR for it is loaded)")]));
            }
            Value v = c.Arity == 0 ? Invoke(c, []) : Value.Of(new ClosureObject(c, c.Arity, []));
            Rc.Inc(v);
            return Value.Of(new CtorObject(1, [v]));
        }
        finally
        {
            t_env = saved;
        }
    }

    /// <summary>
    /// The module initializer symbols (<c>initialize_Init_Prelude</c>, …) of the modules a <see cref="ModuleInitializer"/>
    /// has run: <c>importModules</c> asks for each imported module's native initializer and, when it "exists", does not
    /// run the module's <c>[init]</c> declarations again, as with the modules compiled into the Lean executable.
    /// </summary>
    public HashSet<string> NativeInitSymbols { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Run <paramref name="initFn"/> (an <c>IO α</c>) and make its result the value of <paramref name="decl"/>, or, when
    /// <paramref name="initFn"/> is anonymous, run <paramref name="decl"/> itself (an <c>IO Unit</c>). Returns the IO result.
    /// </summary>
    public Value RunInit(Name decl, Name initFn, Value? env = null)
    {
        LeanObject? saved = t_env;
        if (env is { Obj: { } e })
        {
            // an imported module's initializer: its code is found in this environment (the IR its .olean carries); session
            // code keeps referring to the environment, so it must not be freed under it
            Rc.MarkPersistent(env.Value);
            t_env = e;
        }
        Value r;
        try
        {
            r = initFn.IsAnonymous ? CallIO(decl) : CallIO(initFn);
        }
        finally
        {
            t_env = saved;
        }
        if (r.Obj is CtorObject { Tag: 0 } ok && !initFn.IsAnonymous)
        {
            SetConstant(decl, ok.Objs[0]);
            return Value.Of(new CtorObject(0, [Value.Unit]));
        }
        return r;
    }

    /// <summary>Call an IO action declaration: its parameters are the world token(s), passed as unit.</summary>
    private Value CallIO(Name fn)
    {
        Callable c = Resolve(fn);
        var args = new Value[c.Arity];
        Array.Fill(args, Value.Unit);
        return Invoke(c, args);
    }

    /// <summary>A declaration replaced by C# code (<see cref="Override"/>).</summary>
    internal sealed class HostFunction(Name name, int arity, Func<Value[], Value> impl) : Callable(name, arity)
    {
        public Func<Value[], Value> Impl { get; } = impl;
    }

    private readonly Dictionary<Name, HostFunction> _overrides = new();

    /// <summary>
    /// Replace the Lean function <paramref name="name"/> by <paramref name="impl"/> (same arguments, owned, and result);
    /// <paramref name="original"/> receives a way to call the Lean definition. For caching and other host-level hooks.
    /// </summary>
    public void Override(Name name, Func<Func<Value[], Value>, Func<Value[], Value>> wrap)
    {
        Callable orig = Build(name);
        Func<Value[], Value> callOriginal = args => Invoke(orig, args);
        var h = new HostFunction(name, orig.Arity, wrap(callOriginal));
        _overrides[name] = h;
        _callables[name] = h;
        _epoch++;
        foreach (var (fn, stub) in _stubs)
        {
            if (fn.Name.Equals(name))
            {
                stub.Target = h; // compiled callers must reach the override too
                stub.Direct = Compiler.Arity.Thunk(stub, stub.Arity);
            }
        }
    }

    /// <summary>A declaration whose value an initializer set (<c>builtin_initialize x : T ← act</c>, <c>lean_run_init</c>).</summary>
    internal sealed class Constant(Name name, Value value) : Callable(name, 0)
    {
        public Value Value { get; } = value;
    }

    /// <summary>
    /// Give a nullary declaration its value, as a module initializer does for an <c>[init]</c>/<c>[builtin_init]</c>
    /// declaration: later uses return <paramref name="value"/> (made persistent) instead of evaluating the declaration.
    /// </summary>
    public void SetConstant(Name name, Value value)
    {
        Rc.MarkPersistent(value);
        _closedTerms[name] = value;
        _callables[name] = new Constant(name, value);
        _epoch++;
    }

    /// <summary>The value an initializer gave <paramref name="name"/>, if any.</summary>
    public bool TryGetConstant(Name name, out Value value) => _closedTerms.TryGetValue(name, out value) && _callables.GetValueOrDefault(name) is Constant;

    internal sealed class Boxed(Callable inner, Param[] ps) : Callable(inner.Name.Str("_boxed"), inner.Arity)
    {
        public Callable Inner { get; } = inner;

        public Param[] Params { get; } = ps;
    }

    internal Callable Resolve(Name name) =>
        TryResolve(name) ?? throw new MissingFunctionException($"unknown function '{name}' (not in the IR of {library.ModuleCount} modules{(DynamicEnv is null ? "" : " nor compiled in the session")})");

    /// <summary>
    /// A callable for <paramref name="name"/>: from the loaded library (cached by name), else compiled during the session
    /// in the environment of the running code (<see cref="DynamicEnv"/>), cached per environment: <c>#eval</c> reuses the
    /// name <c>_eval</c> in each environment, and asynchronous elaboration runs code of several environments at once.
    /// </summary>
    private Callable? TryResolve(Name name)
    {
        if (_callables.TryGetValue(name, out Callable? c))
        {
            return c;
        }
        Name baseName = name.LastString == "_boxed" ? name.Prefix : name;
        if (library.Find(baseName) is not null || DynamicEnv is not { } env)
        {
            c = BuildOrNull(name, null);
            if (c is not null)
            {
                _callables[name] = c;
            }
            return c;
        }
        Dictionary<Name, Callable> cache = _dynamicByEnv.GetValue(env, _ => new Dictionary<Name, Callable>());
        lock (cache)
        {
            if (cache.TryGetValue(name, out c))
            {
                return c;
            }
        }
        c = BuildOrNull(name, env);
        if (c is not null)
        {
            lock (cache)
            {
                cache[name] = c;
            }
        }
        return c;
    }

    /// <summary>The environment whose session-compiled IR the current thread's code comes from, else the latest <c>evalConst</c>'s.</summary>
    private LeanObject? DynamicEnv => t_env ?? _evalEnv?.Obj;

    [ThreadStatic] private static LeanObject? t_env;

    private Value? _evalEnv;
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<LeanObject, Dictionary<Name, Callable>> _dynamicByEnv = new();

    /// <summary>
    /// A declaration's IR: from the loaded <c>.ir</c> files, else (with <paramref name="env"/>) from that environment
    /// (declarations compiled in this session: <c>#eval</c>'s auxiliary definitions, macros and elaborators a file
    /// defines), decoded from its runtime <c>Lean.IR.Decl</c> object (<c>Lean.IR.findEnvDecl</c>).
    /// </summary>
    private Decl? FindDecl(Name name, LeanObject? env)
    {
        if (library.Find(name) is { } d)
        {
            return d;
        }
        if (env is null)
        {
            return null;
        }
        Value envValue = Value.Of(env);
        Rc.Inc(envValue);
        if (Call("Lean.IR.findEnvDecl", envValue, Marshal.FromName(name)).Obj is CtorObject { Tag: 1 } some)
        {
            var graph = new ScipSharp.Lean.Runtime.Compacted.RuntimeObjectGraph();
            Decl decl = new IrDecoder(graph).DecodeDecl(graph.Handle(some.Objs[0]));
            if (decl is FDecl f)
            {
                f.Origin = env;
            }
            return decl;
        }
        return null;
    }

    private Callable Build(Name name) =>
        BuildOrNull(name, DynamicEnv) ?? throw new MissingFunctionException($"unknown function '{name}' (not in the IR of {library.ModuleCount} modules)");

    /// <summary>A callable for a declaration of the library or of <paramref name="env"/>; null when neither has it.</summary>
    private Callable? BuildOrNull(Name name, LeanObject? env)
    {
        Decl? d = FindDecl(name, env);
        if (d is null && name.LastString == "_boxed")
        {
            if (TryResolve(name.Prefix) is not { } inner)
            {
                return null;
            }
            Param[] ps = inner switch
            {
                Function f => f.Decl.Params,
                Primitive p => p.Decl.Params,
                Exported x => x.Decl.Params,
                _ => [],
            };
            return new Boxed(inner, ps);
        }
        switch (d)
        {
            case FDecl f:
                return new Function(f);
            case ExternDecl e:
                string? sym = e.CSymbol;
                if (sym is not null && HostPrimitive(sym) is { } own)
                {
                    return new Primitive(e, own);
                }
                if ((sym is not null && _primitives.TryGetValue(sym, out Extern? impl)) || _primitives.TryGetValue(e.Name.ToString(), out impl))
                {
                    return new Primitive(e, impl);
                }
                if (sym is not null && library.ExportTarget(sym) is { } target && library.Find(target) is FDecl impl2
                    && impl2.Params.Length == e.Params.Length)
                {
                    return new Exported(e, new Function(impl2));
                }
                throw new MissingFunctionException($"no C# implementation of the primitive {sym ?? "(inline)"} for '{e.Name}' ({string.Join("; ", e.Entries.Select(x => $"{x.Kind} {x.Backend} {x.Text}"))})");
            default:
                return null;
        }
    }

    // ------------------------------------------------------------------ calls

    /// <summary>Call <paramref name="fn"/> with owned arguments (for borrowed parameters the caller keeps its reference).</summary>
    public Value Call(Name fn, params Value[] args) => Invoke(Resolve(fn), args);

    public Value Call(string fn, params Value[] args) => Call(Name.Parse(fn), args);

    /// <summary>The number of parameters of <paramref name="fn"/> in this toolchain (signatures change between Lean versions).</summary>
    public int ArityOf(string fn) => Resolve(Name.Parse(fn)).Arity;

    internal Value Invoke(Callable c, Value[] args)
    {
        switch (c)
        {
            case Function f:
                if (f.Decl.Params.Length == 0)
                {
                    return ClosedTerm(f);
                }
                if (ReferenceEquals(f.CompiledFor, this))
                {
                    return f.Compiled!(args);
                }
                if (f.Hits >= 0 && ++f.Hits >= CompileThreshold && TryCompile(f))
                {
                    return f.Compiled!(args);
                }
                return Run(f.Decl, args);
            case Primitive p:
                Calls++;
                return p.Call(args);
            case Constant k:
                return k.Value;
            case HostFunction h:
                Calls++;
                return h.Impl(args);
            case Exported x:
                {
                    Param[] outer = x.Decl.Params, inner = x.Target.Decl.Params;
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (outer[i].Borrow && !inner[i].Borrow)
                        {
                            Rc.Inc(args[i]);
                        }
                    }
                    Value r = Invoke(x.Target, args);
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (!outer[i].Borrow && inner[i].Borrow)
                        {
                            Rc.Dec(args[i]);
                        }
                    }
                    return r;
                }
            case Boxed b:
                {
                    Value r = Invoke(b.Inner, args);
                    for (int i = 0; i < b.Params.Length && i < args.Length; i++)
                    {
                        if (b.Params[i].Borrow)
                        {
                            Rc.Dec(args[i]);
                        }
                    }
                    return r;
                }
            default:
                throw new InvalidOperationException();
        }
    }

    /// <summary>A nullary function: a closed term, evaluated once and kept as a persistent object.</summary>
    private Value ClosedTerm(Function f)
    {
        if (ReferenceEquals(f.ClosedFor, this) && f.ClosedEpoch == _epoch)
        {
            return f.ClosedValue; // compiled code reads constants often: no dictionary lookup by name
        }
        Value v = ClosedTermSlow(f);
        f.ClosedValue = v;
        f.ClosedFor = this;
        f.ClosedEpoch = _epoch;
        return v;
    }

    private Value ClosedTermSlow(Function f)
    {
        if (f.Decl.Origin is not null)
        {
            if (f.Closed is not { } known)
            {
                known = Run(f.Decl, []);
                Rc.MarkPersistent(known);
                f.Closed = known;
            }
            return known;
        }
        if (_closedTerms.TryGetValue(f.Name, out Value v))
        {
            return v;
        }
        v = Run(f.Decl, []);
        Rc.MarkPersistent(v);
        _closedTerms[f.Name] = v;
        return v;
    }

    /// <summary><c>lean_apply_n</c>: apply a closure to arguments (all owned), under-, exactly or over-saturated.</summary>
    public Value Apply(Value fn, ReadOnlySpan<Value> args)
    {
        while (true)
        {
            var c = fn.As<ClosureObject>();
            int have = c.Fixed.Length;
            int need = c.Arity - have;
            bool exclusive = Rc.IsExclusive(fn);
            if (args.Length < need)
            {
                var fixedArgs = new Value[have + args.Length];
                c.Fixed.CopyTo(fixedArgs, 0);
                args.CopyTo(fixedArgs.AsSpan(have));
                if (!exclusive)
                {
                    foreach (Value v in c.Fixed)
                    {
                        Rc.Inc(v);
                    }
                    Rc.Dec(fn);
                }
                return Value.Of(new ClosureObject(c.Function, c.Arity, fixedArgs));
            }
            Value r;
            if (DirectTarget(c.Function) is var (direct, boxed) && direct is not null)
            {
                // a compiled target: its typed entry, the arguments gathered on the stack instead of in an array
                Compiler.Buffer16 buf = default;
                Span<Value> all = buf[..c.Arity];
                CtorObject.CopyFields(c.Fixed, all);
                CtorObject.CopyFields(args[..need], all[have..]);
                if (!exclusive)
                {
                    foreach (Value v in c.Fixed)
                    {
                        Rc.Inc(v);
                    }
                    Rc.Dec(fn);
                }
                r = Compiler.Arity.InvokeTyped(direct.Typed!, c.Arity, all);
                if (boxed is not null)
                {
                    // `f._boxed` releases what `f` only borrows
                    for (int i = 0; i < boxed.Params.Length && i < all.Length; i++)
                    {
                        if (boxed.Params[i].Borrow)
                        {
                            Rc.Dec(all[i]);
                        }
                    }
                }
            }
            else
            {
                var callArgs = new Value[c.Arity];
                c.Fixed.CopyTo(callArgs, 0);
                args[..need].CopyTo(callArgs.AsSpan(have));
                if (!exclusive)
                {
                    foreach (Value v in c.Fixed)
                    {
                        Rc.Inc(v);
                    }
                    Rc.Dec(fn);
                }
                r = Invoke((Callable)c.Function, callArgs);
            }
            if (args.Length == need)
            {
                return r;
            }
            fn = r;
            args = args[need..];
        }
    }

    /// <summary>A closure's target when it is (the boxed wrapper of) a function compiled with a typed entry for this interpreter.</summary>
    private (Function? Fn, Boxed? Wrapper) DirectTarget(object target)
    {
        Function? f = target as Function;
        Boxed? b = null;
        if (f is null && target is Boxed bx && bx.Inner is Function inner)
        {
            (f, b) = (inner, bx);
        }
        return f is { Typed: not null } && ReferenceEquals(f.CompiledFor, this) && f.Decl.Params.Length <= Compiler.Arity.MaxDirect ? (f, b) : (null, null);
    }

    // ------------------------------------------------------------------ execution

    /// <summary>How this interpreter runs: compiler, profiling, diagnostics.</summary>
    public LeanSessionOptions Options { get; }

    private readonly bool _traceFrames;
    private readonly bool _profile;
    [ThreadStatic] private static List<Name>? t_frames;

    /// <summary>The Lean functions running on this thread, innermost last (only with <see cref="LeanSessionOptions.TraceFrames"/>).</summary>
    public static IReadOnlyList<Name> CurrentFrames => t_frames ?? [];

    private Value Run(FDecl decl, Value[] args)
    {
        if (decl.Origin is LeanObject origin && !ReferenceEquals(origin, t_env))
        {
            // session-compiled code: its callees are looked up in the environment it was compiled in
            LeanObject? saved = t_env;
            t_env = origin;
            try
            {
                return RunIn(decl, args);
            }
            finally
            {
                t_env = saved;
            }
        }
        return RunIn(decl, args);
    }

    private Value RunIn(FDecl decl, Value[] args)
    {
        if (_profile)
        {
            return Profiled(decl, args);
        }
        if (_traceFrames)
        {
            (t_frames ??= []).Add(decl.Name);
            try
            {
                return RunFrame(decl, args);
            }
            finally
            {
                t_frames.RemoveAt(t_frames.Count - 1);
            }
        }
        try
        {
            return RunFrame(decl, args);
        }
        catch (Exception e) when (AddFrame(e, decl.Name))
        {
            throw; // not reached: the filter only records the frame
        }
    }


    /// <summary>Per Lean function (the frame's entry function; tail calls stay with it): calls, inclusive and exclusive ticks.</summary>
    public static readonly System.Collections.Concurrent.ConcurrentDictionary<Name, long[]> Profile = new();

    [ThreadStatic] private static long t_childTicks;
    [ThreadStatic] private static int t_depth;

    private Value Profiled(FDecl decl, Value[] args)
    {
        long saved = t_childTicks;
        t_childTicks = 0;
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        bool outer = !_profileActive.Contains(decl.Name);
        if (outer)
        {
            _profileActive.Add(decl.Name);
        }
        t_depth++;
        try
        {
            return RunFrame(decl, args);
        }
        catch (Exception e) when (AddFrame(e, decl.Name))
        {
            throw;
        }
        finally
        {
            t_depth--;
            long elapsed = System.Diagnostics.Stopwatch.GetTimestamp() - start;
            long[] row = Profile.GetOrAdd(decl.Name, _ => new long[3]);
            row[0]++;
            if (outer)
            {
                row[1] += elapsed; // inclusive, counted once per recursion
                _profileActive.Remove(decl.Name);
            }
            row[2] += elapsed - t_childTicks;
            t_childTicks = saved + elapsed;
        }
    }

    [ThreadStatic] private static HashSet<Name>? t_profileActive;

    private static HashSet<Name> _profileActive => t_profileActive ??= [];

    /// <summary>
    /// Records the Lean function a frame was running into the exception passing through it (innermost first), for
    /// <see cref="LeanStackOf"/>. An exception filter runs before unwinding and costs nothing until something throws.
    /// A call that replaced its caller's frame (a tail call) shows as the caller.
    /// </summary>
    private static bool AddFrame(Exception e, Name fn)
    {
        if (e.Data["lean.stack"] is not List<string> frames)
        {
            e.Data["lean.stack"] = frames = [];
        }
        if (frames.Count < 200)
        {
            frames.Add(fn.ToString());
        }
        return false;
    }

    /// <summary>The Lean functions that were running when <paramref name="e"/> was thrown, innermost first (empty if none).</summary>
    public static IReadOnlyList<string> LeanStackOf(Exception e) => e.Data["lean.stack"] as List<string> ?? [];

    private Value RunFrame(FDecl decl, Value[] args)
    {
    restart:
        Calls++;
        var x = new Value[decl.MaxVar + 1];
        for (int i = 0; i < decl.Params.Length; i++)
        {
            x[decl.Params[i].X] = args[i];
        }
        JDecl?[]? jps = null;
        FnBody b = decl.Body;
        while (true)
        {
            switch (b)
            {
                case VDecl v:
                    // a call in tail position replaces this frame
                    if (v.E is FapExpr tail && v.B is RetBody ret && ret.X == v.X && ResolveFap(tail) is Function { Decl.Params.Length: > 0 } next
                        && next.Decl.Origin == decl.Origin)
                    {
                        args = ArgValues(tail.Args, x);
                        // a loop (tail recursion) counts towards compiling its function too, and continues compiled
                        if (ReferenceEquals(next.CompiledFor, this)
                            || (next.Hits >= 0 && ++next.Hits >= CompileThreshold && TryCompile(next)))
                        {
                            return next.Compiled!(args);
                        }
                        decl = next.Decl;
                        goto restart;
                    }
                    x[v.X] = Eval(v, x);
                    b = v.B;
                    break;
                case JDecl j:
                    jps ??= new JDecl?[decl.MaxJp + 1];
                    jps[j.J] = j;
                    b = j.B;
                    break;
                case RetBody r:
                    return r.X < 0 ? Value.Box(0) : x[r.X];
                case JmpBody jmp:
                    {
                        JDecl target = jps![jmp.J]!;
                        Value[] vals = ArgValues(jmp.Args, x);
                        for (int i = 0; i < target.Xs.Length; i++)
                        {
                            x[target.Xs[i].X] = vals[i];
                        }
                        b = target.V;
                        break;
                    }
                case CaseBody c:
                    {
                        Value s = x[c.X];
                        int tag = Compiler.CompiledOps.Tag(s, c.XType.IsScalar());
                        FnBody? chosen = null;
                        foreach (Alt alt in c.Alts)
                        {
                            if (alt.Info is null || alt.Info.Cidx == tag)
                            {
                                chosen = alt.Body;
                                break;
                            }
                        }
                        b = chosen ?? throw new InvalidOperationException($"{decl.Name}: no case alternative for tag {tag} of {c.Tid}");
                        break;
                    }
                case IncBody inc:
                    Rc.Inc(x[inc.X], inc.N);
                    b = inc.B;
                    break;
                case DecBody dec:
                    Rc.Dec(x[dec.X]);
                    b = dec.B;
                    break;
                case DelBody del:
                    b = del.B;
                    break;
                case SetBody set:
                    x[set.X].As<CtorObject>().Objs[set.I] = set.Y < 0 ? Value.Box(0) : x[set.Y];
                    b = set.B;
                    break;
                case SetTagBody st:
                    x[st.X].As<CtorObject>().Tag = st.Cidx;
                    b = st.B;
                    break;
                case USetBody us:
                    {
                        var o = x[us.X].As<CtorObject>();
                        BinaryPrimitives.WriteUInt64LittleEndian(o.Scalars.Slice(8 * (us.I - o.Objs.Length)), x[us.Y].Bits);
                        b = us.B;
                        break;
                    }
                case SSetBody ss:
                    {
                        var o = x[ss.X].As<CtorObject>();
                        WriteScalar(o.Scalars.Slice(8 * (ss.I - o.Objs.Length) + ss.Offset), ss.Ty, x[ss.Y].Bits);
                        b = ss.B;
                        break;
                    }
                case UnreachableBody:
                    throw new InvalidOperationException($"{decl.Name}: reached unreachable code");
                default:
                    throw new InvalidOperationException($"{decl.Name}: unknown body {b.GetType().Name}");
            }
        }
    }

    private static Value[] ArgValues(int[] args, Value[] x)
    {
        var r = new Value[args.Length];
        for (int i = 0; i < args.Length; i++)
        {
            r[i] = args[i] < 0 ? Value.Box(0) : x[args[i]];
        }
        return r;
    }

    /// <summary>
    /// The callable a call site names, cached on the (shared) IR node. A <see cref="Constant"/> belongs to this interpreter,
    /// so it is not cached there; a <see cref="Function"/> is safe to share, its closed-term value being looked up per interpreter.
    /// </summary>
    private Callable ResolveFap(FapExpr f)
    {
        if (ReferenceEquals(f.Owner, this) && f.Epoch == _epoch)
        {
            return (Callable)f.Resolved!;
        }
        Callable r = ResolveFapSlow(f);
        f.Owner = this;
        f.Epoch = _epoch;
        f.Resolved = r;
        return r;
    }

    private Callable ResolveFapSlow(FapExpr f)
    {
        if (f.Target is Callable c)
        {
            if (_overrides.Count > 0 && _overrides.TryGetValue(c.Name, out HostFunction? h))
            {
                return h;
            }
            return c is Function fn && fn.Decl.Params.Length == 0 && _callables.GetValueOrDefault(fn.Name) is Constant k ? k : c;
        }
        c = Resolve(f.Fn);
        if (c is not Constant and not HostFunction)
        {
            f.Target = c;
        }
        return c;
    }

    /// <summary>Bumped when what a name resolves to changes (an override, an initializer's constant): call-site caches are then stale.</summary>
    private int _epoch;

    // ------------------------------------------------------------------ tier 1 (compiled IR)

    /// <summary>
    /// Calls after which a function is compiled to IL; <see cref="int.MaxValue"/> keeps everything interpreted. Starts
    /// from <see cref="LeanSessionOptions.CompileThreshold"/> (or off, when the options turn the compiler off).
    /// </summary>
    public int CompileThreshold { get; set; }

    /// <summary>Statistics: functions compiled, and those that could not be.</summary>
    public int CompiledCount { get; private set; }

    public int CompileFailures { get; private set; }

    /// <summary>Statistics: time spent compiling (IL generation; the JIT itself runs on the first call).</summary>
    public System.Diagnostics.Stopwatch CompileTime { get; } = new();

    private bool TryCompile(Function f)
    {
        // session-compiled code needs its environment set around each call, and overridden functions must go through
        // the override even when they call themselves: both stay interpreted
        if (f.Decl.Origin is not null || _overrides.ContainsKey(f.Name))
        {
            f.Hits = -1;
            return false;
        }
        CompileTime.Start();
        var code = Compiler.IrCompiler.Compile(this, f.Decl, allowSelfLoop: true);
        CompileTime.Stop();
        if (code is not { } c)
        {
            f.Hits = -1;
            CompileFailures++;
            return false;
        }
        f.Compiled = c.Array;
        f.CompiledFor = this;
        if (c.Typed is { } typed)
        {
            f.Typed = typed;
            StubFor(f).Direct = typed; // callers compiled earlier now call the compiled body directly
        }
        CompiledCount++;
        return true;
    }

    private readonly Dictionary<Function, Compiler.FuncStub> _stubs = new(ReferenceEqualityComparer.Instance);

    /// <summary>The entry compiled code calls <paramref name="f"/> through: its compiled body once there is one, else the interpreter.</summary>
    private Compiler.FuncStub StubFor(Function f)
    {
        if (!_stubs.TryGetValue(f, out Compiler.FuncStub? stub))
        {
            _stubs[f] = stub = new Compiler.FuncStub(this, f, f.Decl.Params.Length);
        }
        return stub;
    }

    /// <summary>
    /// For the compiler: what a call site will call, decided at compile time. A <see cref="Compiler.FuncStub"/> for a function
    /// with 1 to <see cref="Compiler.Arity.MaxDirect"/> parameters (library code, not overridden); <c>(Extern, int[] kept, symbol)</c>
    /// for a primitive (the argument positions its C implementation takes); <c>"closed"</c> for a closed term; null for
    /// anything else (resolved per call).
    /// </summary>
    internal object? ResolveForCompiler(FapExpr f)
    {
        Callable c;
        try
        {
            c = ResolveFap(f);
        }
        catch (MissingFunctionException)
        {
            return null; // fails when called, as interpreted code would
        }
        switch (c)
        {
            case Function fn when fn.Decl.Params.Length == 0:
                return "closed";
            case Function fn when fn.Decl.Params.Length <= Compiler.Arity.MaxDirect && fn.Decl.Origin is null && !_overrides.ContainsKey(fn.Name):
                return StubFor(fn);
            case Primitive p:
                return (p.Impl, p.Kept ?? Enumerable.Range(0, p.Decl.Params.Length).ToArray(), p.Decl.CSymbol);
            default:
                return null;
        }
    }

    /// <summary>A closed term from compiled code (its value is cached per interpreter, or set by an initializer).</summary>
    public Value InvokeNullary(FapExpr f)
    {
        // a constant already evaluated by this interpreter: its value, without resolving the call site again
        if (ReferenceEquals(f.Owner, this) && f.Epoch == _epoch && f.Resolved is Function fn && ReferenceEquals(fn.ClosedFor, this) && fn.ClosedEpoch == _epoch)
        {
            return fn.ClosedValue;
        }
        return Invoke(ResolveFap(f), []);
    }

    /// <summary>A call through a stub's thunk.</summary>
    internal Value InvokeObject(object callable, Value[] args) => Invoke((Callable)callable, args);

    /// <summary>A full application from compiled code (<c>let x := f ys</c>): resolve the call site, then call.</summary>
    public Value InvokeFap(FapExpr f, Value[] args) => Invoke(ResolveFap(f), args);

    /// <summary>A partial application from compiled code: a closure over the call site's target.</summary>
    public Value MakePap(PapExpr p, Value[] args)
    {
        var target = (Callable)(p.Target ??= Resolve(p.Fn));
        return Value.Of(new ClosureObject(target, target.Arity, args));
    }

    /// <summary><see cref="Apply"/> for compiled code.</summary>
    public Value ApplyArray(Value fn, Value[] args) => Apply(fn, args);

    /// <summary><see cref="Apply"/> for compiled code with a few arguments, gathered on the stack instead of in an array.</summary>
    public Value Apply1(Value fn, Value a0)
    {
        Compiler.Buffer16 b = default;
        b[0] = a0;
        return Apply(fn, b[..1]);
    }

    /// <inheritdoc cref="Apply1"/>
    public Value Apply2(Value fn, Value a0, Value a1)
    {
        Compiler.Buffer16 b = default;
        b[0] = a0;
        b[1] = a1;
        return Apply(fn, b[..2]);
    }

    /// <inheritdoc cref="Apply1"/>
    public Value Apply3(Value fn, Value a0, Value a1, Value a2)
    {
        Compiler.Buffer16 b = default;
        b[0] = a0;
        b[1] = a1;
        b[2] = a2;
        return Apply(fn, b[..3]);
    }

    /// <inheritdoc cref="Apply1"/>
    public Value Apply4(Value fn, Value a0, Value a1, Value a2, Value a3)
    {
        Compiler.Buffer16 b = default;
        b[0] = a0;
        b[1] = a1;
        b[2] = a2;
        b[3] = a3;
        return Apply(fn, b[..4]);
    }

    private Value Eval(VDecl v, Value[] x)
    {
        switch (v.E)
        {
            case FapExpr f:
                return Invoke(ResolveFap(f), ArgValues(f.Args, x));
            case CtorExpr c:
                {
                    if (c.Info.IsScalar)
                    {
                        return Value.Box((ulong)c.Info.Cidx);
                    }
                    int scalarBytes = 8 * c.Info.USize + c.Info.SSize;
                    return Value.Of(new CtorObject(c.Info.Cidx, ArgValues(c.Args, x), scalarBytes));
                }
            case ProjExpr p:
                return Compiler.CompiledOps.Proj(x[p.X], p.I);
            case PapExpr p:
                {
                    var target = (Callable)(p.Target ??= Resolve(p.Fn));
                    return Value.Of(new ClosureObject(target, target.Arity, ArgValues(p.Args, x)));
                }
            case ApExpr a:
                return Apply(x[a.X], ArgValues(a.Args, x));
            case LitExpr l:
                return l.Value switch
                {
                    NumLit n when v.Ty.IsScalar() => Value.Box((ulong)(n.Value & ulong.MaxValue)),
                    NumLit n => Value.Nat(n.Value),
                    StrLit s => Value.Of(new StringObject((byte[])s.Utf8.Clone(), s.Utf8.Length, s.Value.EnumerateRunes().Count())),
                    _ => throw new InvalidOperationException(),
                };
            case BoxExpr bx:
                return x[bx.X];
            case UnboxExpr ub:
                return v.Ty is IrType.Float or IrType.Float32 or IrType.UInt64 or IrType.USize
                    ? Compiler.CompiledOps.UnboxObjectScalar(x[ub.X], (int)v.Ty)
                    : x[ub.X];
            case IsSharedExpr s:
                return Value.Bool(Rc.IsShared(x[s.X]));
            case SProjExpr sp:
                {
                    Value sx = x[sp.X];
                    if (sx.RawObj is Runtime.Compacted.MappedPart mp)
                    {
                        return Value.Box(ReadScalar(mp.Scalars(sx.Bits)[(8 * (sp.N - mp.NumObjs(sx.Bits)) + sp.Offset)..], v.Ty));
                    }
                    var o = sx.As<CtorObject>();
                    return Value.Box(ReadScalar(o.Scalars.Slice(8 * (sp.N - o.Objs.Length) + sp.Offset), v.Ty));
                }
            case UProjExpr up:
                {
                    return Compiler.CompiledOps.UProj(x[up.X], up.I);
                }
            case ResetExpr r:
                {
                    Value o = x[r.X];
                    if (Rc.IsExclusive(o))
                    {
                        foreach (Value f in o.As<CtorObject>().Objs)
                        {
                            Rc.Dec(f);
                        }
                        return o;
                    }
                    Rc.Dec(o);
                    return Value.Box(0);
                }
            case ReuseExpr ru:
                {
                    Value o = x[ru.X];
                    Value[] fields = ArgValues(ru.Args, x);
                    if (o.Obj is CtorObject reused && reused.Objs.Length == fields.Length)
                    {
                        fields.CopyTo(reused.Objs);
                        if (ru.UpdtHeader)
                        {
                            reused.Tag = ru.Info.Cidx;
                        }
                        return o;
                    }
                    int scalarBytes = 8 * ru.Info.USize + ru.Info.SSize;
                    return Value.Of(new CtorObject(ru.Info.Cidx, fields, scalarBytes));
                }
            default:
                throw new InvalidOperationException($"unknown expression {v.E.GetType().Name}");
        }
    }

    private static ulong ReadScalar(ReadOnlySpan<byte> s, IrType ty) => ty switch
    {
        IrType.UInt8 => s[0],
        IrType.UInt16 => BinaryPrimitives.ReadUInt16LittleEndian(s),
        IrType.UInt32 or IrType.Float32 => BinaryPrimitives.ReadUInt32LittleEndian(s),
        _ => BinaryPrimitives.ReadUInt64LittleEndian(s),
    };

    private static void WriteScalar(Span<byte> s, IrType ty, ulong v)
    {
        switch (ty)
        {
            case IrType.UInt8:
                s[0] = (byte)v;
                break;
            case IrType.UInt16:
                BinaryPrimitives.WriteUInt16LittleEndian(s, (ushort)v);
                break;
            case IrType.UInt32 or IrType.Float32:
                BinaryPrimitives.WriteUInt32LittleEndian(s, (uint)v);
                break;
            default:
                BinaryPrimitives.WriteUInt64LittleEndian(s, v);
                break;
        }
    }
}
