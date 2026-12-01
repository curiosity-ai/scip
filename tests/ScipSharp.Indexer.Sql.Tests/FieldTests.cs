namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>
/// Fields below the column: STRUCT / ROW / Tuple / OBJECT / composite and object types where the schema is declared,
/// resolved through aliases, CTEs, views, UNNEST and procedural variables; semi-structured paths stay at the column.
/// </summary>
public class FieldTests
{
    private static List<string> Refs(string sql, string text, SqlDialect d) =>
        TestSupport.SymbolsAt(TestSupport.IndexSql(sql, d), sql, text);

    private static List<string> Defs(string sql, string text, SqlDialect d) =>
        TestSupport.SymbolsAt(TestSupport.IndexSql(sql, d), sql, text, definitions: true);

    private static async Task AssertLintClean(Index index) => await Assert.That(TestSupport.Lint(index)).IsEmpty();

    // ------------------------------------------------------------ BigQuery

    private const string BigQuerySchema = """
        CREATE TABLE ds.orders (
          id INT64,
          customer STRUCT<name STRING, address STRUCT<city STRING, zip STRING>>,
          items ARRAY<STRUCT<sku STRING, qty INT64>>
        );

        """;

    [Test]
    public async Task BigQueryStructFieldsAreDefinedBelowTheColumn()
    {
        var sql = BigQuerySchema;
        await Assert.That(Defs(sql, "name", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.name."]);
        await Assert.That(Defs(sql, "city", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.address.city."]);
        await Assert.That(Defs(sql, "sku", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#items.sku."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.BigQuery));
    }

    [Test]
    public async Task BigQueryStructPathsResolveThroughAliasesAndUnqualifiedColumns()
    {
        var sql = BigQuerySchema + """
            SELECT o.customer.name, customer.address.city, o.customer.address.zip AS z
            FROM ds.orders AS o
            WHERE o.customer.address.City = 'x'
            GROUP BY customer.name;
            """;
        await Assert.That(Refs(sql, "name", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.name.", "ds/orders#customer.name."]);
        await Assert.That(Refs(sql, "city", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.address.city."]);
        await Assert.That(Refs(sql, "City", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.address.city."]);
        await Assert.That(Refs(sql, "zip", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.address.zip."]);
        await Assert.That(Refs(sql, "address", SqlDialect.BigQuery)).IsEquivalentTo(
            ["ds/orders#customer.address.", "ds/orders#customer.address.", "ds/orders#customer.address."]);
    }

    [Test]
    public async Task BigQueryUnnestNamesTheElement()
    {
        var sql = BigQuerySchema + """
            SELECT o.id, it.sku, qty
            FROM ds.orders AS o, UNNEST(o.items) AS it
            WHERE it.qty > 1;
            SELECT i.sku FROM ds.orders AS o2, o2.items AS i;
            SELECT o3.items[OFFSET(0)].sku FROM ds.orders AS o3;
            """;
        await Assert.That(Refs(sql, "sku", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#items.sku.", "ds/orders#items.sku.", "ds/orders#items.sku."]);
        await Assert.That(Refs(sql, "qty", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#items.qty.", "ds/orders#items.qty."]);
    }

    [Test]
    public async Task BigQueryFieldsFlowThroughCtesAndViews()
    {
        var sql = BigQuerySchema + """
            CREATE VIEW ds.v AS SELECT id, customer AS c FROM ds.orders;
            WITH x AS (SELECT customer FROM ds.orders), y AS (SELECT c AS cc FROM ds.v)
            SELECT x.customer.name, (SELECT y.cc.address.zip FROM y) FROM x;
            SELECT v.c.name FROM ds.v AS v;
            """;
        await Assert.That(Refs(sql, "name", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.name.", "ds/orders#customer.name."]);
        await Assert.That(Refs(sql, "zip", SqlDialect.BigQuery)).IsEquivalentTo(["ds/orders#customer.address.zip."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.BigQuery));
    }

    [Test]
    public async Task BigQueryStructLiteralsAndVariables()
    {
        var sql = """
            DECLARE cfg STRUCT<lim INT64, tag STRING>;
            DECLARE d DEFAULT STRUCT(1 AS lo, 2 AS hi);
            SELECT cfg.lim, d.hi;
            WITH s AS (SELECT STRUCT(1 AS k, 'x' AS w) AS rec)
            SELECT rec.k FROM s;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.BigQuery);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "lim").Count).IsEqualTo(1);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "hi").Count).IsEqualTo(1);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "k").Count).IsEqualTo(1);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "lim")[0]).IsEqualTo("local");
        await AssertLintClean(index);
    }

    [Test]
    public async Task BigQueryTableAndDatasetNamesAreCaseSensitive()
    {
        var sql = """
            CREATE SCHEMA `proj.Sales`;
            CREATE TABLE Sales.Orders (Id INT64);
            CREATE TABLE Sales.orders (id INT64, note STRING);
            SELECT o.ID, ORDERS.id FROM Sales.Orders o, Sales.Orders;
            SELECT note FROM Sales.orders;
            SELECT * FROM sales.Orders;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.BigQuery);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Orders", definitions: true)).IsEquivalentTo(["proj/Sales/Orders#"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "orders", definitions: true)).IsEquivalentTo(["proj/Sales/orders#"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "ID")).IsEquivalentTo(["proj/Sales/Orders#id."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "note")).IsEquivalentTo(["proj/Sales/orders#note."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Orders")).IsEquivalentTo(["proj/Sales/Orders#", "proj/Sales/Orders#", "sales/Orders#"]);
        await AssertLintClean(index);
    }

    // ------------------------------------------------------------ Spark family, Trino, DuckDB, ClickHouse, Snowflake

    [Test]
    [Arguments(SqlDialect.Databricks)]
    [Arguments(SqlDialect.SparkSql)]
    [Arguments(SqlDialect.Hive)]
    public async Task SparkStructAndMapFields(SqlDialect d)
    {
        var sql = """
            CREATE TABLE ev (id INT, payload STRUCT<user: STRUCT<uid: BIGINT, name: STRING>, tags: ARRAY<STRING>>, attrs MAP<STRING, STRUCT<v: INT>>, hits ARRAY<STRUCT<url:STRING,ms:INT>>);
            SELECT e.payload.user.uid, payload.user.name FROM ev e;
            SELECT h.url FROM ev LATERAL VIEW explode(hits) t AS h;
            SELECT inline_hit.ms FROM ev LATERAL VIEW OUTER explode(ev.hits) x AS inline_hit;
            """;
        await Assert.That(Refs(sql, "uid", d)).IsEquivalentTo(["default/ev#payload.user.uid."]);
        await Assert.That(Refs(sql, "name", d)).IsEquivalentTo(["default/ev#payload.user.name."]);
        await Assert.That(Refs(sql, "url", d)).IsEquivalentTo(["default/ev#hits.url."]);
        await Assert.That(Refs(sql, "ms", d)).IsEquivalentTo(["default/ev#hits.ms."]);
        await Assert.That(Defs(sql, "v", d)).IsEquivalentTo(["default/ev#attrs.v."]);
        await AssertLintClean(TestSupport.IndexSql(sql, d));
    }

    [Test]
    public async Task TrinoRowFieldsAndUnnest()
    {
        var sql = """
            CREATE TABLE hive.web.visits (id BIGINT, geo ROW(country VARCHAR, city ROW(name VARCHAR, pop BIGINT)), pages ARRAY(ROW(path VARCHAR, ms INTEGER)));
            SELECT v.geo.city.name, geo.country FROM hive.web.visits v;
            SELECT p.path, u.ms FROM hive.web.visits CROSS JOIN UNNEST(pages) AS p
              CROSS JOIN UNNEST(pages) AS u(path2, ms);
            """;
        await Assert.That(Refs(sql, "name", SqlDialect.Trino)).IsEquivalentTo(["hive/web/visits#geo.city.name."]);
        await Assert.That(Refs(sql, "country", SqlDialect.Trino)).IsEquivalentTo(["hive/web/visits#geo.country."]);
        await Assert.That(Refs(sql, "path", SqlDialect.Trino)).IsEquivalentTo(["hive/web/visits#pages.path."]);
        await Assert.That(Refs(sql, "ms", SqlDialect.Trino).Count).IsEqualTo(1);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.Trino));
    }

    [Test]
    public async Task DuckDbStructTypesAndLiterals()
    {
        var sql = """
            CREATE TABLE pts (id INTEGER, pos STRUCT(x DOUBLE, y DOUBLE), tags STRUCT(k VARCHAR, v VARCHAR)[]);
            SELECT p.pos.x, (pos).y FROM pts p;
            WITH c AS (SELECT {'lat': 1.5, 'lon': id} AS loc FROM pts) SELECT c.loc.lat FROM c;
            SELECT t.k FROM pts, UNNEST(tags) AS t;
            """;
        await Assert.That(Refs(sql, "x", SqlDialect.DuckDb)).IsEquivalentTo(["main/pts#pos.x."]);
        await Assert.That(Refs(sql, "y", SqlDialect.DuckDb)).IsEquivalentTo(["main/pts#pos.y."]);
        await Assert.That(Refs(sql, "lat", SqlDialect.DuckDb)).IsEquivalentTo(["local"]);
        await Assert.That(Refs(sql, "k", SqlDialect.DuckDb)).IsEquivalentTo(["main/pts#tags.k."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.DuckDb));
    }

    [Test]
    public async Task ClickHouseTupleAndNested()
    {
        var sql = """
            CREATE TABLE db.hits (id UInt64, geo Tuple(lat Float64, lon Float64), goals Nested(gid UInt32, price Float64), meta Nullable(Tuple(src String))) ENGINE = MergeTree ORDER BY id;
            SELECT h.geo.lat, goals.gid, meta.src FROM db.hits AS h;
            SELECT g.price FROM db.hits ARRAY JOIN goals AS g;
            """;
        await Assert.That(Refs(sql, "lat", SqlDialect.ClickHouse)).IsEquivalentTo(["db/hits#geo.lat."]);
        await Assert.That(Refs(sql, "gid", SqlDialect.ClickHouse)).IsEquivalentTo(["db/hits#goals.gid."]);
        await Assert.That(Refs(sql, "src", SqlDialect.ClickHouse)).IsEquivalentTo(["db/hits#meta.src."]);
        await Assert.That(Refs(sql, "price", SqlDialect.ClickHouse)).IsEquivalentTo(["db/hits#goals.price."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.ClickHouse));
    }

    [Test]
    public async Task SnowflakeStructuredObjectsAndSemiStructuredPaths()
    {
        var sql = """
            CREATE TABLE raw.ev (id INT, info OBJECT(src VARCHAR, n NUMBER), v VARIANT);
            SELECT e.info.src, info:n, v:a.b, e.v:c FROM raw.ev e;
            """;
        await Assert.That(Refs(sql, "src", SqlDialect.Snowflake)).IsEquivalentTo(["RAW/EV#INFO.SRC."]);
        await Assert.That(Refs(sql, "v", SqlDialect.Snowflake)).IsEquivalentTo(["RAW/EV#V.", "RAW/EV#V."]);
        await Assert.That(Refs(sql, "a", SqlDialect.Snowflake)).IsEmpty();
        await Assert.That(Refs(sql, "b", SqlDialect.Snowflake)).IsEmpty();
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.Snowflake));
    }

    [Test]
    public async Task SemiStructuredPathsStayAtTheColumn()
    {
        var sql = """
            CREATE TABLE docs (id int, body jsonb, s super);
            SELECT d.body -> 'a' ->> 'b', d.body #> '{x,y}', d.s.attr.deep, s.other FROM docs d;
            """;
        await Assert.That(Refs(sql, "body", SqlDialect.Redshift)).IsEquivalentTo(["public/docs#body.", "public/docs#body."]);
        await Assert.That(Refs(sql, "s", SqlDialect.Redshift)).IsEquivalentTo(["public/docs#s.", "public/docs#s."]);
        await Assert.That(Refs(sql, "attr", SqlDialect.Redshift)).IsEmpty();
        await Assert.That(Refs(sql, "other", SqlDialect.Redshift)).IsEmpty();
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.Redshift));
    }

    // ------------------------------------------------------------ PostgreSQL composite types, PL/pgSQL, Oracle object types

    [Test]
    public async Task PostgresCompositeTypes()
    {
        var sql = """
            CREATE TYPE address AS (street text, city text);
            CREATE TYPE person AS (name text, home address);
            CREATE TABLE customers (id int, who person, addrs address[]);
            SELECT (c.who).name, (who).home.city, (c.who).home.street FROM customers c;
            SELECT (a).street FROM customers c2, unnest(c2.addrs) AS a;
            SELECT x.city FROM customers c3, unnest(c3.addrs) AS x;
            """;
        await Assert.That(Refs(sql, "name", SqlDialect.Postgres)).IsEquivalentTo(["public/person#name."]);
        await Assert.That(Refs(sql, "city", SqlDialect.Postgres)).IsEquivalentTo(["public/address#city.", "public/address#city."]);
        await Assert.That(Refs(sql, "home", SqlDialect.Postgres)).IsEquivalentTo(["public/person#home.", "public/person#home."]);
        await Assert.That(Refs(sql, "street", SqlDialect.Postgres)).IsEquivalentTo(["public/address#street."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.Postgres));
    }

    [Test]
    public async Task PlPgSqlRecordFields()
    {
        var sql = """
            CREATE TYPE address AS (street text, city text);
            CREATE TABLE customers (id int, home address);
            CREATE FUNCTION f(p address) RETURNS text AS $$
            DECLARE
              r customers%ROWTYPE;
              a address;
            BEGIN
              SELECT * INTO r FROM customers WHERE id = 1;
              a := r.home;
              RETURN r.home.city || (r.home).street || a.city || p.street;
            END $$ LANGUAGE plpgsql;
            """;
        await Assert.That(Refs(sql, "city", SqlDialect.Postgres)).IsEquivalentTo(["public/address#city.", "public/address#city."]);
        await Assert.That(Refs(sql, "street", SqlDialect.Postgres)).IsEquivalentTo(["public/address#street.", "public/address#street."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.Postgres));
    }

    [Test]
    public async Task OracleObjectTypes()
    {
        var sql = """
            CREATE TYPE addr_t AS OBJECT (street VARCHAR2(40), city VARCHAR2(30));
            /
            CREATE TYPE addr_list AS TABLE OF addr_t;
            /
            CREATE TABLE emp (id NUMBER, addr addr_t, prev addr_list) NESTED TABLE prev STORE AS emp_prev;
            SELECT e.addr.city FROM emp e;
            SELECT p.street FROM emp e2, TABLE(e2.prev) p;
            """;
        await Assert.That(Refs(sql, "city", SqlDialect.PlSql)).IsEquivalentTo(["default/ADDR_T#CITY."]);
        await Assert.That(Refs(sql, "street", SqlDialect.PlSql)).IsEquivalentTo(["default/ADDR_T#STREET."]);
        await AssertLintClean(TestSupport.IndexSql(sql, SqlDialect.PlSql));
    }

    // ------------------------------------------------------------ robustness

    [Test]
    public async Task DeeplyNestedStructTypesAndLongPathsStayLinear()
    {
        const int depth = 3000;
        var type = string.Concat(Enumerable.Range(0, depth).Select(i => "STRUCT<f" + i + " INT64, n" + i + " ")) + "INT64" + new string('>', depth);
        var path = "t.c." + string.Join('.', Enumerable.Range(0, depth).Select(i => "n" + i));
        var sql = "CREATE TABLE ds.t (c " + type + ");\nSELECT " + path + ", t.c.n0.n1.f2 FROM ds.t;\n";
        var index = TestSupport.IndexSql(sql, SqlDialect.BigQuery);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "f2")).IsEquivalentTo(["ds/t#c.n0.n1.f2."]);
        await AssertLintClean(index);

        var longPath = "SELECT t.c." + string.Join('.', Enumerable.Repeat("x", 20000)) + " FROM ds.t;";
        await AssertLintClean(TestSupport.IndexSql("CREATE TABLE ds.t (c STRUCT<x INT64>);\n" + longPath, SqlDialect.BigQuery));

        var deepArgs = "CREATE TABLE ds.u (c " + string.Concat(Enumerable.Repeat("ARRAY<", 5000)) + "INT64" + new string('>', 5000) + ");";
        await AssertLintClean(TestSupport.IndexSql(deepArgs, SqlDialect.BigQuery));

        // Wide structs and long parenthesized paths.
        var wide = "CREATE TABLE ds.w (c STRUCT<" + string.Join(", ", Enumerable.Range(0, 50000).Select(i => "w" + i + " INT64")) + ">);\n"
                   + "SELECT (c).w49999, (((c))).w1." + string.Join('.', Enumerable.Repeat("z", 20000)) + " FROM ds.w;\n";
        var index3 = TestSupport.IndexSql(wide, SqlDialect.BigQuery);
        await Assert.That(TestSupport.SymbolsAt(index3, wide, "w49999")).IsEquivalentTo(["ds/w#c.w49999."]);
        await AssertLintClean(index3);
    }
}
