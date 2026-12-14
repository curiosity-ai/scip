namespace ScipSharp.Tests;

/// <summary>The <see cref="OccurrenceRoles"/> bits are the documented contract and stay clear of upstream's <see cref="SymbolRole"/> bits.</summary>
public class OccurrenceRolesTests
{
    [Test]
    public async Task TheBitsAreTheContract()
    {
        int[] bits = [OccurrenceRoles.Call, OccurrenceRoles.Instantiation, OccurrenceRoles.Raise, OccurrenceRoles.Catch, OccurrenceRoles.Submit, OccurrenceRoles.Include];
        await Assert.That(bits).IsEquivalentTo([1 << 16, 1 << 17, 1 << 18, 1 << 19, 1 << 20, 1 << 21]);
        await Assert.That(bits.Aggregate(0, (all, b) => all | b)).IsEqualTo(OccurrenceRoles.Mask);
    }

    [Test]
    public async Task TheBitsDoNotOverlapUpstreamRoles()
    {
        var upstream = Enum.GetValues<SymbolRole>().Aggregate(0, (all, r) => all | (int)r);
        await Assert.That(upstream & OccurrenceRoles.Mask).IsEqualTo(0);
    }

    [Test]
    public async Task HasNeedsEveryBit()
    {
        var occurrence = new Occurrence { SymbolRoles = OccurrenceRoles.Call | (int)SymbolRole.ReadAccess };
        await Assert.That(occurrence.Has(OccurrenceRoles.Call)).IsTrue();
        await Assert.That(occurrence.Has(OccurrenceRoles.Raise)).IsFalse();
        await Assert.That(OccurrenceRoles.Has(occurrence.SymbolRoles, OccurrenceRoles.Call | OccurrenceRoles.Raise)).IsFalse();
        await Assert.That(OccurrenceRoles.Has(occurrence.SymbolRoles, 0)).IsFalse();
        await Assert.That(SymbolRole.ReadAccess.Matches(occurrence)).IsTrue();
    }
}
