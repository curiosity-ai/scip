using global::FSharp.Compiler.CodeAnalysis;
using global::FSharp.Compiler.Text;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;
using ScipSharp.Indexer.FSharp.Projects;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.FSharp;

/// <summary>Options of one F# index run.</summary>
/// <param name="ProjectRoot">The folder whose files are indexed (document paths are relative to it).</param>
/// <param name="Inputs">Solutions, projects, scripts or files to index; empty to discover them below the root.</param>
/// <param name="AllowGlobalSymbolDefinitions">Name the projects' own symbols with their assembly name and version instead of <c>. .</c>.</param>
/// <param name="Progress">Told about each file as it is type-checked; <see cref="IndexingProgress.None"/> when null.</param>
internal sealed record FSharpIndexOptions(string ProjectRoot, IReadOnlyList<string> Inputs, bool AllowGlobalSymbolDefinitions = false, IIndexingProgress? Progress = null);

/// <summary>The result of an index run.</summary>
internal sealed record FSharpIndexResult(Index Index, IReadOnlyList<string> FailedProjects, IReadOnlyList<string> Warnings, int ErrorCount);

/// <summary>
/// Indexes F# with FSharp.Compiler.Service, in process: loads the compilations (<see cref="Workspace"/>), type checks
/// each file with FCS and turns its symbol uses into SCIP documents (<see cref="DocumentIndexer"/>). Type errors do not
/// stop anything: what FCS resolved is indexed.
/// </summary>
internal static class FSharpProjectIndexer
{
    public const string ToolName = "scip-fsharp";
    public const string ToolVersion = "0.1.0";

    /// <summary>SCIP_FSHARP_DEBUG=1 prints the type errors and the symbols that could not be named.</summary>
    internal static bool Debug { get; } = Environment.GetEnvironmentVariable("SCIP_FSHARP_DEBUG") is { Length: > 0 } and not "0";

    public static FSharpIndexResult Build(FSharpIndexOptions options, CancellationToken cancellationToken = default)
    {
        var warnings = new List<string>();
        void Warn(string message)
        {
            lock (warnings) warnings.Add(message);
        }

        var root = Path.GetFullPath(options.ProjectRoot);
        var workspace = Workspace.Load(root, options.Inputs, Warn);
        var compilations = workspace.Compilations.ToDictionary(c => c.Key, FsProjectFile.PathComparer);

        var sourceAssemblies = new Dictionary<string, Compilation>(StringComparer.OrdinalIgnoreCase);
        foreach (var compilation in workspace.Compilations) sourceAssemblies.TryAdd(compilation.AssemblyName, compilation);

        var namer = new SymbolNamer(
            assembly => assembly.FileName is null || (sourceAssemblies.ContainsKey(assembly.SimpleName) && IsOutputOf(assembly, sourceAssemblies[assembly.SimpleName])),
            name => options.AllowGlobalSymbolDefinitions && sourceAssemblies.TryGetValue(name, out var c) ? (c.AssemblyName, c.AssemblyVersion) : null);
        var state = new IndexState(namer);

        var checker = FSharpChecker.Create(
            projectCacheSize: FSharpOption<int>.Some(Math.Max(8, compilations.Count + 1)),
            keepAssemblyContents: FSharpOption<bool>.Some(false),
            keepAllBackgroundResolutions: FSharpOption<bool>.Some(true),
            legacyReferenceResolver: null,
            tryGetMetadataSnapshot: null,
            suggestNamesForErrors: FSharpOption<bool>.Some(false),
            keepAllBackgroundSymbolUses: FSharpOption<bool>.Some(true),
            enableBackgroundItemKeyStoreAndSemanticClassification: FSharpOption<bool>.Some(false),
            enablePartialTypeChecking: FSharpOption<bool>.Some(false),
            parallelReferenceResolution: FSharpOption<bool>.Some(false),
            shareImportedAssemblies: FSharpOption<bool>.Some(true),
            captureIdentifiersWhenParsing: FSharpOption<bool>.Some(false),
            documentSource: FSharpOption<DocumentSource>.Some(DocumentSource.NewCustom(FuncConvert.FromFunc<string, FSharpAsync<FSharpOption<ISourceText>?>>(
                path => FSharpAsync.AwaitTask(Task.FromResult<FSharpOption<ISourceText>?>(ReadSource(path, workspace.TextOverrides)))))),
            useTransparentCompiler: FSharpOption<bool>.Some(false),
            transparentCompilerCacheSizes: null);

        var projectOptions = new Dictionary<string, FSharpProjectOptions>(FsProjectFile.PathComparer);
        var documents = new List<Document>();
        var indexedFiles = new HashSet<string>(FsProjectFile.PathComparer);
        var failed = new List<string>(workspace.FailedProjects);
        var errorCount = 0;
        var progress = options.Progress ?? IndexingProgress.None;

        foreach (var compilation in workspace.Compilations)
        {
            cancellationToken.ThrowIfCancellationRequested();
            FSharpProjectOptions projectOption;
            try
            {
                projectOption = OptionsFor(compilation, compilations, projectOptions, []);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException || SymbolNamer.IsFcsFailure(e))
            {
                Warn($"{compilation.Name}: {e.Message}");
                failed.Add(compilation.Key);
                continue;
            }

            foreach (var file in ImplementationsFirst(compilation.SourceFiles))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var relative = Path.GetRelativePath(root, file);
                if (relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) || !indexedFiles.Add(file)) continue;

                // Type checking is the step that takes the time; projects load one after the other, so there is no total.
                progress.File(relative.Replace('\\', '/'), indexedFiles.Count - 1, -1);

                try
                {
                    var results = FSharpAsync.RunSynchronously(
                        checker.GetBackgroundCheckResultsForFileInProject(file, projectOption, null),
                        null,
                        FSharpOption<CancellationToken>.Some(cancellationToken));
                    var check = results.Item2;
                    var errors = check.Diagnostics.Where(d => d.Severity == global::FSharp.Compiler.Diagnostics.FSharpDiagnosticSeverity.Error).ToList();
                    errorCount += errors.Count;
                    if (Debug) foreach (var error in errors) Console.Error.WriteLine($"debug: {relative}: {error}");
                    var text = ReadText(file, workspace.TextOverrides) ?? "";
                    var document = new DocumentIndexer(state, file, relative.Replace('\\', '/'), text, results.Item1, check).Index();
                    documents.Add(document);
                }
                catch (Exception e) when (e is not OperationCanceledException && (SymbolNamer.IsFcsFailure(e) || e is IOException or AggregateException))
                {
                    Warn($"{relative}: could not be checked: {e.Message}");
                }
            }
        }

        checker.InvalidateAll();
        return new FSharpIndexResult(Assemble(root, documents, state), failed, warnings, errorCount);
    }

    /// <summary>
    /// The files to index, each signature file after its implementation file, so the implementation (where the code
    /// is) gets the SymbolInformation of what both define. The order only matters to the indexer, not to FCS.
    /// </summary>
    private static List<string> ImplementationsFirst(IReadOnlyList<string> files)
    {
        var result = new List<string>(files.Count);
        var implementations = files.Where(f => !IsSignature(f)).ToHashSet(FsProjectFile.PathComparer);
        foreach (var file in files)
        {
            if (IsSignature(file) && implementations.Contains(Path.ChangeExtension(file, IsMli(file) ? ".ml" : ".fs"))) continue;
            result.Add(file);
            var signature = Path.ChangeExtension(file, Path.GetExtension(file).Equals(".ml", StringComparison.OrdinalIgnoreCase) ? ".mli" : ".fsi");
            if (!IsSignature(file) && files.Contains(signature, FsProjectFile.PathComparer)) result.Add(signature);
        }

        return result;
    }

    private static bool IsSignature(string file) => Path.GetExtension(file).ToLowerInvariant() is ".fsi" or ".mli";

    private static bool IsMli(string file) => Path.GetExtension(file).Equals(".mli", StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether a referenced assembly is one of the index's compilations (rather than a built copy of something else).</summary>
    private static bool IsOutputOf(global::FSharp.Compiler.Symbols.FSharpAssembly assembly, Compilation compilation) =>
        assembly.FileName is not { Value: var file } || string.Equals(file, OutputPath(compilation), StringComparison.OrdinalIgnoreCase);

    /// <summary>The (never written) output path a compilation is referenced by.</summary>
    private static string OutputPath(Compilation compilation) =>
        Path.Combine(Path.GetDirectoryName(compilation.Key)!, "obj", "scip-fsharp", compilation.AssemblyName + ".dll");

    private static FSharpProjectOptions OptionsFor(Compilation compilation, Dictionary<string, Compilation> all, Dictionary<string, FSharpProjectOptions> cache, HashSet<string> visiting)
    {
        if (cache.TryGetValue(compilation.Key, out var cached)) return cached;
        visiting.Add(compilation.Key);

        var referenced = new List<FSharpReferencedProject>();
        // --out names the assembly (FCS would otherwise name it after the last source file); nothing is written there.
        var flags = new List<string> { "--out:" + OutputPath(compilation), "--noframework", "--nologo", "--debug-", "--optimize-", "--warn:0", "--simpleresolution" };
        flags.AddRange(compilation.Flags);
        flags.AddRange(compilation.References.Select(r => "-r:" + r));

        foreach (var key in compilation.ProjectReferences)
        {
            // A reference cycle is broken at the project that closes it.
            if (visiting.Contains(key) || !all.TryGetValue(key, out var other)) continue;

            var otherOptions = OptionsFor(other, all, cache, visiting);
            var output = OutputPath(other);
            referenced.Add(FSharpReferencedProject.NewFSharpReference(output, otherOptions));
            flags.Add("-r:" + output);
        }

        visiting.Remove(compilation.Key);
        var options = new FSharpProjectOptions(
            compilation.Key.EndsWith(".fsproj", StringComparison.OrdinalIgnoreCase) ? compilation.Key : compilation.Key + ".fsproj",
            FSharpOption<string>.Some(compilation.Key),
            [.. compilation.SourceFiles],
            [.. flags],
            [.. referenced],
            false,
            compilation.IsScript,
            DateTime.UtcNow,
            null,
            FSharpList<Tuple<global::FSharp.Compiler.Text.Range, string, string>>.Empty,
            null);
        cache[compilation.Key] = options;
        return options;
    }

    private static string? ReadText(string path, IReadOnlyDictionary<string, string> overrides)
    {
        if (overrides.TryGetValue(path, out var text)) return text;
        try
        {
            return File.ReadAllText(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static FSharpOption<ISourceText> ReadSource(string path, IReadOnlyDictionary<string, string> overrides) =>
        ReadText(path, overrides) is { } text ? FSharpOption<ISourceText>.Some(SourceText.ofString(text)) : FSharpOption<ISourceText>.None;

    /// <summary>The index: documents in path order, and the external symbols occurrences and relationships use.</summary>
    private static Index Assemble(string root, List<Document> documents, IndexState state)
    {
        var index = new Index
        {
            Metadata = new Metadata
            {
                Version = ProtocolVersion.UnspecifiedProtocolVersion,
                ProjectRoot = new Uri(root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar).AbsoluteUri,
                ToolInfo = new ToolInfo { Name = ToolName, Version = ToolVersion },
                TextDocumentEncoding = TextEncoding.Utf8,
            },
        };
        index.Documents.AddRange(documents.OrderBy(d => d.RelativePath, StringComparer.Ordinal));

        foreach (var symbol in state.External.Keys.Where(state.Defined.Contains).ToList()) state.External.Remove(symbol);
        index.ExternalSymbols.AddRange(state.External.OrderBy(e => e.Key, StringComparer.Ordinal).Select(e => e.Value));

        // Symbols of the index's own projects that are used but defined nowhere it indexed (namespaces, a project
        // outside the root): an external entry keeps `scip lint` satisfied.
        foreach (var missing in state.Referenced.Where(s => !state.Defined.Contains(s) && !state.External.ContainsKey(s)).Order(StringComparer.Ordinal))
        {
            index.ExternalSymbols.Add(new SymbolInformation
            {
                Symbol = missing,
                Kind = missing.EndsWith('/') ? SymbolInformation.Types.Kind.Namespace : SymbolInformation.Types.Kind.UnspecifiedKind,
            });
        }

        return index;
    }
}
