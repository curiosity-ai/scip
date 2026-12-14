using System.Text;
using ScipSharp.Cli.Linting;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Dynamic ABAP whose names are known statically (literals, constants, variables assigned a literal once): each test indexes a
/// small generated project and checks the symbol at the exact range of a name (inside the quotes of a literal, or the
/// identifier holding it). testdata/dynamic is the fixture with golden snapshots.
/// </summary>
public class DynamicTests
{
    private const string Package = "scip-abap abap p . ";
    private const string External = "scip-abap abap . . ";

    private const string ProgXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_PROG" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values><PROGDIR><NAME>$NAME</NAME><SUBC>$SUBC</SUBC></PROGDIR></asx:values></asx:abap></abapGit>
        """;

    private const string TablXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_TABL" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD02V>
            <TABNAME>ZTAB</TABNAME>
            <DDLANGUAGE>E</DDLANGUAGE>
            <TABCLASS>TRANSP</TABCLASS>
            <DDTEXT>test</DDTEXT>
            <CONTFLAG>A</CONTFLAG>
            <EXCLASS>1</EXCLASS>
           </DD02V>
           <DD03P_TABLE>
            <DD03P>
             <FIELDNAME>F1</FIELDNAME>
             <KEYFLAG>X</KEYFLAG>
             <ADMINFIELD>0</ADMINFIELD>
             <INTTYPE>g</INTTYPE>
             <INTLEN>000008</INTLEN>
             <DATATYPE>STRG</DATATYPE>
             <MASK>  STRGS</MASK>
            </DD03P>
            <DD03P>
             <FIELDNAME>F2</FIELDNAME>
             <ADMINFIELD>0</ADMINFIELD>
             <INTTYPE>g</INTTYPE>
             <INTLEN>000008</INTLEN>
             <DATATYPE>STRG</DATATYPE>
             <MASK>  STRGS</MASK>
            </DD03P>
           </DD03P_TABLE>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Base = """
        CLASS zcl_b DEFINITION PUBLIC CREATE PUBLIC.
          PUBLIC SECTION.
            METHODS bm.
            CLASS-DATA gb TYPE i.
        ENDCLASS.
        CLASS zcl_b IMPLEMENTATION.
          METHOD bm.
          ENDMETHOD.
        ENDCLASS.
        """;

    private const string Intf = """
        INTERFACE zif_t PUBLIC.
          CONSTANTS c TYPE string VALUE 'ZCL_T'.
          CONSTANTS: BEGIN OF names,
                       cls TYPE string VALUE 'ZCL_T',
                       tab TYPE string VALUE 'ZTAB',
                     END OF names.
          TYPES ty TYPE i.
          METHODS m.
        ENDINTERFACE.
        """;

    private const string Target = """
        CLASS zcl_t DEFINITION PUBLIC INHERITING FROM zcl_b CREATE PUBLIC.
          PUBLIC SECTION.
            INTERFACES zif_t.
            TYPES: BEGIN OF ty_row,
                     f TYPE i,
                     BEGIN OF sub,
                       x TYPE i,
                     END OF sub,
                   END OF ty_row.
            CONSTANTS c_meth TYPE string VALUE 'MAKE'.
            CLASS-METHODS make.
            METHODS run.
            DATA mv TYPE i.
            CLASS-DATA gs TYPE ty_row.
        ENDCLASS.
        CLASS zcl_t IMPLEMENTATION.
          METHOD make.
          ENDMETHOD.
          METHOD run.
            CALL METHOD ('BM').
            CALL METHOD (c_meth).
          ENDMETHOD.
          METHOD zif_t~m.
          ENDMETHOD.
        ENDCLASS.
        """;

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    /// <summary>Indexes zcl_b, zif_t, zcl_t, the table ztab and the given programs (a name starting with "zinc" is an include).</summary>
    private static Indexed Run(params (string Name, string Source)[] programs)
    {
        var files = new List<(string Name, string Text)>
        {
            ("zcl_b.clas.abap", Base), ("zif_t.intf.abap", Intf), ("zcl_t.clas.abap", Target), ("ztab.tabl.xml", TablXml),
        };
        foreach (var (name, source) in programs)
        {
            files.Add((name + ".prog.abap", source));
            files.Add((name + ".prog.xml", ProgXml.Replace("$NAME", name.ToUpperInvariant(), StringComparison.Ordinal)
                .Replace("$SUBC", name.StartsWith("zinc", StringComparison.Ordinal) ? "I" : "1", StringComparison.Ordinal)));
        }

        var root = Path.Combine(Path.GetTempPath(), "scip-abap-dynamic-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        try
        {
            foreach (var (name, text) in files)
            {
                File.WriteAllText(Path.Combine(root, "src", name), text);
            }

            return new Indexed(IndexerTests.Build(root, new AbapIndexerSettings(PackageName: "p")), files.ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static Indexed Program(string source) => Run(("zp", source));

    /// <summary>The symbols of the occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the line containing <paramref name="line"/>.</summary>
    private static List<string> At(Indexed index, string line, string text, int nth = 0, string file = "zp.prog.abap")
    {
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var rows = index.Sources[file].Split('\n');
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

        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                                  && r.End.Line == row && r.End.Character == column + text.Length).Select(o => o.Symbol)];
    }

    /// <summary>The symbols of all occurrences starting on the line containing <paramref name="line"/>.</summary>
    private static List<string> OnLine(Indexed index, string line, string file = "zp.prog.abap")
    {
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var row = Array.FindIndex(index.Sources[file].Split('\n'), r => r.Contains(line, StringComparison.Ordinal));
        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row).Select(o => o.Symbol)];
    }

    /// <summary>No occurrence starts at a quote of the line: every range of a literal excludes its quotes.</summary>
    private static async Task AssertNoQuoteRanges(Indexed index, string line, string file = "zp.prog.abap")
    {
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var rows = index.Sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.Contains(line, StringComparison.Ordinal));
        foreach (var o in document.Occurrences)
        {
            if (o.TryGetSourceRange(out var r) && r.Start.Line == row)
            {
                await Assert.That(rows[row][r.Start.Character]).IsNotEqualTo('\'');
                await Assert.That(rows[row][r.End.Character - 1]).IsNotEqualTo('\'');
            }
        }
    }

    private static async Task AssertRefers(Indexed index, string line, string text, string symbol, int nth = 0, string file = "zp.prog.abap") =>
        await Assert.That(At(index, line, text, nth, file)).Contains(symbol.StartsWith("scip-abap", StringComparison.Ordinal) ? symbol : Package + symbol);

    private static async Task AssertNoTarget(Indexed index, string line, params string[] symbols)
    {
        var found = OnLine(index, line);
        foreach (var s in symbols)
        {
            await Assert.That(found).DoesNotContain(s.StartsWith("scip-abap", StringComparison.Ordinal) ? s : Package + s);
        }
    }

    // ------------------------------------------------------------------ the fixture
    private static string Fixture => Path.Combine(AppContext.BaseDirectory, "testdata", "dynamic");

    private static string SourceGoldens([System.Runtime.CompilerServices.CallerFilePath] string path = "") =>
        Path.Combine(Path.GetDirectoryName(path)!, "testdata", "dynamic-snapshots");

    private static readonly Lazy<Index> Built = new(() => IndexerTests.Build(Fixture));

    public static IEnumerable<string> Documents() =>
        Directory.EnumerateFiles(Path.Combine(Fixture, "src"), "*", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(Fixture, p).Replace(Path.DirectorySeparatorChar, '/')).Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Documents))]
    public async Task MatchesGoldenSnapshot(string relativePath)
    {
        var golden = Path.Combine(SourceGoldens(), relativePath);
        var doc = Built.Value.Documents.SingleOrDefault(d => d.RelativePath == relativePath)?.Clone();
        var update = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";
        if (doc == null)
        {
            if (update && File.Exists(golden))
            {
                File.Delete(golden);
            }

            await Assert.That(File.Exists(Path.Combine(Fixture + "-snapshots", relativePath))).IsFalse();
            return;
        }

        var actual = SnapshotFormatter.FormatSnapshot(doc, "*", SymbolFormatter.Verbose, Path.Combine(Fixture, relativePath));
        await Assert.That(actual.Errors).IsEmpty();
        if (update)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(golden)!);
            await File.WriteAllTextAsync(golden, actual.Text);
        }

        var expected = await File.ReadAllTextAsync(update ? golden : Path.Combine(Fixture + "-snapshots", relativePath));
        await Assert.That(actual.Text).IsEqualTo(expected);
    }

    [Test]
    public async Task FixtureIsLintClean() =>
        await Assert.That(IndexLinter.Lint(Built.Value).Select(d => d.ToString()).ToList()).IsEmpty();

    // ------------------------------------------------------------------ literals
    [Test]
    public async Task CreateObjectLinksTheClassInsideTheQuotes()
    {
        var index = Program("""
            REPORT zp.
            CLASS lcl DEFINITION.
            ENDCLASS.
            DATA lo TYPE REF TO object.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE ('ZCL_T').
              CREATE OBJECT lo TYPE (` zcl_t `).
              CREATE OBJECT lo TYPE ('LCL').
              CREATE OBJECT lo TYPE ('\CLASS=ZCL_T').
              CREATE OBJECT lo TYPE ('CL_SALV_TABLE').
            """);
        await AssertRefers(index, "TYPE ('ZCL_T')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "TYPE (` zcl_t `)", "zcl_t", "ZCL_T#");
        await AssertRefers(index, "TYPE ('LCL')", "LCL", "ZP/LCL#");
        await AssertRefers(index, "TYPE ('\\CLASS=ZCL_T')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "TYPE ('CL_SALV_TABLE')", "CL_SALV_TABLE", External + "CL_SALV_TABLE#");
        await AssertNoQuoteRanges(index, "TYPE ('ZCL_T')");
        await AssertNoQuoteRanges(index, "TYPE ('\\CLASS=ZCL_T')");
    }

    [Test]
    public async Task CallMethodLinksClassAndMethod()
    {
        var index = Program("""
            REPORT zp.
            DATA lo TYPE REF TO zcl_t.
            DATA li TYPE REF TO zif_t.
            START-OF-SELECTION.
              CALL METHOD ('ZCL_T')=>('MAKE').
              CALL METHOD zcl_t=>('make').
              CALL METHOD ('ZCL_T')=>make.
              CALL METHOD lo->('RUN').
              CALL METHOD lo->('BM').
              CALL METHOD lo->('ZIF_T~M').
              CALL METHOD li->('M').
              CALL METHOD ('CL_GUI_FRONTEND_SERVICES')=>('FILE_OPEN_DIALOG').
              CALL METHOD ('ZCL_T')=>('NOPE').
            """);
        await AssertRefers(index, "('ZCL_T')=>('MAKE')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "('ZCL_T')=>('MAKE')", "MAKE", "ZCL_T#MAKE().");
        await AssertRefers(index, "zcl_t=>('make')", "make", "ZCL_T#MAKE().");
        await AssertRefers(index, "('ZCL_T')=>make.", "make", "ZCL_T#MAKE().");
        await AssertRefers(index, "lo->('RUN')", "RUN", "ZCL_T#RUN().");
        await AssertRefers(index, "lo->('BM')", "BM", "ZCL_B#BM().");
        await AssertRefers(index, "lo->('ZIF_T~M')", "ZIF_T", "ZIF_T#");
        await AssertRefers(index, "lo->('ZIF_T~M')", "M", "ZIF_T#M().", nth: 1);
        await AssertRefers(index, "li->('M')", "M", "ZIF_T#M().", nth: 1);
        await AssertRefers(index, "FILE_OPEN_DIALOG", "FILE_OPEN_DIALOG", External + "CL_GUI_FRONTEND_SERVICES#FILE_OPEN_DIALOG().");
        await AssertRefers(index, "('NOPE')", "ZCL_T", "ZCL_T#");
        await Assert.That(At(index, "('NOPE')", "NOPE")).IsEmpty();
    }

    [Test]
    public async Task CallMethodInTheClassItselfUsesItsMethodsAndConstants()
    {
        var index = Program("REPORT zp.");
        await AssertRefers(index, "CALL METHOD ('BM')", "BM", "ZCL_B#BM().", file: "zcl_t.clas.abap");
        await AssertRefers(index, "CALL METHOD (c_meth)", "c_meth", "ZCL_T#C_METH.", file: "zcl_t.clas.abap");
        await AssertRefers(index, "CALL METHOD (c_meth)", "c_meth", "ZCL_T#MAKE().", file: "zcl_t.clas.abap");
    }

    [Test]
    public async Task CreateDataLinksTypesAndTheirComponents()
    {
        var index = Program("""
            REPORT zp.
            TYPES: BEGIN OF ty_local,
                     id TYPE i,
                   END OF ty_local.
            DATA lr TYPE REF TO data.
            DATA ls TYPE zcl_t=>ty_row.
            START-OF-SELECTION.
              CREATE DATA lr TYPE ('ZCL_T=>TY_ROW').
              CREATE DATA lr TYPE ('ZCL_T=>TY_ROW-SUB-X').
              CREATE DATA lr TYPE TABLE OF ('ZTAB').
              CREATE DATA lr TYPE REF TO ('ZCL_T').
              CREATE DATA lr TYPE ('ztab-f2').
              CREATE DATA lr TYPE ('\TYPE=ZTAB').
              CREATE DATA lr TYPE ('TY_LOCAL-ID').
              CREATE DATA lr TYPE ('ZIF_T=>TY').
              CREATE DATA lr TYPE ('BAPIRET2-MESSAGE').
              CREATE DATA lr LIKE ('LS-SUB').
              CREATE DATA lr TYPE ('STRING').
              CREATE DATA lr TYPE ('\CLASS=ZCL_T\TYPE=TY_ROW').
            """);
        await AssertRefers(index, "TYPE ('ZCL_T=>TY_ROW')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "TYPE ('ZCL_T=>TY_ROW')", "TY_ROW", "ZCL_T#TY_ROW#");
        await AssertRefers(index, "TY_ROW-SUB-X", "SUB", "ZCL_T#TY_ROW#SUB.");
        await AssertRefers(index, "TY_ROW-SUB-X", "X", "ZCL_T#TY_ROW#SUB.X.");
        await AssertRefers(index, "TABLE OF ('ZTAB')", "ZTAB", "ZTAB#");
        await AssertRefers(index, "REF TO ('ZCL_T')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "('ztab-f2')", "ztab", "ZTAB#");
        await AssertRefers(index, "('ztab-f2')", "f2", "ZTAB#F2.");
        await AssertRefers(index, "\\TYPE=ZTAB", "ZTAB", "ZTAB#");
        await AssertRefers(index, "('TY_LOCAL-ID')", "TY_LOCAL", "ZP/TY_LOCAL#");
        await AssertRefers(index, "('TY_LOCAL-ID')", "ID", "ZP/TY_LOCAL#ID.");
        await AssertRefers(index, "('ZIF_T=>TY')", "TY", "ZIF_T#TY#", nth: 1);
        await AssertRefers(index, "BAPIRET2-MESSAGE", "BAPIRET2", External + "BAPIRET2#");
        await AssertRefers(index, "BAPIRET2-MESSAGE", "MESSAGE", External + "BAPIRET2#MESSAGE.");
        await AssertRefers(index, "LIKE ('LS-SUB')", "LS", "ZP/LS.");
        await AssertRefers(index, "LIKE ('LS-SUB')", "SUB", "ZCL_T#TY_ROW#SUB.");
        await Assert.That(OnLine(index, "TYPE ('STRING')")).DoesNotContain(External + "STRING#");
        await AssertRefers(index, "\\TYPE=TY_ROW", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "\\TYPE=TY_ROW", "TY_ROW", "ZCL_T#TY_ROW#");
        await AssertNoQuoteRanges(index, "TYPE ('ZCL_T=>TY_ROW')");
    }

    [Test]
    public async Task AssignLinksDataObjectsAttributesAndComponents()
    {
        var index = Run(("zp", """
            REPORT zp.
            DATA ls TYPE zcl_t=>ty_row.
            DATA ls_db TYPE ztab.
            DATA lo TYPE REF TO zcl_t.
            DATA lr TYPE REF TO data.
            DATA gv TYPE i.
            FIELD-SYMBOLS <fs> TYPE any.
            START-OF-SELECTION.
              ASSIGN ('ZCL_T=>GS-SUB-X') TO <fs>.
              ASSIGN ('GV') TO <fs>.
              ASSIGN ('(ZQ)GQ') TO <fs>.
              ASSIGN ('ZCL_T')=>('GS') TO <fs>.
              ASSIGN zcl_t=>('GB') TO <fs>.
              ASSIGN lo->('MV') TO <fs>.
              ASSIGN COMPONENT 'F' OF STRUCTURE ls TO <fs>.
              ASSIGN COMPONENT 'F1' OF STRUCTURE ls_db TO <fs>.
              ASSIGN COMPONENT 'NOPE' OF STRUCTURE ls TO <fs>.
              ASSIGN ('NOPE') TO <fs>.
              ASSIGN lr->* TO <fs> CASTING TYPE ('ZCL_T=>TY_ROW').
              ASSIGN ls-('SUB') TO <fs>.
              ASSIGN lo->('ZIF_T~C') TO <fs>.
            """), ("zq", "REPORT zq.\nDATA gq TYPE i."));
        await AssertRefers(index, "('ZCL_T=>GS-SUB-X')", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "('ZCL_T=>GS-SUB-X')", "GS", "ZCL_T#GS.");
        await AssertRefers(index, "('ZCL_T=>GS-SUB-X')", "SUB", "ZCL_T#TY_ROW#SUB.");
        await AssertRefers(index, "('ZCL_T=>GS-SUB-X')", "X", "ZCL_T#TY_ROW#SUB.X.");
        await AssertRefers(index, "('GV')", "GV", "ZP/GV.");
        await AssertRefers(index, "('(ZQ)GQ')", "ZQ", "ZQ/");
        await AssertRefers(index, "('(ZQ)GQ')", "GQ", "ZQ/GQ.");
        await AssertRefers(index, "('ZCL_T')=>('GS')", "GS", "ZCL_T#GS.");
        await AssertRefers(index, "zcl_t=>('GB')", "zcl_t", "ZCL_T#");
        await AssertRefers(index, "zcl_t=>('GB')", "GB", "ZCL_B#GB.");
        await AssertRefers(index, "lo->('MV')", "MV", "ZCL_T#MV.");
        await AssertRefers(index, "COMPONENT 'F' OF", "F", "ZCL_T#TY_ROW#F.");
        await AssertRefers(index, "COMPONENT 'F1' OF", "F1", "ZTAB#F1.");
        await AssertRefers(index, "CASTING TYPE", "TY_ROW", "ZCL_T#TY_ROW#");
        await AssertRefers(index, "ls-('SUB')", "SUB", "ZCL_T#TY_ROW#SUB.");
        await AssertRefers(index, "lo->('ZIF_T~C')", "ZIF_T", "ZIF_T#");
        await AssertRefers(index, "lo->('ZIF_T~C')", "C", "ZIF_T#C.");
        await Assert.That(At(index, "'NOPE' OF", "NOPE")).IsEmpty();
        await Assert.That(At(index, "ASSIGN ('NOPE')", "NOPE")).IsEmpty();
        await AssertNoQuoteRanges(index, "('ZCL_T=>GS-SUB-X')");
    }

    [Test]
    public async Task DatabaseTablesAndSingleFieldNamesAreLinked()
    {
        var index = Program("""
            REPORT zp.
            DATA ls TYPE ztab.
            DATA lv TYPE string.
            DATA lt TYPE STANDARD TABLE OF ztab WITH DEFAULT KEY.
            START-OF-SELECTION.
              SELECT * FROM ('ZTAB') INTO TABLE @lt.
              SELECT SINGLE ('F1') FROM ztab INTO @lv.
              SELECT SINGLE ('F1, F2') FROM ztab INTO @ls.
              UPDATE ('ZTAB') FROM ls.
              INSERT ('ZTAB') FROM ls.
              MODIFY ('ZTAB') FROM ls.
              DELETE FROM ('ZTAB') WHERE f1 = 'x'.
              SELECT * FROM ('MARA') INTO TABLE @DATA(lt_mara).
              SELECT * FROM ('ZTAB AS t') INTO TABLE @lt.
              SELECT * FROM ztab INTO TABLE @lt ORDER BY ('F2').
            """);
        await AssertRefers(index, "FROM ('ZTAB') INTO", "ZTAB", "ZTAB#");
        await AssertRefers(index, "SELECT SINGLE ('F1') FROM", "F1", "ZTAB#F1.");
        await Assert.That(OnLine(index, "('F1, F2')")).DoesNotContain(Package + "ZTAB#F1.");
        await AssertRefers(index, "UPDATE ('ZTAB')", "ZTAB", "ZTAB#");
        await AssertRefers(index, "INSERT ('ZTAB')", "ZTAB", "ZTAB#");
        await AssertRefers(index, "MODIFY ('ZTAB')", "ZTAB", "ZTAB#");
        await AssertRefers(index, "DELETE FROM ('ZTAB')", "ZTAB", "ZTAB#");
        await AssertRefers(index, "('MARA')", "MARA", External + "MARA#");
        await Assert.That(OnLine(index, "('ZTAB AS t')")).DoesNotContain(Package + "ZTAB#");
        await AssertRefers(index, "ORDER BY ('F2')", "F2", "ZTAB#F2.");
    }

    [Test]
    public async Task SubmitAndPerformLinkProgramsAndForms()
    {
        var index = Run(("zp", """
            REPORT zp.
            CONSTANTS lc_prog TYPE string VALUE 'ZQ'.
            DATA lv TYPE string.
            START-OF-SELECTION.
              SUBMIT ('ZQ') AND RETURN.
              SUBMIT (lc_prog) AND RETURN.
              PERFORM show IN PROGRAM zq.
              PERFORM show(zq).
              PERFORM ('SHOW') IN PROGRAM ('ZQ').
              PERFORM (lv) IN PROGRAM zq IF FOUND.
              PERFORM show IN PROGRAM (lc_prog) IF FOUND.
              PERFORM other IN PROGRAM zext IF FOUND.
              PERFORM ('MINE').
              lv = 'a'.
              lv = 'b'.
            FORM mine.
            ENDFORM.
            """), ("zq", "REPORT zq.\nFORM show.\nENDFORM."));
        await AssertRefers(index, "SUBMIT ('ZQ')", "ZQ", "ZQ/");
        await AssertRefers(index, "SUBMIT (lc_prog)", "lc_prog", "ZP/LC_PROG.");
        await AssertRefers(index, "SUBMIT (lc_prog)", "lc_prog", "ZQ/");
        await AssertRefers(index, "PERFORM show IN PROGRAM zq.", "show", "ZQ/SHOW().");
        await AssertRefers(index, "PERFORM show IN PROGRAM zq.", "zq", "ZQ/");
        await AssertRefers(index, "PERFORM show(zq)", "show", "ZQ/SHOW().");
        await AssertRefers(index, "PERFORM show(zq)", "zq", "ZQ/");
        await AssertRefers(index, "('SHOW') IN PROGRAM ('ZQ')", "SHOW", "ZQ/SHOW().");
        await AssertRefers(index, "('SHOW') IN PROGRAM ('ZQ')", "ZQ", "ZQ/");
        await AssertRefers(index, "PERFORM (lv)", "lv", "ZP/LV.");
        await AssertRefers(index, "PERFORM (lv)", "zq", "ZQ/");
        await AssertRefers(index, "(lc_prog) IF FOUND", "show", "ZQ/SHOW().");
        await AssertRefers(index, "PERFORM other", "other", External + "ZEXT/OTHER().");
        await AssertRefers(index, "PERFORM other", "zext", External + "ZEXT/");
        await AssertRefers(index, "PERFORM ('MINE')", "MINE", "ZP/MINE().");
        var roles = index.Index.Documents.Single(d => d.RelativePath == "src/zp.prog.abap").Occurrences
            .Where(o => o.Symbol == Package + "ZQ/").Select(o => o.SymbolRoles).ToList();
        await Assert.That(roles.Count).IsGreaterThanOrEqualTo(6);
        await Assert.That(roles.All(r => (r & ~OccurrenceRoles.Mask) == (int)SymbolRole.Import)).IsTrue();
        // the program SUBMIT starts is submitted; the program of PERFORM … IN PROGRAM is only imported
        await Assert.That(roles.Count(r => r == ((int)SymbolRole.Import | OccurrenceRoles.Submit))).IsEqualTo(2);
        await Assert.That(roles.Count(r => r == (int)SymbolRole.Import)).IsEqualTo(roles.Count - 2);
    }

    [Test]
    public async Task DescribeByNameLinksTheTypeAndTheMethod()
    {
        var index = Program("""
            REPORT zp.
            START-OF-SELECTION.
              DATA(lo_type) = cl_abap_typedescr=>describe_by_name( 'ZTAB' ).
              lo_type = cl_abap_structdescr=>describe_by_name( p_name = 'ZCL_T=>TY_ROW' ).
              lo_type = cl_abap_classdescr=>describe_by_name( 'ZCL_T' ).
              lo_type = cl_abap_typedescr=>describe_by_name( 'MARA' ).
              lo_type = cl_abap_typedescr=>describe_by_name( 'ZTA' && 'B' ).
            """);
        await AssertRefers(index, "describe_by_name( 'ZTAB' )", "describe_by_name", External + "CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().");
        await AssertRefers(index, "describe_by_name( 'ZTAB' )", "ZTAB", "ZTAB#");
        await AssertRefers(index, "p_name = 'ZCL_T=>TY_ROW'", "describe_by_name", External + "CL_ABAP_STRUCTDESCR#DESCRIBE_BY_NAME().");
        await AssertRefers(index, "p_name = 'ZCL_T=>TY_ROW'", "TY_ROW", "ZCL_T#TY_ROW#");
        await AssertRefers(index, "cl_abap_classdescr", "ZCL_T", "ZCL_T#");
        await AssertRefers(index, "'MARA'", "MARA", External + "MARA#");
        await AssertNoTarget(index, "'ZTA' && 'B'", "ZTAB#");
        await AssertRefers(index, "'ZTA' && 'B'", "describe_by_name", External + "CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().");
    }

    // ------------------------------------------------------------------ constants
    [Test]
    public async Task ConstantsOfAnyScopeAreResolved()
    {
        var index = Program("""
            REPORT zp.
            CONSTANTS gc_class TYPE string VALUE 'ZCL_T'.
            CONSTANTS: BEGIN OF gc_names,
                         cls TYPE string VALUE `ZCL_B`,
                       END OF gc_names.
            DATA lo TYPE REF TO object.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE (gc_class).
              CREATE OBJECT lo TYPE (gc_names-cls).
              CREATE OBJECT lo TYPE (zif_t=>c).
              CREATE OBJECT lo TYPE (zif_t=>names-cls).
              CALL METHOD zcl_t=>(zcl_t=>c_meth).
              PERFORM run.
            FORM run.
              CONSTANTS lc_tab TYPE string VALUE 'ZTAB'.
              DATA lt TYPE STANDARD TABLE OF ztab WITH DEFAULT KEY.
              SELECT * FROM (lc_tab) INTO TABLE @lt.
            ENDFORM.
            """);
        await AssertRefers(index, "TYPE (gc_class)", "gc_class", "ZP/GC_CLASS.");
        await AssertRefers(index, "TYPE (gc_class)", "gc_class", "ZCL_T#");
        await AssertRefers(index, "TYPE (gc_names-cls)", "cls", "ZCL_B#");
        await AssertRefers(index, "TYPE (zif_t=>c)", "c", "ZIF_T#C.");
        await AssertRefers(index, "TYPE (zif_t=>c)", "c", "ZCL_T#");
        await AssertRefers(index, "TYPE (zif_t=>names-cls)", "cls", "ZCL_T#");
        await AssertRefers(index, "zcl_t=>(zcl_t=>c_meth)", "c_meth", "ZCL_T#MAKE().");
        await AssertRefers(index, "FROM (lc_tab)", "lc_tab", "ZTAB#");
    }

    // ------------------------------------------------------------------ variables assigned once
    [Test]
    public async Task LocalsAssignedALiteralOnceAreResolved()
    {
        var index = Program("""
            REPORT zp.
            START-OF-SELECTION.
              PERFORM run.
            FORM run.
              DATA lo TYPE REF TO object.
              DATA lv_value TYPE string VALUE 'ZCL_T'.
              DATA(lv_inline) = 'ZCL_B'.
              DATA lv_assigned TYPE string.
              lv_assigned = `ZCL_T`.
              CREATE OBJECT lo TYPE (lv_value).
              CREATE OBJECT lo TYPE (lv_inline).
              CREATE OBJECT lo TYPE (lv_assigned).
              WRITE lv_value.
              CALL METHOD zcl_t=>make.
            ENDFORM.
            """);
        await AssertRefers(index, "TYPE (lv_value)", "lv_value", "ZCL_T#");
        await AssertRefers(index, "TYPE (lv_inline)", "lv_inline", "ZCL_B#");
        await AssertRefers(index, "TYPE (lv_assigned)", "lv_assigned", "ZCL_T#");
        // the read of the variable stays
        await Assert.That(At(index, "TYPE (lv_value)", "lv_value").Any(s => s.StartsWith("local", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task GlobalsOfASingleFileProgramAreResolvedButNotThoseOfProgramsWithIncludes()
    {
        var single = Program("""
            REPORT zp.
            DATA gv TYPE string VALUE 'ZCL_T'.
            DATA lo TYPE REF TO object.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE (gv).
            """);
        await AssertRefers(single, "TYPE (gv)", "gv", "ZCL_T#");

        var withInclude = Run(("zp", """
            REPORT zp.
            DATA gv TYPE string VALUE 'ZCL_T'.
            DATA lo TYPE REF TO object.
            INCLUDE zinc.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE (gv).
            """), ("zinc", "gv = 'ZCL_B'."));
        await AssertNoTarget(withInclude, "TYPE (gv)", "ZCL_T#", "ZCL_B#");
    }

    [Test]
    [Arguments("lv = 'ZCL_B'.", "reassigned")]
    [Arguments("change( CHANGING cv = lv ).", "passed to CHANGING")]
    [Arguments("lcl=>imp( IMPORTING ev = lv ).", "passed to IMPORTING")]
    [Arguments("ASSIGN lv TO <name>.", "assigned to a field symbol")]
    [Arguments("DATA(lr) = REF #( lv ).", "referenced with REF")]
    [Arguments("GET REFERENCE OF lv INTO DATA(lr).", "referenced with GET REFERENCE")]
    [Arguments("PERFORM chg USING lv.", "passed to a form")]
    [Arguments("CLEAR lv.", "cleared")]
    [Arguments("CONCATENATE 'ZCL' '_B' INTO lv.", "concatenated into")]
    [Arguments("set_it lv.", "set in a macro")]
    public async Task VariablesThatMayChangeAreNotResolved(string statement, string because)
    {
        var index = Program($$"""
            REPORT zp.
            DEFINE set_it.
              &1 = 'ZCL_B'.
            END-OF-DEFINITION.
            CLASS lcl DEFINITION.
              PUBLIC SECTION.
                CLASS-METHODS change CHANGING cv TYPE string.
                CLASS-METHODS imp EXPORTING ev TYPE string.
            ENDCLASS.
            CLASS lcl IMPLEMENTATION.
              METHOD change.
              ENDMETHOD.
              METHOD imp.
              ENDMETHOD.
            ENDCLASS.
            START-OF-SELECTION.
              PERFORM run.
            FORM chg USING p TYPE string.
            ENDFORM.
            FORM run.
              DATA lo TYPE REF TO object.
              DATA lv TYPE string VALUE 'ZCL_T'.
              FIELD-SYMBOLS <name> TYPE string.
              {{statement.Replace("change(", "lcl=>change(", StringComparison.Ordinal)}}
              CREATE OBJECT lo TYPE (lv).
              CALL METHOD zcl_t=>make. " control
            ENDFORM.
            """);
        // the syntax check went through the form (an error would hide its references, and the test would prove nothing)
        await Assert.That(OnLine(index, "\" control")).Contains(Package + "ZCL_T#MAKE().");
        await Assert.That(OnLine(index, "TYPE (lv)")).DoesNotContain(Package + "ZCL_T#").Because(because);
        await Assert.That(OnLine(index, "TYPE (lv)")).DoesNotContain(Package + "ZCL_B#").Because(because);
    }

    [Test]
    public async Task AVariableUsedBeforeItsAssignmentIsNotResolvedThere()
    {
        var index = Program("""
            REPORT zp.
            START-OF-SELECTION.
              PERFORM run.
            FORM run.
              DATA lo TYPE REF TO object.
              DATA lv TYPE string.
              CREATE OBJECT lo TYPE (lv). " before
              lv = 'ZCL_T'.
              CREATE OBJECT lo TYPE (lv). " after
            ENDFORM.
            """);
        await AssertNoTarget(index, "\" before", "ZCL_T#");
        await AssertRefers(index, "\" after", "lv", "ZCL_T#");
    }

    // ------------------------------------------------------------------ names that are not names
    [Test]
    public async Task NamesThatAreNotPlainNamesAreSkipped()
    {
        var index = Program("""
            REPORT zp.
            DATA lo TYPE REF TO object.
            DATA lr TYPE REF TO data.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE ('ZCL_' & 'T').
              CREATE OBJECT lo TYPE ('ZCL T').
              CREATE OBJECT lo TYPE ('ZCL_T=>').
              CREATE OBJECT lo TYPE ('ZCL_T''').
              CREATE OBJECT lo TYPE ('').
              CREATE DATA lr TYPE ('ZCL_T=>TY_ROW-').
              CREATE DATA lr TYPE ('ZCL_T=>NOPE').
              CREATE DATA lr TYPE ('\PROGRAM=ZP\CLASS=NOPE').
            """);
        foreach (var line in new[] { "('ZCL_' & 'T')", "('ZCL T')", "('ZCL_T=>')", "('ZCL_T''')", "('')" })
        {
            await Assert.That(OnLine(index, line).Where(s => !s.EndsWith("ZP/LO.", StringComparison.Ordinal))).IsEmpty().Because(line);
        }

        await AssertNoTarget(index, "('ZCL_T=>TY_ROW-')", "ZCL_T#TY_ROW#");
        await AssertRefers(index, "('ZCL_T=>NOPE')", "ZCL_T", "ZCL_T#");
        await Assert.That(OnLine(index, "('ZCL_T=>NOPE')").Count(s => s.StartsWith(Package + "ZCL_T#", StringComparison.Ordinal))).IsEqualTo(1);
        await AssertNoTarget(index, "CLASS=NOPE", "ZP/NOPE#");
    }

    // ------------------------------------------------------------------ methods of classes outside the sources
    [Test]
    public async Task MethodsOfExternalClassesAreExternalSymbols()
    {
        var index = Program("""
            REPORT zp.
            CLASS lcl DEFINITION.
              PUBLIC SECTION.
                METHODS go.
                DATA mo_alv TYPE REF TO cl_salv_table.
            ENDCLASS.
            CLASS lcl IMPLEMENTATION.
              METHOD go.
                me->mo_alv->display( ).
                mo_alv->refresh( ).
              ENDMETHOD.
            ENDCLASS.
            START-OF-SELECTION.
              DATA lo_alv TYPE REF TO cl_salv_table.
              DATA lo_w TYPE dtel_void.
              cl_salv_table=>factory( IMPORTING r_salv_table = lo_alv ).
              lo_alv->display( ).
              lo_alv->if_salv_c~close( ).
              DATA(lo_new) = NEW cl_gui_alv_grid( ).
              lo_new->set_table_for_first_display( ).
              DATA(lo_made) = cl_made=>create( ).
              lo_made->run( ).
              cl_chain=>get( )->work( ).
              lo_w->call( ).
            """);
        await AssertRefers(index, "cl_salv_table=>factory(", "factory", External + "CL_SALV_TABLE#FACTORY().");
        await AssertRefers(index, "lo_alv->display( )", "display", External + "CL_SALV_TABLE#DISPLAY().");
        await AssertRefers(index, "lo_alv->if_salv_c~close", "close", External + "IF_SALV_C#CLOSE().");
        await AssertRefers(index, "lo_new->set_table", "set_table_for_first_display", External + "CL_GUI_ALV_GRID#SET_TABLE_FOR_FIRST_DISPLAY().");
        await AssertRefers(index, "me->mo_alv->display", "display", External + "CL_SALV_TABLE#DISPLAY().");
        await AssertRefers(index, "mo_alv->refresh", "refresh", External + "CL_SALV_TABLE#REFRESH().");
        await AssertRefers(index, "cl_made=>create", "create", External + "CL_MADE#CREATE().");
        await AssertRefers(index, "cl_chain=>get", "get", External + "CL_CHAIN#GET().");

        // the class of the result of an external call, or of a variable of a void type, is not known
        await Assert.That(OnLine(index, "lo_made->run").Where(s => s.EndsWith("RUN().", StringComparison.Ordinal))).IsEmpty();
        await Assert.That(OnLine(index, "cl_chain=>get").Where(s => s.EndsWith("WORK().", StringComparison.Ordinal))).IsEmpty();
        await Assert.That(OnLine(index, "lo_w->call").Where(s => s.EndsWith("CALL().", StringComparison.Ordinal))).IsEmpty();

        var external = index.Index.ExternalSymbols.Single(s => s.Symbol == External + "CL_SALV_TABLE#FACTORY().");
        await Assert.That(external.DisplayName).IsEqualTo("FACTORY");
        await Assert.That(external.Kind).IsEqualTo(SymbolInformation.Types.Kind.Method);
        await Assert.That(IndexLinter.Lint(index.Index).Select(d => d.ToString()).ToList()).IsEmpty();
    }

    // ------------------------------------------------------------------ robustness
    [Test]
    public async Task VeryLongLiteralsAndNamesWithManyPartsAreSkippedQuickly()
    {
        var root = RobustnessTests.NewProject();
        var longName = new string('A', 20000);
        var manyParts = "ZCL_T=>TY_ROW" + string.Concat(Enumerable.Repeat("-SUB", 5000));
        var manyArrows = string.Join("=>", Enumerable.Repeat("ZCL_T", 5000));
        RobustnessTests.AddProgram(root, "zstress", $"""
            REPORT zstress.
            DATA lo TYPE REF TO object.
            DATA lr TYPE REF TO data.
            START-OF-SELECTION.
              CREATE OBJECT lo TYPE ('{longName}').
              CREATE DATA lr TYPE ('{manyParts}').
              CREATE DATA lr TYPE ('{manyArrows}').
              CALL METHOD ('{longName}')=>('{longName}').
            """);
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(index.Documents.Single(d => d.RelativePath == "src/zstress.prog.abap").Occurrences
            .Any(o => o.Symbol.Contains("AAAA", StringComparison.Ordinal) || o.Symbol.Contains("SUB", StringComparison.Ordinal))).IsFalse();
    }

    [Test]
    public async Task ThousandsOfDynamicStatementsAreLinkedInLinearTime()
    {
        const int n = 3000;
        var root = RobustnessTests.NewProject();
        File.WriteAllText(Path.Combine(root, "src", "zcl_b.clas.abap"), Base);
        File.WriteAllText(Path.Combine(root, "src", "zif_t.intf.abap"), Intf);
        File.WriteAllText(Path.Combine(root, "src", "zcl_t.clas.abap"), Target);
        var source = new StringBuilder("REPORT zstress.\nDATA lo TYPE REF TO object.\nDATA lr TYPE REF TO data.\nFIELD-SYMBOLS <fs> TYPE any.\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"DATA gv{i} TYPE string VALUE 'ZCL_T'.\n");
        }

        source.Append("START-OF-SELECTION.\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"  CREATE OBJECT lo TYPE (gv{i}).\n  CALL METHOD ('ZCL_T')=>('MAKE').\n  CREATE DATA lr TYPE ('ZCL_T=>TY_ROW-SUB-X').\n  ASSIGN ('ZCL_T=>GS-F') TO <fs>.\n");
        }

        RobustnessTests.AddProgram(root, "zstress", source.ToString());
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(60), stackSize: 16 * 1024 * 1024);
        var occurrences = index.Documents.Single(d => d.RelativePath == "src/zstress.prog.abap").Occurrences;
        await Assert.That(occurrences.Count(o => o.Symbol == "scip-abap abap " + Path.GetFileName(root) + " . ZCL_T#")).IsGreaterThanOrEqualTo(4 * n);
    }
}
