using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Lean;

/// <summary>
/// Native C# SCIP indexer for Lean 4 (the latest stable release, v4.36.0). Lexing, command splitting, scoping
/// (namespaces, sections, <c>open</c>, <c>export</c>, <c>variable</c>) and name resolution are implemented in C#; no
/// <c>lean</c>, <c>lake</c>, elan or language server is run. See README.md for the symbol scheme and known gaps.
/// </summary>
public sealed class LeanIndexer : IIndexer
{
    private const string Usage = """
        usage: scip index lean [--project-root <dir>] [--output <file>] [options]

        Indexes every .lean file below the project root (skipping .lake/, lake-packages/ and hidden
        directories). Package name, version, source directories and autoImplicit come from
        lakefile.toml / lakefile.lean.

        Options:
          -h --help                    display this help and exit
             --package-name=<name>     package name in symbols (default: the lakefile's name, else the directory name)
             --package-version=<v>     package version in symbols (default: the lakefile's version, else '.')
             --package-manager=<m>     package manager in symbols (default: 'lake' when a lakefile exists, else '.')
             --auto-implicit=<bool>    override the lakefile's autoImplicit option
             --exclude=<path>          directory name or project-relative path to skip (repeatable)
             --olean-path=<dir>        extra .olean search root, searched first (repeatable)
             --no-oleans               do not read the dependencies' .olean files
             --no-toolchain            do not look for the elan toolchain named by lean-toolchain

        Names from dependencies are resolved against their compiled .olean files when they exist:
        --olean-path, then .lake/build/lib/lean and .lake/packages/*/.lake/build/lib/lean, then the
        elan toolchain of lean-toolchain. Run `lake build` (or `lake exe cache get` for Mathlib) first.
        """;

    public string Name => "lean";

    public string Languages => "Lean 4 (v" + LeanProjectIndexer.LeanVersion + ")";

    public string UpstreamProject => "(none: native implementation)";

    /// <summary>Parses the indexer-specific arguments. Returns null and prints a message on errors.</summary>
    internal static LeanOptions? ParseArguments(IReadOnlyList<string> args, TextWriter error, out bool help)
    {
        help = false;
        var exclude = new List<string>();
        var oleanPaths = new List<string>();
        bool oleans = true, toolchain = true;
        string? name = null, version = null, manager = null;
        bool? autoImplicit = null;
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            string? Value(string option)
            {
                if (arg.StartsWith(option + "=", StringComparison.Ordinal))
                {
                    return arg[(option.Length + 1)..];
                }

                return arg == option && i + 1 < args.Count ? args[++i] : null;
            }

            if (arg is "-h" or "--help")
            {
                help = true;
                return null;
            }

            if (arg.StartsWith("--package-name", StringComparison.Ordinal))
            {
                name = Value("--package-name");
            }
            else if (arg.StartsWith("--package-version", StringComparison.Ordinal))
            {
                version = Value("--package-version");
            }
            else if (arg.StartsWith("--package-manager", StringComparison.Ordinal))
            {
                manager = Value("--package-manager");
            }
            else if (arg.StartsWith("--auto-implicit", StringComparison.Ordinal))
            {
                var v = Value("--auto-implicit");
                if (!bool.TryParse(v, out var b))
                {
                    error.WriteLine($"invalid --auto-implicit value '{v}' (expected true or false)");
                    return null;
                }

                autoImplicit = b;
            }
            else if (arg.StartsWith("--exclude", StringComparison.Ordinal))
            {
                if (Value("--exclude") is { } v)
                {
                    exclude.Add(v);
                }
            }
            else if (arg.StartsWith("--olean-path", StringComparison.Ordinal))
            {
                if (Value("--olean-path") is { } v)
                {
                    oleanPaths.Add(v);
                }
            }
            else if (arg == "--no-oleans")
            {
                oleans = false;
            }
            else if (arg == "--no-toolchain")
            {
                toolchain = false;
            }
            else
            {
                error.WriteLine($"unknown option '{arg}' (see --help)");
                return null;
            }
        }

        return new LeanOptions
        {
            PackageName = name,
            PackageVersion = version,
            PackageManager = manager,
            AutoImplicit = autoImplicit,
            Exclude = exclude,
            Oleans = oleans,
            OleanPaths = oleanPaths,
            Toolchain = toolchain,
        };
    }

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        var parsed = ParseArguments(options.Arguments, Console.Error, out var help);
        if (help)
        {
            await Console.Out.WriteLineAsync(Usage.AsMemory(), CancellationToken.None);
            return 0;
        }

        if (parsed is null)
        {
            return 1;
        }

        if (!Directory.Exists(options.ProjectRoot))
        {
            options.Progress.Message($"project root does not exist: {options.ProjectRoot}");
            return 1;
        }

        try
        {
            var indexer = new LeanProjectIndexer(options.ProjectRoot, parsed, options.Arguments, options.Progress);
            await using var stream = File.Create(options.OutputPath);
            using var writer = new IndexWriter(stream, leaveOpen: true);
            indexer.Run(
                writer.WriteMetadata,
                doc =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    writer.WriteDocument(doc);
                },
                writer.WriteExternalSymbol);
            return 0;
        }
        catch (InvalidOperationException e)
        {
            options.Progress.Message(e.Message);
            return 1;
        }
    }
}
