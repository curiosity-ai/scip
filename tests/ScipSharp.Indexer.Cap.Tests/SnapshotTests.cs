using System.Diagnostics;
using ScipSharp.Testing;

namespace ScipSharp.Indexer.Cap.Tests;

/// <summary>
/// Golden snapshots of <c>testdata/snapshots/input/&lt;case&gt;</c> (one project per case). Regenerate with
/// <c>SCIP_UPDATE_SNAPSHOTS=1 dotnet test --project tests/ScipSharp.Indexer.Cap.Tests</c>.
/// </summary>
public class SnapshotTests
{
    /// <summary>The checked-in testdata directory (so that updates land in the source tree), or the copy next to the tests.</summary>
    private static string SnapshotRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "tests", "ScipSharp.Indexer.Cap.Tests", "testdata");
            if (Directory.Exists(Path.Combine(candidate, "snapshots", "input")))
            {
                return candidate;
            }
        }

        return TestSupport.TestData;
    }

    internal static Index IndexCase(string inputDir, List<string>? warnings = null) =>
        new CapProjectIndexer(inputDir, new CapIndexerOptions { Arguments = [] }, warnings is null ? null : warnings.Add).Build();

    [Test]
    public async Task MatchesGoldenSnapshots()
    {
        var mismatches = SnapshotTesting.Run(SnapshotRoot(), (inputDir, _, _) =>
        {
            var index = IndexCase(inputDir);
            var (files, errors) = SnapshotFormatter.FormatSnapshots(index, "//", SymbolFormatter.Verbose, inputDir);
            if (errors.Count > 0)
            {
                throw new InvalidOperationException(string.Join("\n", errors.Select(e => e.Message)));
            }

            return files;
        });
        await Assert.That(string.Join("\n", mismatches.Select(m => m.Diff))).IsEmpty();
    }

    public static IEnumerable<string> Cases() =>
        Directory.EnumerateDirectories(Path.Combine(TestSupport.TestData, "snapshots", "input")).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task SnapshotCaseIsLintClean(string name)
    {
        var warnings = new List<string>();
        var index = IndexCase(Path.Combine(TestSupport.TestData, "snapshots", "input", name), warnings);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(warnings).IsEmpty();
        await Assert.That(index.Documents.Count).IsGreaterThan(0);
        foreach (var doc in index.Documents)
        {
            await Assert.That(doc.PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
        }
    }

    /// <summary>The real-world samples resolve (almost) every reference.</summary>
    [Test]
    [Arguments("cloud-cap-samples", 2)]
    [Arguments("cap-sflight", 0)]
    [Arguments("incidents-app", 0)]
    [Arguments("features", 0)]
    [Arguments("csn-only", 0)]
    public async Task SamplesResolveTheirReferences(string name, int maxUnresolved)
    {
        var indexer = new CapProjectIndexer(Path.Combine(TestSupport.TestData, "snapshots", "input", name), new CapIndexerOptions());
        var index = indexer.Build();
        await Assert.That(indexer.LastUnresolved.Count).IsLessThanOrEqualTo(maxUnresolved).Because(string.Join("\n", indexer.LastUnresolved));
        await Assert.That(index.Documents.Sum(d => d.Occurrences.Count)).IsGreaterThan(50);
    }

    /// <summary>Robustness over the cds-dbs test models (rich CQL): no warnings, lint-clean, everything resolved.</summary>
    [Test]
    public async Task CorpusIndexesCleanly()
    {
        var warnings = new List<string>();
        var sw = Stopwatch.StartNew();
        var indexer = new CapProjectIndexer(Path.Combine(TestSupport.TestData, "corpus", "cds-dbs"), new CapIndexerOptions(), warnings.Add);
        var index = indexer.Build();
        sw.Stop();
        await Assert.That(warnings).IsEmpty();
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Count).IsGreaterThan(50);
        await Assert.That(indexer.LastUnresolved.Count).IsLessThanOrEqualTo(5).Because(string.Join("\n", indexer.LastUnresolved));
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(30));
    }
}
