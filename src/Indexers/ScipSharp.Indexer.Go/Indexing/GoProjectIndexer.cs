namespace ScipSharp.Indexer.Go.Indexing;

using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

/// <summary>Options of a Go indexing run (scip-go's <c>config.IndexOpts</c> plus native toolchain settings).</summary>
internal sealed class GoIndexOptions
{
    public required string ModuleRoot { get; init; }

    public string ModuleVersion { get; init; } = "";

    public string ModulePath { get; init; } = "";

    public string GoStdlibVersion { get; init; } = "";

    public string? GoRoot { get; init; }

    public string? GoModCache { get; init; }

    public bool SkipImplementations { get; init; }

    public bool SkipTests { get; init; }

    public bool UniformModule { get; init; }

    public List<string> PackagePatterns { get; init; } = [];

    public List<string> Arguments { get; init; } = [];

    public BuildContext? Build { get; init; }

    public Action<string>? Warn { get; init; }
}

/// <summary>Indexes a Go module (port of <c>index.Index</c>).</summary>
internal sealed class GoProjectIndexer(GoIndexOptions options)
{
    public const string ToolVersion = "0.2.10";

    public Loader? Loader { get; private set; }

    public Index Build()
    {
        var index = new Index();
        var external = Run(index.Documents.Add, m => index.Metadata = m);
        index.ExternalSymbols.AddRange(external);
        return index;
    }

    /// <summary>Runs the indexer, streaming documents; returns the external symbols.</summary>
    public List<SymbolInformation> Run(Action<Document> writeDocument, Action<Metadata> writeMetadata)
    {
        var moduleRoot = Path.GetFullPath(options.ModuleRoot).TrimEnd(Path.DirectorySeparatorChar);
        var metadata = new Metadata
        {
            Version = ProtocolVersion.UnspecifiedProtocolVersion,
            ToolInfo = new ToolInfo { Name = "scip-go", Version = ToolVersion },
            ProjectRoot = "file://" + (moduleRoot.StartsWith('/') ? moduleRoot : "/" + moduleRoot.Replace('\\', '/')),
            TextDocumentEncoding = TextEncoding.Utf8,
        };
        metadata.ToolInfo.Arguments.AddRange(options.Arguments);
        writeMetadata(metadata);

        var goRoot = Loader.FindGoRoot(options.GoRoot);
        var build = options.Build ?? new BuildContext { ReleaseMinor = Loader.GoRootReleaseMinor(goRoot) ?? 24 };
        var loader = new Loader(new LoadOptions
        {
            ModuleRoot = moduleRoot,
            ModuleVersion = options.ModuleVersion.Length > 0 ? options.ModuleVersion : ".",
            ModulePath = options.ModulePath,
            GoStdlibVersion = options.GoStdlibVersion,
            GoRoot = goRoot,
            GoModCache = options.GoModCache,
            SkipTests = options.SkipTests,
            UniformModule = options.UniformModule,
            Build = build,
            Warn = options.Warn,
        });
        Loader = loader;
        loader.LoadProject();

        var projectPackages = loader.ProjectPackages.Where(p => MatchesPatterns(moduleRoot, p.Dir)).ToList();
        var composer = new Composer(loader);
        var global = new GlobalSymbols(composer);
        foreach (var pkg in loader.AllPackages)
        {
            global.SetPkgSymbol(pkg, loader.FileSet);
        }

        var pathToDocument = new Dictionary<string, DocumentBuilder>(StringComparer.Ordinal);
        var sorted = projectPackages.OrderBy(p => p.ImportPath, StringComparer.Ordinal).ToList();
        foreach (var pkg in sorted)
        {
            var pkgSymbols = new PackageSymbols(pkg, loader.FileSet);
            SyntaxVisitors.VisitPackageSyntax(moduleRoot, pkg, pathToDocument, pkgSymbols, global);
            if (pkg.Files.Count == 0)
            {
                continue;
            }

            var pkgSymbol = global.GetPkgSymbol(pkg.ImportPath)!;
            var symInfo = new SymbolInformation
            {
                Symbol = pkgSymbol,
                Kind = SymbolInformation.Types.Kind.Package,
                DisplayName = pkg.Name,
                SignatureDocumentation = new ScipSharp.Signature { Language = "go", Text = "package " + pkg.Name },
            };
            symInfo.Documentation.AddRange(FindPackageDocs(pkg));
            var firstFile = pkg.Files[0];
            pathToDocument[firstFile.Source.Name].SetSymbolInformation(firstFile.Name.Pos, symInfo);
            foreach (var f in pkg.Files)
            {
                var doc = pathToDocument[f.Source.Name];
                var (line, col) = f.Source.LineColumn(f.Name.Pos);
                var occ = new Occurrence { Symbol = pkgSymbol, SymbolRoles = (int)SymbolRole.Definition };
                occ.SetSourceRange(new Range(line, col, line, col + System.Text.Encoding.UTF8.GetByteCount(f.Name.Name)));
                doc.PackageOccurrence = occ;
            }
        }

        var externalSymbols = new List<SymbolInformation>();
        if (!options.SkipImplementations)
        {
            externalSymbols = new Implementations(global).AddImplementationRelationships(sorted, loader.AllPackages);
        }

        foreach (var pkg in sorted)
        {
            var pkgSymbols = global.GetPackage(pkg.ImportPath)!;
            foreach (var file in pkg.Files)
            {
                if (!pathToDocument.TryGetValue(file.Source.Name, out var doc))
                {
                    continue;
                }

                var visitor = new FileVisitor(doc, pkg, file, pkgSymbols, global, loader);
                visitor.Run();
                writeDocument(visitor.ToScipDocument());
            }
        }

        return externalSymbols;
    }

    private bool MatchesPatterns(string root, string dir)
    {
        if (options.PackagePatterns.Count == 0)
        {
            return true;
        }

        var rel = Path.GetRelativePath(root, dir).Replace('\\', '/');
        rel = rel == "." ? "" : rel;
        foreach (var pattern in options.PackagePatterns)
        {
            var p = pattern.Replace('\\', '/');
            if (p.StartsWith("./", StringComparison.Ordinal))
            {
                p = p[2..];
            }
            else if (p == ".")
            {
                p = "";
            }

            if (p == "..." || p.Length == 0 && pattern.EndsWith("...", StringComparison.Ordinal))
            {
                return true;
            }

            if (p.EndsWith("/...", StringComparison.Ordinal))
            {
                var prefix = p[..^4];
                if (rel == prefix || rel.StartsWith(prefix + "/", StringComparison.Ordinal))
                {
                    return true;
                }
            }
            else if (rel == p.TrimEnd('/'))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Port of <c>findPackageDocs</c>.</summary>
    private static List<string> FindPackageDocs(GoPackage pkg)
    {
        var withDocs = pkg.Files.Where(f => f.Doc is not null).ToList();
        var ordered = withDocs.Select((f, i) => (f, i)).OrderBy(x => FileRelevance(pkg.Name, x.f.Source.Name)).ThenBy(x => x.i).Select(x => x.f);
        return ordered.Select(f => CommentGroup.TextOf(f.Doc)).ToList();
    }

    private static int FileRelevance(string pkgName, string filename)
    {
        var b = Path.GetFileName(filename);
        if (b == "doc.go")
        {
            return 0;
        }

        if (Path.GetFileNameWithoutExtension(b) == pkgName)
        {
            return 1;
        }

        return !filename.EndsWith("_test.go", StringComparison.Ordinal) ? 2 : 3;
    }

    internal static SymbolDescriptor Namespace(string path) => GoSymbols.D(path, Suffix.Namespace);
}
