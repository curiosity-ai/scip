using ScipSharp.Indexing;

namespace ScipSharp.Indexer.FSharp;

/// <summary>
/// SCIP indexer for F#, built on FSharp.Compiler.Service (in process; no SDK, compiler or language server is run).
/// Symbols follow scip-dotnet's scheme for the compiled assembly, so F# and C# indexes agree. See README.md.
/// </summary>
public sealed class FSharpIndexer : IIndexer
{
    private const string Usage = """
        usage: scip index fsharp [options] [<solution|project|script|file|folder>...]

        scip-fsharp indexes F# solutions (.sln/.slnx), projects (.fsproj), scripts (.fsx) and loose .fs/.fsi files with
        FSharp.Compiler.Service. Without inputs it finds solutions in the project root (else every .fsproj below it),
        plus every script; loose files are indexed when there is no project.

        Options:
          -h --help                            display this help and exit
             --allow-global-symbol-definitions name the projects' own symbols with their assembly name and version
                                               instead of the index-local package '. .'
        """;

    public string Name => "fsharp";

    public string Languages => "F#";

    public string UpstreamProject => "(none: built on FSharp.Compiler.Service)";

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);
        var inputs = new List<string>();
        var allowGlobal = false;
        foreach (var argument in options.Arguments)
        {
            switch (argument)
            {
                case "-h" or "--help":
                    await Console.Out.WriteLineAsync(Usage.AsMemory(), cancellationToken);
                    return 0;
                case "--allow-global-symbol-definitions":
                    allowGlobal = true;
                    break;
                default:
                    if (argument.StartsWith('-'))
                    {
                        await Console.Error.WriteLineAsync($"error: unknown option '{argument}'\n{Usage}".AsMemory(), cancellationToken);
                        return 1;
                    }

                    inputs.Add(argument);
                    break;
            }
        }

        if (!Directory.Exists(options.ProjectRoot))
        {
            await Console.Error.WriteLineAsync($"error: project root does not exist: {options.ProjectRoot}".AsMemory(), cancellationToken);
            return 1;
        }

        // FCS and the indexer recurse once per nesting level of the source: give them a large stack.
        var result = await LargeStackThread.Run(() => Task.FromResult(
            FSharpProjectIndexer.Build(new FSharpIndexOptions(options.ProjectRoot, inputs, allowGlobal), cancellationToken)));

        foreach (var warning in result.Warnings.Distinct()) await Console.Error.WriteLineAsync(("warning: " + warning).AsMemory(), cancellationToken);
        foreach (var project in result.FailedProjects) await Console.Error.WriteLineAsync($"error: could not load '{project}'; its sources were not indexed".AsMemory(), cancellationToken);

        var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(options.OutputPath));
        if (outputDirectory is not null) Directory.CreateDirectory(outputDirectory);

        await using (var stream = File.Create(options.OutputPath))
        {
            using var writer = new IndexWriter(stream, leaveOpen: true);
            writer.WriteMetadata(result.Index.Metadata);
            foreach (var document in result.Index.Documents) writer.WriteDocument(document);
            foreach (var external in result.Index.ExternalSymbols) writer.WriteExternalSymbol(external);
        }

        if (result.Index.Documents.Count == 0)
        {
            await Console.Error.WriteLineAsync("error: no F# sources were found to index".AsMemory(), cancellationToken);
            return 1;
        }

        await Console.Error.WriteLineAsync(
            $"done: {options.OutputPath} ({result.Index.Documents.Count} documents{(result.ErrorCount > 0 ? $", {result.ErrorCount} type errors (indexed what resolved)" : "")})".AsMemory(),
            cancellationToken);
        return result.FailedProjects.Count > 0 ? 1 : 0;
    }
}
