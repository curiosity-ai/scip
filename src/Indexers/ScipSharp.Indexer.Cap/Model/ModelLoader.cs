using ScipSharp.Indexing;
using System.Text;
using ScipSharp.Indexer.Cap.Csn;
using ScipSharp.Indexer.Cap.Lexing;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Model;

/// <summary>A loaded model source (CDL or CSN), possibly outside the project (node_modules, built-ins).</summary>
internal sealed class ModelFile(string absolutePath, string relativePath, PackageInfo package, bool isDocument, CdsFile syntax, bool isCsn)
{
    public string AbsolutePath { get; } = absolutePath;

    /// <summary>Path relative to the project root with '/' separators (documents only; otherwise informational).</summary>
    public string RelativePath { get; } = relativePath;

    public PackageInfo Package { get; } = package;

    /// <summary>True when a SCIP document is emitted for this file (it is part of the indexed project).</summary>
    public bool IsDocument { get; } = isDocument;

    public CdsFile Syntax { get; } = syntax;

    public bool IsCsn { get; } = isCsn;

    public SourceText Source { get; } = new(syntax.Text);

    public string Directory => Path.GetDirectoryName(AbsolutePath) ?? "";

    /// <summary>Resolved targets of each <c>using … from</c> (empty when unresolved).</summary>
    public Dictionary<UsingStatement, List<ModelFile>> Imports { get; } = [];
}

/// <summary>A <c>using … from 'x'</c> whose target could not be found.</summary>
internal sealed record UnresolvedImport(ModelFile File, UsingStatement Using, string From);

/// <summary>
/// Discovers the model files of a project and follows <c>using … from</c> (relative files, directories with
/// <c>index.cds</c>, npm workspaces, <c>node_modules</c> packages and <c>@sap/cds/common</c>), with cycle detection.
/// </summary>
internal sealed class ModelLoader
{
    private static readonly HashSet<string> ExcludedDirectories = new(StringComparer.OrdinalIgnoreCase)
    {
        "node_modules", "gen", "target", "bin", "obj", "artifacts", "mta_archives", "dist", "coverage", "__pycache__",
    };

    private readonly string _root;
    private readonly CapIndexerOptions _options;
    private readonly Action<string>? _warn;
    private readonly IIndexingProgress? _progress;
    private int _read;
    private readonly Dictionary<string, ModelFile> _byPath = new(StringComparer.Ordinal);
    private readonly Queue<ModelFile> _pending = new();
    private readonly HashSet<ModelFile> _queued = [];
    private readonly HashSet<string> _i18nPaths = new(StringComparer.Ordinal);

    public ModelLoader(string root, CapIndexerOptions options, Action<string>? warn, IIndexingProgress? progress = null)
    {
        _root = root;
        _options = options;
        _warn = warn;
        _progress = progress;
        var rootInfo = PackageRegistry.Read(root);
        var rootPackage = new PackageInfo(
            options.PackageName ?? rootInfo?.Name ?? DirectoryName(root),
            options.PackageVersion ?? rootInfo?.Version ?? "",
            root);
        Packages = new PackageRegistry(root, rootPackage);
    }

    public PackageRegistry Packages { get; }

    public List<ModelFile> Files { get; } = [];

    public List<UnresolvedImport> Unresolved { get; } = [];

    /// <summary>The <c>.properties</c> files of i18n folders in the project (and in loaded packages).</summary>
    public List<(string AbsolutePath, bool IsDocument)> I18nFiles { get; } = [];

    /// <summary>The virtual file holding the built-in types (<c>cds.String</c>, …).</summary>
    public ModelFile? BuiltinTypesFile { get; private set; }

    private static string DirectoryName(string dir)
    {
        var name = Path.GetFileName(Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar));
        return name.Length == 0 ? "cap" : name;
    }

    public void Load()
    {
        var cdsFiles = new List<string>();
        var csnFiles = new List<string>();
        var i18nDirs = new HashSet<string>(StringComparer.Ordinal);
        Discover(cdsFiles, csnFiles, i18nDirs);
        foreach (var path in cdsFiles.Count > 0 ? cdsFiles : csnFiles)
        {
            Add(path, isDocument: true);
        }

        foreach (var dir in i18nDirs.Order(StringComparer.Ordinal))
        {
            AddI18nFolder(dir, isDocument: true);
        }

        var (models, _) = PackageRegistry.ReadCdsConfig(_root);
        foreach (var model in models)
        {
            foreach (var f in ResolveModule(model, _root, out _))
            {
                Enqueue(f);
            }
        }

        while (_pending.Count > 0)
        {
            var file = _pending.Dequeue();
            foreach (var u in file.Syntax.Usings)
            {
                if (u.From is not { Length: > 0 } from)
                {
                    continue;
                }

                var targets = ResolveModule(from, file.Directory, out var isPackage);
                file.Imports[u] = targets;
                if (targets.Count == 0)
                {
                    Unresolved.Add(new UnresolvedImport(file, u, from));
                    if (!isPackage)
                    {
                        _warn?.Invoke($"warning: {file.RelativePath}: cannot resolve '{from}'");
                    }
                }

                foreach (var t in targets)
                {
                    Enqueue(t);
                }
            }
        }

        BuiltinTypesFile = CreateBuiltinTypesFile();
    }

    private ModelFile CreateBuiltinTypesFile()
    {
        var cds = Packages.Virtual(PackageInfo.CdsPackage, CdsVersion());
        return new ModelFile("@sap/cds/builtins", "@sap/cds/builtins", cds, isDocument: false, new CdsFile("@sap/cds/builtins", ""), isCsn: false);
    }

    private string CdsVersion() =>
        Packages.FindPackageDirectory(PackageInfo.CdsPackage, _root, _options.UseNodeModules) is { } dir ? PackageRegistry.Read(dir)?.Version ?? "" : "";

    private void Enqueue(ModelFile file)
    {
        if (_queued.Add(file))
        {
            Files.Add(file);
            _pending.Enqueue(file);
        }
    }

    private void Discover(List<string> cdsFiles, List<string> csnFiles, HashSet<string> i18nDirs)
    {
        if (File.Exists(_root))
        {
            cdsFiles.Add(_root);
            return;
        }

        var stack = new Stack<string>();
        stack.Push(_root);
        while (stack.Count > 0)
        {
            var dir = stack.Pop();
            List<string> entries;
            try
            {
                entries = System.IO.Directory.EnumerateFileSystemEntries(dir).ToList();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                _warn?.Invoke($"warning: cannot read {dir}: {e.Message}");
                continue;
            }

            entries.Sort(StringComparer.Ordinal);
            if (entries.Any(e => Path.GetFileName(e) == "package.json"))
            {
                Packages.AddWorkspace(dir);
            }

            foreach (var entry in entries)
            {
                var name = Path.GetFileName(entry);
                if (System.IO.Directory.Exists(entry))
                {
                    // A linked directory is not followed: a link back to an ancestor would list the tree again and again.
                    if (name.StartsWith('.') || ExcludedDirectories.Contains(name) || _options.ExcludedDirectories.Contains(name) || ScipSharp.Indexing.ProjectFiles.IsLinkedDirectory(entry))
                    {
                        continue;
                    }

                    if (IsI18nFolderName(name))
                    {
                        i18nDirs.Add(entry);
                    }

                    stack.Push(entry);
                }
                else if (name.EndsWith(".cds", StringComparison.OrdinalIgnoreCase))
                {
                    cdsFiles.Add(entry);
                }
                else if (name.EndsWith(".csn", StringComparison.OrdinalIgnoreCase) || name.Equals("csn.json", StringComparison.OrdinalIgnoreCase))
                {
                    csnFiles.Add(entry);
                }
            }
        }

        cdsFiles.Sort(StringComparer.Ordinal);
        csnFiles.Sort(StringComparer.Ordinal);
    }

    private static bool IsI18nFolderName(string name) => name is "_i18n" or "i18n";

    private void AddI18nFolder(string dir, bool isDocument)
    {
        try
        {
            foreach (var f in System.IO.Directory.EnumerateFiles(dir, "*.properties").Order(StringComparer.Ordinal))
            {
                if (_i18nPaths.Add(f))
                {
                    I18nFiles.Add((f, isDocument));
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _warn?.Invoke($"warning: cannot read {dir}: {e.Message}");
        }
    }

    private bool IsInsideProject(string path)
    {
        var rel = Path.GetRelativePath(_root, path);
        if (rel.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(rel))
        {
            return false;
        }

        return !rel.Split(Path.DirectorySeparatorChar).Any(s => s == "node_modules");
    }

    /// <summary>Loads (or returns the already loaded) model file at <paramref name="path"/>.</summary>
    private ModelFile? Add(string path, bool isDocument)
    {
        path = Path.GetFullPath(path);
        if (_byPath.TryGetValue(path, out var existing))
        {
            return existing;
        }

        // Imports are found while loading, so the total is not known up front.
        _progress?.File(IndexingProgress.Relative(File.Exists(_root) ? Path.GetDirectoryName(_root)! : _root, path), _read++, -1);
        string text;
        try
        {
            text = DecodeText(File.ReadAllBytes(path));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _warn?.Invoke($"warning: cannot read {path}: {e.Message}");
            return null;
        }

        var document = isDocument && IsInsideProject(path);
        var relative = File.Exists(_root) ? Path.GetFileName(path) : Path.GetRelativePath(_root, path).Replace(Path.DirectorySeparatorChar, '/');
        var isCsn = !path.EndsWith(".cds", StringComparison.OrdinalIgnoreCase);
        CdsFile syntax;
        try
        {
            syntax = isCsn ? CsnReader.Read(text, relative) : CdsParser.Parse(text, relative);
        }
#pragma warning disable CA1031 // a broken file must not stop the indexer
        catch (Exception e)
#pragma warning restore CA1031
        {
            _warn?.Invoke($"warning: failed to parse {relative}: {e.Message}");
            syntax = new CdsFile(relative, text);
        }

        if (isCsn && syntax.Statements.Count == 0 && path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var file = new ModelFile(path, relative, Packages.PackageOf(path), document, syntax, isCsn);
        _byPath[path] = file;
        if (!document)
        {
            // i18n bundles of loaded packages provide texts for external symbols.
            foreach (var name in new[] { "_i18n", "i18n" })
            {
                var dir = Path.Combine(file.Directory, name);
                if (System.IO.Directory.Exists(dir))
                {
                    AddI18nFolder(dir, isDocument: false);
                }
            }
        }

        Enqueue(file);
        return file;
    }

    /// <summary>Resolves the target of <c>using from '<paramref name="from"/>'</c>.</summary>
    private List<ModelFile> ResolveModule(string from, string fromDirectory, out bool isPackage)
    {
        var result = new List<ModelFile>();
        isPackage = false;
        from = from.Trim();
        if (from.Length == 0)
        {
            return result;
        }

        if (from.StartsWith("./", StringComparison.Ordinal) || from.StartsWith("../", StringComparison.Ordinal) || from is "." or ".."
            || from.StartsWith(".\\", StringComparison.Ordinal) || from.StartsWith("..\\", StringComparison.Ordinal) || Path.IsPathRooted(from))
        {
            var target = Path.GetFullPath(Path.Combine(fromDirectory, from));
            AddResolved(target, result, packageRoot: false);
            return result;
        }

        isPackage = true;
        var segments = from.Split('/');
        var packageName = from.StartsWith('@') && segments.Length >= 2 ? segments[0] + "/" + segments[1] : segments[0];
        var rest = string.Join('/', segments.Skip(from.StartsWith('@') ? 2 : 1));
        var packageDir = Packages.FindPackageDirectory(packageName, fromDirectory, _options.UseNodeModules);
        if (packageDir is null && fromDirectory != _root)
        {
            packageDir = Packages.FindPackageDirectory(packageName, _root, _options.UseNodeModules);
        }

        if (packageDir is not null)
        {
            AddResolved(rest.Length > 0 ? Path.Combine(packageDir, rest) : packageDir, result, packageRoot: rest.Length == 0);
        }

        if (result.Count == 0 && packageName == PackageInfo.CdsPackage && rest is "common" or "common.cds")
        {
            result.Add(CommonFile());
        }

        return result;
    }

    private ModelFile CommonFile()
    {
        if (_byPath.TryGetValue(BuiltIns.CommonPath, out var f))
        {
            return f;
        }

        var syntax = CdsParser.Parse(BuiltIns.CommonDeclarations, BuiltIns.CommonPath);
        var file = new ModelFile(BuiltIns.CommonPath, BuiltIns.CommonPath, Packages.Virtual(PackageInfo.CdsPackage, CdsVersion()), isDocument: false, syntax, isCsn: false);
        _byPath[BuiltIns.CommonPath] = file;
        return file;
    }

    private void AddResolved(string target, List<ModelFile> result, bool packageRoot)
    {
        foreach (var candidate in new[] { target, target + ".cds", target + ".csn", target + ".json" })
        {
            if (File.Exists(candidate) && (candidate == target ? IsModelFile(candidate) : true))
            {
                if (Add(candidate, isDocument: true) is { } f)
                {
                    result.Add(f);
                }

                return;
            }
        }

        if (!System.IO.Directory.Exists(target))
        {
            return;
        }

        foreach (var index in new[] { "index.cds", "index.csn", "csn.json" })
        {
            var p = Path.Combine(target, index);
            if (File.Exists(p))
            {
                if (Add(p, isDocument: true) is { } f)
                {
                    result.Add(f);
                }

                return;
            }
        }

        // A directory without index: all of its .cds files; a package root without index: its default folders.
        var dirs = packageRoot ? new[] { target, Path.Combine(target, "db"), Path.Combine(target, "srv"), Path.Combine(target, "app") } : [target];
        foreach (var dir in dirs.Where(System.IO.Directory.Exists))
        {
            var index = Path.Combine(dir, "index.cds");
            var files = File.Exists(index) ? [index] : System.IO.Directory.EnumerateFiles(dir, "*.cds").Order(StringComparer.Ordinal).ToList();
            foreach (var file in files)
            {
                if (Add(file, isDocument: true) is { } f)
                {
                    result.Add(f);
                }
            }
        }
    }

    private static bool IsModelFile(string path) =>
        path.EndsWith(".cds", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".csn", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".json", StringComparison.OrdinalIgnoreCase);

    public static string DecodeText(byte[] bytes)
    {
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes).TrimStart('﻿');
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(bytes);
        }
    }
}
