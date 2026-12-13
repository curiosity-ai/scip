using System.Buffers.Binary;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using Name = ScipSharp.Tenet.Kernel.Name;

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
    public IrInterpreter(IrLibrary library)
    {
        this.library = library;
        Host.Apply = (f, args) => Apply(f, args);
        Host.Call = (fn, args) => Call(fn, args);
        Host.State = new();
        if (Version.TryParse(library.LeanVersion.Split('-', '+')[0], out Version? v))
        {
            Host.LeanVersion = v;
        }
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

    internal sealed class Boxed(Callable inner, Param[] ps) : Callable(inner.Name.Str("_boxed"), inner.Arity)
    {
        public Callable Inner { get; } = inner;

        public Param[] Params { get; } = ps;
    }

    internal Callable Resolve(Name name)
    {
        if (_callables.TryGetValue(name, out Callable? c))
        {
            return c;
        }
        c = Build(name);
        _callables[name] = c;
        return c;
    }

    private Callable Build(Name name)
    {
        Decl? d = library.Find(name);
        if (d is null && name.LastString == "_boxed")
        {
            Callable inner = Resolve(name.Prefix);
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
                throw new MissingFunctionException($"unknown function '{name}' (not in the IR of {library.ModuleCount} modules)");
        }
    }

    // ------------------------------------------------------------------ calls

    /// <summary>Call <paramref name="fn"/> with owned arguments (for borrowed parameters the caller keeps its reference).</summary>
    public Value Call(Name fn, params Value[] args) => Invoke(Resolve(fn), args);

    public Value Call(string fn, params Value[] args) => Call(Name.Parse(fn), args);

    internal Value Invoke(Callable c, Value[] args)
    {
        switch (c)
        {
            case Function f:
                return f.Decl.Params.Length == 0 ? ClosedTerm(f) : Run(f.Decl, args);
            case Primitive p:
                Calls++;
                return p.Call(args);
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
            Value r = Invoke((Callable)c.Function, callArgs);
            if (args.Length == need)
            {
                return r;
            }
            fn = r;
            args = args[need..];
        }
    }

    // ------------------------------------------------------------------ execution

    private Value Run(FDecl decl, Value[] args)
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
                    if (v.E is FapExpr tail && v.B is RetBody ret && ret.X == v.X && ResolveFap(tail) is Function { Decl.Params.Length: > 0 } next)
                    {
                        args = ArgValues(tail.Args, x);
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
                        int tag = c.XType.IsScalar() || s.Obj is null ? (int)s.Bits : s.Obj.ObjTag;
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
                        BinaryPrimitives.WriteUInt64LittleEndian(o.Scalars.AsSpan(8 * (us.I - o.Objs.Length)), x[us.Y].Bits);
                        b = us.B;
                        break;
                    }
                case SSetBody ss:
                    {
                        var o = x[ss.X].As<CtorObject>();
                        WriteScalar(o.Scalars.AsSpan(8 * (ss.I - o.Objs.Length) + ss.Offset), ss.Ty, x[ss.Y].Bits);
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

    private Callable ResolveFap(FapExpr f) => (Callable)(f.Target ??= Resolve(f.Fn));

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
                    return Value.Of(new CtorObject(c.Info.Cidx, ArgValues(c.Args, x), scalarBytes == 0 ? null : new byte[scalarBytes]));
                }
            case ProjExpr p:
                return x[p.X].As<CtorObject>().Objs[p.I];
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
                return x[ub.X];
            case IsSharedExpr s:
                return Value.Bool(Rc.IsShared(x[s.X]));
            case SProjExpr sp:
                {
                    var o = x[sp.X].As<CtorObject>();
                    return Value.Box(ReadScalar(o.Scalars.AsSpan(8 * (sp.N - o.Objs.Length) + sp.Offset), v.Ty));
                }
            case UProjExpr up:
                {
                    var o = x[up.X].As<CtorObject>();
                    return Value.Box(BinaryPrimitives.ReadUInt64LittleEndian(o.Scalars.AsSpan(8 * (up.I - o.Objs.Length))));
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
                        fields.CopyTo(reused.Objs, 0);
                        if (ru.UpdtHeader)
                        {
                            reused.Tag = ru.Info.Cidx;
                        }
                        return o;
                    }
                    int scalarBytes = 8 * ru.Info.USize + ru.Info.SSize;
                    return Value.Of(new CtorObject(ru.Info.Cidx, fields, scalarBytes == 0 ? null : new byte[scalarBytes]));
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
