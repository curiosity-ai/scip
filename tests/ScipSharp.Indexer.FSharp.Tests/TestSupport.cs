using ScipSharp.Cli.Linting;

namespace ScipSharp.Indexer.FSharp.Tests;

internal static class TestSupport
{
    public static string TestData => Path.Combine(AppContext.BaseDirectory, "testdata");

    public static string Input(string name) => Path.Combine(TestData, "snapshots", "input", name);

    /// <summary>The checked-in testdata directory (so that snapshot updates land in the source tree), or the copy next to the tests.</summary>
    public static string SourceTestData()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "tests", "ScipSharp.Indexer.FSharp.Tests", "testdata");
            if (Directory.Exists(Path.Combine(candidate, "snapshots", "input"))) return candidate;
        }

        return TestData;
    }

    private static readonly Dictionary<string, FSharpIndexResult> Cache = [];

    /// <summary>Indexes a fixture folder (cached: the fixtures are read only).</summary>
    public static FSharpIndexResult IndexCase(string directory, params string[] inputs)
    {
        var key = directory + "|" + string.Join("|", inputs);
        lock (Cache)
        {
            if (!Cache.TryGetValue(key, out var result))
            {
                result = FSharpProjectIndexer.Build(new FSharpIndexOptions(directory, inputs));
                Cache[key] = result;
            }

            return result;
        }
    }

    public static IEnumerable<SymbolInformation> AllInfos(Index index) =>
        index.Documents.SelectMany(d => d.Symbols).Concat(index.ExternalSymbols);

    public static IEnumerable<string> AllOccurrenceSymbols(Index index) =>
        index.Documents.SelectMany(d => d.Occurrences).Select(o => o.Symbol);

    /// <summary><c>scip lint</c>'s diagnostics, as text.</summary>
    public static List<string> Lint(Index index) => IndexLinter.Lint(index).Select(d => d.ToString() ?? "").ToList();
}
