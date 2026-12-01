using ScipSharp.Indexing;
using ScipSharp.Indexer.Ui5.App;
using ScipSharp.Indexer.Ui5.OData;
using ScipSharp.Indexer.Ui5.Scripts;
using ScipSharp.Indexer.Ui5.Text;
using ScipSharp.Indexer.Ui5.Views;
using ScipSharp.Indexer.Ui5.Xml;

namespace ScipSharp.Indexer.Ui5;

/// <summary>Options of the UI5 indexer.</summary>
public sealed record Ui5IndexerOptions
{
    /// <summary>Package name for files that no <c>manifest.json</c> covers (default: the project directory name).</summary>
    public string? PackageName { get; init; }

    /// <summary>Package version for components whose manifest has no <c>sap.app/applicationVersion</c>.</summary>
    public string PackageVersion { get; init; } = "";

    /// <summary>Whether controller/module scripts (<c>.js</c>/<c>.ts</c>) get documents with their handler definitions and UI5 references.</summary>
    public bool IndexScripts { get; init; } = true;

    /// <summary>
    /// Whether controller/module members are named like <c>scip index typescript</c> names them (run on the same project
    /// root), so that view handlers link to the TypeScript index; otherwise this indexer's own symbols are used.
    /// </summary>
    public bool LinkTypeScript { get; init; } = true;

    public IReadOnlyList<string> Arguments { get; init; } = [];

    /// <summary>Directory names that are never descended into.</summary>
    public IReadOnlySet<string> ExcludedDirectories { get; init; } = DefaultExcludes;

    public static readonly IReadOnlySet<string> DefaultExcludes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "node_modules", "dist", "bin", "obj", "artifacts", "target", "coverage", "gen", "mta_archives", "resources",
    };
}

/// <summary>
/// Indexes the UI5/Fiori artefacts below a directory: <c>manifest.json</c> descriptors, XML views and fragments,
/// OData metadata and annotation documents (EDMX, V2 and V4), i18n <c>.properties</c> bundles and — cheaply —
/// controller/module scripts. Works in passes: collect (descriptors, OData model, view/fragment/script facts, i18n
/// keys), then emit one SCIP document per file, then external symbol information for whatever was referenced but
/// not defined (UI5 library classes, vocabulary terms, services outside the project).
/// </summary>
public sealed class Ui5ProjectIndexer(string root, Ui5IndexerOptions options, Action<string>? warn = null, IIndexingProgress? progress = null)
{
    public const string ToolName = "scip-ui5";

    public const string ToolVersion = "0.1.0";

    private const long MaxFileSize = 32L * 1024 * 1024;

    private enum FileKind
    {
        Manifest,
        Xml,
        Properties,
        Script,
    }

    private string BaseDirectory => File.Exists(root) ? Path.GetDirectoryName(Path.GetFullPath(root))! : root;

    /// <summary>The candidate files, project-relative with forward slashes, in ordinal order.</summary>
    private List<(string Path, FileKind Kind)> DiscoverFiles()
    {
        var result = new List<(string, FileKind)>();
        var baseDir = BaseDirectory;
        var stack = new Stack<string>();
        stack.Push(baseDir);
        while (stack.Count > 0)
        {
            var dir = stack.Pop();
            List<string> entries;
            try
            {
                entries = [.. Directory.EnumerateFileSystemEntries(dir)];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                warn?.Invoke($"warning: cannot read {dir}: {e.Message}");
                continue;
            }

            foreach (var entry in entries)
            {
                var name = Path.GetFileName(entry);
                if (Directory.Exists(entry))
                {
                    if (!name.StartsWith('.') && !options.ExcludedDirectories.Contains(name) && (File.GetAttributes(entry) & FileAttributes.ReparsePoint) == 0)
                    {
                        stack.Push(entry);
                    }

                    continue;
                }

                FileKind? kind = name switch
                {
                    "manifest.json" => FileKind.Manifest,
                    _ when name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".edmx", StringComparison.OrdinalIgnoreCase) => FileKind.Xml,
                    _ when name.EndsWith(".properties", StringComparison.OrdinalIgnoreCase) => FileKind.Properties,
                    _ when (name.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".ts", StringComparison.OrdinalIgnoreCase))
                        && !name.EndsWith(".d.ts", StringComparison.OrdinalIgnoreCase) && !name.EndsWith(".min.js", StringComparison.OrdinalIgnoreCase) => FileKind.Script,
                    _ => null,
                };
                if (kind is { } k)
                {
                    result.Add((Path.GetRelativePath(baseDir, entry).Replace(Path.DirectorySeparatorChar, '/'), k));
                }
            }
        }

        result.Sort((a, b) => string.CompareOrdinal(a.Item1, b.Item1));
        return result;
    }

    public Metadata CreateMetadata()
    {
        var full = Path.GetFullPath(BaseDirectory).Replace(Path.DirectorySeparatorChar, '/');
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

    private int _read;

    private string? Read(string relativePath)
    {
        // Each discovered file is read at most once, in one of the passes below; scripts outside an app are never read.
        progress?.File(relativePath, _read++, -1);
        try
        {
            var full = Path.Combine(BaseDirectory, relativePath);
            if (new FileInfo(full).Length > MaxFileSize)
            {
                warn?.Invoke($"warning: skipping {relativePath}: larger than {MaxFileSize / (1024 * 1024)} MB");
                return null;
            }

            return SourceText.Decode(File.ReadAllBytes(full));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            warn?.Invoke($"warning: cannot read {relativePath}: {e.Message}");
            return null;
        }
    }

    /// <summary>Runs the indexer, streaming documents; returns the external symbols.</summary>
    public List<SymbolInformation> Run(Action<Document> onDocument, Action<Metadata>? onMetadata = null)
    {
        onMetadata?.Invoke(CreateMetadata());
        var files = DiscoverFiles();
        var project = new Ui5Project(options.PackageName ?? Path.GetFileName(Path.GetFullPath(BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)), options.PackageVersion);
        var existing = new HashSet<string>(files.Select(f => f.Path), StringComparer.Ordinal);
        if (options.LinkTypeScript)
        {
            project.TypeScript = new Scripts.TypeScriptSymbols(BaseDirectory);
        }

        // 1. Descriptors.
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (path, kind) in files)
        {
            if (kind != FileKind.Manifest || Read(path) is not { } text)
            {
                continue;
            }

            texts[path] = text;
            var dir = path.Contains('/', StringComparison.Ordinal) ? path[..path.LastIndexOf('/')] : "";
            var fallbackId = (dir.Length == 0 ? project.DefaultApp.DefaultPackageName : dir).Replace('/', '.');
            var app = AppInfo.FromManifest(path, text, fallbackId, options.PackageVersion, existing.Contains);

            project.AddApp(app);
            foreach (var lib in Libraries(app))
            {
                project.Libraries.Add(lib);
            }
        }

        // 2. XML: OData documents, views and fragments.
        var views = new List<ViewFile>();
        foreach (var (path, kind) in files)
        {
            if (kind != FileKind.Xml || Read(path) is not { } text)
            {
                continue;
            }

            var xml = XmlParser.Parse(text);
            if (EdmxDocument.TryLoad(path, text, xml) is { } edmx)
            {
                project.Edmx[path] = edmx;
                texts[path] = text;
            }
            else if (ViewFile.TryLoad(path, text, xml, project.AppOf(path)) is { } view)
            {
                views.Add(view);
                texts[path] = text;
            }
        }

        foreach (var edmx in project.Edmx.Values)
        {
            edmx.Collect(project.Edm);
        }

        project.Edm.ResolveAssociations();
        foreach (var view in views)
        {
            project.Artefacts[view.Name] = view.Kind;
            if (!project.Ids.TryGetValue(view.Name, out var ids))
            {
                ids = new HashSet<string>(StringComparer.Ordinal);
                project.Ids[view.Name] = ids;
            }

            ids.UnionWith(view.Ids);
            if (view.ControllerName is { } controller)
            {
                project.ViewControllers[view.Name] = controller;
                project.Artefacts.TryAdd(controller, ArtefactKind.Controller);
            }
        }

        // 3. Scripts.
        var scripts = new List<ScriptScanner>();
        if (options.IndexScripts)
        {
            foreach (var (path, kind) in files)
            {
                if (kind != FileKind.Script || IsTestOrMock(path))
                {
                    continue;
                }

                var app = project.AppOf(path);
                if (app.Id.Length == 0 || Read(path) is not { } text || ScriptScanner.TryLoad(path, text, app) is not { } script)
                {
                    continue;
                }

                script.Register(project);
                scripts.Add(script);
            }
        }

        // 4. i18n bundles.
        var bundles = new List<(string Path, AppInfo App, string Bundle, List<PropertyEntry> Entries, string Text)>();
        foreach (var (path, kind) in files)
        {
            if (kind != FileKind.Properties || Read(path) is not { } text)
            {
                continue;
            }

            var app = project.AppOf(path);
            var bundle = BundleOf(app, path, existing);
            var entries = PropertiesIndexer.Parse(text);
            if (!project.I18nKeys.TryGetValue(bundle, out var keys))
            {
                keys = new HashSet<string>(StringComparer.Ordinal);
                project.I18nKeys[bundle] = keys;
            }

            keys.UnionWith(entries.Select(e => e.Key));
            bundles.Add((path, app, bundle, entries, text));
        }

        // 5. Which controllers handle the events of which fragments.
        foreach (var view in views)
        {
            if (view.Kind == ArtefactKind.View && view.ControllerName is { } controller)
            {
                foreach (var fragment in view.UsedFragments)
                {
                    AddOwner(project, fragment, controller);
                }
            }
        }

        foreach (var script in scripts)
        {
            script.RegisterFragmentOwners(project);
        }

        PropagateFragmentOwners(project, views);

        // 6. Documents.
        var table = new SymbolTable();
        var byPath = new Dictionary<string, Func<DocumentBuilder?>>(StringComparer.Ordinal);
        foreach (var app in project.Apps)
        {
            if (app.ManifestPath is { } mp && app.ManifestSource is { } source)
            {
                byPath[mp] = () =>
                {
                    var b = new DocumentBuilder(mp, "JSON", source, table);
                    new ManifestIndexer(project, app, b).Emit();
                    return b;
                };
            }
        }

        foreach (var (path, edmx) in project.Edmx)
        {
            byPath[path] = () =>
            {
                var b = new DocumentBuilder(path, "XML", edmx.Source, table);
                edmx.Emit(b, project.Edm);
                return b;
            };
        }

        foreach (var view in views)
        {
            byPath[view.RelativePath] = () =>
            {
                var b = new DocumentBuilder(view.RelativePath, "XML", new SourceText(view.Text), table);
                new ViewIndexer(project, view, b).Emit();
                return b;
            };
        }

        foreach (var (path, app, bundle, entries, text) in bundles)
        {
            byPath[path] = () =>
            {
                var b = new DocumentBuilder(path, "Properties", new SourceText(text), table);
                PropertiesIndexer.Emit(project, app, bundle, entries, b);
                return b;
            };
        }

        foreach (var script in scripts)
        {
            byPath[script.RelativePath] = () =>
            {
                var b = new DocumentBuilder(script.RelativePath, script.Language, script.Source, table);
                script.Emit(project, b);
                return b.OccurrenceCount > 0 ? b : null;
            };
        }

        foreach (var (path, build) in byPath.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            DocumentBuilder? b;
            try
            {
                b = build();
            }
            catch (Exception e) when (e is InvalidOperationException or ArgumentException or IndexOutOfRangeException or InsufficientExecutionStackException or FormatException)
            {
                warn?.Invoke($"warning: failed to index {path}: {e.Message}");
                continue;
            }

            if (b is not null)
            {
                onDocument(b.Build());
            }
        }

        return table.Externals();
    }

    /// <summary>Builds the whole index in memory (tests, small projects).</summary>
    public Index Build()
    {
        var index = new Index();
        var ext = Run(index.Documents.Add, m => index.Metadata = m);
        index.ExternalSymbols.AddRange(ext);
        return index;
    }

    private static IEnumerable<string> Libraries(AppInfo app) =>
        ((((app.Manifest as Json.JsonObject)?["sap.ui5"] as Json.JsonObject)?["dependencies"] as Json.JsonObject)?["libs"] as Json.JsonObject)?.Members.Select(m => m.Key.Value) ?? [];

    private static bool IsTestOrMock(string path) =>
        path.Split('/').Any(s => s is "test" or "localService" or "integration" or "unit" or "__tests__");

    /// <summary>The bundle module of a properties file: locale variants (<c>i18n_de.properties</c>) map to the base bundle.</summary>
    private static string BundleOf(AppInfo app, string path, HashSet<string> existing)
    {
        var slash = path.LastIndexOf('/');
        var dir = slash < 0 ? "" : path[..(slash + 1)];
        var name = path[(slash + 1)..^".properties".Length];
        for (var u = name.IndexOf('_', StringComparison.Ordinal); u > 0; u = name.IndexOf('_', u + 1))
        {
            if (existing.Contains(dir + name[..u] + ".properties"))
            {
                name = name[..u];
                break;
            }
        }

        var basePath = dir + name + ".properties";
        return app.ModuleName(app.RelativeToRoot(basePath) ?? basePath, ".properties");
    }

    private static void AddOwner(Ui5Project project, string fragment, string controller)
    {
        if (!project.FragmentOwners.TryGetValue(fragment, out var owners))
        {
            owners = new HashSet<string>(StringComparer.Ordinal);
            project.FragmentOwners[fragment] = owners;
        }

        owners.Add(controller);
    }

    /// <summary>Fragments used by fragments are handled by the controllers of the outer fragment (bounded fixpoint).</summary>
    private static void PropagateFragmentOwners(Ui5Project project, List<ViewFile> views)
    {
        var fragments = views.Where(v => v.Kind == ArtefactKind.Fragment && v.UsedFragments.Count > 0).ToList();
        for (var round = 0; round < 16; round++)
        {
            var changed = false;
            foreach (var f in fragments)
            {
                if (!project.FragmentOwners.TryGetValue(f.Name, out var owners))
                {
                    continue;
                }

                foreach (var inner in f.UsedFragments)
                {
                    foreach (var owner in owners.ToList())
                    {
                        if (!project.FragmentOwners.TryGetValue(inner, out var innerOwners) || !innerOwners.Contains(owner))
                        {
                            AddOwner(project, inner, owner);
                            changed = true;
                        }
                    }
                }
            }

            if (!changed)
            {
                break;
            }
        }
    }
}
