using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Cap.Vocabularies;

/// <summary>
/// Symbols of OData model elements in the scheme of the UI5 indexer (<c>scip-odata odata &lt;namespace&gt; . …</c>,
/// see <c>ScipSharp.Indexer.Ui5/OData/ODataSymbols.cs</c>), so that CAP and UI5 indexes link: vocabulary terms
/// (<c>LineItem.</c>), types (<c>DataField#</c>), record properties and enum members (<c>DataField#Value.</c>,
/// <c>ImportanceType#High.</c>), and service entities, elements and operations of a CAP service
/// (<c>CatalogService . Books#title.</c>).
/// </summary>
internal static class ODataSymbols
{
    public const string Scheme = "scip-odata";
    public const string Manager = "odata";

    private static string Format(string ns, params ReadOnlySpan<(string Name, Suffix Suffix)> descriptors)
    {
        var symbol = new Symbol { Scheme = Scheme, Package = new Package { Manager = Manager, Name = ns, Version = "" } };
        foreach (var (name, suffix) in descriptors)
        {
            symbol.Descriptors.Add(new SymbolDescriptor { Name = name, Suffix = suffix });
        }

        return SymbolFormatter.Verbose.Format(symbol);
    }

    /// <summary>Entity/complex/enum type or type definition: <c>Name#</c>.</summary>
    public static string Type(string ns, string name) => Format(ns, (name, Suffix.Type));

    /// <summary>Property, navigation property, enum member or entity set: <c>Type#Member.</c>.</summary>
    public static string Member(string ns, string type, string member) => Format(ns, (type, Suffix.Type), (member, Suffix.Term));

    /// <summary>A vocabulary term: <c>Name.</c>.</summary>
    public static string Term(string ns, string name) => Format(ns, (name, Suffix.Term));

    /// <summary>Action or function (all overloads): <c>Name().</c>.</summary>
    public static string Operation(string ns, string name) => Format(ns, (name, Suffix.Method));

    /// <summary>An annotation applied to <paramref name="owner"/>: <c>&lt;owner&gt;`@namespace.Term#Qualifier`.</c>.</summary>
    public static string Annotation(string owner, string termFullName, string? qualifier)
    {
        var parsed = SymbolParser.Parse(owner);
        parsed.Descriptors.Add(new SymbolDescriptor { Name = "@" + termFullName + (string.IsNullOrEmpty(qualifier) ? "" : "#" + qualifier), Suffix = Suffix.Term });
        return SymbolFormatter.Verbose.Format(parsed);
    }

    public static string Type(VocabType t) => Type(t.Namespace, t.Name);

    public static string Term(VocabTerm t) => Term(t.Namespace, t.Name);

    public static string Property(VocabProperty p) => Member(p.RecordType.Namespace, p.RecordType.Name, p.Name);

    public static string EnumMember(VocabEnumMember m) => Member(m.Enum.Namespace, m.Enum.Name, m.Name);
}
