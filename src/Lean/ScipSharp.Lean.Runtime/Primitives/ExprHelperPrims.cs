using System.Runtime.CompilerServices;
using System.Text;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The C++ term traversals Lean calls as externs (kernel/instantiate.cpp, abstract.cpp, replace_fn.cpp, find_fn.cpp,
/// expr_lt.cpp), over runtime <c>Expr</c> objects. Results are built with <see cref="Exprs"/>, so their cached data is
/// exactly Lean's; subterms that cannot change (by their loose bound variable range or flags) are returned as they are,
/// and shared subterms are visited once per binder depth.
/// </summary>
internal static class ExprHelperPrims
{
    // ------------------------------------------------------------------ instantiate

    /// <summary>
    /// Replace loose bound variable <c>offset + i</c> (for <c>i &lt; n</c>) by <c>subst(i)</c> lifted over <c>offset</c>
    /// binders, and lower the loose bound variables above the range by <c>n</c>.
    /// </summary>
    internal static Value InstantiateCore(Value e, int n, Func<int, Value> subst)
    {
        if (n == 0 || Exprs.LooseBVarRange(e) == 0)
        {
            return e;
        }
        var cache = ExprVisitCache.Rent();
        Func<Value, int, Value>? visit = null;
        visit = Visit; // one delegate for the whole traversal
        try
        {
            return Visit(e, 0);
        }
        finally
        {
            ExprVisitCache.Return(cache);
        }

        Value Visit(Value x, int offset)
        {
            if (Exprs.LooseBVarRange(x) <= (uint)offset)
            {
                return x;
            }
            var c = x.As<CtorObject>();
            if (c.Tag == ExprPrims.BVar)
            {
                ulong idx = c.Objs[0].Bits;
                if (idx < (ulong)offset)
                {
                    return x;
                }
                if (idx < (ulong)(offset + n))
                {
                    return Lift(subst((int)(idx - (ulong)offset)), 0, offset);
                }
                return Exprs.BVar(idx - (ulong)n);
            }
            if (cache.TryGet(c, offset, out Value done))
            {
                return done;
            }
            RuntimeHelpers.EnsureSufficientExecutionStack();
            Value r = Exprs.Rebuild(x, c, offset, visit!);
            cache.Add(c, offset, r);
            return r;
        }
    }

    /// <summary>Loose bound variables at or above <c>s</c> (under the binders crossed) move up by <c>d</c>.</summary>
    public static Value Lift(Value e, int s, int d) => d == 0 ? e : Shift(e, s, d, up: true);

    public static Value Lower(Value e, int s, int d) => d == 0 ? e : Shift(e, s, d, up: false);

    private static Value Shift(Value e, int s, int d, bool up)
    {
        if (Exprs.LooseBVarRange(e) <= (uint)s)
        {
            return e;
        }
        var cache = ExprVisitCache.Rent();
        Func<Value, int, Value>? visit = null;
        visit = Visit; // one delegate for the whole traversal
        try
        {
            return Visit(e, 0);
        }
        finally
        {
            ExprVisitCache.Return(cache);
        }

        Value Visit(Value x, int offset)
        {
            if (Exprs.LooseBVarRange(x) <= (uint)(s + offset))
            {
                return x;
            }
            var c = x.As<CtorObject>();
            if (c.Tag == ExprPrims.BVar)
            {
                ulong idx = c.Objs[0].Bits;
                return idx >= (ulong)(s + offset) ? Exprs.BVar(up ? idx + (ulong)d : idx - (ulong)d) : x;
            }
            if (cache.TryGet(c, offset, out Value done))
            {
                return done;
            }
            RuntimeHelpers.EnsureSufficientExecutionStack();
            Value r = Exprs.Rebuild(x, c, offset, visit!);
            cache.Add(c, offset, r);
            return r;
        }
    }

    private static int Int(Value n, string what) => n.IsScalar && n.Bits <= int.MaxValue ? (int)n.Bits : throw new InvalidOperationException($"{what} is too big");

    private static ArrayObject Arr(Value v) => v.As<ArrayObject>();

    /// <summary><c>Expr.instantiate e subst</c>: loose <c>bvar i</c> becomes <c>subst[i]</c>.</summary>
    [LeanExtern("lean_expr_instantiate")]
    private static Value InstantiatePrim(ReadOnlySpan<Value> a)
    {
        ArrayObject s = Arr(a[1]);
        return Own(InstantiateCore(a[0], s.Size, i => s.Data[i]));
    }

    [LeanExtern("lean_expr_instantiate1")]
    private static Value Instantiate1(ReadOnlySpan<Value> a)
    {
        Value v = a[1];
        return Own(InstantiateCore(a[0], 1, _ => v));
    }

    /// <summary><c>Expr.instantiateRev e subst</c>: loose <c>bvar i</c> becomes <c>subst[subst.size - 1 - i]</c>.</summary>
    [LeanExtern("lean_expr_instantiate_rev")]
    private static Value InstantiateRev(ReadOnlySpan<Value> a)
    {
        ArrayObject s = Arr(a[1]);
        return Own(InstantiateCore(a[0], s.Size, i => s.Data[s.Size - 1 - i]));
    }

    /// <summary><c>Expr.instantiateRange e begin end subst</c>: as <c>instantiate</c> with <c>subst[begin:end]</c>.</summary>
    [LeanExtern("lean_expr_instantiate_range")]
    private static Value InstantiateRange(ReadOnlySpan<Value> a)
    {
        ArrayObject s = Arr(a[3]);
        int b = Int(a[1], "begin"), end = Int(a[2], "end");
        if (b > end || end > s.Size)
        {
            throw new InvalidOperationException($"invalid instantiateRange args: {b}..{end} of {s.Size}");
        }
        return Own(InstantiateCore(a[0], end - b, i => s.Data[b + i]));
    }

    /// <summary><c>Expr.instantiateRevRange e begin end subst</c>: as <c>instantiateRev</c> with <c>subst[begin:end]</c>.</summary>
    [LeanExtern("lean_expr_instantiate_rev_range")]
    private static Value InstantiateRevRange(ReadOnlySpan<Value> a)
    {
        ArrayObject s = Arr(a[3]);
        int b = Int(a[1], "begin"), end = Int(a[2], "end");
        if (b > end || end > s.Size)
        {
            throw new InvalidOperationException($"invalid instantiateRevRange args: {b}..{end} of {s.Size}");
        }
        return Own(InstantiateCore(a[0], end - b, i => s.Data[end - 1 - i]));
    }

    /// <summary>A result handed to Lean as owned: if it is a subterm of a borrowed argument, the caller now holds one more reference.</summary>
    private static Value Own(Value v)
    {
        Rc.Inc(v);
        return v;
    }

    [LeanExtern("lean_expr_lift_loose_bvars")]
    private static Value LiftPrim(ReadOnlySpan<Value> a) => Own(Lift(a[0], Int(a[1], "start"), Int(a[2], "delta")));

    [LeanExtern("lean_expr_lower_loose_bvars")]
    private static Value LowerPrim(ReadOnlySpan<Value> a) => Own(Lower(a[0], Int(a[1], "start"), Int(a[2], "delta")));

    /// <summary><c>Expr.hasLooseBVar e i</c>: whether loose bound variable <c>i</c> occurs.</summary>
    [LeanExtern("lean_expr_has_loose_bvar")]
    private static Value HasLooseBVar(ReadOnlySpan<Value> a)
    {
        if (!a[1].IsScalar)
        {
            return Value.Bool(false);
        }
        ulong target = a[1].Bits;
        var seen = new HashSet<(object, ulong)>();
        var todo = new Stack<(Value, ulong)>();
        todo.Push((a[0], target));
        while (todo.Count > 0)
        {
            var (x, i) = todo.Pop();
            if (Exprs.LooseBVarRange(x) <= i)
            {
                continue;
            }
            var c = x.As<CtorObject>();
            if (c.Tag == ExprPrims.BVar)
            {
                if (c.Objs[0].Bits == i)
                {
                    return Value.Bool(true);
                }
                continue;
            }
            if (!seen.Add((c, i)))
            {
                continue;
            }
            Value[] kids = Exprs.Children(x);
            for (int k = 0; k < kids.Length; k++)
            {
                todo.Push((kids[k], i + (ulong)Exprs.ChildOffset(c.Tag, k)));
            }
        }
        return Value.Bool(false);
    }

    // ------------------------------------------------------------------ abstract

    /// <summary>
    /// Replace the free (or meta) variables <c>xs[0..n)</c> by loose bound variables, <c>xs[n-1]</c> becoming
    /// <c>bvar offset</c> and <c>xs[0]</c> <c>bvar (offset + n - 1)</c>. Subterms without free or meta variables are kept.
    /// </summary>
    internal static Value AbstractCore(Value e, int n, ReadOnlySpan<Value> xs)
    {
        if (n == 0 || !(Exprs.HasFVar(e) || Exprs.HasExprMVar(e)))
        {
            return e;
        }
        Value[] vars = xs[..n].ToArray();
        var cache = ExprVisitCache.Rent();
        Func<Value, int, Value>? visit = null;
        visit = Visit; // one delegate for the whole traversal
        try
        {
            return Visit(e, 0);
        }
        finally
        {
            ExprVisitCache.Return(cache);
        }

        Value Visit(Value x, int offset)
        {
            if (!(Exprs.HasFVar(x) || Exprs.HasExprMVar(x)))
            {
                return x;
            }
            var c = x.As<CtorObject>();
            if (c.Tag is ExprPrims.FVar or ExprPrims.MVar)
            {
                for (int i = n - 1; i >= 0; i--)
                {
                    if (vars[i].Obj is CtorObject v && v.Tag == c.Tag && Names.Equal(v.Objs[0], c.Objs[0]))
                    {
                        return Exprs.BVar((ulong)(offset + n - 1 - i));
                    }
                }
                return x;
            }
            if (cache.TryGet(c, offset, out Value done))
            {
                return done;
            }
            RuntimeHelpers.EnsureSufficientExecutionStack();
            Value r = Exprs.Rebuild(x, c, offset, visit!);
            cache.Add(c, offset, r);
            return r;
        }
    }

    [LeanExtern("lean_expr_abstract")]
    private static Value AbstractPrim(ReadOnlySpan<Value> a)
    {
        ArrayObject xs = Arr(a[1]);
        return Own(AbstractCore(a[0], xs.Size, xs.Items));
    }

    [LeanExtern("lean_expr_abstract_range")]
    private static Value AbstractRange(ReadOnlySpan<Value> a)
    {
        ArrayObject xs = Arr(a[2]);
        return Own(AbstractCore(a[0], Math.Min(Int(a[1], "n"), xs.Size), xs.Items));
    }

    // ------------------------------------------------------------------ replace / find (with Lean closures)

    private static Value Call(Value closure, Value arg)
    {
        Rc.Inc(closure);
        Rc.Inc(arg);
        return Host.ApplyClosure(closure, arg);
    }

    /// <summary>
    /// <c>Expr.replace f e</c>: pre-order; where <c>f</c> answers <c>some r</c> the subterm becomes <c>r</c>, otherwise its
    /// children are visited. A shared subterm is visited once.
    /// </summary>
    [LeanExtern("lean_replace_expr")]
    private static Value Replace(ReadOnlySpan<Value> a)
    {
        Value f = a[0];
        var cache = new Dictionary<object, Value>(ReferenceEqualityComparer.Instance);
        return Own(Visit(a[1]));

        Value Visit(Value x)
        {
            var c = x.As<CtorObject>();
            if (cache.TryGetValue(c, out Value done))
            {
                return done;
            }
            Value r;
            if (Call(f, x).Obj is CtorObject { Tag: 1 } some)
            {
                r = some.Objs[0];
            }
            else
            {
                RuntimeHelpers.EnsureSufficientExecutionStack();
                Value[] kids = Exprs.Children(x);
                for (int i = 0; i < kids.Length; i++)
                {
                    kids[i] = Visit(kids[i]);
                }
                r = Exprs.Update(x, kids);
            }
            cache[c] = r;
            return r;
        }
    }

    /// <summary><c>Expr.find? p e</c>: the first subterm (pre-order, left to right) satisfying <c>p</c>.</summary>
    [LeanExtern("lean_find_expr")]
    private static Value Find(ReadOnlySpan<Value> a) => FindCore(a[0], a[1], extended: false);

    /// <summary><c>Expr.findExt? p e</c>: <c>p</c> answers <c>found</c> (0), <c>visit</c> (1) or <c>done</c> (2, skip the subterms).</summary>
    [LeanExtern("lean_find_ext_expr")]
    private static Value FindExt(ReadOnlySpan<Value> a) => FindCore(a[0], a[1], extended: true);

    private static Value FindCore(Value p, Value e, bool extended)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var todo = new Stack<Value>();
        todo.Push(e);
        while (todo.Count > 0)
        {
            Value x = todo.Pop();
            if (!seen.Add(x.Obj!))
            {
                continue;
            }
            ulong answer = Call(p, x).Bits;
            bool found = extended ? answer == 0 : answer != 0;
            if (found)
            {
                Rc.Inc(x);
                return Value.Of(new CtorObject(1, [x]));
            }
            if (extended && answer == 2)
            {
                continue;
            }
            Value[] kids = Exprs.Children(x);
            for (int i = kids.Length - 1; i >= 0; i--)
            {
                todo.Push(kids[i]);
            }
        }
        return Value.Box(0);
    }

    // ------------------------------------------------------------------ total orders (expr_lt.cpp)

    [LeanExtern("lean_expr_quick_lt")]
    private static Value QuickLt(ReadOnlySpan<Value> a) => Value.Bool(Lt(a[0], a[1], useHash: true));

    [LeanExtern("lean_expr_lt")]
    private static Value LtPrim(ReadOnlySpan<Value> a) => Value.Bool(Lt(a[0], a[1], useHash: false));

    private static bool Eq(Value a, Value b) => ExprPrims.ExprEqv(a, b);

    /// <summary>
    /// <c>is_lt</c>: by constructor, then (with <paramref name="useHash"/>) by hash, then structurally: the first child that
    /// differs decides; names by <c>Name.cmp</c>, literals by <c>Literal.lt</c>.
    /// </summary>
    public static bool Lt(Value a, Value b, bool useHash)
    {
        while (true)
        {
            if (ReferenceEquals(a.Obj, b.Obj))
            {
                return false;
            }
            var c = a.As<CtorObject>();
            var d = b.As<CtorObject>();
            if (c.Tag != d.Tag)
            {
                return c.Tag < d.Tag;
            }
            if (useHash && Exprs.Hash(a) != Exprs.Hash(b))
            {
                return Exprs.Hash(a) < Exprs.Hash(b);
            }
            if (Eq(a, b))
            {
                return false;
            }
            switch (c.Tag)
            {
                case ExprPrims.BVar:
                    return c.Objs[0].Bits < d.Objs[0].Bits;
                case ExprPrims.Lit:
                    return LiteralLt(c.Objs[0], d.Objs[0]);
                case ExprPrims.MData:
                    if (!Eq(c.Objs[1], d.Objs[1]))
                    {
                        (a, b) = (c.Objs[1], d.Objs[1]);
                        continue;
                    }
                    return false;
                case ExprPrims.Proj:
                    if (!Eq(c.Objs[2], d.Objs[2]))
                    {
                        (a, b) = (c.Objs[2], d.Objs[2]);
                        continue;
                    }
                    int sc = NameCmp(c.Objs[0], d.Objs[0]);
                    return sc != 0 ? sc < 0 : c.Objs[1].AsNat < d.Objs[1].AsNat;
                case ExprPrims.Const:
                    int nc = NameCmp(c.Objs[0], d.Objs[0]);
                    return nc != 0 ? nc < 0 : LevelsLt(c.Objs[1], d.Objs[1], useHash);
                case ExprPrims.App:
                    if (!Eq(c.Objs[0], d.Objs[0]))
                    {
                        (a, b) = (c.Objs[0], d.Objs[0]);
                        continue;
                    }
                    (a, b) = (c.Objs[1], d.Objs[1]);
                    continue;
                case ExprPrims.Lam or ExprPrims.ForallE:
                    if (!Eq(c.Objs[1], d.Objs[1]))
                    {
                        (a, b) = (c.Objs[1], d.Objs[1]);
                        continue;
                    }
                    (a, b) = (c.Objs[2], d.Objs[2]);
                    continue;
                case ExprPrims.LetE:
                    if (c.Scalars![8] != d.Scalars![8])
                    {
                        return c.Scalars[8] < d.Scalars[8]; // nonDep first
                    }
                    if (!Eq(c.Objs[1], d.Objs[1]))
                    {
                        (a, b) = (c.Objs[1], d.Objs[1]);
                        continue;
                    }
                    if (!Eq(c.Objs[2], d.Objs[2]))
                    {
                        (a, b) = (c.Objs[2], d.Objs[2]);
                        continue;
                    }
                    (a, b) = (c.Objs[3], d.Objs[3]);
                    continue;
                case ExprPrims.Sort:
                    return LevelLt(c.Objs[0], d.Objs[0], useHash);
                case ExprPrims.FVar or ExprPrims.MVar:
                    return NameCmp(c.Objs[0], d.Objs[0]) < 0;
                default:
                    return false;
            }
        }
    }

    private static bool LiteralLt(Value x, Value y)
    {
        var a = x.As<CtorObject>();
        var b = y.As<CtorObject>();
        if (a.Tag != b.Tag)
        {
            return a.Tag < b.Tag; // natVal < strVal
        }
        return a.Tag == 0 ? a.Objs[0].AsNat < b.Objs[0].AsNat : a.Objs[0].As<StringObject>().Bytes.SequenceCompareTo(b.Objs[0].As<StringObject>().Bytes) < 0;
    }

    private static bool LevelsLt(Value xs, Value ys, bool useHash)
    {
        while (true)
        {
            if (xs.Obj is not CtorObject x)
            {
                return ys.Obj is CtorObject;
            }
            if (ys.Obj is not CtorObject y)
            {
                return false;
            }
            if (!ExprPrims.StructurallyEqual(x.Objs[0], y.Objs[0]))
            {
                return LevelLt(x.Objs[0], y.Objs[0], useHash);
            }
            (xs, ys) = (x.Objs[1], y.Objs[1]);
        }
    }

    /// <summary>Levels: by depth, then kind, then (with <paramref name="useHash"/>) hash, then structurally.</summary>
    public static bool LevelLt(Value a, Value b, bool useHash)
    {
        while (true)
        {
            if (ReferenceEquals(a.Obj, b.Obj) && a.Bits == b.Bits)
            {
                return false;
            }
            uint da = (uint)(ExprPrims.Data(a) >> 40), db = (uint)(ExprPrims.Data(b) >> 40);
            if (da != db)
            {
                return da < db;
            }
            int ka = a.Obj is CtorObject ca ? ca.Tag : 0, kb = b.Obj is CtorObject cb ? cb.Tag : 0;
            if (ka != kb)
            {
                return ka < kb;
            }
            if (useHash && (uint)ExprPrims.Data(a) != (uint)ExprPrims.Data(b))
            {
                return (uint)ExprPrims.Data(a) < (uint)ExprPrims.Data(b);
            }
            if (ExprPrims.StructurallyEqual(a, b))
            {
                return false;
            }
            var c = a.As<CtorObject>();
            var d = b.As<CtorObject>();
            switch (ka)
            {
                case Exprs.LParam or Exprs.LMVar:
                    return NameCmp(c.Objs[0], d.Objs[0]) < 0;
                case Exprs.LMax or Exprs.LIMax:
                    if (!ExprPrims.StructurallyEqual(c.Objs[0], d.Objs[0]))
                    {
                        (a, b) = (c.Objs[0], d.Objs[0]);
                        continue;
                    }
                    (a, b) = (c.Objs[1], d.Objs[1]);
                    continue;
                case Exprs.LSucc:
                    (a, b) = (c.Objs[0], d.Objs[0]);
                    continue;
                default:
                    return false;
            }
        }
    }

    /// <summary><c>Name.cmp</c>: from the root, component by component; anonymous first, numbers before strings.</summary>
    public static int NameCmp(Value x, Value y)
    {
        var xs = Components(x);
        var ys = Components(y);
        for (int i = 0; i < Math.Min(xs.Count, ys.Count); i++)
        {
            CtorObject a = xs[i], b = ys[i];
            if (a.Tag != b.Tag)
            {
                return a.Tag == 2 ? -1 : 1; // num (2) < str (1)
            }
            int r = a.Tag == 2
                ? a.Objs[1].AsNat.CompareTo(b.Objs[1].AsNat)
                : a.Objs[1].As<StringObject>().Bytes.SequenceCompareTo(b.Objs[1].As<StringObject>().Bytes);
            if (r != 0)
            {
                return Math.Sign(r);
            }
        }
        return xs.Count.CompareTo(ys.Count);
    }

    private static List<CtorObject> Components(Value n)
    {
        var r = new List<CtorObject>();
        for (Value v = n; v.Obj is CtorObject c; v = c.Objs[0])
        {
            r.Add(c);
        }
        r.Reverse();
        return r;
    }

    // ------------------------------------------------------------------ debugging

    /// <summary><c>Expr.dbgToString</c>: the C++ debugging printer (library/print.cpp, <c>print_expr_fn</c>).</summary>
    [LeanExtern("lean_expr_dbg_to_string")]
    private static Value DbgToString(ReadOnlySpan<Value> a) => Value.Of(StringObject.From(Render(a[0])));

    /// <summary>
    /// <c>print_expr_fn</c>: binders get fresh names (numeric ones become <c>x</c>, then <c>x_1</c>, … while the name is used in
    /// the body), arrows print as <c>A -> B</c>, constants with their universes, <c>Prop</c>/<c>Type</c>/<c>Sort.{u}</c>.
    /// Bound variables are named from a context instead of being substituted by free variables, as the C++ does.
    /// </summary>
    public static string Render(Value e)
    {
        var sb = new StringBuilder();
        var ctx = new List<string>(); // names of the enclosing binders, innermost last
        Print(e);
        return sb.ToString();

        void Print(Value x)
        {
            var c = x.As<CtorObject>();
            switch (c.Tag)
            {
                case ExprPrims.MVar: sb.Append('?').Append(FixedName(c.Objs[0])); break;
                case ExprPrims.FVar: sb.Append(DisplayName(c.Objs[0])); break;
                case ExprPrims.MData: PrintMData(c); break;
                case ExprPrims.Proj: PrintChild(c.Objs[2]); sb.Append('.').Append(c.Objs[1].AsNat + 1); break;
                case ExprPrims.BVar:
                    {
                        System.Numerics.BigInteger i = c.Objs[0].AsNat;
                        if (i < ctx.Count)
                        {
                            sb.Append(ctx[ctx.Count - 1 - (int)i]);
                        }
                        else
                        {
                            sb.Append('#').Append(i - ctx.Count);
                        }
                        break;
                    }
                case ExprPrims.Const: PrintConst(c); break;
                case ExprPrims.App:
                    if (c.Objs[0].As<CtorObject>().Tag == ExprPrims.App)
                    {
                        Print(c.Objs[0]);
                    }
                    else
                    {
                        PrintChild(c.Objs[0]);
                    }
                    sb.Append(' ');
                    PrintChild(c.Objs[1]);
                    break;
                case ExprPrims.LetE:
                    {
                        sb.Append(c.Scalars![8] != 0 ? "have " : "let ");
                        string n = Fresh(c.Objs[0], c.Objs[3]);
                        sb.Append(n).Append(" : ");
                        Print(c.Objs[1]);
                        sb.Append(" := ");
                        Print(c.Objs[2]);
                        sb.Append("; ");
                        ctx.Add(n);
                        Print(c.Objs[3]);
                        ctx.RemoveAt(ctx.Count - 1);
                        break;
                    }
                case ExprPrims.Lam: PrintBinding("fun", x, true); break;
                case ExprPrims.ForallE:
                    if (!IsArrow(c))
                    {
                        PrintBinding("forall", x, false);
                    }
                    else
                    {
                        PrintChild(c.Objs[1]);
                        sb.Append(" -> ");
                        ctx.Add(""); // the arrow's variable does not occur in its body (lower_loose_bvars)
                        Value body = c.Objs[2];
                        if (IsAtomic(body) || (body.As<CtorObject>() is { Tag: ExprPrims.ForallE } bf && IsArrow(bf)))
                        {
                            Print(body);
                        }
                        else
                        {
                            PrintChild(body);
                        }
                        ctx.RemoveAt(ctx.Count - 1);
                    }
                    break;
                case ExprPrims.Sort: PrintSort(c.Objs[0]); break;
                case ExprPrims.Lit:
                    {
                        var l = c.Objs[0].As<CtorObject>();
                        if (l.Tag == 0)
                        {
                            sb.Append(l.Objs[0].AsNat.ToString(System.Globalization.CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            sb.Append('"').Append(l.Objs[0].As<StringObject>().ToString().Replace("\"", "\\\"", StringComparison.Ordinal)).Append('"');
                        }
                        break;
                    }
            }
        }

        static bool IsAtomic(Value x)
        {
            var c = x.As<CtorObject>();
            return c.Tag switch
            {
                ExprPrims.Const or ExprPrims.Sort or ExprPrims.BVar or ExprPrims.Lit or ExprPrims.MVar or ExprPrims.FVar => true,
                ExprPrims.Proj => IsAtomic(c.Objs[2]),
                _ => false,
            };
        }

        void PrintChild(Value x)
        {
            if (IsAtomic(x))
            {
                Print(x);
            }
            else
            {
                sb.Append('(');
                Print(x);
                sb.Append(')');
            }
        }

        // is_arrow: a default-binder pi whose body does not use its variable
        static bool IsArrow(CtorObject pi) => pi.Scalars![8] == 0 && !HasLooseBVar(pi.Objs[2], 0);

        void PrintBinding(string keyword, Value e, bool isLambda)
        {
            int kind = e.As<CtorObject>().Tag;
            int pushed = 0;
            sb.Append(keyword);
            while (e.As<CtorObject>() is var b && b.Tag == kind && !(kind == ExprPrims.ForallE && IsArrow(b)))
            {
                sb.Append(' ');
                string n = Fresh(b.Objs[0], b.Objs[2]);
                byte bi = b.Scalars![8]; // default 0, implicit 1, strictImplicit 2, instImplicit 3
                sb.Append(bi switch { 1 => "{", 3 => "[", 2 => "{{", _ => "(" }).Append(n).Append(" : ");
                Print(b.Objs[1]);
                sb.Append(bi switch { 1 => "}", 3 => "]", 2 => "}}", _ => ")" });
                ctx.Add(n);
                pushed++;
                e = b.Objs[2];
            }
            sb.Append(isLambda ? " => " : ", ");
            Print(e);
            ctx.RemoveRange(ctx.Count - pushed, pushed);
        }

        void PrintConst(CtorObject c)
        {
            sb.Append(DisplayName(c.Objs[0]));
            var levels = Lists.Items(c.Objs[1]).ToList();
            if (levels.Count > 0)
            {
                sb.Append(".{");
                for (int i = 0; i < levels.Count; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(", ");
                    }
                    PrintLevel(levels[i]);
                }
                sb.Append('}');
            }
        }

        void PrintSort(Value l)
        {
            if (LevelKind(l) == Exprs.LZero)
            {
                sb.Append("Prop");
            }
            else if (LevelKind(l) == Exprs.LSucc && LevelKind(l.As<CtorObject>().Objs[0]) == Exprs.LZero)
            {
                sb.Append("Type");
            }
            else if (LevelKind(l) == Exprs.LSucc)
            {
                sb.Append("Type.{");
                PrintLevel(l.As<CtorObject>().Objs[0]);
                sb.Append('}');
            }
            else
            {
                sb.Append("Sort.{");
                PrintLevel(l);
                sb.Append('}');
            }
        }

        void PrintLevel(Value l)
        {
            if (IsExplicit(l))
            {
                sb.Append(Exprs.LevelDepth(l));
                return;
            }
            var c = l.As<CtorObject>();
            switch (c.Tag)
            {
                case Exprs.LParam: sb.Append(DisplayName(c.Objs[0])); break;
                case Exprs.LMVar: sb.Append('?').Append(DisplayName(c.Objs[0])); break;
                case Exprs.LSucc: sb.Append("succ "); PrintLevelChild(c.Objs[0]); break;
                default:
                    {
                        int kind = c.Tag;
                        sb.Append(kind == Exprs.LMax ? "max " : "imax ");
                        PrintLevelChild(c.Objs[0]);
                        while (LevelKind(c.Objs[1]) == kind)
                        {
                            c = c.Objs[1].As<CtorObject>();
                            sb.Append(' ');
                            PrintLevelChild(c.Objs[0]);
                        }
                        sb.Append(' ');
                        PrintLevelChild(c.Objs[1]);
                        break;
                    }
            }
        }

        void PrintLevelChild(Value l)
        {
            if (IsExplicit(l) || LevelKind(l) is Exprs.LParam or Exprs.LMVar)
            {
                PrintLevel(l);
            }
            else
            {
                sb.Append('(');
                PrintLevel(l);
                sb.Append(')');
            }
        }

        static int LevelKind(Value l) => l.Obj is CtorObject c ? c.Tag : Exprs.LZero;

        static bool IsExplicit(Value l) => LevelKind(l) switch
        {
            Exprs.LZero => true,
            Exprs.LSucc => IsExplicit(l.As<CtorObject>().Objs[0]),
            _ => false,
        };

        void PrintMData(CtorObject c)
        {
            sb.Append("[mdata ");
            foreach (Value entry in Lists.Items(c.Objs[0]))
            {
                var kv = entry.As<CtorObject>();
                sb.Append(DisplayName(kv.Objs[0])).Append(':');
                Value v = kv.Objs[1];
                var dv = v.Obj as CtorObject;
                int tag = dv?.Tag ?? (int)v.Bits;
                switch (tag)
                {
                    case 0: sb.Append(dv!.Objs[0].As<StringObject>().ToString().Replace("\"", "\\\"", StringComparison.Ordinal)); break; // ofString
                    case 1: sb.Append(dv is null ? "0" : dv.Scalars![0] != 0 ? "1" : "0"); break;                                        // ofBool
                    case 2: sb.Append(DisplayName(dv!.Objs[0])); break;                                                                       // ofName
                    case 3: sb.Append(dv!.Objs[0].AsNat); break;                                                                              // ofNat
                }
                sb.Append(' ');
            }
            Print(c.Objs[1]);
            sb.Append(']');
        }

        // binding_body_fresh: numeric names become `x`; then `n_1`, `n_2`, … while the name is used in the body
        string Fresh(Value name, Value body)
        {
            string baseName = IsNumerical(name) ? "x" : DisplayName(name);
            string n = baseName;
            for (int i = 1; IsUsed(body, n); i++)
            {
                n = AppendIndex(name, baseName, i);
            }
            return n;
        }

        // is_used_name: a constant whose root is `n`, a free variable named `n`, or (substituted in the C++) an enclosing binder named `n`
        bool IsUsed(Value body, string n)
        {
            var todo = new Stack<(Value, int)>();
            todo.Push((body, 1)); // the binder itself is bound 0 inside the body
            while (todo.Count > 0)
            {
                var (x, depth) = todo.Pop();
                var c = x.As<CtorObject>();
                switch (c.Tag)
                {
                    case ExprPrims.Const when RootString(c.Objs[0]) == n: return true;
                    case ExprPrims.FVar when DisplayName(c.Objs[0]) == n: return true;
                    case ExprPrims.BVar:
                        {
                            System.Numerics.BigInteger i = c.Objs[0].AsNat;
                            if (i >= depth && i - depth < ctx.Count && ctx[ctx.Count - 1 - (int)(i - depth)] == n)
                            {
                                return true;
                            }
                            break;
                        }
                    case ExprPrims.App: todo.Push((c.Objs[0], depth)); todo.Push((c.Objs[1], depth)); break;
                    case ExprPrims.Lam or ExprPrims.ForallE: todo.Push((c.Objs[1], depth)); todo.Push((c.Objs[2], depth + 1)); break;
                    case ExprPrims.LetE: todo.Push((c.Objs[1], depth)); todo.Push((c.Objs[2], depth)); todo.Push((c.Objs[3], depth + 1)); break;
                    case ExprPrims.MData: todo.Push((c.Objs[1], depth)); break;
                    case ExprPrims.Proj: todo.Push((c.Objs[2], depth)); break;
                }
            }
            return false;
        }
    }

    private static bool HasLooseBVar(Value e, int i) =>
        Exprs.LooseBVarRange(e) > i && ContainsBVar(e, i);

    private static bool ContainsBVar(Value e, int i)
    {
        var todo = new Stack<(Value, int)>();
        todo.Push((e, i));
        while (todo.Count > 0)
        {
            var (x, k) = todo.Pop();
            if (Exprs.LooseBVarRange(x) <= k)
            {
                continue;
            }
            var c = x.As<CtorObject>();
            switch (c.Tag)
            {
                case ExprPrims.BVar when c.Objs[0].AsNat == k: return true;
                case ExprPrims.App: todo.Push((c.Objs[0], k)); todo.Push((c.Objs[1], k)); break;
                case ExprPrims.Lam or ExprPrims.ForallE: todo.Push((c.Objs[1], k)); todo.Push((c.Objs[2], k + 1)); break;
                case ExprPrims.LetE: todo.Push((c.Objs[1], k)); todo.Push((c.Objs[2], k)); todo.Push((c.Objs[3], k + 1)); break;
                case ExprPrims.MData: todo.Push((c.Objs[1], k)); break;
                case ExprPrims.Proj: todo.Push((c.Objs[2], k)); break;
            }
        }
        return false;
    }

    /// <summary><c>operator&lt;&lt;(name)</c>: components joined by dots, an empty string component as <c>«»</c>, anonymous as <c>[anonymous]</c>.</summary>
    private static string DisplayName(Value n) => n.Obj is null ? "[anonymous]"
        : string.Join('.', Components(n).Select(c => c.Tag == 1 ? (c.Objs[1].As<StringObject>().ToString() is { Length: > 0 } str ? str : "«»")
            : c.Objs[1].AsNat.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    private static string? RootString(Value n) => n.Obj is null ? null : Components(n)[0] is var r && r.Tag == 1 ? r.Objs[1].As<StringObject>().ToString() : null;

    private static bool IsNumerical(Value n) => n.Obj is not null && Components(n)[0].Tag == 2;

    /// <summary><c>Name.appendIndexAfter</c>: <c>s_i</c> on the last string component, else a numeric component.</summary>
    private static string AppendIndex(Value name, string display, int i) =>
        IsNumerical(name) || name.Obj is null || Components(name)[^1].Tag == 1 ? display + "_" + i : display + "." + i;

    /// <summary><c>fix_name</c> then display: a numeric root component prints as <c>M</c>.</summary>
    private static string FixedName(Value n) => n.Obj is null ? "[anonymous]"
        : string.Join('.', Components(n).Select((c, k) => k == 0 && c.Tag == 2 ? "M"
            : c.Tag == 1 ? (c.Objs[1].As<StringObject>().ToString() is { Length: > 0 } str ? str : "«»") : c.Objs[1].AsNat.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    private static string NameStr(Value n) => string.Join('.', Components(n).Select(c => c.Tag == 1 ? c.Objs[1].As<StringObject>().ToString() : c.Objs[1].AsNat.ToString(System.Globalization.CultureInfo.InvariantCulture)));
}
