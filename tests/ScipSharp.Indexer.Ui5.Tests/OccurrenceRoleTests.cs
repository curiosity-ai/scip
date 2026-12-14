namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>
/// The indexer sets no occurrence roles: a view's event handler (<c>press=".onPress"</c>) is registered, not called, and controller
/// scripts are scanned for string arguments only (no call sites, no <c>new</c>). The snapshot project has all of those.
/// </summary>
public class OccurrenceRoleTests
{
    [Test]
    public async Task NoOccurrenceCarriesARole()
    {
        var index = TestSupport.IndexDirectory(Path.Combine(TestSupport.TestData, "snapshots", "input", "shop"));
        var occurrences = index.Documents.SelectMany(d => d.Occurrences).ToList();
        await Assert.That(occurrences.Count).IsGreaterThan(0);
        await Assert.That(occurrences.Where(o => o.OccurrenceRoles != 0).Select(o => o.Symbol)).IsEmpty();
        await Assert.That(occurrences.Where(o => (o.SymbolRoles & (int)(SymbolRole.ReadAccess | SymbolRole.WriteAccess)) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
