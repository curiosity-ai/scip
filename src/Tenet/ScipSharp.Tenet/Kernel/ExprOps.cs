using System.Runtime.CompilerServices;

namespace ScipSharp.Tenet.Kernel;

/// <summary>
/// Traversals and substitutions on expressions: replace, instantiate, abstract, lift, level instantiation,
/// beta reduction, and the small syntactic helpers the type checker and the inductive module need.
/// </summary>
public static class ExprOps
{
    private sealed class RefOffsetComparer : IEqualityComparer<(Expr, int)>
    {
        public static readonly RefOffsetComparer Instance = new();
        public bool Equals((Expr, int) x, (Expr, int) y) => ReferenceEquals(x.Item1, y.Item1) && x.Item2 == y.Item2;
        public int GetHashCode((Expr, int) p) => HashCode.Combine(RuntimeHelpers.GetHashCode(p.Item1), p.Item2);
    }

    /// <summary>
    /// Rebuild <paramref name="e"/> bottom-up. <paramref name="f"/> receives each subterm with the number of binders
    /// above it; returning non-null replaces that subterm without descending. Results for shared subterms are cached.
    /// </summary>
    /// <summary>
    /// A per-thread pool of the memo tables <see cref="Replace"/> needs.
    ///
    /// The memo itself is load-bearing: without it, checking Init goes from 387M node visits to 3,361M,
    /// because Lean's terms are shared DAGs and a hit skips a whole subtree. What is not load-bearing is
    /// allocating a fresh table for each of the 21 million calls, growing it to a dozen entries, and
    /// throwing it away. Reusing one per thread keeps the memo and drops the allocation.
    ///
    /// A stack rather than a single slot because Replace nests: `Instantiate`'s substitution calls
    /// `LiftLooseBVars`, which calls Replace again on the same thread, and the inner call must not clear
    /// the outer call's table.
    /// </summary>
    [ThreadStatic] private static Stack<Dictionary<(Expr, int), Expr>>? t_cachePool;

    /// <summary>Tables that grew past this are dropped rather than pooled, so one huge term does not
    /// leave a huge table parked on every worker for the rest of the run.</summary>
    private const int MaxPooledCache = 1 << 16;

    private static Dictionary<(Expr, int), Expr> RentCache()
    {
        Stack<Dictionary<(Expr, int), Expr>> pool = t_cachePool ??= new();
        return pool.Count > 0 ? pool.Pop() : new Dictionary<(Expr, int), Expr>(RefOffsetComparer.Instance);
    }

    private static void ReturnCache(Dictionary<(Expr, int), Expr> cache)
    {
        if (cache.Count > MaxPooledCache)
        {
            return;
        }
        cache.Clear();
        (t_cachePool ??= new()).Push(cache);
    }

    /// <summary>A substitution applied by <see cref="Replace{T}"/>: returns the replacement of a subterm, or null to descend.</summary>
    public interface IReplacer
    {
        Expr? Visit(Expr t, int offset);
    }

    /// <summary>Adapts a delegate to <see cref="IReplacer"/> for the public <see cref="Replace(Expr, Func{Expr, int, Expr?})"/>.</summary>
    private readonly struct FuncReplacer(Func<Expr, int, Expr?> f) : IReplacer
    {
        public Expr? Visit(Expr t, int offset) => f(t, offset);
    }

    public static Expr Replace(Expr e, Func<Expr, int, Expr?> f)
    {
        var r = new FuncReplacer(f);
        return Replace(e, ref r);
    }

    /// <summary>
    /// <see cref="Replace(Expr, Func{Expr, int, Expr?})"/> with the substitution as a struct, so the JIT specializes the
    /// walk for it and no delegate or closure is allocated per call. A <c>ref struct</c> is allowed, so a substitution
    /// can hold a <see cref="ReadOnlySpan{T}"/> of its terms instead of copying them to an array.
    /// </summary>
    public static Expr Replace<T>(Expr e, ref T f) where T : IReplacer, allows ref struct
    {
        Dictionary<(Expr, int), Expr> cache = RentCache();
        try
        {
            return ReplaceGo(e, 0, 0, ref f, cache);
        }
        finally
        {
            ReturnCache(cache);
        }
    }

    private static Expr ReplaceGo<T>(Expr t, int offset, int depth, ref T f, Dictionary<(Expr, int), Expr> cache) where T : IReplacer, allows ref struct
    {
        StackGuard.CheckEvery(depth);
        bool compound = t.Kind is ExprKind.App or ExprKind.Lam or ExprKind.Pi or ExprKind.Let or ExprKind.Proj;
        if (compound && cache.TryGetValue((t, offset), out Expr? hit))
        {
            return hit;
        }
        Expr? r = f.Visit(t, offset);
        if (r is null)
        {
            int d = depth + 1;
            switch (t)
            {
                case AppExpr a:
                    {
                        Expr nf = ReplaceGo(a.Fn, offset, d, ref f, cache);
                        Expr na = ReplaceGo(a.Arg, offset, d, ref f, cache);
                        r = ReferenceEquals(nf, a.Fn) && ReferenceEquals(na, a.Arg) ? t : Expr.App(nf, na);
                        break;
                    }
                case BindingExpr b:
                    r = b.Update(ReplaceGo(b.Domain, offset, d, ref f, cache), ReplaceGo(b.Body, offset + 1, d, ref f, cache));
                    break;
                case LetExpr l:
                    r = l.Update(ReplaceGo(l.Type, offset, d, ref f, cache), ReplaceGo(l.Value, offset, d, ref f, cache), ReplaceGo(l.Body, offset + 1, d, ref f, cache));
                    break;
                case ProjExpr p:
                    r = p.Update(ReplaceGo(p.Struct, offset, d, ref f, cache));
                    break;
                default:
                    r = t;
                    break;
            }
        }
        if (compound)
        {
            cache[(t, offset)] = r;
        }
        return r;
    }

    /// <summary>Visit every subterm; the predicate returns false to skip a subterm's children. Shared subterms are visited once.</summary>
    private static string Trunc(string s) => s.Length > 300 ? s[..300] + "…" : s;

    /// <summary>
    /// Describe the first structurally different subterm of two expressions, or <c>"(equal)"</c>. A <c>let</c>'s
    /// <c>nonDep</c> flag is ignored: lean4export writes <c>false</c> for every let, so it cannot be compared against
    /// what an <c>.olean</c> stores. Used to compare a term read from Lean's binary format with the same term as
    /// Lean's own exporter wrote it.
    /// </summary>
    public static string FirstDifference(Expr a, Expr b, string path = "")
    {
        StackGuard.Check();
        // Strict, because this reports what one decoder produced against what another did. Expr.Equals ignores
        // binder names and binder infos the way the kernel does, and using it here made the binder case below
        // unreachable: a pair differing only in binder metadata was answered "(equal)" before the comparison
        // that names the difference ever ran.
        if (Expr.EqStrict(a, b))
        {
            return "(equal)";
        }
        if (a is LetExpr && b is LetExpr)
        {
            // fall through to the field-wise comparison below, which handles nonDep itself
        }
        else if (a.Kind != b.Kind)
        {
            return $"{path}: kinds {a.Kind} vs {b.Kind}\n  a: {Trunc(a.ToString())}\n  b: {Trunc(b.ToString())}";
        }
        switch (a)
        {
            case AppExpr x when b is AppExpr y:
                {
                    string f = FirstDifference(x.Fn, y.Fn, path + "/fn");
                    return f != "(equal)" ? f : FirstDifference(x.Arg, y.Arg, path + "/arg");
                }
            case BindingExpr x when b is BindingExpr y:
                {
                    if (!x.BinderName.Equals(y.BinderName) || x.Info != y.Info)
                    {
                        return $"{path}: binder {x.BinderName}/{x.Info} vs {y.BinderName}/{y.Info}";
                    }
                    string d = FirstDifference(x.Domain, y.Domain, path + "/domain");
                    return d != "(equal)" ? d : FirstDifference(x.Body, y.Body, path + "/body");
                }
            case LetExpr x when b is LetExpr y:
                {
                    if (x.NonDep != y.NonDep)
                    {
                        return $"{path}: let nonDep {x.NonDep} vs {y.NonDep}";
                    }
                    if (!x.Name.Equals(y.Name))
                    {
                        return $"{path}: binder {x.Name} vs {y.Name}";
                    }
                    string t = FirstDifference(x.Type, y.Type, path + "/type");
                    if (t != "(equal)")
                    {
                        return t;
                    }
                    string v = FirstDifference(x.Value, y.Value, path + "/value");
                    return v != "(equal)" ? v : FirstDifference(x.Body, y.Body, path + "/body");
                }
            case ProjExpr x when b is ProjExpr y:
                return x.Idx != y.Idx || !x.StructName.Equals(y.StructName)
                    ? $"{path}: proj {x.StructName}.{x.Idx} vs {y.StructName}.{y.Idx}"
                    : FirstDifference(x.Struct, y.Struct, path + "/struct");
            default:
                return $"{path}: {a.Kind}\n  a: {Trunc(a.ToString())}\n  b: {Trunc(b.ToString())}";
        }
    }

    /// <summary>A visit for <see cref="ForEach{T}"/>: return false to skip a subterm's children.</summary>
    public interface IVisitor
    {
        bool Visit(Expr t, int offset);
    }

    private readonly struct FuncVisitor(Func<Expr, int, bool> f) : IVisitor
    {
        public bool Visit(Expr t, int offset) => f(t, offset);
    }

    [ThreadStatic] private static Stack<HashSet<(Expr, int)>>? t_visitedPool;

    private static HashSet<(Expr, int)> RentVisited()
    {
        Stack<HashSet<(Expr, int)>> pool = t_visitedPool ??= new();
        return pool.Count > 0 ? pool.Pop() : new HashSet<(Expr, int)>(RefOffsetComparer.Instance);
    }

    private static void ReturnVisited(HashSet<(Expr, int)> visited)
    {
        if (visited.Count > MaxPooledCache)
        {
            return;
        }
        visited.Clear();
        (t_visitedPool ??= new()).Push(visited);
    }

    public static void ForEach(Expr e, Func<Expr, int, bool> f)
    {
        var v = new FuncVisitor(f);
        ForEach(e, ref v);
    }

    /// <summary>Visit every subterm once (shared subterms are visited once per binder offset), without allocating per call.</summary>
    public static void ForEach<T>(Expr e, ref T f) where T : IVisitor, allows ref struct
    {
        HashSet<(Expr, int)> visited = RentVisited();
        try
        {
            ForEachGo(e, 0, 0, ref f, visited);
        }
        finally
        {
            ReturnVisited(visited);
        }
    }

    private static void ForEachGo<T>(Expr t, int offset, int depth, ref T f, HashSet<(Expr, int)> visited) where T : IVisitor, allows ref struct
    {
        StackGuard.CheckEvery(depth);
        bool compound = t.Kind is ExprKind.App or ExprKind.Lam or ExprKind.Pi or ExprKind.Let or ExprKind.Proj;
        if (compound && !visited.Add((t, offset)))
        {
            return;
        }
        if (!f.Visit(t, offset))
        {
            return;
        }
        int d = depth + 1;
        switch (t)
        {
            case AppExpr a:
                ForEachGo(a.Fn, offset, d, ref f, visited);
                ForEachGo(a.Arg, offset, d, ref f, visited);
                break;
            case BindingExpr b:
                ForEachGo(b.Domain, offset, d, ref f, visited);
                ForEachGo(b.Body, offset + 1, d, ref f, visited);
                break;
            case LetExpr l:
                ForEachGo(l.Type, offset, d, ref f, visited);
                ForEachGo(l.Value, offset, d, ref f, visited);
                ForEachGo(l.Body, offset + 1, d, ref f, visited);
                break;
            case ProjExpr p:
                ForEachGo(p.Struct, offset, d, ref f, visited);
                break;
        }
    }

    private struct FindVisitor(Func<Expr, int, bool> pred) : IVisitor
    {
        public bool Found;

        public bool Visit(Expr t, int offset)
        {
            if (Found)
            {
                return false;
            }
            if (pred(t, offset))
            {
                Found = true;
                return false;
            }
            return true;
        }
    }

    /// <summary>True when some subterm satisfies the predicate.</summary>
    public static bool Find(Expr e, Func<Expr, int, bool> pred)
    {
        var v = new FindVisitor(pred);
        ForEach(e, ref v);
        return v.Found;
    }

    private struct LooseBVarVisitor(int i) : IVisitor
    {
        public bool Found;

        public bool Visit(Expr t, int off)
        {
            if (Found || i + off >= t.LooseBVarRange)
            {
                return false;
            }
            if (t is BVarExpr b && b.Idx == i + off)
            {
                Found = true;
                return false;
            }
            return true;
        }
    }

    /// <summary>Does the loose bound variable <paramref name="i"/> occur in <paramref name="e"/>?</summary>
    public static bool HasLooseBVar(Expr e, int i)
    {
        if (i >= e.LooseBVarRange)
        {
            return false;
        }
        var v = new LooseBVarVisitor(i);
        ForEach(e, ref v);
        return v.Found;
    }

    private readonly struct ShiftReplacer(int s, int d) : IReplacer
    {
        public Expr? Visit(Expr t, int off)
        {
            if (s + off >= t.LooseBVarRange)
            {
                return t;
            }
            if (t is BVarExpr b && b.Idx >= s + off)
            {
                return Expr.BVar(b.Idx + d);
            }
            return null;
        }
    }

    /// <summary>Add <paramref name="d"/> to every loose bound variable with index at least <paramref name="s"/>.</summary>
    public static Expr LiftLooseBVars(Expr e, int s, int d)
    {
        if (d == 0 || s >= e.LooseBVarRange)
        {
            return e;
        }
        var r = new ShiftReplacer(s, d);
        return Replace(e, ref r);
    }

    public static Expr LiftLooseBVars(Expr e, int d) => LiftLooseBVars(e, 0, d);

    /// <summary>Subtract <paramref name="d"/> from every loose bound variable with index at least <paramref name="s"/>.</summary>
    public static Expr LowerLooseBVars(Expr e, int s, int d)
    {
        if (d == 0 || s >= e.LooseBVarRange)
        {
            return e;
        }
        var r = new ShiftReplacer(s, -d);
        return Replace(e, ref r);
    }

    /// <summary>
    /// Replace loose bound variables <c>s, s+1, …, s+n-1</c> by <c>subst[0], …, subst[n-1]</c> (variable <c>s+i</c> gets
    /// <c>subst[i]</c>); higher variables are lowered by <c>n</c>.
    /// </summary>
    public static Expr Instantiate(Expr e, int s, Expr[] subst) => Instantiate(e, s, (ReadOnlySpan<Expr>)subst);

    /// <summary>Instantiate with the substitution as a span (no copy). Variable <c>s+i</c> gets <c>subst[i]</c>.</summary>
    public static Expr Instantiate(Expr e, int s, ReadOnlySpan<Expr> subst)
    {
        if (s >= e.LooseBVarRange || subst.Length == 0)
        {
            return e;
        }
        var r = new InstantiateReplacer(s, subst, reverse: false);
        return Replace(e, ref r);
    }

    public static Expr Instantiate(Expr e, Expr[] subst) => Instantiate(e, 0, (ReadOnlySpan<Expr>)subst);

    /// <summary>Replace loose bound variable 0 by <paramref name="v"/>.</summary>
    public static Expr Instantiate1(Expr e, Expr v)
    {
        if (!e.HasLooseBVars)
        {
            return e;
        }
        return Instantiate(e, 0, new ReadOnlySpan<Expr>(in v));
    }

    /// <summary>Variables <c>s..s+n-1</c> get the substitution (in order or reversed); higher ones are lowered by <c>n</c>.</summary>
    private readonly ref struct InstantiateReplacer(int s, ReadOnlySpan<Expr> subst, bool reverse) : IReplacer
    {
        private readonly ReadOnlySpan<Expr> _subst = subst;

        public Expr? Visit(Expr m, int off)
        {
            int s1 = s + off;
            if (s1 >= m.LooseBVarRange)
            {
                return m;
            }
            if (m is BVarExpr b && b.Idx >= s1)
            {
                int n = _subst.Length;
                if (b.Idx < s1 + n)
                {
                    int k = b.Idx - s1;
                    return LiftLooseBVars(_subst[reverse ? n - k - 1 : k], off);
                }
                return Expr.BVar(b.Idx - n);
            }
            return null;
        }
    }

    /// <summary>
    /// Instantiate with the substitution reversed: variable <c>i</c> gets <c>subst[n-1-i]</c>. This is the natural
    /// direction when binders were peeled left to right.
    /// </summary>
    public static Expr InstantiateRev(Expr e, ReadOnlySpan<Expr> subst)
    {
        if (!e.HasLooseBVars || subst.Length == 0)
        {
            return e;
        }
        var r = new InstantiateReplacer(0, subst, reverse: true);
        return Replace(e, ref r);
    }

    public static Expr InstantiateRev(Expr e, IReadOnlyList<Expr> subst) => InstantiateRev(e, ToSpan(subst));

    /// <summary>
    /// Replace the free variables <paramref name="fvars"/> by bound variables: <c>fvars[i]</c> becomes
    /// <c>#(n-1-i)</c> at the top level, so that wrapping the result in binders for <c>fvars[0..n)</c> in order closes it.
    /// </summary>
    public static Expr Abstract(Expr e, ReadOnlySpan<Expr> fvars)
    {
        if (!e.HasFVar)
        {
            return e;
        }
        var r = new AbstractReplacer(fvars);
        return Replace(e, ref r);
    }

    private readonly ref struct AbstractReplacer(ReadOnlySpan<Expr> fvars) : IReplacer
    {
        private readonly ReadOnlySpan<Expr> _fvars = fvars;

        public Expr? Visit(Expr m, int off)
        {
            if (!m.HasFVar)
            {
                return m;
            }
            if (m is FVarExpr fv)
            {
                int n = _fvars.Length;
                for (int i = n - 1; i >= 0; i--)
                {
                    if (((FVarExpr)_fvars[i]).Id == fv.Id)
                    {
                        return Expr.BVar(off + n - i - 1);
                    }
                }
            }
            return null;
        }
    }

    public static Expr Abstract(Expr e, IReadOnlyList<Expr> fvars) => Abstract(e, ToSpan(fvars));

    internal static ReadOnlySpan<Expr> ToSpan(IReadOnlyList<Expr> xs) => xs switch
    {
        Expr[] arr => arr,
        List<Expr> list => System.Runtime.InteropServices.CollectionsMarshal.AsSpan(list),
        _ => xs.ToArray(),
    };

    /// <summary>Replace universe parameters in sorts and constants.</summary>
    public static Expr InstantiateLevelParams(Expr e, IReadOnlyList<Name> ps, IReadOnlyList<Level> ls)
    {
        if (!e.HasLevelParam || ps.Count == 0)
        {
            return e;
        }
        var r = new LevelParamReplacer(ps, ls);
        return Replace(e, ref r);
    }

    private readonly struct LevelParamReplacer(IReadOnlyList<Name> ps, IReadOnlyList<Level> ls) : IReplacer
    {
        public Expr? Visit(Expr t, int offset)
        {
            if (!t.HasLevelParam)
            {
                return t;
            }
            switch (t)
            {
                case ConstExpr c:
                    {
                        // allocate the new level array only once a level actually changes
                        Level[]? nl = null;
                        for (int i = 0; i < c.Levels.Length; i++)
                        {
                            Level li = c.Levels[i].Instantiate(ps, ls);
                            if (nl is null && !ReferenceEquals(li, c.Levels[i]))
                            {
                                nl = new Level[c.Levels.Length];
                                Array.Copy(c.Levels, nl, i);
                            }
                            if (nl is not null)
                            {
                                nl[i] = li;
                            }
                        }
                        return nl is null ? t : Expr.Const(c.Name, nl);
                    }
                case SortExpr srt:
                    {
                        Level nl = srt.Level.Instantiate(ps, ls);
                        return ReferenceEquals(nl, srt.Level) ? t : Expr.Sort(nl);
                    }
                default:
                    return null;
            }
        }
    }

    /// <summary>Beta-reduce the head of an application repeatedly.</summary>
    public static Expr HeadBetaReduce(Expr e)
    {
        while (e is AppExpr && e.GetAppFn() is LamExpr)
        {
            Expr f = e.GetAppRevArgsPooled(out AppArgs revArgs);
            using AppArgs owner = revArgs;
            e = ApplyBeta(f, revArgs.Span);
        }
        return e;
    }

    /// <summary>Apply a lambda to reversed arguments, consuming as many binders as possible.</summary>
    private static Expr ApplyBeta(Expr f, ReadOnlySpan<Expr> revArgs)
    {
        int n = revArgs.Length;
        int m = 0;
        Expr body = f;
        while (body is LamExpr l && m < n)
        {
            body = l.Body;
            m++;
        }
        // The m consumed arguments are the first m in application order = revArgs[n-m .. n).
        Expr r = Instantiate(body, 0, revArgs.Slice(n - m, m));
        return Expr.MkRevApp(r, revArgs[..(n - m)]);
    }

    /// <summary>The kernel's <c>cheap_beta_reduce</c>: beta-reduce only when the result needs no substitution.</summary>
    public static Expr CheapBetaReduce(Expr e)
    {
        if (e is not AppExpr)
        {
            return e;
        }
        Expr fn = e.GetAppFn();
        if (fn is not LamExpr)
        {
            return e;
        }
        e.GetAppArgsPooled(out AppArgs args);
        using AppArgs owner = args;
        int i = 0;
        while (fn is LamExpr l && i < args.Length)
        {
            i++;
            fn = l.Body;
        }
        if (!fn.HasLooseBVars)
        {
            return Expr.MkApp(fn, args.Slice(i));
        }
        if (fn is BVarExpr b)
        {
            return Expr.MkApp(args[i - b.Idx - 1], args.Slice(i));
        }
        return e;
    }

    private static readonly Name OptParamName = Name.Of("optParam");
    private static readonly Name AutoParamName = Name.Of("autoParam");
    private static readonly Name OutParamName = Name.Of("outParam");
    private static readonly Name SemiOutParamName = Name.Of("semiOutParam");

    /// <summary>Strip <c>optParam</c>, <c>autoParam</c>, <c>outParam</c>, and <c>semiOutParam</c> wrappers.</summary>
    public static Expr ConsumeTypeAnnotations(Expr e)
    {
        while (true)
        {
            if (e.IsAppOfArity(OptParamName, 2) || e.IsAppOfArity(AutoParamName, 2))
            {
                e = ((AppExpr)((AppExpr)e).Fn).Arg;
            }
            else if (e.IsAppOfArity(OutParamName, 1) || e.IsAppOfArity(SemiOutParamName, 1))
            {
                e = ((AppExpr)e).Arg;
            }
            else
            {
                return e;
            }
        }
    }

    /// <summary>Mark as implicit those Pi binders that can be inferred from later explicit binders (the kernel's <c>infer_implicit</c>).</summary>
    public static Expr InferImplicit(Expr t, bool strict) => InferImplicit(t, int.MaxValue, strict);

    public static Expr InferImplicit(Expr t, int numParams, bool strict)
    {
        StackGuard.Check();
        if (numParams == 0 || t is not PiExpr p)
        {
            return t;
        }
        Expr newBody = InferImplicit(p.Body, numParams - 1, strict);
        if (p.Info != BinderInfo.Default)
        {
            return p.Update(p.Domain, newBody);
        }
        if (HasLooseBVarsInDomain(newBody, 0, strict))
        {
            return p.Update(p.Domain, newBody, BinderInfo.Implicit);
        }
        return p.Update(p.Domain, newBody);
    }

    private static bool HasLooseBVarsInDomain(Expr b, int vidx, bool strict)
    {
        StackGuard.Check();
        if (b is PiExpr p)
        {
            if (HasLooseBVar(p.Domain, vidx))
            {
                if (p.Info == BinderInfo.Default)
                {
                    return true;
                }
                if (HasLooseBVarsInDomain(p.Body, 0, strict))
                {
                    return true;
                }
            }
            return HasLooseBVarsInDomain(p.Body, vidx + 1, strict);
        }
        return !strict && HasLooseBVar(b, vidx);
    }
}
