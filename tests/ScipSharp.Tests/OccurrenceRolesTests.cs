using Google.Protobuf;

namespace ScipSharp.Tests;

/// <summary><see cref="Occurrence.OccurrenceRoles"/> is a field of its own: its values are the contract, and it leaves <see cref="Occurrence.SymbolRoles"/> alone.</summary>
public class OccurrenceRolesTests
{
    [Test]
    public async Task TheValuesAreTheContract()
    {
        int[] values = [(int)OccurrenceRole.Call, (int)OccurrenceRole.Instantiation, (int)OccurrenceRole.Raise, (int)OccurrenceRole.Catch, (int)OccurrenceRole.Submit, (int)OccurrenceRole.Include];
        await Assert.That(values).IsEquivalentTo([0x1, 0x2, 0x4, 0x8, 0x10, 0x20]);
    }

    [Test]
    public async Task TheFieldIsNumber1000()
    {
        await Assert.That(Occurrence.Descriptor.FindFieldByName("occurrence_roles").FieldNumber).IsEqualTo(1000);
    }

    [Test]
    public async Task HasNeedsEveryBit()
    {
        var occurrence = new Occurrence { SymbolRoles = (int)SymbolRole.ReadAccess }.Add(OccurrenceRole.Call);
        await Assert.That(occurrence.Has(OccurrenceRole.Call)).IsTrue();
        await Assert.That(occurrence.Has(OccurrenceRole.Raise)).IsFalse();
        await Assert.That(OccurrenceRoleExtensions.Has(occurrence.OccurrenceRoles, OccurrenceRole.Call | OccurrenceRole.Raise)).IsFalse();
        await Assert.That(OccurrenceRoleExtensions.Has(occurrence.OccurrenceRoles, OccurrenceRole.UnspecifiedOccurrenceRole)).IsFalse();
        await Assert.That(occurrence.SymbolRoles).IsEqualTo((int)SymbolRole.ReadAccess);
        await Assert.That(OccurrenceRoleExtensions.Each((int)(OccurrenceRole.Raise | OccurrenceRole.Instantiation))).IsEquivalentTo([OccurrenceRole.Instantiation, OccurrenceRole.Raise]);
    }

    [Test]
    public async Task ItSurvivesTheWireAndUpstreamReadersSkipIt()
    {
        var occurrence = new Occurrence { Symbol = "s", SymbolRoles = (int)SymbolRole.ReadAccess, OccurrenceRoles = (int)OccurrenceRole.Catch };
        var read = Occurrence.Parser.ParseFrom(occurrence.ToByteArray());
        await Assert.That(read.OccurrenceRoles).IsEqualTo((int)OccurrenceRole.Catch);
        await Assert.That(read.SymbolRoles).IsEqualTo((int)SymbolRole.ReadAccess);
    }
}
