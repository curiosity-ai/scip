using System.Collections.Concurrent;
using ScipSharp.Indexer.Clang;
using ScipSharp.Indexer.Ruby;
using ScipSharp.Indexer.Sql;
using ScipSharp.Indexing;

namespace ScipSharp.Tests;

/// <summary>Indexers report each file they read through <see cref="IndexerOptions.Progress"/>, once, relative and <c>/</c>-separated.</summary>
public class IndexingProgressTests
{
    [Test]
    public Task SqlReportsEachFile() =>
        ReportsEachFileOnce(new SqlIndexer(), Fixture("ScipSharp.Indexer.Sql.Tests", "testdata", "snapshots", "input", "postgres"), ".sql");

    [Test]
    public Task RubyReportsEachFile() =>
        ReportsEachFileOnce(new RubyIndexer(), Fixture("ScipSharp.Indexer.Ruby.Tests", "Fixtures", "snapshots"), ".rb");

    // Clang indexes its translation units in parallel, so this one also covers reports from several threads.
    [Test]
    public Task ClangReportsEachFile() =>
        ReportsEachFileOnce(new ClangIndexer(), Fixture("ScipSharp.Indexer.Clang.Tests", "Data"), ".cc");

    private static async Task ReportsEachFileOnce(IIndexer indexer, string root, string extension)
    {
        var expected = Directory.EnumerateFiles(root, "*" + extension, SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToList();
        await Assert.That(expected.Count).IsGreaterThan(1);

        var progress = new RecordingProgress();
        var output = Path.Combine(Directory.CreateTempSubdirectory("scip-progress").FullName, "index.scip");
        try
        {
            await indexer.IndexAsync(new IndexerOptions(root, output, []) { Progress = progress }, CancellationToken.None);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(output)!, recursive: true);
        }

        var reported = progress.Files.ToList();
        var paths = reported.Select(r => r.Path).ToList();
        await Assert.That(paths.Order(StringComparer.Ordinal).ToList()).IsEquivalentTo(expected);
        await Assert.That(paths.All(p => !Path.IsPathRooted(p) && !p.Contains('\\', StringComparison.Ordinal) && !p.StartsWith("../", StringComparison.Ordinal))).IsTrue();

        // Every started count from 0 to n-1 appears once, and the total is either unknown or the number of files.
        await Assert.That(reported.Select(r => r.Done).Order().ToList()).IsEquivalentTo(Enumerable.Range(0, reported.Count).ToList());
        await Assert.That(reported.All(r => r.Total == -1 || r.Total == reported.Count)).IsTrue();
    }

    /// <summary>A folder of another test project's fixtures, found from the repository root.</summary>
    private static string Fixture(string project, params string[] path)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ScipSharp.slnx")))
        {
            dir = dir.Parent;
        }

        return Path.Combine([dir?.FullName ?? throw new DirectoryNotFoundException("repository root not found"), "tests", project, .. path]);
    }

    private sealed class RecordingProgress : IIndexingProgress
    {
        public ConcurrentQueue<(string Path, int Done, int Total)> Files { get; } = new();

        public ConcurrentQueue<string> Messages { get; } = new();

        public void File(string relativePath, int done, int total) => Files.Enqueue((relativePath, done, total));

        public void Message(string message) => Messages.Enqueue(message);
    }
}
