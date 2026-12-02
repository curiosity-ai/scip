using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Calls, conversions, builtins and type argument inference (simplified port of <c>call.go</c>, <c>builtins.go</c>, <c>infer.go</c>, <c>unify.go</c>).</summary>
internal sealed partial class Checker
{
    private Operand CallExprOf(Context ctx, CallExpr call, GoType? hint)
    {
        var saved = ctx.HintCall;
        ctx.HintCall = true;
        var f = Expr(ctx, call.Fun, null);
        ctx.HintCall = saved;
        switch (f.Mode)
        {
            case Mode.Invalid:
                foreach (var a in call.Args)
                {
                    Expr(ctx, a, null);
                }

                return Operand.Invalid;
            case Mode.TypeExpr:
                {
                    var t = f.Type!;
                    Operand? arg = null;
                    foreach (var a in call.Args)
                    {
                        arg = Expr(ctx, a, t);
                    }

                    if (arg is null || arg.IsInvalid)
                    {
                        return Operand.Invalid;
                    }

                    if (arg is { Mode: Mode.Constant } && TypeUtil.IsConstType(t) && TypeUtil.Under(t) is Basic tb)
                    {
                        var v = arg.Val!;
                        if (tb.Is(BasicInfo.IsString) && v.Kind == ConstKind.Int)
                        {
                            v = ConstValue.MakeString(char.ConvertFromUtf32((int)v.IntVal is var cp && cp is >= 0 and <= 0x10FFFF and not (>= 0xD800 and <= 0xDFFF) ? cp : 0xFFFD));
                        }
                        else
                        {
                            v = v.Represent(tb);
                        }

                        return new Operand { Mode = Mode.Constant, Type = t, Val = v };
                    }

                    return Operand.Value(t);
                }

            case Mode.Builtin:
                return BuiltinCall(ctx, call, f.Builtin, hint);
        }

        var sig = TypeUtil.CoreType(f.Type!) as Signature;
        if (sig is null)
        {
            foreach (var a in call.Args)
            {
                Expr(ctx, a, null);
            }

            return Operand.Invalid;
        }

        // Evaluate arguments.
        var args = new List<Operand>();
        var tparams = sig.TypeParams;
        var generic = tparams.Count > 0;
        if (call.Args.Count == 1 && sig.Params.Len > 1 && call.Ellipsis == 0)
        {
            // f(g()) where g returns multiple values.
            var a = Expr(ctx, call.Args[0], null, allowTuple: true);
            if (a.Type is Tuple tup)
            {
                args.AddRange(tup.Vars.Select(v => Operand.Value(v.Type)));
            }
            else
            {
                args.Add(a);
            }
        }
        else
        {
            for (var i = 0; i < call.Args.Count; i++)
            {
                GoType? ph = null;
                if (!generic)
                {
                    ph = ParamType(sig, i, call.Ellipsis != 0);
                }

                var argExpr = call.Args[i];
                if (generic && argExpr is FuncLit)
                {
                    // Delay function literals: their types never need inference here.
                    args.Add(Expr(ctx, argExpr, null));
                    continue;
                }

                args.Add(Expr(ctx, argExpr, ph));
            }
        }

        if (generic)
        {
            var targs = Infer(tparams, f.TypeArgs ?? [], sig, args, call.Ellipsis != 0);
            var map = Instantiation.MakeMap(tparams, targs);
            sig = (Signature)Instantiation.Subst(new Signature { Params = sig.Params, Results = sig.Results, Variadic = sig.Variadic, Recv = sig.Recv }, map);
        }

        return sig.Results.Len switch
        {
            0 => new Operand { Mode = Mode.NoValue, Type = Universe.Invalid },
            1 => Operand.Value(sig.Results[0].Type),
            _ => Operand.Value(sig.Results),
        };
    }

    private static GoType? ParamType(Signature sig, int i, bool ddd)
    {
        var n = sig.Params.Len;
        if (n == 0)
        {
            return null;
        }

        if (sig.Variadic && i >= n - 1)
        {
            var last = sig.Params[n - 1].Type;
            if (ddd)
            {
                return last;
            }

            return TypeUtil.CoreType(last) is Slice s ? s.Elem : null;
        }

        return i < n ? sig.Params[i].Type : null;
    }

    // ---- inference ----

    private List<GoType> Infer(List<TypeParam> tparams, List<GoType> explicitArgs, Signature sig, List<Operand> args, bool ddd)
    {
        var map = new Dictionary<TypeParam, GoType?>(ReferenceEqualityComparer.Instance);
        foreach (var tp in tparams)
        {
            map[tp] = null;
        }

        for (var i = 0; i < explicitArgs.Count && i < tparams.Count; i++)
        {
            map[tparams[i]] = explicitArgs[i];
        }

        var untyped = new List<(GoType Param, Operand Arg)>();
        for (var i = 0; i < args.Count; i++)
        {
            var pt = ParamType(sig, i, ddd);
            if (pt is null)
            {
                continue;
            }

            var a = args[i];
            if (a.IsInvalid || a.Type is null || a.Mode == Mode.NoValue)
            {
                continue;
            }

            if (TypeUtil.IsUntyped(a.Type))
            {
                untyped.Add((pt, a));
                continue;
            }

            Unify(pt, a.Type, map, 0, NewUnifyMemo());
        }

        // Core type inference from constraints (e.g. S ~[]E).
        for (var round = 0; round < 4; round++)
        {
            var changed = false;
            foreach (var tp in tparams)
            {
                var core = SingleCoreTerm(tp);
                if (core is null)
                {
                    continue;
                }

                if (map[tp] is { } bound)
                {
                    var before = map.Count(kv => kv.Value is not null);
                    Unify(core.Value.Type, core.Value.Tilde ? TypeUtil.Under(bound) : bound, map, 0, NewUnifyMemo());
                    changed |= map.Count(kv => kv.Value is not null) != before;
                }
                else if (!ContainsUnbound(core.Value.Type, map) && !core.Value.Tilde)
                {
                    map[tp] = SubstPartial(core.Value.Type, map);
                    changed = true;
                }
                else if (!ContainsUnbound(core.Value.Type, map) && core.Value.Tilde)
                {
                    map[tp] = SubstPartial(core.Value.Type, map);
                    changed = true;
                }
            }

            if (!changed)
            {
                break;
            }
        }

        // Untyped constants: use the default type of the "largest" argument per type parameter.
        foreach (var (pt, a) in untyped)
        {
            if (TypeUtil.Unalias(pt) is TypeParam tp && map.TryGetValue(tp, out var cur))
            {
                if (cur is null)
                {
                    map[tp] = TypeUtil.Default(a.Type!);
                }
                else if (TypeUtil.IsUntyped(cur))
                {
                    map[tp] = TypeUtil.Default(a.Type!);
                }
            }
        }

        return tparams.Select(tp => map[tp] is { } t ? TypeUtil.IsUntyped(t) ? TypeUtil.Default(t) : t : (GoType)Universe.Invalid).ToList();
    }

    private static (GoType Type, bool Tilde)? SingleCoreTerm(TypeParam tp)
    {
        var ts = TypeSets.Compute(tp.Iface);
        if (ts.Terms is { Count: 1 } terms)
        {
            return (terms[0].Type, terms[0].Tilde);
        }

        return null;
    }

    private static bool ContainsUnbound(GoType t, Dictionary<TypeParam, GoType?> map)
    {
        var found = false;
        var visited = new Dictionary<GoType, int>(ReferenceEqualityComparer.Instance); // shallowest depth per type
        Visit(t, 0);
        return found;

        void Visit(GoType x, int depth)
        {
            if (found || depth > 20 || (visited.TryGetValue(x, out var at) && at <= depth))
            {
                return;
            }

            visited[x] = depth;
            switch (TypeUtil.Unalias(x))
            {
                case TypeParam tp:
                    if (map.TryGetValue(tp, out var b) && b is null)
                    {
                        found = true;
                    }

                    break;
                case Pointer p:
                    Visit(p.Elem, depth + 1);
                    break;
                case Slice s:
                    Visit(s.Elem, depth + 1);
                    break;
                case ArrayT a:
                    Visit(a.Elem, depth + 1);
                    break;
                case MapT m:
                    Visit(m.Key, depth + 1);
                    Visit(m.Elem, depth + 1);
                    break;
                case ChanT c:
                    Visit(c.Elem, depth + 1);
                    break;
                case Signature sg:
                    foreach (var v in sg.Params.Vars.Concat(sg.Results.Vars))
                    {
                        Visit(v.Type, depth + 1);
                    }

                    break;
                case Named n:
                    foreach (var a in n.TypeArgs)
                    {
                        Visit(a, depth + 1);
                    }

                    break;
            }
        }
    }

    private static GoType SubstPartial(GoType t, Dictionary<TypeParam, GoType?> map)
    {
        var m = new Dictionary<TypeParam, GoType>(ReferenceEqualityComparer.Instance);
        foreach (var (k, v) in map)
        {
            if (v is not null)
            {
                m[k] = v;
            }
        }

        return Instantiation.Subst(t, m);
    }

    /// <summary>
    /// The pairs one unification has walked, with the shallowest depth each was walked at. Types built from shared parts
    /// (<c>struct{ a, b S }</c>, nested) are walked once per pair of parts instead of once per path; walking a pair again
    /// binds nothing new, unless it is met shallower, where the depth limit lets it go further.
    /// </summary>
    private static Dictionary<(GoType, GoType), int> NewUnifyMemo() => new(TypePairComparer.Instance);

    private static void Unify(GoType x, GoType y, Dictionary<TypeParam, GoType?> map, int depth, Dictionary<(GoType, GoType), int> walked)
    {
        if (depth > 20)
        {
            return;
        }

        if (walked.TryGetValue((x, y), out var at) && at <= depth)
        {
            return;
        }

        walked[(x, y)] = depth;

        var yOrig = y;
        x = TypeUtil.Unalias(x);
        y = TypeUtil.Unalias(y);
        if (x is TypeParam tp && map.TryGetValue(tp, out var bound))
        {
            // Like go/types, keep the argument's alias (e.g. os.FileInfo rather than fs.FileInfo).
            if (bound is null)
            {
                map[tp] = yOrig;
            }
            else if (TypeUtil.IsUntyped(bound) && !TypeUtil.IsUntyped(y))
            {
                map[tp] = yOrig;
            }

            return;
        }

        // Inexact unification: a named argument may match an unnamed parameter type structurally.
        if (x is not Named && y is Named yn && x is not Interface)
        {
            y = yn.Underlying;
        }

        switch (x)
        {
            case Pointer px when y is Pointer py:
                Unify(px.Elem, py.Elem, map, depth + 1, walked);
                break;
            case Slice sx when y is Slice sy:
                Unify(sx.Elem, sy.Elem, map, depth + 1, walked);
                break;
            case ArrayT ax when y is ArrayT ay:
                Unify(ax.Elem, ay.Elem, map, depth + 1, walked);
                break;
            case MapT mx when y is MapT my:
                Unify(mx.Key, my.Key, map, depth + 1, walked);
                Unify(mx.Elem, my.Elem, map, depth + 1, walked);
                break;
            case ChanT cx when y is ChanT cy:
                Unify(cx.Elem, cy.Elem, map, depth + 1, walked);
                break;
            case Signature fx when y is Signature fy:
                for (var i = 0; i < Math.Min(fx.Params.Len, fy.Params.Len); i++)
                {
                    Unify(fx.Params[i].Type, fy.Params[i].Type, map, depth + 1, walked);
                }

                for (var i = 0; i < Math.Min(fx.Results.Len, fy.Results.Len); i++)
                {
                    Unify(fx.Results[i].Type, fy.Results[i].Type, map, depth + 1, walked);
                }

                break;
            case Struct stx when y is Struct sty:
                for (var i = 0; i < Math.Min(stx.Fields.Count, sty.Fields.Count); i++)
                {
                    Unify(stx.Fields[i].Type, sty.Fields[i].Type, map, depth + 1, walked);
                }

                break;
            case Named nx when y is Named ny2:
                if (ReferenceEquals(nx.Origin, ny2.Origin))
                {
                    for (var i = 0; i < Math.Min(nx.TypeArgs.Count, ny2.TypeArgs.Count); i++)
                    {
                        Unify(nx.TypeArgs[i], ny2.TypeArgs[i], map, depth + 1, walked);
                    }
                }
                else if (TypeUtil.Under(nx) is Interface ix)
                {
                    UnifyInterface(nx, ix, ny2, map, depth, walked);
                }

                break;
            case Named nx2 when TypeUtil.Under(nx2) is Interface ix2:
                UnifyInterface(nx2, ix2, y, map, depth, walked);
                break;
        }
    }

    /// <summary>Infers type arguments of a generic interface parameter from the methods of the argument type.</summary>
    private static void UnifyInterface(Named param, Interface iface, GoType arg, Dictionary<TypeParam, GoType?> map, int depth, Dictionary<(GoType, GoType), int> walked)
    {
        if (!param.IsInstance)
        {
            return;
        }

        foreach (var m in TypeSets.Compute(iface).Methods)
        {
            var r = Lookup.FieldOrMethod(arg, true, m.Pkg, m.Name);
            if (r.Obj is Func am && am.Type is Signature asig && m.Type is Signature msig)
            {
                Unify(msig, asig, map, depth + 1, walked);
            }
        }
    }

    // ---- builtins ----

    private Operand BuiltinCall(Context ctx, CallExpr call, BuiltinId id, GoType? hint)
    {
        var args = call.Args;
        Operand Arg(int i, GoType? h = null) => i < args.Count ? Expr(ctx, args[i], h) : Operand.Invalid;
        void Rest(int from)
        {
            for (var i = from; i < args.Count; i++)
            {
                Expr(ctx, args[i], null);
            }
        }

        var intT = Universe.Typ(BasicKind.Int);
        switch (id)
        {
            case BuiltinId.Len or BuiltinId.Cap:
                {
                    var x = Arg(0);
                    Rest(1);
                    if (x.Mode == Mode.Constant && x.Val!.Kind == ConstKind.String)
                    {
                        return new Operand { Mode = Mode.Constant, Type = intT, Val = ConstValue.MakeInt(System.Text.Encoding.UTF8.GetByteCount(x.Val.StringVal)) };
                    }

                    if (x.Type is not null && TypeUtil.Under(TypeUtil.Deref(TypeUtil.Under(x.Type))) is ArrayT { Len: >= 0 } at && !ContainsCallOrRecv(args[0]))
                    {
                        return new Operand { Mode = Mode.Constant, Type = intT, Val = ConstValue.MakeInt(at.Len) };
                    }

                    return Operand.Value(intT);
                }

            case BuiltinId.Append:
                {
                    var s = Arg(0, hint);
                    var elem = s.Type is not null && TypeUtil.CoreType(s.Type) is Slice sl ? sl.Elem : null;
                    var anyInvalid = false;
                    for (var i = 1; i < args.Count; i++)
                    {
                        anyInvalid |= Expr(ctx, args[i], call.Ellipsis != 0 ? s.Type : elem).IsInvalid;
                    }

                    if (anyInvalid || s.IsInvalid || s.Type is null || TypeUtil.IsUntyped(s.Type))
                    {
                        return Operand.Invalid;
                    }

                    return Operand.Value(s.Type);
                }

            case BuiltinId.Make:
                {
                    var t = args.Count > 0 ? TypExpr(ctx, args[0]) : Universe.Invalid;
                    Rest(1);
                    return Operand.Value(t);
                }

            case BuiltinId.New:
                {
                    var t = args.Count > 0 ? TypExpr(ctx, args[0]) : Universe.Invalid;
                    Rest(1);
                    return Operand.Value(new Pointer(t));
                }

            case BuiltinId.Copy:
                {
                    var a0 = Arg(0);
                    var a1 = Arg(1);
                    Rest(2);
                    return a0.IsInvalid || a1.IsInvalid ? Operand.Invalid : Operand.Value(intT);
                }

            case BuiltinId.Delete or BuiltinId.Close or BuiltinId.Clear or BuiltinId.Panic or BuiltinId.Print or BuiltinId.Println:
                Rest(0);
                return new Operand { Mode = Mode.NoValue, Type = Universe.Invalid };
            case BuiltinId.Recover:
                Rest(0);
                return Operand.Value(new Interface());
            case BuiltinId.Complex:
                {
                    var re = Arg(0);
                    var im = Arg(1);
                    Rest(2);
                    if (re.Mode == Mode.Constant && im.Mode == Mode.Constant && TypeUtil.IsUntyped(re.Type!) && TypeUtil.IsUntyped(im.Type!))
                    {
                        return new Operand { Mode = Mode.Constant, Type = Universe.Typ(BasicKind.UntypedComplex), Val = ConstValue.MakeComplex(re.Val!.ToDouble(), im.Val!.ToDouble()) };
                    }

                    var ft = TypeUtil.IsUntyped(re.Type!) ? im.Type! : re.Type!;
                    var k = TypeUtil.Under(ft) is Basic { Kind: BasicKind.Float32 } ? BasicKind.Complex64 : BasicKind.Complex128;
                    return Operand.Value(Universe.Typ(k));
                }

            case BuiltinId.Real or BuiltinId.Imag:
                {
                    var x = Arg(0);
                    Rest(1);
                    if (x.Mode == Mode.Constant && TypeUtil.IsUntyped(x.Type!))
                    {
                        var c = x.Val!.ToComplex();
                        return new Operand { Mode = Mode.Constant, Type = Universe.Typ(BasicKind.UntypedFloat), Val = ConstValue.MakeFloat(id == BuiltinId.Real ? c.FloatVal : c.ImagVal) };
                    }

                    var k = TypeUtil.Under(x.Type!) is Basic { Kind: BasicKind.Complex64 } ? BasicKind.Float32 : BasicKind.Float64;
                    return Operand.Value(Universe.Typ(k));
                }

            case BuiltinId.Min or BuiltinId.Max:
                {
                    var ops = args.Select(a => Expr(ctx, a, hint)).ToList();
                    if (ops.Count == 0 || ops.Exists(o => o.IsInvalid))
                    {
                        return Operand.Invalid;
                    }

                    var typed = ops.Find(o => !TypeUtil.IsUntyped(o.Type!));
                    if (ops.TrueForAll(o => o.Mode == Mode.Constant))
                    {
                        var best = ops[0];
                        foreach (var o in ops.Skip(1))
                        {
                            if (ConstValue.Compare(o.Val!, id == BuiltinId.Min ? Tok.Lss : Tok.Gtr, best.Val!) == true)
                            {
                                best = o;
                            }
                        }

                        var rt = typed?.Type ?? ops.Select(o => o.Type!).MaxBy(UntypedRank)!;
                        return new Operand { Mode = Mode.Constant, Type = rt, Val = best.Val };
                    }

                    return Operand.Value(typed?.Type ?? TypeUtil.Default(ops[0].Type!));
                }

            case BuiltinId.Sizeof or BuiltinId.Alignof:
                {
                    var x = Arg(0);
                    Rest(1);
                    var uintptrT = Universe.Typ(BasicKind.Uintptr);
                    if (x.IsInvalid || x.Type is null || ContainsTypeParam(x.Type))
                    {
                        return Operand.Value(uintptrT);
                    }

                    var t = TypeUtil.Default(x.Type);
                    var v = id == BuiltinId.Sizeof ? Sizes.Sizeof(t) : Sizes.Alignof(t);
                    return new Operand { Mode = Mode.Constant, Type = uintptrT, Val = ConstValue.MakeInt(v) };
                }

            case BuiltinId.Offsetof:
                {
                    var uintptrT = Universe.Typ(BasicKind.Uintptr);
                    var arg = args.Count > 0 ? args[0] : null;
                    while (arg is ParenExpr pe)
                    {
                        arg = pe.X;
                    }

                    if (arg is SelectorExpr sel)
                    {
                        var bx = Expr(ctx, sel.X, null);
                        Rest(1);
                        if (!bx.IsInvalid && bx.Type is { } bt && !ContainsTypeParam(bt))
                        {
                            var r = Lookup.FieldOrMethod(bt, true, _pkg, sel.Sel.Name);
                            if (r.Obj is Var f)
                            {
                                RecordUse(sel.Sel, f);
                                if (TypeUtil.Under(TypeUtil.Deref(bt)) is Struct st && st.Fields.IndexOf(f) is var fi and >= 0)
                                {
                                    return new Operand { Mode = Mode.Constant, Type = uintptrT, Val = ConstValue.MakeInt(Sizes.Offsetsof(st)[fi]) };
                                }
                            }
                        }

                        return Operand.Value(uintptrT);
                    }

                    Rest(0);
                    return Operand.Value(uintptrT);
                }
            case BuiltinId.Add:
                Rest(0);
                return Operand.Value(Universe.Typ(BasicKind.UnsafePointer));
            case BuiltinId.Slice:
                {
                    var p = Arg(0);
                    Rest(1);
                    return p.Type is not null && TypeUtil.CoreType(p.Type) is Pointer pp ? Operand.Value(new Slice(pp.Elem)) : Operand.Invalid;
                }

            case BuiltinId.SliceData:
                {
                    var s = Arg(0);
                    Rest(1);
                    return s.Type is not null && TypeUtil.CoreType(s.Type) is Slice ss ? Operand.Value(new Pointer(ss.Elem)) : Operand.Invalid;
                }

            case BuiltinId.String:
                Rest(0);
                return Operand.Value(Universe.Typ(BasicKind.String));
            case BuiltinId.StringData:
                Rest(0);
                return Operand.Value(new Pointer(Universe.Byte));
        }

        Rest(0);
        return Operand.Invalid;
    }

    /// <remarks>Visits each type once (by identity, at its shallowest depth), so shared parts are not walked per path.</remarks>
    private static bool ContainsTypeParam(GoType t)
    {
        var visited = new Dictionary<GoType, int>(ReferenceEqualityComparer.Instance);
        return Visit(t, 0);

        bool Visit(GoType x, int depth)
        {
            if (depth > 20 || (visited.TryGetValue(x, out var at) && at <= depth))
            {
                return false; // already walked without finding one, or walked from higher up
            }

            visited[x] = depth;
            return TypeUtil.Unalias(x) switch
            {
                TypeParam => true,
                Pointer p => Visit(p.Elem, depth + 1),
                ArrayT a => Visit(a.Elem, depth + 1),
                Slice s => Visit(s.Elem, depth + 1),
                Struct st => st.Fields.Exists(f => Visit(f.Type, depth + 1)),
                Named n => n.TypeArgs.Exists(a => Visit(a, depth + 1)),
                _ => false,
            };
        }
    }

    private static bool ContainsCallOrRecv(Expr e)
    {
        var found = false;
        AstWalk.Inspect(e, n =>
        {
            if (n is CallExpr or UnaryExpr { Op: Tok.Arrow })
            {
                found = true;
            }

            return !found;
        });
        return found;
    }
}
