namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// The <see cref="OccurrenceRoles"/> bits the indexer sets: each test looks at the occurrences spanning exactly one name of a small
/// generated project (classes, an interface, exception classes, programs and an include) and checks which bits they carry, and
/// which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Package = "scip-abap abap p . ";
    private const string External = "scip-abap abap . . ";

    private const string ProgXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_PROG" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values><PROGDIR><NAME>$NAME</NAME><SUBC>$SUBC</SUBC></PROGDIR></asx:values></asx:abap></abapGit>
        """;

    private const string Interface = """
        INTERFACE zif_i PUBLIC.
          METHODS run.
        ENDINTERFACE.
        """;

    // the exception classes inherit from a class of the sources: abaplint does not find a class whose super class is missing
    private const string BaseError = """
        CLASS zcx_base DEFINITION PUBLIC CREATE PUBLIC.
          PUBLIC SECTION.
        ENDCLASS.
        CLASS zcx_base IMPLEMENTATION.
        ENDCLASS.
        """;

    private const string Error = """
        CLASS zcx_err DEFINITION PUBLIC INHERITING FROM zcx_base CREATE PUBLIC.
          PUBLIC SECTION.
        ENDCLASS.
        CLASS zcx_err IMPLEMENTATION.
        ENDCLASS.
        """;

    private const string Other = """
        CLASS zcx_other DEFINITION PUBLIC INHERITING FROM zcx_base CREATE PUBLIC.
          PUBLIC SECTION.
        ENDCLASS.
        CLASS zcx_other IMPLEMENTATION.
        ENDCLASS.
        """;

    private const string Service = """
        CLASS zcl_svc DEFINITION PUBLIC CREATE PUBLIC.
          PUBLIC SECTION.
            INTERFACES zif_i.
            ALIASES run FOR zif_i~run.
            EVENTS done.
            CLASS-METHODS create RETURNING VALUE(ro) TYPE REF TO zcl_svc.
            METHODS work RAISING zcx_err.
            METHODS on_done FOR EVENT done OF zcl_svc.
        ENDCLASS.
        CLASS zcl_svc IMPLEMENTATION.
          METHOD create.
            ro = NEW zcl_svc( ).
          ENDMETHOD.
          METHOD work.
            RAISE EXCEPTION TYPE zcx_err.
          ENDMETHOD.
          METHOD on_done.
          ENDMETHOD.
          METHOD zif_i~run.
            work( ).
          ENDMETHOD.
        ENDCLASS.
        """;

    private const string Main = """
        REPORT zp.
        INCLUDE zinc_top.
        TYPES: BEGIN OF ty_row,
                 id TYPE i,
               END OF ty_row.
        DATA go TYPE REF TO zcl_svc.
        DATA gr TYPE REF TO ty_row.
        CONSTANTS gc_prog TYPE c LENGTH 10 VALUE 'ZOTHER'.
        CLASS lcl_local DEFINITION.
          PUBLIC SECTION.
            METHODS go.
        ENDCLASS.
        CLASS lcl_local IMPLEMENTATION.
          METHOD go.
          ENDMETHOD.
        ENDCLASS.

        START-OF-SELECTION.
          go = zcl_svc=>create( ).
          go->work( ).
          CALL METHOD go->work.
          CREATE OBJECT go TYPE zcl_svc.
          CREATE OBJECT go.
          CREATE OBJECT go TYPE ('ZCL_SVC').
          CALL METHOD ('ZCL_SVC')=>('CREATE').
          DATA(lo_local) = NEW lcl_local( ).
          lo_local->go( ).
          gr = NEW ty_row( id = 1 ).
          SET HANDLER go->on_done FOR go.
          PERFORM do_it.
          PERFORM ('DO_IT').
          CALL FUNCTION 'Z_REMOTE_FM'.
          SUBMIT zother AND RETURN.
          SUBMIT (gc_prog) AND RETURN.
          TRY.
              go->work( ).
            CATCH zcx_err zcx_other INTO DATA(lx).
              RAISE EXCEPTION lx.
          ENDTRY.
          TRY.
              RAISE EXCEPTION NEW zcx_other( ).
            CATCH cx_root.
          ENDTRY.
          RAISE RESUMABLE EXCEPTION TYPE zcx_err.
          go->zif_i~run( ).
          go->run( ).
          DATA(lv) = COND i( WHEN gr IS INITIAL THEN 1 ELSE THROW zcx_other( ) ).

        FORM do_it.
        ENDFORM.
        """;

    private const string TablXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_TABL" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD02V>
            <TABNAME>$NAME</TABNAME>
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
             <INTTYPE>C</INTTYPE>
             <INTLEN>000020</INTLEN>
             <DATATYPE>CHAR</DATATYPE>
             <LENG>000010</LENG>
             <MASK>  CHAR</MASK>
            </DD03P>
            <DD03P>
             <FIELDNAME>F2</FIELDNAME>
             <ADMINFIELD>0</ADMINFIELD>
             <INTTYPE>C</INTTYPE>
             <INTLEN>000020</INTLEN>
             <DATATYPE>CHAR</DATATYPE>
             <LENG>000010</LENG>
             <MASK>  CHAR</MASK>
            </DD03P>
           </DD03P_TABLE>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Database = """
        REPORT zdb.
        DATA ls TYPE ztab.
        DATA lt TYPE STANDARD TABLE OF ztab WITH EMPTY KEY.
        START-OF-SELECTION.
          SELECT SINGLE * FROM ztab INTO @ls.
          SELECT * FROM ztab INTO @ls.
          ENDSELECT.
          OPEN CURSOR WITH HOLD @DATA(lc) FOR SELECT * FROM ztab.
          SELECT * FROM ('ZTAB') INTO TABLE @lt.
          INSERT ztab FROM @ls.
          UPDATE ztab SET f2 = 'x' WHERE f1 = 'a'.
          MODIFY ztab FROM @ls.
          DELETE FROM ztab WHERE f1 IN ( SELECT f1 FROM zsrc ).
          DELETE ('ZTAB') FROM @ls.
          MODIFY lt FROM ls INDEX 1.
          DELETE lt INDEX 1.
          INSERT ls INTO TABLE lt.
        """;

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    private static readonly Lazy<Indexed> Built = new(() => Run(
        ("zif_i.intf.abap", Interface), ("zcx_base.clas.abap", BaseError), ("zcx_err.clas.abap", Error), ("zcx_other.clas.abap", Other), ("zcl_svc.clas.abap", Service),
        ("zp.prog.abap", Main), ("zinc_top.prog.abap", "DATA gv_top TYPE i.\n"), ("zother.prog.abap", "REPORT zother.\n"),
        ("zdb.prog.abap", Database), ("ztab.tabl.xml", TablXml.Replace("$NAME", "ZTAB", StringComparison.Ordinal)),
        ("zsrc.tabl.xml", TablXml.Replace("$NAME", "ZSRC", StringComparison.Ordinal))));

    private static Indexed Run(params (string Name, string Text)[] files)
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-roles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        try
        {
            foreach (var (name, text) in files)
            {
                File.WriteAllText(Path.Combine(root, "src", name), text);
                if (name.EndsWith(".prog.abap", StringComparison.Ordinal))
                {
                    var program = name[..^".prog.abap".Length];
                    File.WriteAllText(Path.Combine(root, "src", program + ".prog.xml"), ProgXml.Replace("$NAME", program.ToUpperInvariant(), StringComparison.Ordinal)
                        .Replace("$SUBC", program.StartsWith("zinc", StringComparison.Ordinal) ? "I" : "1", StringComparison.Ordinal));
                }
            }

            return new Indexed(IndexerTests.Build(root, new AbapIndexerSettings(PackageName: "p")), files.ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string file, string line, string text, int nth = 0)
    {
        var index = Built.Value;
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var rows = index.Sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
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
                                                  && r.End.Line == row && r.End.Character == column + text.Length)];
    }

    /// <summary>The occurrences starting on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> OnLine(string file, string line)
    {
        var index = Built.Value;
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var row = Array.FindIndex(index.Sources[file].Split('\n'), r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row)];
    }

    /// <summary>The roles of the occurrence of <paramref name="symbol"/> at the name; fails when there is none.</summary>
    private static async Task<int> RolesOf(string file, string line, string text, string symbol, int nth = 0)
    {
        var full = symbol.StartsWith("scip-abap", StringComparison.Ordinal) ? symbol : Package + symbol;
        var found = At(file, line, text, nth).Where(o => o.Symbol == full).ToList();
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0].SymbolRoles;
    }

    /// <summary>The line has occurrences and none of them carries a bit.</summary>
    private static async Task AssertNoBits(string file, string line)
    {
        var found = OnLine(file, line);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Where(o => (o.SymbolRoles & OccurrenceRoles.Mask) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    private static async Task AssertRoles(string file, string line, string text, string symbol, int expected, int nth = 0)
    {
        var roles = await RolesOf(file, line, text, symbol, nth);
        await Assert.That(roles & OccurrenceRoles.Mask).IsEqualTo(expected);
    }

    [Test]
    public async Task MethodCallsAreCalls()
    {
        await AssertRoles("zp.prog.abap", "go = zcl_svc=>create( ).", "create", "ZCL_SVC#CREATE().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "  go->work( ).", "work", "ZCL_SVC#WORK().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "CALL METHOD go->work.", "work", "ZCL_SVC#WORK().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "lo_local->go( ).", "go", "ZP/LCL_LOCAL#GO().", OccurrenceRoles.Call);
        await AssertRoles("zcl_svc.clas.abap", "work( ).", "work", "ZCL_SVC#WORK().", OccurrenceRoles.Call);
        await Assert.That(At("zp.prog.abap", "go->zif_i~run( ).", "run").Any(o => OccurrenceRoles.Has(o.SymbolRoles, OccurrenceRoles.Call))).IsTrue();
        await Assert.That(At("zp.prog.abap", "go->run( ).", "run").Any(o => OccurrenceRoles.Has(o.SymbolRoles, OccurrenceRoles.Call))).IsTrue();
    }

    [Test]
    public async Task DeclarationsImplementationsAndAliasesAreNotCalls()
    {
        await AssertRoles("zcl_svc.clas.abap", "CLASS-METHODS create", "create", "ZCL_SVC#CREATE().", 0);
        await AssertRoles("zcl_svc.clas.abap", "  METHOD work.", "work", "ZCL_SVC#WORK().", 0);
        await AssertNoBits("zcl_svc.clas.abap", "ALIASES run FOR zif_i~run.");
        await AssertNoBits("zcl_svc.clas.abap", "METHOD zif_i~run.");
        await AssertRoles("zp.prog.abap", "FORM do_it.", "do_it", "ZP/DO_IT().", 0);
        // the class a static method is called on is used, not called
        await AssertRoles("zp.prog.abap", "go = zcl_svc=>create( ).", "zcl_svc", "ZCL_SVC#", 0);
    }

    [Test]
    public async Task AHandlerRegisteredWithSetHandlerIsNotCalled()
    {
        await AssertNoBits("zp.prog.abap", "SET HANDLER go->on_done FOR go.");
    }

    [Test]
    public async Task FormsAndFunctionModulesAreCalled()
    {
        await AssertRoles("zp.prog.abap", "PERFORM do_it.", "do_it", "ZP/DO_IT().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "PERFORM ('DO_IT').", "DO_IT", "ZP/DO_IT().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "CALL FUNCTION 'Z_REMOTE_FM'.", "Z_REMOTE_FM", External + "Z_REMOTE_FM().", OccurrenceRoles.Call);
    }

    [Test]
    public async Task DynamicMethodCallsMarkTheMethodNotTheClass()
    {
        await AssertRoles("zp.prog.abap", "CALL METHOD ('ZCL_SVC')=>('CREATE').", "CREATE", "ZCL_SVC#CREATE().", OccurrenceRoles.Call);
        await AssertRoles("zp.prog.abap", "CALL METHOD ('ZCL_SVC')=>('CREATE').", "ZCL_SVC", "ZCL_SVC#", 0);
    }

    [Test]
    public async Task CreatedClassesAreInstantiated()
    {
        await AssertRoles("zcl_svc.clas.abap", "ro = NEW zcl_svc( ).", "zcl_svc", "ZCL_SVC#", OccurrenceRoles.Instantiation);
        await AssertRoles("zp.prog.abap", "CREATE OBJECT go TYPE zcl_svc.", "zcl_svc", "ZCL_SVC#", OccurrenceRoles.Instantiation);
        await AssertRoles("zp.prog.abap", "CREATE OBJECT go TYPE ('ZCL_SVC').", "ZCL_SVC", "ZCL_SVC#", OccurrenceRoles.Instantiation);
        await AssertRoles("zp.prog.abap", "DATA(lo_local) = NEW lcl_local( ).", "lcl_local", "ZP/LCL_LOCAL#", OccurrenceRoles.Instantiation);
    }

    [Test]
    public async Task TypeReferencesDataAndTargetsAreNotInstantiated()
    {
        await AssertRoles("zp.prog.abap", "DATA go TYPE REF TO zcl_svc.", "zcl_svc", "ZCL_SVC#", 0);
        await AssertRoles("zcl_svc.clas.abap", "CLASS-METHODS create RETURNING VALUE(ro) TYPE REF TO zcl_svc", "zcl_svc", "ZCL_SVC#", 0);
        // NEW of a data type creates data, not an object
        await AssertRoles("zp.prog.abap", "gr = NEW ty_row( id = 1 ).", "ty_row", "ZP/TY_ROW#", 0);
        // CREATE OBJECT without TYPE: the indexer records no occurrence of the class, and none is invented
        await AssertNoBits("zp.prog.abap", "  CREATE OBJECT go.");
    }

    [Test]
    public async Task RaisedExceptionClassesAreRaised()
    {
        await AssertRoles("zcl_svc.clas.abap", "RAISE EXCEPTION TYPE zcx_err.", "zcx_err", "ZCX_ERR#", OccurrenceRoles.Raise);
        await AssertRoles("zp.prog.abap", "RAISE RESUMABLE EXCEPTION TYPE zcx_err.", "zcx_err", "ZCX_ERR#", OccurrenceRoles.Raise);
        await AssertRoles("zp.prog.abap", "RAISE EXCEPTION NEW zcx_other( ).", "zcx_other", "ZCX_OTHER#", OccurrenceRoles.Raise | OccurrenceRoles.Instantiation);
    }

    [Test]
    public async Task AThrownClassHasNoOccurrenceToMark()
    {
        // the syntax check records nothing for the class after THROW, so there is no occurrence to mark and none is invented
        var thrown = At("zp.prog.abap", "DATA(lv) = COND i(", "zcx_other");
        await Assert.That(thrown).IsEmpty();
    }

    [Test]
    public async Task ARaisingClauseAndARaisedObjectAreNotRaises()
    {
        // the indexer records the class of a RAISING clause (or none): never as raised
        await Assert.That(OnLine("zcl_svc.clas.abap", "METHODS work RAISING zcx_err.").All(o => !OccurrenceRoles.Has(o.SymbolRoles, OccurrenceRoles.Raise))).IsTrue();
        await AssertNoBits("zp.prog.abap", "RAISE EXCEPTION lx.");
    }

    [Test]
    public async Task CaughtExceptionClassesAreCaught()
    {
        await AssertRoles("zp.prog.abap", "CATCH zcx_err zcx_other INTO DATA(lx).", "zcx_err", "ZCX_ERR#", OccurrenceRoles.Catch);
        await AssertRoles("zp.prog.abap", "CATCH zcx_err zcx_other INTO DATA(lx).", "zcx_other", "ZCX_OTHER#", OccurrenceRoles.Catch);
        await AssertRoles("zp.prog.abap", "CATCH cx_root.", "cx_root", External + "CX_ROOT#", OccurrenceRoles.Catch);
        // the variable caught into is written, not caught
        await Assert.That(At("zp.prog.abap", "CATCH zcx_err zcx_other INTO DATA(lx).", "lx").All(o => (o.SymbolRoles & OccurrenceRoles.Mask) == 0)).IsTrue();
    }

    [Test]
    public async Task SubmittedAndIncludedProgramsAreMarked()
    {
        await AssertRoles("zp.prog.abap", "SUBMIT zother AND RETURN.", "zother", "ZOTHER/", OccurrenceRoles.Submit);
        await AssertRoles("zp.prog.abap", "SUBMIT (gc_prog) AND RETURN.", "gc_prog", "ZOTHER/", OccurrenceRoles.Submit);
        await AssertRoles("zp.prog.abap", "INCLUDE zinc_top.", "zinc_top", "ZINC_TOP/", OccurrenceRoles.Include);
        await Assert.That(await RolesOf("zp.prog.abap", "INCLUDE zinc_top.", "zinc_top", "ZINC_TOP/") & (int)SymbolRole.Import).IsEqualTo((int)SymbolRole.Import);
        // the program's own name in REPORT is its definition
        await AssertRoles("zother.prog.abap", "REPORT zother.", "zother", "ZOTHER/", 0);
    }

    [Test]
    public async Task NoDefinitionCarriesABit()
    {
        var definitions = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => (o.SymbolRoles & OccurrenceRoles.Mask) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private static async Task AssertAccess(string line, string text, int expected)
    {
        var roles = await RolesOf("zdb.prog.abap", line, text, "ZTAB#");
        await Assert.That(roles & (Read | Write)).IsEqualTo(expected);
    }

    [Test]
    public async Task TablesReadInOpenSqlAreRead()
    {
        await AssertAccess("SELECT SINGLE * FROM ztab", "ztab", Read);
        await AssertAccess("SELECT * FROM ztab INTO @ls.", "ztab", Read);
        await AssertAccess("OPEN CURSOR WITH HOLD", "ztab", Read);
        await AssertAccess("SELECT * FROM ('ZTAB')", "ZTAB", Read);
    }

    [Test]
    public async Task TablesChangedInOpenSqlAreWritten()
    {
        await AssertAccess("INSERT ztab FROM @ls.", "ztab", Write);
        await AssertAccess("UPDATE ztab SET", "ztab", Write);
        await AssertAccess("MODIFY ztab FROM @ls.", "ztab", Write);
        await AssertAccess("DELETE FROM ztab WHERE", "ztab", Write);
        await AssertAccess("DELETE ('ZTAB') FROM @ls.", "ZTAB", Write);
        // the table of a subquery is read, not written
        var roles = await RolesOf("zdb.prog.abap", "DELETE FROM ztab WHERE", "zsrc", "ZSRC#");
        await Assert.That(roles & (Read | Write)).IsEqualTo(Read);
    }

    [Test]
    public async Task TypesAndInternalTablesAreNoTableAccess()
    {
        await AssertAccess("DATA ls TYPE ztab.", "ztab", 0);
        await AssertAccess("DATA lt TYPE STANDARD TABLE OF ztab", "ztab", 0);
        foreach (var line in new[] { "MODIFY lt FROM ls INDEX 1.", "DELETE lt INDEX 1.", "INSERT ls INTO TABLE lt." })
        {
            var found = OnLine("zdb.prog.abap", line);
            await Assert.That(found).IsNotEmpty();
            await Assert.That(found.Where(o => o.Symbol.EndsWith('#') && (o.SymbolRoles & (Read | Write)) != 0).Select(o => o.Symbol)).IsEmpty();
        }
    }
}
