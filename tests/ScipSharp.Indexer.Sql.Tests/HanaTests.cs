using System.Diagnostics;
using ScipSharp.Indexer.Sql.Hdi;
using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>SAP HANA SQL / SQLScript and the HDI design-time artefacts (JSON, XML, CDS).</summary>
public class HanaTests
{
    private static List<Token> Lex(string sql) =>
        SqlLexer.Lex(sql, SqlDialect.Hana).Tokens.Where(t => t.Kind != TokenKind.EndOfFile).ToList();

    private static List<string> Refs(string sql, string text) =>
        TestSupport.SymbolsAt(TestSupport.IndexSql(sql, SqlDialect.Hana), sql, text);

    /// <summary>The symbols at each occurrence of <paramref name="needle"/> in document <paramref name="path"/> of a multi-file index.</summary>
    private static List<string> At(Index index, IReadOnlyDictionary<string, string> files, string path, string needle, bool definitions = false)
    {
        var text = files[path];
        var doc = index.Documents.Single(d => d.RelativePath == path);
        var source = new SourceText(text);
        var result = new List<string>();
        for (var from = text.IndexOf(needle, StringComparison.Ordinal); from >= 0; from = text.IndexOf(needle, from + needle.Length, StringComparison.Ordinal))
        {
            var (line, col) = source.Position(from);
            result.AddRange(doc.Occurrences
                .Where(o => ((o.SymbolRoles & (int)SymbolRole.Definition) != 0) == definitions && o.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col && r.EndCharacter == col + needle.Length)
                .Select(o => TestSupport.Short(o.Symbol)));
        }

        return result;
    }

    // ------------------------------------------------------------ dialect, lexer, case folding

    [Test]
    public async Task DialectNamesAndDetection()
    {
        await Assert.That(Dialects.TryParse("hana", out var d) && d == SqlDialect.Hana).IsTrue();
        await Assert.That(Dialects.TryParse("sqlscript", out var s) && s == SqlDialect.Hana).IsTrue();
        await Assert.That(SqlDialect.Hana.Name()).IsEqualTo("hana");
        const string proc = "CREATE PROCEDURE p (OUT t TABLE (a INT)) LANGUAGE SQLSCRIPT READS SQL DATA AS BEGIN t = SELECT 1 AS a FROM DUMMY; END;";
        await Assert.That(Dialects.Detect([proc])).IsEqualTo(SqlDialect.Hana);
        await Assert.That(Dialects.Detect(["CREATE COLUMN TABLE \"com.acme::T\" (ID INTEGER);"])).IsEqualTo(SqlDialect.Hana);
    }

    [Test]
    public async Task LexesVariablesNamespacedNamesAndTempTables()
    {
        var tokens = Lex("SELECT * FROM :lt_x JOIN \"com.acme::Orders\" o ON o.id = :lv_id, #tmp; x := ::SQL_ERROR_CODE;");
        await Assert.That(tokens.Where(t => t.Kind == TokenKind.Variable).Select(t => t.Text).ToArray()).IsEquivalentTo(new[] { ":lt_x", ":lv_id" });
        await Assert.That(tokens.Single(t => t.Kind == TokenKind.QuotedIdent).Value).IsEqualTo("com.acme::Orders");
        await Assert.That(tokens.Any(t => t is { Kind: TokenKind.Word, Text: "#tmp" })).IsTrue();
        await Assert.That(tokens.Any(t => t.IsOp(":="))).IsTrue();
        await Assert.That(tokens.Any(t => t.IsOp("::"))).IsTrue();
    }

    [Test]
    public async Task FoldsUnquotedNamesToUpperCase()
    {
        const string sql = "CREATE COLUMN TABLE Orders (Id INTEGER, \"Name\" NVARCHAR(10));\nSELECT ID, \"Name\" FROM ORDERS;\nSELECT * FROM \"Orders\";";
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ORDERS")).IsEquivalentTo(new[] { "default/ORDERS#" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ID")).IsEquivalentTo(new[] { "default/ORDERS#ID." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "\"Name\"")).IsEquivalentTo(new[] { "default/ORDERS#Name." });
        // A quoted mixed-case name is a different (unresolved) table.
        await Assert.That(TestSupport.SymbolsAt(index, sql, "\"Orders\"")).IsEquivalentTo(new[] { "default/Orders#" });
    }

    // ------------------------------------------------------------ SQLScript

    [Test]
    public async Task TableVariablesAreDeclaredByAssignment()
    {
        const string sql = """
            CREATE COLUMN TABLE t (id INTEGER, amount DECIMAL(10, 2));
            CREATE PROCEDURE p (OUT ex_total DECIMAL(10, 2)) LANGUAGE SQLSCRIPT AS
            BEGIN
              lt_big = SELECT id, amount AS amt FROM t WHERE amount > 10;
              SELECT SUM(b.amt) INTO ex_total FROM :lt_big AS b;
              lt_big = SELECT * FROM :lt_big WHERE id > 1;
            END;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        var defs = TestSupport.SymbolsAt(index, sql, "lt_big", definitions: true);
        await Assert.That(defs).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "lt_big")).Count().IsEqualTo(1); // the second assignment
        await Assert.That(TestSupport.SymbolsAt(index, sql, ":lt_big")).Count().IsEqualTo(2);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "amt").Count).IsEqualTo(1); // b.amt → the select alias
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ex_total")).IsEquivalentTo(new[] { "default/P().(EX_TOTAL)" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "id > 1")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "id").Last()).IsEqualTo("default/T#ID.");
    }

    [Test]
    public async Task TableParametersDeclarationsAndCursorLoops()
    {
        const string sql = """
            CREATE TYPE tt AS TABLE (k INTEGER, v NVARCHAR(10));
            CREATE PROCEDURE p (IN it TABLE (k INTEGER), OUT ot tt) LANGUAGE SQLSCRIPT AS
            BEGIN
              DECLARE lt TABLE (k INTEGER, total INTEGER);
              DECLARE lt2 LIKE :lt;
              DECLARE CURSOR c FOR SELECT k, v FROM :ot;
              lt = SELECT i.k, 0 AS total FROM :it AS i;
              lt2 = SELECT * FROM :lt;
              FOR r AS c DO
                SELECT r.v FROM :lt2 WHERE total = 0;
              END FOR;
              ot = SELECT k, v FROM :ot;
            END;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, ":it")).IsEquivalentTo(new[] { "default/P().(IT)" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "v")).IsEquivalentTo(new[] { "default/TT#V.", "default/TT#V.", "default/TT#V." }); // cursor, r.v, ot
        await Assert.That(TestSupport.SymbolsAt(index, sql, "r", definitions: true)).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "total").Count).IsEqualTo(1); // lt2 LIKE :lt → lt's column
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ot =")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ot")).Contains("default/P().(OT)");
    }

    [Test]
    public async Task AnonymousBlocksScalarFunctionsAndHandlers()
    {
        const string sql = """
            CREATE COLUMN TABLE t (id INTEGER);
            CREATE FUNCTION f (x INTEGER) RETURNS result INTEGER LANGUAGE SQLSCRIPT AS
            BEGIN
              DECLARE EXIT HANDLER FOR SQL_ERROR_CODE 301 BEGIN result := -1; END;
              SELECT COUNT(*) INTO result FROM t WHERE id = :x;
            END;
            DO (IN p_id INTEGER => 1) BEGIN
              DECLARE n INTEGER;
              SELECT f(:p_id) INTO n FROM DUMMY;
            END;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "result", definitions: true)).IsEquivalentTo(new[] { "default/F().(RESULT)" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "result")).IsEquivalentTo(new[] { "default/F().(RESULT)", "default/F().(RESULT)" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, ":p_id")).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "f(")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "DUMMY")).IsEmpty(); // the SYS dummy table is not an unresolved table
        await Assert.That(index.ExternalSymbols.Select(e => TestSupport.Short(e.Symbol))).DoesNotContain("default/DUMMY#");
    }

    [Test]
    public async Task LibrariesAreNamespacesWithMembers()
    {
        const string sql = """
            CREATE LIBRARY lib LANGUAGE SQLSCRIPT AS BEGIN
              PUBLIC VARIABLE counter INTEGER DEFAULT 0;
              PUBLIC PROCEDURE bump (IN n INTEGER) AS BEGIN counter = :counter + :n; END;
            END;
            DO BEGIN CALL lib:bump(1); END;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "bump", definitions: true)).IsEquivalentTo(new[] { "default/LIB/BUMP()." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "bump")).IsEquivalentTo(new[] { "default/LIB/BUMP()." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, ":counter")).IsEquivalentTo(new[] { "default/LIB/COUNTER." });
    }

    [Test]
    public async Task SqlSynonymsResolveColumnsThroughTheirTarget()
    {
        const string sql = """
            CREATE SYNONYM s FOR app.orders;
            CREATE COLUMN TABLE app.orders (id INTEGER, amount INTEGER);
            SELECT amount FROM s WHERE s.id = 1;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hana);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "s", definitions: true)).IsEquivalentTo(new[] { "default/S#" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "orders")).IsEquivalentTo(new[] { "APP/ORDERS#" }); // forward target
        await Assert.That(TestSupport.SymbolsAt(index, sql, "amount")).Contains("APP/ORDERS#AMOUNT.");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "id")).Contains("APP/ORDERS#ID.");
        var info = index.Documents.Single().Symbols.Single(s => TestSupport.Short(s.Symbol) == "default/S#");
        await Assert.That(info.Relationships.Select(r => TestSupport.Short(r.Symbol))).IsEquivalentTo(new[] { "APP/ORDERS#" });
    }

    // ------------------------------------------------------------ HDI artefacts

    [Test]
    public async Task HdiArtefactsFeedOneCatalog()
    {
        var files = new Dictionary<string, string>
        {
            ["db/src/.hdinamespace"] = """{ "name": "acme", "subfolder": "append" }""",
            ["db/src/data/T.hdbtable"] = "COLUMN TABLE \"acme.data::T\" (\"ID\" INTEGER, \"VAL\" NVARCHAR(10))",
            ["db/src/syn.hdbsynonym"] = """{ "acme::REMOTE": { "target": { "object": "RT", "schema": "EXT" } } }""",
            ["db/cfg/syn.hdbsynonymconfig"] = """{ "acme::REMOTE": { "target": { "object": "RT2", "schema": "EXT" } } }""",
            ["db/src/p.hdbprocedure"] = "PROCEDURE \"acme::p\" () AS BEGIN SELECT \"VAL\" FROM \"acme.data::T\"; SELECT * FROM \"acme::REMOTE\"; END",
            ["db/src/r.hdbrole"] = """{ "role": { "name": "acme::r", "object_privileges": [ { "name": "acme.data::T", "type": "TABLE", "privileges": ["SELECT"] }, { "name": "acme::p", "type": "PROCEDURE", "privileges": ["EXECUTE"] } ] } }""",
            ["db/src/data/T.hdbtabledata"] = """{ "imports": [ { "target_table": "acme.data::T", "import_settings": { "import_columns": ["ID", "VAL"] } } ] }""",
        };
        var index = TestSupport.IndexFiles(files);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Select(d => d.RelativePath)).DoesNotContain("db/src/.hdinamespace");
        await Assert.That(index.Documents.Single(d => d.RelativePath.EndsWith(".hdbrole", StringComparison.Ordinal)).Language).IsEqualTo("JSON");
        await Assert.That(At(index, files, "db/src/p.hdbprocedure", "\"VAL\"")).IsEquivalentTo(new[] { "default/`acme.data::T`#VAL." });
        await Assert.That(At(index, files, "db/src/syn.hdbsynonym", "acme::REMOTE", definitions: true)).IsEquivalentTo(new[] { "default/`acme::REMOTE`#" });
        await Assert.That(At(index, files, "db/src/syn.hdbsynonym", "RT")).IsEquivalentTo(new[] { "EXT/RT#" });
        await Assert.That(At(index, files, "db/src/syn.hdbsynonym", "EXT")).IsEquivalentTo(new[] { "EXT/" });
        await Assert.That(At(index, files, "db/cfg/syn.hdbsynonymconfig", "acme::REMOTE")).IsEquivalentTo(new[] { "default/`acme::REMOTE`#" });
        await Assert.That(At(index, files, "db/cfg/syn.hdbsynonymconfig", "RT2")).IsEquivalentTo(new[] { "EXT/RT2#" });
        await Assert.That(At(index, files, "db/src/r.hdbrole", "acme.data::T")).IsEquivalentTo(new[] { "default/`acme.data::T`#" });
        await Assert.That(At(index, files, "db/src/r.hdbrole", "acme::p")).IsEquivalentTo(new[] { "default/`acme::p`()." });
        await Assert.That(At(index, files, "db/src/data/T.hdbtabledata", "VAL")).IsEquivalentTo(new[] { "default/`acme.data::T`#VAL." });
    }

    [Test]
    public async Task CalculationViewsReferenceSourcesAndColumns()
    {
        const string xml = """
            <?xml version="1.0" encoding="UTF-8"?>
            <Calculation:scenario xmlns:Calculation="http://www.sap.com/ndb/BiModelCalculation.ecore" id="acme::CV" dataCategory="DIMENSION">
              <dataSources>
                <DataSource id="SRC"><resourceUri>acme::T</resourceUri></DataSource>
                <DataSource id="OLD" type="DATA_BASE_TABLE"><columnObject schemaName="S" columnObjectName="LEGACY"/></DataSource>
              </dataSources>
              <calculationViews>
                <calculationView xsi:type="Calculation:ProjectionView" id="P">
                  <viewAttributes><viewAttribute id="A"/><viewAttribute id="B"/></viewAttributes>
                  <calculatedViewAttributes>
                    <calculatedViewAttribute id="C"><formula>&quot;A&quot; + "B" + if("A" &gt; 0, 1, 0)</formula></calculatedViewAttribute>
                  </calculatedViewAttributes>
                  <input node="#SRC">
                    <mapping target="A" source="X"/>
                    <mapping target="B" source="Y"/>
                  </input>
                </calculationView>
              </calculationViews>
              <logicalModel id="P">
                <attributes>
                  <attribute id="A"><keyMapping columnObjectName="P" columnName="A"/></attribute>
                  <attribute id="B$local"><keyMapping columnObjectName="P" columnName="B"/></attribute>
                </attributes>
                <calculatedAttributes>
                  <calculatedAttribute id="D"><keyCalculation><formula>"A"</formula></keyCalculation></calculatedAttribute>
                </calculatedAttributes>
              </logicalModel>
            </Calculation:scenario>
            """;
        var files = new Dictionary<string, string>
        {
            ["t.hdbtable"] = "COLUMN TABLE \"acme::T\" (\"X\" INTEGER, \"Y\" INTEGER)",
            ["cv.hdbcalculationview"] = xml,
            ["q.sql"] = "SELECT \"A\", \"D\" FROM \"acme::CV\";",
        };
        var index = TestSupport.IndexFiles(files);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(At(index, files, "cv.hdbcalculationview", "acme::CV", definitions: true)).IsEquivalentTo(new[] { "default/`acme::CV`#" });
        await Assert.That(At(index, files, "cv.hdbcalculationview", "acme::T")).IsEquivalentTo(new[] { "default/`acme::T`#" });
        await Assert.That(At(index, files, "cv.hdbcalculationview", "LEGACY")).IsEquivalentTo(new[] { "S/LEGACY#" });
        await Assert.That(At(index, files, "cv.hdbcalculationview", "X")).IsEquivalentTo(new[] { "default/`acme::T`#X." });
        await Assert.That(At(index, files, "cv.hdbcalculationview", "SRC")).IsEquivalentTo(new[] { "local" }); // node="#SRC" (the hash is skipped)
        await Assert.That(At(index, files, "cv.hdbcalculationview", "\"A\"").Count).IsEqualTo(0); // occurrences exclude quotes
        await Assert.That(At(index, files, "q.sql", "\"A\"")).IsEquivalentTo(new[] { "default/`acme::CV`#A." });
        await Assert.That(At(index, files, "q.sql", "\"D\"")).IsEquivalentTo(new[] { "default/`acme::CV`#D." });
        var doc = index.Documents.Single(d => d.RelativePath == "cv.hdbcalculationview");
        await Assert.That(doc.Language).IsEqualTo("XML");
        var a = doc.Symbols.Single(s => TestSupport.Short(s.Symbol) == "default/`acme::CV`#A.");
        await Assert.That(a.Relationships.Select(r => TestSupport.Short(r.Symbol))).IsEquivalentTo(new[] { "default/`acme::T`#X." });
        await Assert.That(doc.Symbols.Any(s => s.Symbol.Contains("B$local", StringComparison.Ordinal))).IsFalse();
    }

    [Test]
    public async Task HanaCdsEntitiesBecomeTables()
    {
        var files = new Dictionary<string, string>
        {
            ["src/.hdinamespace"] = """{ "name": "acme", "subfolder": "ignore" }""",
            ["src/model.hdbcds"] = """
                context Shop {
                  entity Item { key ID : Integer; NAME : String(10); OWNER : Association to Item; };
                  view Names as select from Item { NAME };
                };
                """,
            ["src/q.sql"] = "SELECT \"NAME\", \"OWNER.ID\" FROM \"acme::Shop.Item\";",
        };
        var index = TestSupport.IndexFiles(files);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(At(index, files, "src/model.hdbcds", "Item {", definitions: false)).IsEmpty();
        await Assert.That(At(index, files, "src/model.hdbcds", "Names", definitions: true)).IsEquivalentTo(new[] { "default/`acme::Shop.Names`#" });
        await Assert.That(At(index, files, "src/q.sql", "\"NAME\"")).IsEquivalentTo(new[] { "default/`acme::Shop.Item`#NAME." });
        // The association's generated column is not modelled, but resolves under the (opaque) entity table.
        await Assert.That(At(index, files, "src/q.sql", "\"OWNER.ID\"")).IsEquivalentTo(new[] { "default/`acme::Shop.Item`#`OWNER.ID`." });
    }

    [Test]
    public async Task NamespaceRules()
    {
        var rules = new Dictionary<string, (string, bool)> { ["db/src"] = ("acme", true), ["db/src/fixed"] = ("other", false) };
        await Assert.That(SqlProjectIndexer.NamespaceOf("db/src/a/b/x.hdbcds", rules)).IsEqualTo("acme.a.b");
        await Assert.That(SqlProjectIndexer.NamespaceOf("db/src/x.hdbcds", rules)).IsEqualTo("acme");
        await Assert.That(SqlProjectIndexer.NamespaceOf("db/src/fixed/sub/x.hdbcds", rules)).IsEqualTo("other");
        await Assert.That(SqlProjectIndexer.NamespaceOf("other/x.hdbcds", rules)).IsEqualTo("");
        await Assert.That(HdiArtifacts.ReadNamespace("""{"name": "n", "subfolder": "append"}""")).IsEqualTo(("n", true));
    }

    // ------------------------------------------------------------ robustness

    [Test]
    [Arguments("{")]
    [Arguments("{\"a\": ")]
    [Arguments("{\"SYN\": {\"target\": {\"object\": \"T\", \"schema\": ")]
    [Arguments("[1, 2,, ]")]
    [Arguments("\"unterminated")]
    [Arguments("{\"a\": {\"target\": 5}, \"b\": [], \"\": {}}")]
    [Arguments("/* comment */ { \"X\": { \"target\": { \"object\": \"T\" } }, } // trailing")]
    public async Task MalformedJsonArtefactsAreTolerated(string json)
    {
        var index = TestSupport.IndexFiles(new Dictionary<string, string> { ["a.hdbsynonym"] = json, ["b.hdbrole"] = json, ["c.hdbgrants"] = json, ["d.hdbtabledata"] = json });
        await Assert.That(index.Documents.Count).IsEqualTo(4);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    [Test]
    [Arguments("<")]
    [Arguments("<Calculation:scenario id=\"x\"")]
    [Arguments("<scenario id=\"V\"><dataSources><DataSource id=\"D\"><resourceUri>T")]
    [Arguments("<scenario id='V'><calculationViews><calculationView id='N'><input node='#'><mapping target='' source=''/></input></calculationView></calculationViews><logicalModel id='N'/></scenario>")]
    [Arguments("<!DOCTYPE x [<!ENTITY e SYSTEM \"file:///etc/passwd\">]><scenario id=\"&e;\"/>")]
    [Arguments("<scenario id=\"V\"><![CDATA[ <logicalModel> ]]></scenario><!-- unterminated")]
    public async Task MalformedXmlArtefactsAreTolerated(string xml)
    {
        var index = TestSupport.IndexFiles(new Dictionary<string, string> { ["v.hdbcalculationview"] = xml, ["p.hdbanalyticprivilege"] = xml });
        await Assert.That(index.Documents.Count).IsEqualTo(2);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    [Test]
    public async Task DeeplyNestedArtefactsDoNotOverflowOrGoQuadratic()
    {
        const int n = 200_000;
        var json = new string('[', n) + new string(']', n);
        var xml = "<scenario id=\"V\">" + string.Concat(Enumerable.Repeat("<a x=\"1\">", n)) + string.Concat(Enumerable.Repeat("</a>", n)) + "</scenario>";
        var cds = string.Concat(Enumerable.Repeat("context C { ", 20_000)) + "entity E { key ID : Integer; };" + new string('}', 20_000);
        var entities = new string('&', n) + "$$" + string.Concat(Enumerable.Repeat("$$x ", 20_000));
        var files = new Dictionary<string, string>
        {
            ["a.hdbsynonym"] = json,
            ["b.hdbcalculationview"] = xml,
            ["c.hdbcds"] = cds,
            ["d.hdbcalculationview"] = "<scenario id=\"V\"><calculationViews><calculationView id=\"N\"><filter>" + entities + "</filter></calculationView></calculationViews></scenario>",
        };
        Index? index = null;
        var sw = Stopwatch.StartNew();
        var thread = new Thread(() => index = TestSupport.IndexFiles(files), maxStackSize: 512 * 1024);
        thread.Start();
        thread.Join();
        sw.Stop();
        await Assert.That(index).IsNotNull();
        await Assert.That(index!.Documents.Count).IsEqualTo(4);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(20));
    }

    [Test]
    public async Task DeepSqlScriptBlocksAreBounded()
    {
        const int n = 5_000;
        var sql = "CREATE PROCEDURE p AS BEGIN " + string.Concat(Enumerable.Repeat("BEGIN lt = SELECT 1 AS a FROM DUMMY; ", n)) + string.Concat(Enumerable.Repeat("END; ", n)) + "END;"
            + "\nDO BEGIN " + string.Concat(Enumerable.Repeat("IF 1 = 1 THEN ", n)) + "x := 1;" + string.Concat(Enumerable.Repeat(" END IF;", n)) + " END;";
        Index? index = null;
        var sw = Stopwatch.StartNew();
        var thread = new Thread(() => index = TestSupport.IndexSql(sql, SqlDialect.Hana), maxStackSize: 512 * 1024);
        thread.Start();
        thread.Join();
        await Assert.That(index).IsNotNull();
        await Assert.That(TestSupport.Lint(index!)).IsEmpty();
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(20));
    }
}
