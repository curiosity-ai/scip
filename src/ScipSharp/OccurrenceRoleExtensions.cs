namespace ScipSharp;

/// <summary>
/// Reads and writes <see cref="Occurrence.OccurrenceRoles"/>, the ScipSharp extension that tells what the reference at an occurrence
/// does (calls, instantiates, raises, …): a bitset of <see cref="OccurrenceRole"/>s in a field of its own (1000), beside upstream's
/// <see cref="Occurrence.SymbolRoles"/>. An upstream reader skips the field; an occurrence with a role is still a reference (or a
/// definition) as <see cref="Occurrence.SymbolRoles"/> says, and <see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>
/// stay there.
/// </summary>
public static class OccurrenceRoleExtensions
{
    /// <summary>Whether <paramref name="roles"/> (an <see cref="Occurrence.OccurrenceRoles"/> value) has every bit of <paramref name="role"/>.</summary>
    public static bool Has(int roles, OccurrenceRole role) => role != OccurrenceRole.UnspecifiedOccurrenceRole && (roles & (int)role) == (int)role;

    /// <summary>Whether the occurrence has every bit of <paramref name="role"/>.</summary>
    public static bool Has(this Occurrence occurrence, OccurrenceRole role) => Has(occurrence.OccurrenceRoles, role);

    /// <summary>Adds <paramref name="role"/> to the occurrence's roles.</summary>
    public static Occurrence Add(this Occurrence occurrence, OccurrenceRole role)
    {
        occurrence.OccurrenceRoles |= (int)role;
        return occurrence;
    }

    /// <summary>The roles of <paramref name="roles"/>, one by one, in bit order.</summary>
    public static IEnumerable<OccurrenceRole> Each(int roles)
    {
        foreach (var role in Enum.GetValues<OccurrenceRole>())
        {
            if (Has(roles, role))
            {
                yield return role;
            }
        }
    }
}
