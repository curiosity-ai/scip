namespace ScipSharp.Indexer.Ui5.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new Ui5Indexer().Name).IsEqualTo("ui5");
    }
}
