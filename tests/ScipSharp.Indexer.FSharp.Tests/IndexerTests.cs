namespace ScipSharp.Indexer.FSharp.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new FSharpIndexer().Name).IsEqualTo("fsharp");
    }
}
