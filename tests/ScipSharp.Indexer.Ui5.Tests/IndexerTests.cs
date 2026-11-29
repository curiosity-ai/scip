using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Ui5.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new Ui5Indexer().Name).IsEqualTo("ui5");
        await Assert.That(new Ui5Indexer().UpstreamProject).StartsWith("(none");
    }

    [Test]
    public async Task HelpExitsWithZeroAndUnknownOptionsFail()
    {
        var dir = Path.Combine(TestSupport.TestData, "snapshots", "input", "shop");
        await Assert.That(await new Ui5Indexer().IndexAsync(new IndexerOptions(dir, "unused.scip", ["--help"]), CancellationToken.None)).IsEqualTo(0);
        await Assert.That(await new Ui5Indexer().IndexAsync(new IndexerOptions(dir, "unused.scip", ["--bogus"]), CancellationToken.None)).IsEqualTo(1);
        await Assert.That(await new Ui5Indexer().IndexAsync(new IndexerOptions(dir + "-missing", "unused.scip", []), CancellationToken.None)).IsEqualTo(1);
    }

    [Test]
    public async Task WritesAParsableIndex()
    {
        var output = Path.Combine(Path.GetTempPath(), $"scip-ui5-{Guid.NewGuid():N}.scip");
        try
        {
            var dir = Path.Combine(TestSupport.TestData, "snapshots", "input", "shop");
            var code = await new Ui5Indexer().IndexAsync(new IndexerOptions(dir, output, ["--package-version=9.9.9"]), CancellationToken.None);
            await Assert.That(code).IsEqualTo(0);
            var index = Index.Parser.ParseFrom(File.ReadAllBytes(output));
            await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-ui5");
            await Assert.That(index.Documents.Count).IsEqualTo(SnapshotTests.IndexCase(dir).Documents.Count);
            await Assert.That(index.ExternalSymbols.Count).IsGreaterThan(0);
            await Assert.That(TestSupport.Lint(index)).IsEmpty();
        }
        finally
        {
            File.Delete(output);
        }
    }

    [Test]
    public async Task NoScriptsOptionDropsScriptDocuments()
    {
        var dir = Path.Combine(TestSupport.TestData, "snapshots", "input", "shop");
        var index = TestSupport.IndexDirectory(dir, options: new Ui5IndexerOptions { IndexScripts = false });
        await Assert.That(index.Documents.Any(d => d.RelativePath.EndsWith(".js", StringComparison.Ordinal) || d.RelativePath.EndsWith(".ts", StringComparison.Ordinal))).IsFalse();
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    [Test]
    public async Task DocumentsHaveLanguagesAndUtf16Positions()
    {
        var index = SnapshotTests.IndexCase(Path.Combine(TestSupport.TestData, "snapshots", "input", "shop"));
        var languages = index.Documents.ToDictionary(d => d.RelativePath, d => d.Language);
        await Assert.That(languages["webapp/manifest.json"]).IsEqualTo("JSON");
        await Assert.That(languages["webapp/view/App.view.xml"]).IsEqualTo("XML");
        await Assert.That(languages["webapp/i18n/i18n.properties"]).IsEqualTo("Properties");
        await Assert.That(languages["webapp/controller/ProductDetail.controller.ts"]).IsEqualTo("TypeScript");
        await Assert.That(languages["webapp/controller/ProductList.controller.js"]).IsEqualTo("JavaScript");
        await Assert.That(index.Documents.All(d => d.PositionEncoding == PositionEncoding.Utf16CodeUnitOffsetFromLineStart)).IsTrue();
    }
}
