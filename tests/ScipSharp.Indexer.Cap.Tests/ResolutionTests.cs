using static ScipSharp.Indexer.Cap.Tests.TestSupport;

namespace ScipSharp.Indexer.Cap.Tests;

public class ResolutionTests
{
    private const string Pkg = "test 1.0.0 ";

    private const string Label = "com.sap.vocabularies.Common.v1 . Label.";

    /// <summary>Relationships to CAP symbols (not to the OData symbols of service definitions).</summary>
    private static IEnumerable<Relationship> CapRelationships(SymbolInformation info) => info.Relationships.Where(r => r.Symbol.StartsWith("scip-cap ", StringComparison.Ordinal));

    [Test]
    public async Task DefinitionSymbolsFollowTheScheme()
    {
        const string cds = """
            namespace my.shop;
            entity Books { key ID : Integer; office { floor : String; } }
            type Status : String enum { open; }
            service Catalog {
              entity Books as projection on my.shop.Books actions { action order(qty : Integer); };
              action submit(book : Integer) returns { id : UUID };
              event Ordered { book : Integer; }
            }
            context my.ctx { entity Logs { msg : String; } }
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        var defined = index.Documents.Single().Occurrences.Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0).Select(o => Short(o.Symbol)).Order(StringComparer.Ordinal).ToList();
        await Assert.That(defined).IsEquivalentTo(new[]
        {
            Pkg + "my/shop/",
            Pkg + "my/shop/Books#",
            Pkg + "my/shop/Books#ID.",
            Pkg + "my/shop/Books#office.",
            Pkg + "my/shop/Books#office.floor.",
            Pkg + "my/shop/Status#",
            Pkg + "my/shop/Status#open.",
            Pkg + "my/shop/Catalog/",
            Pkg + "my/shop/Catalog/Books#",
            Pkg + "my/shop/Catalog/Books#order().",
            Pkg + "my/shop/Catalog/Books#order().(qty)",
            Pkg + "my/shop/Catalog/submit().",
            Pkg + "my/shop/Catalog/submit().(book)",
            Pkg + "my/shop/Catalog/submit().id.",
            Pkg + "my/shop/Catalog/Ordered#",
            Pkg + "my/shop/Catalog/Ordered#book.",
            Pkg + "my/shop/my/ctx/",
            Pkg + "my/shop/my/ctx/Logs#",
            Pkg + "my/shop/my/ctx/Logs#msg.",
        }.Order(StringComparer.Ordinal).ToList());
    }

    [Test]
    public async Task ResolvesUsingAliasesAndNamespaces()
    {
        var files = new Dictionary<string, string>
        {
            ["db/schema.cds"] = "namespace sap.capire.bookshop;\nentity Books { key ID : Integer; title : String; }\n",
            ["srv/cat.cds"] = """
                using { sap.capire.bookshop as my, sap.capire.bookshop.Books as B } from '../db/schema';
                service S {
                  entity Books as projection on my.Books;
                  entity Other as projection on B;
                }
                """,
        };
        var index = IndexFiles(files);
        await Assert.That(Lint(index)).IsEmpty();
        var src = files["srv/cat.cds"];
        await Assert.That(SymbolsAt(index, src, "my", path: "srv/cat.cds")).IsEquivalentTo(new[] { Pkg + "sap/capire/bookshop/", Pkg + "sap/capire/bookshop/" });
        await Assert.That(SymbolsAt(index, src, "B", path: "srv/cat.cds")).IsEquivalentTo(new[] { Pkg + "sap/capire/bookshop/Books#", Pkg + "sap/capire/bookshop/Books#" });
        await Assert.That(SymbolsAt(index, src, "Books", path: "srv/cat.cds")).Contains(Pkg + "sap/capire/bookshop/Books#");
    }

    [Test]
    public async Task ResolvesNamesInServiceScopeFirst()
    {
        const string cds = """
            namespace n;
            entity Books { key ID : Integer; }
            service S {
              entity Books as projection on n.Books;
              entity List as projection on Books;
            }
            """;
        var index = IndexCds(cds);
        var refs = SymbolsAt(index, cds, "Books");
        await Assert.That(refs[^1]).IsEqualTo(Pkg + "n/S/Books#");
    }

    [Test]
    public async Task ElementsThroughIncludesAndCommon()
    {
        const string cds = """
            using { cuid, managed, Currency } from '@sap/cds/common';
            entity Books : cuid, managed { currency : Currency; }
            entity V as projection on Books { ID, createdAt, currency.code, currency.name };
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "ID")).IsEquivalentTo(new[] { "@sap/cds . cuid#ID." });
        await Assert.That(SymbolsAt(index, cds, "createdAt")).IsEquivalentTo(new[] { "@sap/cds . managed#createdAt." });
        await Assert.That(SymbolsAt(index, cds, "code")).Contains("@sap/cds . sap/common/Currencies#code.");
        await Assert.That(SymbolsAt(index, cds, "name")).Contains("@sap/cds . sap/common/CodeList#name.");
        var books = Info(index, "Books#")!;
        await Assert.That(books.Relationships.Select(r => Descriptors(r.Symbol)).ToArray()).IsEquivalentTo(new[] { "cuid#", "managed#" });
        await Assert.That(books.Relationships.All(r => r.IsImplementation)).IsTrue();
        await Assert.That(index.ExternalSymbols.Select(s => Short(s.Symbol))).Contains("@sap/cds . sap/common/Currencies#code.");
    }

    [Test]
    public async Task ProjectionsInheritAndDefineElements()
    {
        const string cds = """
            entity Authors { key ID : Integer; name : String; }
            entity Books { key ID : Integer; title : String; descr : String; author : Association to Authors; }
            service S {
              entity List as projection on Books { *, author.name as authorName } excluding { descr };
            }
            annotate S.List with { title @title: 'T'; authorName @title: 'A'; descr @title: 'D'; };
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "authorName", definitions: true)).IsEquivalentTo(new[] { Pkg + "S/List#authorName." });
        await Assert.That(SymbolsAt(index, cds, "authorName")).IsEquivalentTo(new[] { Pkg + "S/List#authorName." });
        // `@title` is CAP's shortcut for `@Common.Label`.
        await Assert.That(SymbolsAt(index, cds, "title")).IsEquivalentTo(new[] { Pkg + "Books#title.", Label, Label, Label });
        await Assert.That(SymbolsAt(index, cds, "name")).IsEquivalentTo(new[] { Pkg + "Authors#name." });
        // descr is excluded from the projection.
        await Assert.That(unresolved.Any(u => u.EndsWith(": descr", StringComparison.Ordinal))).IsTrue();
        var list = Info(index, "S/List#")!;
        await Assert.That(CapRelationships(list).Single().Symbol).EndsWith(" Books#");
        await Assert.That(CapRelationships(list).Single().IsReference).IsTrue();
        var authorName = Info(index, "S/List#authorName.")!;
        await Assert.That(Descriptors(CapRelationships(authorName).Single().Symbol)).IsEqualTo("Authors#name.");
    }

    [Test]
    public async Task AssociationPathsOnConditionsAndForeignKeys()
    {
        const string cds = """
            entity Authors { key ID : Integer; name : String; books : Association to many Books on books.author = $self; }
            entity Books { key ID : Integer; author : Association to Authors; }
            entity V as select from Books { author.name, author_ID } where author.books.ID > 1;
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "books")).Contains(Pkg + "Authors#books.");
        await Assert.That(SymbolsAt(index, cds, "author")).Contains(Pkg + "Books#author.");
        // author_ID: `author` and `ID` of the target.
        await Assert.That(SymbolsAt(index, cds, "author_ID".Substring(0, 6)).Count(s => s == Pkg + "Books#author.")).IsGreaterThanOrEqualTo(3);
        var doc = index.Documents.Single();
        var line = cds.Split('\n').ToList().FindIndex(l => l.Contains("author_ID", StringComparison.Ordinal));
        var col = cds.Split('\n')[line].IndexOf("author_ID", StringComparison.Ordinal);
        var idRef = doc.Occurrences.Single(o => o.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col + 7);
        await Assert.That(Short(idRef.Symbol)).IsEqualTo(Pkg + "Authors#ID.");
    }

    [Test]
    public async Task ExtendAddsElementsActionsAndIncludes()
    {
        var files = new Dictionary<string, string>
        {
            ["db/schema.cds"] = "namespace n;\nentity Books { key ID : Integer; }\naspect Rated { rating : Integer; }\n",
            ["srv/ext.cds"] = """
                using { n.Books, n.Rated } from '../db/schema';
                extend Books with Rated;
                extend Books with { reviews : Integer; } actions { action promote(); };
                entity V as projection on Books { reviews, rating };
                """,
        };
        var index = IndexFiles(files);
        await Assert.That(Lint(index)).IsEmpty();
        var src = files["srv/ext.cds"];
        await Assert.That(SymbolsAt(index, src, "reviews", definitions: true, path: "srv/ext.cds")).IsEquivalentTo(new[] { Pkg + "n/Books#reviews." });
        await Assert.That(SymbolsAt(index, src, "promote", definitions: true, path: "srv/ext.cds")).IsEquivalentTo(new[] { Pkg + "n/Books#promote()." });
        await Assert.That(SymbolsAt(index, src, "rating", path: "srv/ext.cds")).IsEquivalentTo(new[] { Pkg + "n/Rated#rating." });
        await Assert.That(SymbolsAt(index, src, "reviews", path: "srv/ext.cds")).IsEquivalentTo(new[] { Pkg + "n/Books#reviews." });
    }

    [Test]
    public async Task ExtendServiceAndProjectionColumns()
    {
        const string cds = """
            entity Books { key ID : Integer; title : String; }
            service S { entity B as projection on Books; }
            extend service S with { entity C as projection on Books; }
            extend projection S.B with columns { title || '!' as loud : String }
            annotate S.B with { loud @title: 'Loud'; }
            annotate S.C with @title: 'C';
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "C", definitions: true)).IsEquivalentTo(new[] { Pkg + "S/C#" });
        await Assert.That(SymbolsAt(index, cds, "loud", definitions: true)).IsEquivalentTo(new[] { Pkg + "S/B#loud." });
        await Assert.That(SymbolsAt(index, cds, "loud")).IsEquivalentTo(new[] { Pkg + "S/B#loud." });
        await Assert.That(SymbolsAt(index, cds, "C")).IsEquivalentTo(new[] { Pkg + "S/C#" });
    }

    [Test]
    public async Task AnnotationPathsAndBoundActions()
    {
        const string cds = """
            entity Books { key ID : Integer; title : String; stock : Integer; dims { height : Integer; unit : String; } }
              actions { action order(qty : Integer); };
            annotate Books with @(UI.LineItem: [{ Value: title }, { Value: dims.height }], Common.Text: { $value: title }) {
              stock @Common.FieldControl: (stock > 0 ? #ReadOnly : #Optional);
              dims { height @Measures.Unit: unit; }
            } actions { order @Core.OperationAvailable: ($self.stock > 0) (qty @title: 'Qty'); };
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "title")).IsEquivalentTo(new[] { Pkg + "Books#title.", Pkg + "Books#title.", Label });
        await Assert.That(SymbolsAt(index, cds, "height")).IsEquivalentTo(new[] { Pkg + "Books#dims.height.", Pkg + "Books#dims.height." });
        await Assert.That(SymbolsAt(index, cds, "unit")).IsEquivalentTo(new[] { Pkg + "Books#dims.unit." });
        await Assert.That(SymbolsAt(index, cds, "order")).IsEquivalentTo(new[] { Pkg + "Books#order()." });
        await Assert.That(SymbolsAt(index, cds, "qty")).IsEquivalentTo(new[] { Pkg + "Books#order().(qty)" });
    }

    [Test]
    public async Task AutoExposureAndRedirection()
    {
        const string cds = """
            namespace n;
            entity Orders { key ID : Integer; items : Composition of many Items on items.parent = $self; customer : Association to Customers; }
            entity Items { key ID : Integer; parent : Association to Orders; title : String; }
            entity Customers { key ID : Integer; name : String; }
            service S {
              entity Orders as projection on n.Orders;
              entity Customers as projection on n.Customers { *, name as customerName };
            }
            annotate S.Items with @UI.LineItem: [{ Value: title }];
            annotate S.Orders with @UI.LineItem: [{ Value: customer.customerName }];
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "Items")).Contains(Pkg + "n/S/Items#");
        await Assert.That(SymbolsAt(index, cds, "customerName")).Contains(Pkg + "n/S/Customers#customerName.");
        var items = Info(index, "n/S/Items#")!;
        await Assert.That(Descriptors(CapRelationships(items).Single().Symbol)).IsEqualTo("n/Items#");
    }

    [Test]
    public async Task GeneratedTextsAndBacklinks()
    {
        const string cds = """
            entity Books { key ID : Integer; title : localized String; chapters : Composition of many { key no : Integer; name : String; }; }
            annotate Books.texts with { locale @title: 'Language'; title @title: 'T'; ID @UI.Hidden; };
            annotate Books.chapters with @UI.LineItem: [{ Value: up_.title }, { Value: name }];
            """;
        var unresolved = new List<string>();
        var index = IndexCds(cds, unresolved);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(unresolved).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "texts")).IsEquivalentTo(new[] { Pkg + "Books#texts#" });
        await Assert.That(SymbolsAt(index, cds, "locale")).IsEquivalentTo(new[] { Pkg + "Books#texts#locale." });
        await Assert.That(SymbolsAt(index, cds, "up_")).IsEquivalentTo(new[] { Pkg + "Books#chapters.up_." });
    }

    [Test]
    public async Task EnumSymbols()
    {
        const string cds = """
            type Code : String enum { open = 'O'; closed = 'C'; }
            entity Status { key code : Code; control : Integer enum { ro = 1; rw = 3; } = (code = #closed ? #ro : #rw); }
            entity Items { status : Code default #open; }
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "closed")).IsEquivalentTo(new[] { Pkg + "Code#closed." });
        await Assert.That(SymbolsAt(index, cds, "ro")).IsEquivalentTo(new[] { Pkg + "Status#control.ro." });
        await Assert.That(SymbolsAt(index, cds, "rw")).IsEquivalentTo(new[] { Pkg + "Status#control.rw." });
        await Assert.That(SymbolsAt(index, cds, "open")).IsEquivalentTo(new[] { Pkg + "Code#open." });
    }

    [Test]
    public async Task ParametersAndMixins()
    {
        const string cds = """
            entity Authors { key ID : Integer; born : Integer; }
            entity ByYear(year : Integer) as select from Authors mixin { self : Association to Authors on self.ID = $projection.ID; } into { ID, self } where born > :year;
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "year")).IsEquivalentTo(new[] { Pkg + "ByYear#(year)" });
        await Assert.That(SymbolsAt(index, cds, "self", definitions: true)).IsEquivalentTo(new[] { Pkg + "ByYear#self." });
    }

    [Test]
    public async Task UnresolvedPackagesBecomeStandIns()
    {
        const string cds = """
            using { ext.Ratings } from '@ext/ratings';
            entity V as projection on Ratings { stars };
            """;
        var index = IndexCds(cds);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, cds, "Ratings")).Contains("@ext/ratings . ext/Ratings#");
        await Assert.That(SymbolsAt(index, cds, "stars")).IsEquivalentTo(new[] { "@ext/ratings . ext/Ratings#stars." });
        await Assert.That(index.ExternalSymbols.Select(s => Short(s.Symbol))).Contains("@ext/ratings . ext/Ratings#stars.");
    }

    [Test]
    public async Task NodeModulesPackagesAreExternal()
    {
        var files = new Dictionary<string, string>
        {
            ["package.json"] = """{ "name": "app", "version": "0.1.0" }""",
            ["node_modules/@acme/reuse/package.json"] = """{ "name": "@acme/reuse", "version": "2.0.0" }""",
            ["node_modules/@acme/reuse/index.cds"] = "namespace acme;\n/** A reusable aspect. */\naspect Tracked { trackedAt : Timestamp; }\n",
            ["db/schema.cds"] = "using { acme.Tracked } from '@acme/reuse';\nentity Books : Tracked { key ID : Integer; }\nentity V as projection on Books { trackedAt };\n",
        };
        var index = IndexFiles(files, new CapIndexerOptions());
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Select(d => d.RelativePath)).IsEquivalentTo(new[] { "db/schema.cds" });
        var tracked = index.ExternalSymbols.Single(s => Short(s.Symbol) == "@acme/reuse 2.0.0 acme/Tracked#");
        await Assert.That(tracked.Documentation).Contains("A reusable aspect.");
        await Assert.That(tracked.Kind).IsEqualTo(SymbolInformation.Types.Kind.Mixin);
        await Assert.That(SymbolsAt(index, files["db/schema.cds"], "trackedAt", path: "db/schema.cds")).IsEquivalentTo(new[] { "@acme/reuse 2.0.0 acme/Tracked#trackedAt." });
        await Assert.That(Info(index, "Books#")!.Symbol).StartsWith("scip-cap npm app 0.1.0 ");
    }

    [Test]
    public async Task WorkspacePackagesKeepTheirOwnNames()
    {
        var files = new Dictionary<string, string>
        {
            ["package.json"] = """{ "name": "root", "workspaces": ["*"] }""",
            ["lib/package.json"] = """{ "name": "@x/lib", "version": "3.0.0" }""",
            ["lib/index.cds"] = "namespace lib;\nentity Things { key ID : Integer; }\n",
            ["app/package.json"] = """{ "name": "@x/app", "version": "1.0.0" }""",
            ["app/index.cds"] = "using { lib.Things } from '@x/lib';\nservice S { entity T as projection on Things; }\n",
        };
        var index = IndexFiles(files, new CapIndexerOptions());
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, files["app/index.cds"], "Things", path: "app/index.cds")).Contains("@x/lib 3.0.0 lib/Things#");
        await Assert.That(SymbolsAt(index, files["app/index.cds"], "T", definitions: true, path: "app/index.cds")).IsEquivalentTo(new[] { "@x/app 1.0.0 S/T#" });
    }

    [Test]
    public async Task I18nReferencesAndBundles()
    {
        var files = new Dictionary<string, string>
        {
            ["_i18n/i18n.properties"] = "# comment\nBookTitle=Book Title\nother : x\n",
            ["_i18n/i18n_de.properties"] = "BookTitle=Buchtitel\n",
            ["db/schema.cds"] = "entity Books { title : String @title: '{i18n>BookTitle}'; }\n",
        };
        var index = IndexFiles(files);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(SymbolsAt(index, files["db/schema.cds"], "BookTitle", path: "db/schema.cds")).IsEquivalentTo(new[] { Pkg + "i18n:BookTitle." });
        var key = Info(index, "i18n:BookTitle.")!;
        await Assert.That(key.Documentation).Contains("Book Title");
        await Assert.That(index.Documents.Single(d => d.RelativePath == "_i18n/i18n_de.properties").Occurrences.Single().Symbol).IsEqualTo(key.Symbol);
        var title = Info(index, "Books#title.")!;
        await Assert.That(title.Documentation).Contains("@title: Book Title");
    }

    [Test]
    public async Task DocCommentsSignaturesAndKinds()
    {
        const string cds = """
            /** The books. */
            entity Books { /** The title. */ title : String(100); }
            aspect A {}
            type T : Integer;
            type E : String enum { a; }
            service S {}
            """;
        var index = IndexCds(cds);
        var books = Info(index, "Books#")!;
        await Assert.That(books.Documentation).Contains("The books.");
        await Assert.That(books.Kind).IsEqualTo(SymbolInformation.Types.Kind.Class);
        var title = Info(index, "Books#title.")!;
        await Assert.That(title.Documentation).Contains("The title.");
        await Assert.That(title.SignatureDocumentation.Text).IsEqualTo("title : String(100)");
        await Assert.That(title.Kind).IsEqualTo(SymbolInformation.Types.Kind.Field);
        await Assert.That(Info(index, "A#")!.Kind).IsEqualTo(SymbolInformation.Types.Kind.Mixin);
        await Assert.That(Info(index, "T#")!.Kind).IsEqualTo(SymbolInformation.Types.Kind.TypeAlias);
        await Assert.That(Info(index, "E#")!.Kind).IsEqualTo(SymbolInformation.Types.Kind.Enum);
        await Assert.That(Info(index, "S/")!.Kind).IsEqualTo(SymbolInformation.Types.Kind.Interface);
        await Assert.That(Info(index, "cds/String#")!.Documentation.Single()).StartsWith("Built-in type");
    }

    [Test]
    public async Task CsnFilesAreIndexedWhenThereIsNoCdl()
    {
        var files = new Dictionary<string, string>
        {
            ["csn.json"] = """
                {"definitions": {
                  "n.Books": {"kind": "entity", "elements": {"ID": {"key": true, "type": "cds.Integer"}, "author": {"type": "cds.Association", "target": "n.Authors"}}},
                  "n.Authors": {"kind": "entity", "elements": {"ID": {"key": true, "type": "cds.Integer"}}},
                  "S.Books": {"kind": "entity", "projection": {"from": {"ref": ["n.Books"]}, "columns": [{"ref": ["author", "ID"], "as": "authorID"}]}}
                }}
                """,
        };
        var index = IndexFiles(files);
        await Assert.That(Lint(index)).IsEmpty();
        var src = files["csn.json"];
        await Assert.That(SymbolsAt(index, src, "Books", definitions: true, path: "csn.json")).IsEquivalentTo(new[] { Pkg + "n/Books#", Pkg + "S/Books#" });
        await Assert.That(SymbolsAt(index, src, "authorID", definitions: true, path: "csn.json")).IsEquivalentTo(new[] { Pkg + "S/Books#authorID." });
        await Assert.That(SymbolsAt(index, src, "Authors", path: "csn.json")).IsEquivalentTo(new[] { Pkg + "n/Authors#" });
        await Assert.That(index.Documents.Single().Language).IsEqualTo("JSON");
    }
}
