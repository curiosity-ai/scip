using System.Runtime.CompilerServices;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Type identity and related predicates (port of <c>go/types/predicates.go</c>, simplified).</summary>
internal static class Predicates
{
    [ThreadStatic]
    private static int _depth;

    /// <summary>
    /// The pairs compared so far by the outermost <see cref="Identical"/> call on this thread, keyed by identity. Types
    /// built from shared parts (two separate alias chains <c>A_k = struct{ a, b A_k-1 }</c>) are compared once per pair of
    /// parts instead of once per path; a pair met again while it is being compared is assumed identical, which ends
    /// cycles. Cleared when the outermost call returns, so nothing outlives one comparison.
    /// </summary>
    [ThreadStatic]
    private static Dictionary<(GoType, GoType), bool>? _pairs;

    public static bool Identical(GoType? x, GoType? y)
    {
        if (x is null || y is null)
        {
            return ReferenceEquals(x, y);
        }

        if (ReferenceEquals(x, y))
        {
            return true;
        }

        if (_depth > 64)
        {
            return false;
        }

        var pairs = _pairs ??= new Dictionary<(GoType, GoType), bool>(TypePairComparer.Instance);
        if (pairs.TryGetValue((x, y), out var known))
        {
            return known;
        }

        pairs[(x, y)] = true;
        _depth++;
        try
        {
            var r = IdenticalImpl(x, y);
            pairs[(x, y)] = r;
            return r;
        }
        finally
        {
            if (--_depth == 0)
            {
                if (pairs.Count > 1024)
                {
                    _pairs = null; // do not keep a large table alive on the thread
                }
                else
                {
                    pairs.Clear();
                }
            }
        }
    }

    private static bool IdenticalImpl(GoType x, GoType y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        x = TypeUtil.Unalias(x);
        y = TypeUtil.Unalias(y);
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        switch (x)
        {
            case Basic bx:
                return y is Basic by && bx.Kind == by.Kind;
            case ArrayT ax:
                return y is ArrayT ay && ax.Len == ay.Len && Identical(ax.Elem, ay.Elem);
            case Slice sx:
                return y is Slice sliceY && Identical(sx.Elem, sliceY.Elem);
            case Struct stx:
                if (y is Struct structY && stx.Fields.Count == structY.Fields.Count)
                {
                    for (var i = 0; i < stx.Fields.Count; i++)
                    {
                        var f = stx.Fields[i];
                        var g = structY.Fields[i];
                        if (f.Embedded != g.Embedded || stx.Tag(i) != structY.Tag(i) || !f.SameId(g.Pkg, g.Name) || !Identical(f.Type, g.Type))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                return false;
            case Pointer px:
                return y is Pointer py && Identical(px.Elem, py.Elem);
            case Tuple tx:
                if (y is Tuple tupY && tx.Len == tupY.Len)
                {
                    for (var i = 0; i < tx.Len; i++)
                    {
                        if (!Identical(tx[i].Type, tupY[i].Type))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                return false;
            case Signature sx:
                {
                    if (y is not Signature sy || sx.TypeParams.Count != sy.TypeParams.Count || sx.Variadic != sy.Variadic)
                    {
                        return false;
                    }

                    if (sx.TypeParams.Count > 0)
                    {
                        // Compare after renaming sy's type parameters to sx's.
                        var map = new Dictionary<TypeParam, GoType>(ReferenceEqualityComparer.Instance);
                        for (var i = 0; i < sx.TypeParams.Count; i++)
                        {
                            map[sy.TypeParams[i]] = sx.TypeParams[i];
                        }

                        var sy2 = (Signature)Instantiation.Subst(sy, map);
                        for (var i = 0; i < sx.TypeParams.Count; i++)
                        {
                            if (!Identical(sx.TypeParams[i].Bound, Instantiation.Subst(sy.TypeParams[i].Bound, map)))
                            {
                                return false;
                            }
                        }

                        return Identical(sx.Params, sy2.Params) && Identical(sx.Results, sy2.Results);
                    }

                    return Identical(sx.Params, sy.Params) && Identical(sx.Results, sy.Results);
                }

            case Union ux:
                if (y is Union uy)
                {
                    var tx = TypeSets.ComputeUnion(ux);
                    var termsY = TypeSets.ComputeUnion(uy);
                    return TermsEqual(tx, termsY);
                }

                return false;
            case Interface ix:
                {
                    if (y is not Interface iy)
                    {
                        return false;
                    }

                    var a = TypeSets.Compute(ix);
                    var b = TypeSets.Compute(iy);
                    if (a.Comparable != b.Comparable || !TermsEqual(a.Terms, b.Terms) || a.Methods.Count != b.Methods.Count)
                    {
                        return false;
                    }

                    for (var i = 0; i < a.Methods.Count; i++)
                    {
                        var f = a.Methods[i];
                        var g = b.Methods[i];
                        if (f.Id != g.Id || !Identical(f.Type, g.Type))
                        {
                            return false;
                        }
                    }

                    return true;
                }

            case MapT mx:
                return y is MapT my && Identical(mx.Key, my.Key) && Identical(mx.Elem, my.Elem);
            case ChanT cx:
                return y is ChanT cy && cx.Dir == cy.Dir && Identical(cx.Elem, cy.Elem);
            case Named nx:
                {
                    if (y is not Named ny)
                    {
                        return false;
                    }

                    if (nx.IsInstance || ny.IsInstance)
                    {
                        if (!ReferenceEquals(nx.Origin, ny.Origin) || nx.TypeArgs.Count != ny.TypeArgs.Count)
                        {
                            return false;
                        }

                        for (var i = 0; i < nx.TypeArgs.Count; i++)
                        {
                            if (!Identical(nx.TypeArgs[i], ny.TypeArgs[i]))
                            {
                                return false;
                            }
                        }

                        return true;
                    }

                    return ReferenceEquals(nx, ny);
                }

            case TypeParam:
                return false;
        }

        return false;
    }

    private static bool TermsEqual(List<Term>? a, List<Term>? b)
    {
        if (a is null || b is null)
        {
            return a is null && b is null;
        }

        if (a.Count != b.Count)
        {
            return false;
        }

        foreach (var t in a)
        {
            var found = false;
            foreach (var u in b)
            {
                if (t.Tilde == u.Tilde && Identical(t.Type, u.Type))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Port of <c>match</c> used by core type computation.</summary>
    public static GoType? Match(GoType x, GoType y)
    {
        if (Identical(x, y))
        {
            return x;
        }

        if (x is ChanT cx && y is ChanT cy && Identical(cx.Elem, cy.Elem))
        {
            if (cx.Dir == ChanDirection.SendRecv)
            {
                return y;
            }

            if (cy.Dir == ChanDirection.SendRecv)
            {
                return x;
            }
        }

        return null;
    }

    /// <summary>Simplified port of <c>comparable</c>.</summary>
    /// <remarks>
    /// Memoized by type identity for the query, so a struct built from shared parts is checked once per part; a type met
    /// again while it is being checked contains itself (invalid Go) and counts as comparable, as the depth limit did.
    /// </remarks>
    public static bool Comparable(GoType t) => new ComparableQuery().Check(t, 0);

    private sealed class ComparableQuery
    {
        private const int MaxDepth = 32;

        private readonly Dictionary<GoType, bool> _known = new(ReferenceEqualityComparer.Instance);

        public bool Check(GoType t, int depth)
        {
            if (depth > MaxDepth)
            {
                return true;
            }

            if (_known.TryGetValue(t, out var r))
            {
                return r;
            }

            _known[t] = true;
            r = CheckImpl(t, depth);
            _known[t] = r;
            return r;
        }

        private bool CheckImpl(GoType t, int depth)
        {
            if (TypeUtil.Unalias(t) is TypeParam tp)
            {
                var ts = TypeSets.Compute(tp.Iface);
                return ts.Comparable || ts.Terms is not null && ts.Terms.TrueForAll(x => Check(x.Type, depth + 1));
            }

            return TypeUtil.Under(t) switch
            {
                Basic b => b.Kind != BasicKind.UntypedNil,
                Pointer or ChanT or Interface => true,
                Struct s => s.Fields.TrueForAll(f => Check(f.Type, depth + 1)),
                ArrayT a => Check(a.Elem, depth + 1),
                _ => false,
            };
        }
    }
}

/// <summary>Compares pairs of types by reference, for memo tables of pairwise walks.</summary>
internal sealed class TypePairComparer : IEqualityComparer<(GoType, GoType)>
{
    public static readonly TypePairComparer Instance = new();

    public bool Equals((GoType, GoType) a, (GoType, GoType) b) => ReferenceEquals(a.Item1, b.Item1) && ReferenceEquals(a.Item2, b.Item2);

    public int GetHashCode((GoType, GoType) p) => HashCode.Combine(RuntimeHelpers.GetHashCode(p.Item1), RuntimeHelpers.GetHashCode(p.Item2));
}
