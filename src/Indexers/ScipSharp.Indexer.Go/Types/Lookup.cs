namespace ScipSharp.Indexer.Go.Types;

/// <summary>Field and method lookup, method sets and interface satisfaction (port of <c>lookup.go</c>, <c>methodset.go</c>).</summary>
internal static class Lookup
{
    private readonly record struct Embedded(GoType Type, bool Indirect, bool Multiples);

    public readonly record struct Result(GoObject? Obj, bool Indirect, bool NeedsAddressable, int Depth);

    /// <summary>Port of <c>LookupFieldOrMethod</c>.</summary>
    public static Result FieldOrMethod(GoType t, bool addressable, Package? pkg, string name)
    {
        if (TypeUtil.Unalias(t) is Named n && TypeUtil.Under(n) is Pointer pt && TypeUtil.Unalias(pt.Elem) is not TypeParam)
        {
            // Methods cannot be associated with a named pointer type; only fields of the pointed-to struct.
            var r = Impl(t, false, pkg, name);
            if (r.Obj is Func)
            {
                return default;
            }

            return r;
        }

        return Impl(t, addressable, pkg, name);
    }

    private static Result Impl(GoType t, bool addressable, Package? pkg, string name)
    {
        if (name == "_")
        {
            return default;
        }

        var typ = TypeUtil.Deref(t, out var isPtr);
        if (isPtr && TypeUtil.Under(typ) is Interface)
        {
            return default;
        }

        var current = new List<Embedded> { new(typ, isPtr, false) };
        var seen = new List<Named>();
        var depth = 0;
        while (current.Count > 0)
        {
            var next = new List<Embedded>();
            GoObject? obj = null;
            var indirect = false;
            foreach (var e in current)
            {
                var et = e.Type;
                if (TypeUtil.AsNamed(et) is { } named)
                {
                    if (seen.Exists(s => Predicates.Identical(s, named)))
                    {
                        continue;
                    }

                    seen.Add(named);
                    var matched = false;
                    foreach (var m in named.DeclaredMethods)
                    {
                        if (m.SameId(pkg, name))
                        {
                            if (obj is not null || e.Multiples)
                            {
                                return default;
                            }

                            obj = m;
                            indirect = e.Indirect;
                            matched = true;
                            break;
                        }
                    }

                    if (matched)
                    {
                        continue;
                    }
                }

                switch (TypeUtil.Under(et))
                {
                    case Struct st:
                        foreach (var f in st.Fields)
                        {
                            if (f.SameId(pkg, name))
                            {
                                if (obj is not null || e.Multiples)
                                {
                                    return default;
                                }

                                obj = f;
                                indirect = e.Indirect;
                                continue;
                            }

                            if (obj is null && f.Embedded)
                            {
                                var ft = TypeUtil.Deref(f.Type, out var fp);
                                next.Add(new Embedded(ft, e.Indirect || fp, e.Multiples));
                            }
                        }

                        break;
                    case Interface it:
                        {
                            var m = TypeSets.Compute(it).LookupMethod(pkg, name);
                            if (m is not null)
                            {
                                if (obj is not null || e.Multiples)
                                {
                                    return default;
                                }

                                obj = m;
                                indirect = e.Indirect;
                            }

                            break;
                        }
                }
            }

            if (obj is not null)
            {
                if (obj is Func f && f.HasPtrRecv && !indirect && !addressable)
                {
                    return new Result(null, true, true, depth);
                }

                return new Result(obj, indirect, false, depth);
            }

            current = Consolidate(next);
            depth++;
            if (depth > 64)
            {
                break;
            }
        }

        return default;
    }

    private static List<Embedded> Consolidate(List<Embedded> list)
    {
        if (list.Count <= 1)
        {
            return list;
        }

        var result = new List<Embedded>();
        foreach (var e in list)
        {
            var i = result.FindIndex(x => Predicates.Identical(x.Type, e.Type));
            if (i >= 0)
            {
                result[i] = result[i] with { Multiples = true };
            }
            else
            {
                result.Add(e);
            }
        }

        return result;
    }

    /// <summary>
    /// The methods of the method set of <paramref name="t"/> (port of <c>NewMethodSet</c>, returning only the method objects).
    /// Each entry carries whether it is reached through an embedded pointer or requires a pointer receiver.
    /// </summary>
    public static List<Func> MethodSet(GoType t)
    {
        var result = new List<Func>();
        var typ = TypeUtil.Deref(t, out var isPtr);
        if (isPtr && TypeUtil.IsInterface(typ))
        {
            return result;
        }

        var found = new Dictionary<string, (Func? F, bool Collision, bool Indirect)>(StringComparer.Ordinal);
        var fieldNames = new HashSet<string>(StringComparer.Ordinal);
        var current = new List<Embedded> { new(typ, isPtr, false) };
        var seen = new List<Named>();
        var depth = 0;
        while (current.Count > 0 && depth < 64)
        {
            var next = new List<Embedded>();
            var levelMethods = new Dictionary<string, (Func? F, bool Collision, bool Indirect)>(StringComparer.Ordinal);
            var levelFields = new HashSet<string>(StringComparer.Ordinal);
            foreach (var e in current)
            {
                var et = e.Type;
                if (TypeUtil.AsNamed(et) is { } named)
                {
                    if (seen.Exists(s => Predicates.Identical(s, named)))
                    {
                        continue;
                    }

                    seen.Add(named);
                    foreach (var m in named.DeclaredMethods)
                    {
                        AddMethod(levelMethods, m, e.Indirect, e.Multiples);
                    }
                }

                switch (TypeUtil.Under(et))
                {
                    case Struct st:
                        foreach (var f in st.Fields)
                        {
                            var id = f.Id;
                            if (e.Multiples || !levelFields.Add(id))
                            {
                                levelFields.Add(id);
                            }

                            if (f.Embedded)
                            {
                                var ft = TypeUtil.Deref(f.Type, out var fp);
                                next.Add(new Embedded(ft, e.Indirect || fp, e.Multiples));
                            }
                        }

                        break;
                    case Interface it:
                        foreach (var m in TypeSets.Compute(it).Methods)
                        {
                            AddMethod(levelMethods, m, true, e.Multiples);
                        }

                        break;
                }
            }

            foreach (var (id, entry) in levelMethods)
            {
                if (!found.ContainsKey(id) && !fieldNames.Contains(id))
                {
                    found[id] = entry;
                }
            }

            foreach (var id in levelFields)
            {
                fieldNames.Add(id);
                if (!found.ContainsKey(id))
                {
                    found[id] = (null, true, false);
                }
            }

            current = Consolidate(next);
            depth++;
        }

        foreach (var (_, entry) in found)
        {
            if (entry.F is null || entry.Collision)
            {
                continue;
            }

            // Value receivers' method sets exclude pointer-receiver methods unless reached indirectly.
            if (entry.F.HasPtrRecv && !entry.Indirect && !isPtr)
            {
                continue;
            }

            result.Add(entry.F);
        }

        TypeSets.SortMethods(result);
        return result;
    }

    private static void AddMethod(Dictionary<string, (Func? F, bool Collision, bool Indirect)> level, Func m, bool indirect, bool multiples)
    {
        var id = m.Id;
        if (level.TryGetValue(id, out var existing))
        {
            if (!ReferenceEquals(existing.F, m))
            {
                level[id] = (existing.F, true, existing.Indirect);
            }

            return;
        }

        level[id] = (m, multiples, indirect);
    }

    /// <summary>Port of <c>typeutil.IntuitiveMethodSet</c>: the method set of T, or of *T for non-interface non-pointer types.</summary>
    public static List<Func> IntuitiveMethodSet(GoType t)
    {
        var isPointerToConcrete = TypeUtil.Unalias(t) is Pointer pt && !TypeUtil.IsInterface(pt.Elem);
        if (!TypeUtil.IsInterface(t) && !isPointerToConcrete)
        {
            return MethodSet(new Pointer(t));
        }

        return MethodSet(t);
    }

    /// <summary>Port of <c>types.Implements</c> (method-set based; constraint type sets are not checked).</summary>
    public static bool Implements(GoType v, Interface t)
    {
        var ts = TypeSets.Compute(t);
        if (ts.Terms is { } terms && TypeUtil.Under(v) is not Interface)
        {
            if (!terms.Exists(term => term.Tilde
                    ? Predicates.Identical(TypeUtil.Under(v), TypeUtil.Under(term.Type))
                    : Predicates.Identical(v, term.Type)))
            {
                return false;
            }
        }

        if (ts.Comparable && !Predicates.Comparable(v))
        {
            return false;
        }

        if (ts.Methods.Count == 0)
        {
            return true;
        }

        if (TypeUtil.Under(v) is Interface vi)
        {
            var vs = TypeSets.Compute(vi);
            foreach (var m in ts.Methods)
            {
                var vm = vs.LookupMethod(m.Pkg, m.Name);
                if (vm is null || !Predicates.Identical(vm.Type, m.Type))
                {
                    return false;
                }
            }

            return true;
        }

        foreach (var m in ts.Methods)
        {
            var r = FieldOrMethod(v, false, m.Pkg, m.Name);
            if (r.Obj is not Func f || !Predicates.Identical(f.Type, m.Type))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Port of <c>missingMethod</c>-based check used by assignability: does <paramref name="v"/> satisfy interface <paramref name="t"/>?</summary>
    public static bool AssertableTo(GoType v, GoType t) => TypeUtil.Under(t) is not Interface ti || Implements(v, ti);
}
