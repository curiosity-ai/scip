using ScipSharp.Indexing;
using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Semantics;

namespace ScipSharp.Indexer.Cap;

/// <summary>Options of the CAP indexer.</summary>
public sealed record CapIndexerOptions
{
    /// <summary>Overrides the package name of the project root (default: <c>package.json</c> name or the directory name).</summary>
    public string? PackageName { get; init; }

    /// <summary>Overrides the package version of the project root (default: <c>package.json</c> version).</summary>
    public string? PackageVersion { get; init; }

    /// <summary>Follow <c>using … from '&lt;package&gt;'</c> into <c>node_modules</c> (indexed as external symbols).</summary>
    public bool UseNodeModules { get; init; } = true;

    /// <summary>Index <c>_i18n/*.properties</c> files and <c>{i18n&gt;key}</c> references.</summary>
    public bool IndexI18n { get; init; } = true;

    /// <summary>Additional directory names that are never descended into.</summary>
    public IReadOnlySet<string> ExcludedDirectories { get; init; } = new HashSet<string>(StringComparer.Ordinal);

    public IReadOnlyList<string> Arguments { get; init; } = [];
}

/// <summary>
/// Indexes a CAP project: loads every <c>.cds</c> file below the root (or the CSN files when there are none) plus
/// everything reachable through <c>using … from</c>, builds the model, and emits one SCIP document per project
/// file (and per i18n <c>.properties</c> file). Definitions of files outside the project (node_modules,
/// <c>@sap/cds/common</c>, built-in types) become external symbols.
/// </summary>
public sealed class CapProjectIndexer(string root, CapIndexerOptions options, Action<string>? warn = null, IIndexingProgress? progress = null)
{
    public const string ToolName = "scip-cap";

    public const string ToolVersion = "0.1.0";

    private string BaseDirectory => File.Exists(root) ? Path.GetDirectoryName(Path.GetFullPath(root))! : Path.GetFullPath(root);

    public Metadata CreateMetadata()
    {
        var full = BaseDirectory.Replace(Path.DirectorySeparatorChar, '/');
        var meta = new Metadata
        {
            Version = ProtocolVersion.UnspecifiedProtocolVersion,
            ProjectRoot = "file://" + (full.StartsWith('/') ? "" : "/") + full,
            TextDocumentEncoding = TextEncoding.Utf8,
            ToolInfo = new ToolInfo { Name = ToolName, Version = ToolVersion },
        };
        meta.ToolInfo.Arguments.AddRange(options.Arguments);
        return meta;
    }

    /// <summary>Runs the indexer, streaming documents; returns the external symbols.</summary>
    public List<SymbolInformation> Run(Action<Document> onDocument, Action<Metadata>? onMetadata = null)
    {
        onMetadata?.Invoke(CreateMetadata());
        var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        var loader = new ModelLoader(fullRoot, options, warn, progress);
        loader.Load();
        var model = new CapModel(loader, warn);
        model.Build();
        var i18n = new I18nCatalog(options.IndexI18n ? loader.I18nFiles : [], File.Exists(fullRoot) ? BaseDirectory : fullRoot, loader.Packages, warn);
        var registry = new SymbolRegistry();
        var infos = new SymbolInfos(model, i18n, registry);
        var applied = new AppliedAnnotations();
        var documents = loader.Files.Where(f => f.IsDocument).OrderBy(f => f.RelativePath, StringComparer.Ordinal).ToList();
        foreach (var file in documents)
        {
            try
            {
                Emitter.CollectAnnotations(model, i18n, infos, applied, file);
            }
            catch (Exception e) when (e is InvalidOperationException or ArgumentException or IndexOutOfRangeException or NullReferenceException or KeyNotFoundException)
            {
                // Reported by the emission below.
            }
        }

        foreach (var file in documents)
        {
            Document doc;
            try
            {
                doc = Emitter.Emit(model, i18n, infos, registry, applied, file);
            }
            catch (Exception e) when (e is InvalidOperationException or ArgumentException or IndexOutOfRangeException or NullReferenceException or KeyNotFoundException)
            {
                warn?.Invoke($"warning: failed to index {file.RelativePath}: {e.Message}");
                doc = new Document { RelativePath = file.RelativePath, Language = "CDS", PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart };
            }

            onDocument(doc);
        }

        foreach (var file in i18n.Files.Where(f => f.IsDocument))
        {
            onDocument(EmitI18n(file, registry, infos));
        }

        LastUnresolved = registry.Unresolved;
        return ExternalSymbols(registry, infos);
    }

    /// <summary>The names the last <see cref="Run"/> could not resolve (<c>path:line: name</c>).</summary>
    public IReadOnlyList<string> LastUnresolved { get; private set; } = [];

    private static Document EmitI18n(I18nFile file, SymbolRegistry registry, SymbolInfos infos)
    {
        var doc = new DocumentBuilder(file.RelativePath, "Properties", file.Source, registry);
        foreach (var entry in file.Entries)
        {
            var symbol = I18nCatalog.Symbol(file.Package, entry.Key);
            var target = new I18nTarget(file, entry);
            doc.Add(entry.KeySpan, symbol, SymbolRole.Definition, target, entry.LineSpan);
            doc.AddInfo(symbol, () => infos.Create(symbol, target));
        }

        return doc.Build();
    }

    private static List<SymbolInformation> ExternalSymbols(SymbolRegistry registry, SymbolInfos infos)
    {
        var external = new List<SymbolInformation>();
        var done = new HashSet<string>(registry.Claimed, StringComparer.Ordinal);
        while (true)
        {
            var pending = registry.Referenced.Where(kv => !done.Contains(kv.Key)).OrderBy(kv => kv.Key, StringComparer.Ordinal).ToList();
            if (pending.Count == 0)
            {
                break;
            }

            foreach (var (symbol, target) in pending)
            {
                done.Add(symbol);
                external.Add(infos.Create(symbol, target));
            }
        }

        external.Sort((a, b) => string.CompareOrdinal(a.Symbol, b.Symbol));
        return external;
    }

    /// <summary>Builds the whole index in memory (tests, small projects).</summary>
    public Index Build()
    {
        var index = new Index();
        var ext = Run(index.Documents.Add, m => index.Metadata = m);
        index.ExternalSymbols.AddRange(ext);
        return index;
    }
}
