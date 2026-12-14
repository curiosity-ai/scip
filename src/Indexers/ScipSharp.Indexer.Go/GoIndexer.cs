using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Go;

/// <summary>
/// Native C# port of <c>scip-go</c>: indexes a Go module without the go command. Lexing, parsing, module/package
/// loading and type checking are implemented in C#; standard library and dependency sources are read from GOROOT and
/// the module cache when present on disk. See README.md in this project.
/// </summary>
public sealed class GoIndexer : IIndexer
{
    private const string Usage = """
        usage: scip index go [options] [package patterns...]

        scip-go is a SCIP indexer for Go (native C# port; no Go toolchain is run).

        Options:
          -h --help                    display this help and exit
             --module-root=<dir>       directory containing the go.mod file (default: the project root)
             --module-path=<path>      overrides the module path inferred from go.mod
             --module-version=<v>      version of the indexed module (default: git tag/commit of HEAD, else ".")
             --go-version=<go1.X>      version of the Go standard library to link to (default: go directive of go.mod)
             --goroot=<dir>            Go installation whose src/ provides the standard library (default: $GOROOT, /usr/local/go)
             --gomodcache=<dir>        module cache with dependency sources (default: $GOMODCACHE, $GOPATH/pkg/mod, ~/go/pkg/mod)
             --goos=<os>               target operating system for build constraints (default: linux)
             --goarch=<arch>           target architecture for build constraints (default: amd64)
             --tags=<a,b>              extra build tags
             --cgo                     treat cgo as enabled (files importing "C" are type-checked best-effort)
             --skip-implementations    do not emit implementation relationships
             --skip-tests              do not index _test.go files
             --upstream-compat         emit exactly what scip-go emits: no SymbolInformation for referenced dependency
                                       symbols, remote types keep relationships to local interfaces (not lint-clean),
                                       every reference is ReadAccess and no occurrence role is set
             --repository-remote=<r>   accepted for compatibility with upstream; ignored
          -q --quiet                   do not print warnings
          -V --verbose                 print warnings about unresolved imports
        """;

    public string Name => "go";

    public string Languages => "Go";

    public string UpstreamProject => "scip-go";

    public async Task<int> IndexAsync(IndexerOptions options, CancellationToken cancellationToken)
    {
        string? moduleRoot = null;
        string? moduleVersion = null;
        var modulePath = "";
        var goVersion = "";
        string? goRoot = null;
        string? goModCache = null;
        var goos = "linux";
        var goarch = "amd64";
        var tags = new HashSet<string>(StringComparer.Ordinal);
        var cgo = false;
        var skipImpls = false;
        var skipTests = false;
        var upstreamCompat = false;
        var quiet = false;
        var verbose = false;
        var patterns = new List<string>();
        for (var i = 0; i < options.Arguments.Count; i++)
        {
            var arg = options.Arguments[i];
            string Value(string name)
            {
                if (arg.Length > name.Length && arg[name.Length] == '=')
                {
                    return arg[(name.Length + 1)..];
                }

                return i + 1 < options.Arguments.Count ? options.Arguments[++i] : "";
            }

            bool Is(string name) => arg == name || arg.StartsWith(name + "=", StringComparison.Ordinal);

            if (arg is "-h" or "--help")
            {
                await Console.Out.WriteLineAsync(Usage);
                return 0;
            }

            if (Is("--module-root"))
            {
                moduleRoot = Value("--module-root");
            }
            else if (Is("--module-version"))
            {
                moduleVersion = Value("--module-version");
            }
            else if (Is("--module-path") || Is("--module-name"))
            {
                modulePath = Value(arg.StartsWith("--module-path", StringComparison.Ordinal) ? "--module-path" : "--module-name");
            }
            else if (Is("--go-version"))
            {
                goVersion = Value("--go-version");
            }
            else if (Is("--goroot"))
            {
                goRoot = Value("--goroot");
            }
            else if (Is("--gomodcache"))
            {
                goModCache = Value("--gomodcache");
            }
            else if (Is("--goos"))
            {
                goos = Value("--goos");
            }
            else if (Is("--goarch"))
            {
                goarch = Value("--goarch");
            }
            else if (Is("--tags"))
            {
                foreach (var t in Value("--tags").Split(',', ' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    tags.Add(t);
                }
            }
            else if (Is("--repository-remote"))
            {
                _ = Value("--repository-remote");
            }
            else if (arg == "--cgo")
            {
                cgo = true;
            }
            else if (arg == "--skip-implementations")
            {
                skipImpls = true;
            }
            else if (arg == "--skip-tests")
            {
                skipTests = true;
            }
            else if (arg == "--upstream-compat")
            {
                upstreamCompat = true;
            }
            else if (arg is "-q" or "--quiet")
            {
                quiet = true;
            }
            else if (arg is "-V" or "--verbose" or "-VV")
            {
                verbose = true;
            }
            else if (!arg.StartsWith('-'))
            {
                patterns.Add(arg);
            }
            else
            {
                await Console.Error.WriteLineAsync($"error: unknown flag {arg}\n\n{Usage}");
                return 1;
            }
        }

        var root = Path.GetFullPath(moduleRoot is null ? options.ProjectRoot : Path.Combine(options.ProjectRoot, moduleRoot));
        if (!Directory.Exists(root))
        {
            options.Progress.Message($"error: module root {root} does not exist");
            return 1;
        }

        var goRootDir = Loader.FindGoRoot(goRoot);
        var build = new BuildContext
        {
            GOOS = goos,
            GOARCH = goarch,
            CgoEnabled = cgo,
            ExtraTags = tags,
            ReleaseMinor = Loader.GoRootReleaseMinor(goRootDir) ?? 24,
        };
        var indexer = new GoProjectIndexer(new GoIndexOptions
        {
            ModuleRoot = root,
            ModuleVersion = moduleVersion ?? GitVersion.Infer(root) ?? ".",
            ModulePath = modulePath,
            GoStdlibVersion = goVersion,
            GoRoot = goRoot,
            GoModCache = goModCache,
            SkipImplementations = skipImpls,
            SkipTests = skipTests,
            EmitExternalSymbols = !upstreamCompat,
            OccurrenceRoles = !upstreamCompat,
            PackagePatterns = patterns,
            Arguments = [.. options.Arguments],
            Build = build,
            Warn = quiet || !verbose ? null : msg => options.Progress.Message("warning: " + msg),
            Progress = options.Progress,
        });

        try
        {
            await using var stream = File.Create(options.OutputPath);
            using var writer = new IndexWriter(stream, leaveOpen: true);
            var external = indexer.Run(
                doc =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    writer.WriteDocument(doc);
                },
                writer.WriteMetadata);
            foreach (var s in external)
            {
                writer.WriteExternalSymbol(s);
            }

            if (indexer.Loader is { GoRoot: null } && !quiet)
            {
                options.Progress.Message("warning: no Go installation found (--goroot); standard library references are best-effort");
            }

            return 0;
        }
        catch (IOException e)
        {
            options.Progress.Message("error: " + e.Message);
            return 1;
        }
    }
}

/// <summary>Infers the module version from the git repository without running git (port of <c>InferModuleVersion</c>).</summary>
internal static class GitVersion
{
    public static string? Infer(string dir)
    {
        try
        {
            for (var d = dir; d is not null; d = Path.GetDirectoryName(d))
            {
                var git = Path.Combine(d, ".git");
                if (File.Exists(git))
                {
                    var line = File.ReadAllText(git).Trim();
                    if (line.StartsWith("gitdir:", StringComparison.Ordinal))
                    {
                        git = Path.GetFullPath(Path.Combine(d, line[7..].Trim()));
                    }
                }

                if (!Directory.Exists(git))
                {
                    continue;
                }

                var head = File.ReadAllText(Path.Combine(git, "HEAD")).Trim();
                var commonDir = File.Exists(Path.Combine(git, "commondir"))
                    ? Path.GetFullPath(Path.Combine(git, File.ReadAllText(Path.Combine(git, "commondir")).Trim()))
                    : git;
                var commit = head;
                if (head.StartsWith("ref:", StringComparison.Ordinal))
                {
                    var r = head[4..].Trim();
                    commit = ReadRef(git, r) ?? ReadRef(commonDir, r) ?? "";
                }

                if (commit.Length < 12)
                {
                    return null;
                }

                return TagFor(commonDir, commit) ?? commit[..12];
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }

        return null;
    }

    private static string? ReadRef(string gitDir, string refName)
    {
        var f = Path.Combine(gitDir, refName.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(f))
        {
            return File.ReadAllText(f).Trim();
        }

        var packed = Path.Combine(gitDir, "packed-refs");
        if (File.Exists(packed))
        {
            foreach (var line in File.ReadLines(packed))
            {
                var parts = line.Split(' ');
                if (parts.Length == 2 && parts[1] == refName)
                {
                    return parts[0];
                }
            }
        }

        return null;
    }

    private static string? TagFor(string gitDir, string commit)
    {
        var tags = new List<string>();
        var tagDir = Path.Combine(gitDir, "refs", "tags");
        if (Directory.Exists(tagDir))
        {
            foreach (var f in ProjectFiles.EnumerateFiles(tagDir))
            {
                if (File.ReadAllText(f).Trim() == commit)
                {
                    tags.Add(Path.GetRelativePath(tagDir, f).Replace('\\', '/'));
                }
            }
        }

        var packed = Path.Combine(gitDir, "packed-refs");
        if (File.Exists(packed))
        {
            string? last = null;
            foreach (var line in File.ReadLines(packed))
            {
                if (line.StartsWith('^'))
                {
                    if (line[1..].Trim() == commit && last is not null)
                    {
                        tags.Add(last);
                    }

                    continue;
                }

                var parts = line.Split(' ');
                last = parts.Length == 2 && parts[1].StartsWith("refs/tags/", StringComparison.Ordinal) ? parts[1]["refs/tags/".Length..] : null;
                if (last is not null && parts[0] == commit)
                {
                    tags.Add(last);
                }
            }
        }

        if (tags.Count == 0)
        {
            return null;
        }

        tags.Sort(StringComparer.Ordinal);
        return tags.FirstOrDefault(t => t.StartsWith('v') && t.Length > 1 && char.IsAsciiDigit(t[1])) ?? tags[0];
    }
}
