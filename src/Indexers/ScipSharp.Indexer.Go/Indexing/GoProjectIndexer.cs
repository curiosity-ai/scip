namespace ScipSharp.Indexer.Go.Indexing;

using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexing;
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

    /// <summary>
    /// Emits SymbolInformation for every referenced symbol that no document defines (packages and declarations of
    /// dependencies and the standard library), so the index is self-contained and lint-clean. scip-go itself only emits
    /// external symbols for remote types implementing local interfaces; the snapshot harness turns this off.
    /// </summary>
    public bool EmitExternalSymbols { get; init; } = true;

    /// <summary>
    /// Sets <c>Occurrence.occurrence_roles</c> (calls, instantiations) and the access bits only where data is read or written
    /// (<see cref="OccurrenceRoleScan"/>). Off, every reference is <c>ReadAccess</c> and has no occurrence role, as scip-go emits.
    /// </summary>
    public bool OccurrenceRoles { get; init; } = true;

    public Action<string>? Warn { get; init; }

    /// <summary>Told which file is being read; <see cref="IndexingProgress.None"/> when null.</summary>
    public IIndexingProgress? Progress { get; init; }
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
            Progress = options.Progress,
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
        var implementations = new Implementations(global);
        if (!options.SkipImplementations)
        {
            externalSymbols = implementations.AddImplementationRelationships(sorted, loader.AllPackages);
        }

        var defined = new HashSet<string>(StringComparer.Ordinal);
        var referenced = new Dictionary<string, object>(StringComparer.Ordinal);
        var relationshipTargets = new HashSet<string>(StringComparer.Ordinal);

        foreach (var pkg in sorted)
        {
            var pkgSymbols = global.GetPackage(pkg.ImportPath)!;
            foreach (var file in pkg.Files)
            {
                if (!pathToDocument.TryGetValue(file.Source.Name, out var doc))
                {
                    continue;
                }

                var visitor = new FileVisitor(doc, pkg, file, pkgSymbols, global, loader, options.OccurrenceRoles);
                visitor.Run();
                var document = visitor.ToScipDocument();
                if (options.EmitExternalSymbols)
                {
                    foreach (var si in document.Symbols)
                    {
                        defined.Add(si.Symbol);
                        foreach (var r in si.Relationships)
                        {
                            relationshipTargets.Add(r.Symbol);
                        }
                    }

                    foreach (var (sym, obj) in visitor.ReferencedObjects)
                    {
                        referenced.TryAdd(sym, obj);
                    }
                }

                writeDocument(document);
            }
        }

        if (options.EmitExternalSymbols)
        {
            externalSymbols = CompleteExternalSymbols(externalSymbols, defined, referenced, relationshipTargets, implementations.RemoteObjects);
        }

        return externalSymbols;
    }

    private static List<SymbolInformation> CompleteExternalSymbols(
        List<SymbolInformation> upstream,
        HashSet<string> defined,
        Dictionary<string, object> referenced,
        HashSet<string> relationshipTargets,
        Dictionary<string, Types.GoObject> remoteObjects)
    {
        var result = new Dictionary<string, SymbolInformation>(StringComparer.Ordinal);
        foreach (var s in upstream)
        {
            result[s.Symbol] = s;
            foreach (var r in s.Relationships)
            {
                relationshipTargets.Add(r.Symbol);
            }
        }

        void Add(string symbol, object? obj)
        {
            if (defined.Contains(symbol) || symbol.StartsWith("local ", StringComparison.Ordinal))
            {
                return;
            }

            if (!result.TryGetValue(symbol, out var si))
            {
                si = new SymbolInformation { Symbol = symbol };
                result[symbol] = si;
            }

            if (si.DisplayName.Length > 0)
            {
                return;
            }

            switch (obj)
            {
                case GoPackage p:
                    si.Kind = SymbolInformation.Types.Kind.Package;
                    si.DisplayName = p.Name;
                    si.SignatureDocumentation = new ScipSharp.Signature { Language = "go", Text = "package " + p.Name };
                    break;
                case Types.GoObject o:
                    si.Kind = GoSymbols.KindForObject(o);
                    si.DisplayName = o.Name;
                    var sig = DocumentBuilder.TypeStringForObject(o);
                    if (sig.Length > 0)
                    {
                        si.SignatureDocumentation = new ScipSharp.Signature { Language = "go", Text = sig };
                    }

                    break;
            }
        }

        foreach (var (symbol, obj) in referenced)
        {
            Add(symbol, obj);
        }

        foreach (var symbol in relationshipTargets)
        {
            Add(symbol, remoteObjects.GetValueOrDefault(symbol));
        }

        foreach (var s in upstream)
        {
            Add(s.Symbol, remoteObjects.GetValueOrDefault(s.Symbol));
        }

        // A relationship from an external symbol must point to an external symbol (scip lint); scip-go relates remote
        // types to the local interfaces they implement, which documents define, so those are dropped here.
        foreach (var si in result.Values)
        {
            var keep = si.Relationships.Where(r => !defined.Contains(r.Symbol)).ToList();
            if (keep.Count != si.Relationships.Count)
            {
                si.Relationships.Clear();
                si.Relationships.AddRange(keep);
            }
        }

        return [.. result.Values.OrderBy(s => s.Symbol, StringComparer.Ordinal)];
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
