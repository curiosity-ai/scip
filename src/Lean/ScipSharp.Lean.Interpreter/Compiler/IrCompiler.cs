using System.Reflection;
using System.Reflection.Emit;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using Name = ScipSharp.Lean.Kernel.Name;

namespace ScipSharp.Lean.Interpreter.Compiler;

/// <summary>What a compiled function closes over: the interpreter it calls back into and its constants.</summary>
public sealed class CompiledBody
{
    public required IrInterpreter Interp;
    public required object[] Consts;
    public required Value[] Values;
}

/// <summary>
/// Tier 1: compiles a Lean IR function (<see cref="FDecl"/>) to a <see cref="DynamicMethod"/>. Variables become IL locals,
/// join points labels, <c>case</c> a test on the tag, and a call to the function itself in tail position a branch back to
/// its start (Lean's loops). Calls are bound when the function is compiled: to another function through its
/// <see cref="FuncStub"/> (typed parameters, no argument array; the stub interprets until its target is compiled), to a
/// primitive with the arguments in a stack buffer, anything else through the interpreter. Other calls in tail position
/// are ordinary calls (an IL <c>tail.</c> prefix goes through slow helper stubs on CoreCLR); interpreted threads run on
/// large stacks. Every operation is one of <see cref="CompiledOps"/> or the interpreter's own entry points, so compiled
/// and interpreted code are interchangeable. The per-arity plumbing is generated (<c>tools/lean/gen-arity.py</c>).
/// </summary>
public static class IrCompiler
{
    /// <summary>
    /// Compile <paramref name="decl"/>: a typed entry (<c>LeanFn<i>n</i></c>, for 1 to <see cref="Arity.MaxDirect"/> parameters)
    /// and the array entry <see cref="IrInterpreter"/> calls; null if it uses something the compiler does not handle (it
    /// then stays interpreted).
    /// </summary>
    public static (Delegate? Typed, Func<Value[], Value> Array)? Compile(IrInterpreter interp, FDecl decl, bool allowSelfLoop)
    {
        try
        {
            int n = decl.Params.Length;
            bool typed = n is >= 1 and <= Arity.MaxDirect;
            var e = new Emitter(interp, decl, allowSelfLoop, typed);
            DynamicMethod dm = e.Emit();
            var body = new CompiledBody { Interp = interp, Consts = [.. e.Consts], Values = [.. e.Values] };
            if (typed)
            {
                Delegate d = dm.CreateDelegate(Arity.Delegates[n], body);
                return (d, Arity.Adapt(d, n));
            }
            return (null, (Func<Value[], Value>)dm.CreateDelegate(typeof(Func<Value[], Value>), body));
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    private static readonly FieldInfo FInterp = typeof(CompiledBody).GetField(nameof(CompiledBody.Interp))!;
    private static readonly FieldInfo FConsts = typeof(CompiledBody).GetField(nameof(CompiledBody.Consts))!;
    private static readonly FieldInfo FValues = typeof(CompiledBody).GetField(nameof(CompiledBody.Values))!;
    private static readonly MethodInfo MBox = typeof(Value).GetMethod(nameof(Value.Box))!;
    private static readonly MethodInfo MBox0 = Op(nameof(CompiledOps.Box0));
    private static readonly MethodInfo MInc = typeof(Rc).GetMethod(nameof(Rc.Inc))!;
    private static readonly MethodInfo MDec = typeof(Rc).GetMethod(nameof(Rc.Dec))!;
    private static readonly MethodInfo MInvokeFap = typeof(IrInterpreter).GetMethod(nameof(IrInterpreter.InvokeFap))!;
    private static readonly MethodInfo MMakePap = typeof(IrInterpreter).GetMethod(nameof(IrInterpreter.MakePap))!;
    private static readonly MethodInfo MApply = typeof(IrInterpreter).GetMethod(nameof(IrInterpreter.ApplyArray))!;
    private static readonly MethodInfo?[] MApplyN = [null, .. Enumerable.Range(1, 4).Select(k => typeof(IrInterpreter).GetMethod("Apply" + k)!)];
    private static readonly MethodInfo MClosed = typeof(IrInterpreter).GetMethod(nameof(IrInterpreter.InvokeNullary))!;
    private static readonly FieldInfo FDirect = typeof(FuncStub).GetField(nameof(FuncStub.Direct))!;
    private static readonly MethodInfo[] MCallPrim = [.. Enumerable.Range(0, Arity.MaxPrimitive + 1).Select(k => typeof(Arity).GetMethod("Call" + k)!)];

    /// <summary>The width in bits of a scalar field of IR type <paramref name="ty"/> (the specialized SProj/SSet to call).</summary>
    private static int ScalarWidth(IrType ty) => ty switch
    {
        IrType.UInt8 => 8,
        IrType.UInt16 => 16,
        IrType.UInt32 or IrType.Float32 => 32,
        _ => 64,
    };

    private static MethodInfo Op(string name) => typeof(CompiledOps).GetMethod(name) ?? throw new MissingMethodException(name);

    private sealed class Emitter(IrInterpreter interp, FDecl decl, bool allowSelfLoop, bool typed)
    {
        public readonly List<object> Consts = [];
        public readonly List<Value> Values = [];
        private ILGenerator _il = null!;
        private readonly LocalBuilder?[] _vars = new LocalBuilder?[decl.MaxVar + 1];
        private readonly Dictionary<int, (Label Label, Param[] Xs)> _jps = new();
        private Label _start;
        private LocalBuilder? _tag;

        public DynamicMethod Emit()
        {
            Type[] ps = typed
                ? [typeof(CompiledBody), .. Enumerable.Repeat(typeof(Value), decl.Params.Length)]
                : [typeof(CompiledBody), typeof(Value[])];
            var dm = new DynamicMethod("lean:" + decl.Name, typeof(Value), ps, typeof(IrCompiler).Module, skipVisibility: true);
            _il = dm.GetILGenerator();
            for (int i = 0; i < decl.Params.Length; i++)
            {
                if (typed)
                {
                    _il.Emit(OpCodes.Ldarg, (short)(i + 1));
                }
                else
                {
                    _il.Emit(OpCodes.Ldarg_1);
                    _il.Emit(OpCodes.Ldc_I4, i);
                    _il.Emit(OpCodes.Ldelem, typeof(Value));
                }
                _il.Emit(OpCodes.Stloc, Var(decl.Params[i].X));
            }
            _start = _il.DefineLabel();
            _il.MarkLabel(_start);
            EmitBody(decl.Body);
            return dm;
        }

        private LocalBuilder Var(int x) => _vars[x] ??= _il.DeclareLocal(typeof(Value));

        private void LoadVar(int x)
        {
            if (x < 0)
            {
                _il.Emit(OpCodes.Call, MBox0); // an erased argument
            }
            else
            {
                _il.Emit(OpCodes.Ldloc, Var(x));
            }
        }

        private void LoadConst(object o, Type t)
        {
            int k = Consts.Count;
            Consts.Add(o);
            _il.Emit(OpCodes.Ldarg_0);
            _il.Emit(OpCodes.Ldfld, FConsts);
            _il.Emit(OpCodes.Ldc_I4, k);
            _il.Emit(OpCodes.Ldelem_Ref);
            // no castclass: the constant is of type t by construction, and .NET does not verify dynamic methods' IL
            _ = t;
        }

        private void LoadValueConst(Value v)
        {
            if (v.Obj is null)
            {
                _il.Emit(OpCodes.Ldc_I8, (long)v.Bits);
                _il.Emit(OpCodes.Call, MBox);
                return;
            }
            int k = Values.Count;
            Values.Add(v);
            _il.Emit(OpCodes.Ldarg_0);
            _il.Emit(OpCodes.Ldfld, FValues);
            _il.Emit(OpCodes.Ldc_I4, k);
            _il.Emit(OpCodes.Ldelem, typeof(Value));
        }

        private void LoadInterp()
        {
            _il.Emit(OpCodes.Ldarg_0);
            _il.Emit(OpCodes.Ldfld, FInterp);
        }

        private void LoadArray(int[] args)
        {
            _il.Emit(OpCodes.Ldc_I4, args.Length);
            _il.Emit(OpCodes.Newarr, typeof(Value));
            for (int i = 0; i < args.Length; i++)
            {
                _il.Emit(OpCodes.Dup);
                _il.Emit(OpCodes.Ldc_I4, i);
                LoadVar(args[i]);
                _il.Emit(OpCodes.Stelem, typeof(Value));
            }
        }

        /// <summary>Assign <paramref name="args"/> to <paramref name="xs"/> all at once (an argument may be a parameter being assigned).</summary>
        private void ParallelAssign(int[] args, IReadOnlyList<int> xs)
        {
            var temps = new LocalBuilder[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                LoadVar(args[i]);
                temps[i] = _il.DeclareLocal(typeof(Value));
                _il.Emit(OpCodes.Stloc, temps[i]);
            }
            for (int i = 0; i < args.Length; i++)
            {
                _il.Emit(OpCodes.Ldloc, temps[i]);
                _il.Emit(OpCodes.Stloc, Var(xs[i]));
            }
        }

        private void EmitBody(FnBody b)
        {
            while (true)
            {
                switch (b)
                {
                    case VDecl v when v.B is RetBody ret && ret.X == v.X && v.E is FapExpr tail:
                        if (allowSelfLoop && tail.Fn.Equals(decl.Name) && tail.Args.Length == decl.Params.Length && decl.Params.Length > 0)
                        {
                            ParallelAssign(tail.Args, [.. decl.Params.Select(p => p.X)]);
                            _il.Emit(OpCodes.Br, _start);
                            return;
                        }
                        EmitCall(tail);
                        _il.Emit(OpCodes.Ret);
                        return;
                    case VDecl v:
                        EmitExpr(v);
                        _il.Emit(OpCodes.Stloc, Var(v.X));
                        b = v.B;
                        break;
                    case JDecl j:
                        {
                            Label l = _il.DefineLabel();
                            _jps[j.J] = (l, j.Xs);
                            EmitBody(j.B);
                            _il.MarkLabel(l);
                            b = j.V;
                            break;
                        }
                    case RetBody r:
                        LoadVar(r.X);
                        _il.Emit(OpCodes.Ret);
                        return;
                    case JmpBody jmp:
                        {
                            var (label, xs) = _jps[jmp.J];
                            ParallelAssign(jmp.Args, [.. xs.Select(p => p.X)]);
                            _il.Emit(OpCodes.Br, label);
                            return;
                        }
                    case CaseBody c:
                        EmitCase(c);
                        return;
                    case IncBody inc:
                        LoadVar(inc.X);
                        _il.Emit(OpCodes.Ldc_I4, inc.N);
                        _il.Emit(OpCodes.Call, MInc);
                        b = inc.B;
                        break;
                    case DecBody dec:
                        LoadVar(dec.X);
                        _il.Emit(OpCodes.Call, MDec);
                        b = dec.B;
                        break;
                    case DelBody del:
                        b = del.B;
                        break;
                    case SetBody set:
                        LoadVar(set.X);
                        _il.Emit(OpCodes.Ldc_I4, set.I);
                        LoadVar(set.Y);
                        _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Set)));
                        b = set.B;
                        break;
                    case SetTagBody st:
                        LoadVar(st.X);
                        _il.Emit(OpCodes.Ldc_I4, st.Cidx);
                        _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.SetTag)));
                        b = st.B;
                        break;
                    case USetBody us:
                        LoadVar(us.X);
                        _il.Emit(OpCodes.Ldc_I4, us.I);
                        LoadVar(us.Y);
                        _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.USet)));
                        b = us.B;
                        break;
                    case SSetBody ss:
                        LoadVar(ss.X);
                        _il.Emit(OpCodes.Ldc_I4, ss.I);
                        _il.Emit(OpCodes.Ldc_I4, ss.Offset);
                        LoadVar(ss.Y);
                        _il.Emit(OpCodes.Call, Op("SSet" + ScalarWidth(ss.Ty)));
                        b = ss.B;
                        break;
                    case UnreachableBody:
                        _il.Emit(OpCodes.Ldstr, decl.Name.ToString());
                        _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Unreachable)));
                        _il.Emit(OpCodes.Throw);
                        return;
                    default:
                        throw new NotSupportedException(b.GetType().Name);
                }
            }
        }

        /// <summary>
        /// A full application. What the name calls is decided now: a function compiled code reaches through its stub
        /// (typed, no array), a primitive with its arguments in a stack buffer (erased ones dropped, as the C backend does),
        /// a closed term through the interpreter's cache; anything else (an override, an <c>@[export]</c> implementation,
        /// boxed wrappers, many parameters) through the interpreter's call path, resolved per call.
        /// </summary>
        private void EmitCall(FapExpr f)
        {
            switch (interp.ResolveForCompiler(f))
            {
                case FuncStub stub when stub.Arity == f.Args.Length:
                    LoadConst(stub, typeof(FuncStub));
                    _il.Emit(OpCodes.Ldfld, FDirect);
                    Type dt = Arity.Delegates[stub.Arity]; // Direct always holds a LeanFn<arity> (no castclass needed)
                    foreach (int a in f.Args)
                    {
                        LoadVar(a);
                    }
                    _il.Emit(OpCodes.Callvirt, dt.GetMethod("Invoke")!);
                    return;
                case (Runtime.Primitives.Extern, int[] kept, string symbol) when Intrinsics.Find(symbol, kept.Length) is { } intrinsic:
                    foreach (int k in kept)
                    {
                        LoadVar(f.Args[k]);
                    }
                    _il.Emit(OpCodes.Call, intrinsic);
                    return;
                case (Runtime.Primitives.Extern impl, int[] kept, _) when kept.Length <= Arity.MaxPrimitive:
                    LoadConst(impl, typeof(Runtime.Primitives.Extern));
                    foreach (int k in kept)
                    {
                        LoadVar(f.Args[k]);
                    }
                    _il.Emit(OpCodes.Call, MCallPrim[kept.Length]);
                    return;
                case "closed":
                    LoadInterp();
                    LoadConst(f, typeof(FapExpr));
                    _il.Emit(OpCodes.Call, MClosed);
                    return;
                default:
                    LoadInterp();
                    LoadConst(f, typeof(FapExpr));
                    LoadArray(f.Args);
                    _il.Emit(OpCodes.Call, MInvokeFap);
                    return;
            }
        }

        private void EmitCase(CaseBody c)
        {
            _tag ??= _il.DeclareLocal(typeof(int));
            LoadVar(c.X);
            _il.Emit(c.XType.IsScalar() ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
            _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Tag)));
            _il.Emit(OpCodes.Stloc, _tag);
            var labels = new Label[c.Alts.Length];
            Alt? fallback = null;
            int fallbackIndex = -1;
            for (int i = 0; i < c.Alts.Length; i++)
            {
                labels[i] = _il.DefineLabel();
                if (c.Alts[i].Info is not { } info)
                {
                    if (fallback is null)
                    {
                        fallback = c.Alts[i];
                        fallbackIndex = i;
                    }
                    continue;
                }
                if (fallback is not null)
                {
                    continue; // unreachable: the interpreter takes the first matching alternative
                }
                _il.Emit(OpCodes.Ldloc, _tag);
                _il.Emit(OpCodes.Ldc_I4, info.Cidx);
                _il.Emit(OpCodes.Beq, labels[i]);
            }
            if (fallback is not null)
            {
                _il.Emit(OpCodes.Br, labels[fallbackIndex]);
            }
            else
            {
                _il.Emit(OpCodes.Ldstr, decl.Name.ToString());
                _il.Emit(OpCodes.Ldloc, _tag);
                _il.Emit(OpCodes.Ldstr, c.Tid.ToString());
                _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.NoAlternative)));
                _il.Emit(OpCodes.Throw);
            }
            for (int i = 0; i < c.Alts.Length; i++)
            {
                _il.MarkLabel(labels[i]);
                EmitBody(c.Alts[i].Body);
            }
        }

        private void EmitExpr(VDecl v)
        {
            switch (v.E)
            {
                case FapExpr f:
                    EmitCall(f);
                    break;
                case CtorExpr c when c.Info.IsScalar:
                    _il.Emit(OpCodes.Ldc_I8, (long)c.Info.Cidx);
                    _il.Emit(OpCodes.Call, MBox);
                    break;
                case CtorExpr c:
                    _il.Emit(OpCodes.Ldc_I4, c.Info.Cidx);
                    if (c.Args.Length <= CtorObject.InlineFields)
                    {
                        // the fields go straight into the object's inline storage, no array
                        foreach (int y in c.Args)
                        {
                            LoadVar(y);
                        }
                        _il.Emit(OpCodes.Ldc_I4, 8 * c.Info.USize + c.Info.SSize);
                        _il.Emit(OpCodes.Call, Op("Ctor" + c.Args.Length));
                        break;
                    }
                    LoadArray(c.Args);
                    _il.Emit(OpCodes.Ldc_I4, 8 * c.Info.USize + c.Info.SSize);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Ctor)));
                    break;
                case ProjExpr p:
                    LoadVar(p.X);
                    _il.Emit(OpCodes.Ldc_I4, p.I);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Proj)));
                    break;
                case UProjExpr up:
                    LoadVar(up.X);
                    _il.Emit(OpCodes.Ldc_I4, up.I);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.UProj)));
                    break;
                case SProjExpr sp:
                    LoadVar(sp.X);
                    _il.Emit(OpCodes.Ldc_I4, sp.N);
                    _il.Emit(OpCodes.Ldc_I4, sp.Offset);
                    _il.Emit(OpCodes.Call, Op("SProj" + ScalarWidth(v.Ty)));
                    break;
                case PapExpr p:
                    LoadInterp();
                    LoadConst(p, typeof(PapExpr));
                    LoadArray(p.Args);
                    _il.Emit(OpCodes.Call, MMakePap);
                    break;
                case ApExpr a:
                    LoadInterp();
                    LoadVar(a.X);
                    if (a.Args.Length is > 0 and < 5)
                    {
                        foreach (int y in a.Args)
                        {
                            LoadVar(y);
                        }
                        _il.Emit(OpCodes.Call, MApplyN[a.Args.Length]!);
                        break;
                    }
                    LoadArray(a.Args);
                    _il.Emit(OpCodes.Call, MApply);
                    break;
                case LitExpr { Value: NumLit n } when v.Ty.IsScalar():
                    _il.Emit(OpCodes.Ldc_I8, (long)(ulong)(n.Value & ulong.MaxValue));
                    _il.Emit(OpCodes.Call, MBox);
                    break;
                case LitExpr { Value: NumLit n }:
                    {
                        Value nat = Value.Nat(n.Value);
                        Rc.MarkPersistent(nat); // a shared literal must never be updated in place
                        LoadValueConst(nat);
                        break;
                    }
                case LitExpr { Value: StrLit s }:
                    LoadConst(s, typeof(StrLit));
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Str)));
                    break;
                case BoxExpr bx:
                    LoadVar(bx.X);
                    break;
                case UnboxExpr ub:
                    LoadVar(ub.X);
                    if (v.Ty is IrType.Float or IrType.Float32 or IrType.UInt64 or IrType.USize)
                    {
                        _il.Emit(OpCodes.Ldc_I4, (int)v.Ty);
                        _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.UnboxObjectScalar)));
                    }
                    break;
                case IsSharedExpr s:
                    LoadVar(s.X);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.IsShared)));
                    break;
                case ResetExpr r:
                    LoadVar(r.X);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Reset)));
                    break;
                case ReuseExpr ru:
                    LoadVar(ru.X);
                    LoadArray(ru.Args);
                    _il.Emit(OpCodes.Ldc_I4, ru.Info.Cidx);
                    _il.Emit(ru.UpdtHeader ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
                    _il.Emit(OpCodes.Ldc_I4, 8 * ru.Info.USize + ru.Info.SSize);
                    _il.Emit(OpCodes.Call, Op(nameof(CompiledOps.Reuse)));
                    break;
                default:
                    throw new NotSupportedException(v.E.GetType().Name);
            }
        }
    }

    /// <summary>For diagnostics: the name a compiled method carries.</summary>
    public static string MethodName(Name n) => "lean:" + n;
}
