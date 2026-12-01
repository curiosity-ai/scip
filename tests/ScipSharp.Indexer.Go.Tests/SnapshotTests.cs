namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// The upstream scip-go snapshot suite (testdata/internal/testdata/snapshots, copied from scip-go @ e44a76b2), compared
/// byte for byte. Set <c>GO_SNAPSHOT_DIFF_DIR</c> to write the diffs of failing cases to a directory.
/// </summary>
public class SnapshotTests
{
    public static IEnumerable<string> Cases() => SnapshotHarness.Cases();

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task MatchesUpstreamGolden(string testCase)
    {
        if (Loading.Loader.FindGoRoot(null) is null)
        {
            Skip.Test("no Go standard library sources found (set GOROOT); the goldens reference the standard library");
        }

        var mismatches = SnapshotHarness.Compare(testCase);
        if (Environment.GetEnvironmentVariable("GO_SNAPSHOT_DIFF_DIR") is { Length: > 0 } dir)
        {
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, testCase + ".diff");
            File.WriteAllText(path, string.Join("\n", mismatches.Select(m => m.Diff)));
            if (mismatches.Count == 0)
            {
                File.Delete(path);
            }
        }

        await Assert.That(mismatches.Select(m => m.File).ToList()).IsEmpty();
    }
}
