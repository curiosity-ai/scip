namespace ScipSharp;

/// <summary>
/// Occurrence roles beyond upstream SCIP: a ScipSharp extension of the <see cref="SymbolRole"/> bit set that tells what a reference
/// does (calls, instantiates, raises, …). They are plain bits of <see cref="Occurrence.SymbolRoles"/> above the ones upstream defines
/// (<c>0x1</c>…<c>0x40</c>), so <c>scip.proto</c> is unchanged and a consumer that does not know them ignores them. An occurrence
/// that has one is still a reference (or a definition) as upstream defines it; <see cref="SymbolRole.ReadAccess"/> and
/// <see cref="SymbolRole.WriteAccess"/> keep their meaning.
/// </summary>
/// <remarks>Set by the ABAP indexer (<c>ScipSharp.Indexer.Abap</c>); other indexers may set them too.</remarks>
public static class OccurrenceRoles
{
    /// <summary>
    /// The occurrence is the callee at a call site: a method (<c>meth( )</c>, <c>CALL METHOD</c>), a function module
    /// (<c>CALL FUNCTION</c>), a form (<c>PERFORM</c>) or a macro. Never on a declaration or implementation of the callee.
    /// </summary>
    public const int Call = 1 << 16;

    /// <summary>The occurrence is the class an object is created of: <c>NEW zcl( )</c>, <c>CREATE OBJECT … TYPE zcl</c>.</summary>
    public const int Instantiation = 1 << 17;

    /// <summary>
    /// The occurrence is the exception class raised: <c>RAISE EXCEPTION TYPE zcx</c>, <c>RAISE EXCEPTION NEW zcx( )</c>,
    /// <c>THROW zcx( )</c>. The <c>RAISING</c> clause of a signature declares, it does not raise.
    /// </summary>
    public const int Raise = 1 << 18;

    /// <summary>The occurrence is an exception class caught: <c>CATCH zcx_a zcx_b INTO …</c>.</summary>
    public const int Catch = 1 << 19;

    /// <summary>The occurrence is the program started: <c>SUBMIT prog</c>.</summary>
    public const int Submit = 1 << 20;

    /// <summary>The occurrence is the include program inserted: <c>INCLUDE zinc</c>.</summary>
    public const int Include = 1 << 21;

    /// <summary>All the bits of this class (16 to 21).</summary>
    public const int Mask = Call | Instantiation | Raise | Catch | Submit | Include;

    /// <summary>Whether <paramref name="roles"/> (an <see cref="Occurrence.SymbolRoles"/> value) has every bit of <paramref name="role"/>.</summary>
    public static bool Has(int roles, int role) => role != 0 && (roles & role) == role;

    /// <summary>Whether the occurrence has every bit of <paramref name="role"/>.</summary>
    public static bool Has(this Occurrence occurrence, int role) => Has(occurrence.SymbolRoles, role);
}
