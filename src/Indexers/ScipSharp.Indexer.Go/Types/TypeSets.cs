namespace ScipSharp.Indexer.Go.Types;

/// <summary>The type set of an interface: its full method set and (for constraints) its term list.</summary>
internal sealed class TypeSet(List<Func> methods, List<Term>? terms, bool comparable)
{
    public static readonly TypeSet All = new([], null, false);

    /// <summary>All methods, sorted like go/types (exported first, then by name, then by package).</summary>
    public List<Func> Methods { get; } = methods;

    /// <summary>Null means "all types".</summary>
    public List<Term>? Terms { get; } = terms;

    public bool Comparable { get; } = comparable;

    public bool IsMethodSet => Terms is null && !Comparable;

    public Func? LookupMethod(Package? pkg, string name)
    {
        foreach (var m in Methods)
        {
            if (m.SameId(pkg, name))
            {
                return m;
            }
        }

        return null;
    }

    /// <summary>Port of <c>underIs</c>: calls <paramref name="f"/> for the underlying type of each term (null for "all").</summary>
    public bool UnderIs(Func<GoType?, bool> f)
    {
        if (Terms is null)
        {
            return f(null);
        }

        foreach (var t in Terms)
        {
            var u = t.Tilde ? t.Type : TypeUtil.Under(t.Type);
            if (!f(TypeUtil.Under(u)))
            {
                return false;
            }
        }

        return true;
    }
}

internal static class TypeSets
{
    public static int CompareObjects(GoObject a, GoObject b)
    {
        if (ReferenceEquals(a, b))
        {
            return 0;
        }

        var ea = a.Exported;
        var eb = b.Exported;
        if (ea != eb)
        {
            return ea ? -1 : 1;
        }

        var c = string.CompareOrdinal(a.Name, b.Name);
        if (c != 0)
        {
            return c;
        }

        if (!ea)
        {
            return string.CompareOrdinal(a.Pkg?.Path ?? "", b.Pkg?.Path ?? "");
        }

        return 0;
    }

    public static void SortMethods(List<Func> list) => list.Sort(CompareObjects);

    public static TypeSet Compute(Interface iface)
    {
        if (iface.TypeSetCache is { } c)
        {
            return c;
        }

        if (iface.Computing)
        {
            return TypeSet.All;
        }

        iface.Computing = true;
        try
        {
            var methods = new List<Func>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in iface.Methods)
            {
                if (ids.Add(m.Id))
                {
                    methods.Add(m);
                }
            }

            List<Term>? terms = null;
            var comparable = iface.IsComparableConstraint;
            foreach (var e in iface.Embeddeds)
            {
                var u = TypeUtil.Unalias(e);
                if (u is Union union)
                {
                    terms = Intersect(terms, ComputeUnion(union));
                    continue;
                }

                if (TypeUtil.Under(e) is Interface ei && u is not TypeParam)
                {
                    var ts = Compute(ei);
                    foreach (var m in ts.Methods)
                    {
                        if (ids.Add(m.Id))
                        {
                            methods.Add(m);
                        }
                    }

                    terms = Intersect(terms, ts.Terms);
                    comparable |= ts.Comparable;
                    continue;
                }

                if (!TypeUtil.IsValid(e))
                {
                    continue;
                }

                terms = Intersect(terms, [new Term(false, e)]);
            }

            SortMethods(methods);
            var result = new TypeSet(methods, terms, comparable);
            iface.TypeSetCache = result;
            return result;
        }
        finally
        {
            iface.Computing = false;
        }
    }

    /// <summary>The terms of a union (null if it includes all types).</summary>
    public static List<Term>? ComputeUnion(Union u)
    {
        var result = new List<Term>();
        foreach (var t in u.Terms)
        {
            if (!t.Tilde && TypeUtil.Under(t.Type) is Interface ti && TypeUtil.Unalias(t.Type) is not TypeParam)
            {
                var ts = Compute(ti);
                if (ts.Terms is null)
                {
                    return null;
                }

                result.AddRange(ts.Terms);
            }
            else
            {
                result.Add(t);
            }
        }

        return result;
    }

    private static List<Term>? Intersect(List<Term>? a, List<Term>? b)
    {
        if (a is null)
        {
            return b;
        }

        if (b is null)
        {
            return a;
        }

        var result = new List<Term>();
        foreach (var x in a)
        {
            foreach (var y in b)
            {
                if (IntersectTerm(x, y) is { } z)
                {
                    result.Add(z);
                }
            }
        }

        return result;
    }

    private static Term? IntersectTerm(Term x, Term y)
    {
        var ux = x.Tilde ? x.Type : x.Type;
        if (x.Tilde && y.Tilde)
        {
            return Predicates.Identical(TypeUtil.Under(x.Type), TypeUtil.Under(y.Type)) ? x : null;
        }

        if (x.Tilde)
        {
            return Predicates.Identical(TypeUtil.Under(x.Type), TypeUtil.Under(y.Type)) ? y : null;
        }

        if (y.Tilde)
        {
            return Predicates.Identical(TypeUtil.Under(ux), TypeUtil.Under(y.Type)) ? x : null;
        }

        return Predicates.Identical(x.Type, y.Type) ? x : null;
    }
}
