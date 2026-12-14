using ScipSharp.Lean.Runtime.Primitives;
using static ScipSharp.Lean.Kernel.Export.LeanHash;

namespace ScipSharp.Lean.Runtime;

/// <summary>
/// Building <c>Lean.Expr</c> and <c>Lean.Level</c> runtime objects with their cached data computed exactly as Lean's
/// computed fields do (Lean/Expr.lean, Lean/Level.lean): the C++ helpers (instantiate, abstract, …) build terms, and the
/// elaborator compares their hashes. Single-field structures (<c>FVarId</c>, <c>MVarId</c>, <c>LMVarId</c>) are their
/// <c>Name</c> at runtime, hashed by their derived instance; <c>BinderInfo</c> is a byte. Checked against every node of core's <c>.olean</c> files and against Lean's own
/// constructors (tests).
/// </summary>
public static class Exprs
{
    // ------------------------------------------------------------------ levels: zero 0, succ 1, max 2, imax 3, param 4, mvar 5

    public const int LZero = 0, LSucc = 1, LMax = 2, LIMax = 3, LParam = 4, LMVar = 5;

    public static uint LevelHash(Value l) => (uint)ExprPrims.Data(l);

    public static uint LevelDepth(Value l) => (uint)(ExprPrims.Data(l) >> 40);

    public static bool LevelHasMVar(Value l) => ((ExprPrims.Data(l) >> 32) & 1) != 0;

    public static bool LevelHasParam(Value l) => ((ExprPrims.Data(l) >> 33) & 1) != 0;

    private static ulong LevelData(ulong h, ulong depth, bool hasMVar, bool hasParam)
    {
        if (depth >= 1UL << 24)
        {
            throw new InvalidOperationException("universe level depth is too big");
        }
        return (h & uint.MaxValue) | (hasMVar ? 1UL << 32 : 0) | (hasParam ? 1UL << 33 : 0) | depth << 40;
    }

    /// <remarks>
    /// The node takes a reference to each child: the C# helpers that build nodes (<c>instantiate</c>, <c>abstract</c>,
    /// <c>instantiateMVars</c>, the kernel bridge) reuse existing subterms and share cached results between parents. A fresh
    /// child is then counted once too many, which only keeps it from being updated in place; too few would let a shared
    /// object look exclusive to Lean code that reuses exclusive objects in place.
    /// </remarks>
    private static Value Node(int tag, ReadOnlySpan<Value> objs, ulong data, int extraScalarBytes = 0, byte extra = 0)
    {
        foreach (Value child in objs)
        {
            Rc.Inc(child);
        }
        var node = new CtorObject(tag, objs, 8 + extraScalarBytes);
        Span<byte> scalars = node.Scalars;
        BitConverter.TryWriteBytes(scalars, data);
        if (extraScalarBytes > 0)
        {
            scalars[8] = extra;
        }
        return Value.Of(node);
    }

    /// <summary><c>Level.zero</c>: a nullary constructor, so the scalar <c>box(0)</c> (its data is computed on access).</summary>
    public static Value LevelZero() => Value.Box(0);

    public static Value LevelSucc(Value u) => Node(LSucc, [u], LevelData(Mix(2243, LevelHash(u)), LevelDepth(u) + 1UL, LevelHasMVar(u), LevelHasParam(u)));

    public static Value LevelMax(Value u, Value v) => LevelBin(LMax, 2251, u, v);

    public static Value LevelIMax(Value u, Value v) => LevelBin(LIMax, 2267, u, v);

    /// <summary>The constructor of a level (<see cref="LZero"/> for the boxed <c>Level.zero</c>).</summary>
    public static int LevelKind(Value l) => l.Obj is CtorObject c ? c.Tag : LZero;

    private static bool LevelIsExplicit(Value l)
    {
        while (LevelKind(l) == LSucc)
        {
            l = l.As<CtorObject>().Objs[0];
        }
        return LevelKind(l) == LZero;
    }

    private static (Value Base, int Offset) LevelToOffset(Value l)
    {
        int k = 0;
        while (LevelKind(l) == LSucc)
        {
            l = l.As<CtorObject>().Objs[0];
            k++;
        }
        return (l, k);
    }

    /// <summary>C++ <c>is_not_zero</c>: the level is at least 1 for every assignment.</summary>
    public static bool LevelIsNotZero(Value l) => LevelKind(l) switch
    {
        LSucc => true,
        LMax => LevelIsNotZero(l.As<CtorObject>().Objs[0]) || LevelIsNotZero(l.As<CtorObject>().Objs[1]),
        LIMax => LevelIsNotZero(l.As<CtorObject>().Objs[1]),
        _ => false,
    };

    private static bool LevelEq(Value a, Value b) => Primitives.ExprPrims.StructurallyEqual(a, b);

    /// <summary>
    /// C++ <c>mk_max</c> (kernel/level.cpp): <c>max</c> with the cheap simplifications. Returns one of its arguments when
    /// it simplifies (borrowed, like them), a new node otherwise.
    /// </summary>
    public static Value LevelMkMax(Value l1, Value l2)
    {
        if (LevelIsExplicit(l1) && LevelIsExplicit(l2))
        {
            return LevelDepth(l1) >= LevelDepth(l2) ? l1 : l2;
        }
        if (LevelEq(l1, l2))
        {
            return l1;
        }
        if (LevelKind(l1) == LZero)
        {
            return l2;
        }
        if (LevelKind(l2) == LZero)
        {
            return l1;
        }
        if (LevelKind(l2) == LMax && (LevelEq(l2.As<CtorObject>().Objs[0], l1) || LevelEq(l2.As<CtorObject>().Objs[1], l1)))
        {
            return l2;
        }
        if (LevelKind(l1) == LMax && (LevelEq(l1.As<CtorObject>().Objs[0], l2) || LevelEq(l1.As<CtorObject>().Objs[1], l2)))
        {
            return l1;
        }
        var (b1, k1) = LevelToOffset(l1);
        var (b2, k2) = LevelToOffset(l2);
        if (LevelEq(b1, b2))
        {
            return k1 > k2 ? l1 : l2;
        }
        return LevelMax(l1, l2);
    }

    /// <summary>C++ <c>mk_imax</c>: <c>imax</c> with the cheap simplifications (<c>imax u (succ v)</c> is a <c>max</c>).</summary>
    public static Value LevelMkIMax(Value l1, Value l2)
    {
        if (LevelIsNotZero(l2))
        {
            return LevelMkMax(l1, l2);
        }
        if (LevelKind(l2) == LZero)
        {
            return l2;
        }
        if (LevelKind(l1) == LZero || (LevelKind(l1) == LSucc && LevelKind(l1.As<CtorObject>().Objs[0]) == LZero))
        {
            return l2;
        }
        if (LevelEq(l1, l2))
        {
            return l1;
        }
        return LevelIMax(l1, l2);
    }

    private static Value LevelBin(int tag, ulong seed, Value u, Value v) =>
        Node(tag, [u, v], LevelData(Mix(seed, Mix(LevelHash(u), LevelHash(v))), Math.Max(LevelDepth(u), LevelDepth(v)) + 1UL,
            LevelHasMVar(u) || LevelHasMVar(v), LevelHasParam(u) || LevelHasParam(v)));

    public static Value LevelParam(Value name) => Node(LParam, [name], LevelData(Mix(2239, Names.Hash(name)), 0, false, true));

    /// <summary>
    /// The hash of an <c>FVarId</c>/<c>MVarId</c>/<c>LMVarId</c> (a structure holding a <c>Name</c>, unboxed at runtime): its
    /// derived <c>Hashable</c> instance mixes the constructor index first, <c>mixHash 0 (hash name)</c>.
    /// </summary>
    private static ulong IdHash(Value id) => Mix(0, Names.Hash(id));

    public static Value LevelMVar(Value id) => Node(LMVar, [id], LevelData(Mix(2237, IdHash(id)), 0, true, false));

    // ------------------------------------------------------------------ expressions

    public static ulong Data(Value e) => ExprPrims.Data(e);

    public static uint Hash(Value e) => (uint)Data(e);

    public static uint Depth(Value e) => (uint)((Data(e) >> 32) & 255);

    public static uint LooseBVarRange(Value e) => (uint)(Data(e) >> 44);

    public static bool HasFVar(Value e) => ((Data(e) >> 40) & 1) != 0;

    public static bool HasExprMVar(Value e) => ((Data(e) >> 41) & 1) != 0;

    public static bool HasLevelMVar(Value e) => ((Data(e) >> 42) & 1) != 0;

    public static bool HasLevelParam(Value e) => ((Data(e) >> 43) & 1) != 0;

    public static bool HasMVar(Value e) => ((Data(e) >> 41) & 3) != 0;

    public static int Kind(Value e) => e.As<CtorObject>().Tag;

    public static Value Field(Value e, int i) => e.As<CtorObject>().Objs[i];

    public static byte BinderInfo(Value e) => e.As<CtorObject>().Scalars![8];

    /// <summary><c>Expr.mkData</c> (the extern <c>lean_expr_mk_data</c>).</summary>
    public static ulong MkData(ulong h, ulong looseBVarRange = 0, ulong approxDepth = 0, bool hasFVar = false, bool hasExprMVar = false, bool hasLevelMVar = false, bool hasLevelParam = false)
    {
        if (looseBVarRange > (1UL << 20) - 1)
        {
            throw new InvalidOperationException("bound variable index is too big");
        }
        return (h & uint.MaxValue) | (Math.Min(approxDepth, 255UL) << 32) | (hasFVar ? 1UL << 40 : 0) | (hasExprMVar ? 1UL << 41 : 0)
            | (hasLevelMVar ? 1UL << 42 : 0) | (hasLevelParam ? 1UL << 43 : 0) | looseBVarRange << 44;
    }

    /// <summary><c>hash</c> of a <c>Nat</c>: <c>UInt64.ofNat</c> (wraps).</summary>
    public static ulong NatHash(Value n) => n.Obj is MpzObject m ? (ulong)(m.Value & ulong.MaxValue) : n.Bits;

    public static Value BVar(Value idx)
    {
        if (!idx.IsScalar || idx.Bits >= (1UL << 20) - 1)
        {
            throw new InvalidOperationException("bound variable index is too big");
        }
        return Node(ExprPrims.BVar, [idx], MkData(Mix(7, idx.Bits), idx.Bits + 1));
    }

    public static Value BVar(ulong idx) => BVar(Value.Box(idx));

    public static Value FVar(Value id) => Node(ExprPrims.FVar, [id], MkData(Mix(13, IdHash(id)), 0, 0, hasFVar: true));

    public static Value MVar(Value id) => Node(ExprPrims.MVar, [id], MkData(Mix(17, IdHash(id)), 0, 0, hasExprMVar: true));

    public static Value Sort(Value u) => Node(ExprPrims.Sort, [u], MkData(Mix(11, LevelHash(u)), 0, 0, false, false, LevelHasMVar(u), LevelHasParam(u)));

    /// <summary><c>hash</c> of a <c>List Level</c>: <c>foldl (mixHash · hash) 7</c>.</summary>
    public static ulong LevelsHash(Value levels)
    {
        ulong h = 7;
        for (Value l = levels; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            h = Mix(h, LevelHash(cons.Objs[0]));
        }
        return h;
    }

    public static Value Const(Value name, Value levels)
    {
        bool mv = false, pr = false;
        for (Value l = levels; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            mv |= LevelHasMVar(cons.Objs[0]);
            pr |= LevelHasParam(cons.Objs[0]);
        }
        return Node(ExprPrims.Const, [name, levels], MkData(Mix(5, Mix(Names.Hash(name), LevelsHash(levels))), 0, 0, false, false, mv, pr));
    }

    public static Value App(Value f, Value a) => Node(ExprPrims.App, [f, a], ExprPrims.AppData(Data(f), Data(a)));

    private static ulong BinderData(Value t, Value b)
    {
        ulong d = Math.Max(Depth(t), Depth(b)) + 1UL;
        ulong br = LooseBVarRange(b);
        return MkData(Mix(d, Mix(Hash(t), Hash(b))), Math.Max(LooseBVarRange(t), br == 0 ? 0 : br - 1), d,
            HasFVar(t) || HasFVar(b), HasExprMVar(t) || HasExprMVar(b), HasLevelMVar(t) || HasLevelMVar(b), HasLevelParam(t) || HasLevelParam(b));
    }

    public static Value Lam(Value name, Value type, Value body, byte binderInfo) => Node(ExprPrims.Lam, [name, type, body], BinderData(type, body), 1, binderInfo);

    public static Value ForallE(Value name, Value type, Value body, byte binderInfo) => Node(ExprPrims.ForallE, [name, type, body], BinderData(type, body), 1, binderInfo);

    public static Value LetE(Value name, Value type, Value value, Value body, bool nonDep)
    {
        ulong d = Math.Max(Math.Max(Depth(type), Depth(value)), Depth(body)) + 1UL;
        ulong br = LooseBVarRange(body);
        ulong data = MkData(Mix(d, Mix(Hash(type), Mix(Hash(value), Hash(body)))),
            Math.Max(Math.Max(LooseBVarRange(type), LooseBVarRange(value)), br == 0 ? 0 : br - 1), d,
            HasFVar(type) || HasFVar(value) || HasFVar(body), HasExprMVar(type) || HasExprMVar(value) || HasExprMVar(body),
            HasLevelMVar(type) || HasLevelMVar(value) || HasLevelMVar(body), HasLevelParam(type) || HasLevelParam(value) || HasLevelParam(body));
        return Node(ExprPrims.LetE, [name, type, value, body], data, 1, nonDep ? (byte)1 : (byte)0);
    }

    /// <summary><c>Literal.hash</c>: a <c>natVal</c> (constructor 0) hashes its <c>Nat</c>, a <c>strVal</c> (1) its string.</summary>
    public static ulong LiteralHash(Value lit)
    {
        var c = lit.As<CtorObject>();
        return c.Tag == 0 ? NatHash(c.Objs[0]) : Murmur64A(c.Objs[0].As<StringObject>().Bytes, 11);
    }

    public static Value Lit(Value lit) => Node(ExprPrims.Lit, [lit], MkData(Mix(3, LiteralHash(lit))));

    public static Value MData(Value m, Value e)
    {
        ulong d = Depth(e) + 1UL;
        return Node(ExprPrims.MData, [m, e], MkData(Mix(d, Hash(e)), LooseBVarRange(e), d, HasFVar(e), HasExprMVar(e), HasLevelMVar(e), HasLevelParam(e)));
    }

    public static Value Proj(Value structName, Value idx, Value e)
    {
        ulong d = Depth(e) + 1UL;
        return Node(ExprPrims.Proj, [structName, idx, e], MkData(Mix(d, Mix(Names.Hash(structName), Mix(NatHash(idx), Hash(e)))),
            LooseBVarRange(e), d, HasFVar(e), HasExprMVar(e), HasLevelMVar(e), HasLevelParam(e)));
    }

    // ------------------------------------------------------------------ updating (keeps the node when nothing changed, as Lean's update functions do)

    /// <summary>A node like <paramref name="e"/> with new children (in field order of the children that are expressions).</summary>
    public static Value Update(Value e, Value[] children)
    {
        var c = e.As<CtorObject>();
        switch (c.Tag)
        {
            case ExprPrims.App:
                return Same(c.Objs[0], children[0]) && Same(c.Objs[1], children[1]) ? e : App(children[0], children[1]);
            case ExprPrims.Lam or ExprPrims.ForallE:
                if (Same(c.Objs[1], children[0]) && Same(c.Objs[2], children[1]))
                {
                    return e;
                }
                return c.Tag == ExprPrims.Lam ? Lam(c.Objs[0], children[0], children[1], c.Scalars![8]) : ForallE(c.Objs[0], children[0], children[1], c.Scalars![8]);
            case ExprPrims.LetE:
                if (Same(c.Objs[1], children[0]) && Same(c.Objs[2], children[1]) && Same(c.Objs[3], children[2]))
                {
                    return e;
                }
                return LetE(c.Objs[0], children[0], children[1], children[2], c.Scalars![8] != 0);
            case ExprPrims.MData:
                return Same(c.Objs[1], children[0]) ? e : MData(c.Objs[0], children[0]);
            case ExprPrims.Proj:
                return Same(c.Objs[2], children[0]) ? e : Proj(c.Objs[0], c.Objs[1], children[0]);
            default:
                return e;
        }
    }

    /// <summary>
    /// <paramref name="x"/> with each expression child replaced by <paramref name="visit"/>(child, offset under it): the
    /// node itself when nothing changed. Like <see cref="Children"/> then <see cref="Update"/>, without the array.
    /// </summary>
    public static Value Rebuild(Value x, CtorObject c, int offset, Func<Value, int, Value> visit)
    {
        Span<Value> o = c.Objs;
        switch (c.Tag)
        {
            case ExprPrims.App:
                {
                    Value f = visit(o[0], offset), a = visit(o[1], offset);
                    return Same(f, o[0]) && Same(a, o[1]) ? x : App(f, a);
                }
            case ExprPrims.Lam or ExprPrims.ForallE:
                {
                    Value t = visit(o[1], offset), b = visit(o[2], offset + 1);
                    if (Same(t, o[1]) && Same(b, o[2]))
                    {
                        return x;
                    }
                    return c.Tag == ExprPrims.Lam ? Lam(o[0], t, b, c.Scalars![8]) : ForallE(o[0], t, b, c.Scalars![8]);
                }
            case ExprPrims.LetE:
                {
                    Value t = visit(o[1], offset), v = visit(o[2], offset), b = visit(o[3], offset + 1);
                    return Same(t, o[1]) && Same(v, o[2]) && Same(b, o[3]) ? x : LetE(o[0], t, v, b, c.Scalars![8] != 0);
                }
            case ExprPrims.MData:
                {
                    Value e = visit(o[1], offset);
                    return Same(e, o[1]) ? x : MData(o[0], e);
                }
            case ExprPrims.Proj:
                {
                    Value e = visit(o[2], offset);
                    return Same(e, o[2]) ? x : Proj(o[0], o[1], e);
                }
            default:
                return x;
        }
    }

    private static bool Same(Value a, Value b) => ReferenceEquals(a.Obj, b.Obj) && a.Bits == b.Bits;

    /// <summary>The children of <paramref name="e"/> that are expressions, in field order.</summary>
    public static Value[] Children(Value e)
    {
        var c = e.As<CtorObject>();
        return c.Tag switch
        {
            ExprPrims.App => [c.Objs[0], c.Objs[1]],
            ExprPrims.Lam or ExprPrims.ForallE => [c.Objs[1], c.Objs[2]],
            ExprPrims.LetE => [c.Objs[1], c.Objs[2], c.Objs[3]],
            ExprPrims.MData => [c.Objs[1]],
            ExprPrims.Proj => [c.Objs[2]],
            _ => [],
        };
    }

    /// <summary>How many binders a child sits under (body of a lambda/forall/let: 1).</summary>
    public static int ChildOffset(int kind, int child) => kind switch
    {
        ExprPrims.Lam or ExprPrims.ForallE => child == 1 ? 1 : 0,
        ExprPrims.LetE => child == 2 ? 1 : 0,
        _ => 0,
    };
}
