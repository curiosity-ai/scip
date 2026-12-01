namespace ScipSharp.Indexer.Go.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new GoIndexer().Name).IsEqualTo("go");
    }
}
