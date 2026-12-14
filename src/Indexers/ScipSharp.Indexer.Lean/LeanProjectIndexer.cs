using System.Text;
using ScipSharp.Indexer.Lean.Semantics;
using ScipSharp.Indexer.Lean.Syntax;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Lean;

/// <summary>
/// Indexes every <c>.lean</c> file below a project root. Three passes: the files are lexed and split into commands (twice
/// when the project declares notations, whose atoms join the token table); every file's declarations are collected; then
/// names are resolved and one document per file is streamed out. Pure managed code: no <c>lean</c>, <c>lake</c> or
/// language server.
/// </summary>
public sealed partial class LeanProjectIndexer(string projectRoot, LeanOptions? options = null, IReadOnlyList<string>? arguments = null, IIndexingProgress? progress = null)
{
    public const string ToolName = "scip-lean";

    public const string ToolVersion = "0.1.0";

    /// <summary>The Lean release whose syntax the indexer follows.</summary>
    public const string LeanVersion = "4.36.0";

    private static readonly HashSet<string> SkippedDirectories = new(StringComparer.Ordinal) { ".lake", "lake-packages", "build", "node_modules", ".git" };

    private readonly string _root = Path.GetFullPath(projectRoot).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    private readonly LeanOptions _options = options ?? new LeanOptions();

    /// <summary>Builds the whole index in memory (tests, small projects).</summary>
    public Index Build()
    {
        var index = new Index();
        Run(m => index.Metadata = m, index.Documents.Add, index.ExternalSymbols.Add);
        return index;
    }

    /// <summary>Indexes the project, streaming metadata, documents and external symbols to the callbacks.</summary>
    public void Run(Action<Metadata> onMetadata, Action<Document> onDocument, Action<SymbolInformation> onExternal)
    {
        if (!Directory.Exists(_root))
        {
            throw new InvalidOperationException($"project root does not exist: {_root}");
        }

        var metadata = new Metadata
        {
            Version = ProtocolVersion.UnspecifiedProtocolVersion,
            ProjectRoot = new Uri(_root).AbsoluteUri,
            TextDocumentEncoding = TextEncoding.Utf8,
            ToolInfo = new ToolInfo { Name = ToolName, Version = ToolVersion },
        };
        metadata.ToolInfo.Arguments.AddRange(arguments ?? []);
        onMetadata(metadata);

        var ws = new Workspace();
        var files = LoadFiles(ws);

        // pass 0: commands, and the atoms of the project's notations (Lean adds them to the token table)
        var globalAtoms = new HashSet<string>(StringComparer.Ordinal);
        foreach (var f in files)
        {
            CollectAtoms(f, globalAtoms);
        }

        if (globalAtoms.Count > 0 || files.Any(static f => f.LocalAtoms.Count > 0))
        {
            foreach (var f in files)
            {
                var extra = new HashSet<string>(globalAtoms, StringComparer.Ordinal);
                extra.UnionWith(f.LocalAtoms);
                f.Tokens = Lexer.Lex(f.Text, extra);
                f.Commands = CommandSplitter.Split(f.Tokens);
            }
        }

        // the dependencies' declarations, from their .olean files
        if (_options.Oleans)
        {
            ws.Env = LoadEnvironment(files, ws);
        }

        // pass 1: declarations
        var done = 0;
        foreach (var f in files)
        {
            progress?.File(f.RelativePath, done++, files.Count);
            FileAnalyzer.Declare(ws, f);
        }

        // pass 2: references
        var externals = new Dictionary<string, SymbolInformation>(StringComparer.Ordinal);
        SymbolInformation External(string symbol)
        {
            if (!externals.TryGetValue(symbol, out var info))
            {
                info = new SymbolInformation { Symbol = symbol };
                externals[symbol] = info;
            }

            return info;
        }

        foreach (var f in files)
        {
            onDocument(FileAnalyzer.Resolve(ws, f, External));
        }

        foreach (var info in externals.Values.OrderBy(static e => e.Symbol, StringComparer.Ordinal))
        {
            onExternal(info);
        }
    }

    private static void CollectAtoms(LeanFile f, HashSet<string> global)
    {
        f.Tokens = Lexer.Lex(f.Text);
        f.Commands = CommandSplitter.Split(f.Tokens);
        foreach (var cmd in f.Commands)
        {
            if (cmd.Keyword is not ("notation" or "notation3" or "infix" or "infixl" or "infixr" or "prefix" or "postfix" or "macro" or "syntax" or "elab"))
            {
                continue;
            }

            foreach (var atom in FileAnalyzer.NotationAtoms(f.Tokens, cmd, out _))
            {
                var text = FileAnalyzer.Unquote(atom.Text).Trim();

                // atoms that are already tokens (brackets, built-in operators) change nothing
                if (Lexer.Brackets.ContainsKey(text) || Lexer.Brackets.ContainsValue(text) || text is "," or ":" or ":=" or "|" or "." or "=>")
                {
                    continue;
                }

                (cmd.Local || cmd.Scoped ? f.LocalAtoms : global).Add(text);
            }
        }
    }

    private List<LeanFile> LoadFiles(Workspace ws)
    {
        var paths = ProjectFiles.EnumerateFiles(_root, "*.lean", dir =>
        {
            var name = Path.GetFileName(dir);
            var rel = Path.GetRelativePath(_root, dir).Replace('\\', '/');
            return name.StartsWith('.') || SkippedDirectories.Contains(name) || IsExcluded(name, rel);
        }).ToList();
        paths.Sort(StringComparer.Ordinal);

        var packages = new Dictionary<string, LeanPackage>(StringComparer.Ordinal);
        var files = new List<LeanFile>();
        foreach (var path in paths)
        {
            var rel = Path.GetRelativePath(_root, path).Replace('\\', '/');
            if (IsExcluded(Path.GetFileName(path), rel))
            {
                continue;
            }

            string text;
            try
            {
                text = File.ReadAllText(path, Encoding.UTF8);
            }
            catch (IOException)
            {
                continue;
            }

            var package = PackageOf(Path.GetDirectoryName(path)!, packages);
            var file = new LeanFile
            {
                AbsolutePath = path,
                RelativePath = rel,
                Text = text,
                Package = package,
                Module = ModuleName(path, package),
            };
            files.Add(file);
            ws.Modules.TryAdd(file.Module, file);
        }

        return files;
    }

    private bool IsExcluded(string name, string rel)
    {
        foreach (var ex in _options.Exclude)
        {
            var e = ex.Replace('\\', '/').Trim('/');
            if (name.Equals(e, StringComparison.Ordinal) || rel.Equals(e, StringComparison.Ordinal) || rel.StartsWith(e + "/", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The Lake package of the nearest directory (up to the project root) holding a lakefile.</summary>
    private LeanPackage PackageOf(string dir, Dictionary<string, LeanPackage> cache)
    {
        if (cache.TryGetValue(dir, out var cached))
        {
            return cached;
        }

        LeanPackage package;
        var config = LakeConfig.Load(dir);
        var parent = Path.GetDirectoryName(dir);
        if (config is null && !string.Equals(dir, _root, StringComparison.Ordinal) && parent is not null && dir.StartsWith(_root, StringComparison.Ordinal))
        {
            package = PackageOf(parent, cache);
        }
        else
        {
            var isRoot = string.Equals(dir, _root, StringComparison.Ordinal);
            package = new LeanPackage
            {
                Root = dir,
                Manager = isRoot && _options.PackageManager is { } m ? m : config is null ? "" : "lake",
                Name = (isRoot ? _options.PackageName : null) ?? config?.Name ?? Path.GetFileName(dir),
                Version = (isRoot ? _options.PackageVersion : null) ?? config?.Version ?? "",
                AutoImplicit = _options.AutoImplicit ?? config?.AutoImplicit ?? true,
            };
            package.SourceDirs.AddRange(config?.SourceDirs ?? [dir]);
        }

        cache[dir] = package;
        return package;
    }

    /// <summary>The module name of a file: its path below the deepest source directory that holds it, dots for slashes.</summary>
    private static string ModuleName(string path, LeanPackage package)
    {
        var best = package.Root;
        foreach (var d in package.SourceDirs)
        {
            if (path.StartsWith(d + Path.DirectorySeparatorChar, StringComparison.Ordinal) && d.Length > best.Length)
            {
                best = d;
            }
        }

        var rel = Path.GetRelativePath(best, path);
        rel = rel[..^".lean".Length];
        return Workspace.JoinName(rel.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
    }
}
