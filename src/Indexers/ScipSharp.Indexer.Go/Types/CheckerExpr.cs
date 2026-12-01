using System.Numerics;
using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

internal enum Mode
{
    Invalid,
    NoValue,
    Builtin,
    TypeExpr,
    Constant,
    Variable,
    MapIndex,
    Value,
    CommaOk,
}

internal sealed class Operand
{
    public Mode Mode { get; set; }

    public GoType? Type { get; set; }

    public ConstValue? Val { get; set; }

    public BuiltinId Builtin { get; set; }

    /// <summary>For (generic) function values: the function object.</summary>
    public Func? Func { get; set; }

    /// <summary>Explicit type arguments of a partially instantiated generic function.</summary>
    public List<GoType>? TypeArgs { get; set; }

    public static Operand Invalid => new() { Mode = Mode.Invalid, Type = Universe.Invalid };

    public static Operand Value(GoType t) => new() { Mode = Mode.Value, Type = t };

    public bool IsInvalid => Mode == Mode.Invalid;
}

/// <summary>Expressions, calls and builtins (port of <c>expr.go</c>, <c>call.go</c>, <c>builtins.go</c>, <c>index.go</c>, <c>infer.go</c>, simplified).</summary>
internal sealed partial class Checker
{
    private Operand Expr(Context ctx, Expr e, GoType? hint, bool allowTuple = false, bool commaOk = false)
    {
        if (!StackOk())
        {
            return Operand.Invalid;
        }

        var x = ExprInternal(ctx, e, hint);
        if (x.Type is null)
        {
            x.Type = Universe.Invalid;
        }

        return x;
    }

    /// <summary>Checks <paramref name="e"/> as a value whose type is defaulted (for assignments to untyped variables).</summary>
    private GoType ValueType(Context ctx, Expr e, GoType? hint)
    {
        var x = Expr(ctx, e, hint);
        if (x.Mode is Mode.NoValue or Mode.TypeExpr or Mode.Builtin)
        {
            return Universe.Invalid;
        }

        return TypeUtil.Default(x.Type!);
    }

    private static List<GoType> TupleTypes(Operand x, int n)
    {
        if (x.Type is Tuple t)
        {
            return t.Vars.Select(v => v.Type).ToList();
        }

        var result = new List<GoType> { x.Type ?? Universe.Invalid };
        if (n == 2 && x.Mode is Mode.CommaOk or Mode.MapIndex)
        {
            result.Add(Universe.Typ(BasicKind.UntypedBool));
        }

        return result;
    }

    private Operand ExprInternal(Context ctx, Expr e, GoType? hint)
    {
        switch (e)
        {
            case BadExpr:
                return Operand.Invalid;
            case Ident id:
                return IdentExpr(ctx, id);
            case BasicLit lit:
                {
                    var kind = lit.Kind switch
                    {
                        Tok.Int => BasicKind.UntypedInt,
                        Tok.Float => BasicKind.UntypedFloat,
                        Tok.Imag => BasicKind.UntypedComplex,
                        Tok.Char => BasicKind.UntypedRune,
                        _ => BasicKind.UntypedString,
                    };
                    return new Operand { Mode = Mode.Constant, Type = Universe.Typ(kind), Val = ConstValue.FromLiteral(lit.Kind, lit.Value) };
                }

            case FuncLit fl:
                {
                    var scope = new Scope(ctx.Scope, fl.Pos, fl.End, true);
                    var fctx = ctx.With(scope);
                    var sig = CheckFuncType(fctx, null, fl.Type, scope, null);
                    FuncBody(sig, fl.Body, scope);
                    return Operand.Value(sig);
                }

            case CompositeLit cl:
                return CompositeLitExpr(ctx, cl, hint);
            case ParenExpr p:
                return ExprInternal(ctx, p.X, hint);
            case SelectorExpr se:
                return SelectorExprOf(ctx, se);
            case IndexExpr or IndexListExpr:
                return IndexExprOf(ctx, e);
            case SliceExpr sl:
                return SliceExprOf(ctx, sl);
            case TypeAssertExpr ta:
                {
                    var x = Expr(ctx, ta.X, null);
                    if (ta.Type is null)
                    {
                        return Operand.Invalid;
                    }

                    var t = TypExpr(ctx, ta.Type);
                    _ = x;
                    return new Operand { Mode = Mode.CommaOk, Type = t };
                }

            case CallExpr call:
                return CallExprOf(ctx, call, hint);
            case StarExpr s:
                {
                    var x = Expr(ctx, s.X, null);
                    if (x.Mode == Mode.TypeExpr)
                    {
                        var pt = new Pointer(x.Type!);
                        RecordType(s, pt);
                        return new Operand { Mode = Mode.TypeExpr, Type = pt };
                    }

                    if (x.IsInvalid)
                    {
                        return x;
                    }

                    if (TypeUtil.CoreType(x.Type!) is Pointer p)
                    {
                        return new Operand { Mode = Mode.Variable, Type = p.Elem };
                    }

                    return Operand.Invalid;
                }

            case UnaryExpr u:
                return UnaryExprOf(ctx, u, hint);
            case BinaryExpr b:
                return BinaryExprOf(ctx, b, hint);
            case KeyValueExpr kv:
                Expr(ctx, kv.Key, null);
                Expr(ctx, kv.Value, null);
                return Operand.Invalid;
            case ArrayType or StructType or FuncType or InterfaceType or MapType or ChanType:
                return new Operand { Mode = Mode.TypeExpr, Type = TypExpr(ctx, e) };
            case Ellipsis:
                return Operand.Invalid;
        }

        return Operand.Invalid;
    }

    private Operand IdentExpr(Context ctx, Ident id)
    {
        if (id.Name == "_")
        {
            return Operand.Invalid;
        }

        var obj = Resolve(ctx, id);
        switch (obj)
        {
            case null:
                return Operand.Invalid;
            case PkgName:
                return Operand.Invalid;
            case Const c:
                if (ReferenceEquals(c, Universe.Iota))
                {
                    return ctx.Iota is null
                        ? Operand.Invalid
                        : new Operand { Mode = Mode.Constant, Type = Universe.Typ(BasicKind.UntypedInt), Val = ctx.Iota };
                }

                return new Operand { Mode = Mode.Constant, Type = c.Type, Val = c.Val ?? ConstValue.Unknown };
            case TypeName tn:
                return new Operand { Mode = Mode.TypeExpr, Type = tn.Type };
            case Var v:
                return new Operand { Mode = Mode.Variable, Type = v.Type };
            case Func f:
                return new Operand { Mode = Mode.Value, Type = f.Type, Func = f };
            case Builtin b:
                return new Operand { Mode = Mode.Builtin, Builtin = b.BuiltinId, Type = Universe.Invalid };
            case Nil:
                return new Operand { Mode = Mode.Value, Type = Universe.Typ(BasicKind.UntypedNil) };
        }

        return Operand.Invalid;
    }

    // ---- composite literals ----

    private Operand CompositeLitExpr(Context ctx, CompositeLit cl, GoType? hint)
    {
        GoType typ;
        GoType baseType;
        if (cl.Type is not null)
        {
            if (cl.Type is ArrayType { Len: Ellipsis } at)
            {
                var elem = TypExpr(ctx, at.Elt);
                var len = ElementsOf(ctx, cl, elem, null);
                var arr = new ArrayT(elem, len);
                RecordType(cl.Type, arr);
                RecordType(cl, arr);
                return Operand.Value(arr);
            }
            else
            {
                typ = TypExpr(ctx, cl.Type);
            }

            baseType = typ;
        }
        else if (hint is not null)
        {
            typ = hint;
            baseType = typ;
            if (TypeUtil.CoreType(typ) is Pointer p)
            {
                // &T{...} elided in an element of type *T.
                baseType = p.Elem;
            }
        }
        else
        {
            foreach (var el in cl.Elts)
            {
                if (el is KeyValueExpr kv)
                {
                    Expr(ctx, kv.Key, null);
                    Expr(ctx, kv.Value, null);
                }
                else
                {
                    Expr(ctx, el, null);
                }
            }

            return Operand.Invalid;
        }

        var core = TypeUtil.CoreType(baseType);
        switch (core)
        {
            case Struct st:
                if (cl.Elts.Count > 0 && cl.Elts[0] is KeyValueExpr)
                {
                    foreach (var el in cl.Elts)
                    {
                        if (el is not KeyValueExpr kv)
                        {
                            Expr(ctx, el, null);
                            continue;
                        }

                        GoType? ft = null;
                        if (kv.Key is Ident key)
                        {
                            var field = st.Fields.Find(f => f.Name == key.Name && (f.Exported || ReferenceEquals(f.Pkg, _pkg) || f.Pkg?.Path == _pkg.Path));
                            field ??= st.Fields.Find(f => f.Name == key.Name);
                            if (field is not null)
                            {
                                RecordUse(key, field);
                                ft = field.Type;
                            }
                        }
                        else
                        {
                            Expr(ctx, kv.Key, null);
                        }

                        ElementExpr(ctx, kv.Value, ft);
                    }
                }
                else
                {
                    for (var i = 0; i < cl.Elts.Count; i++)
                    {
                        ElementExpr(ctx, cl.Elts[i], i < st.Fields.Count ? st.Fields[i].Type : null);
                    }
                }

                break;
            case ArrayT a:
                ElementsOf(ctx, cl, a.Elem, null);
                break;
            case Slice s:
                ElementsOf(ctx, cl, s.Elem, null);
                break;
            case MapT m:
                ElementsOf(ctx, cl, m.Elem, m.Key);
                break;
            default:
                foreach (var el in cl.Elts)
                {
                    if (el is KeyValueExpr kv)
                    {
                        if (kv.Key is not Ident)
                        {
                            Expr(ctx, kv.Key, null);
                        }

                        ElementExpr(ctx, kv.Value, null);
                    }
                    else
                    {
                        ElementExpr(ctx, el, null);
                    }
                }

                break;
        }

        RecordType(cl, typ);
        return Operand.Value(typ);
    }

    /// <summary>Checks the elements of an array, slice or map literal; returns the array length they imply.</summary>
    private long ElementsOf(Context ctx, CompositeLit cl, GoType elem, GoType? key)
    {
        long index = 0;
        long max = 0;
        foreach (var el in cl.Elts)
        {
            if (el is KeyValueExpr kv)
            {
                if (key is null && kv.Key is not CompositeLit)
                {
                    var k = Expr(ctx, kv.Key, null);
                    if (k.Mode == Mode.Constant && k.Val!.ToInt() is { Kind: ConstKind.Int } iv && iv.IntVal >= 0 && iv.IntVal < long.MaxValue)
                    {
                        index = (long)iv.IntVal;
                    }
                }
                else
                {
                    ElementExpr(ctx, kv.Key, key);
                }

                ElementExpr(ctx, kv.Value, elem);
            }
            else
            {
                ElementExpr(ctx, el, elem);
            }

            index++;
            max = Math.Max(max, index);
        }

        return max;
    }

    private void ElementExpr(Context ctx, Expr e, GoType? t)
    {
        if (e is CompositeLit { Type: null } cl)
        {
            CompositeLitExpr(ctx, cl, t);
            return;
        }

        Expr(ctx, e, t);
    }

    // ---- selectors ----

    private Operand SelectorExprOf(Context ctx, SelectorExpr se)
    {
        if (se.X is Ident xid)
        {
            var (_, o) = ctx.Scope.LookupParent(xid.Name, xid.Pos);
            if (o is PkgName)
            {
                var obj = QualifiedObject(ctx, se, typeContext: false);
                return obj switch
                {
                    Const c => new Operand { Mode = Mode.Constant, Type = c.Type, Val = c.Val ?? ConstValue.Unknown },
                    TypeName tn => new Operand { Mode = Mode.TypeExpr, Type = tn.Type },
                    Var v => new Operand { Mode = Mode.Variable, Type = v.Type },
                    Func f => new Operand { Mode = Mode.Value, Type = f.Type, Func = f },
                    Builtin b => new Operand { Mode = Mode.Builtin, Builtin = b.BuiltinId, Type = Universe.Invalid },
                    _ => Operand.Invalid,
                };
            }
        }

        var x = Expr(ctx, se.X, null);
        if (x.IsInvalid || x.Type is null)
        {
            return Operand.Invalid;
        }

        var name = se.Sel.Name;
        if (x.Mode == Mode.TypeExpr)
        {
            // Method expression T.m
            var r = Lookup.FieldOrMethod(x.Type, false, _pkg, name);
            if (r.Obj is null && r.NeedsAddressable)
            {
                r = Lookup.FieldOrMethod(new Pointer(x.Type), false, _pkg, name);
            }

            if (r.Obj is Func m)
            {
                RecordUse(se.Sel, m);
                if (m.Type is Signature msig)
                {
                    var pars = new List<Var> { new(0, _pkg, "", x.Type) };
                    pars.AddRange(msig.Params.Vars);
                    return Operand.Value(new Signature { Params = new Tuple(pars), Results = msig.Results, Variadic = msig.Variadic });
                }
            }

            return Operand.Invalid;
        }

        if (x.Mode == Mode.Builtin)
        {
            return Operand.Invalid;
        }

        var res = Lookup.FieldOrMethod(x.Type, x.Mode == Mode.Variable, _pkg, name);
        if (res.Obj is null && res.NeedsAddressable)
        {
            // Report the method anyway (go/types records it even when not addressable).
            res = Lookup.FieldOrMethod(new Pointer(x.Type), false, _pkg, name);
        }

        switch (res.Obj)
        {
            case Var f:
                RecordUse(se.Sel, f);
                return new Operand { Mode = x.Mode == Mode.Variable || res.Indirect ? Mode.Variable : Mode.Value, Type = f.Type };
            case Func m:
                RecordUse(se.Sel, m);
                if (m.Type is Signature sig)
                {
                    return new Operand { Mode = Mode.Value, Type = new Signature { Params = sig.Params, Results = sig.Results, Variadic = sig.Variadic, TypeParams = sig.TypeParams }, Func = m };
                }

                return Operand.Invalid;
        }

        return Operand.Invalid;
    }

    // ---- index and slice ----

    private Operand IndexExprOf(Context ctx, Expr e)
    {
        var (xe, idx) = e is IndexExpr ie ? (ie.X, new List<Expr> { ie.Index }) : (((IndexListExpr)e).X, ((IndexListExpr)e).Indices);
        var x = Expr(ctx, xe, null);
        if (x.IsInvalid)
        {
            foreach (var i in idx)
            {
                Expr(ctx, i, null);
            }

            return Operand.Invalid;
        }

        if (x.Mode == Mode.TypeExpr)
        {
            var targs = idx.Select(a => TypExpr(ctx, a)).ToList();
            var t = InstantiateType(x.Type!, targs);
            RecordType(e, t);
            return new Operand { Mode = Mode.TypeExpr, Type = t };
        }

        if (x.Type is Signature { TypeParams.Count: > 0 })
        {
            var targs = idx.Select(a => TypExpr(ctx, a)).ToList();
            return new Operand { Mode = Mode.Value, Type = x.Type, Func = x.Func, TypeArgs = targs };
        }

        var index = idx[0];
        var core = TypeUtil.CoreType(x.Type!);
        switch (core)
        {
            case Basic b when b.Is(BasicInfo.IsString):
                {
                    var ix = Expr(ctx, index, null);
                    if (x.Mode == Mode.Constant && ix.Mode == Mode.Constant && x.Val!.Kind == ConstKind.String && ix.Val!.ToInt() is { Kind: ConstKind.Int } iv)
                    {
                        var bytes = System.Text.Encoding.UTF8.GetBytes(x.Val.StringVal);
                        if (iv.IntVal >= 0 && iv.IntVal < bytes.Length)
                        {
                            return new Operand { Mode = Mode.Constant, Type = Universe.Byte, Val = ConstValue.MakeInt(bytes[(int)iv.IntVal]) };
                        }
                    }

                    return Operand.Value(Universe.Byte);
                }

            case ArrayT a:
                Expr(ctx, index, null);
                return new Operand { Mode = x.Mode == Mode.Variable ? Mode.Variable : Mode.Value, Type = a.Elem };
            case Pointer { Elem: var pe } when TypeUtil.Under(pe) is ArrayT pa:
                Expr(ctx, index, null);
                return new Operand { Mode = Mode.Variable, Type = pa.Elem };
            case Slice s:
                Expr(ctx, index, null);
                return new Operand { Mode = Mode.Variable, Type = s.Elem };
            case MapT m:
                ElementExpr(ctx, index, m.Key);
                return new Operand { Mode = Mode.MapIndex, Type = m.Elem };
        }

        // Type parameters whose type set has no core type (e.g. map | slice) or unknown types.
        Expr(ctx, index, null);
        if (TypeUtil.Unalias(x.Type!) is TypeParam tp)
        {
            GoType? elem = null;
            TypeSets.Compute(tp.Iface).UnderIs(u =>
            {
                var et = u switch
                {
                    ArrayT a => a.Elem,
                    Slice s => s.Elem,
                    MapT m => m.Elem,
                    Basic { Kind: BasicKind.String } => Universe.Byte,
                    Pointer p when TypeUtil.Under(p.Elem) is ArrayT pa => pa.Elem,
                    _ => null,
                };
                if (et is null || (elem is not null && !Predicates.Identical(elem, et)))
                {
                    elem = null;
                    return false;
                }

                elem = et;
                return true;
            });
            if (elem is not null)
            {
                return Operand.Value(elem);
            }
        }

        return Operand.Invalid;
    }

    private Operand SliceExprOf(Context ctx, SliceExpr sl)
    {
        var x = Expr(ctx, sl.X, null);
        foreach (var i in new[] { sl.Low, sl.High, sl.Max })
        {
            if (i is not null)
            {
                Expr(ctx, i, null);
            }
        }

        if (x.IsInvalid)
        {
            return x;
        }

        var core = TypeUtil.CoreType(x.Type!);
        switch (core)
        {
            case Basic b when b.Is(BasicInfo.IsString):
                return Operand.Value(TypeUtil.IsUntyped(x.Type!) ? Universe.Typ(BasicKind.String) : x.Type!);
            case ArrayT a:
                return Operand.Value(new Slice(a.Elem));
            case Pointer { Elem: var pe } when TypeUtil.Under(pe) is ArrayT pa:
                return Operand.Value(new Slice(pa.Elem));
            case Slice:
                return Operand.Value(x.Type!);
        }

        return Operand.Invalid;
    }

    // ---- unary and binary ----

    private Operand UnaryExprOf(Context ctx, UnaryExpr u, GoType? hint)
    {
        switch (u.Op)
        {
            case Tok.And:
                {
                    var inner = u.X is ParenExpr p ? p.X : u.X;
                    Operand x;
                    if (inner is CompositeLit { Type: null } cl && hint is not null && TypeUtil.CoreType(hint) is Pointer hp)
                    {
                        x = CompositeLitExpr(ctx, cl, hp.Elem);
                    }
                    else
                    {
                        x = Expr(ctx, u.X, null);
                    }

                    if (x.IsInvalid)
                    {
                        return x;
                    }

                    return Operand.Value(new Pointer(x.Type!));
                }

            case Tok.Arrow:
                {
                    var x = Expr(ctx, u.X, null);
                    if (TypeUtil.CoreType(x.Type!) is ChanT c)
                    {
                        return new Operand { Mode = Mode.CommaOk, Type = c.Elem };
                    }

                    return Operand.Invalid;
                }

            case Tok.Tilde:
                Expr(ctx, u.X, null);
                return Operand.Invalid;
            default:
                {
                    var x = Expr(ctx, u.X, hint);
                    if (x.IsInvalid)
                    {
                        return x;
                    }

                    if (u.Op == Tok.Not)
                    {
                        var r = new Operand { Mode = Mode.Value, Type = x.Type };
                        if (x.Mode == Mode.Constant)
                        {
                            r.Mode = Mode.Constant;
                            r.Val = ConstValue.UnaryOp(Tok.Not, x.Val!);
                        }

                        return r;
                    }

                    if (x.Mode == Mode.Constant)
                    {
                        var v = x.Val!;
                        if (u.Op == Tok.Xor && TypeUtil.Under(x.Type!) is Basic { } bt && bt.Is(BasicInfo.IsUnsigned) && v.Kind == ConstKind.Int)
                        {
                            var size = bt.Kind switch
                            {
                                BasicKind.Uint8 => 8,
                                BasicKind.Uint16 => 16,
                                BasicKind.Uint32 => 32,
                                _ => 64,
                            };
                            var mask = (BigInteger.One << size) - 1;
                            return new Operand { Mode = Mode.Constant, Type = x.Type, Val = ConstValue.MakeInt(v.IntVal ^ mask) };
                        }

                        return new Operand { Mode = Mode.Constant, Type = x.Type, Val = ConstValue.UnaryOp(u.Op, v) };
                    }

                    return Operand.Value(x.Type!);
                }
        }
    }

    private static int UntypedRank(GoType t) => TypeUtil.Unalias(t) is Basic b
        ? b.Kind switch
        {
            BasicKind.UntypedInt => 1,
            BasicKind.UntypedRune => 2,
            BasicKind.UntypedFloat => 3,
            BasicKind.UntypedComplex => 4,
            _ => 0,
        }
        : 0;

    private Operand BinaryExprOf(Context ctx, BinaryExpr b, GoType? hint)
    {
        if (b.Op is Tok.Shl or Tok.Shr)
        {
            var xs = Expr(ctx, b.X, hint);
            var ys = Expr(ctx, b.Y, null);
            if (xs.IsInvalid)
            {
                return xs;
            }

            if (xs.Mode == Mode.Constant && ys.Mode == Mode.Constant && ys.Val!.ToInt() is { Kind: ConstKind.Int } s && s.IntVal >= 0 && s.IntVal < 100_000)
            {
                var xv = xs.Val!.ToInt();
                var t = xs.Type!;
                if (TypeUtil.IsUntyped(t) && UntypedRank(t) >= 3)
                {
                    t = Universe.Typ(BasicKind.UntypedInt);
                }

                return new Operand { Mode = Mode.Constant, Type = t, Val = ConstValue.Shift(xv, b.Op, (int)s.IntVal) };
            }

            var rt = xs.Type!;
            if (TypeUtil.IsUntyped(rt))
            {
                // Non-constant shift of an untyped constant: the type comes from context.
                rt = hint is not null && TypeUtil.IsValid(hint) && !TypeUtil.IsUntyped(hint) ? hint : Universe.Typ(BasicKind.Int);
            }

            return Operand.Value(rt);
        }

        var x = Expr(ctx, b.X, hint);
        var y = Expr(ctx, b.Y, TypeUtil.IsUntyped(x.Type!) ? hint : x.Type);
        if (x.IsInvalid || y.IsInvalid)
        {
            if (Tokens.IsComparison(b.Op) || b.Op is Tok.LAnd or Tok.LOr)
            {
                return Operand.Value(Universe.Typ(BasicKind.UntypedBool));
            }

            return x.IsInvalid ? y.IsInvalid ? x : Operand.Value(y.Type!) : Operand.Value(x.Type!);
        }

        var xt = x.Type!;
        var yt = y.Type!;
        var xu = TypeUtil.IsUntyped(xt);
        var yu = TypeUtil.IsUntyped(yt);
        GoType resultType;
        if (xu && yu)
        {
            if (TypeUtil.Unalias(xt) is Basic { Kind: BasicKind.UntypedNil })
            {
                resultType = yt;
            }
            else if (TypeUtil.Unalias(yt) is Basic { Kind: BasicKind.UntypedNil })
            {
                resultType = xt;
            }
            else
            {
                resultType = UntypedRank(xt) >= UntypedRank(yt) ? xt : yt;
            }
        }
        else if (xu)
        {
            resultType = yt;
        }
        else
        {
            resultType = xt;
        }

        if (Tokens.IsComparison(b.Op))
        {
            if (x.Mode == Mode.Constant && y.Mode == Mode.Constant && ConstValue.Compare(x.Val!, b.Op, y.Val!) is { } cmp)
            {
                return new Operand { Mode = Mode.Constant, Type = Universe.Typ(BasicKind.UntypedBool), Val = ConstValue.MakeBool(cmp) };
            }

            return Operand.Value(Universe.Typ(BasicKind.UntypedBool));
        }

        if (x.Mode == Mode.Constant && y.Mode == Mode.Constant)
        {
            var intDiv = TypeUtil.IsInteger(resultType);
            var v = ConstValue.BinaryOp(x.Val!, b.Op, y.Val!, intDiv);
            if (TypeUtil.Under(resultType) is Basic rb && !rb.Is(BasicInfo.IsUntyped))
            {
                v = v.Represent(rb);
            }

            return new Operand { Mode = Mode.Constant, Type = resultType, Val = v };
        }

        return Operand.Value(resultType);
    }
}
