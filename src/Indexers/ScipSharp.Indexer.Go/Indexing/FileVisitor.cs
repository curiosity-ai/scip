namespace ScipSharp.Indexer.Go.Indexing;

using System.Globalization;
using System.Text;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

/// <summary>Second pass over a file: emits occurrences and local symbols (port of <c>visitors.fileVisitor</c>).</summary>
internal sealed class FileVisitor : IAstVisitor
{
    private sealed record Local(string Symbol, GoObject? Obj);

    private readonly DocumentBuilder _doc;
    private readonly GoPackage _pkg;
    private readonly GoFile _file;
    private readonly Info _info;
    private readonly PackageSymbols _pkgSymbols;
    private readonly GlobalSymbols _global;
    private readonly Loader _loader;
    private readonly Dictionary<int, Local> _locals = [];
    private readonly List<string> _localOrder = [];
    private readonly List<Occurrence> _occurrences = [];
    private readonly Dictionary<int, GoObject> _caseClauses = [];
    private readonly Dictionary<int, Range> _declarationRanges;
    private readonly OccurrenceRoleScan? _roles;

    /// <summary>Global symbols referenced from this file with the object (or package) they denote.</summary>
    public Dictionary<string, object> ReferencedObjects { get; } = new(StringComparer.Ordinal);

    public FileVisitor(DocumentBuilder doc, GoPackage pkg, GoFile file, PackageSymbols pkgSymbols, GlobalSymbols global, Loader loader, bool occurrenceRoles)
    {
        _doc = doc;
        _pkg = pkg;
        _file = file;
        _info = pkg.Info!;
        _pkgSymbols = pkgSymbols;
        _global = global;
        _loader = loader;
        foreach (var (node, obj) in _info.Implicits)
        {
            if (node is CaseClause && node.Pos >= file.Source.Base && node.Pos <= file.Source.Base + file.Source.Size)
            {
                _caseClauses[obj.Pos] = obj;
            }
        }

        if (doc.PackageOccurrence is { } po)
        {
            _occurrences.Add(po);
        }

        _declarationRanges = CollectDeclarationRanges();
        _roles = occurrenceRoles ? new OccurrenceRoleScan(_info, file) : null;
    }

    private Range RangeOf(int start, int end)
    {
        var (sl, sc) = _file.Source.LineColumn(start);
        var (el, ec) = _file.Source.LineColumn(end);
        return new Range(sl, sc, el, ec);
    }

    private Range RangeFromName(int pos, string name, bool adjust)
    {
        var (l, c) = _file.Source.LineColumn(pos);
        var a = adjust ? 1 : 0;
        return new Range(l, c + a, l, c + Encoding.UTF8.GetByteCount(name) + a);
    }

    private Dictionary<int, Range> CollectDeclarationRanges()
    {
        var ranges = new Dictionary<int, Range>();
        void Record(Ident? name, Node? declaration, CommentGroup? doc)
        {
            if (name is null || name.Name == "_" || declaration is null)
            {
                return;
            }

            var start = declaration.Pos;
            if (doc is not null && doc.Pos < start)
            {
                start = doc.Pos;
            }

            ranges[name.Pos] = RangeOf(start, declaration.End);
        }

        foreach (var declaration in _file.Decls)
        {
            if (declaration is FuncDecl fn)
            {
                Record(fn.Name, fn, null);
                continue;
            }

            if (declaration is not GenDecl { Tok: Tok.Type or Tok.Var or Tok.Const } general)
            {
                continue;
            }

            foreach (var spec in general.Specs)
            {
                Node owner = spec;
                CommentGroup? docs = null;
                if (general.Specs.Count == 1)
                {
                    owner = general;
                    docs = general.Doc;
                }

                switch (spec)
                {
                    case TypeSpec ts:
                        if (ts.Doc is not null)
                        {
                            docs = ts.Doc;
                        }

                        Record(ts.Name, owner, docs);
                        break;
                    case ValueSpec vs:
                        if (vs.Doc is not null)
                        {
                            docs = vs.Doc;
                        }

                        foreach (var name in vs.Names)
                        {
                            Record(name, owner, docs);
                        }

                        break;
                }

                AstWalk.Inspect(spec, n =>
                {
                    switch (n)
                    {
                        case InterfaceType it:
                            foreach (var method in it.Methods.List)
                            {
                                foreach (var name in method.Names)
                                {
                                    Record(name, method, method.Doc);
                                }
                            }

                            break;
                        case StructType st:
                            foreach (var field in st.Fields.List)
                            {
                                if (field.Names.Count > 0)
                                {
                                    foreach (var name in field.Names)
                                    {
                                        Record(name, field, field.Doc);
                                    }
                                }
                                else
                                {
                                    foreach (var name in SyntaxVisitors.IdentsOfTypeExpr(field.Type))
                                    {
                                        Record(name, field, field.Doc);
                                    }
                                }
                            }

                            break;
                    }

                    return true;
                });
            }
        }

        return ranges;
    }

    private string CreateNewLocalSymbol(int pos, GoObject? obj)
    {
        var symbol = string.Create(CultureInfo.InvariantCulture, $"local {_locals.Count}");
        _locals[pos] = new Local(symbol, obj);
        _localOrder.Add(symbol);
        return symbol;
    }

    public void Run()
    {
        // ast.Walk(visitor, file): the File case walks the doc comment and the declarations.
        foreach (var d in _file.Decls)
        {
            AstWalk.Walk(this, d);
        }
    }

    public IAstVisitor? Visit(Node n)
    {
        switch (n)
        {
            case ImportSpec spec:
                {
                    var pkgName = _info.PkgNameOf(spec);
                    if (pkgName is null)
                    {
                        return null;
                    }

                    var imported = _loader.PackageOf(pkgName.Imported);
                    if (imported is null)
                    {
                        return null;
                    }

                    if (_global.GetPkgSymbol(imported.ImportPath) is { } refSym)
                    {
                        ReferencedObjects.TryAdd(refSym, imported);
                    }

                    if (spec.Name is { Name: not "." and not "_" } && _global.GetPkgSymbol(imported.ImportPath) is { } sym)
                    {
                        NewReference(sym, RangeFromName(spec.Name.Pos, spec.Name.Name, false), false, _roles is null ? SymbolRole.ReadAccess : SymbolRole.UnspecifiedSymbolRole, 0);
                    }

                    if (_global.GetPkgSymbol(imported.ImportPath) is { } psym)
                    {
                        NewReference(psym, RangeFromName(spec.Path.Pos, imported.ImportPath, true), false, _roles is null ? SymbolRole.ReadAccess : SymbolRole.UnspecifiedSymbolRole, 0);
                    }

                    return null;
                }

            case SelectorExpr se:
                if (se.X is Ident xid && _info.Uses.TryGetValue(xid, out var use) && use is PkgName pn)
                {
                    var imported = _loader.PackageOf(pn.Imported);
                    var sym = imported is null ? null : _global.GetPkgSymbol(imported.ImportPath);
                    if (sym is null)
                    {
                        return null;
                    }

                    ReferencedObjects.TryAdd(sym, imported!);
                    NewReference(sym, RangeOf(xid.Pos, xid.End), false, _roles is null ? SymbolRole.ReadAccess : SymbolRole.UnspecifiedSymbolRole, 0);
                    AstWalk.Walk(this, se.Sel);
                    return null;
                }

                return this;
            case Ident id:
                {
                    if (id.Name == "_")
                    {
                        return null;
                    }

                    if (_caseClauses.TryGetValue(id.Pos, out var clauseObj))
                    {
                        var symName = CreateNewLocalSymbol(clauseObj.Pos, clauseObj);
                        NewDefinition(symName, RangeOf(id.Pos, id.End), null, false);
                        return null;
                    }

                    if (_info.Defs.TryGetValue(id, out var def) && def is not null)
                    {
                        string symName;
                        if (_pkgSymbols.GetSymbol(def.Pos) is { } ps)
                        {
                            symName = ps;
                        }
                        else if (_global.GetSymbolInformation(_pkg.ImportPath, def.Pos) is { } gs)
                        {
                            symName = gs.Symbol;
                        }
                        else
                        {
                            symName = _locals.ContainsKey(def.Pos) ? CreateDuplicate(def) : CreateNewLocalSymbol(def.Pos, def);
                        }

                        NewDefinition(symName, RangeOf(id.Pos, id.End), _declarationRanges.TryGetValue(id.Pos, out var r) ? r : null, IsDeprecated(def.Pos));
                    }

                    if (_info.Uses.TryGetValue(id, out var refObj))
                    {
                        if (refObj is PkgName)
                        {
                            return this;
                        }

                        string symbol;
                        var deprecated = false;
                        if (_locals.TryGetValue(refObj.Pos, out var local))
                        {
                            symbol = local.Symbol;
                        }
                        else
                        {
                            var info = _global.GetSymbolOfObject(refObj);
                            if (info is null)
                            {
                                return this;
                            }

                            symbol = info.Symbol;
                            deprecated = GoSymbols.IsDocDeprecated(info.Documentation);
                            ReferencedObjects.TryAdd(symbol, refObj);
                        }

                        NewReference(symbol, RangeOf(id.Pos, id.End), deprecated, _roles?.AccessOf(id, refObj) ?? SymbolRole.ReadAccess, _roles?.RolesOf(id) ?? 0);
                    }

                    return this;
                }
        }

        return this;
    }

    private string CreateDuplicate(GoObject def) => _locals[def.Pos].Symbol;

    private bool IsDeprecated(int pos)
    {
        if (_pkgSymbols.Get(pos) is { } info)
        {
            return GoSymbols.IsDocDeprecated(info.Documentation);
        }

        if (_global.GetSymbolInformation(_pkg.ImportPath, pos) is { } g)
        {
            return GoSymbols.IsDocDeprecated(g.Documentation);
        }

        return false;
    }

    private static Diagnostic DeprecatedDiagnostic()
    {
        var d = new Diagnostic { Severity = Severity.Warning, Message = "Deprecated" };
        d.Tags.Add(DiagnosticTag.Deprecated);
        return d;
    }

    private void NewDefinition(string symbol, Range range, Range? enclosing, bool deprecated)
    {
        var occ = new Occurrence { Symbol = symbol, SymbolRoles = (int)SymbolRole.Definition };
        occ.SetSourceRange(range);
        if (enclosing is { } e)
        {
            occ.SetEnclosingSourceRange(e);
        }

        if (deprecated)
        {
            occ.Diagnostics.Add(DeprecatedDiagnostic());
        }

        _occurrences.Add(occ);
    }

    /// <summary>
    /// A reference with the access bits of <paramref name="access"/> (scip-go marks every reference <c>ReadAccess</c>; with
    /// occurrence roles on only a variable, field or constant read is) and the <see cref="OccurrenceRole"/> bits of <paramref name="roles"/>.
    /// </summary>
    private void NewReference(string symbol, Range range, bool deprecated, SymbolRole access, int roles)
    {
        var occ = new Occurrence { Symbol = symbol, SymbolRoles = (int)access, OccurrenceRoles = roles };
        occ.SetSourceRange(range);
        if (deprecated)
        {
            occ.Diagnostics.Add(DeprecatedDiagnostic());
        }

        _occurrences.Add(occ);
    }

    public Document ToScipDocument()
    {
        if (_file.Source.Name.EndsWith("_test.go", StringComparison.Ordinal))
        {
            foreach (var occ in _occurrences)
            {
                occ.SymbolRoles |= (int)SymbolRole.Test;
            }
        }

        var doc = new Document
        {
            Language = "go",
            RelativePath = _doc.RelativePath,
            PositionEncoding = PositionEncoding.Utf8CodeUnitOffsetFromLineStart,
        };
        doc.Occurrences.AddRange(_occurrences);
        var fileSymbols = _pkgSymbols.SymbolsForFile(_file.Source);
        var lastIndex = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < fileSymbols.Count; i++)
        {
            lastIndex[fileSymbols[i].Symbol] = i;
        }

        // Upstream may emit one SymbolInformation per declaration of the same symbol (e.g. several init functions);
        // keep the one a symbol table lookup would pick (the last).
        doc.Symbols.AddRange(fileSymbols.Where((s, i) => lastIndex[s.Symbol] == i));
        foreach (var (_, local) in _locals.OrderBy(kv => kv.Value.Symbol.Length).ThenBy(kv => kv.Value.Symbol, StringComparer.Ordinal))
        {
            var si = new SymbolInformation { Symbol = local.Symbol };
            if (local.Obj is { } obj)
            {
                si.DisplayName = obj.Name;
                si.Kind = GoSymbols.KindForObject(obj);
                if (!_caseClauses.ContainsKey(obj.Pos))
                {
                    var txt = SignatureText(obj);
                    if (txt.Length > 0)
                    {
                        si.SignatureDocumentation = new ScipSharp.Signature { Language = "go", Text = txt };
                    }
                }
            }

            doc.Symbols.Add(si);
        }

        return doc;
    }

    private static string SignatureText(GoObject obj)
    {
        if (obj is PkgName pn)
        {
            return "import " + pn.Name + " " + pn.Imported.Path;
        }

        return TypeString.ObjectString(obj, _ => "");
    }
}
