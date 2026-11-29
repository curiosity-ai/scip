using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace ScipSharp.Indexer.Sql;

/// <summary>
/// SQL dialects understood by the indexer. <see cref="Ansi"/> is the tolerant common denominator. Every dialect belongs
/// to a <see cref="Dialects.Family(SqlDialect)">family</see> (one of the first seven values) whose parser and binder
/// behaviour it shares; its own lexical and naming rules come from <see cref="Dialects.Rules(SqlDialect)"/>.
/// </summary>
public enum SqlDialect
{
    Ansi,
    Postgres,
    TSql,
    MySql,
    Sqlite,
    PlSql,

    /// <summary>SAP HANA SQL and SQLScript (also the dialect of HDI design-time artefacts).</summary>
    Hana,

    /// <summary>Snowflake SQL and Snowflake Scripting.</summary>
    Snowflake,

    /// <summary>Google BigQuery (GoogleSQL) and its procedural language.</summary>
    BigQuery,

    /// <summary>Amazon Redshift (PostgreSQL family).</summary>
    Redshift,

    /// <summary>Databricks SQL (Spark family, Unity Catalog).</summary>
    Databricks,

    /// <summary>Apache Spark SQL.</summary>
    SparkSql,

    /// <summary>Apache Hive QL (also Impala).</summary>
    Hive,

    /// <summary>Trino, Presto and Amazon Athena.</summary>
    Trino,

    /// <summary>DuckDB (PostgreSQL family).</summary>
    DuckDb,

    /// <summary>ClickHouse.</summary>
    ClickHouse,

    /// <summary>IBM Db2 (LUW, z/OS, i) and SQL PL.</summary>
    Db2,

    /// <summary>Teradata SQL (and BTEQ scripts).</summary>
    Teradata,

    /// <summary>MariaDB (MySQL family).</summary>
    MariaDb,

    /// <summary>Greenplum (PostgreSQL family).</summary>
    Greenplum,

    /// <summary>Vertica (PostgreSQL family).</summary>
    Vertica,

    /// <summary>Exasol.</summary>
    Exasol,

    /// <summary>StarRocks and Apache Doris (MySQL family).</summary>
    StarRocks,

    /// <summary>Materialize (PostgreSQL family).</summary>
    Materialize,

    /// <summary>Apache Flink SQL.</summary>
    Flink,

    /// <summary>Firebird (PSQL).</summary>
    Firebird,

    /// <summary>IBM Informix (SPL).</summary>
    Informix,
}

/// <summary>How a dialect compares identifiers.</summary>
public enum IdentifierCase
{
    /// <summary>Case-insensitive, also when quoted (keys are lower case).</summary>
    Insensitive,

    /// <summary>Unquoted names fold to lower case; quoted names are exact (PostgreSQL).</summary>
    LowerUnquoted,

    /// <summary>Unquoted names fold to upper case; quoted names are exact (Oracle, Snowflake, Db2, ...).</summary>
    UpperUnquoted,

    /// <summary>Exact, quoted or not (ClickHouse, Flink).</summary>
    Sensitive,
}

/// <summary>Lexical and naming rules of one dialect.</summary>
public sealed record DialectRules
{
    public required SqlDialect Family { get; init; }

    public required string Name { get; init; }

    public IdentifierCase Case { get; init; } = IdentifierCase.Insensitive;

    public string DefaultSchema { get; init; } = "default";

    public bool NestedBlockComments { get; init; }

    public bool HashComments { get; init; }

    /// <summary><c>// comment</c> (Snowflake).</summary>
    public bool SlashComments { get; init; }

    public bool BracketIdentifiers { get; init; }

    public bool DoubleQuotedStrings { get; init; }

    public bool BackslashEscapes { get; init; }

    /// <summary><c>$tag$ … $tag$</c> (PostgreSQL family), or only <c>$$ … $$</c> when <see cref="DollarTags"/> is false.</summary>
    public bool DollarQuotes { get; init; }

    public bool DollarTags { get; init; } = true;

    /// <summary><c>'''…'''</c> and <c>"""…"""</c> (BigQuery).</summary>
    public bool TripleQuotedStrings { get; init; }

    /// <summary><c>r'…'</c>, <c>b"…"</c>, <c>rb'…'</c> prefixes (BigQuery, Spark).</summary>
    public bool RawStringPrefixes { get; init; }

    /// <summary>BigQuery: <c>`project.dataset.table`</c> is a qualified name, not one identifier.</summary>
    public bool DottedBacktickNames { get; init; }

    /// <summary><c>$name</c> session variables (Snowflake).</summary>
    public bool DollarVariables { get; init; }

    /// <summary><c>v:a.b</c> semi-structured paths after an operand (Snowflake, Databricks).</summary>
    public bool ColonPaths { get; init; }

    /// <summary><c>x -> x + 1</c> lambdas (Trino, Spark family, DuckDB, ClickHouse, Snowflake).</summary>
    public bool Lambdas { get; init; }

    /// <summary><c>ARRAY&lt;INT64&gt;</c>, <c>STRUCT&lt;a INT&gt;</c>, <c>MAP&lt;K, V&gt;</c> type arguments (BigQuery, Spark family, Flink).</summary>
    public bool AngleTypes { get; init; }

    /// <summary>A top-level <c>DECLARE</c> opens a declaration section that extends to its <c>BEGIN</c>.</summary>
    public bool DeclareSections { get; init; }

    /// <summary>File extensions that imply this dialect.</summary>
    public string[] Extensions { get; init; } = [];
}

/// <summary>Per-dialect lexical and naming rules.</summary>
public static partial class Dialects
{
    private static readonly FrozenDictionary<SqlDialect, DialectRules> RuleTable = BuildRules();

    private static FrozenDictionary<SqlDialect, DialectRules> BuildRules()
    {
        DialectRules pg = new() { Family = SqlDialect.Postgres, Name = "postgres", Case = IdentifierCase.LowerUnquoted, DefaultSchema = "public", NestedBlockComments = true, DollarQuotes = true, DeclareSections = true };
        DialectRules my = new() { Family = SqlDialect.MySql, Name = "mysql", HashComments = true, DoubleQuotedStrings = true, BackslashEscapes = true };
        DialectRules spark = new()
        {
            Family = SqlDialect.Ansi, Name = "sparksql", AngleTypes = true, DoubleQuotedStrings = true, BackslashEscapes = true, RawStringPrefixes = true, ColonPaths = true, Lambdas = true,
            NestedBlockComments = true,
        };
        var rules = new Dictionary<SqlDialect, DialectRules>
        {
            [SqlDialect.Ansi] = new() { Family = SqlDialect.Ansi, Name = "ansi", DollarQuotes = true },
            [SqlDialect.Postgres] = pg,
            [SqlDialect.TSql] = new() { Family = SqlDialect.TSql, Name = "tsql", DefaultSchema = "dbo", NestedBlockComments = true, BracketIdentifiers = true },
            [SqlDialect.MySql] = my,
            [SqlDialect.Sqlite] = new() { Family = SqlDialect.Sqlite, Name = "sqlite", DefaultSchema = "main", BracketIdentifiers = true },
            [SqlDialect.PlSql] = new() { Family = SqlDialect.PlSql, Name = "plsql", Case = IdentifierCase.UpperUnquoted, DeclareSections = true },
            [SqlDialect.Hana] = new() { Family = SqlDialect.Hana, Name = "hana", Case = IdentifierCase.UpperUnquoted },
            [SqlDialect.Snowflake] = new()
            {
                Family = SqlDialect.Ansi, Name = "snowflake", Case = IdentifierCase.UpperUnquoted, DefaultSchema = "PUBLIC", SlashComments = true, BackslashEscapes = true,
                DollarQuotes = true, DollarTags = false, DollarVariables = true, ColonPaths = true, Lambdas = true, DeclareSections = true,
            },
            [SqlDialect.BigQuery] = new()
            {
                Family = SqlDialect.Ansi, Name = "bigquery", HashComments = true, DoubleQuotedStrings = true, BackslashEscapes = true, TripleQuotedStrings = true,
                RawStringPrefixes = true, DottedBacktickNames = true, AngleTypes = true,
            },
            [SqlDialect.Redshift] = pg with { Name = "redshift", Case = IdentifierCase.Insensitive },
            [SqlDialect.Databricks] = spark with { Name = "databricks" },
            [SqlDialect.SparkSql] = spark,
            [SqlDialect.Hive] = spark with { Name = "hive", ColonPaths = false, NestedBlockComments = false, Extensions = [".hql", ".hive"] },
            [SqlDialect.Trino] = new() { Family = SqlDialect.Ansi, Name = "trino", Lambdas = true },
            [SqlDialect.DuckDb] = pg with { Name = "duckdb", Case = IdentifierCase.Insensitive, DefaultSchema = "main", Lambdas = true, DeclareSections = false },
            [SqlDialect.ClickHouse] = new()
            {
                Family = SqlDialect.Ansi, Name = "clickhouse", Case = IdentifierCase.Sensitive, HashComments = true, BackslashEscapes = true, DollarQuotes = true,
                Lambdas = true, NestedBlockComments = true,
            },
            [SqlDialect.Db2] = new() { Family = SqlDialect.Ansi, Name = "db2", Case = IdentifierCase.UpperUnquoted, Extensions = [".db2"] },
            [SqlDialect.Teradata] = new() { Family = SqlDialect.Ansi, Name = "teradata", Extensions = [".bteq", ".btq", ".tdsql"] },
            [SqlDialect.MariaDb] = my with { Name = "mariadb" },
            [SqlDialect.Greenplum] = pg with { Name = "greenplum" },
            [SqlDialect.Vertica] = pg with { Name = "vertica", Case = IdentifierCase.Insensitive, DeclareSections = false },
            [SqlDialect.Exasol] = new() { Family = SqlDialect.Ansi, Name = "exasol", Case = IdentifierCase.UpperUnquoted },
            [SqlDialect.StarRocks] = my with { Name = "starrocks" },
            [SqlDialect.Materialize] = pg with { Name = "materialize" },
            [SqlDialect.Flink] = new() { Family = SqlDialect.Ansi, Name = "flink", Case = IdentifierCase.Sensitive, AngleTypes = true },
            [SqlDialect.Firebird] = new() { Family = SqlDialect.Ansi, Name = "firebird", Case = IdentifierCase.UpperUnquoted },
            [SqlDialect.Informix] = new() { Family = SqlDialect.Ansi, Name = "informix", Case = IdentifierCase.LowerUnquoted, Extensions = [".spl"] },
        };
        return rules.ToFrozenDictionary();
    }

    /// <summary>The rules of a dialect.</summary>
    public static DialectRules Rules(this SqlDialect d) => RuleTable[d];

    /// <summary>The dialect whose parser and binder behaviour <paramref name="d"/> shares.</summary>
    public static SqlDialect Family(this SqlDialect d) => RuleTable[d].Family;

    /// <summary>All dialects (for documentation and tests).</summary>
    public static IEnumerable<SqlDialect> All => Enum.GetValues<SqlDialect>();

    /// <summary>The dialects that existed before the family mechanism (they are their own family).</summary>
    public static bool IsCore(this SqlDialect d) => d <= SqlDialect.Hana;

    /// <summary>Parses a <c>--dialect</c> value (several common aliases are accepted).</summary>
    public static bool TryParse(string value, out SqlDialect dialect)
    {
        SqlDialect? d = value.ToLowerInvariant() switch
        {
            "ansi" or "sql" or "generic" => SqlDialect.Ansi,
            "postgres" or "postgresql" or "pg" or "plpgsql" => SqlDialect.Postgres,
            "tsql" or "t-sql" or "mssql" or "sqlserver" or "azuresql" or "sybase" or "synapse" or "fabric" => SqlDialect.TSql,
            "mysql" => SqlDialect.MySql,
            "sqlite" or "sqlite3" => SqlDialect.Sqlite,
            "plsql" or "pl/sql" or "oracle" => SqlDialect.PlSql,
            "hana" or "saphana" or "sap_hana" or "sap-hana" or "sqlscript" or "hdi" => SqlDialect.Hana,
            "snowflake" or "snowsql" => SqlDialect.Snowflake,
            "bigquery" or "bq" or "googlesql" => SqlDialect.BigQuery,
            "redshift" => SqlDialect.Redshift,
            "databricks" or "unity" => SqlDialect.Databricks,
            "spark" or "sparksql" or "spark-sql" or "spark_sql" => SqlDialect.SparkSql,
            "hive" or "hiveql" or "impala" => SqlDialect.Hive,
            "trino" or "presto" or "prestodb" or "athena" or "starburst" => SqlDialect.Trino,
            "duckdb" or "duck" or "motherduck" => SqlDialect.DuckDb,
            "clickhouse" or "ch" => SqlDialect.ClickHouse,
            "db2" or "ibmdb2" or "db2luw" or "db2zos" or "db2i" or "sqlpl" => SqlDialect.Db2,
            "teradata" or "td" or "bteq" => SqlDialect.Teradata,
            "mariadb" => SqlDialect.MariaDb,
            "greenplum" or "gpdb" => SqlDialect.Greenplum,
            "vertica" => SqlDialect.Vertica,
            "exasol" => SqlDialect.Exasol,
            "starrocks" or "doris" => SqlDialect.StarRocks,
            "materialize" => SqlDialect.Materialize,
            "flink" or "flinksql" => SqlDialect.Flink,
            "firebird" or "interbase" => SqlDialect.Firebird,
            "informix" => SqlDialect.Informix,
            _ => null,
        };
        dialect = d ?? SqlDialect.Ansi;
        return d is not null;
    }

    public static string Name(this SqlDialect d) => RuleTable[d].Name;

    /// <summary>Schema that unqualified names resolve to when nothing else (search path, USE, option) says otherwise.</summary>
    public static string DefaultSchema(this SqlDialect d) => RuleTable[d].DefaultSchema;

    /// <summary>
    /// Identity key of an identifier (see <see cref="IdentifierCase"/>): PostgreSQL folds unquoted names to lower case
    /// and keeps quoted ones verbatim, Oracle, Snowflake and Db2 fold unquoted names to upper case, ClickHouse compares
    /// exactly, and the other dialects compare case-insensitively (keyed in lower case).
    /// </summary>
    public static string Normalize(this SqlDialect d, string name, bool quoted) => RuleTable[d].Case switch
    {
        IdentifierCase.LowerUnquoted => quoted ? name : name.ToLowerInvariant(),
        IdentifierCase.UpperUnquoted => quoted ? name : name.ToUpperInvariant(),
        IdentifierCase.Sensitive => name,
        _ => name.ToLowerInvariant(),
    };

    public static bool NestedBlockComments(this SqlDialect d) => RuleTable[d].NestedBlockComments;

    public static bool HashComments(this SqlDialect d) => RuleTable[d].HashComments;

    public static bool BracketIdentifiers(this SqlDialect d) => RuleTable[d].BracketIdentifiers;

    /// <summary>Backticks quote identifiers in every dialect except T-SQL, PL/SQL and SAP HANA (where they are not used).</summary>
    public static bool BacktickIdentifiers(this SqlDialect d) => d is not (SqlDialect.TSql or SqlDialect.PlSql or SqlDialect.Hana or SqlDialect.Postgres);

    /// <summary>MySQL (without ANSI_QUOTES), BigQuery and the Spark family treat double-quoted text as a string literal.</summary>
    public static bool DoubleQuotedStrings(this SqlDialect d) => RuleTable[d].DoubleQuotedStrings;

    public static bool BackslashEscapes(this SqlDialect d) => RuleTable[d].BackslashEscapes;

    public static bool DollarQuotes(this SqlDialect d) => RuleTable[d].DollarQuotes;

    /// <summary>The dialect implied by a file extension (<c>.hql</c> is Hive, <c>.bteq</c> Teradata, ...), if any.</summary>
    public static SqlDialect? FromExtension(string extension)
    {
        foreach (var (d, r) in RuleTable)
        {
            if (r.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                return d;
            }
        }

        return null;
    }

    /// <summary>File extensions that imply a dialect (also discovered as SQL files).</summary>
    public static IEnumerable<string> DialectExtensions => RuleTable.Values.SelectMany(r => r.Extensions);

    /// <summary>
    /// Best-effort dialect detection from characteristic syntax. Each regex adds its weight to its dialect; the
    /// highest score wins and ANSI is returned when nothing stands out.
    /// </summary>
    public static SqlDialect Detect(IEnumerable<string> texts) => Detect(texts, null);

    /// <summary>Detection restricted to the dialects accepted by <paramref name="candidates"/> (all when null).</summary>
    public static SqlDialect Detect(IEnumerable<string> texts, Func<SqlDialect, bool>? candidates) => Detect(texts, candidates, ignoreShared: false);

    /// <summary>
    /// True when <paramref name="text"/> shows signs of a dialect other than through syntax several dialects share
    /// (<c>$$</c>, <c>::</c>, <c>`x`</c>, <c>@x</c>).
    /// </summary>
    public static bool HasOwnSigns(string text) => Detect([text], null, ignoreShared: true) != SqlDialect.Ansi;

    private static SqlDialect Detect(IEnumerable<string> texts, Func<SqlDialect, bool>? candidates, bool ignoreShared)
    {
        var scores = new Dictionary<SqlDialect, int>();
        var shared = new Dictionary<SqlDialect, int>();
        foreach (var text in texts)
        {
            foreach (var (regex, dialect, weight) in Signals)
            {
                if ((candidates is not null && !candidates(dialect)) || (ignoreShared && SharedSignals.Contains(regex)))
                {
                    continue;
                }

                var n = Math.Min(regex.Count(text), 20);
                if (n > 0)
                {
                    scores[dialect] = scores.GetValueOrDefault(dialect) + (n * weight);
                    if (SharedSignals.Contains(regex))
                    {
                        shared[dialect] = shared.GetValueOrDefault(dialect) + (n * weight);
                    }
                }
            }
        }

        // $$ bodies, :: casts, `backticks` and @names are also Snowflake, DuckDB, BigQuery, Spark, ...: once a newer dialect
        // shows a clear sign of its own, they no longer count for the core dialect they were first attributed to.
        var newer = scores.Where(kv => !kv.Key.IsCore()).Select(kv => kv.Value).DefaultIfEmpty(0).Max();
        var coreOwn = scores.Where(kv => kv.Key.IsCore()).Select(kv => kv.Value - shared.GetValueOrDefault(kv.Key)).DefaultIfEmpty(0).Max();
        if (newer >= 3 && newer > coreOwn)
        {
            foreach (var (d, n) in shared)
            {
                scores[d] -= n;
            }
        }

        var best = scores.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).FirstOrDefault();
        return best.Value >= 3 ? best.Key : SqlDialect.Ansi;
    }

    private static readonly HashSet<Regex> SharedSignals = [DollarQuote(), PgCast(), Backtick(), TsqlVariable()];

    /// <summary>The signals found in <paramref name="text"/> (<c>dialect×weight: match</c>), for diagnostics and tests.</summary>
    internal static IEnumerable<string> Explain(string text) =>
        Signals.SelectMany(s => s.Regex.Matches(text).Take(3).Select(m => $"{s.Dialect.Name()}×{s.Weight}: {m.Value.Trim()}"));

    private static readonly (Regex Regex, SqlDialect Dialect, int Weight)[] Signals =
    [
        (GoLine(), SqlDialect.TSql, 5),
        (TsqlWords(), SqlDialect.TSql, 2),
        (TsqlVariable(), SqlDialect.TSql, 1),
        (Bracketed(), SqlDialect.TSql, 1),
        (DollarQuote(), SqlDialect.Postgres, 4),
        (PgWords(), SqlDialect.Postgres, 2),
        (PgCast(), SqlDialect.Postgres, 1),
        (MySqlWords(), SqlDialect.MySql, 3),
        (Backtick(), SqlDialect.MySql, 1),
        (OracleWords(), SqlDialect.PlSql, 3),
        (SlashLine(), SqlDialect.PlSql, 2),
        (SqliteWords(), SqlDialect.Sqlite, 4),
        (HanaWords(), SqlDialect.Hana, 6),
        (HanaNamespaced(), SqlDialect.Hana, 3),
        (HanaTypes(), SqlDialect.Hana, 2),
        (SnowflakeWords(), SqlDialect.Snowflake, 8),
        (SnowflakePaths(), SqlDialect.Snowflake, 3),
        (BigQueryWords(), SqlDialect.BigQuery, 8),
        (BigQueryBacktickPath(), SqlDialect.BigQuery, 6),
        (RedshiftWords(), SqlDialect.Redshift, 8),
        (DatabricksWords(), SqlDialect.Databricks, 9),
        (SparkWords(), SqlDialect.SparkSql, 7),
        (HiveWords(), SqlDialect.Hive, 7),
        (TrinoWords(), SqlDialect.Trino, 7),
        (DuckDbWords(), SqlDialect.DuckDb, 8),
        (ClickHouseWords(), SqlDialect.ClickHouse, 9),
        (ClickHouseTypes(), SqlDialect.ClickHouse, 4),
        (Db2Words(), SqlDialect.Db2, 8),
        (TeradataWords(), SqlDialect.Teradata, 8),
        (BteqCommand(), SqlDialect.Teradata, 6),
        (MariaDbWords(), SqlDialect.MariaDb, 8),
        (GreenplumWords(), SqlDialect.Greenplum, 9),
        (VerticaWords(), SqlDialect.Vertica, 9),
        (ExasolWords(), SqlDialect.Exasol, 9),
        (StarRocksWords(), SqlDialect.StarRocks, 9),
        (MaterializeWords(), SqlDialect.Materialize, 9),
        (FlinkWords(), SqlDialect.Flink, 9),
        (FirebirdWords(), SqlDialect.Firebird, 9),
        (InformixWords(), SqlDialect.Informix, 9),
    ];

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex GoLine();

    [GeneratedRegex(@"\b(NVARCHAR|UNIQUEIDENTIFIER|IDENTITY\s*\(|NONCLUSTERED|CLUSTERED|SET\s+NOCOUNT|DATETIME2|sp_executesql|TRY_CONVERT|CREATE\s+OR\s+ALTER)\b", RegexOptions.IgnoreCase)]
    private static partial Regex TsqlWords();

    [GeneratedRegex(@"(?<![\w@])@[A-Za-z_]\w*")]
    private static partial Regex TsqlVariable();

    [GeneratedRegex(@"\[[A-Za-z_][\w ]*\]\.")]
    private static partial Regex Bracketed();

    [GeneratedRegex(@"\$[A-Za-z_]*\$")]
    private static partial Regex DollarQuote();

    [GeneratedRegex(@"\b(plpgsql|SERIAL|BIGSERIAL|JSONB|TIMESTAMPTZ|ILIKE|CREATE\s+EXTENSION|RETURNS\s+TRIGGER|ON\s+CONFLICT|search_path)\b", RegexOptions.IgnoreCase)]
    private static partial Regex PgWords();

    [GeneratedRegex(@"\w::\w")]
    private static partial Regex PgCast();

    [GeneratedRegex(@"\b(AUTO_INCREMENT|ENGINE\s*=|DELIMITER|UNSIGNED|TINYINT|DEFAULT\s+CHARSET|ON\s+DUPLICATE\s+KEY)\b", RegexOptions.IgnoreCase)]
    private static partial Regex MySqlWords();

    [GeneratedRegex(@"`\w+`")]
    private static partial Regex Backtick();

    [GeneratedRegex(@"\b(VARCHAR2|NVARCHAR2|NUMBER\s*\(|PACKAGE\s+BODY|CREATE\s+OR\s+REPLACE\s+PACKAGE|PLS_INTEGER|SYSDATE|DBMS_\w+|NOCOPY|EXCEPTION\s+WHEN|%ROWTYPE|%TYPE)", RegexOptions.IgnoreCase)]
    private static partial Regex OracleWords();

    [GeneratedRegex(@"^\s*/\s*$", RegexOptions.Multiline)]
    private static partial Regex SlashLine();

    [GeneratedRegex(@"\b(AUTOINCREMENT|PRAGMA|WITHOUT\s+ROWID)\b", RegexOptions.IgnoreCase)]
    private static partial Regex SqliteWords();

    [GeneratedRegex(@"\b(LANGUAGE\s+SQLSCRIPT|COLUMN\s+TABLE|ROW\s+TABLE|SEQUENTIAL\s+EXECUTION|AUTONOMOUS\s+TRANSACTION|CE_(COLUMN_TABLE|JOIN_VIEW|OLAP_VIEW|CALC_VIEW|PROJECTION|JOIN|UNION_ALL|AGGREGATION|CALC)\s*\(|SQL_ERROR_CODE|UNLOAD\s+PRIORITY|FROM\s+DUMMY|REFERENCING\s+NEW\s+ROW)", RegexOptions.IgnoreCase)]
    private static partial Regex HanaWords();

    /// <summary>HDI object names: <c>"com.acme.app::Orders"</c>.</summary>
    [GeneratedRegex(@"""[A-Za-z_][\w.]*::[\w.]+""")]
    private static partial Regex HanaNamespaced();

    [GeneratedRegex(@"\b(SECONDDATE|ALPHANUM|SHORTTEXT|SMALLDECIMAL|BINTEXT|ST_POINT|ST_GEOMETRY|UPSERT)\b", RegexOptions.IgnoreCase)]
    private static partial Regex HanaTypes();

    // ------------------------------------------------------------ signals of the family members

    [GeneratedRegex(@"\b(CREATE\s+(OR\s+REPLACE\s+)?(TEMPORARY\s+)?(STAGE|WAREHOUSE|STREAM|TASK|PIPE|FILE\s+FORMAT|DYNAMIC\s+TABLE|TRANSIENT\s+TABLE|STORAGE\s+INTEGRATION|NOTIFICATION\s+INTEGRATION|EXTERNAL\s+FUNCTION|STREAMLIT|ALERT)|LATERAL\s+FLATTEN|FLATTEN\s*\(\s*INPUT|LANGUAGE\s+JAVASCRIPT|TARGET_LAG|WAREHOUSE\s*=|OBJECT_CONSTRUCT|ARRAY_CONSTRUCT|PARSE_JSON|TRY_PARSE_JSON|IFF\s*\(|ZEROIFNULL|VARIANT|SNOWFLAKE\.ACCOUNT_USAGE|SYSTEM\$\w+|AUTO_INGEST|DATA_RETENTION_TIME_IN_DAYS|CHANGE_TRACKING\s*=|COPY_OPTIONS|STAGE_FILE_FORMAT|@~|RESULTSET|SQLROWCOUNT)\b", RegexOptions.IgnoreCase)]
    private static partial Regex SnowflakeWords();

    /// <summary>Semi-structured access <c>v:a.b::string</c> and stage references <c>@stage/path</c>.</summary>
    [GeneratedRegex(@"\w:[A-Za-z_""]\w*(\.\w+|\[\d+\])*::\w|\b(COPY\s+INTO\s+\S+\s+FROM|LIST|LS|REMOVE|RM|PUT\s+\S+|GET)\s+@[~%A-Za-z_]|\bFROM\s+@[A-Za-z_][\w.]*/", RegexOptions.IgnoreCase)]
    private static partial Regex SnowflakePaths();

    [GeneratedRegex(@"\b(INT64|FLOAT64|BIGNUMERIC|BIGDECIMAL|SAFE_DIVIDE|SAFE\.\w+|FORMAT_DATE|FORMAT_TIMESTAMP|PARSE_DATE|GENERATE_DATE_ARRAY|GENERATE_TIMESTAMP_ARRAY|_PARTITIONTIME|_PARTITIONDATE|_TABLE_SUFFIX|CREATE\s+(OR\s+REPLACE\s+)?TEMP(ORARY)?\s+FUNCTION|LANGUAGE\s+js|ARRAY_AGG\s*\(\s*STRUCT|CREATE\s+(OR\s+REPLACE\s+)?(SNAPSHOT\s+TABLE|ROW\s+ACCESS\s+POLICY|CAPACITY|RESERVATION)|ML\.\w+|NET\.\w+|EXPORT\s+DATA|INFORMATION_SCHEMA\.JOBS|region-\w+|DATE_TRUNC\s*\(\s*\w+\s*,\s*(DAY|WEEK|MONTH|YEAR)\s*\))\b", RegexOptions.IgnoreCase)]
    private static partial Regex BigQueryWords();

    /// <summary>`project.dataset.table` (also with dashes): a qualified name inside one pair of backticks.</summary>
    [GeneratedRegex(@"`[A-Za-z_][\w-]*\.[\w-]+(\.[\w-]+)?`")]
    private static partial Regex BigQueryBacktickPath();

    [GeneratedRegex(@"\b(DISTKEY|SORTKEY|DISTSTYLE|INTERLEAVED\s+SORTKEY|ENCODE\s+(AZ64|ZSTD|LZO|RAW|BYTEDICT|DELTA|DELTA32K|MOSTLY8|MOSTLY16|MOSTLY32|RUNLENGTH|TEXT255|TEXT32K)|UNLOAD\s*\(|IAM_ROLE|CREATE\s+EXTERNAL\s+SCHEMA|FROM\s+DATA\s+CATALOG|SPECTRUM|GETDATE\s*\(\)|BACKUP\s+(YES|NO)|AUTO\s+REFRESH|CREATE\s+DATASHARE|APPROXIMATE\s+COUNT|REDSHIFT|PG_LAST_COPY_ID|STL_\w+|SVV_\w+|STV_\w+)\b", RegexOptions.IgnoreCase)]
    private static partial Regex RedshiftWords();

    [GeneratedRegex(@"\b(USING\s+DELTA|ZORDER|CREATE\s+(OR\s+REPLACE\s+)?WIDGET|CREATE\s+(CATALOG|SHARE|RECIPIENT|PROVIDER|CONNECTION|VOLUME)|DESCRIBE\s+HISTORY|DELTA\.`|LIVE\.\w+|STREAMING\s+(LIVE\s+)?TABLE|CREATE\s+(OR\s+REFRESH\s+)?(STREAMING\s+)?LIVE\s+TABLE|APPLY\s+CHANGES\s+INTO|EXPECT\s*\(|Databricks\s+notebook\s+source|MAGIC\s+%|COMMAND\s+-{5,}|RESTORE\s+TABLE|SHALLOW\s+CLONE|DEEP\s+CLONE|TIMESTAMP\s+AS\s+OF|VERSION\s+AS\s+OF|UNITY|system\.information_schema)\b", RegexOptions.IgnoreCase)]
    private static partial Regex DatabricksWords();

    [GeneratedRegex(@"\b(USING\s+(PARQUET|CSV|JSON|ORC|AVRO|TEXT|JDBC|HIVE|ICEBERG|org\.apache\.\w+)|TBLPROPERTIES|LATERAL\s+VIEW|CACHE\s+(LAZY\s+)?TABLE|UNCACHE\s+TABLE|INSERT\s+OVERWRITE|CLUSTERED\s+BY|DISTRIBUTE\s+BY|SORT\s+BY|REFRESH\s+TABLE|MSCK\s+REPAIR|OPTIONS\s*\(\s*['""]?path|ADD\s+(JAR|FILE|ARCHIVE)|SHOW\s+TBLPROPERTIES|explode\s*\(|posexplode|collect_list|collect_set|from_json|named_struct|STRUCT<|MAP<|ARRAY<STRING>)", RegexOptions.IgnoreCase)]
    private static partial Regex SparkWords();

    [GeneratedRegex(@"\b(STORED\s+AS\s+(TEXTFILE|SEQUENCEFILE|ORC|PARQUET|AVRO|RCFILE|INPUTFORMAT|JSONFILE)|ROW\s+FORMAT\s+(DELIMITED|SERDE)|SERDEPROPERTIES|hiveconf|hivevar|LOAD\s+DATA\s+(LOCAL\s+)?INPATH|CREATE\s+(TEMPORARY\s+)?MACRO\s+\w+\s*\(\s*\w+\s+\w+|SKEWED\s+BY|STORED\s+BY|COMPUTE\s+(INCREMENTAL\s+)?STATS|INVALIDATE\s+METADATA|KUDU)\b", RegexOptions.IgnoreCase)]
    private static partial Regex HiveWords();

    [GeneratedRegex(@"\b(WITH\s*\(\s*(format|partitioned_by|external_location|bucketed_by|bucket_count|table_type|transactional)\s*=|approx_distinct|from_iso8601_\w+|to_unixtime|from_unixtime\s*\(|element_at|array_join|json_extract_scalar|IPADDRESS|HYPERLOGLOG|CROSS\s+JOIN\s+UNNEST|USE\s+\w+\.\w+\s*;|SHOW\s+CATALOGS|tpch\.\w+\.)", RegexOptions.IgnoreCase)]
    private static partial Regex TrinoWords();

    [GeneratedRegex(@"\b(read_csv(_auto)?\s*\(|read_parquet\s*\(|read_json(_auto)?\s*\(|read_ndjson|parquet_scan|CREATE\s+(OR\s+REPLACE\s+)?(TEMP\s+)?MACRO\s+\w+\s*\([^)]*\)\s+AS\b|ATTACH\s+(IF\s+NOT\s+EXISTS\s+)?'[^']*'\s+(AS\s+\w+\s+)?\(|(FORCE\s+)?INSTALL\s+(httpfs|spatial|json|parquet|icu|fts|postgres_scanner|sqlite_scanner|excel|aws|azure|iceberg|delta|motherduck)\b|LOAD\s+(httpfs|spatial|json|parquet|icu|fts)\b|SUMMARIZE\b|SELECT\b[^;]{0,200}?\bFROM\s+'[^']+\.(csv|parquet|json)'|COLUMNS\s*\(\s*'|SELECT\s+\*\s+EXCLUDE|ASOF\s+JOIN|POSITIONAL\s+JOIN|PIVOT_WIDER|UNPIVOT\s+\w+\s+ON|duckdb_\w+|list_transform|struct_pack|COPY\s+\w+\s+TO\s+'[^']+'\s*\(\s*FORMAT|CREATE\s+SECRET|USE\s+memory)", RegexOptions.IgnoreCase)]
    private static partial Regex DuckDbWords();

    [GeneratedRegex(@"\b(\w*MergeTree\s*(\(|\b)|ENGINE\s*=\s*(Memory|Log|TinyLog|StripeLog|Distributed|Kafka|Dictionary|Null|Buffer|Join|Set|URL|File|S3|MySQL|PostgreSQL|Merge)\b|ON\s+CLUSTER|PREWHERE|ARRAY\s+JOIN|CREATE\s+(OR\s+REPLACE\s+)?DICTIONARY|LAYOUT\s*\(|LIFETIME\s*\(|SETTINGS\s+\w+\s*=|SYSTEM\s+(RELOAD|FLUSH|DROP|STOP|START)\s+(DICTIONARY|DICTIONARIES|MERGES|TTL|MARK|QUERY|DNS|UNCOMPRESSED|REPLICA|REPLICATED|DISTRIBUTED|FETCHES|SENDS|LOGS)|OPTIMIZE\s+TABLE\s+\w+(\.\w+)?\s+FINAL|toStartOf\w+|toYYYYMM\w*|arrayJoin|groupArray|uniqExact|LIMIT\s+\d+\s+BY|WITH\s+FILL|GLOBAL\s+(IN|JOIN)|TTL\s+\w+)\b", RegexOptions.IgnoreCase)]
    private static partial Regex ClickHouseWords();

    [GeneratedRegex(@"\b(LowCardinality|Nullable\s*\(|UInt(8|16|32|64|128|256)|Int(8|16|32|64|128|256)\b|Float(32|64)|DateTime64|FixedString|IPv4|IPv6|Enum8|Enum16|AggregateFunction)")]
    private static partial Regex ClickHouseTypes();

    [GeneratedRegex(@"(--#SET\s+TERMINATOR|\bSYSIBM\.|\bSYSCAT\.|\bSYSPROC\.|\bSYSDUMMY1\b|\bCREATE\s+(OR\s+REPLACE\s+)?ALIAS\b|\bWITH\s+(UR|CS|RR|RS)\b\s*(;|$)|\bCCSID\b|\bORGANIZE\s+BY\b|\bDATA\s+CAPTURE\b|\bIMPLICITLY\s+HIDDEN\b|\bVALUES\s+(NEXT\s+VALUE|CURRENT)|\bSET\s+CURRENT\s+(SCHEMA|SQLID|PATH)\b|\bDECLARE\s+GLOBAL\s+TEMPORARY\b|\bCREATE\s+(BUFFERPOOL|STOGROUP)\b|\bPERIOD\s+(SYSTEM_TIME|BUSINESS_TIME)|\bREORG\b|\bRUNSTATS\b)", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex Db2Words();

    [GeneratedRegex(@"\b(SEL\s|CREATE\s+(MULTISET|SET)\s+((GLOBAL\s+TEMPORARY|VOLATILE)\s+)?TABLE\b|(UNIQUE\s+)?PRIMARY\s+INDEX\s*\(|NO\s+PRIMARY\s+INDEX|VOLATILE\s+TABLE|COLLECT\s+(STATISTICS|STATS)|(CREATE|REPLACE)\s+MACRO\s+\w+(\.\w+)?\s*(\([^)]*\))?\s*AS\s*\(|NO\s+FALLBACK|(NOT\s+)?CASESPECIFIC|NO\s+(BEFORE|AFTER)\s+JOURNAL|CHECKSUM\s*=|LOCKING\s+ROW\s+FOR\s+ACCESS|DBC\.\w+|ZEROIFNULL|NULLIFZERO|TOP\s+\d+\s+WITH\s+TIES|FORMAT\s+'[XZ9]|TITLE\s+'|WITH\s+DATA\s+(PRIMARY|UNIQUE|AND|ON)|HELP\s+(TABLE|DATABASE|VIEW))", RegexOptions.IgnoreCase)]
    private static partial Regex TeradataWords();

    [GeneratedRegex(@"^\s*\.(LOGON|LOGOFF|QUIT|IF|SET|EXPORT|IMPORT|RUN|GOTO|LABEL|OS|REMARK|ERRORLEVEL|EXIT|SESSIONS|WIDTH)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex BteqCommand();

    [GeneratedRegex(@"\b(WITH\s+SYSTEM\s+VERSIONING|FOR\s+SYSTEM_TIME\s+ALL|sql_mode\s*=\s*'?ORACLE|ENGINE\s*=\s*(Aria|ColumnStore|Spider|CONNECT|SEQUENCE|S3|MyRocks|RocksDB)|INCREMENT\s+BY\s+\d+\s+(NO)?CACHE|LASTVAL\s*\(|SETVAL\s*\(\s*`|VALUE\s*\(\s*\w+\s*\)\s*,|CREATE\s+(OR\s+REPLACE\s+)?(PACKAGE|SEQUENCE)\s+(IF\s+NOT\s+EXISTS\s+)?`|DELETE\s+HISTORY)", RegexOptions.IgnoreCase)]
    private static partial Regex MariaDbWords();

    [GeneratedRegex(@"\b(DISTRIBUTED\s+(BY\s*\(|RANDOMLY|REPLICATED)|gpfdists?://|appendonly\s*=|appendoptimized\s*=|orientation\s*=\s*column|CREATE\s+(READABLE|WRITABLE)\s+EXTERNAL\s+(WEB\s+)?TABLE|CREATE\s+EXTERNAL\s+WEB\s+TABLE|FORMAT\s+'(TEXT|CSV|CUSTOM)'|LOG\s+ERRORS|SEGMENT\s+REJECT\s+LIMIT|gp_\w+|PARTITION\s+BY\s+RANGE\s*\([^)]*\)\s*\(\s*START)\b", RegexOptions.IgnoreCase)]
    private static partial Regex GreenplumWords();

    [GeneratedRegex(@"\b(CREATE\s+(OR\s+REPLACE\s+)?PROJECTION|SEGMENTED\s+BY|UNSEGMENTED|KSAFE|ENCODING\s+(RLE|AUTO|BLOCK_DICT|BLOCKDICT_COMP|COMMONDELTA_COMP|DELTARANGE_COMP|DELTAVAL|GCDDELTA|GZIP_COMP|ZSTD_\w+)|LONG\s+VARCHAR|LONG\s+VARBINARY|CREATE\s+FLEX(IBLE)?\s+TABLE|INCLUDE\s+SCHEMA\s+PRIVILEGES|ACCESSRANK|v_catalog\.|v_monitor\.|ALL\s+NODES|DIRECT\s*;|REJECTED\s+DATA|PARSER\s+f\w+\(\)|TIMESERIES|INTERPOLATE\s+PREVIOUS)\b", RegexOptions.IgnoreCase)]
    private static partial Regex VerticaWords();

    [GeneratedRegex(@"\b(CREATE\s+(OR\s+REPLACE\s+)?((LUA|PYTHON3?|JAVA|R)\s+)?(SCALAR|SET|ADAPTER|PREPROCESSOR)\s+SCRIPT|DISTRIBUTE\s+BY\s+\w+|EXA_\w+|IMPORT\s+INTO|IMPORT\s+FROM\s+(EXA|ORA|JDBC|CSV|FBV|LOCAL)|EXPORT\s+\w+(\.\w+)?\s+INTO\s+(EXA|ORA|JDBC|CSV|FBV|LOCAL)|OPEN\s+SCHEMA|CREATE\s+(OR\s+REPLACE\s+)?CONNECTION\s+\w+\s+TO|\bEMITS\b|PRELOAD|RECOMPRESS|FLUSH\s+STATISTICS|CREATE\s+CONSUMER\s+GROUP|HASHTYPE)\b", RegexOptions.IgnoreCase)]
    private static partial Regex ExasolWords();

    [GeneratedRegex(@"\b(DUPLICATE\s+KEY\s*\(|AGGREGATE\s+KEY\s*\(|PRIMARY\s+KEY\s*\([^)]*\)\s*(COMMENT\s+'[^']*'\s*)?(PARTITION\s+BY|DISTRIBUTED\s+BY)|DISTRIBUTED\s+BY\s+(HASH|RANDOM)|BUCKETS\s+(\d+|AUTO)|""replication_num""|""replication_allocation""|ENGINE\s*=\s*OLAP|CREATE\s+(EXTERNAL\s+)?CATALOG\s+\w+\s+PROPERTIES|CREATE\s+ROUTINE\s+LOAD|BITMAP_UNION|HLL_UNION|REPLACE_IF_NOT_NULL|STARROCKS|DORIS|STREAM\s+LOAD|BROKER\s+LOAD)\b", RegexOptions.IgnoreCase)]
    private static partial Regex StarRocksWords();

    [GeneratedRegex(@"\b(CREATE\s+(SOURCE|SINK|CLUSTER\s+REPLICA)|CREATE\s+CLUSTER\s+\w+\s+(SIZE|REPLICAS|\()|IN\s+CLUSTER|FROM\s+(KAFKA|POSTGRES|MYSQL|LOAD\s+GENERATOR|WEBHOOK)\s+(CONNECTION|BODY)|ENVELOPE\s+(UPSERT|DEBEZIUM|NONE)|FORMAT\s+(AVRO|PROTOBUF|BYTES)\s+USING|CREATE\s+(CONNECTION|SECRET)\s+\w+\s+(TO|AS)|SUBSCRIBE\s+(TO\s+)?\w|mz_\w+|COMPUTE\s+REPLICA|CREATE\s+DEFAULT\s+INDEX|INCLUDE\s+(KEY|PARTITION|OFFSET|TIMESTAMP|HEADERS))\b", RegexOptions.IgnoreCase)]
    private static partial Regex MaterializeWords();

    [GeneratedRegex(@"('connector'\s*=|WATERMARK\s+FOR|PROCTIME\s*\(\s*\)|\bTUMBLE\s*\(|\bHOP\s*\(|\bCUMULATE\s*\(|METADATA\s+FROM|METADATA\s+VIRTUAL|'format'\s*=\s*'(json|avro|csv|debezium-json|canal-json)'|\bCREATE\s+(TEMPORARY\s+)?(SYSTEM\s+)?FUNCTION\s+\w+\s+AS\s+'|SET\s+'(execution|table|pipeline|parallelism)\.|\bLIKE\s+\w+\s*\(\s*(INCLUDING|EXCLUDING|OVERWRITING)|\bEXECUTE\s+STATEMENT\s+SET\b|\bINSERT\s+INTO\s+\w+\s+/\*\+\s*OPTIONS)", RegexOptions.IgnoreCase)]
    private static partial Regex FlinkWords();

    [GeneratedRegex(@"\b(SET\s+TERM\s+[^\w\s]{1,3}\s*;?|RECREATE\s+(TABLE|PROCEDURE|VIEW|TRIGGER|EXCEPTION|GENERATOR|SEQUENCE)|CREATE\s+(OR\s+ALTER\s+)?(GENERATOR|EXCEPTION)\b|GEN_ID\s*\(|RDB\$\w+|MON\$\w+|\bSUSPEND\s*;|EXECUTE\s+BLOCK|BLOB\s+SUB_TYPE|RETURNING_VALUES|FOR\s+SELECT\b[^;]{0,300}?\bINTO\s+:|ACTIVE\s+(BEFORE|AFTER)\s+(INSERT|UPDATE|DELETE)|POSITION\s+\d+\s+AS|CHARACTER\s+SET\s+(WIN125\d|UTF8|OCTETS|NONE)\b|ROWS\s+\d+\s+TO\s+\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex FirebirdWords();

    [GeneratedRegex(@"\b(LVARCHAR|DATETIME\s+YEAR\s+TO\s+(SECOND|FRACTION|MINUTE|DAY)|EXTENT\s+SIZE|NEXT\s+SIZE|LOCK\s+MODE\s+(ROW|PAGE|TABLE)|END\s+(PROCEDURE|FUNCTION|FOREACH)\b|DEFINE\s+\w+\s+(LIKE|INT|INTEGER|CHAR|VARCHAR|LVARCHAR|DECIMAL|DATE|SMALLINT)|ON\s+EXCEPTION|IN\s+DBSPACE|SYSMASTER:|INFORMIX\.|DBINFO\s*\(|TRACE\s+(ON|OFF)|SELECT\s+(SKIP\s+\d+\s+)?FIRST\s+\d+\s+(?!ROW))", RegexOptions.IgnoreCase)]
    private static partial Regex InformixWords();
}
