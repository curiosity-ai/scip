namespace ScipSharp.Indexer.Go.Types;

/// <summary>Type substitution and instantiation of generic types (port of <c>subst.go</c>, <c>instantiate.go</c>).</summary>
internal static class Instantiation
{
    private static readonly Dictionary<Named, List<Named>> NamedInstances = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<Alias, List<Alias>> AliasInstances = new(ReferenceEqualityComparer.Instance);
    private static readonly Lock CacheLock = new();

    public static GoType Instantiate(GoType generic, List<GoType> targs)
    {
        if (generic is Alias ga)
        {
            ga.Origin.Resolve();
            if (ga.Origin.TypeParams.Count == 0)
            {
                generic = ga.Actual;
            }
        }

        switch (generic)
        {
            case Named n:
                {
                    var origin = n.Origin;
                    lock (CacheLock)
                    {
                        if (!NamedInstances.TryGetValue(origin, out var list))
                        {
                            NamedInstances[origin] = list = [];
                        }

                        foreach (var inst in list)
                        {
                            if (ArgsIdentical(inst.TypeArgs, targs))
                            {
                                return inst;
                            }
                        }

                        var created = new Named(origin, targs);
                        list.Add(created);
                        return created;
                    }
                }

            case Alias a:
                {
                    var origin = a.Origin;
                    origin.Resolve();
                    lock (CacheLock)
                    {
                        if (!AliasInstances.TryGetValue(origin, out var list))
                        {
                            AliasInstances[origin] = list = [];
                        }

                        foreach (var inst in list)
                        {
                            if (ArgsIdentical(inst.TypeArgs, targs))
                            {
                                return inst;
                            }
                        }
                    }

                    var map = MakeMap(origin.TypeParams, targs);
                    var rhs = Subst(origin.Rhs ?? Universe.Invalid, map);
                    var created = new Alias(origin, targs, rhs);
                    lock (CacheLock)
                    {
                        AliasInstances[origin].Add(created);
                    }

                    return created;
                }

            case Signature sig:
                {
                    var map = MakeMap(sig.TypeParams, targs);
                    var s = (Signature)Subst(new Signature { Params = sig.Params, Results = sig.Results, Variadic = sig.Variadic, Recv = sig.Recv }, map);
                    return s;
                }
        }

        return Universe.Invalid;
    }

    private static bool ArgsIdentical(List<GoType> a, List<GoType> b)
    {
        if (a.Count != b.Count)
        {
            return false;
        }

        for (var i = 0; i < a.Count; i++)
        {
            if (!Predicates.Identical(a[i], b[i]) || (TypeUtil.Unalias(a[i]) is TypeParam != TypeUtil.Unalias(b[i]) is TypeParam))
            {
                return false;
            }

            if (TypeUtil.Unalias(a[i]) is TypeParam ta && !ReferenceEquals(ta, TypeUtil.Unalias(b[i])))
            {
                return false;
            }
        }

        return true;
    }

    public static Dictionary<TypeParam, GoType> MakeMap(List<TypeParam> tparams, List<GoType> targs)
    {
        var map = new Dictionary<TypeParam, GoType>(ReferenceEqualityComparer.Instance);
        for (var i = 0; i < tparams.Count; i++)
        {
            map[tparams[i]] = i < targs.Count ? targs[i] : Universe.Invalid;
        }

        return map;
    }

    public static GoType InstanceUnderlying(Named inst)
    {
        var origin = inst.Origin;
        var u = origin.Underlying;
        if (origin.TypeParams.Count == 0)
        {
            return u;
        }

        var map = MakeMap(origin.TypeParams, inst.TypeArgs);
        var r = Subst(u, map);
        return r is Named or Alias ? r.Underlying : r;
    }

    public static List<Func> InstanceMethods(Named inst)
    {
        var origin = inst.Origin;
        var result = new List<Func>();
        foreach (var m in origin.DeclaredMethods)
        {
            var copy = new Func(m.Pos, m.Pkg, m.Name, null) { Origin = m, HasPtrRecv = m.HasPtrRecv };
            var method = m;
            copy.Resolver = o =>
            {
                if (method.Type is not Signature sig)
                {
                    return;
                }

                var tparams = sig.RecvTypeParams.Count > 0 ? sig.RecvTypeParams : origin.TypeParams;
                var map = MakeMap(tparams, inst.TypeArgs);
                var s = (Signature)Subst(new Signature { Params = sig.Params, Results = sig.Results, Variadic = sig.Variadic }, map);
                GoType recvType = inst;
                if (sig.Recv is { } r && TypeUtil.Unalias(r.Type) is Pointer)
                {
                    recvType = new Pointer(inst);
                }

                s.Recv = new Var(sig.Recv?.Pos ?? 0, sig.Recv?.Pkg, sig.Recv?.Name ?? "", recvType) { Origin = sig.Recv ?? new Var(0, null, "", recvType) };
                o.SetType(s);
            };
            result.Add(copy);
        }

        return result;
    }

    public static GoType Subst(GoType t, Dictionary<TypeParam, GoType> map)
    {
        if (map.Count == 0)
        {
            return t;
        }

        return new Substituter(map).Typ(t);
    }

    /// <remarks>
    /// One substitution memoizes its result per type, by identity: unnamed types reached through aliases can share their
    /// parts (<c>S_k = struct{ a, b S_k-1 }</c>), and each part is substituted once instead of once per path. A type met
    /// again while it is being substituted is left as it is, which ends cycles the way the depth limit does.
    /// </remarks>
    private sealed class Substituter(Dictionary<TypeParam, GoType> map)
    {
        private readonly Dictionary<GoType, GoType?> _done = new(ReferenceEqualityComparer.Instance);
        private int _depth;

        public GoType Typ(GoType t)
        {
            if (t is Basic)
            {
                return t;
            }

            if (_done.TryGetValue(t, out var known))
            {
                return known ?? t; // null: still being substituted further up
            }

            if (++_depth > 100)
            {
                _depth--;
                return t;
            }

            _done[t] = null;
            try
            {
                var r = TypImpl(t);
                _done[t] = r;
                return r;
            }
            finally
            {
                _depth--;
            }
        }

        private GoType TypImpl(GoType t)
        {
            switch (t)
            {
                case Basic:
                    return t;
                case TypeParam tp:
                    return map.TryGetValue(tp, out var r) ? r : t;
                case ArrayT a:
                    {
                        var e = Typ(a.Elem);
                        return ReferenceEquals(e, a.Elem) ? t : new ArrayT(e, a.Len);
                    }

                case Slice s:
                    {
                        var e = Typ(s.Elem);
                        return ReferenceEquals(e, s.Elem) ? t : new Slice(e);
                    }

                case Pointer p:
                    {
                        var e = Typ(p.Elem);
                        return ReferenceEquals(e, p.Elem) ? t : new Pointer(e);
                    }

                case MapT m:
                    {
                        var k = Typ(m.Key);
                        var e = Typ(m.Elem);
                        return ReferenceEquals(k, m.Key) && ReferenceEquals(e, m.Elem) ? t : new MapT(k, e);
                    }

                case ChanT c:
                    {
                        var e = Typ(c.Elem);
                        return ReferenceEquals(e, c.Elem) ? t : new ChanT(c.Dir, e);
                    }

                case Struct st:
                    {
                        List<Var>? fields = null;
                        for (var i = 0; i < st.Fields.Count; i++)
                        {
                            var f = st.Fields[i];
                            var ft = Typ(f.Type);
                            if (!ReferenceEquals(ft, f.Type) && fields is null)
                            {
                                fields = [.. st.Fields.Take(i)];
                            }

                            fields?.Add(ReferenceEquals(ft, f.Type) ? f : new Var(f.Pos, f.Pkg, f.Name, ft) { IsField = true, Embedded = f.Embedded, Origin = f.Origin });
                        }

                        if (fields is null)
                        {
                            return t;
                        }

                        var ns = new Struct(fields, st.Tags);
                        return ns;
                    }

                case Tuple tup:
                    return SubstTuple(tup);
                case Signature sig:
                    {
                        var ps = SubstTuple(sig.Params);
                        var rs = SubstTuple(sig.Results);
                        if (ReferenceEquals(ps, sig.Params) && ReferenceEquals(rs, sig.Results))
                        {
                            return t;
                        }

                        return new Signature { Recv = sig.Recv, TypeParams = sig.TypeParams, RecvTypeParams = sig.RecvTypeParams, Params = ps, Results = rs, Variadic = sig.Variadic };
                    }

                case Union u:
                    {
                        var terms = new List<Term>();
                        var changed = false;
                        foreach (var term in u.Terms)
                        {
                            var nt = Typ(term.Type);
                            changed |= !ReferenceEquals(nt, term.Type);
                            terms.Add(new Term(term.Tilde, nt));
                        }

                        return changed ? new Union(terms) : t;
                    }

                case Interface it:
                    {
                        var changed = false;
                        var methods = new List<Func>();
                        foreach (var m in it.Methods)
                        {
                            var mt = m.Type;
                            var nt = Typ(mt);
                            if (!ReferenceEquals(nt, mt))
                            {
                                changed = true;
                                methods.Add(new Func(m.Pos, m.Pkg, m.Name, (Signature)nt) { Origin = m.Origin });
                            }
                            else
                            {
                                methods.Add(m);
                            }
                        }

                        var embeddeds = new List<GoType>();
                        foreach (var e in it.Embeddeds)
                        {
                            var ne = Typ(e);
                            changed |= !ReferenceEquals(ne, e);
                            embeddeds.Add(ne);
                        }

                        if (!changed)
                        {
                            return t;
                        }

                        return new Interface { Methods = methods, Embeddeds = embeddeds, Implicit = it.Implicit, IsComparableConstraint = it.IsComparableConstraint };
                    }

                case Named n:
                    {
                        if (n.TypeArgs.Count == 0)
                        {
                            // A generic type referenced without instantiation inside its own declaration.
                            if (n.TypeParams.Count > 0)
                            {
                                var args = n.TypeParams.Select(tp => Typ(tp)).ToList();
                                if (args.Zip(n.TypeParams).Any(x => !ReferenceEquals(x.First, x.Second)))
                                {
                                    return Instantiate(n, args);
                                }
                            }

                            return t;
                        }

                        var changed = false;
                        var targs = new List<GoType>();
                        foreach (var a in n.TypeArgs)
                        {
                            var na = Typ(a);
                            changed |= !ReferenceEquals(na, a);
                            targs.Add(na);
                        }

                        return changed ? Instantiate(n.Origin, targs) : t;
                    }

                case Alias al:
                    {
                        if (al.TypeArgs.Count == 0)
                        {
                            var actual = al.Actual;
                            var na = Typ(actual);
                            return ReferenceEquals(na, actual) ? t : na;
                        }

                        var changed = false;
                        var targs = new List<GoType>();
                        foreach (var a in al.TypeArgs)
                        {
                            var nt = Typ(a);
                            changed |= !ReferenceEquals(nt, a);
                            targs.Add(nt);
                        }

                        return changed ? Instantiate(al.Origin, targs) : t;
                    }
            }

            return t;
        }

        private Tuple SubstTuple(Tuple tup)
        {
            List<Var>? vars = null;
            for (var i = 0; i < tup.Vars.Count; i++)
            {
                var v = tup.Vars[i];
                var nt = Typ(v.Type);
                if (!ReferenceEquals(nt, v.Type) && vars is null)
                {
                    vars = [.. tup.Vars.Take(i)];
                }

                vars?.Add(ReferenceEquals(nt, v.Type) ? v : new Var(v.Pos, v.Pkg, v.Name, nt) { IsParam = v.IsParam, Origin = v.Origin });
            }

            return vars is null ? tup : new Tuple(vars);
        }
    }
}
