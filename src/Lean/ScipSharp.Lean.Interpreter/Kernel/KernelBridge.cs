using System.Runtime.CompilerServices;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using T = ScipSharp.Lean.Kernel;

namespace ScipSharp.Lean.Interpreter.Kernel;

/// <summary>
/// ScipSharp.Lean.Kernel as the kernel of the interpreted Lean frontend: what the C++ kernel does behind <c>lean_add_decl</c>,
/// <c>lean_elab_add_decl</c>, <c>lean_kernel_whnf</c>/<c>is_def_eq</c>/<c>check</c>. A runtime <c>Declaration</c> is converted
/// to the kernel's types and checked in a kernel environment that looks constants up in the Lean <c>Kernel.Environment</c>
/// (<c>lean_environment_find</c>, converted once per runtime <c>ConstantInfo</c> object); the constants the kernel produces are
/// added back with Lean's own <c>lean_environment_add</c>, reusing the declaration's value objects where the C++ kernel
/// does (definitions, theorems, opaques, axioms, inductive types and constructors) and converting the rest (recursors,
/// quotient constants) to runtime objects.
/// Results are <c>Except Kernel.Exception α</c>: <c>error</c> is constructor 0, <c>ok</c> 1. Kernel errors are reported as
/// <c>Kernel.Exception.other msg</c> (constructor 12) with the kernel's message, except unknown constants and duplicate names.
/// </summary>
public sealed class KernelBridge(IrInterpreter interpreter)
{
    private readonly ConditionalWeakTable<LeanObject, T.ConstantInfo> _constants = new();
    private readonly ConditionalWeakTable<LeanObject, T.Name> _names = new();
    private readonly Dictionary<T.Name, Value> _runtimeNames = new();
    private readonly string _version = interpreter.Library.LeanVersion;

    /// <summary>Declarations checked (statistics).</summary>
    public long Checked { get; private set; }

    // ------------------------------------------------------------------ runtime → kernel

    public T.Name Name(Value n)
    {
        if (n.Obj is not { } o)
        {
            return T.Name.Anonymous;
        }
        if (_names.TryGetValue(o, out T.Name? done))
        {
            return done;
        }
        T.Name r = Marshal.ToName(n);
        _names.AddOrUpdate(o, r);
        return r;
    }

    private T.Name[] Names(Value list)
    {
        var r = new List<T.Name>();
        for (Value l = list; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            r.Add(Name(cons.Objs[0]));
        }
        return [.. r];
    }

    public T.Level Level(Value l)
    {
        if (l.Obj is not CtorObject c)
        {
            return T.Level.Zero;
        }
        return c.Tag switch
        {
            Exprs.LSucc => T.Level.Succ(Level(c.Objs[0])),
            Exprs.LMax => T.Level.MaxRaw(Level(c.Objs[0]), Level(c.Objs[1])),
            Exprs.LIMax => T.Level.IMaxRaw(Level(c.Objs[0]), Level(c.Objs[1])),
            Exprs.LParam => T.Level.Param(Name(c.Objs[0])),
            _ => throw new T.KernelException("declaration has universe level metavariables"),
        };
    }

    /// <summary>Free variables met while converting (for <c>kernel_whnf</c> and friends): runtime <c>FVarId</c> name ↔ kernel free variable.</summary>
    private sealed class Locals(T.LocalContext lctx, Func<Value, T.Expr> declare)
    {
        public readonly T.LocalContext Context = lctx;
        public readonly Dictionary<T.Name, T.Expr> ByName = new();
        public readonly Dictionary<T.FVarId, Value> Back = new();
        public readonly Func<Value, T.Expr> Declare = declare;
    }

    public T.Expr Expr(Value e) => Expr(e, new Dictionary<object, T.Expr>(ReferenceEqualityComparer.Instance), null);

    private T.Expr Expr(Value e, Dictionary<object, T.Expr> cache, Locals? locals)
    {
        var c = e.As<CtorObject>();
        if (cache.TryGetValue(c, out T.Expr? done))
        {
            return done;
        }
        RuntimeHelpers.EnsureSufficientExecutionStack();
        T.Expr r = c.Tag switch
        {
            ExprPrims.BVar => T.Expr.BVar((int)c.Objs[0].Bits),
            ExprPrims.FVar => locals is null ? throw new T.KernelException("declaration has free variables") : locals.Declare(e),
            ExprPrims.MVar => throw new T.KernelException("declaration has metavariables"),
            ExprPrims.Sort => T.Expr.Sort(Level(c.Objs[0])),
            ExprPrims.Const => T.Expr.Const(Name(c.Objs[0]), LevelList(c.Objs[1])),
            ExprPrims.App => T.Expr.App(Expr(c.Objs[0], cache, locals), Expr(c.Objs[1], cache, locals)),
            ExprPrims.Lam => T.Expr.Lam(Name(c.Objs[0]), Expr(c.Objs[1], cache, locals), Expr(c.Objs[2], cache, locals), (T.BinderInfo)c.Scalars![8]),
            ExprPrims.ForallE => T.Expr.Pi(Name(c.Objs[0]), Expr(c.Objs[1], cache, locals), Expr(c.Objs[2], cache, locals), (T.BinderInfo)c.Scalars![8]),
            ExprPrims.LetE => T.Expr.Let(Name(c.Objs[0]), Expr(c.Objs[1], cache, locals), Expr(c.Objs[2], cache, locals), Expr(c.Objs[3], cache, locals), c.Scalars![8] != 0),
            ExprPrims.Lit => c.Objs[0].As<CtorObject>() is var lit && lit.Tag == 0 ? T.Expr.NatLit(lit.Objs[0].AsNat) : T.Expr.StrLit(lit.Objs[0].As<StringObject>().ToString()),
            ExprPrims.MData => Expr(c.Objs[1], cache, locals), // metadata is invisible to the kernel
            ExprPrims.Proj => T.Expr.Proj(Name(c.Objs[0]), checked((int)c.Objs[1].AsNat), Expr(c.Objs[2], cache, locals)),
            _ => throw new InvalidOperationException($"not an Expr: constructor {c.Tag}"),
        };
        cache[c] = r;
        return r;
    }

    private T.Level[] LevelList(Value list)
    {
        var r = new List<T.Level>();
        for (Value l = list; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            r.Add(Level(cons.Objs[0]));
        }
        return [.. r];
    }

    private static int Nat(Value n) => checked((int)n.AsNat);

    private static bool Flag(CtorObject c, int i) => c.Scalars![i] != 0;

    /// <summary>A runtime <c>ConstantInfo</c> (constructor = kind, field 0 = the value structure, whose field 0 is the <c>ConstantVal</c>) in the kernel's form.</summary>
    public T.ConstantInfo ConstantInfo(Value ci)
    {
        var info = ci.As<CtorObject>();
        if (_constants.TryGetValue(info, out T.ConstantInfo? done))
        {
            return done;
        }
        var val = info.Objs[0].As<CtorObject>();
        var cv = val.Objs[0].As<CtorObject>(); // ConstantVal: [name, levelParams, type]
        T.Name name = Name(cv.Objs[0]);
        T.Name[] lps = Names(cv.Objs[1]);
        var cache = new Dictionary<object, T.Expr>(ReferenceEqualityComparer.Instance);
        T.Expr type = Expr(cv.Objs[2], cache, null);
        T.ConstantInfo r = info.Tag switch
        {
            0 => new T.AxiomInfo(name, lps, type, Flag(val, 0)),
            1 => new T.DefinitionInfo(name, lps, type, Expr(val.Get(1), cache, null), Hints(val.Objs[2]), (T.DefinitionSafety)val.Scalars![0], Names(val.Objs[3])),
            2 => new T.TheoremInfo(name, lps, type, Expr(val.Get(1), cache, null), Names(val.Objs[2])),
            3 => new T.OpaqueInfo(name, lps, type, Expr(val.Get(1), cache, null), Flag(val, 0), Names(val.Objs[2])),
            4 => new T.QuotInfo(name, lps, type, (T.QuotKind)val.Scalars![0]),
            5 => new T.InductiveInfo(name, lps, type, Nat(val.Objs[1]), Nat(val.Objs[2]), Names(val.Objs[3]), Names(val.Objs[4]), Nat(val.Objs[5]),
                isRec: Flag(val, 0), isUnsafe: Flag(val, 1), isReflexive: Flag(val, 2)),
            6 => new T.ConstructorInfo(name, lps, type, Name(val.Objs[1]), Nat(val.Objs[2]), Nat(val.Objs[3]), Nat(val.Objs[4]), Flag(val, 0)),
            7 => new T.RecursorInfo(name, lps, type, Names(val.Objs[1]), Nat(val.Objs[2]), Nat(val.Objs[3]), Nat(val.Objs[4]), Nat(val.Objs[5]),
                Rules(val.Objs[6], cache), k: Flag(val, 0), isUnsafe: Flag(val, 1)),
            _ => throw new InvalidOperationException($"not a ConstantInfo: constructor {info.Tag}"),
        };
        _constants.AddOrUpdate(info, r);
        return r;
    }

    private T.RecursorRule[] Rules(Value list, Dictionary<object, T.Expr> cache)
    {
        var r = new List<T.RecursorRule>();
        for (Value l = list; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            var rule = cons.Objs[0].As<CtorObject>(); // [ctor, nfields, rhs]
            r.Add(new T.RecursorRule(Name(rule.Objs[0]), Nat(rule.Objs[1]), Expr(rule.Objs[2], cache, null)));
        }
        return [.. r];
    }

    /// <summary><c>ReducibilityHints</c>: <c>opaque</c> (scalar 0), <c>abbrev</c> (scalar 1), <c>regular h</c> (constructor 2, a 4-byte height).</summary>
    private static T.ReducibilityHints Hints(Value h) => h.Obj switch
    {
        null => h.Bits == 0 ? T.ReducibilityHints.Opaque : T.ReducibilityHints.Abbrev,
        CtorObject c => T.ReducibilityHints.Regular(BitConverter.ToUInt32(c.Scalars)),
        _ => throw new InvalidOperationException("not ReducibilityHints"),
    };

    /// <summary>A runtime <c>Declaration</c> in the kernel's form: axiomDecl 0, defnDecl 1, thmDecl 2, opaqueDecl 3, quotDecl (scalar 4), mutualDefnDecl 5, inductDecl 6.</summary>
    public T.Declaration Declaration(Value decl)
    {
        if (decl.Obj is null)
        {
            return new T.QuotDecl();
        }
        var d = decl.As<CtorObject>();
        var cache = new Dictionary<object, T.Expr>(ReferenceEqualityComparer.Instance);
        switch (d.Tag)
        {
            case 0:
                {
                    var (name, lps, type, val) = Head(d.Objs[0], cache);
                    return new T.AxiomDecl(name, lps, type, Flag(val, 0));
                }
            case 1:
                return Definition(d.Objs[0], cache);
            case 2:
                {
                    var (name, lps, type, val) = Head(d.Objs[0], cache);
                    return new T.TheoremDecl(name, lps, type, Expr(val.Get(1), cache, null), Names(val.Objs[2]));
                }
            case 3:
                {
                    var (name, lps, type, val) = Head(d.Objs[0], cache);
                    return new T.OpaqueDecl(name, lps, type, Expr(val.Get(1), cache, null), Flag(val, 0), Names(val.Objs[2]));
                }
            case 5:
                {
                    var defs = new List<T.DefinitionDecl>();
                    for (Value l = d.Objs[0]; l.Obj is CtorObject cons; l = cons.Objs[1])
                    {
                        defs.Add(Definition(cons.Objs[0], cache));
                    }
                    return new T.MutualDefinitionDecl([.. defs]);
                }
            case 6:
                {
                    var types = new List<T.InductiveType>();
                    for (Value l = d.Objs[2]; l.Obj is CtorObject cons; l = cons.Objs[1])
                    {
                        var it = cons.Objs[0].As<CtorObject>(); // InductiveType: [name, type, ctors]
                        var ctors = new List<T.Constructor>();
                        for (Value k = it.Objs[2]; k.Obj is CtorObject kc; k = kc.Objs[1])
                        {
                            var ctor = kc.Objs[0].As<CtorObject>(); // Constructor: [name, type]
                            ctors.Add(new T.Constructor(Name(ctor.Objs[0]), Expr(ctor.Objs[1], cache, null)));
                        }
                        types.Add(new T.InductiveType(Name(it.Objs[0]), Expr(it.Objs[1], cache, null), [.. ctors]));
                    }
                    return new T.InductiveDecl(Names(d.Objs[0]), Nat(d.Objs[1]), [.. types], d.Scalars![0] != 0);
                }
            default:
                throw new InvalidOperationException($"not a Declaration: constructor {d.Tag}");
        }
    }

    private (T.Name, T.Name[], T.Expr, CtorObject) Head(Value valObj, Dictionary<object, T.Expr> cache)
    {
        var val = valObj.As<CtorObject>();
        var cv = val.Objs[0].As<CtorObject>();
        return (Name(cv.Objs[0]), Names(cv.Objs[1]), Expr(cv.Objs[2], cache, null), val);
    }

    private T.DefinitionDecl Definition(Value valObj, Dictionary<object, T.Expr> cache)
    {
        var (name, lps, type, val) = Head(valObj, cache);
        return new T.DefinitionDecl(name, lps, type, Expr(val.Get(1), cache, null), Hints(val.Objs[2]), (T.DefinitionSafety)val.Scalars![0], Names(val.Objs[3]));
    }

    // ------------------------------------------------------------------ kernel → runtime

    public Value RName(T.Name n)
    {
        if (n.IsAnonymous)
        {
            return Value.Box(0);
        }
        if (_runtimeNames.TryGetValue(n, out Value v))
        {
            return v;
        }
        v = Marshal.FromName(n);
        Rc.MarkPersistent(v);
        _runtimeNames[n] = v;
        return v;
    }

    private static Value List(IEnumerable<Value> items)
    {
        Value r = Value.Box(0);
        foreach (Value x in items.Reverse())
        {
            r = Value.Of(new CtorObject(1, [x, r]));
        }
        return r;
    }

    private Value RNames(IEnumerable<T.Name> names) => List(names.Select(RName));

    public Value RLevel(T.Level l) => l switch
    {
        T.ZeroLevel => Exprs.LevelZero(),
        T.SuccLevel s => Exprs.LevelSucc(RLevel(s.Of)),
        T.MaxLevel m => Exprs.LevelMax(RLevel(m.Lhs), RLevel(m.Rhs)),
        T.IMaxLevel m => Exprs.LevelIMax(RLevel(m.Lhs), RLevel(m.Rhs)),
        T.ParamLevel p => Exprs.LevelParam(RName(p.Name)),
        _ => throw new InvalidOperationException("unknown level " + l),
    };

    public Value RExpr(T.Expr e) => RExpr(e, new Dictionary<T.Expr, Value>(ReferenceEqualityComparer.Instance), null);

    private Value RExpr(T.Expr e, Dictionary<T.Expr, Value> cache, Locals? locals)
    {
        if (cache.TryGetValue(e, out Value done))
        {
            return done;
        }
        RuntimeHelpers.EnsureSufficientExecutionStack();
        Value r = e switch
        {
            T.BVarExpr b => Exprs.BVar((ulong)b.Idx),
            T.FVarExpr f => locals is not null && locals.Back.TryGetValue(f.Id, out Value fv) ? fv : throw new InvalidOperationException("free variable from the kernel"),
            T.SortExpr s => Exprs.Sort(RLevel(s.Level)),
            T.ConstExpr k => Exprs.Const(RName(k.Name), List(k.Levels.Select(RLevel))),
            T.AppExpr a => Exprs.App(RExpr(a.Fn, cache, locals), RExpr(a.Arg, cache, locals)),
            T.LamExpr l => Exprs.Lam(RName(l.BinderName), RExpr(l.Domain, cache, locals), RExpr(l.Body, cache, locals), (byte)l.Info),
            T.PiExpr p => Exprs.ForallE(RName(p.BinderName), RExpr(p.Domain, cache, locals), RExpr(p.Body, cache, locals), (byte)p.Info),
            T.LetExpr l => Exprs.LetE(RName(l.Name), RExpr(l.Type, cache, locals), RExpr(l.Value, cache, locals), RExpr(l.Body, cache, locals), l.NonDep),
            T.LitExpr { Value: T.NatLiteral n } => Exprs.Lit(Value.Of(new CtorObject(0, [Value.Nat(n.Value)]))),
            T.LitExpr { Value: T.StrLiteral s } => Exprs.Lit(Value.Of(new CtorObject(1, [Value.Of(StringObject.From(s.Value))]))),
            T.ProjExpr p => Exprs.Proj(RName(p.StructName), Value.Box((ulong)p.Idx), RExpr(p.Struct, cache, locals)),
            _ => throw new InvalidOperationException("unknown expression " + e),
        };
        cache[e] = r;
        return r;
    }

    /// <summary>
    /// A constant the kernel derived, as a runtime <c>ConstantInfo</c>, built with Lean's exported constructors (<c>lean_mk_*_val</c>).
    /// <paramref name="types"/> holds the declaration's own runtime type objects by name, reused as the C++ kernel does.
    /// </summary>
    private Value RConstantInfo(T.ConstantInfo ci, Dictionary<T.Name, Value> types)
    {
        var cache = new Dictionary<T.Expr, Value>(ReferenceEqualityComparer.Instance);
        Value name = RName(ci.Name);
        Value lps = RNames(ci.LevelParams);
        Value type = types.TryGetValue(ci.Name, out Value own) ? own : RExpr(ci.Type, cache, null);
        Value N(int n) => Value.Box((ulong)n);
        switch (ci)
        {
            case T.InductiveInfo i:
                return Value.Of(new CtorObject(5, [interpreter.Call("Lean.mkInductiveValEx", name, lps, type, N(i.NumParams), N(i.NumIndices), RNames(i.All), RNames(i.Ctors),
                    N(i.NumNested), Value.Bool(i.IsRec), Value.Bool(i.IsUnsafe), Value.Bool(i.IsReflexive))]));
            case T.ConstructorInfo k:
                return Value.Of(new CtorObject(6, [interpreter.Call("Lean.mkConstructorValEx", name, lps, type, RName(k.Induct), N(k.Cidx), N(k.NumParams), N(k.NumFields), Value.Bool(k.IsUnsafe))]));
            case T.RecursorInfo r:
                {
                    Value rules = List(r.Rules.Select(rule => Value.Of(new CtorObject(0, [RName(rule.Ctor), N(rule.NumFields), RExpr(rule.Rhs, cache, null)]))));
                    return Value.Of(new CtorObject(7, [interpreter.Call("Lean.mkRecursorValEx", name, lps, type, RNames(r.All), N(r.NumParams), N(r.NumIndices), N(r.NumMotives), N(r.NumMinors),
                        rules, Value.Bool(r.K), Value.Bool(r.IsUnsafe))]));
                }
            case T.QuotInfo q:
                return Value.Of(new CtorObject(4, [interpreter.Call("Lean.mkQuotValEx", name, lps, type, Value.Box((ulong)q.Kind))]));
            default:
                throw new InvalidOperationException($"unexpected derived constant {ci.KindName} {ci.Name}");
        }
    }

    // ------------------------------------------------------------------ the kernel entry points

    private static Value Ok(Value v) => Value.Of(new CtorObject(1, [v]));

    /// <summary>
    /// A failed <c>addDecl</c> as Lean's <c>Kernel.Exception</c>: structured where the kernel says what went wrong (Lean then prints
    /// it itself, pretty-printing the terms in the checker's local context), <c>deterministicTimeout</c> when out of fuel,
    /// <c>other msg</c> for the rest. Metavariables and free variables are found while converting the declaration.
    /// </summary>
    private Value DeclError(T.KernelException e, Value kenv, Value decl)
    {
        if (e is T.DeterministicTimeoutException)
        {
            return Value.Of(new CtorObject(0, [Value.Box(13)])); // deterministicTimeout (nullary)
        }
        Value Env()
        {
            Rc.Inc(kenv);
            return kenv;
        }
        if (e.Message is "declaration has metavariables" or "declaration has universe level metavariables" or "declaration has free variables"
            && DeclNameAndType(decl) is var (name, type))
        {
            int tag = e.Message.Contains("free", StringComparison.Ordinal) ? 4 : 3; // declHasFVars / declHasMVars
            return Value.Of(new CtorObject(0, [Value.Of(new CtorObject(tag, [Env(), name, type]))]));
        }
        if (e.Error is not { } err)
        {
            return Error(e, kenv);
        }
        try
        {
            var (lctx, locals) = RuntimeLocalContext(err.Lctx);
            var cache = new Dictionary<T.Expr, Value>(ReferenceEqualityComparer.Instance);
            Value X(int i) => RExpr(err.Exprs[i], cache, locals);
            Value N() => RName(err.Name!);
            Value[] fields = err.Kind switch
            {
                T.KernelErrorKind.UnknownConstant or T.KernelErrorKind.AlreadyDeclared => [Env(), N()],
                T.KernelErrorKind.DeclTypeMismatch => [Env(), Own(decl), X(0)],
                T.KernelErrorKind.DeclHasMVars or T.KernelErrorKind.DeclHasFVars or T.KernelErrorKind.ThmTypeIsNotProp => [Env(), N(), X(0)],
                T.KernelErrorKind.FunExpected or T.KernelErrorKind.TypeExpected or T.KernelErrorKind.InvalidProj => [Env(), lctx, X(0)],
                T.KernelErrorKind.LetTypeMismatch => [Env(), lctx, N(), X(0), X(1)],
                T.KernelErrorKind.ExprTypeMismatch => [Env(), lctx, X(0), X(1)],
                T.KernelErrorKind.AppTypeMismatch => [Env(), lctx, X(0), X(1), X(2)],
                _ => throw new InvalidOperationException(),
            };
            return Value.Of(new CtorObject(0, [Value.Of(new CtorObject((int)err.Kind, fields))]));
        }
        catch (InvalidOperationException)
        {
            return Error(e, kenv); // a term the bridge cannot express (a free variable outside the context): the plain message
        }
    }

    private static Value Own(Value v)
    {
        Rc.Inc(v);
        return v;
    }

    /// <summary>The name and type of a runtime <c>Declaration</c>'s (first) constant.</summary>
    private static (Value Name, Value Type)? DeclNameAndType(Value decl)
    {
        if (decl.Obj is not CtorObject d)
        {
            return null;
        }
        CtorObject? cval = d.Tag switch
        {
            0 or 1 or 2 or 3 or 4 => d.Objs[0].As<CtorObject>().Objs[0].As<CtorObject>(),                               // xxxVal.toConstantVal
            5 => d.Objs[0].Obj is CtorObject cons ? cons.Objs[0].As<CtorObject>().Objs[0].As<CtorObject>() : null,         // mutualDefnDecl: first
            _ => null,
        };
        if (cval is not null)
        {
            return (Own(cval.Objs[0]), Own(cval.Objs[2]));
        }
        if (d.Tag == 6 && d.Objs[2].Obj is CtorObject types && types.Objs[0].As<CtorObject>() is var ind) // inductDecl lps nparams types: InductiveType [name, type, ctors]
        {
            return (Own(ind.Objs[0]), Own(ind.Objs[1]));
        }
        return null;
    }

    /// <summary>
    /// The checker's local context as a runtime <c>LocalContext</c> (<c>LocalContext.mkLocalDecl</c>/<c>mkLetDecl</c>), its free
    /// variables named <c>_kernel_fresh.n</c> as the C++ kernel names them, so Lean can print terms that mention them.
    /// </summary>
    private (Value Lctx, Locals Locals) RuntimeLocalContext(T.LocalContext? tl)
    {
        var locals = new Locals(tl ?? new T.LocalContext(), _ => throw new InvalidOperationException());
        Value lctx = interpreter.Call("Lean.LocalContext.empty");
        if (tl is null)
        {
            return (lctx, locals);
        }
        var cache = new Dictionary<T.Expr, Value>(ReferenceEqualityComparer.Instance);
        int n = 0;
        foreach (T.LocalDecl ld in tl.Decls)
        {
            Value id = Marshal.Name("_kernel_fresh." + n++);
            Value type = RExpr(ld.Type, cache, locals);
            lctx = ld.Value is { } v
                ? interpreter.Call("Lean.LocalContext.mkLetDecl", lctx, id, RName(ld.UserName), type, RExpr(v, cache, locals), Value.Bool(false), Value.Box(0))
                : interpreter.Call("Lean.LocalContext.mkLocalDecl", lctx, id, RName(ld.UserName), type, Value.Box((ulong)ld.Info), Value.Box(0));
            Rc.Inc(id);
            locals.Back[ld.Id] = Exprs.FVar(id);
        }
        return (lctx, locals);
    }

    private Value Error(T.KernelException e, Value kenv)
    {
        string msg = e.Message;
        // `(kernel) unknown constant`/`already declared` come with their own constructors; everything else is `other msg`
        return Value.Of(new CtorObject(0, [Value.Of(new CtorObject(12, [Value.Of(StringObject.From(msg))]))]));
    }

    private T.Environment KernelEnv(Value kenv)
    {
        var env = new T.Environment { TrustPrimitiveNames = true }; // Lean's kernel shortcuts Nat/String primitives by name
        env.UseRulesOf(_version);
        Rc.Inc(kenv);
        if (interpreter.Call("_private.Lean.Environment.0.Lean.Kernel.Environment.isQuotInit", kenv).AsBool)
        {
            env.MarkQuotInitialized();
        }
        env.SetResolver(n =>
        {
            Rc.Inc(kenv);
            Value r = interpreter.Call("Lean.Kernel.Environment.find?", kenv, RName(n));
            return r.Obj is CtorObject { Tag: 1 } some ? ConstantInfo(some.Objs[0]) : null;
        });
        return env;
    }

    /// <summary><c>Kernel.Environment.addDeclCore env maxHeartbeats maxRecDepth decl cancelTk?</c>: check and add.</summary>
    public Value AddDecl(Value kenv, Value decl, bool check)
    {
        try
        {
            return Ok(AddDeclCore(kenv, decl, check));
        }
        catch (T.KernelException e)
        {
            return DeclError(e, kenv, decl);
        }
    }

    private Value AddDeclCore(Value kenv, Value decl, bool check)
    {
        T.Declaration d = Declaration(decl);
        T.Environment env = KernelEnv(kenv).CreateChild();
        env.Add(d, check);
        Checked++;
        // the declaration's own objects, reused where the C++ kernel reuses them
        var types = new Dictionary<T.Name, Value>();
        var infos = new Dictionary<T.Name, Value>();
        if (decl.Obj is CtorObject dc)
        {
            switch (dc.Tag)
            {
                case 0 or 1 or 2 or 3:
                    {
                        var val = dc.Objs[0].As<CtorObject>();
                        infos[Name(val.Objs[0].As<CtorObject>().Objs[0])] = Value.Of(new CtorObject(dc.Tag, [dc.Objs[0]]));
                        break;
                    }
                case 5:
                    for (Value l = dc.Objs[0]; l.Obj is CtorObject cons; l = cons.Objs[1])
                    {
                        var val = cons.Objs[0].As<CtorObject>();
                        infos[Name(val.Objs[0].As<CtorObject>().Objs[0])] = Value.Of(new CtorObject(1, [cons.Objs[0]]));
                    }
                    break;
                case 6:
                    for (Value l = dc.Objs[2]; l.Obj is CtorObject cons; l = cons.Objs[1])
                    {
                        var it = cons.Objs[0].As<CtorObject>();
                        types[Name(it.Objs[0])] = it.Objs[1];
                        for (Value k = it.Objs[2]; k.Obj is CtorObject kc; k = kc.Objs[1])
                        {
                            var ctor = kc.Objs[0].As<CtorObject>();
                            types[Name(ctor.Objs[0])] = ctor.Objs[1];
                        }
                    }
                    break;
            }
        }
        Value result = kenv;
        Rc.Inc(result);
        foreach (T.ConstantInfo ci in env.OwnConstants)
        {
            Value info = infos.TryGetValue(ci.Name, out Value own) ? own : RConstantInfo(ci, types);
            Rc.Inc(info);
            result = interpreter.Call("_private.Lean.Environment.0.Lean.Kernel.Environment.add", result, info);
        }
        if (decl.Obj is null)
        {
            result = interpreter.Call("_private.Lean.Environment.0.Lean.Kernel.Environment.markQuotInit", result);
        }
        return result;
    }

    /// <summary><c>lean_elab_add_decl</c>: the same on a <c>Lean.Environment</c>, through its kernel environment.</summary>
    public Value ElabAddDecl(Value env, Value decl, bool check)
    {
        Rc.Inc(env);
        Value kenv = interpreter.Call("Lean.Environment.toKernelEnv", env);
        try
        {
            Value newKenv = AddDeclCore(kenv, decl, check);
            Rc.Inc(env);
            const string update = "_private.Lean.Environment.0.Lean.Environment.updateBaseAfterKernelAdd";
            if (interpreter.ArityOf(update) == 3)
            {
                // Lean 4.35 also takes the declaration (to register constants the old code generator added)
                Rc.Inc(decl);
                return Ok(interpreter.Call(update, env, newKenv, decl));
            }
            return Ok(interpreter.Call(update, env, newKenv));
        }
        catch (T.KernelException e)
        {
            return DeclError(e, kenv, decl);
        }
    }

    /// <summary>
    /// <c>mkCasesOnImp env declName</c>: the <c>casesOn</c> definition of an inductive type as a runtime <c>Declaration</c>
    /// (<c>defnDecl</c>, built with Lean's <c>lean_mk_definition_val</c>), or a kernel error.
    /// </summary>
    public Value MkCasesOn(Value kenv, Value declName)
    {
        try
        {
            T.DefinitionDecl d = CasesOn.Make(KernelEnv(kenv), Name(declName));
            Value hints = Value.Box(1); // abbrev
            Value val = interpreter.Call("Lean.mkDefinitionValEx", RName(d.Name), RNames(d.LevelParams), RExpr(d.Type), RExpr(d.Value), hints,
                Value.Box((ulong)d.Safety), RNames(d.All));
            return Ok(Value.Of(new CtorObject(1, [val])));
        }
        catch (T.KernelException e)
        {
            return Error(e, kenv);
        }
    }

    /// <summary>A kernel type checker over a <c>Lean.Environment</c> and <c>LocalContext</c> (free variables declared as met).</summary>
    private (T.TypeChecker, Func<Value, T.Expr>, Func<T.Expr, Value>) Checker(Value env, Value lctx)
    {
        Rc.Inc(env);
        T.Environment tenv = KernelEnv(interpreter.Call("Lean.Environment.toKernelEnv", env));
        var tl = new T.LocalContext();
        var cache = new Dictionary<object, T.Expr>(ReferenceEqualityComparer.Instance);
        Locals? locals = null;
        locals = new Locals(tl, fvar =>
        {
            T.Name id = Name(Exprs.Field(fvar, 0));
            if (locals!.ByName.TryGetValue(id, out T.Expr? known))
            {
                return known;
            }
            Rc.Inc(lctx);
            Value found = interpreter.Call("Lean.LocalContext.find?", lctx, Exprs.Field(fvar, 0));
            if (found.Obj is not CtorObject { Tag: 1 } some)
            {
                throw new T.KernelException($"unknown free variable {id}");
            }
            var ld = some.Objs[0].As<CtorObject>(); // cdecl 0 [index, fvarId, userName, type] / ldecl 1 [index, fvarId, userName, type, value]
            T.Expr type = Expr(ld.Objs[3], cache, locals);
            T.Expr fv = ld.Tag == 1 ? tl.MkLetDecl(Name(ld.Objs[2]), type, Expr(ld.Objs[4], cache, locals)) : tl.MkLocalDecl(Name(ld.Objs[2]), type);
            locals.ByName[id] = fv;
            locals.Back[((T.FVarExpr)fv).Id] = fvar;
            return fv;
        });
        var rcache = new Dictionary<T.Expr, Value>(ReferenceEqualityComparer.Instance);
        return (new T.TypeChecker(tenv, tl), e => Expr(e, cache, locals), t => RExpr(t, rcache, locals));
    }

    public Value Whnf(Value env, Value lctx, Value e)
    {
        try
        {
            var (tc, to, back) = Checker(env, lctx);
            return Ok(back(tc.Whnf(to(e))));
        }
        catch (T.KernelException x)
        {
            return Error(x, env);
        }
    }

    public Value IsDefEq(Value env, Value lctx, Value a, Value b)
    {
        try
        {
            var (tc, to, _) = Checker(env, lctx);
            return Ok(Value.Bool(tc.IsDefEq(to(a), to(b))));
        }
        catch (T.KernelException x)
        {
            return Error(x, env);
        }
    }

    public Value Check(Value env, Value lctx, Value e)
    {
        try
        {
            var (tc, to, back) = Checker(env, lctx);
            return Ok(back(tc.Check(to(e))));
        }
        catch (T.KernelException x)
        {
            return Error(x, env);
        }
    }
}
