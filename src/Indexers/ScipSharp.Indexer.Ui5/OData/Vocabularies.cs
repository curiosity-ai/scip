namespace ScipSharp.Indexer.Ui5.OData;

/// <summary>
/// Facts about the OASIS and SAP vocabularies the indexer needs without loading them: the conventional aliases and the
/// value type of frequently used terms (so that <c>PropertyValue Property="..."</c> of an untyped record can be attributed
/// to the record type). Data from the published vocabularies (https://github.com/SAP/odata-vocabularies, Apache-2.0;
/// https://github.com/oasis-tcs/odata-vocabularies).
/// </summary>
internal static class Vocabularies
{
    public const string UI = "com.sap.vocabularies.UI.v1";
    public const string Common = "com.sap.vocabularies.Common.v1";
    public const string Capabilities = "Org.OData.Capabilities.V1";

    /// <summary>Aliases that SAP tooling uses when a document does not declare them (e.g. manifest <c>controlConfiguration</c> keys use full names, but some apps use these).</summary>
    public static readonly IReadOnlyDictionary<string, string> DefaultAliases = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["UI"] = UI,
        ["Common"] = Common,
        ["Communication"] = "com.sap.vocabularies.Communication.v1",
        ["Analytics"] = "com.sap.vocabularies.Analytics.v1",
        ["PersonalData"] = "com.sap.vocabularies.PersonalData.v1",
        ["Session"] = "com.sap.vocabularies.Session.v1",
        ["HTML5"] = "com.sap.vocabularies.HTML5.v1",
        ["CodeList"] = "com.sap.vocabularies.CodeList.v1",
        ["Hierarchy"] = "com.sap.vocabularies.Hierarchy.v1",
        ["ODM"] = "com.sap.vocabularies.ODM.v1",
        ["Capabilities"] = Capabilities,
        ["Core"] = "Org.OData.Core.V1",
        ["Measures"] = "Org.OData.Measures.V1",
        ["Validation"] = "Org.OData.Validation.V1",
        ["Aggregation"] = "Org.OData.Aggregation.V1",
        ["Authorization"] = "Org.OData.Authorization.V1",
    };

    /// <summary>Term → (value type, is collection) for the terms whose value is a record (or a collection of records).</summary>
    private static readonly Dictionary<string, (string Type, bool Collection)> TermTypes = new(StringComparer.Ordinal)
    {
        [UI + ".HeaderInfo"] = (UI + ".HeaderInfoType", false),
        [UI + ".Badge"] = (UI + ".BadgeType", false),
        [UI + ".FieldGroup"] = (UI + ".FieldGroupType", false),
        [UI + ".DataPoint"] = (UI + ".DataPointType", false),
        [UI + ".KPI"] = (UI + ".KPIType", false),
        [UI + ".Chart"] = (UI + ".ChartDefinitionType", false),
        [UI + ".PresentationVariant"] = (UI + ".PresentationVariantType", false),
        [UI + ".SelectionVariant"] = (UI + ".SelectionVariantType", false),
        [UI + ".SelectionPresentationVariant"] = (UI + ".SelectionPresentationVariantType", false),
        [UI + ".Note"] = (UI + ".NoteType", false),
        [UI + ".CreateDirtyStateFields"] = (UI + ".FieldGroupType", false),
        [Common + ".ValueList"] = (Common + ".ValueListType", false),
        [Common + ".ValueListMapping"] = (Common + ".ValueListMappingType", false),
        [Common + ".DraftRoot"] = (Common + ".DraftRootType", false),
        [Common + ".DraftNode"] = (Common + ".DraftNodeType", false),
        [Common + ".SideEffects"] = (Common + ".SideEffectsType", false),
        [Common + ".SemanticObjectMapping"] = (Common + ".SemanticObjectMappingType", true),
        [Capabilities + ".FilterRestrictions"] = (Capabilities + ".FilterRestrictionsType", false),
        [Capabilities + ".SortRestrictions"] = (Capabilities + ".SortRestrictionsType", false),
        [Capabilities + ".SearchRestrictions"] = (Capabilities + ".SearchRestrictionsType", false),
        [Capabilities + ".InsertRestrictions"] = (Capabilities + ".InsertRestrictionsType", false),
        [Capabilities + ".UpdateRestrictions"] = (Capabilities + ".UpdateRestrictionsType", false),
        [Capabilities + ".DeleteRestrictions"] = (Capabilities + ".DeleteRestrictionsType", false),
        [Capabilities + ".NavigationRestrictions"] = (Capabilities + ".NavigationRestrictionsType", false),
        [Capabilities + ".CountRestrictions"] = (Capabilities + ".CountRestrictionsType", false),
        [Capabilities + ".ExpandRestrictions"] = (Capabilities + ".ExpandRestrictionsType", false),
    };

    /// <summary>The record type of a term's value (for collection-valued terms, of its items), if known.</summary>
    public static QName? RecordTypeOf(string term)
    {
        if (!TermTypes.TryGetValue(term, out var t))
        {
            return null;
        }

        var dot = t.Type.LastIndexOf('.');
        return new QName(t.Type[..dot], t.Type[(dot + 1)..]);
    }
}
