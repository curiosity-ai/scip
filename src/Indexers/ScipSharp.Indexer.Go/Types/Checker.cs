using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Resolves import paths to (possibly lazily checked) packages.</summary>
internal interface IImporter
{
    /// <summary>Returns the package for <paramref name="path"/> imported from a file in <paramref name="fromDir"/>.</summary>
    Package Import(string path, string fromDir);
}

/// <summary>
/// A Go type checker (simplified port of <c>go/types</c>). Package-level objects are resolved lazily, so dependency
/// packages only pay for what is used; project packages are fully checked (including function bodies) with
/// <see cref="Info"/> recording definitions and uses.
/// </summary>
internal sealed partial class Checker
{
    private sealed class DeclInfo
    {
        public required Scope FileScope { get; init; }

        public GoFile? File { get; init; }

        public Expr? TypeExpr { get; init; }

        public Expr? Init { get; init; }

        /// <summary>For <c>var a, b = f()</c>: all variables initialized by the single expression.</summary>
        public List<Var>? Lhs { get; init; }

        public TypeSpec? TypeSpec { get; init; }

        public FuncDecl? FuncDecl { get; init; }

        public int Iota { get; init; }

        public bool InheritedConst { get; init; }
    }

    private readonly Package _pkg;
    private readonly List<GoFile> _files;
    private readonly IImporter _importer;
    private readonly Info? _info;
    private readonly string _goVersion;
    private readonly Dictionary<GoObject, DeclInfo> _objMap = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<GoObject> _grey = new(ReferenceEqualityComparer.Instance);
    private readonly List<GoObject> _objList = [];
    private readonly List<(Func Func, DeclInfo Decl)> _funcs = [];
    private readonly List<(GoFile File, Scope Scope)> _fileScopes = [];
    private bool _collected;

    public Checker(Package pkg, List<GoFile> files, IImporter importer, Info? info, string goVersion = "")
    {
        _pkg = pkg;
        _files = files;
        _importer = importer;
        _info = info;
        _goVersion = goVersion;
    }

    public Package Package => _pkg;

    public Info? Info => _info;

    public int ErrorCount { get; private set; }

    private void Error() => ErrorCount++;

    // ---- recording ----

    private void RecordDef(Ident id, GoObject? obj)
    {
        if (_info is not null)
        {
            _info.Defs[id] = obj;
        }
    }

    private void RecordUse(Ident id, GoObject obj)
    {
        if (_info is not null)
        {
            _info.Uses[id] = obj;
        }
    }

    private void RecordImplicit(Node n, GoObject obj)
    {
        if (_info is not null)
        {
            _info.Implicits[n] = obj;
        }
    }

    private void RecordType(Expr e, GoType t)
    {
        if (_info is not null)
        {
            _info.Types[e] = t;
        }
    }

    private static bool StackOk() => RuntimeHelpers.TryEnsureSufficientExecutionStack();

    // ---- object collection (port of resolver.go) ----

    /// <summary>Collects package-level objects of all files (lazily resolvable). Idempotent.</summary>
    public void CollectObjects()
    {
        if (_collected)
        {
            return;
        }

        _collected = true;
        var methods = new List<(Func Func, string BaseName, DeclInfo Decl)>();
        foreach (var file in _files)
        {
            if (_pkg.Name.Length == 0)
            {
                _pkg.Name = file.Name.Name;
            }

            var fileScope = new Scope(_pkg.Scope, file.Pos, file.End, false);
            _fileScopes.Add((file, fileScope));
            var dir = Path.GetDirectoryName(file.Source.Name) ?? "";
            foreach (var decl in file.Decls)
            {
                switch (decl)
                {
                    case GenDecl { Tok: Tok.Import } gd:
                        foreach (var spec in gd.Specs.OfType<ImportSpec>())
                        {
                            CollectImport(spec, fileScope, dir);
                        }

                        break;
                    case GenDecl { Tok: Tok.Const } gd:
                        {
                            ValueSpec? last = null;
                            foreach (var spec in gd.Specs.OfType<ValueSpec>())
                            {
                                var inherited = false;
                                if (spec.Type is not null || spec.Values.Count > 0)
                                {
                                    last = spec;
                                }
                                else
                                {
                                    inherited = true;
                                }

                                for (var i = 0; i < spec.Names.Count; i++)
                                {
                                    var name = spec.Names[i];
                                    var obj = new Const(name.Pos, _pkg, name.Name, null, null);
                                    var init = last is not null && i < last.Values.Count ? last.Values[i] : null;
                                    var d = new DeclInfo { FileScope = fileScope, File = file, TypeExpr = last?.Type, Init = init, Iota = spec.Iota, InheritedConst = inherited };
                                    DeclarePkgObj(name, obj, d);
                                }
                            }

                            break;
                        }

                    case GenDecl { Tok: Tok.Var } gd:
                        foreach (var spec in gd.Specs.OfType<ValueSpec>())
                        {
                            List<Var>? lhs = null;
                            if (spec.Values.Count == 1 && spec.Names.Count > 1)
                            {
                                lhs = [];
                            }

                            var objs = new List<Var>();
                            foreach (var name in spec.Names)
                            {
                                objs.Add(new Var(name.Pos, _pkg, name.Name, null));
                            }

                            lhs?.AddRange(objs);
                            for (var i = 0; i < spec.Names.Count; i++)
                            {
                                var init = lhs is not null ? spec.Values[0] : i < spec.Values.Count ? spec.Values[i] : null;
                                var d = new DeclInfo { FileScope = fileScope, File = file, TypeExpr = spec.Type, Init = init, Lhs = lhs };
                                DeclarePkgObj(spec.Names[i], objs[i], d);
                            }
                        }

                        break;
                    case GenDecl { Tok: Tok.Type } gd:
                        foreach (var spec in gd.Specs.OfType<TypeSpec>())
                        {
                            var obj = new TypeName(spec.Name.Pos, _pkg, spec.Name.Name, null) { DeclaredAsAlias = spec.Assign != 0 };
                            var d = new DeclInfo { FileScope = fileScope, File = file, TypeSpec = spec };
                            if (spec.Assign != 0)
                            {
                                var alias = new Alias(obj, null);
                                alias.Resolver = a => ResolveAlias(a, d);
                            }
                            else
                            {
                                var named = new Named(obj, null);
                                named.Resolver = n => ResolveNamed(n, d);
                            }

                            DeclarePkgObj(spec.Name, obj, d);
                        }

                        break;
                    case FuncDecl fd:
                        {
                            var name = fd.Name;
                            var obj = new Func(name.Pos, _pkg, name.Name, null) { Decl = fd };
                            var d = new DeclInfo { FileScope = fileScope, File = file, FuncDecl = fd };
                            if (fd.Recv is null)
                            {
                                if (name.Name == "init" || (name.Name == "main" && _pkg.Name == "main" && false))
                                {
                                    // init functions are not declared in the package scope.
                                    obj.Parent = _pkg.Scope;
                                    RecordDef(name, obj);
                                    _objMap[obj] = d;
                                    _objList.Add(obj);
                                    obj.Resolver = o => ObjDecl(o);
                                }
                                else
                                {
                                    DeclarePkgObj(name, obj, d);
                                }
                            }
                            else
                            {
                                // Method: associate with the receiver base type after all objects are collected.
                                var (ptr, baseName) = ReceiverBase(fd.Recv);
                                obj.HasPtrRecv = ptr;
                                RecordDef(name, obj);
                                _objMap[obj] = d;
                                _objList.Add(obj);
                                obj.Resolver = o => ObjDecl(o);
                                if (baseName is not null)
                                {
                                    methods.Add((obj, baseName, d));
                                }
                            }

                            _funcs.Add((obj, d));
                            break;
                        }
                }
            }
        }

        // Associate methods with their receiver base types.
        foreach (var (func, baseName, _) in methods)
        {
            if (func.Name == "_")
            {
                continue;
            }

            if (_pkg.Scope.Lookup(baseName) is not TypeName tn)
            {
                continue;
            }

            var t = tn.RawType;
            var guard = 0;
            while (t is Alias a && guard++ < 10)
            {
                a.Resolve();
                t = a.Rhs is { } rhs ? TypeUtil.Unalias(rhs) : null;
                if (t is Named { IsInstance: true } inst)
                {
                    t = inst.Origin;
                }
            }

            if (t is Named n && ReferenceEquals(n.Obj.Pkg, _pkg))
            {
                n.AddMethod(func);
            }
        }
    }

    private static (bool Ptr, string? BaseName) ReceiverBase(FieldList recv)
    {
        if (recv.List.Count == 0 || recv.List[0].Type is not { } t)
        {
            return (false, null);
        }

        var ptr = false;
        while (true)
        {
            switch (t)
            {
                case ParenExpr p:
                    t = p.X;
                    continue;
                case StarExpr s:
                    ptr = true;
                    t = s.X;
                    continue;
                case IndexExpr ix:
                    t = ix.X;
                    continue;
                case IndexListExpr il:
                    t = il.X;
                    continue;
                case Ident id:
                    return (ptr, id.Name);
                default:
                    return (ptr, null);
            }
        }
    }

    private void DeclarePkgObj(Ident name, GoObject obj, DeclInfo d)
    {
        RecordDef(name, obj);
        _objMap[obj] = d;
        _objList.Add(obj);
        obj.Resolver = o => ObjDecl(o);
        if (name.Name == "_")
        {
            obj.Parent = _pkg.Scope;
            return;
        }

        if (_pkg.Scope.Insert(obj) is not null)
        {
            Error();
        }
    }

    private void CollectImport(ImportSpec spec, Scope fileScope, string dir)
    {
        var path = ConstValue.Unquote(spec.Path.Value) ?? "";
        if (path.Length == 0)
        {
            return;
        }

        Package imp;
        if (path == "C")
        {
            imp = new Package("C", "C") { Fake = true };
        }
        else
        {
            imp = _importer.Import(path, dir);
        }

        if (!_pkg.Imports.Contains(imp))
        {
            _pkg.Imports.Add(imp);
        }

        var name = imp.Name;
        if (spec.Name is not null)
        {
            name = spec.Name.Name;
        }

        if (name.Length == 0)
        {
            name = path[(path.LastIndexOf('/') + 1)..];
        }

        var pkgName = new PkgName(spec.Pos, _pkg, name, imp);
        if (spec.Name is not null)
        {
            RecordDef(spec.Name, pkgName);
        }
        else
        {
            RecordImplicit(spec, pkgName);
        }

        if (name == ".")
        {
            // Dot import: merge exported objects into the file scope.
            foreach (var n in imp.Scope.NamesInOrder)
            {
                var o = imp.Scope.Lookup(n)!;
                if (o.Exported)
                {
                    var saved = o.Parent;
                    fileScope.Insert(o);
                    o.Parent = saved;
                }
            }

            return;
        }

        if (name != "_")
        {
            fileScope.Insert(pkgName);
        }
    }

    // ---- package-level declarations (port of decl.go) ----

    /// <summary>Type-checks every package-level declaration and, if requested, function bodies.</summary>
    public void CheckPackage(bool checkBodies)
    {
        CollectObjects();
        foreach (var obj in _objList.ToArray())
        {
            if (obj is TypeName { RawType: Named n })
            {
                n.Resolve();
                _ = n.Underlying;
            }
            else if (obj is TypeName { RawType: Alias a })
            {
                a.Resolve();
            }
            else
            {
                _ = obj.Type;
            }
        }

        if (!checkBodies)
        {
            return;
        }

        foreach (var (func, d) in _funcs)
        {
            if (d.FuncDecl?.Body is { } body && func.Type is Signature sig && _funcScopes.TryGetValue(func, out var scope))
            {
                FuncBody(sig, body, scope);
            }
        }
    }

    private readonly Dictionary<Func, Scope> _funcScopes = new(ReferenceEqualityComparer.Instance);

    private void ObjDecl(GoObject obj)
    {
        if (!_objMap.TryGetValue(obj, out var d))
        {
            return;
        }

        if (!_grey.Add(obj))
        {
            return;
        }

        try
        {
            switch (obj)
            {
                case Const c:
                    ConstDecl(c, d);
                    break;
                case Var v:
                    VarDecl(v, d);
                    break;
                case TypeName tn:
                    if (tn.RawType is Named n)
                    {
                        n.Resolve();
                    }
                    else if (tn.RawType is Alias a)
                    {
                        a.Resolve();
                    }

                    break;
                case Func f:
                    FuncDeclare(f, d);
                    break;
            }
        }
        finally
        {
            _objMap.Remove(obj);
        }
    }

    private Context NewContext(Scope scope) => new() { Scope = scope };

    private void ConstDecl(Const c, DeclInfo d)
    {
        var ctx = NewContext(d.FileScope);
        ctx.Iota = ConstValue.MakeInt(d.Iota);
        GoType? typ = null;
        if (d.TypeExpr is not null)
        {
            typ = TypExpr(ctx, d.TypeExpr);
        }

        if (d.Init is null)
        {
            c.SetType(typ ?? Universe.Invalid);
            c.Val = ConstValue.Unknown;
            return;
        }

        var x = Expr(ctx, d.Init, typ);
        if (typ is not null && TypeUtil.IsValid(typ))
        {
            if (x.Mode == Mode.Constant && TypeUtil.Under(typ) is Basic b)
            {
                x.Val = x.Val!.Represent(b);
            }

            x.Type = typ;
        }

        c.SetType(x.Type ?? Universe.Invalid);
        c.Val = x.Mode == Mode.Constant ? x.Val : ConstValue.Unknown;
    }

    private void VarDecl(Var v, DeclInfo d)
    {
        var ctx = NewContext(d.FileScope);
        GoType? typ = null;
        if (d.TypeExpr is not null)
        {
            typ = TypExpr(ctx, d.TypeExpr);
            v.SetType(typ);
            if (d.Lhs is not null)
            {
                foreach (var o in d.Lhs)
                {
                    o.SetType(typ);
                }
            }
        }

        if (d.Init is null)
        {
            if (typ is null)
            {
                v.SetType(Universe.Invalid);
            }

            return;
        }

        if (d.Lhs is not null)
        {
            // var a, b = f()
            foreach (var o in d.Lhs)
            {
                _grey.Add(o);
            }

            var x = Expr(ctx, d.Init, null, allowTuple: true, commaOk: d.Lhs.Count == 2);
            var types = TupleTypes(x, d.Lhs.Count);
            for (var i = 0; i < d.Lhs.Count; i++)
            {
                if (typ is null)
                {
                    d.Lhs[i].SetType(i < types.Count ? DefaultType(types[i]) : Universe.Invalid);
                }

                _objMap.Remove(d.Lhs[i]);
            }

            return;
        }

        var r = Expr(ctx, d.Init, typ);
        if (typ is null)
        {
            v.SetType(DefaultType(r.Type ?? Universe.Invalid));
        }
    }

    private void FuncDeclare(Func f, DeclInfo d)
    {
        var fd = d.FuncDecl!;
        var scope = new Scope(d.FileScope, fd.Pos, fd.End, true);
        var ctx = NewContext(scope);
        var sig = CheckFuncType(ctx, fd.Recv, fd.Type, scope, f);
        f.SetType(sig);
        _funcScopes[f] = scope;
    }

    private void ResolveNamed(Named named, DeclInfo d)
    {
        var spec = d.TypeSpec!;
        var ctx = NewContext(d.FileScope);
        if (spec.TypeParams is { } tpl)
        {
            var scope = new Scope(d.FileScope, spec.Pos, spec.End, false);
            ctx = NewContext(scope);
            named.TypeParams = CollectTypeParams(ctx, tpl);
        }

        named.FromRhs = null;
        var rhs = DefinedType(ctx, spec.Type, named);
        named.SetUnderlying(rhs);
        _ = named.Underlying;
    }

    private void ResolveAlias(Alias alias, DeclInfo d)
    {
        var spec = d.TypeSpec!;
        var ctx = NewContext(d.FileScope);
        if (spec.TypeParams is { } tpl)
        {
            var scope = new Scope(d.FileScope, spec.Pos, spec.End, false);
            ctx = NewContext(scope);
            alias.TypeParams = CollectTypeParams(ctx, tpl);
        }

        alias.Rhs = Universe.Invalid;
        alias.Rhs = TypExpr(ctx, spec.Type);
    }

    private List<TypeParam> CollectTypeParams(Context ctx, FieldList list)
    {
        var tparams = new List<TypeParam>();
        foreach (var f in list.List)
        {
            foreach (var name in f.Names)
            {
                var tn = new TypeName(name.Pos, _pkg, name.Name, null);
                var tp = new TypeParam(tn, tparams.Count, null);
                Declare(ctx.Scope, name, tn, 0);
                tparams.Add(tp);
            }
        }

        var idx = 0;
        foreach (var f in list.List)
        {
            GoType bound = Universe.Invalid;
            if (f.Type is not null)
            {
                bound = BoundType(ctx, f.Type);
            }

            for (var i = 0; i < f.Names.Count; i++)
            {
                tparams[idx++].Bound = bound;
            }
        }

        return tparams;
    }

    private GoType BoundType(Context ctx, Expr e)
    {
        // A constraint can be a type set (e.g. ~int | string) rather than an interface.
        if (e is BinaryExpr { Op: Tok.Or } or UnaryExpr { Op: Tok.Tilde })
        {
            var u = UnionType(ctx, e);
            return new Interface { Embeddeds = [u], Implicit = true };
        }

        var t = TypExpr(ctx, e);
        if (TypeUtil.Under(t) is not Interface && TypeUtil.IsValid(t))
        {
            return new Interface { Embeddeds = [t], Implicit = true };
        }

        return t;
    }

    /// <summary>Declares <paramref name="obj"/> in <paramref name="scope"/> and records the definition.</summary>
    private void Declare(Scope scope, Ident? id, GoObject obj, int scopePos)
    {
        if (id is not null)
        {
            RecordDef(id, obj);
        }

        if (obj.Name != "_")
        {
            obj.ScopePos = scopePos;
            if (scope.Insert(obj) is not null)
            {
                Error();
            }
        }
    }

    /// <summary>Checks the signature of a function or method and declares its parameters in <paramref name="scope"/>.</summary>
    private Signature CheckFuncType(Context ctx, FieldList? recvList, FuncType ftype, Scope scope, Func? owner)
    {
        var sig = new Signature();
        if (recvList is { List.Count: > 0 } && recvList.List[0].Type is { } rtyp)
        {
            var rfield = recvList.List[0];
            var (recvType, rtparams) = ReceiverType(ctx, rtyp);
            sig.RecvTypeParams = rtparams;
            var rname = rfield.Names.Count > 0 ? rfield.Names[0] : null;
            var recv = new Var(rname?.Pos ?? rtyp.Pos, _pkg, rname?.Name ?? "", recvType) { IsParam = true };
            if (rname is not null)
            {
                Declare(scope, rname, recv, ftype.End);
            }

            sig.Recv = recv;
        }

        if (ftype.TypeParams is { } tpl)
        {
            sig.TypeParams = CollectTypeParams(ctx, tpl);
        }

        var (pars, variadic) = CollectParams(ctx, ftype.Params, scope, true, ftype.End);
        var (results, _) = ftype.Results is null ? ([], false) : CollectParams(ctx, ftype.Results, scope, false, ftype.End);
        sig.Params = new Tuple(pars);
        sig.Results = new Tuple(results);
        sig.Variadic = variadic;
        return sig;
    }

    private (GoType Type, List<TypeParam> TParams) ReceiverType(Context ctx, Expr rtyp)
    {
        var ptr = false;
        var e = rtyp;
        while (true)
        {
            if (e is ParenExpr p)
            {
                e = p.X;
                continue;
            }

            if (e is StarExpr s)
            {
                ptr = true;
                RecordType(s, Universe.Invalid);
                e = s.X;
                continue;
            }

            break;
        }

        List<Expr>? targExprs = null;
        var baseExpr = e;
        if (e is IndexExpr ix)
        {
            baseExpr = ix.X;
            targExprs = [ix.Index];
        }
        else if (e is IndexListExpr il)
        {
            baseExpr = il.X;
            targExprs = il.Indices;
        }

        GoType t;
        var rtparams = new List<TypeParam>();
        if (targExprs is not null && baseExpr is Ident bid)
        {
            // Generic receiver: declare fresh type parameters bound like the type's own.
            var baseObj = Resolve(ctx, bid, typeContext: true);
            var gen = baseObj is TypeName tn ? tn.Type : Universe.Invalid;
            if (TypeUtil.Unalias(gen) is Named gn)
            {
                gn.Resolve();
                var orig = gn.Origin;
                var args = new List<GoType>();
                for (var i = 0; i < targExprs.Count; i++)
                {
                    if (targExprs[i] is Ident aid)
                    {
                        var tname = new TypeName(aid.Pos, _pkg, aid.Name, null);
                        var tp = new TypeParam(tname, i, null);
                        Declare(ctx.Scope, aid, tname, 0);
                        RecordUse(aid, tname);
                        rtparams.Add(tp);
                        args.Add(tp);
                    }
                    else
                    {
                        args.Add(Universe.Invalid);
                    }
                }

                // Substitute the bounds of the generic type's parameters.
                var map = Instantiation.MakeMap(orig.TypeParams, args);
                for (var i = 0; i < rtparams.Count && i < orig.TypeParams.Count; i++)
                {
                    rtparams[i].Bound = Instantiation.Subst(orig.TypeParams[i].Bound, map);
                }

                t = Instantiation.Instantiate(orig, args);
            }
            else
            {
                t = Universe.Invalid;
            }

            RecordType(e, t);
        }
        else
        {
            t = TypExpr(ctx, baseExpr);
        }

        if (ptr)
        {
            t = new Pointer(t);
        }

        return (t, rtparams);
    }

    private (List<Var> Vars, bool Variadic) CollectParams(Context ctx, FieldList list, Scope scope, bool variadicOk, int scopePos)
    {
        var vars = new List<Var>();
        var variadic = false;
        for (var fi = 0; fi < list.List.Count; fi++)
        {
            var field = list.List[fi];
            var ftype = field.Type!;
            GoType t;
            if (ftype is Ellipsis el && variadicOk && fi == list.List.Count - 1)
            {
                var elt = el.Elt is not null ? TypExpr(ctx, el.Elt) : Universe.Invalid;
                t = new Slice(elt);
                variadic = true;
            }
            else
            {
                t = TypExpr(ctx, ftype);
            }

            if (field.Names.Count > 0)
            {
                foreach (var name in field.Names)
                {
                    var v = new Var(name.Pos, _pkg, name.Name, t) { IsParam = true };
                    Declare(scope, name, v, scopePos);
                    vars.Add(v);
                }
            }
            else
            {
                vars.Add(new Var(ftype.Pos, _pkg, "", t) { IsParam = true });
            }
        }

        return (vars, variadic);
    }

    /// <summary>The scope for a file (imports), for callers resolving identifiers outside function bodies.</summary>
    public Scope? FileScopeOf(GoFile f)
    {
        foreach (var (file, scope) in _fileScopes)
        {
            if (ReferenceEquals(file, f))
            {
                return scope;
            }
        }

        return null;
    }

    private GoType DefaultType(GoType t) => TypeUtil.Default(t);
}
