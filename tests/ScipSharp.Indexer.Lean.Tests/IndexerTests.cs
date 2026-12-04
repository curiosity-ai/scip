using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Lean.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new LeanIndexer().Name).IsEqualTo("lean");
        await Assert.That(new LeanIndexer().Languages).Contains("4.36.0");
        await Assert.That(new LeanIndexer().UpstreamProject).StartsWith("(none");
    }

    [Test]
    public async Task WritesAParsableScipFile()
    {
        var output = Path.Combine(Path.GetTempPath(), $"scip-lean-{Guid.NewGuid():N}.scip");
        try
        {
            var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "basics");
            var code = await new LeanIndexer().IndexAsync(new IndexerOptions(root, output, ["--package-version=9.9.9"]), CancellationToken.None);
            await Assert.That(code).IsEqualTo(0);
            var index = Index.Parser.ParseFrom(File.ReadAllBytes(output));
            await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-lean");
            await Assert.That(index.Documents.Select(static d => d.RelativePath)).Contains("Basics/Shapes.lean");
            await Assert.That(index.Documents.Single(static d => d.RelativePath == "Basics/Shapes.lean").Symbols.Select(static s => s.Symbol))
                .Contains("scip-lean lake basics 9.9.9 Shapes/Point#");
            await Assert.That(TestSupport.Lint(index)).IsEmpty();
        }
        finally
        {
            File.Delete(output);
        }
    }

    [Test]
    public async Task OptionsAreValidated()
    {
        var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "basics");
        var output = Path.Combine(Path.GetTempPath(), $"scip-lean-{Guid.NewGuid():N}.scip");
        try
        {
            var quiet = new IndexerOptions(root, output, ["--bogus"]) { Progress = IndexingProgress.None };
            await Assert.That(await new LeanIndexer().IndexAsync(quiet, CancellationToken.None)).IsEqualTo(1);
            await Assert.That(await new LeanIndexer().IndexAsync(quiet with { ProjectRoot = root + "-missing", Arguments = [] }, CancellationToken.None)).IsEqualTo(1);
            await Assert.That(File.Exists(output)).IsFalse();
        }
        finally
        {
            File.Delete(output);
        }
    }
}
