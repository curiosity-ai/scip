namespace ScipSharp.Indexer.Pli.Tests;

/// <summary>
/// The access roles (<see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>) and the <see cref="OccurrenceRole"/>s
/// (<see cref="Occurrence.OccurrenceRoles"/>) the indexer sets: each test looks at the reference spanning exactly one name of a small
/// program and checks which roles it carries, and which references must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private const string Source = """
        MAINP: PROC OPTIONS(MAIN);
          DCL (A, B, C) FIXED BIN(31);
          DCL S CHAR(10);
          DCL HNAME CHAR(10);
          DCL HID FIXED BIN(31);
          DCL T(10) FIXED BIN(31);
          DCL I FIXED BIN(31);
          DCL OOPS CONDITION;
          DCL EXTP ENTRY(FIXED BIN(31)) EXTERNAL;
          ON CONDITION(OOPS) PUT SKIP LIST('oops');
          A = B + C;
          A += B;
          T(I) = A;
          SUBSTR(S, 1, 2) = 'xy';
          IF A > B THEN CALL WORK(C);
          DO I = 1 TO A;
          END;
          C = TWICE(A);
          CALL EXTP(B);
          CALL WORK;
          ENTRYVAR = TWICE;
          SIGNAL CONDITION(OOPS);
          EXEC SQL SELECT NAME INTO :HNAME FROM EMP WHERE ID = :HID;
        WORK: PROC(X);
          DCL X FIXED BIN(31);
          X = 0;
        END WORK;
        TWICE: PROC(Y) RETURNS(FIXED BIN(31));
          DCL Y FIXED BIN(31);
          RETURN(Y * 2);
        END TWICE;
        END MAINP;
        """;

    private static readonly Lazy<Index> Built = new(() => TestHelpers.IndexSource(Source));

    /// <summary>The references spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var rows = Source.Split('\n');
        var row = Array.FindIndex(rows, r => r.Contains(line, StringComparison.Ordinal));
        if (row < 0)
        {
            throw new InvalidOperationException($"no line with '{line}'");
        }

        var column = -1;
        for (var i = 0; i <= nth; i++)
        {
            column = rows[row].IndexOf(text, column + 1, StringComparison.Ordinal);
        }

        if (column < 0)
        {
            throw new InvalidOperationException($"no '{text}' on '{line}'");
        }

        return [.. Built.Value.Documents.Single().Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row
            && r.Start.Character == column && r.End.Character == column + text.Length && !SymbolRole.Definition.Matches(o))];
    }

    private static async Task<Occurrence> Single(string line, string text, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0) =>
        await Assert.That((await Single(line, text, nth)).SymbolRoles & Access).IsEqualTo(expected);

    private static async Task AssertRole(string line, string text, OccurrenceRole expected, int nth = 0) =>
        await Assert.That((OccurrenceRole)(await Single(line, text, nth)).OccurrenceRoles).IsEqualTo(expected);

    [Test]
    public async Task AssignmentsWriteTheTargetAndReadTheValue()
    {
        await AssertAccess("A = B + C;", "A", Write);
        await AssertAccess("A = B + C;", "B", Read);
        await AssertAccess("A = B + C;", "C", Read);
        await AssertAccess("A += B;", "A", Read | Write);
        await AssertAccess("T(I) = A;", "T", Write);
        await AssertAccess("T(I) = A;", "I", Read);
        await AssertAccess("X = 0;", "X", Write);
        await AssertAccess("RETURN(Y * 2);", "Y", Read);
    }

    [Test]
    public async Task ConditionsAndLoopBoundsAreRead()
    {
        await AssertAccess("IF A > B THEN", "A", Read);
        await AssertAccess("DO I = 1 TO A;", "I", Write);
        await AssertAccess("DO I = 1 TO A;", "A", Read);
    }

    [Test]
    public async Task ArgumentsOfProceduresAndPseudovariablesHaveNoAccess()
    {
        // passed by reference: the procedure may read or write them
        await AssertAccess("IF A > B THEN CALL WORK(C);", "C", 0, nth: 1);
        await AssertAccess("C = TWICE(A);", "A", 0);
        await AssertAccess("CALL EXTP(B);", "B", 0);
        // SUBSTR(S, …) = … writes part of S; the builtin itself is no data
        await AssertAccess("SUBSTR(S, 1, 2)", "S", 0, nth: 2);
        await AssertAccess("SUBSTR(S, 1, 2)", "SUBSTR", 0);
    }

    [Test]
    public async Task CallsAndFunctionReferencesAreCalls()
    {
        await AssertRole("IF A > B THEN CALL WORK(C);", "WORK", OccurrenceRole.Call);
        await AssertRole("  CALL WORK;", "WORK", OccurrenceRole.Call);
        await AssertRole("C = TWICE(A);", "TWICE", OccurrenceRole.Call);
        await AssertRole("CALL EXTP(B);", "EXTP", OccurrenceRole.Call);
        await AssertAccess("C = TWICE(A);", "TWICE", 0);
    }

    [Test]
    public async Task EntryValuesAndDeclarationsAreNotCalls()
    {
        // an entry named without arguments is a value (assigned, passed), not a call
        await AssertRole("ENTRYVAR = TWICE;", "TWICE", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRole("END WORK;", "WORK", OccurrenceRole.UnspecifiedOccurrenceRole);
        var definitions = Built.Value.Documents.Single().Occurrences.Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task SignalRaisesAndOnCatchesADeclaredCondition()
    {
        await AssertRole("SIGNAL CONDITION(OOPS);", "OOPS", OccurrenceRole.Raise);
        await AssertRole("ON CONDITION(OOPS)", "OOPS", OccurrenceRole.Catch);
        await AssertAccess("ON CONDITION(OOPS)", "OOPS", 0);
    }

    [Test]
    public async Task HostVariables()
    {
        await AssertAccess("EXEC SQL SELECT", "HNAME", Write);
        await AssertAccess("EXEC SQL SELECT", "HID", Read);
    }
}
