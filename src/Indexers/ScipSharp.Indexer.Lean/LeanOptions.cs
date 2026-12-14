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

    /// <summary>
    /// Read the dependencies' compiled <c>.olean</c> files (with the ScipSharp.Lean.Kernel reader) to resolve external names. On by
    /// default; the search path is <see cref="OleanPaths"/>, then the project's <c>.lake</c> build and packages, then the
    /// toolchain named by <c>lean-toolchain</c> when elan has installed it.
    /// </summary>
    public bool Oleans { get; init; } = true;

    /// <summary>Extra <c>.olean</c> search roots (directories laid out like <c>.lake/build/lib/lean</c>), searched first.</summary>
    public IReadOnlyList<string> OleanPaths { get; init; } = [];

    /// <summary>Whether to look for the elan toolchain named by <c>lean-toolchain</c> (on by default).</summary>
    public bool Toolchain { get; init; } = true;
}
