using System.Diagnostics;
using System.Text;

namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>
/// The sqlfluff fixtures of the dialects added on top of the core ones (Snowflake, BigQuery, ...): every file indexes
/// without errors, lint-clean, with a reasonable share of resolved references; and auto-detection does not take
/// files of the core dialects' corpora away from them. Set <c>SCIP_SQL_CORPUS_STATS=&lt;file&gt;</c> to write per-corpus
/// statistics.
/// </summary>
public class DialectCorpusTests
{
    /// <summary>
    /// Corpus directory, dialect, minimal share of resolved (non-external) references, and whether the corpus as a project
    /// is detected as the dialect. sqlfluff fixtures are isolated statements over tables they never create, so the
    /// resolved share is low for every dialect (11-48% for the core ones); the minimum guards against regressions.
    /// Hive, Impala and Athena fixtures are detected as Spark SQL (same family and rules), MariaDB and Doris ones as
    /// MySQL / StarRocks.
    /// </summary>
    public static IEnumerable<(string Directory, string Dialect, double MinResolved, bool DetectProject)> Corpora() =>
    [
        ("sqlfluff/snowflake", "snowflake", 0.15, true),
        ("sqlfluff/bigquery", "bigquery", 0.08, true),
        ("sqlfluff/redshift", "redshift", 0.19, true),
        ("sqlfluff/databricks", "databricks", 0.15, true),
        ("sqlfluff/sparksql", "sparksql", 0.08, true),
        ("sqlfluff/hive", "hive", 0.09, false),
        ("sqlfluff/impala", "impala", 0.1, false),
        ("sqlfluff/trino", "trino", 0.23, true),
        ("sqlfluff/athena", "athena", 0.1, false),
        ("sqlfluff/duckdb", "duckdb", 0.08, true),
        ("sqlfluff/clickhouse", "clickhouse", 0.06, true),
        ("sqlfluff/db2", "db2", 0.03, true),
        ("sqlfluff/teradata", "teradata", 0.07, true),
        ("sqlfluff/mariadb", "mariadb", 0.42, false),
        ("sqlfluff/greenplum", "greenplum", 0.01, true),
        ("sqlfluff/vertica", "vertica", 0.08, true),
        ("sqlfluff/exasol", "exasol", 0.25, true),
        ("sqlfluff/starrocks", "starrocks", 0.07, true),
        ("sqlfluff/doris", "doris", 0.1, false),
        ("sqlfluff/materialize", "materialize", 0.23, true),
        ("sqlfluff/flink", "flink", 0.26, true),
    ];

    private static readonly Lock StatsLock = new();

    [Test]
    [MethodDataSource(nameof(Corpora))]
    public async Task IndexesDialectCorpus(string directory, string dialect, double minResolved, bool detectProject)
    {
        var d = Dialects.TryParse(dialect, out var parsed) ? parsed : throw new ArgumentException(dialect);
        var dir = Path.Combine(TestSupport.TestData, "corpus", directory);
        var warnings = new List<string>();
        var sw = Stopwatch.StartNew();
        var index = new SqlProjectIndexer(dir, new SqlIndexerOptions { Dialect = d, PackageName = "corpus" }, warnings.Add).Build();
        sw.Stop();
        await Assert.That(warnings).IsEmpty();
        var files = Directory.GetFiles(dir, "*.sql");
        await Assert.That(index.Documents.Count).IsEqualTo(files.Length);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();

        var occurrences = index.Documents.SelectMany(doc => doc.Occurrences).ToList();
        var definitions = occurrences.Count(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0);
        var references = occurrences.Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0).ToList();
        var resolved = ResolvedShare(index);
        var detectedFiles = files.Count(f => Dialects.Detect([File.ReadAllText(f)]) == d);
        var projectDialect = Dialects.Detect(files.Select(File.ReadAllText));
        WriteStats($"{directory,-22} {dialect,-11} files={files.Length,4} defs={definitions,5} refs={references.Count,5} resolved={resolved,6:P1} detected={detectedFiles,4}/{files.Length,-4} project={projectDialect.Name(),-11} {sw.ElapsedMilliseconds,5} ms");

        await Assert.That(definitions).IsGreaterThan(files.Length / 2);
        await Assert.That(references.Count).IsGreaterThan(definitions / 4); // some fixtures are almost only DDL
        await Assert.That(resolved).IsGreaterThanOrEqualTo(minResolved);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(60));
        if (detectProject)
        {
            await Assert.That(projectDialect).IsEqualTo(d);
        }
    }

    /// <summary>The core corpora (and snapshot inputs) are detected exactly as without the newer dialects' signals.</summary>
    [Test]
    public async Task DetectionDoesNotStealCoreDialectFiles()
    {
        var roots = new[] { "ansi", "postgres", "tsql", "mysql", "sqlite", "oracle" }.Select(c => Path.Combine(TestSupport.TestData, "corpus", "sqlfluff", c))
            .Append(Path.Combine(TestSupport.TestData, "corpus", "postgres-regress"))
            .Concat(Directory.GetDirectories(Path.Combine(TestSupport.TestData, "snapshots", "input"))
                .Where(d => !Dialects.TryParse(Path.GetFileName(d), out var sd) || sd.IsCore()));
        var stolen = new List<string>();
        var total = 0;
        foreach (var file in roots.SelectMany(r => Directory.EnumerateFiles(r, "*.sql", SearchOption.AllDirectories)))
        {
            var text = File.ReadAllText(file);
            var core = Dialects.Detect([text], c => c.IsCore());
            var all = Dialects.Detect([text]);
            total++;
            if (all != core)
            {
                stolen.Add($"{Path.GetRelativePath(TestSupport.TestData, file)}: {core.Name()} -> {all.Name()} [{string.Join(", ", Dialects.Explain(text))}]");
            }
        }

        WriteStats($"core corpora: {stolen.Count}/{total} files detected differently: {string.Join("; ", stolen)}");
        await Assert.That(stolen).IsEmpty();
    }

    /// <summary>The share of non-local references whose symbol is defined in the project (not an external symbol).</summary>
    internal static double ResolvedShare(Index index)
    {
        var external = index.ExternalSymbols.Select(s => s.Symbol).ToHashSet(StringComparer.Ordinal);
        var global = index.Documents.SelectMany(doc => doc.Occurrences)
            .Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0 && !o.Symbol.StartsWith("local ", StringComparison.Ordinal)).ToList();
        return global.Count == 0 ? 1.0 : global.Count(o => !external.Contains(o.Symbol)) / (double)global.Count;
    }

    internal static void WriteStats(string line)
    {
        if (Environment.GetEnvironmentVariable("SCIP_SQL_CORPUS_STATS") is { Length: > 0 } path)
        {
            lock (StatsLock)
            {
                File.AppendAllText(path, line + "\n", Encoding.UTF8);
            }
        }
    }
}
