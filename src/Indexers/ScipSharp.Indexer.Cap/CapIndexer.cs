using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Cap;

/// <summary>
/// Native C# SCIP indexer for SAP Cloud Application Programming Model (CAP) CDS models (CDL and CSN), without node,
/// <c>@sap/cds</c> or any other external tool. See README.md in this project for the symbol scheme, scope and gaps.
/// </summary>
public sealed class CapIndexer : IIndexer
{
    private const string Usage = """
        usage: scip index cap [options]

        scip-cap indexes the CDS models (.cds; .csn/csn.json when there are no .cds files) below the project root,
        following `using ... from` into npm workspaces, node_modules and @sap/cds/common (native C# indexer).

        Options:
          -h --help                    display this help and exit
             --package-name=<name>     package name in symbols (default: package.json name or the directory name)
             --package-version=<v>     package version in symbols (default: package.json version)
             --no-node-modules         do not load models from node_modules (imports become unresolved stand-ins)
             --no-i18n                 do not index i18n .properties files and {i18n>key} references
             --exclude-dir=<name>      skip directories with this name (repeatable)
        """;

    public string Name => "cap";

    public string Languages => "SAP CAP CDS (CDL, CSN)";

    public string UpstreamProject => "(none: native implementation)";

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);
        var opts = new CapIndexerOptions { Arguments = options.Arguments };
        var excluded = new HashSet<string>(StringComparer.Ordinal);
        foreach (var arg in options.Arguments)
        {
            if (arg is "-h" or "--help")
            {
                await Console.Out.WriteLineAsync(Usage.AsMemory(), cancellationToken);
                return 0;
            }

            if (Value(arg, "--package-name") is { } n)
            {
                opts = opts with { PackageName = n };
            }
            else if (Value(arg, "--package-version") is { } v)
            {
                opts = opts with { PackageVersion = v };
            }
            else if (Value(arg, "--exclude-dir") is { } x)
            {
                excluded.Add(x);
            }
            else if (arg == "--no-node-modules")
            {
                opts = opts with { UseNodeModules = false };
            }
            else if (arg == "--no-i18n")
            {
                opts = opts with { IndexI18n = false };
            }
            else
            {
                await Console.Error.WriteLineAsync($"error: unknown option '{arg}'\n{Usage}".AsMemory(), cancellationToken);
                return 1;
            }
        }

        opts = opts with { ExcludedDirectories = excluded };
        var root = Path.GetFullPath(options.ProjectRoot).TrimEnd(Path.DirectorySeparatorChar);
        if (!Directory.Exists(root) && !File.Exists(root))
        {
            await Console.Error.WriteLineAsync($"error: project root not found: {root}".AsMemory(), cancellationToken);
            return 1;
        }

        return await LargeStackThread.Run(() => Index(root, opts, options.OutputPath, cancellationToken));
    }

    private static async Task<int> Index(string root, CapIndexerOptions opts, string outputPath, CancellationToken cancellationToken)
    {
        var indexer = new CapProjectIndexer(root, opts, Console.Error.WriteLine);
        await using var stream = File.Create(outputPath);
        using var writer = new IndexWriter(stream, leaveOpen: true);
        var count = 0;
        var external = indexer.Run(
            doc =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                writer.WriteDocument(doc);
                count++;
            },
            writer.WriteMetadata);
        foreach (var s in external)
        {
            writer.WriteExternalSymbol(s);
        }

        await Console.Error.WriteLineAsync($"scip-cap: indexed {count} file(s), {external.Count} external symbol(s)".AsMemory(), cancellationToken);
        return 0;
    }

    private static string? Value(string arg, string name) =>
        arg.StartsWith(name + "=", StringComparison.Ordinal) ? arg[(name.Length + 1)..] : null;
}
