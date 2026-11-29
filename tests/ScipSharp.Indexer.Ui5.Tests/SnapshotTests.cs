using ScipSharp.Testing;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>
/// Golden snapshots of <c>testdata/snapshots/input/&lt;case&gt;</c> (one project per case). Regenerate with
/// <c>SCIP_UPDATE_SNAPSHOTS=1 dotnet test --project tests/ScipSharp.Indexer.Ui5.Tests</c>.
/// </summary>
public class SnapshotTests
{
    internal static Index IndexCase(string inputDir) =>
        new Ui5ProjectIndexer(inputDir, new Ui5IndexerOptions { PackageName = Path.GetFileName(inputDir) }).Build();

    [Test]
    public async Task MatchesGoldenSnapshots()
    {
        var mismatches = SnapshotTesting.Run(TestSupport.SourceTestData(), (inputDir, _, _) =>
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
        var index = TestSupport.IndexDirectory(Path.Combine(TestSupport.TestData, "snapshots", "input", name), warnings);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(warnings).IsEmpty();
        await Assert.That(index.Documents.Count).IsGreaterThan(0);
        foreach (var doc in index.Documents)
        {
            await Assert.That(doc.PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
        }

        await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-ui5");
    }
}
