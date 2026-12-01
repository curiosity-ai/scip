using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Results of type-checking a package (port of the parts of <c>types.Info</c> scip-go uses).</summary>
internal sealed class Info
{
    /// <summary>Identifiers that declare an object (the object is null for the symbolic variable of a type switch).</summary>
    public Dictionary<Ident, GoObject?> Defs { get; } = new(ReferenceEqualityComparer.Instance);

    public Dictionary<Ident, GoObject> Uses { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>Implicitly declared objects: import specs without a name and type switch case clauses.</summary>
    public Dictionary<Node, GoObject> Implicits { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>Types of type expressions (and composite literals).</summary>
    public Dictionary<Expr, GoType> Types { get; } = new(ReferenceEqualityComparer.Instance);

    public GoType? TypeOf(Expr e)
    {
        if (Types.TryGetValue(e, out var t))
        {
            return t;
        }

        if (e is Ident id)
        {
            if (Uses.TryGetValue(id, out var o) || (Defs.TryGetValue(id, out var d) && (o = d) is not null))
            {
                return o!.Type;
            }
        }

        return null;
    }

    /// <summary>Port of <c>Info.PkgNameOf</c>.</summary>
    public PkgName? PkgNameOf(ImportSpec spec)
    {
        if (spec.Name is { } name)
        {
            return Defs.TryGetValue(name, out var o) ? o as PkgName : null;
        }

        return Implicits.TryGetValue(spec, out var obj) ? obj as PkgName : null;
    }
}
