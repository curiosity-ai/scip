using System.Diagnostics;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Rust;

/// <summary>
/// Rust indexer (port of the SCIP emission of <c>rust-analyzer scip</c>), fully native: Cargo.toml reader plus a
/// token-level scanner. No external toolchain is run. See README.md.
/// </summary>
public sealed class RustIndexer() : IIndexer
{
    public string Name => "rust";

    public string Languages => "Rust";

    public string UpstreamProject => "rust-analyzer";

    public Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        using var log = new ProgressWriter(options.Progress);
        return Task.FromResult(Run(options, log, cancellationToken));
    }

    internal static int Run(IndexerOptions options, TextWriter log, CancellationToken cancellationToken)
    {
        var settings = RustIndexerSettings.Parse(options.Arguments);
        var root = Path.GetFullPath(options.ProjectRoot);
        var output = Path.GetFullPath(options.OutputPath);
        if (!Directory.Exists(root))
        {
            log.WriteLine($"Project root does not exist: {root}");
            return 1;
        }

        log.WriteLine("Generating SCIP start...");
        var watch = Stopwatch.StartNew();
        var temp = output + ".tmp";
        try
        {
            using (var stream = File.Create(temp))
            {
                if (!RunNative(settings, root, stream, log, options.Progress))
                {
                    return 1;
                }
            }

            File.Move(temp, output, overwrite: true);
        }
        finally
        {
            File.Delete(temp);
        }

        log.WriteLine($"Generating SCIP finished {watch.Elapsed}");
        return 0;
    }

    private static string ProjectRootUri(string root) => new Uri(root.TrimEnd('/') + "/").ToString().TrimEnd('/');

    private static bool RunNative(RustIndexerSettings settings, string root, Stream output, TextWriter log, IIndexingProgress progress)
    {
        var packages = CargoWorkspace.Load(root);
        if (packages.Count == 0)
        {
            log.WriteLine($"No Cargo.toml found in {root}.");
            return false;
        }

        HashSet<string> seen = [];
        List<ScanUnit> units = [];
        foreach (var package in packages)
        {
            foreach (var target in package.Targets)
            {
                var scanner = new RustCrateScanner(package, target, seen);
                scanner.Scan();
                foreach (var error in scanner.Errors)
                {
                    log.WriteLine(error);
                }

                units.Add(new ScanUnit(package, target, scanner));
            }
        }

        bool IsExternal(CargoPackage p) =>
            Path.GetRelativePath(root, Path.GetDirectoryName(Path.GetFullPath(p.ManifestPath))!).StartsWith("..", StringComparison.Ordinal);

        string Relative(SourceFileResult file) => IndexingProgress.Relative(root, file.Path);
        var inRoot = units.SelectMany(u => u.Scanner.Files).Count(f => !Relative(f).StartsWith("../", StringComparison.Ordinal));
        var resolved = 0;
        void Report(SourceFileResult file)
        {
            // Files of path dependencies outside the root are resolved too, but are not part of this index.
            if (Relative(file) is var relative && !relative.StartsWith("../", StringComparison.Ordinal))
            {
                progress.File(relative, resolved++, inRoot);
            }
        }

        var externals = RustAnalysis.Analyze(units, IsExternal, log, Report);
        List<Document> documents = [];
        foreach (var unit in units)
        {
            foreach (var file in unit.Scanner.Files)
            {
                var relative = Path.GetRelativePath(root, file.Path).Replace('\\', '/');
                if (relative.StartsWith("../", StringComparison.Ordinal))
                {
                    continue; // outside the project root: not part of this index
                }

                documents.Add(RustIndexAssembler.ToDocument(file, relative));
            }
        }

        var metadata = new Metadata
        {
            Version = ProtocolVersion.UnspecifiedProtocolVersion,
            ToolInfo = new ToolInfo { Name = "scip-rust", Version = typeof(RustIndexer).Assembly.GetName().Version?.ToString() ?? "" },
            ProjectRoot = ProjectRootUri(root),
            TextDocumentEncoding = TextEncoding.Utf8,
        };
        metadata.ToolInfo.Arguments.AddRange(settings.Raw);
        RustIndexAssembler.Write(output, metadata, documents, externals, log);
        return true;
    }
}

/// <summary>Arguments understood by the Rust indexer (currently none are required; kept for CLI compatibility).</summary>
internal sealed class RustIndexerSettings
{
    public IReadOnlyList<string> Raw { get; private set; } = [];

    public static RustIndexerSettings Parse(IReadOnlyList<string> args) => new() { Raw = args };
}

/// <summary>Hands each line written to it to <see cref="IIndexingProgress.Message"/>.</summary>
internal sealed class ProgressWriter(IIndexingProgress progress) : TextWriter
{
    private readonly System.Text.StringBuilder _line = new();

    public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;

    public override void Write(char value)
    {
        if (value == '\n')
        {
            progress.Message(_line.ToString().TrimEnd('\r'));
            _line.Clear();
        }
        else
        {
            _line.Append(value);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _line.Length > 0)
        {
            progress.Message(_line.ToString());
            _line.Clear();
        }

        base.Dispose(disposing);
    }
}
