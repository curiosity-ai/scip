namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// The abapGit objects that are not code and the code that names them: messages, screens and their flow logic, transactions,
/// authorization objects, transformations, the names one object's XML gives another, and the repository settings and packages.
/// Each test indexes a small generated project and checks the symbols at exact ranges.
/// </summary>
public class ObjectTests
{
    private const string Package = "scip-abap abap p . ";
    private const string External = "scip-abap abap . . ";

    private const string Head = """<?xml version="1.0" encoding="utf-8"?>""";

    private const string Msag = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_MSAG" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <T100A>
            <ARBGB>ZMSG</ARBGB>
            <MASTERLANG>E</MASTERLANG>
            <STEXT>Order messages</STEXT>
           </T100A>
           <T100>
            <T100>
             <SPRSL>E</SPRSL>
             <ARBGB>ZMSG</ARBGB>
             <MSGNR>001</MSGNR>
             <TEXT>Order &amp;1 not found</TEXT>
            </T100>
            <T100>
             <SPRSL>E</SPRSL>
             <ARBGB>ZMSG</ARBGB>
             <MSGNR>002</MSGNR>
             <TEXT>Order &amp;1 is locked</TEXT>
            </T100>
           </T100>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string ProgXml = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_PROG" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <PROGDIR>
            <NAME>ZP</NAME>
            <SUBC>M</SUBC>
           </PROGDIR>
           <DYNPROS>
            <item>
             <HEADER>
              <PROGRAM>ZP</PROGRAM>
              <SCREEN>0100</SCREEN>
              <LANGUAGE>E</LANGUAGE>
              <DESCRIPT>Order list</DESCRIPT>
              <TYPE>N</TYPE>
              <NEXTSCREEN>0200</NEXTSCREEN>
             </HEADER>
             <FLOW_LOGIC>
              <RPY_DYFLOW>
               <LINE>PROCESS BEFORE OUTPUT.</LINE>
              </RPY_DYFLOW>
              <RPY_DYFLOW>
               <LINE> MODULE status_0100.</LINE>
              </RPY_DYFLOW>
              <RPY_DYFLOW>
               <LINE>PROCESS AFTER INPUT.</LINE>
              </RPY_DYFLOW>
              <RPY_DYFLOW>
               <LINE> FIELD gv_order MODULE check_order ON REQUEST.</LINE>
              </RPY_DYFLOW>
              <RPY_DYFLOW>
               <LINE>* MODULE old_check.</LINE>
              </RPY_DYFLOW>
             </FLOW_LOGIC>
            </item>
            <item>
             <HEADER>
              <PROGRAM>ZP</PROGRAM>
              <SCREEN>0200</SCREEN>
              <LANGUAGE>E</LANGUAGE>
              <DESCRIPT>Order detail</DESCRIPT>
              <TYPE>N</TYPE>
              <NEXTSCREEN>0200</NEXTSCREEN>
             </HEADER>
            </item>
           </DYNPROS>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Program = """
        REPORT zp MESSAGE-ID zmsg.
        CONSTANTS: BEGIN OF gc_locked,
                     msgid TYPE symsgid VALUE 'ZMSG',
                     msgno TYPE symsgno VALUE '002',
                     attr1 TYPE scx_attrname VALUE '',
                   END OF gc_locked.
        CONSTANTS gc_class TYPE symsgid VALUE 'ZMSG'.
        DATA gv_order TYPE i.
        DATA gv_status TYPE zstatus.

        START-OF-SELECTION.
          MESSAGE e001.
          MESSAGE w002(zmsg) WITH gv_order.
          MESSAGE ID 'ZMSG' TYPE 'I' NUMBER '001'.
          MESSAGE ID gc_class TYPE 'I' NUMBER 002.
          MESSAGE i100(00).
          CALL SCREEN 100.
          SET SCREEN 0.
          LEAVE TO SCREEN '0200'.
          CALL TRANSACTION 'ZTX'.
          LEAVE TO TRANSACTION 'VA01'.
          AUTHORITY-CHECK OBJECT 'Z_ORDER' ID 'ACTVT' FIELD '03' ID 'ZORDTYPE' DUMMY.
          CALL TRANSFORMATION zorder_xml SOURCE order = gv_order RESULT XML DATA(xml).

        MODULE status_0100 OUTPUT.
        ENDMODULE.

        MODULE check_order INPUT.
        ENDMODULE.

        FORM check_order.
        ENDFORM.
        """;

    private const string Tran = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_TRAN" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <TSTC>
            <TCODE>ZTX</TCODE>
            <PGMNA>ZP</PGMNA>
            <DYPNO>0100</DYPNO>
           </TSTC>
           <TSTCT>
            <SPRSL>E</SPRSL>
            <TCODE>ZTX</TCODE>
            <TTEXT>Orders</TTEXT>
           </TSTCT>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Dtel = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_DTEL" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD04V>
            <ROLLNAME>ZSTATUS</ROLLNAME>
            <DDLANGUAGE>E</DDLANGUAGE>
            <DOMNAME>ZSTATUS</DOMNAME>
            <DDTEXT>Order status</DDTEXT>
            <REFKIND>D</REFKIND>
           </DD04V>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Doma = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_DOMA" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD01V>
            <DOMNAME>ZSTATUS</DOMNAME>
            <DDLANGUAGE>E</DDLANGUAGE>
            <DATATYPE>CHAR</DATATYPE>
            <LENG>000001</LENG>
            <OUTPUTLEN>000001</OUTPUTLEN>
            <DDTEXT>Order status</DDTEXT>
           </DD01V>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Suso = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_SUSO" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <TOBJ>
            <OBJCT>Z_ORDER</OBJCT>
            <FIEL1>ACTVT</FIEL1>
            <FIEL2>ZORDTYPE</FIEL2>
           </TOBJ>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Clas = """
        CLASS zcl_orders DEFINITION PUBLIC CREATE PUBLIC.
          PUBLIC SECTION.
            METHODS check.
        ENDCLASS.
        CLASS zcl_orders IMPLEMENTATION.
          METHOD check.
            MESSAGE e001.
          ENDMETHOD.
        ENDCLASS.
        """;

    private const string ClasXml = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_CLAS" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <VSEOCLASS>
            <CLSNAME>ZCL_ORDERS</CLSNAME>
            <LANGU>E</LANGU>
            <DESCRIPT>Orders</DESCRIPT>
            <MSG_ID>ZMSG</MSG_ID>
            <STATE>1</STATE>
            <CLSCCINCL>X</CLSCCINCL>
            <FIXPT>X</FIXPT>
            <UNICODE>X</UNICODE>
           </VSEOCLASS>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private const string Sicf = Head + """

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_SICF" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <URL>/sap/bc/zorders/</URL>
           <ICFSERVICE>
            <ICF_NAME>ZORDERS</ICF_NAME>
           </ICFSERVICE>
           <ICFHANDLER_TABLE>
            <ICFHANDLER>
             <ICF_NAME>ZORDERS</ICF_NAME>
             <ICFORDER>01</ICFORDER>
             <ICFHANDLER>ZCL_ORDERS</ICFHANDLER>
            </ICFHANDLER>
           </ICFHANDLER_TABLE>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    private static readonly Lazy<Indexed> Objects = new(() => Run(
        new AbapIndexerSettings(PackageName: "p"),
        ("src/zmsg.msag.xml", Msag), ("src/zp.prog.abap", Program), ("src/zp.prog.xml", ProgXml), ("src/ztx.tran.xml", Tran),
        ("src/zstatus.dtel.xml", Dtel), ("src/zstatus.doma.xml", Doma), ("src/z_order.suso.xml", Suso),
        ("src/zcl_orders.clas.abap", Clas), ("src/zcl_orders.clas.xml", ClasXml), ("src/zorders.sicf.xml", Sicf)));

    private static Indexed Run(AbapIndexerSettings settings, params (string Path, string Text)[] files)
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-objects-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var (path, text) in files)
            {
                var full = Path.Combine(root, path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, text);
            }

            return new Indexed(IndexerTests.Build(root, settings), files.ToDictionary(f => f.Path, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>The symbols of the occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the line containing <paramref name="line"/>.</summary>
    private static List<string> At(string file, string line, string text, int nth = 0, Indexed? index = null)
    {
        index ??= Objects.Value;
        var document = index.Index.Documents.Single(d => d.RelativePath == file);
        var rows = index.Sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.Contains(line, StringComparison.Ordinal));
        if (row < 0)
        {
            throw new InvalidOperationException($"no line with '{line}' in {file}");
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

    private static List<string> Definitions(string file, Indexed? index = null) =>
        [.. (index ?? Objects.Value).Index.Documents.Single(d => d.RelativePath == file).Occurrences
            .Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0).Select(o => o.Symbol)];

    private static SymbolInformation Info(string symbol, Indexed? index = null) =>
        (index ?? Objects.Value).Index.Documents.SelectMany(d => d.Symbols).Single(s => s.Symbol == symbol);

    // ------------------------------------------------------------------ messages
    [Test]
    public async Task MessagesAreDefinedInTheirClass()
    {
        await Assert.That(At("src/zmsg.msag.xml", "<MSGNR>001", "001")).Contains(Package + "MSAG/ZMSG#001.");
        await Assert.That(At("src/zmsg.msag.xml", "<MSGNR>002", "002")).Contains(Package + "MSAG/ZMSG#002.");
        await Assert.That(Definitions("src/zmsg.msag.xml")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(Info(Package + "MSAG/ZMSG#001.").Documentation).Contains("Order &1 not found");
    }

    [Test]
    public async Task MessageStatementsReferenceTheMessage()
    {
        // the program's MESSAGE-ID, an explicit class, MESSAGE ID … NUMBER with literals and with a constant
        await Assert.That(At("src/zp.prog.abap", "REPORT zp", "zmsg")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE e001.", "001")).Contains(Package + "MSAG/ZMSG#001.");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE w002(zmsg)", "002")).Contains(Package + "MSAG/ZMSG#002.");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE w002(zmsg)", "zmsg")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE ID 'ZMSG'", "ZMSG")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE ID 'ZMSG'", "001")).Contains(Package + "MSAG/ZMSG#001.");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE ID gc_class", "gc_class")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(At("src/zp.prog.abap", "MESSAGE ID gc_class", "002")).Contains(Package + "MSAG/ZMSG#002.");
        // a message class outside the sources is external
        await Assert.That(At("src/zp.prog.abap", "MESSAGE i100(00)", "100")).Contains(External + "MSAG/00#100.");
    }

    [Test]
    public async Task T100KeysAndClassMessageIds()
    {
        await Assert.That(At("src/zp.prog.abap", "msgid TYPE symsgid", "ZMSG")).Contains(Package + "MSAG/ZMSG#");
        await Assert.That(At("src/zp.prog.abap", "msgno TYPE symsgno", "002")).Contains(Package + "MSAG/ZMSG#002.");
        // a global class takes the message class of its .clas.xml
        await Assert.That(At("src/zcl_orders.clas.abap", "MESSAGE e001.", "001")).Contains(Package + "MSAG/ZMSG#001.");
        await Assert.That(At("src/zcl_orders.clas.xml", "<MSG_ID>", "ZMSG")).Contains(Package + "MSAG/ZMSG#");
    }

    // ------------------------------------------------------------------ screens
    [Test]
    public async Task ScreensAndFlowLogic()
    {
        await Assert.That(At("src/zp.prog.xml", "<SCREEN>0100", "0100")).Contains(Package + "ZP/0100#");
        await Assert.That(At("src/zp.prog.xml", "<NEXTSCREEN>0200", "0200")).Contains(Package + "ZP/0200#");
        await Assert.That(Info(Package + "ZP/0100#").Documentation).Contains("Order list");
        await Assert.That(At("src/zp.prog.xml", "MODULE status_0100", "status_0100")).Contains(Package + "ZP/STATUS_0100(module).");
        await Assert.That(At("src/zp.prog.xml", "MODULE check_order", "check_order")).Contains(Package + "ZP/CHECK_ORDER(module).");
        await Assert.That(At("src/zp.prog.xml", "MODULE old_check", "old_check")).IsEmpty();
    }

    [Test]
    public async Task ModulesAreDefinedApartFromForms()
    {
        await Assert.That(At("src/zp.prog.abap", "MODULE status_0100 OUTPUT", "status_0100")).Contains(Package + "ZP/STATUS_0100(module).");
        await Assert.That(At("src/zp.prog.abap", "MODULE check_order INPUT", "check_order")).Contains(Package + "ZP/CHECK_ORDER(module).");
        await Assert.That(At("src/zp.prog.abap", "FORM check_order", "check_order")).DoesNotContain(Package + "ZP/CHECK_ORDER(module).");
    }

    [Test]
    public async Task ScreenStatements()
    {
        await Assert.That(At("src/zp.prog.abap", "CALL SCREEN 100", "100")).Contains(Package + "ZP/0100#");
        await Assert.That(At("src/zp.prog.abap", "LEAVE TO SCREEN '0200'", "0200")).Contains(Package + "ZP/0200#");
        await Assert.That(At("src/zp.prog.abap", "SET SCREEN 0", "0")).IsEmpty();
    }

    // ------------------------------------------------------------------ transactions, authorizations, transformations
    [Test]
    public async Task Transactions()
    {
        await Assert.That(Definitions("src/ztx.tran.xml")).Contains(Package + "TRAN/ZTX#");
        await Assert.That(At("src/ztx.tran.xml", "<PGMNA>", "ZP")).Contains(Package + "ZP/");
        await Assert.That(At("src/zp.prog.abap", "CALL TRANSACTION 'ZTX'", "ZTX")).Contains(Package + "TRAN/ZTX#");
        await Assert.That(At("src/zp.prog.abap", "LEAVE TO TRANSACTION 'VA01'", "VA01")).Contains(External + "TRAN/VA01#");
    }

    [Test]
    public async Task AuthorizationChecks()
    {
        await Assert.That(At("src/zp.prog.abap", "AUTHORITY-CHECK", "Z_ORDER")).Contains(Package + "SUSO/Z_ORDER#");
        await Assert.That(At("src/zp.prog.abap", "AUTHORITY-CHECK", "ACTVT")).Contains(External + "AUTH/ACTVT#");
        await Assert.That(At("src/zp.prog.abap", "AUTHORITY-CHECK", "ZORDTYPE")).Contains(External + "AUTH/ZORDTYPE#");
        await Assert.That(At("src/z_order.suso.xml", "<FIEL2>", "ZORDTYPE")).Contains(External + "AUTH/ZORDTYPE#");
    }

    [Test]
    public async Task Transformations() =>
        await Assert.That(At("src/zp.prog.abap", "CALL TRANSFORMATION", "zorder_xml")).Contains(External + "XSLT/ZORDER_XML#");

    // ------------------------------------------------------------------ names in XML
    [Test]
    public async Task ADomainIsNotTheDataElementOfTheSameName()
    {
        await Assert.That(Definitions("src/zstatus.dtel.xml")).Contains(Package + "ZSTATUS#");
        await Assert.That(Definitions("src/zstatus.doma.xml")).Contains(Package + "DOMA/ZSTATUS#");
        await Assert.That(At("src/zstatus.dtel.xml", "<DOMNAME>", "ZSTATUS")).Contains(Package + "DOMA/ZSTATUS#");
        await Assert.That(At("src/zp.prog.abap", "DATA gv_status", "zstatus")).Contains(Package + "ZSTATUS#");
        await Assert.That(At("src/zp.prog.abap", "DATA gv_status", "zstatus")).DoesNotContain(Package + "DOMA/ZSTATUS#");
    }

    [Test]
    public async Task IcfHandlers() =>
        await Assert.That(At("src/zorders.sicf.xml", "<ICFHANDLER>ZCL", "ZCL_ORDERS")).Contains(Package + "ZCL_ORDERS#");

    // ------------------------------------------------------------------ repository settings and packages
    private const string AbapGit = Head + """

        <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
         <asx:values>
          <DATA>
           <MASTER_LANGUAGE>E</MASTER_LANGUAGE>
           <STARTING_FOLDER>/src/</STARTING_FOLDER>
           <FOLDER_LOGIC>PREFIX</FOLDER_LOGIC>
           <IGNORE>
            <item>/src/zignored*</item>
           </IGNORE>
          </DATA>
         </asx:values>
        </asx:abap>
        """;

    private static string Devc(string text) => Head + $"""

        <abapGit version="v1.0.0" serializer="LCL_OBJECT_DEVC" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DEVC>
            <CTEXT>{text}</CTEXT>
           </DEVC>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    private static Indexed Repository(string? rootPackage) => Run(
        new AbapIndexerSettings(PackageName: "p", RootPackage: rootPackage),
        (".abapgit.xml", AbapGit), ("src/package.devc.xml", Devc("Orders")), ("src/sub/package.devc.xml", Devc("Order pricing")),
        ("src/zp1.prog.abap", "REPORT zp1."), ("src/sub/zp2.prog.abap", "REPORT zp2."),
        ("src/zignored.prog.abap", "REPORT zignored."), ("other/zp3.prog.abap", "REPORT zp3."));

    [Test]
    public async Task OnlyTheStartingFolderIsRead()
    {
        var documents = Repository(null).Index.Documents.Select(d => d.RelativePath).ToList();
        await Assert.That(documents).Contains("src/zp1.prog.abap");
        await Assert.That(documents).Contains("src/sub/zp2.prog.abap");
        await Assert.That(documents).DoesNotContain("src/zignored.prog.abap");
        await Assert.That(documents).DoesNotContain("other/zp3.prog.abap");
    }

    [Test]
    public async Task PackagesFollowTheFolderLogic()
    {
        var named = Repository("zorders");
        await Assert.That(At("src/package.devc.xml", "<CTEXT>", "Orders", index: named)).Contains(Package + "DEVC/ZORDERS#");
        await Assert.That(At("src/sub/package.devc.xml", "<CTEXT>", "Order pricing", index: named)).Contains(Package + "DEVC/ZORDERS_SUB#");

        // without the root package, a package is known by its folder
        var unnamed = Repository(null);
        await Assert.That(At("src/sub/package.devc.xml", "<CTEXT>", "Order pricing", index: unnamed)).Contains(Package + "DEVC/`SRC/SUB`#");
    }

    [Test]
    public async Task FullFolderLogicNamesPackagesByTheirFolder()
    {
        var full = Run(
            new AbapIndexerSettings(PackageName: "p"),
            (".abapgit.xml", AbapGit.Replace("PREFIX", "FULL", StringComparison.Ordinal)), ("src/zorders_pricing/package.devc.xml", Devc("Order pricing")),
            ("src/zorders_pricing/zp.prog.abap", "REPORT zp."));
        await Assert.That(At("src/zorders_pricing/package.devc.xml", "<CTEXT>", "Order pricing", index: full)).Contains(Package + "DEVC/ZORDERS_PRICING#");
    }
}
