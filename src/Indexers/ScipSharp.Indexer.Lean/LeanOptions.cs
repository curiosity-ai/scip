namespace ScipSharp.Indexer.Lean;

/// <summary>Options of the Lean indexer (see <see cref="LeanIndexer"/> for the command line syntax).</summary>
public sealed record LeanOptions
{
    /// <summary>Package name in symbols (default: the lakefile's <c>name</c>, else the directory name).</summary>
    public string? PackageName { get; init; }

    /// <summary>Package version in symbols (default: the lakefile's <c>version</c>, else <c>.</c>).</summary>
    public string? PackageVersion { get; init; }

    /// <summary>Package manager in symbols (default: <c>lake</c> when a lakefile exists, else <c>.</c>).</summary>
    public string? PackageManager { get; init; }

    /// <summary>Overrides the lakefile's <c>autoImplicit</c> option.</summary>
    public bool? AutoImplicit { get; init; }

    /// <summary>Directory names or project-relative paths that are not indexed (in addition to <c>.lake</c>, <c>lake-packages</c>
    /// and hidden directories).</summary>
    public IReadOnlyList<string> Exclude { get; init; } = [];
}
