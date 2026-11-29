using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5.OData;

/// <summary>
/// Symbols of OData model elements: <c>scip-odata odata &lt;schema namespace&gt; . &lt;descriptors&gt;</c>. The scheme only
/// uses names from the CSDL (namespace, type, container, set, property), so that any other indexer that knows the same
/// service (a CAP CDS service, a RAP service definition) can produce identical symbols.
/// </summary>
internal static class ODataSymbols
{
    /// <summary>Entity/complex/enum type, type definition, V2 association or entity container: <c>Name#</c>.</summary>
    public static string Type(QName q) => Symbols.Format(ScipPackage.OData(q.Namespace), (q.Name, Suffix.Type));

    /// <summary>Property, navigation property, enum member, entity set, singleton, association set or association end: <c>Type#Member.</c>.</summary>
    public static string Member(QName owner, string member) =>
        Symbols.Format(ScipPackage.OData(owner.Namespace), (owner.Name, Suffix.Type), (member, Suffix.Term));

    /// <summary>Function/action import of a container: <c>Container#Name().</c>.</summary>
    public static string Import(QName container, string name) =>
        Symbols.Format(ScipPackage.OData(container.Namespace), (container.Name, Suffix.Type), (name, Suffix.Method));

    public static string ImportParameter(QName container, string name, string parameter) =>
        Symbols.Format(ScipPackage.OData(container.Namespace), (container.Name, Suffix.Type), (name, Suffix.Method), (parameter, Suffix.Parameter));

    /// <summary>Action or function (all overloads): <c>Name().</c>.</summary>
    public static string Operation(QName q) => Symbols.Format(ScipPackage.OData(q.Namespace), (q.Name, Suffix.Method));

    public static string OperationParameter(QName q, string parameter) =>
        Symbols.Format(ScipPackage.OData(q.Namespace), (q.Name, Suffix.Method), (parameter, Suffix.Parameter));

    /// <summary>A vocabulary term: <c>Name.</c>.</summary>
    public static string Term(QName q) => Symbols.Format(ScipPackage.OData(q.Namespace), (q.Name, Suffix.Term));

    /// <summary>An annotation applied to <paramref name="owner"/>: <c>&lt;owner&gt;`@namespace.Term#Qualifier`.</c>.</summary>
    public static string Annotation(string owner, QName term, string? qualifier) =>
        Symbols.Append(owner, ("@" + term + (string.IsNullOrEmpty(qualifier) ? "" : "#" + qualifier), Suffix.Term));
}
