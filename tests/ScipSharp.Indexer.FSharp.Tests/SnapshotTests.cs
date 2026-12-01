using ScipSharp.Testing;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>
/// Golden snapshots of <c>testdata/snapshots/input/&lt;case&gt;</c>. Regenerate with
/// <c>SCIP_UPDATE_SNAPSHOTS=1 dotnet test --project tests/ScipSharp.Indexer.FSharp.Tests</c>.
/// </summary>
public class SnapshotTests
{
    [Test]
    public async Task MatchesGoldenSnapshots()
    {
        var mismatches = SnapshotTesting.Run(TestSupport.SourceTestData(), (inputDir, _, _) =>
        {
            var index = TestSupport.IndexCase(inputDir).Index;
            var (files, errors) = SnapshotFormatter.FormatSnapshots(index, "//", SymbolFormatter.Verbose, inputDir);
            if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n", errors.Select(e => e.Message)));
            return files;
        });
        await Assert.That(string.Join("\n", mismatches.Select(m => m.Diff))).IsEmpty();
    }

    public static IEnumerable<string> Cases() =>
        Directory.EnumerateDirectories(Path.Combine(TestSupport.TestData, "snapshots", "input")).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task CaseIsLintClean(string name)
    {
        var result = TestSupport.IndexCase(TestSupport.Input(name));
        await Assert.That(result.Index.Documents.Count).IsGreaterThan(0);
        await Assert.That(TestSupport.Lint(result.Index)).IsEmpty();
        foreach (var document in result.Index.Documents)
        {
            await Assert.That(document.PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
            await Assert.That(document.Language).IsEqualTo("FSharp");
        }
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task CaseTypeChecksWithoutErrors(string name)
    {
        // The fixtures are valid F#: every type error would mean a reference or the compilation order is wrong.
        var result = TestSupport.IndexCase(TestSupport.Input(name));
        await Assert.That(result.ErrorCount).IsEqualTo(0);
    }
}
