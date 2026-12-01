using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Testing;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// A real-world module (go-chi/chi v5.1.0, MIT) compared with the index the real scip-go v0.2.10 produced for it
/// (<c>testdata/corpus/chi.upstream.scip</c>, generated with Go 1.26 on linux/amd64), rendered as snapshots.
/// </summary>
public class CorpusTests
{
    private static string Corpus => Path.Combine(AppContext.BaseDirectory, "testdata", "corpus");

    [Test]
    public async Task ChiMatchesUpstreamScipGo()
    {
        if (Loader.FindGoRoot(null) is null)
        {
            Skip.Test("no Go standard library sources found (set GOROOT)");
            return;
        }

        var root = Path.Combine(Corpus, "chi");
        var ours = new GoProjectIndexer(new GoIndexOptions
        {
            ModuleRoot = root,
            ModuleVersion = "v0",
            GoStdlibVersion = "go1.26",
            EmitExternalSymbols = false,
            Build = new BuildContext { GOOS = "linux", GOARCH = "amd64", ReleaseMinor = Loader.GoRootReleaseMinor(Loader.FindGoRoot(null)) ?? 24 },
        }).Build();
        var upstream = Index.Parser.ParseFrom(File.ReadAllBytes(Path.Combine(Corpus, "chi.upstream.scip")));

        var expected = Render(upstream, root);
        var actual = Render(ours, root);
        var diffs = new List<string>();
        foreach (var file in expected.Keys.Union(actual.Keys).Order(StringComparer.Ordinal))
        {
            var e = expected.GetValueOrDefault(file, "");
            var a = actual.GetValueOrDefault(file, "");
            if (e != a)
            {
                diffs.Add(SnapshotTesting.UnifiedDiff(file + " (scip-go)", file + " (port)", e, a));
            }
        }

        foreach (var d in diffs.Take(5))
        {
            Console.WriteLine(d);
        }

        await Assert.That(actual.Count).IsEqualTo(expected.Count);
        await Assert.That(diffs).IsEmpty();
    }

    private static Dictionary<string, string> Render(Index index, string root)
    {
        var (files, errors) = SnapshotFormatter.FormatSnapshots(index, "//", SymbolFormatter.Verbose, root);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join("\n", errors.Select(e => e.Message)));
        }

        return files.ToDictionary(f => f.RelativePath, f => f.Text, StringComparer.Ordinal);
    }
}
