using System.Diagnostics;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>Real-world UI5/Fiori apps (Apache-2.0 SAP samples, see testdata/SOURCES.md): no warnings, lint-clean, and the key links resolve.</summary>
public class CorpusTests
{
    private static string Corpus(string name) => Path.Combine(TestSupport.TestData, "corpus", name);

    public static IEnumerable<string> Corpora() =>
    [
        "ui5-typescript-walkthrough", "openui5-sample-app", "fiori-tools-samples", "fiori-elements-feature-showcase", "cap-sflight",
    ];

    private static Index IndexCorpus(string name, List<string>? warnings = null) => TestSupport.IndexDirectory(Corpus(name), warnings);

    [Test]
    [MethodDataSource(nameof(Corpora))]
    public async Task IndexesCorpusLintClean(string name)
    {
        var warnings = new List<string>();
        var sw = Stopwatch.StartNew();
        var index = IndexCorpus(name, warnings);
        sw.Stop();
        await Assert.That(warnings).IsEmpty();
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        var definitions = TestSupport.AllSymbols(index, definitions: true).Count;
        var references = TestSupport.AllSymbols(index, definitions: false).Count;
        await Assert.That(definitions).IsGreaterThan(10);
        await Assert.That(references).IsGreaterThan(definitions);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(60));
    }

    [Test]
    public async Task WalkthroughBindsInvoicesThroughTheNamedModel()
    {
        var refs = TestSupport.AllSymbols(IndexCorpus("ui5-typescript-walkthrough"), definitions: false);
        await Assert.That(refs).Contains("ODataWebV2.Northwind.Model NorthwindEntities#Invoices.");
        await Assert.That(refs).Contains("NorthwindModel Invoice#ShipperName.");
        await Assert.That(refs).Contains("ui5.tutorial.walkthrough ui5/tutorial/walkthrough/Component#models.invoice.");
        // TypeScript controller: the class in InvoiceList.controller.ts is named `App`; handlers link to the TypeScript indexer's symbols.
        await Assert.That(refs).Contains(". webapp/controller/`InvoiceList.controller.ts`/App#onFilterInvoices().");
        var defs = TestSupport.AllSymbols(IndexCorpus("ui5-typescript-walkthrough"), definitions: true);
        await Assert.That(defs).Contains(". webapp/controller/`InvoiceList.controller.ts`/App#onFilterInvoices().");
        await Assert.That(defs).Contains("ui5.tutorial.walkthrough ui5/tutorial/walkthrough/controller/InvoiceList#");
    }

    [Test]
    public async Task FioriToolsAnnotationsResolveAgainstV2AndV4Metadata()
    {
        var index = IndexCorpus("fiori-tools-samples");
        var refs = TestSupport.AllSymbols(index, definitions: false);
        // V2: navigation through associations, alias SAP → SEPMRA_PROD_MAN.
        await Assert.That(refs).Contains("SEPMRA_PROD_MAN SEPMRA_C_PD_ProductType#to_Supplier.");
        await Assert.That(refs).Contains("SEPMRA_PROD_MAN SEPMRA_C_PD_SupplierType#`@com.sap.vocabularies.Communication.v1.Contact`.");
        // V4 (RAP): schema alias SAP__self and inline annotations.
        await Assert.That(refs).Contains("com.sap.gateway.srvd.dmo.sd_travel_mdsk.v0001 TravelType#TravelID.");
        await Assert.That(refs.Count(r => r.StartsWith("com.sap.vocabularies.UI.v1 ", StringComparison.Ordinal))).IsGreaterThan(20);
    }

    [Test]
    public async Task FioriElementsExtensionsLinkFragmentsAndControllers()
    {
        var refs = TestSupport.AllSymbols(IndexCorpus("fiori-elements-feature-showcase"), definitions: false);
        await Assert.That(refs).Contains(". webapp/ext/controller/`RootEntityOPExtension.controller.ts`/RootEntityOPExtension#onChangeCriticality().");
        await Assert.That(refs).Contains(". webapp/ext/controller/`CustomController.js`/itemPressHeader0:");
        await Assert.That(refs).Contains("sap.fe.templates sap/fe/templates/ObjectPage/ObjectPageController#");
        await Assert.That(refs.Any(r => r.Contains("`CustomColumn-DateRange.fragment`#", StringComparison.Ordinal))).IsTrue();
    }
}
