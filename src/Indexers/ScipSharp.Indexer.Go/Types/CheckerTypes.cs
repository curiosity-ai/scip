using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Type expressions (port of <c>typexpr.go</c>, <c>struct.go</c>, <c>interface.go</c>, <c>union.go</c>).</summary>
internal sealed partial class Checker
{
    private sealed class Context
    {
        public required Scope Scope { get; set; }

        public ConstValue? Iota { get; set; }

        public Signature? Sig { get; set; }

        /// <summary>Set while checking the function of a call, to guess kinds of objects of unresolvable packages.</summary>
        public bool HintCall { get; set; }

        public Context With(Scope scope) => new() { Scope = scope, Iota = Iota, Sig = Sig };
    }

    /// <summary>Looks up <paramref name="id"/> and records the use.</summary>
    private GoObject? Resolve(Context ctx, Ident id, bool typeContext = false)
    {
        if (id.Name == "_")
        {
            return null;
        }

        var (_, obj) = ctx.Scope.LookupParent(id.Name, id.Pos);
        if (obj is null)
        {
            Error();
            return null;
        }

        if (obj is PkgName pn)
        {
            pn.Used = true;
        }

        RecordUse(id, obj);
        return obj;
    }

    private GoType TypExpr(Context ctx, Expr e) => DefinedType(ctx, e, null);

    private GoType DefinedType(Context ctx, Expr e, Named? def)
    {
        if (!StackOk())
        {
            return Universe.Invalid;
        }

        var t = TypInternal(ctx, e, def);
        RecordType(e, t);
        return t;
    }

    private GoType TypInternal(Context ctx, Expr e, Named? def)
    {
        switch (e)
        {
            case BadExpr:
                return Universe.Invalid;
            case Ident id:
                {
                    var obj = Resolve(ctx, id, typeContext: true);
                    if (obj is TypeName tn)
                    {
                        return tn.Type;
                    }

                    return Universe.Invalid;
                }

            case SelectorExpr se:
                {
                    var obj = QualifiedObject(ctx, se, typeContext: true);
                    return obj is TypeName tn ? tn.Type : Universe.Invalid;
                }

            case IndexExpr or IndexListExpr:
                {
                    var (x, idx) = e is IndexExpr ie ? (ie.X, new List<Expr> { ie.Index }) : (((IndexListExpr)e).X, ((IndexListExpr)e).Indices);
                    var gen = TypExpr(ctx, x);
                    var targs = idx.Select(a => TypExpr(ctx, a)).ToList();
                    return InstantiateType(gen, targs);
                }

            case ParenExpr p:
                return DefinedType(ctx, p.X, def);
            case ArrayType at:
                {
                    if (at.Len is null)
                    {
                        return new Slice(TypExpr(ctx, at.Elt));
                    }

                    if (at.Len is Ellipsis)
                    {
                        return new ArrayT(TypExpr(ctx, at.Elt), -1);
                    }

                    var len = ArrayLength(ctx, at.Len);
                    return new ArrayT(TypExpr(ctx, at.Elt), len);
                }

            case Ellipsis el:
                return new Slice(el.Elt is null ? Universe.Invalid : TypExpr(ctx, el.Elt));
            case StructType st:
                return StructTypeOf(ctx, st);
            case StarExpr s:
                return new Pointer(TypExpr(ctx, s.X));
            case FuncType ft:
                {
                    var scope = new Scope(ctx.Scope, ft.Pos, ft.End, true);
                    return CheckFuncType(ctx.With(scope), null, ft, scope, null);
                }

            case InterfaceType it:
                return InterfaceTypeOf(ctx, it, def);
            case MapType mt:
                return new MapT(TypExpr(ctx, mt.Key), TypExpr(ctx, mt.Value));
            case ChanType ct:
                {
                    var dir = ct.Dir switch
                    {
                        ChanDir.Send => ChanDirection.SendOnly,
                        ChanDir.Recv => ChanDirection.RecvOnly,
                        _ => ChanDirection.SendRecv,
                    };
                    return new ChanT(dir, TypExpr(ctx, ct.Value));
                }

            case BinaryExpr { Op: Tok.Or } or UnaryExpr { Op: Tok.Tilde }:
                return UnionType(ctx, e);
            default:
                // Not a type: still resolve identifiers inside for references.
                Expr(ctx, e, null);
                return Universe.Invalid;
        }
    }

    private GoType InstantiateType(GoType gen, List<GoType> targs)
    {
        switch (gen)
        {
            case Alias a:
                a.Origin.Resolve();
                if (a.Origin.TypeParams.Count > 0)
                {
                    return Instantiation.Instantiate(a, targs);
                }

                return InstantiateType(a.Actual, targs);
            case Named n:
                n.Resolve();
                if (n.TypeParams.Count == 0)
                {
                    return gen;
                }

                return Instantiation.Instantiate(n, targs);
            default:
                return gen;
        }
    }

    private long ArrayLength(Context ctx, Expr e)
    {
        var x = Expr(ctx, e, null);
        if (x.Mode == Mode.Constant && x.Val!.ToInt() is { Kind: ConstKind.Int } iv && iv.IntVal >= 0 && iv.IntVal <= long.MaxValue)
        {
            return (long)iv.IntVal;
        }

        return -1;
    }

    private GoType UnionType(Context ctx, Expr e)
    {
        var terms = new List<Term>();
        var stack = new Stack<Expr>();
        stack.Push(e);
        var flat = new List<Expr>();
        while (stack.Count > 0)
        {
            var x = stack.Pop();
            if (x is BinaryExpr { Op: Tok.Or } b)
            {
                stack.Push(b.Y);
                stack.Push(b.X);
            }
            else
            {
                flat.Add(x);
            }
        }

        foreach (var x in flat)
        {
            if (x is UnaryExpr { Op: Tok.Tilde } u)
            {
                terms.Add(new Term(true, TypExpr(ctx, u.X)));
            }
            else
            {
                terms.Add(new Term(false, TypExpr(ctx, x)));
            }
        }

        if (terms.Count == 1 && !terms[0].Tilde)
        {
            return terms[0].Type;
        }

        return new Union(terms);
    }

    private static Ident? EmbeddedFieldIdent(Expr e) => e switch
    {
        Ident id => id,
        StarExpr s => s.X is StarExpr ? null : EmbeddedFieldIdent(s.X),
        SelectorExpr se => se.Sel,
        IndexExpr ix => EmbeddedFieldIdent(ix.X),
        IndexListExpr il => EmbeddedFieldIdent(il.X),
        ParenExpr p => EmbeddedFieldIdent(p.X),
        _ => null,
    };

    private Struct StructTypeOf(Context ctx, StructType st)
    {
        var fields = new List<Var>();
        List<string>? tags = null;
        var result = new Struct(fields, null);
        foreach (var f in st.Fields.List)
        {
            if (f.Type is null)
            {
                continue;
            }

            var t = TypExpr(ctx, f.Type);
            var tag = f.Tag is null ? "" : ConstValue.Unquote(f.Tag.Value) ?? "";
            if (f.Names.Count > 0)
            {
                foreach (var name in f.Names)
                {
                    var v = new Var(name.Pos, _pkg, name.Name, t) { IsField = true, OwnerStruct = result };
                    RecordDef(name, v);
                    fields.Add(v);
                    AddTag(ref tags, fields.Count, tag);
                }
            }
            else
            {
                var id = EmbeddedFieldIdent(f.Type);
                var name = id?.Name ?? "_";
                var v = new Var(id?.Pos ?? f.Type.Pos, _pkg, name, t) { IsField = true, Embedded = true, OwnerStruct = result };
                if (id is not null)
                {
                    RecordDef(id, v);
                }

                fields.Add(v);
                AddTag(ref tags, fields.Count, tag);
            }
        }

        return tags is null ? result : new Struct(fields, tags).WithOwner();
    }

    private static void AddTag(ref List<string>? tags, int count, string tag)
    {
        if (tag.Length > 0 && tags is null)
        {
            tags = [];
        }

        if (tags is null)
        {
            return;
        }

        while (tags.Count < count - 1)
        {
            tags.Add("");
        }

        tags.Add(tag);
    }

    private Interface InterfaceTypeOf(Context ctx, InterfaceType it, Named? def)
    {
        var iface = new Interface();
        GoType recvType = def is not null ? def : iface;
        var methods = new List<Func>();
        var embeddeds = new List<GoType>();
        foreach (var f in it.Methods.List)
        {
            if (f.Names.Count > 0 && f.Type is FuncType ft)
            {
                var name = f.Names[0];
                var scope = new Scope(ctx.Scope, ft.Pos, ft.End, true);
                var sig = CheckFuncType(ctx.With(scope), null, ft, scope, null);
                sig.Recv = new Var(name.Pos, _pkg, "", recvType);
                var m = new Func(name.Pos, _pkg, name.Name, sig);
                RecordDef(name, m);
                if (name.Name != "_")
                {
                    methods.Add(m);
                }
            }
            else if (f.Type is not null)
            {
                embeddeds.Add(f.Type is BinaryExpr { Op: Tok.Or } or UnaryExpr { Op: Tok.Tilde } ? UnionType(ctx, f.Type) : TypExpr(ctx, f.Type));
            }
        }

        TypeSets.SortMethods(methods);
        iface.Methods = methods;
        iface.Embeddeds = embeddeds;
        return iface;
    }

    /// <summary>Resolves <c>pkg.Name</c> where <c>pkg</c> is an imported package; null if <paramref name="se"/> is not qualified.</summary>
    private GoObject? QualifiedObject(Context ctx, SelectorExpr se, bool typeContext)
    {
        if (se.X is Ident xid)
        {
            var (_, o) = ctx.Scope.LookupParent(xid.Name, xid.Pos);
            if (o is PkgName pn)
            {
                pn.Used = true;
                RecordUse(xid, pn);
                var obj = PackageMember(pn.Imported, se.Sel.Name, typeContext, ctx.HintCall);
                if (obj is not null)
                {
                    RecordUse(se.Sel, obj);
                }

                return obj;
            }
        }

        if (typeContext)
        {
            Expr(ctx, se, null);
        }

        return null;
    }

    /// <summary>Looks up an exported member of an imported package, inventing placeholders for unresolvable packages.</summary>
    private static GoObject? PackageMember(Package pkg, string name, bool typeContext, bool callContext)
    {
        var obj = pkg.Scope.Lookup(name);
        if (obj is not null)
        {
            return obj.Exported || pkg.Fake ? obj : null;
        }

        if (!pkg.Fake)
        {
            return null;
        }

        lock (pkg)
        {
            obj = pkg.Scope.Lookup(name);
            if (obj is not null)
            {
                return obj;
            }

            if (typeContext)
            {
                var tn = new TypeName(0, pkg, name, null);
                var n = new Named(tn, Universe.Invalid);
                _ = n;
                obj = tn;
            }
            else if (callContext)
            {
                obj = new Func(0, pkg, name, new Signature { Results = new Tuple([new Var(0, pkg, "", Universe.Invalid)]) });
            }
            else
            {
                obj = new Var(0, pkg, name, Universe.Invalid);
            }

            pkg.Scope.Insert(obj);
            return obj;
        }
    }
}

internal static class StructExtensions
{
    /// <summary>Re-points the fields' owner to this struct (after it was rebuilt with tags).</summary>
    public static Struct WithOwner(this Struct s)
    {
        foreach (var f in s.Fields)
        {
            f.OwnerStruct = s;
        }

        return s;
    }
}
