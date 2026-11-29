using ScipSharp.Indexer.Ui5.Text;
using ScipSharp.Indexer.Ui5.Xml;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Ui5.OData;

/// <summary>
/// An OData metadata document (<c>$metadata</c>, <c>localService/metadata.xml</c>) or annotation document (EDMX with
/// <c>&lt;Annotations&gt;</c>), V2 or V4. <see cref="Collect"/> registers its definitions in the project's
/// <see cref="EdmRegistry"/>; <see cref="Emit"/> produces the occurrences: definitions of schema elements and references
/// for every type name, key, association, navigation binding, annotation target, term and annotation path.
/// </summary>
internal sealed class EdmxDocument
{
    private readonly XmlElement _root;

    private EdmxDocument(string relativePath, SourceText source, XmlElement root)
    {
        RelativePath = relativePath;
        Source = source;
        _root = root;
        CollectAliases();
    }

    public string RelativePath { get; }

    public SourceText Source { get; }

    /// <summary>Alias (or namespace) → namespace, from <c>edmx:Include</c> and <c>Schema</c> declarations.</summary>
    public Dictionary<string, string> Aliases { get; } = new(StringComparer.Ordinal);

    /// <summary>Namespaces of the schemas defined in this document.</summary>
    public List<string> Namespaces { get; } = [];

    /// <summary>Namespaces included through <c>edmx:Reference</c> (the service an annotation document annotates).</summary>
    public List<string> Included { get; } = [];

    public List<QName> Containers { get; } = [];

    public bool HasAnnotations { get; private set; }

    /// <summary>Loads <paramref name="text"/> if its root element is <c>edmx:Edmx</c> (or a bare CSDL <c>Schema</c>).</summary>
    public static EdmxDocument? TryLoad(string relativePath, string text, XmlDocument? parsed = null)
    {
        var xml = parsed ?? XmlParser.Parse(text);
        if (xml.Root is not { } root || root.LocalName is not ("Edmx" or "Schema"))
        {
            return null;
        }

        return new EdmxDocument(relativePath, new SourceText(text), root);
    }

    private void CollectAliases()
    {
        foreach (var e in _root.DescendantsAndSelf())
        {
            switch (e.LocalName)
            {
                case "Include" when e.Value("Namespace") is { Length: > 0 } ns:
                    Included.Add(ns);
                    Aliases[ns] = ns;
                    if (e.Value("Alias") is { Length: > 0 } alias)
                    {
                        Aliases[alias] = ns;
                    }

                    break;
                case "Schema" when e.Value("Namespace") is { Length: > 0 } ns:
                    Namespaces.Add(ns);
                    Aliases[ns] = ns;
                    if (e.Value("Alias") is { Length: > 0 } schemaAlias)
                    {
                        Aliases[schemaAlias] = ns;
                    }

                    break;
                case "Annotations":
                    HasAnnotations = true;
                    break;
            }
        }
    }

    /// <summary>Resolves <c>Alias.Name</c>/<c>Namespace.Name</c> (without <c>Collection(...)</c>).</summary>
    public QName? Resolve(string name)
    {
        name = name.Trim();
        var dot = name.LastIndexOf('.');
        if (dot <= 0 || dot == name.Length - 1)
        {
            return null;
        }

        var prefix = name[..dot];
        var ns = Aliases.TryGetValue(prefix, out var n) ? n : Vocabularies.DefaultAliases.TryGetValue(prefix, out var d) && !Aliases.ContainsValue(d) ? d : prefix;
        return new QName(ns, name[(dot + 1)..]);
    }

    /// <summary>Strips <c>Collection(...)</c>: returns the inner range [start, end) of <paramref name="value"/>.</summary>
    private static (int Start, int End, bool Collection) Unwrap(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && char.IsWhiteSpace(value[start]))
        {
            start++;
        }

        while (end > start && char.IsWhiteSpace(value[end - 1]))
        {
            end--;
        }

        if (value.AsSpan(start, end - start).StartsWith("Collection(", StringComparison.Ordinal) && end > start + 11 && value[end - 1] == ')')
        {
            return (start + 11, end - 1, true);
        }

        return (start, end, false);
    }

    // ---------------------------------------------------------------- model collection

    private sealed record CollectContext(string? Ns, EdmType? Type, EdmContainer? Container, EdmAssociation? Association);

    public void Collect(EdmRegistry registry)
    {
        XmlWalker.Walk(_root, new CollectContext(null, null, null, null), (e, ctx) =>
        {
            var name = e.Value("Name");
            switch (e.LocalName)
            {
                case "Schema":
                    return ctx with { Ns = e.Value("Namespace") };
                case "EntityType" or "ComplexType" or "EnumType" or "TypeDefinition" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var kind = e.LocalName switch
                    {
                        "EntityType" => EdmTypeKind.Entity,
                        "ComplexType" => EdmTypeKind.Complex,
                        "EnumType" => EdmTypeKind.Enum,
                        _ => EdmTypeKind.TypeDefinition,
                    };
                    var schema = registry.Schema(ns);
                    if (!schema.Types.TryGetValue(name, out var type))
                    {
                        type = new EdmType(new QName(ns, name), kind);
                        schema.Types[name] = type;
                    }

                    if (e.Value("BaseType") is { } bt)
                    {
                        type.BaseType ??= Resolve(bt);
                    }

                    return ctx with { Type = type };
                }

                case "Property" or "NavigationProperty" when ctx.Type is { } owner && name is { Length: > 0 } && !owner.Properties.ContainsKey(name):
                {
                    var nav = e.LocalName == "NavigationProperty";
                    QName? type = null;
                    var collection = false;
                    if (e.Value("Type") is { } t)
                    {
                        var (s, en, c) = Unwrap(t);
                        type = Resolve(t[s..en]);
                        collection = c;
                    }

                    owner.Properties[name] = new EdmProperty(name, type, collection, nav)
                    {
                        Relationship = e.Value("Relationship") is { } rel ? Resolve(rel) : null,
                        ToRole = e.Value("ToRole"),
                    };
                    return ctx;
                }

                case "Member" when ctx.Type is { Kind: EdmTypeKind.Enum } en && name is { Length: > 0 }:
                    en.Members.Add(name);
                    return ctx;
                case "Association" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var schema = registry.Schema(ns);
                    if (!schema.Associations.TryGetValue(name, out var a))
                    {
                        a = new EdmAssociation(new QName(ns, name));
                        schema.Associations[name] = a;
                    }

                    return ctx with { Association = a };
                }

                case "End" when ctx.Association is { } assoc && e.Value("Role") is { Length: > 0 } role && e.Value("Type") is { } t && Resolve(t) is { } q:
                    assoc.Ends.TryAdd(role, (q, e.Value("Multiplicity") ?? "1"));
                    return ctx;
                case "EntityContainer" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var schema = registry.Schema(ns);
                    var q = new QName(ns, name);
                    if (!schema.Containers.TryGetValue(name, out var c))
                    {
                        c = new EdmContainer(q);
                        schema.Containers[name] = c;
                    }

                    if (!Containers.Contains(q))
                    {
                        Containers.Add(q);
                    }

                    return ctx with { Container = c };
                }

                case "EntitySet" or "Singleton" when ctx.Container is { } c && name is { Length: > 0 }:
                {
                    var t = e.Value(e.LocalName == "EntitySet" ? "EntityType" : "Type");
                    c.Sets.TryAdd(name, new EdmEntitySet(name, t is null ? null : Resolve(t), e.LocalName == "Singleton"));
                    return ctx;
                }

                case "FunctionImport" or "ActionImport" when ctx.Container is { } c && name is { Length: > 0 }:
                {
                    var target = e.Value("Function") ?? e.Value("Action") ?? e.Value("ReturnType");
                    QName? q = null;
                    if (target is not null)
                    {
                        var (s, en, _) = Unwrap(target);
                        q = Resolve(target[s..en]);
                    }

                    c.Imports.TryAdd(name, q);
                    return ctx;
                }

                case "AssociationSet" when ctx.Container is { } c && name is { Length: > 0 }:
                    c.AssociationSets.Add(name);
                    return ctx;
                case "Action" or "Function" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var schema = registry.Schema(ns);
                    if (!schema.Operations.TryGetValue(name, out var overloads))
                    {
                        overloads = [];
                        schema.Operations[name] = overloads;
                    }

                    QName? bound = null;
                    if (e.Value("IsBound") == "true" && e.Elements.FirstOrDefault(p => p.LocalName == "Parameter") is { } first && first.Value("Type") is { } pt)
                    {
                        var (s, en, _) = Unwrap(pt);
                        bound = Resolve(pt[s..en]);
                    }

                    overloads.Add(bound);
                    return ctx;
                }

                case "Term" when ctx.Ns is { } ns && name is { Length: > 0 }:
                    registry.Schema(ns).Terms.Add(name);
                    return ctx;
                default:
                    return ctx;
            }
        });
    }

    /// <summary>The entity set / singleton <paramref name="name"/> in one of this document's containers.</summary>
    public (QName Container, EdmEntitySet Set)? FindEntitySet(EdmRegistry registry, string name)
    {
        foreach (var c in Containers)
        {
            if (registry.Container(c) is { } container && container.Sets.TryGetValue(name, out var set))
            {
                return (c, set);
            }
        }

        return null;
    }

    /// <summary>A function/action import <paramref name="name"/> in one of this document's containers.</summary>
    public (QName Container, QName? Target)? FindImport(EdmRegistry registry, string name)
    {
        foreach (var c in Containers)
        {
            if (registry.Container(c) is { } container && container.Imports.TryGetValue(name, out var target))
            {
                return (c, target);
            }
        }

        return null;
    }

    // ---------------------------------------------------------------- emission

    private sealed record EmitContext
    {
        public string? Ns { get; init; }

        public EdmType? Type { get; init; }

        public QName? Container { get; init; }

        public EdmEntitySet? Set { get; init; }

        public QName? Operation { get; init; }

        /// <summary>Import (V2 FunctionImport) whose parameters follow.</summary>
        public string? Import { get; init; }

        public EdmAssociation? Association { get; init; }

        /// <summary>The symbol annotations at this level apply to.</summary>
        public string? Owner { get; init; }

        /// <summary>Where annotation paths start.</summary>
        public EdmType? PathType { get; init; }

        public string? Qualifier { get; init; }

        /// <summary>The record type for <c>PropertyValue</c> children (explicit or derived from the term).</summary>
        public QName? RecordType { get; init; }

        /// <summary>The expected type of a nested record (derived from the term).</summary>
        public QName? ExpectedRecordType { get; init; }

        /// <summary>Inside a value list annotation: the entity type of <c>CollectionPath</c>.</summary>
        public EdmType? ValueListType { get; init; }

        public bool InAnnotation { get; init; }

        /// <summary>Inside the value of an annotation (record, collection, nested annotation).</summary>
        public bool InValue { get; init; }
    }

    public void Emit(DocumentBuilder b, EdmRegistry registry)
    {
        var emitter = new Emitter(this, b, registry);
        XmlWalker.Walk(_root, new EmitContext(), emitter.Visit);
    }

    private sealed class Emitter(EdmxDocument doc, DocumentBuilder b, EdmRegistry registry)
    {
        private static readonly HashSet<string> PathElements = new(StringComparer.Ordinal)
        {
            "Path", "PropertyPath", "NavigationPropertyPath", "AnnotationPath", "ModelElementPath",
        };

        public EmitContext Visit(XmlElement e, EmitContext ctx)
        {
            var nameAttr = e.Attribute("Name");
            var name = nameAttr?.Value;
            switch (e.LocalName)
            {
                case "Schema":
                    return ctx with { Ns = e.Value("Namespace") };
                case "EntityType" or "ComplexType" or "EnumType" or "TypeDefinition" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var q = new QName(ns, name);
                    var symbol = ODataSymbols.Type(q);
                    var kind = e.LocalName switch
                    {
                        "EnumType" => Kind.Enum,
                        "TypeDefinition" => Kind.TypeAlias,
                        "ComplexType" => Kind.Struct,
                        _ => Kind.Class,
                    };
                    Define(nameAttr!, symbol, kind, $"{e.LocalName} {q}");
                    TypeRef(e.Attribute("BaseType"), Kind.Class);
                    TypeRef(e.Attribute("UnderlyingType"), Kind.Class);
                    var type = registry.Type(q);
                    return ctx with { Type = type, Owner = symbol, PathType = type, Qualifier = null };
                }

                case "PropertyRef" when ctx.Type is { } keyType && nameAttr is not null:
                    PathRefs(nameAttr, 0, nameAttr.Value.Length, keyType, annotationPath: false);
                    return ctx;
                case "Property" or "NavigationProperty" when ctx.Type is { } owner && name is { Length: > 0 }:
                {
                    var symbol = ODataSymbols.Member(owner.Name, name);
                    var p = owner.Properties.GetValueOrDefault(name);
                    Define(nameAttr!, symbol, e.LocalName == "Property" ? Kind.Property : Kind.Field, Describe(e.LocalName, owner.Name, name, p));
                    TypeRef(e.Attribute("Type"), Kind.Class);
                    if (e.Attribute("Relationship") is { } rel && doc.Resolve(rel.Value) is { } assoc)
                    {
                        Ref(rel, 0, rel.Value.Length, ODataSymbols.Type(assoc), Kind.Class);
                        RoleRef(e.Attribute("FromRole"), assoc);
                        RoleRef(e.Attribute("ToRole"), assoc);
                    }

                    if (e.Attribute("Partner") is { } partner && p is not null && registry.TargetType(p) is { } target)
                    {
                        PathRefs(partner, 0, partner.Value.Length, target, annotationPath: false);
                    }

                    return ctx with { Owner = symbol, PathType = owner, Qualifier = null, Set = null };
                }

                case "ReferentialConstraint" when ctx.Type is { } owner && e.Attribute("Property") is { } prop:
                {
                    PathRefs(prop, 0, prop.Value.Length, owner, annotationPath: false);
                    if (e.Attribute("ReferencedProperty") is { } refProp && e.Parent?.Value("Name") is { } navName && owner.Properties.GetValueOrDefault(navName) is { } nav && registry.TargetType(nav) is { } target)
                    {
                        PathRefs(refProp, 0, refProp.Value.Length, target, annotationPath: false);
                    }

                    return ctx;
                }

                case "Member" when ctx.Type is { Kind: EdmTypeKind.Enum } en && name is { Length: > 0 }:
                {
                    var symbol = ODataSymbols.Member(en.Name, name);
                    Define(nameAttr!, symbol, Kind.EnumMember, $"{en.Name}/{name}" + (e.Value("Value") is { } v ? " = " + v : ""));
                    return ctx with { Owner = symbol, PathType = null };
                }

                case "Association" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var q = new QName(ns, name);
                    Define(nameAttr!, ODataSymbols.Type(q), Kind.Class, $"Association {q}");
                    return ctx with { Association = registry.Association(q) };
                }

                case "End" when ctx.Association is { } assoc && ctx.Container is null && e.Attribute("Role") is { } role:
                    Define(role, ODataSymbols.Member(assoc.Name, role.Value), Kind.Field, $"End {role.Value} of {assoc.Name}" + (e.Value("Multiplicity") is { } m ? $" ({m})" : ""));
                    TypeRef(e.Attribute("Type"), Kind.Class);
                    return ctx;
                case "Principal" or "Dependent" when ctx.Association is { } assoc && e.Attribute("Role") is { } role:
                {
                    RoleRef(role, assoc.Name);
                    var endType = assoc.Ends.TryGetValue(role.Value, out var end) ? registry.Type(end.Type) : null;
                    return ctx with { Type = endType };
                }

                case "EntityContainer" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var q = new QName(ns, name);
                    var symbol = ODataSymbols.Type(q);
                    Define(nameAttr!, symbol, Kind.Class, $"EntityContainer {q}");
                    if (e.Attribute("Extends") is { } ext && doc.Resolve(ext.Value) is { } baseContainer)
                    {
                        Ref(ext, 0, ext.Value.Length, ODataSymbols.Type(baseContainer), Kind.Class);
                    }

                    return ctx with { Container = q, Owner = symbol, PathType = null, Type = null, Association = null };
                }

                case "EntitySet" or "Singleton" when ctx.Container is { } c && name is { Length: > 0 }:
                {
                    var symbol = ODataSymbols.Member(c, name);
                    var set = registry.Container(c)?.Sets.GetValueOrDefault(name);
                    Define(nameAttr!, symbol, Kind.Field, $"{e.LocalName} {c}/{name}" + (set?.EntityType is { } et ? $": {et}" : ""));
                    TypeRef(e.Attribute("EntityType"), Kind.Class);
                    TypeRef(e.Attribute("Type"), Kind.Class);
                    var type = registry.Type(set?.EntityType);
                    return ctx with { Set = set, Owner = symbol, PathType = type, Qualifier = null };
                }

                case "NavigationPropertyBinding" when ctx.Container is { } c:
                {
                    if (e.Attribute("Path") is { } path)
                    {
                        PathRefs(path, 0, path.Value.Length, registry.Type(ctx.Set?.EntityType), annotationPath: false);
                    }

                    if (e.Attribute("Target") is { } target)
                    {
                        SetRef(target, c);
                    }

                    return ctx;
                }

                case "AssociationSet" when ctx.Container is { } c && name is { Length: > 0 }:
                {
                    Define(nameAttr!, ODataSymbols.Member(c, name), Kind.Field, $"AssociationSet {c}/{name}");
                    var assoc = e.Attribute("Association") is { } a && doc.Resolve(a.Value) is { } aq ? registry.Association(aq) : null;
                    if (e.Attribute("Association") is { } aa && doc.Resolve(aa.Value) is { } q)
                    {
                        Ref(aa, 0, aa.Value.Length, ODataSymbols.Type(q), Kind.Class);
                    }

                    return ctx with { Association = assoc };
                }

                case "End" when ctx.Container is { } c:
                {
                    if (ctx.Association is { } assoc)
                    {
                        RoleRef(e.Attribute("Role"), assoc.Name);
                    }

                    if (e.Attribute("EntitySet") is { } es)
                    {
                        SetRef(es, c);
                    }

                    return ctx;
                }

                case "FunctionImport" or "ActionImport" when ctx.Container is { } c && name is { Length: > 0 }:
                {
                    var symbol = ODataSymbols.Import(c, name);
                    Define(nameAttr!, symbol, Kind.Method, $"{e.LocalName} {c}/{name}");
                    TypeRef(e.Attribute("ReturnType"), Kind.Class);
                    OperationRef(e.Attribute("Function"));
                    OperationRef(e.Attribute("Action"));
                    if (e.Attribute("EntitySet") is { } es)
                    {
                        SetRef(es, c);
                    }

                    return ctx with { Import = name, Owner = symbol, PathType = null };
                }

                case "Action" or "Function" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var q = new QName(ns, name);
                    var symbol = ODataSymbols.Operation(q);
                    Define(nameAttr!, symbol, e.LocalName == "Action" ? Kind.Method : Kind.Function, $"{e.LocalName} {q}" + (e.Value("IsBound") == "true" ? " (bound)" : ""));
                    return ctx with { Operation = q, Owner = symbol, PathType = null, Import = null };
                }

                case "Parameter" when name is { Length: > 0 }:
                {
                    string? symbol = null;
                    if (ctx.Operation is { } op)
                    {
                        symbol = ODataSymbols.OperationParameter(op, name);
                    }
                    else if (ctx.Container is { } c && ctx.Import is { } import)
                    {
                        symbol = ODataSymbols.ImportParameter(c, import, name);
                    }

                    if (symbol is not null)
                    {
                        Define(nameAttr!, symbol, Kind.Parameter, $"Parameter {name}" + (e.Value("Type") is { } pt ? ": " + pt : ""));
                    }

                    TypeRef(e.Attribute("Type"), Kind.Class);
                    EdmType? paramType = null;
                    if (e.Value("Type") is { } t)
                    {
                        var (ts, te, _) = Unwrap(t);
                        paramType = registry.Type(doc.Resolve(t[ts..te]));
                    }

                    return ctx with { Owner = symbol ?? ctx.Owner, PathType = paramType };
                }

                case "ReturnType":
                    TypeRef(e.Attribute("Type"), Kind.Class);
                    return ctx;
                case "Term" when ctx.Ns is { } ns && name is { Length: > 0 }:
                {
                    var symbol = ODataSymbols.Term(new QName(ns, name));
                    Define(nameAttr!, symbol, Kind.Property, $"Term {ns}.{name}" + (e.Value("Type") is { } tt ? ": " + tt : ""));
                    TypeRef(e.Attribute("Type"), Kind.Class);
                    if (e.Attribute("BaseTerm") is { } bt && doc.Resolve(bt.Value) is { } btq)
                    {
                        Ref(bt, 0, bt.Value.Length, ODataSymbols.Term(btq), Kind.Property);
                    }

                    return ctx with { Owner = symbol, PathType = null };
                }

                case "Annotations":
                {
                    var (owner, pathType) = e.Attribute("Target") is { } target ? Target(target) : (null, null);
                    return ctx with { Owner = owner, PathType = pathType, Qualifier = e.Value("Qualifier"), InAnnotation = true };
                }

                case "Annotation":
                    return Annotation(e, ctx);
                case "Record":
                {
                    QName? recordType = ctx.ExpectedRecordType;
                    if (e.Attribute("Type") is { } rt && doc.Resolve(rt.Value) is { } q)
                    {
                        Ref(rt, 0, rt.Value.Length, ODataSymbols.Type(q), Kind.Struct, "Vocabulary type " + q);
                        recordType = q;
                    }

                    var valueListType = ctx.ValueListType;
                    foreach (var pv in e.Elements)
                    {
                        if (pv.LocalName == "PropertyValue" && pv.Value("Property") == "CollectionPath" && pv.Attribute("String") is { } cp)
                        {
                            valueListType = CollectionPath(cp) ?? valueListType;
                        }
                    }

                    return ctx with { RecordType = recordType, ExpectedRecordType = null, ValueListType = valueListType, InValue = true };
                }

                case "PropertyValue":
                {
                    var property = e.Attribute("Property");
                    if (property is not null && ctx.RecordType is { } recordType)
                    {
                        Ref(property, 0, property.Value.Length, ODataSymbols.Member(recordType, property.Value), Kind.Property, $"Property {property.Value} of {recordType}");
                    }

                    ValueAttributes(e, ctx);
                    if (property?.Value is "Action" or "SemanticObjectAction" && e.Attribute("String") is { } action)
                    {
                        // DataFieldForAction: `NS.action` or `NS.Container/actionImport`, optionally with an overload `(NS.Type)`.
                        var av = action.Value;
                        var paren = av.IndexOf('(', StringComparison.Ordinal);
                        var nameEnd = paren < 0 ? av.Length : paren;
                        if (doc.Resolve(av[..nameEnd]) is { } op && registry.Schemas.TryGetValue(op.Namespace, out var opSchema) && opSchema.Operations.ContainsKey(op.Name))
                        {
                            Ref(action, 0, nameEnd, ODataSymbols.Operation(op), Kind.Method);
                        }
                    }

                    if (property?.Value == "ValueListProperty" && ctx.ValueListType is { } vl && e.Attribute("String") is { } vlp)
                    {
                        PathRefs(vlp, 0, vlp.Value.Length, vl, annotationPath: false);
                    }

                    return ctx with { ExpectedRecordType = null };
                }

                case "Collection":
                    return ctx with { InValue = true };
                case "EnumMember" when ctx.InAnnotation:
                    if (e.SingleText() is { } enumText)
                    {
                        EnumMembers(enumText);
                    }

                    return ctx;
                case var p when ctx.InAnnotation && PathElements.Contains(p):
                    if (e.SingleText() is { } text)
                    {
                        PathRefs(text, 0, text.Value.Length, ctx.PathType, annotationPath: p is "AnnotationPath" or "ModelElementPath");
                    }

                    return ctx;
                default:
                    if (ctx.InAnnotation)
                    {
                        ValueAttributes(e, ctx);
                    }

                    return ctx;
            }
        }

        private EmitContext Annotation(XmlElement e, EmitContext ctx)
        {
            var termAttr = e.Attribute("Term");
            if (termAttr is null || doc.Resolve(termAttr.Value) is not { } term)
            {
                return ctx with { InAnnotation = true };
            }

            Ref(termAttr, 0, termAttr.Value.Length, ODataSymbols.Term(term), Kind.Property, "Term " + term);
            var qualifier = e.Value("Qualifier") ?? ctx.Qualifier;
            // An annotation directly on a model element (or in an Annotations block) gets a symbol of its own, which
            // AnnotationPath expressions (e.g. `@UI.FieldGroup#Details`) refer to.
            if (ctx.Owner is { } owner && !ctx.InValue)
            {
                var (s, en) = termAttr.SourceRange(0, termAttr.Value.Length);
                b.Define(s, en, ODataSymbols.Annotation(owner, term, qualifier), Kind.Property, $"Annotation @{term}" + (qualifier is null ? "" : "#" + qualifier));
            }

            ValueAttributes(e, ctx);
            var expected = Vocabularies.RecordTypeOf(term.ToString());
            return ctx with { InAnnotation = true, InValue = true, ExpectedRecordType = expected, RecordType = null, Qualifier = null };
        }

        /// <summary>Path, PropertyPath, NavigationPropertyPath, AnnotationPath and EnumMember given as attributes.</summary>
        private void ValueAttributes(XmlElement e, EmitContext ctx)
        {
            foreach (var a in e.Attributes)
            {
                switch (a.Name)
                {
                    case "Path" or "PropertyPath" or "NavigationPropertyPath":
                        PathRefs(a, 0, a.Value.Length, ctx.PathType, annotationPath: false);
                        break;
                    case "AnnotationPath" or "ModelElementPath":
                        PathRefs(a, 0, a.Value.Length, ctx.PathType, annotationPath: true);
                        break;
                    case "EnumMember":
                        EnumMembers(a);
                        break;
                }
            }
        }

        /// <summary><c>UI.ChartType/Bar UI.ChartType/Line</c>: space-separated enum member references.</summary>
        private void EnumMembers(MappedText value)
        {
            var v = value.Value;
            var i = 0;
            while (i < v.Length)
            {
                while (i < v.Length && char.IsWhiteSpace(v[i]))
                {
                    i++;
                }

                var start = i;
                while (i < v.Length && !char.IsWhiteSpace(v[i]))
                {
                    i++;
                }

                var token = v[start..i];
                var slash = token.IndexOf('/', StringComparison.Ordinal);
                if (slash > 0 && doc.Resolve(token[..slash]) is { } enumType)
                {
                    Ref(value, start, start + slash, ODataSymbols.Type(enumType), Kind.Enum);
                    Ref(value, start + slash + 1, i, ODataSymbols.Member(enumType, token[(slash + 1)..]), Kind.EnumMember);
                }
            }
        }

        /// <summary>Resolves an annotation target and emits references for its parts.</summary>
        private (string? Owner, EdmType? PathType) Target(XmlAttribute target)
        {
            var v = target.Value;
            var paren = v.IndexOf('(', StringComparison.Ordinal);
            var slash = v.IndexOf('/', StringComparison.Ordinal);
            var headEnd = paren >= 0 && (slash < 0 || paren < slash) ? paren : slash >= 0 ? slash : v.Length;
            if (doc.Resolve(v[..headEnd]) is not { } head)
            {
                return (null, null);
            }

            var rest = headEnd;
            if (paren >= 0 && paren == headEnd)
            {
                // Action/function overload: NS.Action(NS.BindingType) or NS.Action().
                var close = v.IndexOf(')', paren);
                var opSymbol = ODataSymbols.Operation(head);
                Ref(target, 0, headEnd, opSymbol, Kind.Method);
                if (close > paren + 1)
                {
                    var inner = Unwrap(v[(paren + 1)..close]);
                    var (bs, be) = (paren + 1 + inner.Start, paren + 1 + inner.End);
                    if (be > bs && doc.Resolve(v[bs..be]) is { } bindingType)
                    {
                        Ref(target, bs, be, ODataSymbols.Type(bindingType), Kind.Class);
                    }
                }

                if (close > 0 && close + 1 < v.Length && v[close + 1] == '/')
                {
                    var p = v[(close + 2)..];
                    var paramSymbol = p == "$ReturnType" ? opSymbol : ODataSymbols.OperationParameter(head, p);
                    if (p != "$ReturnType")
                    {
                        Ref(target, close + 2, v.Length, paramSymbol, Kind.Parameter);
                    }

                    return (paramSymbol, null);
                }

                return (opSymbol, null);
            }

            if (registry.Type(head) is { } type)
            {
                Ref(target, 0, headEnd, ODataSymbols.Type(head), Kind.Class);
                if (rest >= v.Length)
                {
                    return (ODataSymbols.Type(head), type);
                }

                // Type/Property[/SubProperty...]: paths inside start at the type declaring the last property.
                var (owner, declaring) = MemberPath(target, rest + 1, v.Length, type);
                return (owner, declaring);
            }

            if (registry.Container(head) is { } container)
            {
                Ref(target, 0, headEnd, ODataSymbols.Type(head), Kind.Class);
                if (rest >= v.Length)
                {
                    return (ODataSymbols.Type(head), null);
                }

                var next = v.IndexOf('/', rest + 1);
                var memberEnd = next < 0 ? v.Length : next;
                var member = v[(rest + 1)..memberEnd];
                if (container.Sets.TryGetValue(member, out var set))
                {
                    var setSymbol = ODataSymbols.Member(head, member);
                    Ref(target, rest + 1, memberEnd, setSymbol, Kind.Field);
                    var setType = registry.Type(set.EntityType);
                    if (next < 0)
                    {
                        return (setSymbol, setType);
                    }

                    return MemberPath(target, next + 1, v.Length, setType);
                }

                if (container.Imports.ContainsKey(member))
                {
                    var importSymbol = ODataSymbols.Import(head, member);
                    Ref(target, rest + 1, memberEnd, importSymbol, Kind.Method);
                    return (importSymbol, null);
                }

                return (null, null);
            }

            if (registry.Schemas.TryGetValue(head.Namespace, out var schema))
            {
                if (schema.Terms.Contains(head.Name))
                {
                    var termSymbol = ODataSymbols.Term(head);
                    Ref(target, 0, headEnd, termSymbol, Kind.Property);
                    return (termSymbol, null);
                }

                if (schema.Operations.ContainsKey(head.Name))
                {
                    var opSymbol = ODataSymbols.Operation(head);
                    Ref(target, 0, headEnd, opSymbol, Kind.Method);
                    return (opSymbol, null);
                }
            }

            // Unknown target (the annotated service is not in the project): still reference it, as a type.
            Ref(target, 0, headEnd, ODataSymbols.Type(head), Kind.Class, "Annotation target not found in the indexed metadata");
            return (rest >= v.Length ? ODataSymbols.Type(head) : null, null);
        }

        /// <summary>
        /// References each property of <c>a/b/c</c> in [start, end) starting at <paramref name="type"/>. Returns the symbol of
        /// the last property and its declaring type (the start type of paths in annotations targeting that property).
        /// </summary>
        private (string? Owner, EdmType? Declaring) MemberPath(MappedText value, int start, int end, EdmType? type)
        {
            string? owner = null;
            EdmType? declaring = null;
            var v = value.Value;
            var i = start;
            while (i < end && type is not null)
            {
                var slash = v.IndexOf('/', i, end - i);
                var segEnd = slash < 0 ? end : slash;
                var segment = v[i..segEnd];
                if (registry.FindProperty(type, segment) is { } found)
                {
                    owner = ODataSymbols.Member(found.Declaring.Name, segment);
                    declaring = found.Declaring;
                    Ref(value, i, segEnd, owner, found.Property.IsNavigation ? Kind.Field : Kind.Property);
                    type = registry.TargetType(found.Property);
                }
                else
                {
                    return (null, null);
                }

                i = segEnd + 1;
            }

            return (owner, declaring);
        }

        /// <summary>
        /// References the segments of a CSDL path expression in [start, end): properties and navigation properties of the
        /// current type, type casts, and terms (<c>nav/@UI.LineItem#Q</c>). For annotation paths the annotation itself
        /// is referenced as <c>Type#`@Term#Q`.</c>.
        /// </summary>
        public EdmType? PathRefs(MappedText value, int start, int end, EdmType? type, bool annotationPath)
        {
            var v = value.Value;
            while (start < end && char.IsWhiteSpace(v[start]))
            {
                start++;
            }

            while (end > start && char.IsWhiteSpace(v[end - 1]))
            {
                end--;
            }

            var i = start;
            while (i < end)
            {
                var slash = v.IndexOf('/', i, end - i);
                var segEnd = slash < 0 ? end : slash;
                var segment = v[i..segEnd];
                if (segment.StartsWith('@'))
                {
                    var hash = segment.IndexOf('#', StringComparison.Ordinal);
                    var termName = hash < 0 ? segment[1..] : segment[1..hash];
                    if (doc.Resolve(termName) is { } term)
                    {
                        Ref(value, i + 1, i + 1 + termName.Length, ODataSymbols.Term(term), Kind.Property, "Term " + term);
                        if (annotationPath && type is not null)
                        {
                            Ref(value, i, segEnd, ODataSymbols.Annotation(ODataSymbols.Type(type.Name), term, hash < 0 ? null : segment[(hash + 1)..]), Kind.Property);
                        }
                    }

                    return null;
                }

                if (segment.Length == 0 || segment.StartsWith('$'))
                {
                    return null;
                }

                if (segment.Contains('.', StringComparison.Ordinal) && doc.Resolve(segment) is { } cast && registry.Type(cast) is { } castType)
                {
                    Ref(value, i, segEnd, ODataSymbols.Type(cast), Kind.Class);
                    type = castType;
                }
                else if (registry.FindProperty(type, segment) is { } found)
                {
                    Ref(value, i, segEnd, ODataSymbols.Member(found.Declaring.Name, segment), found.Property.IsNavigation ? Kind.Field : Kind.Property);
                    type = registry.TargetType(found.Property);
                }
                else
                {
                    return null;
                }

                i = segEnd + 1;
            }

            return type;
        }

        /// <summary>A <c>CollectionPath</c> of a value list: an entity set of the annotated service; returns its entity type.</summary>
        private EdmType? CollectionPath(XmlAttribute cp)
        {
            foreach (var ns in doc.Included.Concat(doc.Namespaces))
            {
                if (!registry.Schemas.TryGetValue(ns, out var schema))
                {
                    continue;
                }

                foreach (var c in schema.Containers.Values)
                {
                    if (c.Sets.TryGetValue(cp.Value, out var set))
                    {
                        Ref(cp, 0, cp.Value.Length, ODataSymbols.Member(c.Name, cp.Value), Kind.Field);
                        return registry.Type(set.EntityType);
                    }
                }
            }

            return null;
        }

        private void SetRef(XmlAttribute? a, QName container)
        {
            if (a is null || a.Value.Length == 0)
            {
                return;
            }

            var v = a.Value;
            var slash = v.LastIndexOf('/');
            var c = container;
            var start = 0;
            if (slash > 0)
            {
                var head = v[..slash];
                c = head.Contains('.', StringComparison.Ordinal) && doc.Resolve(head) is { } q ? q : new QName(container.Namespace, head);
                Ref(a, 0, slash, ODataSymbols.Type(c), Kind.Class);
                start = slash + 1;
            }

            Ref(a, start, v.Length, ODataSymbols.Member(c, v[start..]), Kind.Field);
        }

        private void RoleRef(XmlAttribute? role, QName assoc)
        {
            if (role is { Value.Length: > 0 })
            {
                Ref(role, 0, role.Value.Length, ODataSymbols.Member(assoc, role.Value), Kind.Field);
            }
        }

        private void OperationRef(XmlAttribute? a)
        {
            if (a is not null && doc.Resolve(a.Value) is { } q)
            {
                Ref(a, 0, a.Value.Length, ODataSymbols.Operation(q), Kind.Method);
            }
        }

        /// <summary>A type reference (<c>NS.T</c>, <c>Alias.T</c>, <c>Collection(NS.T)</c>, <c>Edm.String</c>).</summary>
        private void TypeRef(XmlAttribute? a, Kind kind)
        {
            if (a is null)
            {
                return;
            }

            var (s, e, _) = Unwrap(a.Value);
            if (e > s && doc.Resolve(a.Value[s..e]) is { } q)
            {
                var isPrimitive = q.Namespace == "Edm";
                Ref(a, s, e, ODataSymbols.Type(q), isPrimitive ? Kind.Type : kind, isPrimitive ? "OData primitive type " + q : "");
            }
        }

        private void Define(XmlAttribute a, string symbol, Kind kind, string documentation)
        {
            var (s, e) = a.SourceRange(0, a.Value.Length);
            b.Define(s, e, symbol, kind, documentation);
        }

        private void Ref(MappedText value, int start, int end, string symbol, Kind kind, string documentation = "")
        {
            if (end <= start)
            {
                return;
            }

            var (s, e) = value.SourceRange(start, end);
            b.Reference(s, e, symbol, kind, documentation);
        }

        private static string Describe(string element, QName owner, string name, EdmProperty? p)
        {
            var type = p?.Type is { } t ? (p.IsCollection ? $"Collection({t})" : t.ToString()) : "";
            return $"{element} {owner}/{name}" + (type.Length > 0 ? ": " + type : "");
        }
    }
}
