using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Ui5;

/// <summary>
/// Native C# SCIP indexer for SAP UI5 / Fiori apps: XML views and fragments, <c>manifest.json</c>, OData V2/V4
/// metadata and annotation documents, i18n bundles, plus a cheap scan of controller scripts. No node, UI5 tooling or
/// other external tool is needed. See README.md in this project for the symbol scheme, scope and known gaps.
/// </summary>
public sealed class Ui5Indexer : IIndexer
{
    private const string Usage = """
        usage: scip index ui5 [options]

        scip-ui5 indexes the SAP UI5 / Fiori artefacts below the project root (native C# indexer): manifest.json,
        XML views and fragments, OData metadata/annotation documents (EDMX), i18n .properties and controller scripts.

        Options:
          -h --help                    display this help and exit
             --package-name=<name>     package of files outside any component (default: the project directory name)
             --package-version=<v>     version of components without sap.app/applicationVersion (default: empty)
             --no-scripts              do not emit documents for controller/module scripts (.js/.ts)
             --no-typescript-links     use scip-ui5 symbols for controller/module members instead of the symbols
                                       `scip index typescript` emits for them
             --exclude=<dir>           also skip directories with this name (repeatable)
        """;

    public string Name => "ui5";

    public string Languages => "SAP UI5 / Fiori (XML views, manifest.json, OData EDMX and annotations)";

    public string UpstreamProject => "(none: native implementation)";

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        var opts = new Ui5IndexerOptions { Arguments = options.Arguments };
        var excludes = new HashSet<string>(Ui5IndexerOptions.DefaultExcludes, StringComparer.OrdinalIgnoreCase);
        foreach (var arg in options.Arguments)
        {
            if (arg is "-h" or "--help")
            {
                Console.Out.WriteLine(Usage);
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
            else if (Value(arg, "--exclude") is { } x)
            {
                excludes.Add(x);
            }
            else if (arg == "--no-scripts")
            {
                opts = opts with { IndexScripts = false };
            }
            else if (arg == "--no-typescript-links")
            {
                opts = opts with { LinkTypeScript = false };
            }
            else
            {
                Console.Error.WriteLine($"error: unknown option '{arg}'\n{Usage}");
                return 1;
            }
        }

        opts = opts with { ExcludedDirectories = excludes };
        var root = Path.GetFullPath(options.ProjectRoot).TrimEnd(Path.DirectorySeparatorChar);
        if (!Directory.Exists(root))
        {
            options.Progress.Message($"error: project root not found: {root}");
            return 1;
        }

        return await LargeStackThread.Run(async () =>
        {
            var indexer = new Ui5ProjectIndexer(root, opts, options.Progress.Message, options.Progress);
            await using var stream = File.Create(options.OutputPath);
            using var writer = new IndexWriter(stream, leaveOpen: true);
            var externals = indexer.Run(
                doc =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    writer.WriteDocument(doc);
                },
                writer.WriteMetadata);
            foreach (var s in externals)
            {
                writer.WriteExternalSymbol(s);
            }

            return 0;
        });
    }

    private static string? Value(string arg, string name) =>
        arg.StartsWith(name + "=", StringComparison.Ordinal) ? arg[(name.Length + 1)..] : null;
}
