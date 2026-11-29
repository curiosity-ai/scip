using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Cds.Expressions;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;

namespace ScipSharp.Indexer.Abap.Rap;

/// <summary>What a CDS definition declares and where, read from the tree of the ported abaplint CDS parser.</summary>
internal sealed class CdsEntityModel
{
    public required string ObjectName { get; init; }

    /// <summary>The entity as written, eg. <c>/DMO/I_Travel_M</c>; for an extension or annotation the extended entity.</summary>
    public required string Name { get; init; }

    public required ExpressionNode NameNode { get; init; }

    public required ExpressionNode Tree { get; init; }

    /// <summary>The leading keywords, eg. <c>define root view entity</c>.</summary>
    public required string Keyword { get; init; }

    /// <summary><c>extend view</c>, <c>extend custom entity</c> or <c>annotate entity</c>: the elements belong to <see cref="Name"/>.</summary>
    public bool IsExtension { get; init; }

    public string? Description { get; set; }

    public List<ExpressionNode> Annotations { get; } = [];

    public List<CdsParameterModel> Parameters { get; } = [];

    public List<CdsSourceModel> Sources { get; } = [];

    /// <summary>The entity a projection is defined on (<c>as projection on X</c>).</summary>
    public CdsSourceModel? ProjectionBase { get; set; }

    public List<CdsAssociationModel> Associations { get; } = [];

    public List<CdsElementModel> Elements { get; } = [];

    /// <summary>Nodes whose names are resolved against the sources, eg. WHERE, GROUP BY and ON conditions.</summary>
    public List<ExpressionNode> Conditions { get; } = [];

    /// <summary>A table function: <c>implemented by method ZCL_X=&gt;METH</c>.</summary>
    public (ExpressionNode Class, ExpressionNode Method)? ImplementedBy { get; set; }

    /// <summary>A hierarchy: <c>child to parent association _Parent</c> of the source.</summary>
    public ExpressionNode? HierarchyAssociation { get; set; }

    private Dictionary<string, CdsElementModel>? _elementIndex;
    private Dictionary<string, CdsAssociationModel>? _associationIndex;

    /// <summary>The first element of the name (names are case-insensitive); the model is complete when this is first called.</summary>
    public CdsElementModel? FindElement(string name)
    {
        if (_elementIndex == null)
        {
            _elementIndex = new Dictionary<string, CdsElementModel>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in Elements)
            {
                _elementIndex.TryAdd(e.Name, e);
            }
        }

        return _elementIndex.GetValueOrDefault(name);
    }

    public CdsAssociationModel? FindAssociation(string name)
    {
        if (_associationIndex == null)
        {
            _associationIndex = new Dictionary<string, CdsAssociationModel>(StringComparer.OrdinalIgnoreCase);
            foreach (var a in Associations)
            {
                _associationIndex.TryAdd(a.Name, a);
            }
        }

        return _associationIndex.GetValueOrDefault(name);
    }
}

internal sealed record CdsParameterModel(string Name, ExpressionNode NameNode, string Type, List<string> Annotations);

/// <summary>A data source: <c>from X as Alias</c>, a join partner, a projection base or a hierarchy source.</summary>
internal sealed record CdsSourceModel(string Name, ExpressionNode NameNode, string? Alias, ExpressionNode? Node);

/// <summary>An association or composition; <see cref="Name"/> is its alias (<c>_Booking</c>) or the target name.</summary>
internal sealed record CdsAssociationModel(
    string Name,
    ExpressionNode NameNode,
    string Target,
    ExpressionNode TargetNode,
    ExpressionNode Node,
    string Kind,
    bool Defined);

/// <summary>An element (field, association exposed in the element list, virtual or typed element).</summary>
internal sealed class CdsElementModel
{
    public required string Name { get; init; }

    /// <summary>The token(s) that name the element, its alias when aliased.</summary>
    public required ExpressionNode NameNode { get; init; }

    public required INode Node { get; init; }

    public bool Key { get; init; }

    public bool Virtual { get; init; }

    /// <summary>The selected path, <c>_Agency.Name</c> or <c>travel_id</c>, null for an expression or a typed element.</summary>
    public ExpressionNode? Path { get; init; }

    /// <summary>The alias, when the element is <c>path as Alias</c>.</summary>
    public ExpressionNode? Alias { get; init; }

    /// <summary><c>redirected to [composition child|parent] X</c>.</summary>
    public ExpressionNode? RedirectedTo { get; init; }

    /// <summary>The declared type of a typed element, <c>name : abap.char(10)</c> or a data element.</summary>
    public ExpressionNode? Type { get; init; }

    public List<ExpressionNode> Annotations { get; init; } = [];

    /// <summary>The element is an association (typed, in an abstract or custom entity, or exposed by name).</summary>
    public bool IsAssociation { get; set; }

    /// <summary>The source text without annotations, for hover.</summary>
    public string Text { get; init; } = "";
}

internal static class CdsModelReader
{
    public static CdsEntityModel? Read(string objectName, ExpressionNode? tree)
    {
        if (tree == null)
        {
            return null;
        }

        var definition = tree;
        var nameNode = definition.FindDirectExpression<CDSName>();
        if (nameNode == null)
        {
            return null;
        }

        var keyword = string.Join(' ', definition.GetChildren()
            .TakeWhile(c => c is not ExpressionNode e || e.Get() is CDSAnnotation)
            .OfType<TokenNode>()
            .Select(t => t.Get().GetStr()));
        var model = new CdsEntityModel
        {
            ObjectName = objectName,
            Name = CdsNodes.CompactName(nameNode),
            NameNode = nameNode,
            Tree = tree,
            Keyword = keyword,
            IsExtension = definition.Get() is CDSExtendView or CDSAnnotate,
        };
        model.Annotations.AddRange(definition.FindDirectExpressions<CDSAnnotation>());

        if (definition.FindDirectExpression<CDSWithParameters>() is { } withParameters)
        {
            foreach (var p in CdsNodes.ReadParameterDeclarations(withParameters))
            {
                model.Parameters.Add(new CdsParameterModel(p.Name, p.NameNode, p.Type, p.Annotations));
            }
        }

        switch (definition.Get())
        {
            case CDSDefineView:
            case CDSDefineTableEntity:
                ReadSelects(model, definition);
                ReadTypedFields(model, definition);
                break;
            case CDSDefineProjection:
                ReadProjection(model, definition);
                break;
            case CDSExtendView:
                ReadSelects(model, definition);
                ReadTypedFields(model, definition);
                break;
            case CDSAnnotate:
                foreach (var e in definition.FindDirectExpressions<CDSElement>())
                {
                    AddElement(model, e);
                }

                break;
            case CDSDefineHierarchy:
                ReadHierarchy(model, definition);
                break;
            case CDSDefineTableFunction:
                ReadTypedFields(model, definition);
                var names = definition.FindDirectExpressions<CDSName>();
                if (names.Count >= 3)
                {
                    model.ImplementedBy = (names[^2], names[^1]);
                }

                break;
            default:
                // abstract, custom, external entities
                ReadTypedFields(model, definition);
                break;
        }

        return model;
    }

    /// <summary>The selects of a view (also the branches of a union) with their sources, associations and elements.</summary>
    private static void ReadSelects(CdsEntityModel model, ExpressionNode definition)
    {
        var selects = definition.FindAllExpressionsRecursive<CDSSelect>();
        foreach (var source in definition.FindAllExpressionsRecursive<CDSSource>())
        {
            AddSource(model, source);
        }

        foreach (var node in definition.FindAllExpressionsMulti([typeof(CDSAssociation), typeof(CDSComposition)], recursive: true))
        {
            AddAssociation(model, node, null);
        }

        // the element list of the first select names the elements, as abaplint does; the other branches of a union
        // repeat them
        var elementParents = selects.Count > 0 ? [selects[0]] : new List<ExpressionNode> { definition };
        foreach (var parent in elementParents)
        {
            foreach (var e in parent.FindDirectExpressions<CDSElement>())
            {
                AddElement(model, e);
            }
        }

        if (selects.Count == 0)
        {
            foreach (var e in definition.FindDirectExpressions<CDSElement>())
            {
                AddElement(model, e);
            }
        }

        foreach (var select in selects.Skip(1))
        {
            foreach (var e in select.FindDirectExpressions<CDSElement>())
            {
                model.Conditions.Add(e);
            }
        }

        foreach (var node in definition.FindAllExpressionsMulti([typeof(CDSWhere), typeof(CDSGroupBy), typeof(CDSHaving), typeof(CDSJoin)], recursive: true))
        {
            model.Conditions.Add(node);
        }
    }

    private static void ReadProjection(CdsEntityModel model, ExpressionNode definition)
    {
        if (DataDefinition.ProjectionBase(definition) is { } on)
        {
            var alias = definition.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()?.ConcatTokens();
            model.ProjectionBase = new CdsSourceModel(CdsNodes.CompactName(on), on, alias, null);
            model.Sources.Add(model.ProjectionBase);
        }

        foreach (var node in definition.FindDirectExpressions<CDSAssociation>())
        {
            AddAssociation(model, node, null);
        }

        foreach (var e in definition.FindDirectExpressions<CDSElement>())
        {
            AddElement(model, e);
        }

        foreach (var w in definition.FindDirectExpressions<CDSWhere>())
        {
            model.Conditions.Add(w);
        }
    }

    private static void ReadHierarchy(CdsEntityModel model, ExpressionNode definition)
    {
        var children = definition.GetChildren();
        for (var i = 0; i + 1 < children.Count; i++)
        {
            if (children[i] is TokenNode t && children[i + 1] is ExpressionNode n && n.Get() is CDSName)
            {
                switch (t.Get().GetUpperStr())
                {
                    case "SOURCE":
                        model.Sources.Add(new CdsSourceModel(CdsNodes.CompactName(n), n, null, null));
                        break;
                    case "ASSOCIATION":
                        model.HierarchyAssociation = n;
                        break;
                }
            }
        }

        // the fields: "key Field as Alias", separated by commas
        ExpressionNode? path = null;
        ExpressionNode? alias = null;
        var key = false;
        var annotations = new List<ExpressionNode>();
        var inBody = false;
        void Flush(INode at)
        {
            if (path != null)
            {
                var nameNode = alias?.FindDirectExpression<CDSName>() ?? path.FindDirectExpressions<CDSName>().LastOrDefault();
                if (nameNode != null)
                {
                    model.Elements.Add(new CdsElementModel
                    {
                        Name = CdsNodes.CompactName(nameNode),
                        NameNode = nameNode,
                        Node = at,
                        Key = key,
                        Path = path,
                        Alias = alias,
                        Annotations = annotations,
                        Text = (key ? "key " : "") + path.ConcatTokens() + (alias != null ? " " + alias.ConcatTokens() : ""),
                    });
                }
            }

            path = null;
            alias = null;
            key = false;
            annotations = [];
        }

        foreach (var c in children)
        {
            if (c is TokenNode tn && tn.Get().GetStr() == "{")
            {
                inBody = true;
                continue;
            }

            if (!inBody)
            {
                continue;
            }

            switch (c)
            {
                case TokenNode tk when tk.Get().GetStr() is "," or "}":
                    Flush(path ?? (INode)tk);
                    break;
                case TokenNode tk when tk.Get().GetUpperStr() == "KEY":
                    key = true;
                    break;
                case ExpressionNode e when e.Get() is CDSAnnotation:
                    annotations.Add(e);
                    break;
                case ExpressionNode e when e.Get() is CDSPrefixedName:
                    path = e;
                    break;
                case ExpressionNode e when e.Get() is CDSAs:
                    alias = e;
                    break;
            }
        }
    }

    /// <summary>
    /// Fields written <c>[key] name : type;</c> and <c>name : association to X on ...;</c>, directly in the definition (abstract,
    /// custom, external entities, table functions, extensions of those) or wrapped in <c>CDSTableField</c>.
    /// </summary>
    private static void ReadTypedFields(CdsEntityModel model, ExpressionNode parent)
    {
        var children = parent.GetChildren();
        var annotations = new List<ExpressionNode>();
        var key = false;
        var bodyStarted = false;
        for (var i = 0; i < children.Count; i++)
        {
            var c = children[i];
            if (c is TokenNode open && open.Get().GetStr() is "{" or "RETURNS")
            {
                bodyStarted = true;
                annotations = [];
                continue;
            }

            if (c is ExpressionNode tf && tf.Get() is CDSTableField)
            {
                ReadTypedFields(model, tf);
                continue;
            }

            if (!bodyStarted && parent.Get() is not CDSTableField)
            {
                continue;
            }

            switch (c)
            {
                case ExpressionNode a when a.Get() is CDSAnnotation:
                    annotations.Add(a);
                    break;
                case TokenNode k when k.Get().GetUpperStr() == "KEY":
                    key = true;
                    break;
                case TokenNode semicolon when semicolon.Get().GetStr() == ";":
                    annotations = [];
                    key = false;
                    break;
                case ExpressionNode n when n.Get() is CDSName && i + 2 < children.Count
                                           && children[i + 1] is TokenNode colon && colon.Get().GetStr() == ":"
                                           && children[i + 2] is ExpressionNode target:
                    if (target.Get() is CDSAssociation or CDSComposition)
                    {
                        AddAssociation(model, target, n);
                        model.Elements.Add(new CdsElementModel
                        {
                            Name = CdsNodes.CompactName(n),
                            NameNode = n,
                            Node = target,
                            Annotations = annotations,
                            IsAssociation = true,
                            Text = n.ConcatTokens() + " : " + target.ConcatTokens(),
                        });
                    }
                    else if (target.Get() is CDSType)
                    {
                        model.Elements.Add(new CdsElementModel
                        {
                            Name = CdsNodes.CompactName(n),
                            NameNode = n,
                            Node = n,
                            Key = key,
                            Type = target,
                            Annotations = annotations,
                            Text = (key ? "key " : "") + n.ConcatTokens() + " : " + target.ConcatTokens(),
                        });
                    }

                    i += 2;
                    break;
            }
        }
    }

    private static void AddSource(CdsEntityModel model, ExpressionNode source)
    {
        var entity = CdsNodes.ReadSourceEntity(source);
        if (entity?.NameNode == null)
        {
            return;
        }

        var alias = source.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()
                    ?? source.FindDirectExpression<CDSName>();
        model.Sources.Add(new CdsSourceModel(entity.Name, entity.NameNode, alias == null ? null : CdsNodes.CompactName(alias), source));
    }

    private static void AddAssociation(CdsEntityModel model, ExpressionNode node, ExpressionNode? typedName)
    {
        var relation = node.FindDirectExpression<CDSRelation>();
        if (relation == null)
        {
            return;
        }

        var asNode = relation.FindDirectExpression<CDSAs>();
        var targetTokens = relation.GetChildren().TakeWhile(c => c is TokenNode).OfType<TokenNode>().ToList();
        if (targetTokens.Count == 0)
        {
            return;
        }

        var target = string.Concat(targetTokens.Select(t => t.Get().GetStr()));
        var targetNode = new ExpressionNode(relation.Get()).SetChildren(targetTokens);
        var aliasName = asNode?.FindDirectExpression<CDSName>();
        var nameNode = typedName ?? aliasName ?? targetNode;
        var kind = node.Get() is CDSComposition ? "composition"
            : node.FindDirectTokenByText("PARENT") != null ? "association to parent" : "association";
        model.Associations.Add(new CdsAssociationModel(CdsNodes.CompactName(nameNode), nameNode, target, targetNode, node, kind, Defined: true));
        foreach (var cond in node.FindDirectExpressions<CDSCondition>())
        {
            model.Conditions.Add(cond);
        }
    }

    private static void AddElement(CdsEntityModel model, ExpressionNode e)
    {
        var alias = e.FindDirectExpression<CDSAs>();
        var aliasName = alias?.FindDirectExpression<CDSName>();
        var path = e.FindDirectExpression<CDSPrefixedName>();
        var names = path?.FindDirectExpressions<CDSName>() ?? [];
        var tokens = e.GetAllTokens();
        var redirected = false;
        for (var i = 0; i + 1 < tokens.Count; i++)
        {
            if (tokens[i].GetUpperStr() == "REDIRECTED" && tokens[i + 1].GetUpperStr() == "TO")
            {
                redirected = true;
            }
        }

        ExpressionNode? redirectedTo = null;
        if (redirected)
        {
            // the CDSName after "TO": directly in the element, or in its CDSAs ("as _Alias : redirected to X")
            redirectedTo = e.FindExpressionAfterToken("TO")
                ?? e.FindExpressionAfterToken("PARENT") ?? e.FindExpressionAfterToken("CHILD")
                ?? alias?.FindExpressionAfterToken("TO") ?? alias?.FindExpressionAfterToken("PARENT") ?? alias?.FindExpressionAfterToken("CHILD");
        }

        ExpressionNode? nameNode = aliasName ?? (names.Count > 0 ? (redirected ? names[0] : names[^1]) : null);
        ExpressionNode? type = null;
        var isVirtual = e.FindDirectTokenByText("VIRTUAL") != null;
        if (nameNode == null && isVirtual)
        {
            nameNode = e.FindDirectExpression<CDSName>();
            type = e.FindDirectExpression<CDSType>();
        }

        if (nameNode == null)
        {
            // an expression without alias, or "$extension.*"; still resolve the names in it
            model.Conditions.Add(e);
            return;
        }

        var annotations = e.FindDirectExpressions<CDSAnnotation>();
        var text = string.Join(' ', e.GetChildren().Where(c => c.Get() is not CDSAnnotation).Select(c => c is ExpressionNode x ? x.ConcatTokens() : ((TokenNode)c).Get().GetStr()));
        model.Elements.Add(new CdsElementModel
        {
            Name = CdsNodes.CompactName(nameNode),
            NameNode = nameNode,
            Node = e,
            Key = e.FindDirectTokenByText("KEY") != null,
            Virtual = isVirtual,
            Path = path,
            Alias = aliasName,
            RedirectedTo = redirectedTo,
            Type = type,
            Annotations = annotations,
            Text = text.Length > 300 ? text[..300] + " …" : text,
        });
    }

    /// <summary>The first and the last token of a node, for its range.</summary>
    public static (AbstractToken First, AbstractToken Last) Span(INode node) => (node.GetFirstToken(), node.GetLastToken());
}
