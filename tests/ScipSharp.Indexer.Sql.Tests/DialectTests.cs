using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>
/// The dialects that share a family parser (Snowflake, BigQuery, Redshift, the Spark family, Trino, DuckDB, ClickHouse,
/// Db2, Teradata, MariaDB, Greenplum, Vertica, Exasol, StarRocks, Materialize, Flink, Firebird, Informix): names and
/// aliases, case folding, lexical quirks, detection and dialect-specific DDL/DML resolution.
/// </summary>
public class DialectTests
{
    private static List<Token> Lex(string sql, SqlDialect d) =>
        SqlLexer.Lex(sql, d).Tokens.Where(t => t.Kind != TokenKind.EndOfFile).ToList();

    private static List<string> Refs(string sql, string text, SqlDialect d) =>
        TestSupport.SymbolsAt(TestSupport.IndexSql(sql, d), sql, text);

    private static List<string> Defs(string sql, string text, SqlDialect d) =>
        TestSupport.SymbolsAt(TestSupport.IndexSql(sql, d), sql, text, definitions: true);

    /// <summary>Unresolved tables and columns (schemas and databases that are only used, never created, do not count).</summary>
    private static List<string> UnresolvedObjects(Index index) =>
        [.. index.ExternalSymbols.Select(s => s.Symbol).Where(s => s.Contains('#', StringComparison.Ordinal))];

    // ------------------------------------------------------------ names, families, folding

    public static IEnumerable<(string Alias, SqlDialect Dialect)> Aliases() =>
    [
        ("snowflake", SqlDialect.Snowflake), ("bigquery", SqlDialect.BigQuery), ("bq", SqlDialect.BigQuery), ("redshift", SqlDialect.Redshift),
        ("databricks", SqlDialect.Databricks), ("spark", SqlDialect.SparkSql), ("sparksql", SqlDialect.SparkSql), ("hive", SqlDialect.Hive),
        ("impala", SqlDialect.Hive), ("trino", SqlDialect.Trino), ("presto", SqlDialect.Trino), ("athena", SqlDialect.Trino),
        ("duckdb", SqlDialect.DuckDb), ("clickhouse", SqlDialect.ClickHouse), ("db2", SqlDialect.Db2), ("teradata", SqlDialect.Teradata),
        ("mariadb", SqlDialect.MariaDb), ("greenplum", SqlDialect.Greenplum), ("vertica", SqlDialect.Vertica), ("exasol", SqlDialect.Exasol),
        ("starrocks", SqlDialect.StarRocks), ("doris", SqlDialect.StarRocks), ("materialize", SqlDialect.Materialize), ("flink", SqlDialect.Flink),
        ("firebird", SqlDialect.Firebird), ("informix", SqlDialect.Informix), ("SNOWFLAKE", SqlDialect.Snowflake),
    ];

    [Test]
    [MethodDataSource(nameof(Aliases))]
    public async Task ParsesDialectNamesAndAliases(string alias, SqlDialect expected)
    {
        await Assert.That(Dialects.TryParse(alias, out var d)).IsTrue();
        await Assert.That(d).IsEqualTo(expected);
    }

    [Test]
    public async Task EveryDialectHasRulesANameAndACoreFamily()
    {
        foreach (var d in Dialects.All)
        {
            await Assert.That(Dialects.TryParse(d.Name(), out var back) && back == d).IsTrue();
            await Assert.That(d.Family().IsCore()).IsTrue();
            await Assert.That(d.IsCore() == (d.Family() == d)).IsTrue();
        }

        await Assert.That(SqlDialect.Redshift.Family()).IsEqualTo(SqlDialect.Postgres);
        await Assert.That(SqlDialect.DuckDb.Family()).IsEqualTo(SqlDialect.Postgres);
        await Assert.That(SqlDialect.MariaDb.Family()).IsEqualTo(SqlDialect.MySql);
        await Assert.That(SqlDialect.Snowflake.Family()).IsEqualTo(SqlDialect.Ansi);
        await Assert.That(Dialects.TryParse("cobol", out _)).IsFalse();
    }

    [Test]
    public async Task CaseFoldingPerDialect()
    {
        await Assert.That(SqlDialect.Snowflake.Normalize("Orders", quoted: false)).IsEqualTo("ORDERS");
        await Assert.That(SqlDialect.Snowflake.Normalize("Orders", quoted: true)).IsEqualTo("Orders");
        await Assert.That(SqlDialect.Db2.Normalize("emp", quoted: false)).IsEqualTo("EMP");
        await Assert.That(SqlDialect.Exasol.Normalize("emp", quoted: false)).IsEqualTo("EMP");
        await Assert.That(SqlDialect.ClickHouse.Normalize("UserID", quoted: false)).IsEqualTo("UserID");
        await Assert.That(SqlDialect.Flink.Normalize("UserID", quoted: true)).IsEqualTo("UserID");
        // Redshift, DuckDB, Spark, BigQuery, Trino, Teradata compare case-insensitively even when quoted.
        await Assert.That(SqlDialect.Redshift.Normalize("Orders", quoted: true)).IsEqualTo("orders");
        await Assert.That(SqlDialect.DuckDb.Normalize("Orders", quoted: true)).IsEqualTo("orders");
        await Assert.That(SqlDialect.BigQuery.Normalize("Orders", quoted: true)).IsEqualTo("orders");
        // Greenplum and Materialize fold like PostgreSQL.
        await Assert.That(SqlDialect.Greenplum.Normalize("Orders", quoted: false)).IsEqualTo("orders");
        await Assert.That(SqlDialect.Greenplum.Normalize("Orders", quoted: true)).IsEqualTo("Orders");
        await Assert.That(SqlDialect.Snowflake.DefaultSchema()).IsEqualTo("PUBLIC");
        await Assert.That(SqlDialect.DuckDb.DefaultSchema()).IsEqualTo("main");
        await Assert.That(SqlDialect.Redshift.DefaultSchema()).IsEqualTo("public");
    }

    [Test]
    public async Task SnowflakeFoldsUnquotedNamesToUpperCase()
    {
        const string sql = "CREATE TABLE Orders (Id NUMBER, \"Note\" VARCHAR);\nSELECT \"ID\", ID, \"Note\" FROM ORDERS;";
        await Assert.That(Refs(sql, "\"ID\"", SqlDialect.Snowflake)).IsEquivalentTo(new[] { "PUBLIC/ORDERS#ID." });
        await Assert.That(Refs(sql, "ORDERS", SqlDialect.Snowflake)).IsEquivalentTo(new[] { "PUBLIC/ORDERS#" });
        await Assert.That(Refs(sql, "\"Note\"", SqlDialect.Snowflake).Last()).IsEqualTo("PUBLIC/ORDERS#Note.");
    }

    [Test]
    public async Task ClickHouseIsCaseSensitive()
    {
        const string sql = "CREATE TABLE t (UserID UInt64) ENGINE = MergeTree ORDER BY UserID;\nSELECT UserID, userid FROM t;";
        var index = TestSupport.IndexSql(sql, SqlDialect.ClickHouse);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "UserID,")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "UserID").Last()).IsEqualTo("default/t#UserID.");
        await Assert.That(index.ExternalSymbols.Select(s => TestSupport.Short(s.Symbol))).Contains("default/t#userid.");
    }

    // ------------------------------------------------------------ lexing

    [Test]
    public async Task SnowflakeLexing()
    {
        var t = Lex("SELECT $1, $min_id FROM @db.s.stage/path/ // trailing\n; x := $$ body; $$", SqlDialect.Snowflake);
        await Assert.That(t.Where(x => x.Kind == TokenKind.Variable).Select(x => x.Text).ToArray()).IsEquivalentTo(new[] { "$1", "$min_id", "@db.s.stage/path/" });
        await Assert.That(t.Last().Kind).IsEqualTo(TokenKind.String);
        await Assert.That(t.Last().Value).IsEqualTo(" body; ");
        await Assert.That(SqlLexer.Lex("SELECT 1 // c", SqlDialect.Snowflake).Comments.Single().Text).IsEqualTo("// c");
        // Snowflake only has $$ ... $$, not tagged dollar quotes.
        await Assert.That(Lex("$a$", SqlDialect.Snowflake).Any(x => x.Kind == TokenKind.String)).IsFalse();
        await Assert.That(SqlLexer.Lex("!set echo=true\nSELECT 1;", SqlDialect.Snowflake).Comments.Single().Text).IsEqualTo("!set echo=true");
    }

    [Test]
    public async Task BigQueryLexing()
    {
        var t = Lex("SELECT r'a\\d', b\"x\", '''multi\nline''', \"dq\" FROM `my-proj.ds.t` # comment", SqlDialect.BigQuery);
        await Assert.That(t.Count(x => x.Kind == TokenKind.String)).IsEqualTo(4);
        await Assert.That(t.First(x => x.Kind == TokenKind.String).Value).IsEqualTo("a\\d"); // raw: no escapes
        var names = t.Where(x => x.Kind == TokenKind.QuotedIdent).Select(x => x.Value).ToArray();
        await Assert.That(names).IsEquivalentTo(new[] { "my-proj", "ds", "t" });
        await Assert.That(t.Last().Text).IsEqualTo("t`");
        await Assert.That(SqlLexer.Lex("SELECT 1 # c", SqlDialect.BigQuery).Comments.Count).IsEqualTo(1);
    }

    [Test]
    public async Task SparkHiveAndClickHouseLexing()
    {
        var spark = Lex("SELECT \"str\\\"ing\", `col`, ${hiveconf:day} FROM t", SqlDialect.SparkSql);
        await Assert.That(spark[1].Kind).IsEqualTo(TokenKind.String);
        await Assert.That(spark[1].Value).IsEqualTo("str\"ing");
        await Assert.That(spark[3].Kind).IsEqualTo(TokenKind.QuotedIdent);
        await Assert.That(spark.Single(x => x.Kind == TokenKind.Variable).Text).IsEqualTo("${hiveconf:day}");

        var ch = Lex("SELECT {id:UInt32}, \"Col\" # note\n", SqlDialect.ClickHouse);
        await Assert.That(ch[1].Kind).IsEqualTo(TokenKind.Variable);
        await Assert.That(ch.Last().Kind).IsEqualTo(TokenKind.QuotedIdent);
    }

    [Test]
    public async Task Db2TerminatorsAndTeradataBteq()
    {
        const string db2 = "--#SET TERMINATOR @\nCREATE PROCEDURE p() BEGIN SELECT 1 FROM t; SELECT 2 FROM t; END@\nSELECT 3 FROM t@";
        var script = TestSupport.Parse(db2, SqlDialect.Db2);
        await Assert.That(script.Spans.Count).IsEqualTo(2);
        var bare = TestSupport.Parse("SELECT 1 FROM t\n@\nSELECT 2 FROM t\n@\n", SqlDialect.Db2);
        await Assert.That(bare.Spans.Count).IsEqualTo(2);

        var td = SqlLexer.Lex(".LOGON tdpid/user,pw\nSEL a FROM t;\n.QUIT", SqlDialect.Teradata);
        await Assert.That(td.Comments.Count).IsEqualTo(2);
        await Assert.That(td.Tokens[0].Upper).IsEqualTo("SELECT");
        await Assert.That(td.Tokens[0].Text).IsEqualTo("SEL");
    }

    [Test]
    public async Task FirebirdSetTermAndInformixComments()
    {
        const string fb = "SET TERM ^ ;\nCREATE PROCEDURE p AS BEGIN SELECT a FROM t INTO :x; SUSPEND; END^\nSET TERM ; ^\nSELECT 1 FROM t;";
        var script = TestSupport.Parse(fb, SqlDialect.Firebird);
        await Assert.That(script.Spans.Count).IsEqualTo(2);

        var ifx = SqlLexer.Lex("{ a comment }\nSELECT 1 FROM t;", SqlDialect.Informix);
        await Assert.That(ifx.Comments.Single().Text).IsEqualTo("{ a comment }");
        const string spl = "CREATE PROCEDURE p(n INT)\n  DEFINE x INT;\n  LET x = n;\n  UPDATE t SET a = x;\nEND PROCEDURE;\nSELECT 1 FROM t;";
        await Assert.That(TestSupport.Parse(spl, SqlDialect.Informix).Spans.Count).IsEqualTo(2);
    }

    // ------------------------------------------------------------ detection

    public static IEnumerable<(string Sql, SqlDialect Dialect)> DetectionSamples() =>
    [
        ("CREATE OR REPLACE STAGE s URL = 's3://b/'; SELECT v:a.b::string FROM t, LATERAL FLATTEN(input => v:items) f;", SqlDialect.Snowflake),
        ("SELECT * FROM `my-project.dataset.t` WHERE SAFE_DIVIDE(a, b) > 0;", SqlDialect.BigQuery),
        ("CREATE TABLE t (a INT ENCODE az64) DISTSTYLE KEY DISTKEY (a) SORTKEY (a);", SqlDialect.Redshift),
        ("CREATE TABLE t (a INT) USING DELTA; OPTIMIZE t ZORDER BY (a);", SqlDialect.Databricks),
        ("CREATE TABLE t (a INT) USING PARQUET TBLPROPERTIES ('x' = '1');", SqlDialect.SparkSql),
        ("CREATE TABLE t (a STRING) ROW FORMAT DELIMITED FIELDS TERMINATED BY ',' STORED AS TEXTFILE;", SqlDialect.Hive),
        ("CREATE TABLE t WITH (format = 'ORC', partitioned_by = ARRAY['d']) AS SELECT approx_distinct(x) FROM s;", SqlDialect.Trino),
        ("SELECT * FROM read_parquet('x.parquet'); CREATE MACRO m(a) AS a + 1;", SqlDialect.DuckDb),
        ("CREATE TABLE t (a UInt64) ENGINE = MergeTree ORDER BY a;", SqlDialect.ClickHouse),
        ("--#SET TERMINATOR @\nSELECT 1 FROM SYSIBM.SYSDUMMY1@", SqlDialect.Db2),
        ("CREATE MULTISET TABLE t, NO FALLBACK (a INT) PRIMARY INDEX (a);", SqlDialect.Teradata),
        ("CREATE TABLE t (a INT) WITH SYSTEM VERSIONING ENGINE=InnoDB;", SqlDialect.MariaDb),
        ("CREATE TABLE t (a int) WITH (appendoptimized=true) DISTRIBUTED BY (a);", SqlDialect.Greenplum),
        ("CREATE PROJECTION p AS SELECT a FROM t SEGMENTED BY HASH(a) ALL NODES KSAFE 1;", SqlDialect.Vertica),
        ("CREATE OR REPLACE PYTHON3 SCALAR SCRIPT s(a INT) RETURNS INT AS def run(ctx): return 1\n/", SqlDialect.Exasol),
        ("CREATE TABLE t (a INT) DUPLICATE KEY(a) DISTRIBUTED BY HASH(a) BUCKETS 8;", SqlDialect.StarRocks),
        ("CREATE SOURCE s FROM KAFKA CONNECTION k (TOPIC 't') FORMAT AVRO USING CONFLUENT SCHEMA REGISTRY CONNECTION c ENVELOPE UPSERT;", SqlDialect.Materialize),
        ("CREATE TABLE t (a INT, ts TIMESTAMP(3), WATERMARK FOR ts AS ts) WITH ('connector' = 'kafka');", SqlDialect.Flink),
        ("SET TERM ^ ;\nRECREATE PROCEDURE p AS BEGIN SUSPEND; END^", SqlDialect.Firebird),
        ("CREATE PROCEDURE p() DEFINE x INT; FOREACH SELECT a INTO x FROM t END FOREACH; END PROCEDURE;", SqlDialect.Informix),
    ];

    [Test]
    [MethodDataSource(nameof(DetectionSamples))]
    public async Task DetectsDialect(string sql, SqlDialect expected)
    {
        await Assert.That(Dialects.Detect([sql])).IsEqualTo(expected);
    }

    [Test]
    public async Task CoreDialectsStillWinTheirOwnSyntax()
    {
        // Shared syntax ($$, ::, `x`, @x) does not move a file to a newer dialect, nor do the newer dialects' weak words.
        await Assert.That(Dialects.Detect(["CREATE FUNCTION f() RETURNS int AS $$ SELECT 1::int $$ LANGUAGE sql;"])).IsEqualTo(SqlDialect.Postgres);
        await Assert.That(Dialects.Detect(["SELECT `a` FROM `t` WHERE x = @v; CREATE TABLE t (id INT AUTO_INCREMENT);"])).IsEqualTo(SqlDialect.MySql);
        await Assert.That(Dialects.Detect(["SELECT ROW_NUMBER() OVER (ORDER BY a) FROM t QUALIFY 1 = 1;"])).IsEqualTo(SqlDialect.Ansi);
        // ...but a newer dialect's own signs beat them.
        await Assert.That(Dialects.Detect(["CREATE PROCEDURE p() RETURNS INT LANGUAGE JAVASCRIPT AS $$ return 1; $$;"])).IsEqualTo(SqlDialect.Snowflake);
    }

    [Test]
    public async Task ExtensionsImplyDialects()
    {
        await Assert.That(Dialects.FromExtension(".hql")).IsEqualTo(SqlDialect.Hive);
        await Assert.That(Dialects.FromExtension(".BTEQ")).IsEqualTo(SqlDialect.Teradata);
        await Assert.That(Dialects.FromExtension(".sql")).IsNull();
        var index = TestSupport.IndexFiles(new Dictionary<string, string> { ["etl/load.hql"] = "CREATE TABLE T (A STRING);\nSELECT a FROM t;" });
        await Assert.That(index.Documents.Single().Occurrences.Count).IsGreaterThan(2);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    [Test]
    public async Task ProjectDialectAppliesToFilesWithOnlySharedSyntax()
    {
        // In a Snowflake project, a file with nothing but $$ bodies is Snowflake (upper-case folding), not PostgreSQL.
        var index = TestSupport.IndexFiles(new Dictionary<string, string>
        {
            ["a.sql"] = "CREATE TRANSIENT TABLE t (id NUMBER, v VARIANT);\nCREATE STAGE s;",
            ["b.sql"] = "CREATE PROCEDURE p() RETURNS NUMBER LANGUAGE SQL AS $$ BEGIN RETURN (SELECT COUNT(id) FROM t); END; $$;",
        });
        var b = index.Documents.Single(d => d.RelativePath == "b.sql");
        await Assert.That(b.Occurrences.Select(o => TestSupport.Short(o.Symbol))).Contains("PUBLIC/T#ID.");
    }

    // ------------------------------------------------------------ Snowflake

    [Test]
    public async Task SnowflakeScriptingVariablesAreLocals()
    {
        const string sql = """
            CREATE TABLE t (id NUMBER);
            CREATE PROCEDURE p() RETURNS NUMBER LANGUAGE SQL AS
            $$
            DECLARE
              total NUMBER DEFAULT 0;
              c1 CURSOR FOR SELECT id FROM t;
            BEGIN
              LET n NUMBER := 1;
              FOR r IN c1 DO
                total := total + n;
              END FOR;
              RETURN total;
            END;
            $$;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Snowflake);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "total", definitions: true)).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "total").Count).IsEqualTo(3);
        await Assert.That(TestSupport.SymbolsAt(index, sql, " n", definitions: true).Count + TestSupport.SymbolsAt(index, sql, "n", definitions: true).Count).IsGreaterThan(0);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "c1")).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "id").Last()).IsEqualTo("PUBLIC/T#ID.");
    }

    [Test]
    public async Task SnowflakeJavaScriptBodiesAreOpaque()
    {
        const string sql = "CREATE TABLE t (id NUMBER);\nCREATE FUNCTION f(x NUMBER) RETURNS NUMBER LANGUAGE JAVASCRIPT AS $$ return X + t.id; $$;";
        await Assert.That(Refs(sql, "id;", SqlDialect.Snowflake)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(TestSupport.IndexSql(sql, SqlDialect.Snowflake), sql, "id").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SnowflakeSemiStructuredPathsAreNotColumns()
    {
        const string sql = "CREATE TABLE raw (src VARIANT, id NUMBER);\nSELECT src:customer.name::STRING AS n, src:\"items\"[0].sku, id FROM raw;";
        var index = TestSupport.IndexSql(sql, SqlDialect.Snowflake);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "src")).IsEquivalentTo(new[] { "PUBLIC/RAW#SRC.", "PUBLIC/RAW#SRC." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "customer")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "sku")).IsEmpty();
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    [Test]
    public async Task SnowflakeCloneStreamCopyIntoAndIdentifier()
    {
        const string sql = """
            CREATE TABLE db1.s.orders (id NUMBER, amount NUMBER);
            CREATE TABLE db1.s.orders_dev CLONE db1.s.orders;
            CREATE STREAM db1.s.order_changes ON TABLE db1.s.orders;
            COPY INTO db1.s.orders (id, amount) FROM (SELECT $1, $2 FROM @db1.s.stage/) FILE_FORMAT = (TYPE = CSV);
            SELECT amount FROM db1.s.orders_dev;
            SELECT id FROM db1.s.order_changes;
            SELECT o.amount FROM IDENTIFIER('db1.s.orders') o;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Snowflake);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "order_changes", definitions: true)).IsEquivalentTo(new[] { "DB1/S/ORDER_CHANGES#" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "'db1.s.orders'")).Contains("DB1/S/ORDERS#");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "amount)")).IsEmpty();
        await Assert.That(index.ExternalSymbols.Where(s => s.Symbol.Contains("AMOUNT", StringComparison.Ordinal) || s.Symbol.Contains("#ID.", StringComparison.Ordinal))).IsEmpty();
    }

    [Test]
    public async Task LambdaParametersShadowColumns()
    {
        const string sql = "CREATE TABLE t (x INT, arr ARRAY);\nSELECT transform(arr, x -> x + 1), (a, b) -> a + b FROM t;";
        foreach (var d in new[] { SqlDialect.Snowflake, SqlDialect.Databricks, SqlDialect.Trino, SqlDialect.DuckDb, SqlDialect.ClickHouse })
        {
            var index = TestSupport.IndexSql(sql, d);
            await Assert.That(TestSupport.Lint(index)).IsEmpty();
            var xs = TestSupport.SymbolsAt(index, sql, "x");
            await Assert.That(xs.Count).IsEqualTo(1); // the use in the body; the column definition is not a reference
            await Assert.That(xs[0]).IsEqualTo("local");
            await Assert.That(TestSupport.SymbolsAt(index, sql, "a", definitions: true)).IsEquivalentTo(new[] { "local" });
        }
    }

    // ------------------------------------------------------------ BigQuery

    [Test]
    public async Task BigQueryUnnestAliasAndScriptVariables()
    {
        const string sql = """
            CREATE TABLE `p.ds.orders` (id INT64, items ARRAY<STRUCT<sku STRING>>);
            DECLARE n INT64 DEFAULT 0;
            SET n = (SELECT COUNT(*) FROM ds.orders);
            SELECT o.id, item.sku, off FROM `p.ds.orders` o, UNNEST(o.items) AS item WITH OFFSET AS off WHERE o.id > n;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.BigQuery);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "orders`").Last()).IsEqualTo("p/ds/orders#");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "orders")).IsEquivalentTo(new[] { "p/ds/orders#" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "item")).IsEquivalentTo(new[] { "local" });
        // DECLAREd script variables live for the whole script: both later uses of n resolve to the declaration.
        await Assert.That(TestSupport.SymbolsAt(index, sql, "n")).IsEquivalentTo(new[] { "local", "local" });
    }

    [Test]
    public async Task BigQueryDatePartsAndHyphenatedProjects()
    {
        const string sql = "CREATE TABLE t (d DATE, month INT64);\nSELECT DATE_DIFF(d, d, MONTH), DATE_TRUNC(d, WEEK(MONDAY)), month FROM my-proj.ds.t, t;";
        var index = TestSupport.IndexSql(sql, SqlDialect.BigQuery);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "MONTH")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "my-proj")).IsEquivalentTo(new[] { "my-proj/" });
        await Assert.That(index.ExternalSymbols.Select(s => TestSupport.Short(s.Symbol)).Any(s => s.Contains("monday", StringComparison.OrdinalIgnoreCase))).IsFalse();
    }

    // ------------------------------------------------------------ Spark / Hive / Databricks

    [Test]
    public async Task SparkLateralViewDefinesItsColumns()
    {
        const string sql = "CREATE TABLE people (name STRING, tags ARRAY<STRING>);\nSELECT name, tag FROM people LATERAL VIEW OUTER explode(tags) t AS tag;";
        var index = TestSupport.IndexSql(sql, SqlDialect.SparkSql);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "tag", definitions: true)).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "tags")).IsEquivalentTo(new[] { "default/people#tags." });
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    [Test]
    public async Task HivePartitionColumnsAndMultiInsert()
    {
        const string sql = """
            CREATE TABLE logs (msg STRING) PARTITIONED BY (dt STRING) STORED AS ORC;
            CREATE TABLE errors (msg STRING);
            FROM logs l
            INSERT OVERWRITE TABLE errors SELECT l.msg WHERE l.dt = '2024-01-01';
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Hive);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "dt", definitions: true)).IsEquivalentTo(new[] { "default/logs#dt." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "dt ")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "l.dt".Substring(2))).IsEquivalentTo(new[] { "default/logs#dt." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "errors")).Contains("default/errors#");
    }

    [Test]
    public async Task DatabricksUnityCatalogNames()
    {
        const string sql = "CREATE CATALOG main;\nCREATE SCHEMA main.gold;\nCREATE TABLE main.gold.t (a INT) USING DELTA;\nUSE CATALOG main;\nSELECT a FROM gold.t VERSION AS OF 3;";
        var index = TestSupport.IndexSql(sql, SqlDialect.Databricks);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "gold", definitions: true)).IsEquivalentTo(new[] { "main/gold/" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "a FROM")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "t VERSION".Split(' ')[0]).Last()).IsEqualTo("main/gold/t#");
    }

    // ------------------------------------------------------------ Redshift / Trino / DuckDB

    [Test]
    public async Task RedshiftDdlAndPartiQlNavigation()
    {
        const string sql = """
            CREATE TABLE s (id INT ENCODE az64 DISTKEY, attrs SUPER) DISTSTYLE KEY SORTKEY (id);
            SELECT o.id, tag FROM s AS o, o.attrs.tags AS tag;
            UNLOAD ('SELECT id FROM s') TO 's3://b/x' IAM_ROLE 'r';
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Redshift);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "attrs").Last()).IsEqualTo("public/s#attrs.");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "tag")[0]).IsEqualTo("local");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "id").Last()).IsEqualTo("public/s#id."); // inside the UNLOAD string
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    [Test]
    public async Task TrinoUnnestWithOrdinalityAndRowTypes()
    {
        const string sql = "CREATE TABLE hive.web.v (refs ARRAY(VARCHAR), geo ROW(country VARCHAR));\nSELECT r.ref, r.n FROM hive.web.v CROSS JOIN UNNEST(refs) WITH ORDINALITY AS r (ref, n);";
        var index = TestSupport.IndexSql(sql, SqlDialect.Trino);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "refs")).IsEquivalentTo(new[] { "hive/web/v#refs." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ref")).IsEquivalentTo(new[] { "local" });
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    [Test]
    public async Task DuckDbFromFirstMacrosAndStarModifiers()
    {
        const string sql = """
            CREATE TABLE z (id INTEGER, borough VARCHAR);
            CREATE MACRO plus_one(a) AS a + 1;
            FROM z WHERE borough = 'x';
            FROM z SELECT plus_one(id) AS n;
            SELECT * EXCLUDE (borough) FROM z;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.DuckDb);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "borough =")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "borough").Last()).IsEqualTo("main/z#borough.");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "plus_one(id)".Substring(0, 8)).Last()).IsEqualTo("main/plus_one().");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "a + 1".Substring(0, 1)).Count).IsGreaterThanOrEqualTo(1);
    }

    // ------------------------------------------------------------ ClickHouse

    [Test]
    public async Task ClickHouseArrayJoinScalarWithAndMaterializedViewTarget()
    {
        const string sql = """
            CREATE TABLE ev ON CLUSTER c (UserID UInt64, Tags Array(String)) ENGINE = MergeTree ORDER BY UserID;
            CREATE TABLE agg (UserID UInt64) ENGINE = Memory;
            CREATE MATERIALIZED VIEW mv TO agg AS SELECT UserID FROM ev;
            WITH 5 AS lim SELECT tag FROM ev FINAL ARRAY JOIN Tags AS tag PREWHERE UserID > lim LIMIT 1 BY UserID SETTINGS max_threads = 1;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.ClickHouse);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "agg AS")).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "agg")[0]).IsEqualTo("default/agg#");
        await Assert.That(TestSupport.SymbolsAt(index, sql, "lim").Count).IsEqualTo(1);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "tag FROM".Substring(0, 3)).First()).IsEqualTo("local");
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    // ------------------------------------------------------------ Db2 / Teradata / others

    [Test]
    public async Task Db2SqlPlLocalsAliasesAndSpecialRegisters()
    {
        const string sql = """
            CREATE TABLE emp (empno CHAR(6), salary DECIMAL(9,2))@
            CREATE ALIAS e FOR TABLE emp@
            CREATE PROCEDURE p (IN pct DECIMAL(5,2))
            BEGIN
              DECLARE v CHAR(6);
              DECLARE done INT DEFAULT 0;
              DECLARE c1 CURSOR WITH HOLD FOR SELECT empno FROM emp;
              DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = 1;
              FETCH c1 INTO v;
              UPDATE emp SET salary = salary * pct WHERE empno = v;
            END@
            SELECT CURRENT TIMESTAMP, salary FROM e@
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Db2);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "done").All(s => s == "local")).IsTrue();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "c1")).IsEquivalentTo(new[] { "local" });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "HOLD", definitions: true)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "TIMESTAMP", definitions: true)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "e")).Contains("default/E#");
    }

    [Test]
    public async Task TeradataMacrosAndAbbreviations()
    {
        const string sql = """
            CREATE MULTISET TABLE db.sales, NO FALLBACK (id INTEGER, amt DECIMAL(9,2) FORMAT 'ZZ9.99') PRIMARY INDEX (id);
            CREATE VOLATILE TABLE vt AS (SEL id, SUM(amt) AS total FROM db.sales GROUP BY 1) WITH DATA ON COMMIT PRESERVE ROWS;
            REPLACE MACRO db.m (p INTEGER) AS (SEL amt FROM db.sales WHERE id = :p;);
            EXEC db.m(1);
            SEL total FROM vt SAMPLE 5;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.Teradata);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(TestSupport.SymbolsAt(index, sql, "total", definitions: true)).IsEquivalentTo(new[] { "default/vt#total." });
        await Assert.That(TestSupport.SymbolsAt(index, sql, "m(1)".Substring(0, 1)).Count).IsGreaterThanOrEqualTo(1);
        await Assert.That(TestSupport.SymbolsAt(index, sql, ":p")).IsEquivalentTo(new[] { "db/m(integer).(p)" });
        await Assert.That(UnresolvedObjects(index)).IsEmpty();
    }

    [Test]
    public async Task BestEffortDialectsIndexTheirKeyDdl()
    {
        var samples = new (SqlDialect Dialect, string Sql, string Defined)[]
        {
            (SqlDialect.Greenplum, "CREATE TABLE t (a int) DISTRIBUTED BY (a);\nSELECT a FROM t;", "public/t#a."),
            (SqlDialect.Vertica, "CREATE TABLE t (a INT ENCODING RLE) ORDER BY a SEGMENTED BY HASH(a) ALL NODES;\nSELECT a FROM t;", "public/t#a."),
            (SqlDialect.Exasol, "CREATE TABLE t (a INT, DISTRIBUTE BY a);\nSELECT a FROM t;", "default/T#A."),
            (SqlDialect.StarRocks, "CREATE TABLE t (a INT) DUPLICATE KEY(a) DISTRIBUTED BY HASH(a) BUCKETS 8;\nSELECT a FROM t;", "default/t#a."),
            (SqlDialect.MariaDb, "CREATE TABLE t (a INT) WITH SYSTEM VERSIONING;\nSELECT a FROM t FOR SYSTEM_TIME ALL;", "default/t#a."),
            (SqlDialect.Materialize, "CREATE MATERIALIZED VIEW mv IN CLUSTER c AS SELECT 1 AS a;\nSELECT a FROM mv;", "public/mv#a."),
            (SqlDialect.Flink, "CREATE TABLE T (A INT, ts TIMESTAMP(3), WATERMARK FOR ts AS ts) WITH ('connector' = 'kafka');\nSELECT A FROM T;", "default/T#A."),
            (SqlDialect.Firebird, "SET TERM ^ ;\nCREATE TABLE t (a INTEGER)^\nSET TERM ; ^\nSELECT a FROM t;", "default/T#A."),
            (SqlDialect.Informix, "CREATE TABLE t (a SERIAL8, b LVARCHAR) LOCK MODE ROW;\nSELECT a FROM t;", "default/t#a."),
        };
        foreach (var (d, sql, defined) in samples)
        {
            var index = TestSupport.IndexSql(sql, d);
            await Assert.That(TestSupport.Lint(index)).IsEmpty();
            var refs = index.Documents.Single().Occurrences.Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0).Select(o => TestSupport.Short(o.Symbol));
            await Assert.That(refs).Contains(defined);
            await Assert.That(UnresolvedObjects(index)).IsEmpty();
        }
    }
}
