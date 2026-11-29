namespace ScipSharp.Indexer.Cap.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new CapIndexer().Name).IsEqualTo("cap");
    }
}
