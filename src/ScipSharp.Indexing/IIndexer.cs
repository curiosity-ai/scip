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
    /// Where the indexer writes its diagnostics and, when requested, trace output (e.g. <c>--trace</c> of the ABAP indexer).
    /// Null keeps the indexer's default, normally stderr. Indexers that have not adopted it yet ignore it.
    /// </summary>
    public ILogger? Logger { get; init; }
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

    /// <summary>Runs the indexer. Returns a process exit code.</summary>
    Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken);
}
