namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Components of structures (<c>ls-field</c>, <c>VALUE #( field = … )</c>, <c>%tky-TravelID</c>, …): each test indexes a small
/// generated project and checks which symbol the component name at a given place refers to, and with which role.
/// </summary>
public class ComponentTests
{
    private const string Package = "scip-abap abap p . ";

    private const string ProgXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_PROG" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values><PROGDIR><NAME>$NAME</NAME><SUBC>1</SUBC></PROGDIR></asx:values></asx:abap></abapGit>
        """;

    private const string TablXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_TABL" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD02V>
            <TABNAME>$NAME</TABNAME>
            <DDLANGUAGE>E</DDLANGUAGE>
            <TABCLASS>INTTAB</TABCLASS>
            <DDTEXT>test</DDTEXT>
            <EXCLASS>1</EXCLASS>
           </DD02V>
           <DD03P_TABLE>
        $FIELDS
           </DD03P_TABLE>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Field = """
            <DD03P>
             <FIELDNAME>$FIELD</FIELDNAME>
             <ADMINFIELD>0</ADMINFIELD>
             <INTTYPE>g</INTTYPE>
             <INTLEN>000008</INTLEN>
             <DATATYPE>STRG</DATATYPE>
             <MASK>  STRGS</MASK>
            </DD03P>
        """;

    private const string Include = """
            <DD03P>
             <FIELDNAME>.INCLUDE</FIELDNAME>
             <ADMINFIELD>0</ADMINFIELD>
             <PRECFIELD>$INCLUDED</PRECFIELD>
             <MASK>      S</MASK>
             <COMPTYPE>S</COMPTYPE>
            </DD03P>
        """;

    /// <summary>A dictionary structure with string fields; a field named <c>.INCLUDE:x</c> includes the structure x.</summary>
    private static (string Name, string Text) Structure(string name, params string[] fields) =>
        ($"{name}.tabl.xml", TablXml.Replace("$NAME", name.ToUpperInvariant(), StringComparison.Ordinal).Replace("$FIELDS", string.Concat(fields.Select(f =>
            f.StartsWith(".INCLUDE:", StringComparison.Ordinal)
                ? Include.Replace("$INCLUDED", f[".INCLUDE:".Length..].ToUpperInvariant(), StringComparison.Ordinal)
                : Field.Replace("$FIELD", f.ToUpperInvariant(), StringComparison.Ordinal))), StringComparison.Ordinal));

    private static (string Name, string Text) Program(string name, string source) => ($"{name}.prog.abap", source);

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    private static Indexed Run(params (string Name, string Text)[] files)
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-components-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        try
        {
            foreach (var (name, text) in files)
            {
                File.WriteAllText(Path.Combine(root, "src", name), text);
                if (name.EndsWith(".prog.abap", StringComparison.Ordinal))
                {
                    var program = name[..^".prog.abap".Length];
                    File.WriteAllText(Path.Combine(root, "src", program + ".prog.xml"), ProgXml.Replace("$NAME", program.ToUpperInvariant(), StringComparison.Ordinal));
                }
            }

            return new Indexed(IndexerTests.Build(root, new AbapIndexerSettings(PackageName: "p")), files.ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>The occurrences at the <paramref name="nth"/> spelling of <paramref name="text"/> on the line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(Indexed index, string file, string line, string text, int nth = 0)
    {
        var document = index.Index.Documents.Single(d => d.RelativePath == "src/" + file);
        var source = index.Sources[file];
        var rows = source.Split('\n');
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

        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column)];
    }

    private static async Task AssertRefersTo(Indexed index, string file, string line, string text, string symbol, int nth = 0, SymbolRole? role = null)
    {
        var found = At(index, file, line, text, nth);
        await Assert.That(found.Select(o => o.Symbol)).Contains(symbol.StartsWith("local", StringComparison.Ordinal) || symbol.StartsWith("scip-abap", StringComparison.Ordinal) ? symbol : Package + symbol);
        if (role is { } expected)
        {
            var occurrence = found.First(o => o.Symbol.EndsWith(symbol, StringComparison.Ordinal));
            await Assert.That(occurrence.SymbolRoles & (int)expected).IsEqualTo((int)expected);
        }
    }

    private static async Task AssertNothingAt(Indexed index, string file, string line, string text, int nth = 0) =>
        await Assert.That(At(index, file, line, text, nth)).IsEmpty();

    [Test]
    public async Task ComponentsOfProgramTypesAndDataAreDefinedAndReferenced()
    {
        const string source = """
            REPORT zp.
            TYPES: BEGIN OF ty_row,
                     id   TYPE i,
                     BEGIN OF pos,
                       x TYPE i,
                     END OF pos,
                   END OF ty_row.
            DATA: BEGIN OF gs_cfg,
                    level TYPE i,
                  END OF gs_cfg.
            DATA gs_row TYPE ty_row.
            START-OF-SELECTION.
              gs_row-id = gs_cfg-level.
              gs_row-pos-x = 1.
            """;
        var index = Run(Program("zp", source));
        await AssertRefersTo(index, "zp.prog.abap", "id   TYPE i", "id", "ZP/TY_ROW#ID.", role: SymbolRole.Definition);
        await AssertRefersTo(index, "zp.prog.abap", "x TYPE i", "x", "ZP/TY_ROW#POS.X.", role: SymbolRole.Definition);
        await AssertRefersTo(index, "zp.prog.abap", "level TYPE i", "level", "ZP/GS_CFG.LEVEL.", role: SymbolRole.Definition);
        await AssertRefersTo(index, "zp.prog.abap", "gs_row-id = gs_cfg-level", "id", "ZP/TY_ROW#ID.", role: SymbolRole.WriteAccess);
        await AssertRefersTo(index, "zp.prog.abap", "gs_row-id = gs_cfg-level", "level", "ZP/GS_CFG.LEVEL.", role: SymbolRole.ReadAccess);
        await AssertRefersTo(index, "zp.prog.abap", "gs_row-pos-x", "pos", "ZP/TY_ROW#POS.");
        await AssertRefersTo(index, "zp.prog.abap", "gs_row-pos-x", "x", "ZP/TY_ROW#POS.X.");
    }

    [Test]
    public async Task ComponentsOfClassTypesAndMethodLocals()
    {
        const string source = """
            CLASS zcl_c DEFINITION PUBLIC CREATE PUBLIC.
              PUBLIC SECTION.
                TYPES: BEGIN OF ty_row,
                         id TYPE i,
                       END OF ty_row.
                DATA ms_row TYPE ty_row.
                METHODS run.
            ENDCLASS.
            CLASS zcl_c IMPLEMENTATION.
              METHOD run.
                TYPES: BEGIN OF lty,
                         flag TYPE abap_bool,
                       END OF lty.
                DATA ls TYPE lty.
                ls-flag = abap_true.
                me->ms_row-id = 1.
              ENDMETHOD.
            ENDCLASS.
            """;
        var index = Run(("zcl_c.clas.abap", source));
        await AssertRefersTo(index, "zcl_c.clas.abap", "me->ms_row-id", "id", "ZCL_C#TY_ROW#ID.", role: SymbolRole.WriteAccess);
        var flag = At(index, "zcl_c.clas.abap", "ls-flag", "flag").Single();
        await Assert.That(flag.Symbol).StartsWith("local ");
        var definition = At(index, "zcl_c.clas.abap", "flag TYPE abap_bool", "flag").Single();
        await Assert.That(definition.Symbol).IsEqualTo(flag.Symbol);
    }

    [Test]
    public async Task DictionaryFieldsAndIncludesLinkToTheFieldThatDeclaresThem()
    {
        const string source = """
            REPORT zp.
            DATA ls TYPE zstruct.
            DATA lv TYPE zstruct-name.
            START-OF-SELECTION.
              ls-name = ls-city.
            """;
        var index = Run(Program("zp", source), Structure("zaddress", "city"), Structure("zstruct", "name", ".INCLUDE:zaddress"));
        await AssertRefersTo(index, "zp.prog.abap", "ls-name = ls-city", "name", "ZSTRUCT#NAME.");
        await AssertRefersTo(index, "zp.prog.abap", "ls-name = ls-city", "city", "ZADDRESS#CITY.");
        await AssertRefersTo(index, "zp.prog.abap", "TYPE zstruct-name", "name", "ZSTRUCT#NAME.");
    }

    [Test]
    public async Task IncludedLocalTypesKeepTheirOwner()
    {
        const string source = """
            REPORT zp.
            TYPES: BEGIN OF ty_a,
                     a TYPE i,
                   END OF ty_a.
            TYPES BEGIN OF ty_b.
            INCLUDE TYPE ty_a.
            TYPES b TYPE i.
            TYPES END OF ty_b.
            DATA ls TYPE ty_b.
            START-OF-SELECTION.
              ls-a = ls-b.
            """;
        var index = Run(Program("zp", source));
        await AssertRefersTo(index, "zp.prog.abap", "ls-a = ls-b", "a", "ZP/TY_A#A.");
        await AssertRefersTo(index, "zp.prog.abap", "ls-a = ls-b", "b", "ZP/TY_B#B.");
    }

    [Test]
    public async Task TablesRowsReferencesAndFieldSymbols()
    {
        const string source = """
            REPORT zp.
            TYPES: BEGIN OF ty_row,
                     id   TYPE i,
                     name TYPE string,
                   END OF ty_row.
            DATA lt TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY.
            DATA lr TYPE REF TO ty_row.
            FIELD-SYMBOLS <ls> TYPE ty_row.
            START-OF-SELECTION.
              LOOP AT lt INTO DATA(ls_loop) WHERE id = 1.
                ls_loop-name = `x`.
              ENDLOOP.
              LOOP AT lt ASSIGNING <ls>.
                <ls>-name = `y`.
              ENDLOOP.
              lr->name = `z`.
              lr->*-id = 2.
              READ TABLE lt INTO ls_loop WITH KEY id = 1.
              READ TABLE lt INTO ls_loop WITH KEY name = `a` TRANSPORTING id.
              SORT lt BY name DESCENDING id.
              DELETE lt WHERE name IS INITIAL.
              MODIFY lt FROM ls_loop TRANSPORTING name WHERE id = 3.
              DELETE ADJACENT DUPLICATES FROM lt COMPARING name.
              DATA(lv) = lt[ id = 4 ]-name.
            """;
        var index = Run(Program("zp", source));
        const string file = "zp.prog.abap";
        await AssertRefersTo(index, file, "WHERE id = 1.", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "ls_loop-name", "name", "ZP/TY_ROW#NAME.", role: SymbolRole.WriteAccess);
        await AssertRefersTo(index, file, "<ls>-name", "name", "ZP/TY_ROW#NAME.");
        await AssertRefersTo(index, file, "lr->name", "name", "ZP/TY_ROW#NAME.");
        await AssertRefersTo(index, file, "lr->*-id", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "WITH KEY id = 1", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "TRANSPORTING id.", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "SORT lt BY", "name", "ZP/TY_ROW#NAME.");
        await AssertRefersTo(index, file, "SORT lt BY", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "DELETE lt WHERE", "name", "ZP/TY_ROW#NAME.");
        await AssertRefersTo(index, file, "MODIFY lt FROM", "name", "ZP/TY_ROW#NAME.");
        await AssertRefersTo(index, file, "MODIFY lt FROM", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "COMPARING name", "name", "ZP/TY_ROW#NAME.", nth: 0);
        await AssertRefersTo(index, file, "lt[ id = 4 ]-name", "id", "ZP/TY_ROW#ID.");
        await AssertRefersTo(index, file, "lt[ id = 4 ]-name", "name", "ZP/TY_ROW#NAME.");
    }

    [Test]
    public async Task ValueCorrespondingAndMethodResults()
    {
        const string source = """
            CLASS zcl_c DEFINITION PUBLIC CREATE PUBLIC.
              PUBLIC SECTION.
                TYPES: BEGIN OF ty_row,
                         id   TYPE i,
                         name TYPE string,
                         BEGIN OF sub,
                           x TYPE i,
                         END OF sub,
                       END OF ty_row,
                       tt_rows TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY,
                       BEGIN OF ty_other,
                         key TYPE i,
                         name TYPE string,
                       END OF ty_other.
                METHODS get RETURNING VALUE(rs) TYPE ty_row.
                METHODS run.
            ENDCLASS.
            CLASS zcl_c IMPLEMENTATION.
              METHOD get.
              ENDMETHOD.
              METHOD run.
                DATA ls TYPE ty_row.
                DATA lt TYPE tt_rows.
                DATA lo TYPE ty_other.
                ls = VALUE #( id = 1 sub = VALUE #( x = 2 ) ).
                lt = VALUE #( ( id = 3 ) ( name = `n` ) ).
                APPEND VALUE #( id = 4 ) TO lt.
                INSERT VALUE #( name = `m` ) INTO TABLE lt.
                DATA(ls2) = VALUE ty_row( id = 5 ).
                lo = CORRESPONDING #( ls MAPPING key = id EXCEPT name ).
                lt = VALUE #( FOR r IN lt WHERE ( id > 0 ) ( id = r-id ) ).
                DATA(lv) = get( )-sub-x.
              ENDMETHOD.
            ENDCLASS.
            """;
        var index = Run(("zcl_c.clas.abap", source));
        const string file = "zcl_c.clas.abap";
        await AssertRefersTo(index, file, "ls = VALUE #( id = 1", "id", "ZCL_C#TY_ROW#ID.", role: SymbolRole.WriteAccess);
        await AssertRefersTo(index, file, "ls = VALUE #( id = 1", "sub", "ZCL_C#TY_ROW#SUB.");
        await AssertRefersTo(index, file, "ls = VALUE #( id = 1", "x", "ZCL_C#TY_ROW#SUB.X.");
        await AssertRefersTo(index, file, "( id = 3 )", "id", "ZCL_C#TY_ROW#ID.");
        await AssertRefersTo(index, file, "( name = `n` )", "name", "ZCL_C#TY_ROW#NAME.");
        await AssertRefersTo(index, file, "APPEND VALUE", "id", "ZCL_C#TY_ROW#ID.");
        await AssertRefersTo(index, file, "INSERT VALUE", "name", "ZCL_C#TY_ROW#NAME.");
        await AssertRefersTo(index, file, "VALUE ty_row( id = 5 )", "id", "ZCL_C#TY_ROW#ID.");
        await AssertRefersTo(index, file, "MAPPING key = id", "key", "ZCL_C#TY_OTHER#KEY.");
        await AssertRefersTo(index, file, "MAPPING key = id", "id", "ZCL_C#TY_ROW#ID.", nth: 0);
        await AssertRefersTo(index, file, "EXCEPT name", "name", "ZCL_C#TY_OTHER#NAME.");
        await AssertRefersTo(index, file, "WHERE ( id > 0 )", "id", "ZCL_C#TY_ROW#ID.");
        await AssertRefersTo(index, file, "( id = r-id )", "id", "ZCL_C#TY_ROW#ID.", nth: 1);
        await AssertRefersTo(index, file, "get( )-sub-x", "sub", "ZCL_C#TY_ROW#SUB.");
        await AssertRefersTo(index, file, "get( )-sub-x", "x", "ZCL_C#TY_ROW#SUB.X.");
    }

    [Test]
    public async Task UnknownNamesAndVoidStructures()
    {
        const string source = """
            REPORT zp.
            DATA ls TYPE bapiret2.
            DATA lv TYPE i.
            START-OF-SELECTION.
              ls-message = `x`.
              lv = sy-subrc.
            """;
        var index = Run(Program("zp", source));
        // a structure outside the sources: an external symbol of its component
        await AssertRefersTo(index, "zp.prog.abap", "ls-message", "message", "scip-abap abap . . BAPIRET2#MESSAGE.");
        await Assert.That(index.Index.ExternalSymbols.Any(s => s.Symbol == "scip-abap abap . . BAPIRET2#MESSAGE.")).IsTrue();
        // sy is built in: no symbol
        await AssertNothingAt(index, "zp.prog.abap", "lv = sy-subrc", "subrc");
    }

    [Test]
    public async Task DeepAndRecursiveChainsStayBounded()
    {
        // a structure that holds a reference to itself, followed through 200 components
        var chain = string.Concat(Enumerable.Repeat("->next", 200));
        var source = $"""
            REPORT zp.
            TYPES: BEGIN OF ty_node,
                     value TYPE i,
                     next  TYPE REF TO data,
                   END OF ty_node.
            DATA lr TYPE REF TO ty_node.
            START-OF-SELECTION.
              lr{chain}->value = 1.
            """;
        var index = Run(Program("zp", source));
        await Assert.That(index.Index.Documents.Single(d => d.RelativePath == "src/zp.prog.abap").Occurrences.Count).IsGreaterThan(0);
    }

    private static readonly Lazy<Indexed> Rap = new(() =>
    {
        var root = Path.Combine(AppContext.BaseDirectory, "testdata", "rap");
        var sources = Directory.EnumerateFiles(Path.Combine(root, "src")).ToDictionary(f => Path.GetFileName(f), File.ReadAllText, StringComparer.Ordinal);
        return new Indexed(IndexerTests.Build(root), sources);
    });

    private const string RapPackage = "scip-abap abap rap . ";

    [Test]
    [Arguments("%tky = key-%tky %control-TotalPrice", "TotalPrice", 0, "ZI_RAP_TRAVEL#TOTALPRICE.")]
    [Arguments("TO failed-travel.", "travel", 1, "ZI_RAP_TRAVEL#")]
    [Arguments("%element-BeginDate", "BeginDate", 0, "ZI_RAP_TRAVEL#BEGINDATE.")]
    [Arguments("WHERE BeginDate IS NOT INITIAL", "BeginDate", 0, "ZI_RAP_TRAVEL#BEGINDATE.")]
    [Arguments("WITH KEY TravelID = keys[ 1 ]-%tky-TravelID", "TravelID", 1, "ZI_RAP_TRAVEL#TRAVELID.")]
    [Arguments("%key-TravelID = entity-%key-TravelID", "TravelID", 0, "ZI_RAP_BOOKING#TRAVELID.")]
    [Arguments("%key-TravelID = entity-%key-TravelID", "TravelID", 1, "ZI_RAP_TRAVEL#TRAVELID.")]
    [Arguments("BookingID = booking-BookingID", "BookingID", 0, "ZI_RAP_BOOKING#BOOKINGID.")]
    [Arguments(") TO mapped-booking.", "booking", 1, "ZI_RAP_BOOKING#")]
    [Arguments("( %tky = key-%tky OverallStatus = 'A' )", "OverallStatus", 0, "ZI_RAP_TRAVEL#OVERALLSTATUS.")]
    [Arguments("APPEND VALUE #( %cid = travel-%cid TravelID", "TravelID", 0, "ZI_RAP_TRAVEL#TRAVELID.")]
    [Arguments("TO mapped-travel.", "travel", 1, "ZI_RAP_TRAVEL#")]
    public async Task RapDerivedTypesAreTypedWithTheirEntity(string line, string text, int nth, string symbol)
    {
        var found = At(Rap.Value, "zbp_i_rap_travel.clas.locals_imp.abap", line, text, nth);
        await Assert.That(found.Select(o => o.Symbol)).Contains(RapPackage + symbol);
    }

    [Test]
    public async Task EmlInlineResultsAndResponsesAreTyped()
    {
        const string file = "zcl_rap_travel_consumer.clas.abap";
        await Assert.That(At(Rap.Value, file, "( TravelID = iv_travel_id )", "TravelID").Select(o => o.Symbol)).Contains(RapPackage + "ZI_RAP_TRAVEL#TRAVELID.");
        await Assert.That(At(Rap.Value, file, "IF failed-travel IS NOT INITIAL", "travel").Select(o => o.Symbol)).Contains(RapPackage + "ZI_RAP_TRAVEL#");
        await Assert.That(At(Rap.Value, file, "ls_read-%data-Description", "Description").Select(o => o.Symbol)).Contains(RapPackage + "ZI_RAP_TRAVEL#DESCRIPTION.");
        await Assert.That(At(Rap.Value, file, "ls_read-%data-Description", "TravelID").Select(o => o.Symbol)).Contains(RapPackage + "ZI_RAP_TRAVEL#TRAVELID.");
        await Assert.That(At(Rap.Value, file, "ls_travel-description = ls_travel-agencyid", "agencyid").Select(o => o.Symbol)).Contains(RapPackage + "ZI_RAP_TRAVEL#AGENCYID.");
    }
}
