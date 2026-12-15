namespace ScipSharp.Indexer.Cobol.Tests;

/// <summary>
/// The access roles (<see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>) and the <see cref="OccurrenceRole"/>s
/// (<see cref="Occurrence.OccurrenceRoles"/>) the indexer sets: each test looks at the occurrences spanning exactly one name of a small generated project and checks which
/// bits they carry, and which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int ReadWrite = Read | Write;
    private const int Access = ReadWrite;

    private const string Main = """
        IDENTIFICATION DIVISION.
        PROGRAM-ID. MAINP.
        DATA DIVISION.
        WORKING-STORAGE SECTION.
        COPY WSBOOK.
        01  WS-A PIC 9(4).
        01  WS-B PIC 9(4).
        01  WS-C PIC 9(4).
        01  WS-R PIC 9(4).
        01  WS-TXT PIC X(20).
        01  WS-OUT PIC X(20).
        01  WS-PTR PIC 9(4).
        01  WS-CNT PIC 9(4).
        01  WS-PROG PIC X(8) VALUE 'SUBP'.
        01  WS-TAB.
            05 WS-ITEM PIC X OCCURS 10 INDEXED BY WS-IX.
        01  WS-FLAG PIC X.
            88 WS-DONE VALUE 'Y'.
        01  WS-RED REDEFINES WS-FLAG PIC X.
        PROCEDURE DIVISION.
        MAIN-PARA.
            MOVE WS-A TO WS-B
            MOVE WS-A TO WS-B WS-C
            COMPUTE WS-C = WS-A + WS-B
            ADD WS-A TO WS-B
            ADD WS-A TO WS-B GIVING WS-C
            SUBTRACT WS-A FROM WS-B
            MULTIPLY WS-A BY WS-B GIVING WS-C
            DIVIDE WS-A INTO WS-B GIVING WS-C REMAINDER WS-R
            INITIALIZE WS-TXT
            SET WS-DONE TO TRUE
            SET WS-IX UP BY WS-A
            SET WS-IX TO WS-A
            ACCEPT WS-TXT
            DISPLAY WS-TXT
            STRING WS-TXT DELIMITED BY SIZE INTO WS-OUT
                WITH POINTER WS-PTR
            UNSTRING WS-TXT DELIMITED BY ',' INTO WS-OUT COUNT IN WS-CNT
            INSPECT WS-TXT TALLYING WS-CNT FOR ALL 'A'
            INSPECT WS-OUT REPLACING ALL 'A' BY 'B'
            MOVE WS-ITEM (WS-A) TO WS-OUT
            IF WS-A > WS-B
                PERFORM SUB-PARA
            END-IF
            PERFORM SUB-PARA THRU SUB-END
            PERFORM WS-A TIMES
                CONTINUE
            END-PERFORM
            PERFORM VARYING WS-C FROM WS-A BY 1 UNTIL WS-C > WS-B
                CONTINUE
            END-PERFORM
            CALL 'SUBP' USING WS-A BY CONTENT WS-B RETURNING WS-R
            CALL WS-PROG
            CANCEL 'SUBP'
            EXEC SQL
                SELECT NAME INTO :WS-TXT FROM EMP WHERE ID = :WS-A
            END-EXEC
            EXEC CICS LINK PROGRAM('SUBP') COMMAREA(WS-TXT) END-EXEC
            EXEC CICS LOAD PROGRAM('SUBP') END-EXEC
            EXEC CICS READ FILE('F') INTO(WS-OUT) RIDFLD(WS-A) END-EXEC
            GO TO SUB-END.
        SUB-PARA.
            MOVE WS-WS TO WS-A.
        SUB-END.
            GOBACK.
        """;

    private const string Sub = """
        IDENTIFICATION DIVISION.
        PROGRAM-ID. SUBP.
        PROCEDURE DIVISION.
            GOBACK.
        """;

    private sealed record Indexed(Index Index, string Text);

    private static readonly Lazy<Indexed> Built = new(() =>
    {
        using var p = new TempProject(new()
        {
            ["MAINP.cbl"] = TempProject.Fixed(Main),
            ["SUBP.cbl"] = TempProject.Fixed(Sub),
            ["WSBOOK.cpy"] = TempProject.Fixed("01  WS-WS PIC X."),
        });
        return new Indexed(p.Index(), Main);
    });

    /// <summary>The references spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var doc = Built.Value.Index.Doc("MAINP.cbl");
        var rows = Built.Value.Text.Split('\n');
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

        column += 7; // TempProject.Fixed indents to column 8
        return [.. doc.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                             && r.End.Character == column + text.Length && !SymbolRole.Definition.Matches(o))];
    }

    private static async Task<Occurrence> Single(string line, string text, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0) =>
        await Assert.That((await Single(line, text, nth)).SymbolRoles & Access).IsEqualTo(expected);

    [Test]
    public async Task MoveReadsTheSourceAndWritesTheTargets()
    {
        await AssertAccess("MOVE WS-A TO WS-B", "WS-A", Read);
        await AssertAccess("MOVE WS-A TO WS-B", "WS-B", Write);
        await AssertAccess("MOVE WS-A TO WS-B WS-C", "WS-C", Write);
        await AssertAccess("COMPUTE WS-C = WS-A + WS-B", "WS-C", Write);
        await AssertAccess("COMPUTE WS-C = WS-A + WS-B", "WS-A", Read);
        await AssertAccess("COMPUTE WS-C = WS-A + WS-B", "WS-B", Read);
    }

    [Test]
    public async Task ArithmeticTargetsAreReadAndWrittenUnlessGiving()
    {
        await AssertAccess("ADD WS-A TO WS-B", "WS-A", Read);
        await AssertAccess("ADD WS-A TO WS-B", "WS-B", ReadWrite);
        await AssertAccess("ADD WS-A TO WS-B GIVING WS-C", "WS-B", Read);
        await AssertAccess("ADD WS-A TO WS-B GIVING WS-C", "WS-C", Write);
        await AssertAccess("SUBTRACT WS-A FROM WS-B", "WS-B", ReadWrite);
        await AssertAccess("MULTIPLY WS-A BY WS-B GIVING WS-C", "WS-B", Read);
        await AssertAccess("MULTIPLY WS-A BY WS-B GIVING WS-C", "WS-C", Write);
        await AssertAccess("DIVIDE WS-A INTO WS-B GIVING WS-C REMAINDER WS-R", "WS-B", Read);
        await AssertAccess("DIVIDE WS-A INTO WS-B GIVING WS-C REMAINDER WS-R", "WS-C", Write);
        await AssertAccess("DIVIDE WS-A INTO WS-B GIVING WS-C REMAINDER WS-R", "WS-R", Write);
    }

    [Test]
    public async Task OtherReceivingOperandsAreWritten()
    {
        await AssertAccess("INITIALIZE WS-TXT", "WS-TXT", Write);
        await AssertAccess("SET WS-DONE TO TRUE", "WS-DONE", Write);
        await AssertAccess("SET WS-IX UP BY WS-A", "WS-IX", ReadWrite);
        await AssertAccess("SET WS-IX UP BY WS-A", "WS-A", Read);
        await AssertAccess("SET WS-IX TO WS-A", "WS-IX", Write);
        await AssertAccess("ACCEPT WS-TXT", "WS-TXT", Write);
        await AssertAccess("DISPLAY WS-TXT", "WS-TXT", Read);
        await AssertAccess("STRING WS-TXT DELIMITED", "WS-TXT", Read);
        await AssertAccess("STRING WS-TXT DELIMITED", "WS-OUT", Write);
        await AssertAccess("WITH POINTER WS-PTR", "WS-PTR", ReadWrite);
        await AssertAccess("UNSTRING WS-TXT", "WS-TXT", Read);
        await AssertAccess("UNSTRING WS-TXT", "WS-OUT", Write);
        await AssertAccess("UNSTRING WS-TXT", "WS-CNT", Write);
        await AssertAccess("INSPECT WS-TXT TALLYING", "WS-TXT", Read);
        await AssertAccess("INSPECT WS-TXT TALLYING", "WS-CNT", ReadWrite);
        await AssertAccess("INSPECT WS-OUT REPLACING", "WS-OUT", ReadWrite);
        await AssertAccess("MOVE WS-ITEM (WS-A) TO WS-OUT", "WS-ITEM", Read);
        await AssertAccess("MOVE WS-ITEM (WS-A) TO WS-OUT", "WS-A", Read);
    }

    [Test]
    public async Task ConditionsLoopsAndCallsReadTheirOperands()
    {
        await AssertAccess("IF WS-A > WS-B", "WS-A", Read);
        await AssertAccess("IF WS-A > WS-B", "WS-B", Read);
        await AssertAccess("PERFORM WS-A TIMES", "WS-A", Read);
        await AssertAccess("PERFORM VARYING WS-C", "WS-C", ReadWrite);
        await AssertAccess("PERFORM VARYING WS-C", "WS-A", Read);
        await AssertAccess("PERFORM VARYING WS-C", "WS-C", Read, nth: 1);
        await AssertAccess("CALL WS-PROG", "WS-PROG", Read);
        // BY REFERENCE (the default) may be read or written by the callee: no access role
        await AssertAccess("CALL 'SUBP' USING", "WS-A", 0);
        await AssertAccess("CALL 'SUBP' USING", "WS-B", Read);
        await AssertAccess("CALL 'SUBP' USING", "WS-R", Write);
    }

    [Test]
    public async Task HostVariablesAndCicsOperands()
    {
        await AssertAccess("SELECT NAME INTO", "WS-TXT", Write);
        await AssertAccess("SELECT NAME INTO", "WS-A", Read);
        await AssertAccess("EXEC CICS READ", "WS-OUT", Write);
        // RIDFLD and COMMAREA can be changed by the command or the program linked to
        await AssertAccess("EXEC CICS READ", "WS-A", 0);
        await AssertAccess("EXEC CICS LINK", "WS-TXT", 0);
    }

    [Test]
    public async Task DeclarationsHaveNoAccess()
    {
        await AssertAccess("01  WS-RED REDEFINES WS-FLAG", "WS-FLAG", 0);
        var procedures = Built.Value.Index.Doc("MAINP.cbl").Occurrences
            .Where(o => o.Symbol.EndsWith("().", StringComparison.Ordinal) || o.Symbol.EndsWith('/')).ToList();
        await Assert.That(procedures).IsNotEmpty();
        await Assert.That(procedures.Where(o => (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    private static async Task AssertRoles(string line, string text, OccurrenceRole expected, int nth = 0) =>
        await Assert.That((OccurrenceRole)(await Single(line, text, nth)).OccurrenceRoles).IsEqualTo(expected);

    [Test]
    public async Task PerformedProceduresAreCalled()
    {
        await AssertRoles("    PERFORM SUB-PARA", "SUB-PARA", OccurrenceRole.Call);
        await AssertRoles("PERFORM SUB-PARA THRU SUB-END", "SUB-PARA", OccurrenceRole.Call);
        // the end of a THRU range and the target of GO TO are named, not called
        await AssertRoles("PERFORM SUB-PARA THRU SUB-END", "SUB-END", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("GO TO SUB-END.", "SUB-END", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task CalledAndLinkedProgramsAreCalled()
    {
        await AssertRoles("CALL 'SUBP' USING", "SUBP", OccurrenceRole.Call);
        await AssertRoles("EXEC CICS LINK", "SUBP", OccurrenceRole.Call);
        // CANCEL and CICS LOAD name the program without running it
        await AssertRoles("CANCEL 'SUBP'", "SUBP", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("EXEC CICS LOAD", "SUBP", OccurrenceRole.UnspecifiedOccurrenceRole);
        // the program in a data item is not known statically: the item is read, nothing is called
        await AssertRoles("CALL WS-PROG", "WS-PROG", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task CopiedCopybooksAreIncluded()
    {
        var copy = await Single("COPY WSBOOK.", "WSBOOK");
        await Assert.That(copy.Has(OccurrenceRole.Include)).IsTrue();
        await Assert.That(copy.SymbolRoles & Access).IsEqualTo(0);
    }

    [Test]
    public async Task DataAndDefinitionsCarryNoRole()
    {
        var occurrences = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).ToList();
        await Assert.That(occurrences.Where(o => SymbolRole.Definition.Matches(o) && o.OccurrenceRoles != 0).Select(o => o.Symbol)).IsEmpty();
        await AssertRoles("MOVE WS-A TO WS-B", "WS-A", OccurrenceRole.UnspecifiedOccurrenceRole);
    }
}
