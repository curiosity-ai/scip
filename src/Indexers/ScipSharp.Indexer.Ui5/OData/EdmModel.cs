namespace ScipSharp.Indexer.Ui5.OData;

/// <summary>A namespace-qualified CSDL name (<c>NorthwindModel.Invoice</c>) with aliases resolved.</summary>
internal readonly record struct QName(string Namespace, string Name)
{
    public override string ToString() => Namespace + "." + Name;
}

internal enum EdmTypeKind
{
    Entity,
    Complex,
    Enum,
    TypeDefinition,
}

/// <summary>A property or navigation property of a structured type.</summary>
internal sealed class EdmProperty(string name, QName? type, bool isCollection, bool isNavigation)
{
    public string Name { get; } = name;

    /// <summary>The property type (V4: from <c>Type</c>; V2 navigation: resolved through the association after loading).</summary>
    public QName? Type { get; set; } = type;

    public bool IsCollection { get; set; } = isCollection;

    public bool IsNavigation { get; } = isNavigation;

    /// <summary>V2 navigation: the association and the role navigated to.</summary>
    public QName? Relationship { get; init; }

    public string? ToRole { get; init; }
}

internal sealed class EdmType(QName name, EdmTypeKind kind)
{
    public QName Name { get; } = name;

    public EdmTypeKind Kind { get; } = kind;

    public QName? BaseType { get; set; }

    public Dictionary<string, EdmProperty> Properties { get; } = new(StringComparer.Ordinal);

    public HashSet<string> Members { get; } = new(StringComparer.Ordinal);
}

internal sealed class EdmEntitySet(string name, QName? entityType, bool isSingleton)
{
    public string Name { get; } = name;

    public QName? EntityType { get; } = entityType;

    public bool IsSingleton { get; } = isSingleton;
}

internal sealed class EdmContainer(QName name)
{
    public QName Name { get; } = name;

    public Dictionary<string, EdmEntitySet> Sets { get; } = new(StringComparer.Ordinal);

    /// <summary>Function/action imports (V2 FunctionImport, V4 FunctionImport/ActionImport), with the V2 return type or V4 operation.</summary>
    public Dictionary<string, QName?> Imports { get; } = new(StringComparer.Ordinal);

    public HashSet<string> AssociationSets { get; } = new(StringComparer.Ordinal);
}

/// <summary>A V2 association: role → (type, multiplicity).</summary>
internal sealed class EdmAssociation(QName name)
{
    public QName Name { get; } = name;

    public Dictionary<string, (QName Type, string Multiplicity)> Ends { get; } = new(StringComparer.Ordinal);
}

/// <summary>The merged definitions of one schema namespace, possibly spread over several metadata documents.</summary>
internal sealed class EdmSchema(string ns)
{
    public string Namespace { get; } = ns;

    public Dictionary<string, EdmType> Types { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, EdmContainer> Containers { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, EdmAssociation> Associations { get; } = new(StringComparer.Ordinal);

    /// <summary>Bound or unbound actions/functions: name → binding parameter types (null for unbound overloads).</summary>
    public Dictionary<string, List<QName?>> Operations { get; } = new(StringComparer.Ordinal);

    public HashSet<string> Terms { get; } = new(StringComparer.Ordinal);
}

/// <summary>All OData schemas found in the project's metadata and annotation documents.</summary>
internal sealed class EdmRegistry
{
    private const int MaxInheritance = 64;

    public Dictionary<string, EdmSchema> Schemas { get; } = new(StringComparer.Ordinal);

    public EdmSchema Schema(string ns)
    {
        if (!Schemas.TryGetValue(ns, out var s))
        {
            s = new EdmSchema(ns);
            Schemas[ns] = s;
        }

        return s;
    }

    public EdmType? Type(QName? name) =>
        name is { } q && Schemas.TryGetValue(q.Namespace, out var s) && s.Types.TryGetValue(q.Name, out var t) ? t : null;

    public EdmContainer? Container(QName name) =>
        Schemas.TryGetValue(name.Namespace, out var s) && s.Containers.TryGetValue(name.Name, out var c) ? c : null;

    public EdmAssociation? Association(QName? name) =>
        name is { } q && Schemas.TryGetValue(q.Namespace, out var s) && s.Associations.TryGetValue(q.Name, out var a) ? a : null;

    /// <summary>Finds a (navigation) property on <paramref name="type"/> or its base types; returns the declaring type.</summary>
    public (EdmType Declaring, EdmProperty Property)? FindProperty(EdmType? type, string name)
    {
        var seen = 0;
        for (var t = type; t is not null && seen < MaxInheritance; t = Type(t.BaseType), seen++)
        {
            if (t.Properties.TryGetValue(name, out var p))
            {
                return (t, p);
            }
        }

        return null;
    }

    /// <summary>True if <paramref name="type"/> is <paramref name="ancestor"/> or derives from it.</summary>
    public bool DerivesFrom(EdmType type, QName ancestor)
    {
        var seen = 0;
        for (var t = type; t is not null && seen < MaxInheritance; t = Type(t.BaseType), seen++)
        {
            if (t.Name == ancestor)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The structured type a property leads to (V2 navigation types are resolved through the association).</summary>
    public EdmType? TargetType(EdmProperty p) => Type(p.Type);

    /// <summary>Resolves V2 navigation properties (association ends) once every document is loaded.</summary>
    public void ResolveAssociations()
    {
        foreach (var schema in Schemas.Values)
        {
            foreach (var type in schema.Types.Values)
            {
                foreach (var p in type.Properties.Values)
                {
                    if (p.IsNavigation && p.Type is null && Association(p.Relationship) is { } a && p.ToRole is { } role && a.Ends.TryGetValue(role, out var end))
                    {
                        p.Type = end.Type;
                        p.IsCollection = end.Multiplicity == "*";
                    }
                }
            }
        }
    }
}
