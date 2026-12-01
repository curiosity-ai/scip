using System.Diagnostics;
using ScipSharp.Indexer.Cap.Vocabularies;
using ScipSharp.Indexer.Ui5;
using static ScipSharp.Indexer.Cap.Tests.TestSupport;

namespace ScipSharp.Indexer.Cap.Tests;

/// <summary>Vocabulary linking of annotations, string paths, generated elements and the OData symbols of services.</summary>
public class VocabularyTests
{
    private const string Pkg = "test 1.0.0 ";
    private const string UI = "com.sap.vocabularies.UI.v1 . ";
    private const string Common = "com.sap.vocabularies.Common.v1 . ";
    private const string Core = "Org.OData.Core.V1 . ";
    private const string Capabilities = "Org.OData.Capabilities.V1 . ";

    private static List<string> All(Index index, string cds, string text, bool definitions = false) => SymbolsAt(index, cds, text, definitions);

    [Test]
    public async Task CatalogHasTheVocabulariesCapUses()
    {
        var catalog = VocabularyCatalog.Default;
        string[] aliases =
        [
            "UI", "Common", "Communication", "Analytics", "PersonalData", "Hierarchy", "Session", "ODM", "CodeList", "Aggregation",
            "Capabilities", "Core", "Measures", "Validation", "Authorization", "JSON", "Repeatability", "Temporal",
        ];
        foreach (var alias in aliases)
        {
            await Assert.That(catalog.Namespace(alias)).IsNotNull().Because(alias);
        }

        await Assert.That(catalog.Namespace("UI")).IsEqualTo("com.sap.vocabularies.UI.v1");
        await Assert.That(catalog.Namespace("Capabilities")).IsEqualTo("Org.OData.Capabilities.V1");
        await Assert.That(catalog.TermCount).IsGreaterThan(300);
        var lineItem = catalog.Term("com.sap.vocabularies.UI.v1", "LineItem")!;
        await Assert.That(lineItem.Type).IsEqualTo("Collection(com.sap.vocabularies.UI.v1.DataFieldAbstract)");
        var abstractType = catalog.Type("com.sap.vocabularies.UI.v1.DataFieldAbstract")!;
        await Assert.That(catalog.ConcreteType(abstractType).Name).IsEqualTo("DataField");
        // Inherited properties are found through base types; enum members are listed.
        await Assert.That(catalog.FindProperty(catalog.Type("com.sap.vocabularies.UI.v1.DataField")!, "Label")!.Declaring.Name).IsEqualTo("DataFieldAbstract");
        await Assert.That(catalog.Type("com.sap.vocabularies.UI.v1.ImportanceType")!.Members.Keys).Contains("High");
        // OASIS vocabularies contribute names and types only.
        await Assert.That(catalog.Term("Org.OData.Core.V1", "Computed")!.Description).IsEmpty();
    }

    [Test]
    public async Task SymbolsMatchTheUi5Scheme()
    {
        var catalog = VocabularyCatalog.Default;
        var dataField = catalog.Type("com.sap.vocabularies.UI.v1.DataField")!;
        var importance = catalog.Type("com.sap.vocabularies.UI.v1.ImportanceType")!;
        await Assert.That(ODataSymbols.Term(catalog.Term("com.sap.vocabularies.UI.v1", "LineItem")!)).IsEqualTo("scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.");
        await Assert.That(ODataSymbols.Type(dataField)).IsEqualTo("scip-odata odata com.sap.vocabularies.UI.v1 . DataField#");
        await Assert.That(ODataSymbols.Property(catalog.FindProperty(dataField, "Value")!)).IsEqualTo("scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.");
        await Assert.That(ODataSymbols.EnumMember(new VocabEnumMember(importance, "High", ""))).IsEqualTo("scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.");
        await Assert.That(ODataSymbols.Annotation("scip-odata odata CatalogService . Books#", "com.sap.vocabularies.UI.v1.FieldGroup", "Details"))
            .IsEqualTo("scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.");
    }

    [Test]
    public async Task AnnotationNamesLinkToTermsAndRecordProperties()
    {
        const string cds = """
            entity Books { key ID : Integer; title : String; stock : Integer; descr : String; author : String; }
            annotate Books with @(
              UI.LineItem: [{ $Type: 'UI.DataFieldForAnnotation', Target: '@UI.FieldGroup#Main', Label: 'L' }, { Value: title, ![@UI.Importance]: #High }],
              UI: { SelectionFields: [title], HeaderInfo: { TypeName: 'Book', Title: { Value: title } } },
              UI.HeaderInfo.TypeNamePlural: 'Books',
              UI.FieldGroup #Main: { Data: [{ Value: stock }] },
              com.sap.vocabularies.Common.v1.SemanticKey: [ID],
              Capabilities.SortRestrictions.NonSortableProperties: ['descr'],
            ) {
              author @Common.Text: { $value: title, ![@UI.TextArrangement]: #TextOnly } @UI.Hidden;
              stock @Common.Text: descr @Common.Text.@UI.TextArrangement: #TextFirst;
            };
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(All(index, cds, "UI.LineItem")).Contains(UI + "LineItem.");
        await Assert.That(All(index, cds, "UI.LineItem", definitions: true)).IsEquivalentTo(new[] { Pkg + "Books#`@com.sap.vocabularies.UI.v1.LineItem`." });
        await Assert.That(All(index, cds, "UI.DataFieldForAnnotation")).IsEquivalentTo(new[] { UI + "DataFieldForAnnotation#" });
        await Assert.That(All(index, cds, "Target")).IsEquivalentTo(new[] { UI + "DataFieldForAnnotation#Target." });
        await Assert.That(All(index, cds, "Label")).IsEquivalentTo(new[] { UI + "DataFieldForAnnotation#Label." });
        // Records of the abstract `DataFieldAbstract` without `$Type` are `UI.DataField` records.
        await Assert.That(All(index, cds, "Value")).IsEquivalentTo(new[] { UI + "DataField#Value.", UI + "DataField#Value.", UI + "DataField#Value." });
        await Assert.That(All(index, cds, "UI.Importance")).IsEquivalentTo(new[] { UI + "Importance." });
        await Assert.That(All(index, cds, "High")).IsEquivalentTo(new[] { UI + "ImportanceType#High." });
        // Flattened `@UI: { … }` keys are terms applied to the entity.
        await Assert.That(All(index, cds, "SelectionFields")).IsEquivalentTo(new[] { UI + "SelectionFields." });
        await Assert.That(All(index, cds, "SelectionFields", definitions: true)).IsEquivalentTo(new[] { Pkg + "Books#`@com.sap.vocabularies.UI.v1.SelectionFields`." });
        await Assert.That(All(index, cds, "TypeName")).IsEquivalentTo(new[] { UI + "HeaderInfoType#TypeName." });
        await Assert.That(All(index, cds, "TypeNamePlural")).IsEquivalentTo(new[] { UI + "HeaderInfoType#TypeNamePlural." });
        await Assert.That(All(index, cds, "Title")).IsEquivalentTo(new[] { UI + "HeaderInfoType#Title." });
        await Assert.That(All(index, cds, "UI.FieldGroup", definitions: true)).IsEquivalentTo(new[] { Pkg + "Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Main`." });
        await Assert.That(All(index, cds, "Data")).IsEquivalentTo(new[] { UI + "FieldGroupType#Data." });
        // The full namespace works as well as the alias.
        await Assert.That(All(index, cds, "com.sap.vocabularies.Common.v1.SemanticKey")).Contains(Common + "SemanticKey.");
        // Annotations of annotations and of records.
        await Assert.That(All(index, cds, "UI.TextArrangement")).IsEquivalentTo(new[] { UI + "TextArrangement.", UI + "TextArrangement." });
        await Assert.That(All(index, cds, "TextOnly")).IsEquivalentTo(new[] { UI + "TextArrangementType#TextOnly." });
        await Assert.That(All(index, cds, "TextFirst")).IsEquivalentTo(new[] { UI + "TextArrangementType#TextFirst." });
        await Assert.That(All(index, cds, "Common.Text", definitions: true))
            .IsEquivalentTo(new[] { Pkg + "Books#author.`@com.sap.vocabularies.Common.v1.Text`.", Pkg + "Books#stock.`@com.sap.vocabularies.Common.v1.Text`.", Pkg + "Books#stock.`@com.sap.vocabularies.Common.v1.Text`." });
        // String paths: a property path and an annotation path (to the annotation applied above).
        await Assert.That(All(index, cds, "descr")).Contains(Pkg + "Books#descr.");
        await Assert.That(All(index, cds, "@UI.FieldGroup#Main")).IsEquivalentTo(new[] { Pkg + "Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Main`." });
        await Assert.That(All(index, cds, "NonSortableProperties")).IsEquivalentTo(new[] { Capabilities + "SortRestrictionsType#NonSortableProperties." });
    }

    [Test]
    public async Task CapShortcutsReferenceTheirTerms()
    {
        const string cds = """
            @readonly @title: 'Books'
            entity Books { key ID : Integer; @readonly @mandatory @assert.format: '[a-z]+' title : String; @cds.autoexpose @UI.Unknown x : Integer; }
            annotate Books with @odata.draft.enabled @description: 'D';
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(All(index, cds, "readonly"))
            .IsEquivalentTo(new[] { Capabilities + "InsertRestrictions.", Capabilities + "UpdateRestrictions.", Capabilities + "DeleteRestrictions.", Core + "Computed." });
        await Assert.That(All(index, cds, "title")).IsEquivalentTo(new[] { Common + "Label." });
        await Assert.That(All(index, cds, "mandatory")).IsEquivalentTo(new[] { Common + "FieldControl." });
        await Assert.That(All(index, cds, "assert.format")).IsEquivalentTo(new[] { "Org.OData.Validation.V1 . Pattern." });
        await Assert.That(All(index, cds, "odata.draft.enabled")).IsEquivalentTo(new[] { Common + "DraftRoot." });
        await Assert.That(All(index, cds, "description")).IsEquivalentTo(new[] { Core + "Description." });
        // CAP's own annotations and unknown terms are not linked.
        await Assert.That(All(index, cds, "cds.autoexpose")).IsEmpty();
        await Assert.That(All(index, cds, "UI.Unknown")).IsEmpty();
    }

    [Test]
    public async Task AnnotationPathsFindAnnotationsThroughProjectionsAndAssociations()
    {
        var files = new Dictionary<string, string>
        {
            ["db/schema.cds"] = """
                namespace my;
                entity Books { key ID : Integer; title : localized String; author : Association to Authors; }
                entity Authors { key ID : Integer; name : String; }
                annotate Books with @UI.FieldGroup #General: { Data: [{ Value: title }] };
                annotate Authors with @UI.LineItem: [{ Value: name }];
                """,
            ["srv/service.cds"] = """
                using my from '../db/schema';
                service S {
                  entity Books as projection on my.Books;
                  entity Authors as projection on my.Authors;
                }
                """,
            ["app/fiori.cds"] = """
                using S from '../srv/service';
                annotate S.Books with @UI.Facets: [
                  { $Type: 'UI.ReferenceFacet', Target: '@UI.FieldGroup#General' },
                  { $Type: 'UI.ReferenceFacet', Target: 'author/@UI.LineItem' },
                  { $Type: 'UI.ReferenceFacet', Target: 'texts/@UI.LineItem' },
                ];
                annotate S.Books.texts with @UI.LineItem: [{ Value: locale }];
                """,
        };
        var index = IndexFiles(files);
        await Assert.That(Lint(index)).IsEmpty();
        var fiori = files["app/fiori.cds"];
        await Assert.That(SymbolsAt(index, fiori, "@UI.FieldGroup#General", path: "app/fiori.cds")).IsEquivalentTo(new[] { Pkg + "my/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`." });
        await Assert.That(SymbolsAt(index, fiori, "author", path: "app/fiori.cds")).IsEquivalentTo(new[] { Pkg + "my/Books#author." });
        // `author` is auto-redirected to S.Authors, whose LineItem comes from my.Authors.
        await Assert.That(SymbolsAt(index, fiori, "@UI.LineItem", path: "app/fiori.cds"))
            .IsEquivalentTo(new[] { Pkg + "my/Authors#`@com.sap.vocabularies.UI.v1.LineItem`.", Pkg + "my/Books#texts#`@com.sap.vocabularies.UI.v1.LineItem`." });
    }

    [Test]
    public async Task GeneratedDraftAndTextsElements()
    {
        const string cds = """
            entity Books { key ID : UUID; title : localized String; items : Composition of many Items on items.book = $self; }
            entity Items { key ID : UUID; book : Association to Books; }
            annotate Books with @fiori.draft.enabled;
            service S {
              @odata.draft.enabled entity Books as projection on my_Books;
            }
            using { Books as my_Books } from './model';
            annotate S.Books with @UI.LineItem: [{ Value: IsActiveEntity }, { Value: DraftAdministrativeData.InProcessByUser }, { Value: SiblingEntity.title }];
            annotate S.Items with @UI.LineItem: [{ Value: HasDraftEntity }];
            annotate Books.texts with { ID_texts @UI.Hidden; };
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(All(index, cds, "IsActiveEntity")).IsEquivalentTo(new[] { Pkg + "S/Books#IsActiveEntity." });
        await Assert.That(All(index, cds, "DraftAdministrativeData")).IsEquivalentTo(new[] { Pkg + "S/Books#DraftAdministrativeData." });
        await Assert.That(All(index, cds, "InProcessByUser")).IsEquivalentTo(new[] { "@sap/cds . DRAFT/DraftAdministrativeData#InProcessByUser." });
        await Assert.That(All(index, cds, "SiblingEntity")).IsEquivalentTo(new[] { Pkg + "S/Books#SiblingEntity." });
        // Composition children of a draft root are draft nodes (auto-exposed S.Items).
        await Assert.That(All(index, cds, "HasDraftEntity")).IsEquivalentTo(new[] { Pkg + "S/Items#HasDraftEntity." });
        await Assert.That(All(index, cds, "ID_texts")).IsEquivalentTo(new[] { Pkg + "Books#texts#ID_texts." });
    }

    [Test]
    public async Task RedirectionTargetResolvesAmbiguousProjections()
    {
        const string cds = """
            entity Books { key ID : Integer; author : Association to Authors; }
            entity Authors { key ID : Integer; name : String; }
            service S {
              entity Books as projection on my_Books;
              @cds.redirection.target entity Authors as projection on my_Authors { *, name as authorName };
              entity AuthorList as projection on my_Authors;
            }
            using { Books as my_Books, Authors as my_Authors } from './model';
            annotate S.Books with @UI.LineItem: [{ Value: author.authorName }];
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(All(index, cds, "authorName")).Contains(Pkg + "S/Authors#authorName.");
    }

    [Test]
    public async Task ServiceDefinitionsRelateToTheirODataSymbols()
    {
        const string cds = """
            entity Books { key ID : Integer; title : String; }
            service S {
              entity Books as projection on my_Books { *, title as name } actions { action order(); };
              action submit();
            }
            using { Books as my_Books } from './model';
            annotate S.Books with @UI.FieldGroup #Main: { Data: [] };
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        string[] Related(string descriptors) => Info(index, descriptors)!.Relationships.Select(r => r.Symbol).Where(s => s.StartsWith("scip-odata", StringComparison.Ordinal)).ToArray();
        await Assert.That(Related("S/Books#")).IsEquivalentTo(new[] { "scip-odata odata S . Books#", "scip-odata odata S . EntityContainer#Books." });
        await Assert.That(Related("S/Books#name.")).IsEquivalentTo(new[] { "scip-odata odata S . Books#name." });
        await Assert.That(Related("S/Books#order().")).IsEquivalentTo(new[] { "scip-odata odata S . order()." });
        await Assert.That(Related("S/submit().")).IsEquivalentTo(new[] { "scip-odata odata S . submit()." });
        await Assert.That(Related("S/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Main`."))
            .IsEquivalentTo(new[] { "scip-odata odata S . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Main`.", "scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup." });
    }

    [Test]
    public async Task CsnAnnotationsAreLinked()
    {
        const string csn = """
            { "definitions": {
                "S": { "kind": "service" },
                "S.Books": { "kind": "entity", "elements": { "ID": { "key": true, "type": "cds.Integer" } },
                  "@UI.LineItem": [{ "Value": { "=": "ID" }, "@UI.Importance": { "#": "High" } }],
                  "@Common.Text.@UI.TextArrangement": { "#": "TextOnly" } } } }
            """;
        var index = IndexFiles(new Dictionary<string, string> { ["csn.json"] = csn });
        await Assert.That(Lint(index)).IsEmpty();
        var symbols = index.Documents.Single().Occurrences.Select(o => o.Symbol).ToHashSet();
        string[] expected =
        [
            "scip-odata odata " + UI + "LineItem.", "scip-odata odata " + UI + "DataField#Value.", "scip-odata odata " + UI + "Importance.",
            "scip-odata odata " + UI + "ImportanceType#High.", "scip-odata odata " + UI + "TextArrangementType#TextOnly.",
        ];
        foreach (var s in expected)
        {
            await Assert.That(symbols).Contains(s);
        }
    }

    /// <summary>A CAP index and a UI5 index of the same service share the <c>scip-odata</c> symbols.</summary>
    [Test]
    public async Task CapAndUi5IndexesShareODataSymbols()
    {
        const string cds = """
            service CatalogService {
              entity Books { key ID : Integer; title : String; }
            }
            annotate CatalogService.Books with @(
              UI.LineItem: [{ $Type: 'UI.DataField', Value: title, ![@UI.Importance]: #High }],
              UI.FieldGroup #Details: { Data: [] },
              UI.Facets: [{ $Type: 'UI.ReferenceFacet', Target: '@UI.FieldGroup#Details' }]
            );
            """;
        var cap = IndexCds(cds);
        var ui5Dir = Directory.CreateTempSubdirectory("scip-cap-ui5").FullName;
        Index ui5;
        try
        {
            void Write(string path, string text)
            {
                var full = Path.Combine(ui5Dir, path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, text);
            }

            Write("webapp/manifest.json", """
                { "sap.app": { "id": "my.app", "type": "application",
                  "dataSources": {
                    "main": { "uri": "/odata/v4/catalog/", "type": "OData", "settings": { "odataVersion": "4.0", "localUri": "localService/metadata.xml", "annotations": ["anno"] } },
                    "anno": { "uri": "annotations/annotation.xml", "type": "ODataAnnotation", "settings": { "localUri": "annotations/annotation.xml" } } } } }
                """);
            Write("webapp/localService/metadata.xml", """
                <edmx:Edmx Version="4.0" xmlns:edmx="http://docs.oasis-open.org/odata/ns/edmx">
                  <edmx:DataServices>
                    <Schema Namespace="CatalogService" xmlns="http://docs.oasis-open.org/odata/ns/edm">
                      <EntityContainer Name="EntityContainer"><EntitySet Name="Books" EntityType="CatalogService.Books"/></EntityContainer>
                      <EntityType Name="Books"><Key><PropertyRef Name="ID"/></Key><Property Name="ID" Type="Edm.Int32" Nullable="false"/><Property Name="title" Type="Edm.String"/></EntityType>
                    </Schema>
                  </edmx:DataServices>
                </edmx:Edmx>
                """);
            Write("webapp/annotations/annotation.xml", """
                <edmx:Edmx Version="4.0" xmlns:edmx="http://docs.oasis-open.org/odata/ns/edmx">
                  <edmx:Reference Uri="https://sap.github.io/odata-vocabularies/vocabularies/UI.xml"><edmx:Include Namespace="com.sap.vocabularies.UI.v1" Alias="UI"/></edmx:Reference>
                  <edmx:Reference Uri="/odata/v4/catalog/$metadata"><edmx:Include Namespace="CatalogService"/></edmx:Reference>
                  <edmx:DataServices>
                    <Schema Namespace="local" xmlns="http://docs.oasis-open.org/odata/ns/edm">
                      <Annotations Target="CatalogService.Books">
                        <Annotation Term="UI.LineItem"><Collection><Record Type="UI.DataField"><PropertyValue Property="Value" Path="title"/><Annotation Term="UI.Importance" EnumMember="UI.ImportanceType/High"/></Record></Collection></Annotation>
                        <Annotation Term="UI.FieldGroup" Qualifier="Details"><Record Type="UI.FieldGroupType"><PropertyValue Property="Data"><Collection/></PropertyValue></Record></Annotation>
                        <Annotation Term="UI.Facets"><Collection><Record Type="UI.ReferenceFacet"><PropertyValue Property="Target" AnnotationPath="@UI.FieldGroup#Details"/></Record></Collection></Annotation>
                      </Annotations>
                    </Schema>
                  </edmx:DataServices>
                </edmx:Edmx>
                """);
            ui5 = new Ui5ProjectIndexer(ui5Dir, new Ui5IndexerOptions { PackageName = "my.app" }).Build();
        }
        finally
        {
            Directory.Delete(ui5Dir, recursive: true);
        }

        static HashSet<string> Symbols(Index index) =>
            index.Documents.SelectMany(d => d.Occurrences.Select(o => o.Symbol).Concat(d.Symbols.SelectMany(s => s.Relationships.Select(r => r.Symbol))))
                .Concat(index.ExternalSymbols.Select(s => s.Symbol))
                .Where(s => s.StartsWith("scip-odata ", StringComparison.Ordinal))
                .ToHashSet(StringComparer.Ordinal);

        var shared = Symbols(cap);
        shared.IntersectWith(Symbols(ui5));
        string[] expected =
        [
            "scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . DataField#",
            "scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . Importance.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.",
            "scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#",
            "scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.",
            "scip-odata odata CatalogService . Books#",
            "scip-odata odata CatalogService . Books#title.",
            "scip-odata odata CatalogService . EntityContainer#Books.",
            "scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.",
        ];
        foreach (var s in expected)
        {
            await Assert.That(shared).Contains(s);
        }
    }

    [Test]
    public async Task PathologicalAnnotationNamesStayLinear()
    {
        var longName = "@UI" + string.Concat(Enumerable.Repeat(".a", 20_000)) + ": 1";
        var nested = "@Common.Text" + string.Concat(Enumerable.Repeat(".@UI.TextArrangement", 5_000)) + ": #TextOnly";
        var path = "'" + string.Join('/', Enumerable.Repeat("author", 20_000)) + "/@UI.LineItem'";
        var cds = $$"""
            entity Books { key ID : Integer; author : Association to Books; }
            annotate Books with {{longName}} {{nested}} @UI.Facets: [{ $Type: 'UI.ReferenceFacet', Target: {{path}} }];
            """;
        var sw = Stopwatch.StartNew();
        var index = IndexCds(cds);
        sw.Stop();
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(20));
    }
}
