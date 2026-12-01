using Microsoft.Extensions.Logging;

namespace ScipSharp.Indexing;

/// <summary>Options common to every language indexer.</summary>
/// <param name="ProjectRoot">Directory of the project to index.</param>
/// <param name="OutputPath">Where to write the SCIP index (conventionally <c>index.scip</c>).</param>
/// <param name="Arguments">Language-specific arguments passed through from the CLI.</param>
public sealed record IndexerOptions(string ProjectRoot, string OutputPath, IReadOnlyList<string> Arguments)
{
    public static string DefaultOutputPath => "index.scip";

    /// <summary>
    /// Told which file the indexer is reading and what it has to say while it runs. Defaults to <see cref="IndexingProgress.Console"/>,
    /// which writes the messages to standard error as the indexers always did; a host that shows its own log passes its own.
    /// </summary>
    public IIndexingProgress Progress { get; init; } = IndexingProgress.Console;

    /// <summary>
    /// Where the indexer writes its diagnostics and, when requested, trace output (e.g. <c>--trace</c> of the ABAP indexer).
    /// Null sends them to <see cref="Progress"/> as messages. Indexers that have not adopted it yet ignore it.
    /// </summary>
    public ILogger? Logger { get; init; }
}

/// <summary>What an indexer reports while it runs. Called from the indexer's own threads, possibly several at once.</summary>
public interface IIndexingProgress
{
    /// <summary>The indexer starts reading <paramref name="relativePath"/>.</summary>
    /// <param name="relativePath">The file, relative to the project root and <c>/</c>-separated.</param>
    /// <param name="done">How many files it has started before this one.</param>
    /// <param name="total">How many it will read in this pass, or -1 when it does not know.</param>
    void File(string relativePath, int done, int total);

    /// <summary>A line the indexer has to say: a summary, a warning about a file it skipped, a setting it fell back to.</summary>
    void Message(string message);
}

public static class IndexingProgress
{
    /// <summary>Messages to standard error, file starts ignored.</summary>
    public static IIndexingProgress Console { get; } = new ConsoleProgress();

    /// <summary>Reports nothing.</summary>
    public static IIndexingProgress None { get; } = new NoProgress();

    /// <summary>A path under <paramref name="root"/> as the indexers report it: relative and <c>/</c>-separated.</summary>
    public static string Relative(string root, string path)
        => (Path.IsPathRooted(path) ? Path.GetRelativePath(root, path) : path).Replace('\\', '/');

    private sealed class ConsoleProgress : IIndexingProgress
    {
        public void File(string relativePath, int done, int total) { }
        public void Message(string message) => System.Console.Error.WriteLine(message);
    }

    private sealed class NoProgress : IIndexingProgress
    {
        public void File(string relativePath, int done, int total) { }
        public void Message(string message) { }
    }
}

/// <summary>A per-language SCIP indexer (the C# port of one of the upstream <c>scip-*</c> projects).</summary>
public interface IIndexer
{
    /// <summary>CLI name, e.g. <c>typescript</c>.</summary>
    string Name { get; }

    /// <summary>Human readable languages handled by this indexer.</summary>
    string Languages { get; }

    /// <summary>Upstream project this indexer is ported from (a folder under <c>.reference/</c>), or a parenthesised note such as
    /// <c>(none: native implementation)</c> for indexers written from scratch.</summary>
    string UpstreamProject { get; }

    /// <summary>
    /// Runs the indexer. Returns a process exit code. Reports each file as it starts reading it, and every line it has to say,
    /// through <see cref="IndexerOptions.Progress"/>; nothing is written to the console directly.
    /// </summary>
    Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken);
}
