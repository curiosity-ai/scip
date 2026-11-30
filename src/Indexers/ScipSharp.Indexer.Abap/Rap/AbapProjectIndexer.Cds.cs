using System.Text.RegularExpressions;
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Cds.Expressions;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Rap;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// CDS data definitions (DDLS), metadata extensions (DDLX) and dictionary table fields: their declarations and the
/// references between them. See README.md, "CDS and RAP".
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    private const string CdsFence = "cds";

    /// <summary>Object types whose sources are indexed here instead of declaring the object at its XML file.</summary>
    private static readonly HashSet<string> CdsObjectTypes = new(StringComparer.Ordinal) { "DDLS", "DDLX", "DCLS", "BDEF", "SRVD", "SRVB" };

    private static readonly string[] CdsSourceExtensions = [".asddls", ".acds", ".asddlxs", ".asdcls", ".asbdef", ".srvdsrv"];

    /// <summary>CDS entities defined in the sources (not extensions), by upper-case name.</summary>
    private readonly Dictionary<string, CdsEntityModel> _cdsEntities = new(StringComparer.Ordinal);

    /// <summary>Every DDLS and DDLX that parsed, with its source file.</summary>
    private readonly List<(CdsEntityModel Model, FileState File, IObject Object)> _cdsModels = [];

    /// <summary>Elements added to an entity by extensions: entity → element → symbol (all upper-case).</summary>
    private readonly Dictionary<string, Dictionary<string, string>> _cdsExtensionElements = new(StringComparer.Ordinal);

    /// <summary>Fields of the dictionary tables in the sources: table → field → symbol.</summary>
    private readonly Dictionary<string, Dictionary<string, string>> _tableFields = new(StringComparer.Ordinal);

    private Registry? _registry;

    private static bool IsCdsSource(string path) => CdsSourceExtensions.Any(e => path.EndsWith(e, StringComparison.OrdinalIgnoreCase));

    // ------------------------------------------------------------------ symbols
    /// <summary>The symbol of an entity, table or view by name: in the sources, else external.</summary>
    private string EntitySymbol(string name)
    {
        var upper = AbapSymbols.Upper(name);
        if (_cdsEntities.ContainsKey(upper))
        {
            return _symbols.Global(AbapSymbols.Type(upper));
        }

        if (_ddicByName.TryGetValue(upper, out var ddic))
        {
            return ddic;
        }

        var external = _symbols.External(AbapSymbols.Type(upper));
        EnsureExternal(external, Kind.Struct);
        return external;
    }

    /// <summary>The entity is defined in the sources (a DDLS, a table or another dictionary object).</summary>
    private bool IsProjectEntity(string name)
    {
        var upper = AbapSymbols.Upper(name);
        return _cdsEntities.ContainsKey(upper) || _ddicByName.ContainsKey(upper);
    }

    /// <summary>
    /// The symbol of an element, association or parameter of an entity, or of a table field. Null when the entity is in
    /// the sources and has no such member; a member of an entity outside the sources is external.
    /// </summary>
    private string? MemberSymbol(string? entity, string member)
    {
        if (entity == null || member.Length == 0)
        {
            return null;
        }

        var upper = AbapSymbols.Upper(entity);
        var m = AbapSymbols.Upper(member);
        if (_cdsEntities.TryGetValue(upper, out var model))
        {
            if (model.FindElement(member) != null || model.FindAssociation(member) != null)
            {
                return AbapSymbols.Child(_symbols.Global(AbapSymbols.Type(upper)), AbapSymbols.Term(m));
            }

            return _cdsExtensionElements.TryGetValue(upper, out var extra) && extra.TryGetValue(m, out var ext) ? ext : null;
        }

        if (_tableFields.TryGetValue(upper, out var fields))
        {
            return fields.GetValueOrDefault(m);
        }

        if (_cdsExtensionElements.TryGetValue(upper, out var added) && added.TryGetValue(m, out var addedSymbol))
        {
            return addedSymbol;
        }

        if (_ddicByName.ContainsKey(upper))
        {
            return null;
        }

        var external = AbapSymbols.Child(_symbols.External(AbapSymbols.Type(upper)), AbapSymbols.Term(m));
        EnsureExternal(external, Kind.Field);
        return external;
    }

    private readonly Dictionary<(string Entity, string Association), string?> _associationTargets = [];

    /// <summary>
    /// The target entity of an association of an entity in the sources, also of one exposed from a source or the base of a
    /// projection. Cached: views selecting from views would otherwise be walked once per path that reaches them.
    /// </summary>
    private string? AssociationTarget(string? entity, string association)
    {
        if (entity == null)
        {
            return null;
        }

        var key = (AbapSymbols.Upper(entity), AbapSymbols.Upper(association));
        if (_associationTargets.TryGetValue(key, out var cached))
        {
            return cached;
        }

        // in progress: an entity reached again on the way (cyclic sources) has no target this way
        _associationTargets[key] = null;
        string? target = null;
        if (_cdsEntities.TryGetValue(key.Item1, out var model))
        {
            var element = model.FindElement(association);
            if (element?.RedirectedTo != null)
            {
                target = CdsNodes.CompactName(element.RedirectedTo);
            }
            else if (model.FindAssociation(association) is { } a)
            {
                target = a.Target;
            }
            else
            {
                foreach (var source in model.Sources)
                {
                    if (AssociationTarget(source.Name, association) is { } t)
                    {
                        target = t;
                        break;
                    }
                }
            }
        }

        _associationTargets[key] = target;
        return target;
    }

    // ------------------------------------------------------------------ declarations
    private void DeclareCds(Registry reg, List<IObject> objects)
    {
        _registry = reg;
        foreach (var table in objects.OfType<Table>())
        {
            DeclareTableFields(table);
        }

        foreach (var o in objects)
        {
            switch (o)
            {
                case DataDefinition ddls when ddls.FindSourceFile() is { } file && _files.TryGetValue(file.GetFilename(), out var f):
                    var model = CdsModelReader.Read(o.GetName(), ddls.GetTree());
                    if (model == null)
                    {
                        // still known by name, eg. for SELECT FROM in ABAP
                        _log($"scip-abap: the CDS source of DDLS {o.GetName()} does not parse, only its name is indexed");
                        DeclareUnparsedObject(o, f, "DDLS");
                        continue;
                    }

                    model.Description = ddls.GetDescription();
                    _cdsModels.Add((model, f, o));
                    if (!model.IsExtension)
                    {
                        _cdsEntities.TryAdd(AbapSymbols.Upper(model.Name), model);
                        _cdsEntities.TryAdd(AbapSymbols.Upper(o.GetName()), model);
                        var symbol = _symbols.Global(AbapSymbols.Type(model.Name));
                        _ddicByName[AbapSymbols.Upper(o.GetName())] = symbol;
                        _ddicByName[AbapSymbols.Upper(model.Name)] = symbol;
                        if (ddls.GetSQLViewName() is { } sqlView)
                        {
                            _ddicByName[AbapSymbols.Upper(sqlView)] = symbol;
                        }
                    }
                    else if (o.GetXMLFile() is { } xml && _files.TryGetValue(xml.GetFilename(), out var xf))
                    {
                        // an extension is its own object, its source names the extended entity
                        var symbol = _symbols.Global(AbapSymbols.Type(o.GetName()));
                        Info(symbol, o.GetName(), Kind.Extension, xf, ddls.GetDescription(), $"DDLS {AbapSymbols.Upper(o.GetName())}", CdsFence);
                        if (xf.Find(o.GetName()) is { } range)
                        {
                            DefineHere(xf, range, symbol);
                        }
                    }

                    break;
                case CDSMetadataExtension ddlx when ddlx.FindSourceFile() is { } file && _files.TryGetValue(file.GetFilename(), out var f):
                    if (CdsModelReader.Read(o.GetName(), ddlx.GetTree()) is { } annotate)
                    {
                        _cdsModels.Add((annotate, f, o));
                    }
                    else
                    {
                        _log($"scip-abap: the source of DDLX {o.GetName()} does not parse");
                    }

                    break;
            }
        }

        // after all entities are known: associations are resolved against their targets
        foreach (var (model, file, o) in _cdsModels)
        {
            if (o is DataDefinition ddls)
            {
                DeclareEntity(model, file, ddls);
            }
        }

        DeclareBehaviors(objects);
        DeclareServices(objects);
    }

    /// <summary>A DDLS whose source does not parse: the entity is declared at its XML file, as other dictionary objects.</summary>
    private void DeclareUnparsedObject(IObject o, FileState source, string type)
    {
        var symbol = _symbols.Global(AbapSymbols.Type(o.GetName()));
        _ddicByName[AbapSymbols.Upper(o.GetName())] = symbol;
        if (o is DataDefinition ddls && ddls.GetSQLViewName() is { } sqlView)
        {
            _ddicByName[AbapSymbols.Upper(sqlView)] = symbol;
        }

        var file = o.GetXMLFile() is { } xml && _files.TryGetValue(xml.GetFilename(), out var xf) ? xf : source;
        Info(symbol, o.GetName(), Kind.Struct, file, o.GetDescription(), $"{type} {AbapSymbols.Upper(o.GetName())}", CdsFence);
        if (file.Find(o.GetName()) is { } range)
        {
            DefineHere(file, range, symbol);
        }
    }

    private void DeclareTableFields(Table table)
    {
        if (table.GetXMLFile() is not { } xml || !_files.TryGetValue(xml.GetFilename(), out var f))
        {
            return;
        }

        var tableName = AbapSymbols.Upper(table.GetName());
        var tableSymbol = _symbols.Global(AbapSymbols.Type(tableName));
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        _tableFields[tableName] = fields;
        foreach (var (row, col, name, rollname, datatype, length, decimals, key, text) in f.TableFields())
        {
            var upper = AbapSymbols.Upper(name);
            if (upper.StartsWith('.') || fields.ContainsKey(upper))
            {
                continue;
            }

            var symbol = AbapSymbols.Child(tableSymbol, AbapSymbols.Term(upper));
            fields[upper] = symbol;
            // a built-in type carries its length (char(80), curr(15,2)); a data element says it itself. A key field says so: it is the table's schema.
            var type = rollname ?? (datatype is null ? null : datatype + (length is { } l ? "(" + l + (decimals is { } d ? "," + d : "") + ")" : ""));
            Info(symbol, name, Kind.Field, f, text, $"{tableName}-{upper}" + (type != null ? " TYPE " + type.ToLowerInvariant() : "") + (key ? " KEY" : ""));
            DefineHere(f, [row, col, col + name.Length], symbol);
        }
    }

    private void DeclareEntity(CdsEntityModel model, FileState f, DataDefinition ddls)
    {
        if (model.IsExtension)
        {
            // elements added to the extended entity, in the package of the sources
            var target = AbapSymbols.Upper(model.Name);
            var targetSymbol = _symbols.Global(AbapSymbols.Type(target));
            if (!_cdsExtensionElements.TryGetValue(target, out var added))
            {
                _cdsExtensionElements[target] = added = new Dictionary<string, string>(StringComparer.Ordinal);
            }

            foreach (var e in model.Elements)
            {
                var symbol = AbapSymbols.Child(targetSymbol, AbapSymbols.Term(e.Name));
                if (added.TryAdd(AbapSymbols.Upper(e.Name), symbol))
                {
                    Info(symbol, e.Name, e.IsAssociation ? Kind.Property : Kind.Field, f, Label(e.Annotations), e.Text, CdsFence);
                    DefineHere(f, Range(e.NameNode), symbol);
                }
            }

            foreach (var a in model.Associations.Where(a => model.FindElement(a.Name) == null))
            {
                var symbol = AbapSymbols.Child(targetSymbol, AbapSymbols.Term(a.Name));
                if (added.TryAdd(AbapSymbols.Upper(a.Name), symbol))
                {
                    Info(symbol, a.Name, Kind.Property, f, null, Shorten(a.Node.ConcatTokens()), CdsFence);
                    DefineHere(f, Range(a.NameNode), symbol);
                }
            }

            return;
        }

        var entity = _symbols.Global(AbapSymbols.Type(model.Name));
        var doc = new List<string>();
        if (ddls.GetSQLViewName() is { } sqlView)
        {
            doc.Add($"SQL view `{sqlView}`");
        }

        Info(entity, model.Name, Kind.Struct, f, string.Join("\n\n", new[] { model.Description }.Concat(doc).Where(s => !string.IsNullOrEmpty(s))),
            (model.Keyword + " " + model.Name).Trim(), CdsFence);
        DefineHere(f, Range(model.NameNode), entity, Span(model.Tree.GetFirstToken(), model.Tree.GetLastToken()));

        foreach (var p in model.Parameters)
        {
            var symbol = AbapSymbols.Child(entity, AbapSymbols.Parameter(p.Name));
            Info(symbol, p.Name, Kind.Parameter, f, null, $"{p.Name} : {p.Type}", CdsFence);
            DefineHere(f, Range(p.NameNode), symbol);
        }

        foreach (var a in model.Associations)
        {
            var symbol = AbapSymbols.Child(entity, AbapSymbols.Term(a.Name));
            Info(symbol, a.Name, Kind.Property, f, null, Shorten(a.Node.ConcatTokens()), CdsFence);
            DefineHere(f, Range(a.NameNode), symbol);
        }

        var type = SafeParseType(ddls);
        foreach (var e in model.Elements)
        {
            if (!e.IsAssociation && model.FindAssociation(e.Name) is { } exposed
                && e.Path != null && e.Path.FindDirectExpressions<CDSName>().Count == 1 && e.Alias == null)
            {
                // "_Agency" in the element list of the view that defines the association: exposes it, a reference
                continue;
            }

            var symbol = AbapSymbols.Child(entity, AbapSymbols.Term(e.Name));
            var isAssociation = e.IsAssociation || e.RedirectedTo != null || (e.Path != null && e.Name.StartsWith('_') && AssociationTarget(model.Name, e.Name) != null);
            e.IsAssociation = isAssociation;
            var parts = new List<string>();
            if (Label(e.Annotations) is { } label)
            {
                parts.Add(label);
            }

            if (!isAssociation && ElementType(type, e.Name) is { } t)
            {
                parts.Add(t);
            }

            Info(symbol, e.Name, isAssociation ? Kind.Property : Kind.Field, f, string.Join("\n\n", parts), e.Text, CdsFence);
            DefineHere(f, Range(e.NameNode), symbol);
        }
    }

    private AbstractTypeOrNull SafeParseType(DataDefinition ddls)
    {
        try
        {
            return new AbstractTypeOrNull(_registry == null ? null : ddls.ParseType(_registry));
        }
#pragma warning disable CA1031 // a type that cannot be determined only loses the hover text
        catch (Exception)
#pragma warning restore CA1031
        {
            return new AbstractTypeOrNull(null);
        }
    }

    /// <summary>The type of an element for hover, eg. <c>Type: `/dmo/travel_id` (n LENGTH 8)</c>.</summary>
    private static string? ElementType(AbstractTypeOrNull type, string element)
    {
        if (type.Type is not Types.Basic.StructureType structure || structure.GetComponentByName(element) is not { } t
            || t is Types.Basic.VoidType or Types.Basic.UnknownType)
        {
            return null;
        }

        var abap = t.ToABAP();
        var name = t.GetQualifiedName();
        return name != null && !string.Equals(name, abap, StringComparison.OrdinalIgnoreCase)
            ? $"Type: `{name.ToLowerInvariant()}` ({abap})"
            : $"Type: {abap}";
    }

    private readonly record struct AbstractTypeOrNull(Types.Basic.AbstractType? Type);

    /// <summary>The value of an <c>@EndUserText.label</c> annotation.</summary>
    private static string? Label(IEnumerable<ExpressionNode> annotations)
    {
        foreach (var a in annotations)
        {
            var tokens = a.GetTokens();
            var colon = tokens.FindIndex(t => t.GetStr() == ":");
            if (colon > 0 && string.Concat(tokens.Take(colon).Select(t => t.GetStr())).Equals("@EndUserText.label", StringComparison.OrdinalIgnoreCase)
                && colon + 1 < tokens.Count && CdsTokens.IsString(tokens[colon + 1]))
            {
                return tokens[colon + 1].GetStr()[1..^1].Replace("''", "'", StringComparison.Ordinal);
            }
        }

        return null;
    }

    private static string Shorten(string text) => text.Length > 300 ? text[..300] + " …" : text;

    /// <summary>The range of a node: from its first to its last token, on the first token's row if it spans rows.</summary>
    private static int[] Range(ExpressionNode node) => Range(node.GetFirstToken(), node.GetLastToken());

    private static int[] Range(AbstractToken first, AbstractToken last)
    {
        var s = first.GetStart();
        var e = last.GetEnd();
        return s.GetRow() == e.GetRow()
            ? [s.GetRow() - 1, s.GetCol() - 1, e.GetCol() - 1]
            : FileState.RangeOf(first);
    }

    /// <summary>The range of the text inside a quoted token, <c>'Name'</c>.</summary>
    private static int[] InnerRange(AbstractToken token) =>
        [token.GetRow() - 1, token.GetCol(), token.GetCol() + token.GetStr().Length - 2];

    /// <summary>A definition where the symbol was declared, else (eg. the same name declared twice) a reference.</summary>
    private void DefineHere(FileState f, int[] range, string symbol, int[]? enclosing = null)
    {
        var here = _symbolStates.TryGetValue(symbol, out var state) && state.File == f.Path;
        f.Add(range, symbol, here ? SymbolRole.Definition : SymbolRole.UnspecifiedSymbolRole);
        if (here && enclosing != null)
        {
            f.SetEnclosing(range, symbol, enclosing);
        }
    }

    /// <summary>The range from the start of <paramref name="first"/> to the end of <paramref name="last"/>, across rows.</summary>
    private static int[] Span(AbstractToken first, AbstractToken last)
    {
        var s = first.GetStart();
        var e = last.GetEnd();
        return [s.GetRow() - 1, s.GetCol() - 1, e.GetRow() - 1, e.GetCol() - 1];
    }

    // ------------------------------------------------------------------ references
    private void ReferenceCds()
    {
        foreach (var (model, f, _) in _cdsModels)
        {
            ReferenceEntity(model, f);
        }

        ReferenceBehaviors();
        ReferenceServices();
        ReferenceAccessControls();
    }

    private void ReferenceEntity(CdsEntityModel model, FileState f)
    {
        var own = model.IsExtension ? null : _symbols.Global(AbapSymbols.Type(model.Name));
        if (model.IsExtension)
        {
            f.Add(Range(model.NameNode), EntitySymbol(model.Name), SymbolRole.UnspecifiedSymbolRole);
        }

        foreach (var p in model.Parameters)
        {
            TypeReference(f, p.Type, FindTypeNode(model, p));
        }

        foreach (var s in model.Sources)
        {
            f.Add(Range(s.NameNode), EntitySymbol(s.Name), SymbolRole.UnspecifiedSymbolRole);
        }

        foreach (var a in model.Associations)
        {
            f.Add(Range(a.TargetNode), EntitySymbol(a.Target), SymbolRole.UnspecifiedSymbolRole);
        }

        if (model.HierarchyAssociation is { } ha && model.Sources.Count > 0 && MemberSymbol(model.Sources[0].Name, CdsNodes.CompactName(ha)) is { } has)
        {
            f.Add(Range(ha), has, SymbolRole.UnspecifiedSymbolRole);
        }

        if (model.ImplementedBy is var (cls, meth))
        {
            var clsSymbol = ResolveOo(CdsNodes.CompactName(cls), f.Path);
            EnsureExternal(clsSymbol, Kind.Class);
            f.Add(Range(cls), clsSymbol, SymbolRole.UnspecifiedSymbolRole);
            var methodSymbol = AbapSymbols.Child(clsSymbol, AbapSymbols.Method(CdsNodes.CompactName(meth)));
            EnsureExternal(methodSymbol, Kind.Method);
            f.Add(Range(meth), methodSymbol, SymbolRole.UnspecifiedSymbolRole);
        }

        foreach (var e in model.Elements)
        {
            string? resolved = null;
            if (e.Path != null)
            {
                resolved = ResolvePath(model, e.Path, f);
                ScanNames(model, e.Path, f, skipSelf: true);
            }

            if (e.Node is ExpressionNode en && en.Get() is CDSElement && e.Path == null)
            {
                ScanNames(model, en, f, skipSelf: false);
            }

            if (e.RedirectedTo != null)
            {
                f.Add(Range(e.RedirectedTo), EntitySymbol(CdsNodes.CompactName(e.RedirectedTo)), SymbolRole.UnspecifiedSymbolRole);
            }

            if (e.Type != null)
            {
                TypeReference(f, CdsNodes.CompactName(e.Type), e.Type);
            }

            if (e.Node is ExpressionNode assoc && assoc.Get() is CDSAssociation or CDSComposition)
            {
                // typed association of an abstract or custom entity, its target is referenced with the associations
                continue;
            }

            var mine = model.IsExtension
                ? _cdsExtensionElements.GetValueOrDefault(AbapSymbols.Upper(model.Name))?.GetValueOrDefault(AbapSymbols.Upper(e.Name))
                : own == null ? null : AbapSymbols.Child(own, AbapSymbols.Term(e.Name));
            if (mine != null && resolved != null && resolved != mine && _symbolStates.TryGetValue(mine, out var state)
                && !state.Info.Relationships.Any(r => r.Symbol == resolved))
            {
                // the element passes on the element it selects: "find references" of one includes the other
                state.Info.Relationships.Add(new Relationship { Symbol = resolved, IsReference = true });
            }
        }

        foreach (var c in model.Conditions)
        {
            ScanNames(model, c, f, skipSelf: false);
        }

        foreach (var annotation in model.Tree.FindAllExpressionsRecursive<CDSAnnotation>())
        {
            AnnotationReferences(model, annotation, f);
        }
    }

    private static ExpressionNode? FindTypeNode(CdsEntityModel model, CdsParameterModel p)
    {
        var with = model.Tree.FindDirectExpression<CDSWithParameters>();
        if (with == null)
        {
            return null;
        }

        var children = with.GetChildren();
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] == p.NameNode)
            {
                for (var j = i + 1; j < children.Count; j++)
                {
                    if (children[j] is ExpressionNode t && t.Get() is CDSType)
                    {
                        return t;
                    }
                }
            }
        }

        return null;
    }

    /// <summary>A type that is not built in (<c>abap.char(10)</c>) is a data element.</summary>
    private void TypeReference(FileState f, string type, ExpressionNode? node)
    {
        if (node == null || type.StartsWith("abap.", StringComparison.OrdinalIgnoreCase) || !IsName(type))
        {
            return;
        }

        var upper = AbapSymbols.Upper(type);
        string symbol;
        if (_ddicByName.TryGetValue(upper, out var ddic))
        {
            symbol = ddic;
        }
        else
        {
            symbol = _symbols.External(AbapSymbols.Type(upper));
            EnsureExternal(symbol, Kind.TypeAlias);
        }

        f.Add(Range(node), symbol, SymbolRole.UnspecifiedSymbolRole);
    }

    /// <summary>Resolves the names in every path (<c>CDSPrefixedName</c>) below <paramref name="node"/>; path filters are not entered.</summary>
    private void ScanNames(CdsEntityModel model, ExpressionNode node, FileState f, bool skipSelf)
    {
        var stack = new Stack<INode>();
        if (skipSelf)
        {
            // the path itself is resolved by the caller, only its parameters and filters are scanned
            foreach (var c in node.GetChildren().Skip(1))
            {
                stack.Push(c);
            }
        }
        else
        {
            stack.Push(node);
        }

        var visited = 0;
        while (stack.Count > 0 && visited++ < 100_000)
        {
            var n = stack.Pop();
            if (n is not ExpressionNode e)
            {
                continue;
            }

            if (e.Get() is CDSPrefixedName)
            {
                ResolvePath(model, e, f);
                continue;
            }

            if (e.Get() is CDSAnnotation)
            {
                continue;
            }

            foreach (var c in e.GetChildren())
            {
                stack.Push(c);
            }
        }
    }

    /// <summary>
    /// Adds references for the segments of a path, <c>_Agency.Name</c>, <c>Travel.travel_id</c>, <c>$projection.x</c> or a plain
    /// element name, and returns the symbol of its last segment.
    /// </summary>
    private string? ResolvePath(CdsEntityModel model, ExpressionNode path, FileState f)
    {
        var segments = path.FindDirectExpressions<CDSName>();
        if (segments.Count == 0)
        {
            return null;
        }

        var ownName = model.Name;
        var first = CdsNodes.CompactName(segments[0]);
        var upper = AbapSymbols.Upper(first);
        string? entity;
        var index = 0;
        switch (upper)
        {
            case "$PROJECTION":
                entity = ownName;
                index = 1;
                break;
            case "$PARAMETERS":
                if (segments.Count > 1 && !model.IsExtension)
                {
                    return ParameterReference(model, segments[1], f);
                }

                return null;
            case "$SESSION":
                return null;
            default:
                if (first.StartsWith(':'))
                {
                    return model.IsExtension ? null : ParameterReference(model, segments[0], f, first[1..]);
                }

                var source = segments.Count > 1
                    ? model.Sources.FirstOrDefault(s => string.Equals(s.Alias, first, StringComparison.OrdinalIgnoreCase))
                      ?? model.Sources.FirstOrDefault(s => string.Equals(s.Name, first, StringComparison.OrdinalIgnoreCase))
                    : null;
                if (source != null)
                {
                    if (source.Alias == null || string.Equals(source.Name, first, StringComparison.OrdinalIgnoreCase))
                    {
                        f.Add(Range(segments[0]), EntitySymbol(source.Name), SymbolRole.UnspecifiedSymbolRole);
                    }

                    entity = source.Name;
                    index = 1;
                }
                else if (model.Tree.Get() is CDSAnnotate)
                {
                    entity = ownName;
                }
                else if (!model.IsExtension && model.FindAssociation(first) is { } a)
                {
                    f.Add(Range(segments[0]), AbapSymbols.Child(_symbols.Global(AbapSymbols.Type(ownName)), AbapSymbols.Term(a.Name)), SymbolRole.UnspecifiedSymbolRole);
                    entity = a.Target;
                    index = 1;
                }
                else if (model.ProjectionBase != null)
                {
                    entity = model.ProjectionBase.Name;
                }
                else
                {
                    entity = SourceWithMember(model, first);
                }

                break;
        }

        string? last = null;
        for (var i = index; i < segments.Count && entity != null; i++)
        {
            var name = CdsNodes.CompactName(segments[i]);
            var symbol = MemberSymbol(entity, name);
            if (symbol == null)
            {
                return null;
            }

            f.Add(Range(segments[i]), symbol, SymbolRole.UnspecifiedSymbolRole);
            last = symbol;
            entity = i + 1 < segments.Count ? AssociationTarget(entity, name) : null;
        }

        return last;
    }

    private string? ParameterReference(CdsEntityModel model, ExpressionNode node, FileState f, string? name = null)
    {
        name ??= CdsNodes.CompactName(node);
        var p = model.Parameters.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if (p == null)
        {
            return null;
        }

        var symbol = AbapSymbols.Child(_symbols.Global(AbapSymbols.Type(model.Name)), AbapSymbols.Parameter(p.Name));
        f.Add(Range(node), symbol, SymbolRole.UnspecifiedSymbolRole);
        return symbol;
    }

    /// <summary>The source an unprefixed name is selected from: the first known to have it, else the only source.</summary>
    private string? SourceWithMember(CdsEntityModel model, string member)
    {
        var sources = model.Sources.Where(s => s.Node != null || s == model.ProjectionBase || model.Tree.Get() is CDSDefineHierarchy).ToList();
        foreach (var s in sources)
        {
            if (IsProjectEntity(s.Name) && MemberSymbol(s.Name, member) != null)
            {
                return s.Name;
            }
        }

        return sources.Count == 1 && !IsProjectEntity(sources[0].Name) ? sources[0].Name : null;
    }

    // ------------------------------------------------------------------ annotations
    /// <summary>Annotation keys whose string values name an element (or association) of the annotated entity.</summary>
    private static readonly string[] ElementValuedKeys =
    [
        "ELEMENT", "CURRENCYCODE", "UNITOFMEASURE", "SEMANTICKEY", "REPRESENTATIVEKEY", "ASSOCIATION", "MIMETYPE", "FILENAME",
        "HIERARCHY", "PARENT", "VALUE", "TARGETELEMENT", "QUALIFIER",
    ];

    /// <summary>
    /// Best effort: string values of annotations that name an element of the entity (<c>@Semantics.amount.currencyCode:
    /// 'CurrencyCode'</c>, <c>@ObjectModel.text.element: ['Name']</c>), or an entity and one of its elements
    /// (<c>@Consumption.valueHelpDefinition: [{ entity: { name: 'X', element: 'Y' } }]</c>).
    /// </summary>
    private void AnnotationReferences(CdsEntityModel model, ExpressionNode annotation, FileState f)
    {
        var tokens = annotation.GetTokens();
        var colon = tokens.FindIndex(t => t.GetStr() == ":");
        if (colon <= 0)
        {
            return;
        }

        var name = string.Concat(tokens.Take(colon).Select(t => t.GetStr())).TrimStart('@').TrimStart('<').ToUpperInvariant();
        var path = new List<string>(name.Split('.'));
        var i = colon + 1;
        WalkAnnotationValue(model, tokens, ref i, path, f, 0);
    }

    private void WalkAnnotationValue(CdsEntityModel model, List<AbstractToken> tokens, ref int i, List<string> path, FileState f, int depth)
    {
        if (i >= tokens.Count || depth > 32)
        {
            return;
        }

        var t = tokens[i];
        switch (t.GetStr())
        {
            case "[":
                i++;
                while (i < tokens.Count && tokens[i].GetStr() != "]")
                {
                    var before = i;
                    WalkAnnotationValue(model, tokens, ref i, path, f, depth + 1);
                    if (i < tokens.Count && tokens[i].GetStr() == ",")
                    {
                        i++;
                    }

                    if (i == before)
                    {
                        i++;
                    }
                }

                i++;
                return;
            case "{":
                i++;
                var values = new Dictionary<string, AbstractToken>(StringComparer.Ordinal);
                while (i < tokens.Count && tokens[i].GetStr() != "}")
                {
                    var key = new List<string>();
                    while (i < tokens.Count && tokens[i].GetStr() is not (":" or "," or "}"))
                    {
                        if (tokens[i].GetStr() != ".")
                        {
                            key.Add(tokens[i].GetStr().ToUpperInvariant());
                        }

                        i++;
                    }

                    if (i < tokens.Count && tokens[i].GetStr() == ":")
                    {
                        i++;
                        var inner = new List<string>(path);
                        inner.AddRange(key);
                        if (i < tokens.Count && CdsTokens.IsString(tokens[i]) && key.Count > 0)
                        {
                            values[key[^1]] = tokens[i];
                        }

                        var before = i;
                        WalkAnnotationValue(model, tokens, ref i, inner, f, depth + 1);
                        if (i == before)
                        {
                            i++;
                        }
                    }

                    if (i < tokens.Count && tokens[i].GetStr() == ",")
                    {
                        i++;
                    }
                }

                i++;
                // { name: 'Entity', element: 'Element' } below an "entity" key
                if (path.Count > 0 && path[^1] == "ENTITY" && values.TryGetValue("NAME", out var entityToken))
                {
                    var entityName = entityToken.GetStr()[1..^1];
                    if (IsName(entityName))
                    {
                        f.Add(InnerRange(entityToken), EntitySymbol(entityName), SymbolRole.UnspecifiedSymbolRole);
                        if (values.TryGetValue("ELEMENT", out var elementToken) && MemberSymbol(entityName, elementToken.GetStr()[1..^1]) is { } es)
                        {
                            f.Add(InnerRange(elementToken), es, SymbolRole.UnspecifiedSymbolRole);
                        }
                    }
                }

                return;
            default:
                if (CdsTokens.IsString(t))
                {
                    StringAnnotationValue(model, path, t, f);
                }

                i++;
                return;
        }
    }

    private void StringAnnotationValue(CdsEntityModel model, List<string> path, AbstractToken token, FileState f)
    {
        var value = token.GetStr()[1..^1];
        if (!IsName(value) || path.Count == 0)
        {
            return;
        }

        var last = path[^1];
        if (path.Count >= 2 && path[^2] == "ENTITY")
        {
            // handled with the enclosing object
            return;
        }

        if (last == "NAME" && path.Count >= 2 && path[^2] is "LEADINGENTITY" or "ENTITY")
        {
            f.Add(InnerRange(token), EntitySymbol(value), SymbolRole.UnspecifiedSymbolRole);
            return;
        }

        if (ElementValuedKeys.Contains(last) && MemberOf(model, value) is { } symbol)
        {
            f.Add(InnerRange(token), symbol, SymbolRole.UnspecifiedSymbolRole);
        }
    }

    /// <summary>An element or association of the entity (or of the entity an extension or annotation is for).</summary>
    private string? MemberOf(CdsEntityModel model, string name)
    {
        if (!model.IsExtension)
        {
            return model.FindElement(name) != null || model.FindAssociation(name) != null
                ? AbapSymbols.Child(_symbols.Global(AbapSymbols.Type(model.Name)), AbapSymbols.Term(name))
                : null;
        }

        return IsProjectEntity(model.Name) ? MemberSymbol(model.Name, name) : null;
    }

    // ------------------------------------------------------------------ files
    /// <summary>Upper-case: elements named like a CDS keyword are rare, but <c>key</c> fields are spelled in any case.</summary>
    private static readonly Regex FieldNameRegex = new(@"<FIELDNAME>([^<]+)</FIELDNAME>", RegexOptions.CultureInvariant);
    private static readonly Regex ValueRegex = new(@"<(KEYFLAG|LENG|DECIMALS|DDTEXT)>([^<]*)</\1>", RegexOptions.CultureInvariant);

    private static readonly Regex RollnameRegex = new(@"<(ROLLNAME|DATATYPE)>([^<]+)</\1>", RegexOptions.CultureInvariant);

    private sealed partial class FileState
    {
        /// <summary>The fields of a table's XML (<c>DD03P</c> entries): position of the name, its data element or type.</summary>
        public IEnumerable<(int Row, int Col, string Name, string? Rollname, string? Datatype, string? Length, string? Decimals, bool Key, string? Text)> TableFields()
        {
            for (var i = 0; i < Rows.Length; i++)
            {
                var m = FieldNameRegex.Match(Rows[i]);
                if (!m.Success)
                {
                    continue;
                }

                string? rollname = null;
                string? datatype = null;
                string? length   = null;
                string? decimals = null;
                string? text     = null;
                var key = false;
                for (var j = i + 1; j < Rows.Length && j < i + 40 && !Rows[j].Contains("</DD03P>", StringComparison.Ordinal); j++)
                {
                    var v = ValueRegex.Match(Rows[j]);
                    if (v.Success)
                    {
                        switch (v.Groups[1].Value)
                        {
                            case "KEYFLAG": key = v.Groups[2].Value == "X"; break;
                            case "LENG": length ??= Number(v.Groups[2].Value); break;
                            case "DECIMALS": decimals ??= Number(v.Groups[2].Value); break;
                            case "DDTEXT": text ??= v.Groups[2].Value; break;
                        }
                    }

                    var r = RollnameRegex.Match(Rows[j]);
                    if (r.Success && r.Groups[1].Value == "ROLLNAME")
                    {
                        rollname ??= r.Groups[2].Value;
                    }
                    else if (r.Success)
                    {
                        datatype ??= r.Groups[2].Value;
                    }
                }

                yield return (i, m.Groups[1].Index, m.Groups[1].Value, rollname, datatype, length, decimals, key, text);
            }

            static string? Number(string value) => int.TryParse(value, out var n) && n > 0 ? n.ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
        }

        /// <summary>Every range of <paramref name="name"/> as an XML element value, <c>&gt;NAME&lt;</c>.</summary>
        public IEnumerable<int[]> FindAll(string name)
        {
            var needle = ">" + name + "<";
            for (var i = 0; i < Rows.Length; i++)
            {
                var col = Rows[i].IndexOf(needle, StringComparison.OrdinalIgnoreCase);
                if (col >= 0)
                {
                    yield return [i, col + 1, col + 1 + name.Length];
                }
            }
        }
    }
}
