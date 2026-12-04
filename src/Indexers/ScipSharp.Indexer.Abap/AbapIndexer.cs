using System.Globalization;
using Microsoft.Extensions.Logging;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Native C# SCIP indexer for ABAP: indexes a folder of abapGit sources without an SAP system or any external tool.
/// Built on a C# port of the abaplint parser and syntax check (see README.md in this project).
/// </summary>
public sealed partial class AbapIndexer : IIndexer
{
    private const string Usage = """
        usage: scip index abap [options]

        scip-abap is a SCIP indexer for ABAP sources in abapGit layout (native C# port of abaplint).

        Options:
          -h --help                    display this help and exit
             --release=<name>          ABAP release for parsing, e.g. v740sp08, v757, Cloud (default: from abaplint.json, else the newest)
             --config=<path>           abaplint.json to read (default: abaplint.json in the project root, if any)
             --project-name=<name>     package name of the symbols (default: name of the project folder)
             --project-version=<v>     package version of the symbols (default: .)
             --root-package=<name>     the abapGit root package of the folder, which .abapgit.xml does not store; names the
                                       packages of a PREFIX (and MIXED) folder logic, and the root of FULL
             --trace                   log every phase, object and file (implies --watchdog=10; env SCIP_ABAP_TRACE=1)
             --watchdog=<seconds>      report any step (phase/object/file/row) running longer than this (env SCIP_ABAP_WATCHDOG)
        """;

    public string Name => "abap";

    public string Languages => "ABAP";

    public string UpstreamProject => "abaplint";

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);
        var logger = options.Logger ?? new ProgressLogger(options.Progress);
        var settings = new AbapIndexerSettings(
            Arguments: options.Arguments,
            Logger: logger,
            Trace: AbapTrace.VerboseFromEnvironment,
            Watchdog: AbapTrace.WatchdogFromEnvironment);
        foreach (var arg in options.Arguments)
        {
            if (arg is "-h" or "--help")
            {
                Console.Out.WriteLine(Usage);
                return 0;
            }

            settings = arg switch
            {
                "--trace" => settings with { Trace = true },
                _ when Value(arg, "--watchdog") is { } v => settings with { Watchdog = Seconds(v) },
                _ when Value(arg, "--release") is { } v => settings with { Release = v },
                _ when Value(arg, "--config") is { } v => settings with { ConfigPath = Path.GetFullPath(v) },
                _ when Value(arg, "--project-name") is { } v => settings with { PackageName = v },
                _ when Value(arg, "--project-version") is { } v => settings with { PackageVersion = v },
                _ when Value(arg, "--root-package") is { } v => settings with { RootPackage = v },
                _ => settings,
            };
        }

        try
        {
            var indexer = new AbapProjectIndexer(options.ProjectRoot, settings, message => LogDiagnostic(logger, message), options.Progress);
            await using var stream = File.Create(options.OutputPath);
            using var writer = new IndexWriter(stream, leaveOpen: true);
            writer.WriteMetadata(indexer.CreateMetadata());
            var count = 0;
            foreach (var external in indexer.Run(
                         doc =>
                         {
                             writer.WriteDocument(doc);
                             count++;
                         },
                         cancellationToken))
            {
                writer.WriteExternalSymbol(external);
            }

            LogIndexed(logger, count);
            return 0;
        }
        catch (InvalidOperationException e)
        {
            LogFailed(logger, e.Message);
            return 1;
        }
    }

    private static string? Value(string arg, string option) =>
        arg.StartsWith(option + "=", StringComparison.Ordinal) ? arg[(option.Length + 1)..] : null;

    private static TimeSpan? Seconds(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var s) && s > 0 ? TimeSpan.FromSeconds(s) : null;

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Message}")]
    private static partial void LogDiagnostic(ILogger logger, string message);

    [LoggerMessage(Level = LogLevel.Information, Message = "scip-abap: {Count} documents indexed")]
    private static partial void LogIndexed(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Message}")]
    private static partial void LogFailed(ILogger logger, string message);
}
