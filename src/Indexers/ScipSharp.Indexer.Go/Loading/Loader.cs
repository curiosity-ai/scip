namespace ScipSharp.Indexer.Go.Loading;

using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

/// <summary>Options for loading a Go module (mirrors scip-go's <c>config.IndexOpts</c> plus the toolchain locations).</summary>
internal sealed class LoadOptions
{
    /// <summary>Directory whose packages are indexed (scip-go's <c>--module-root</c>).</summary>
    public required string ModuleRoot { get; init; }

    public string ModuleVersion { get; set; } = ".";

    /// <summary>Overrides the module path from go.mod (<c>--module-path</c>).</summary>
    public string ModulePath { get; init; } = "";

    /// <summary>Version attributed to standard library symbols, e.g. <c>go1.22</c>.</summary>
    public string GoStdlibVersion { get; set; } = "";

    public string? GoRoot { get; init; }

    public string? GoModCache { get; init; }

    public bool SkipTests { get; init; }

    /// <summary>Emulates scip-go under a GOPACKAGESDRIVER: every package gets the module (ModulePath, ModuleVersion).</summary>
    public bool UniformModule { get; init; }

    public BuildContext Build { get; init; } = new();

    public Action<string>? Warn { get; init; }
}

/// <summary>Module information used for symbols (after scip-go's <c>normalizePackage</c>).</summary>
internal sealed record ModuleInfo(string Path, string Version);

/// <summary>A loaded Go package: syntax, types and (for project packages) the recorded type information.</summary>
internal sealed class GoPackage
{
    public required string ImportPath { get; init; }

    public required string Dir { get; init; }

    public List<GoFile> Files { get; init; } = [];

    public required Package Types { get; init; }

    public Checker? Checker { get; set; }

    public Info? Info { get; set; }

    public required ModuleInfo Module { get; set; }

    public bool IsProject { get; init; }

    public bool IsStdlib { get; init; }

    public string Name => Types.Name;
}

/// <summary>
/// Loads the packages of a module without the go command (replacing <c>go/packages</c>): discovers packages under the
/// module root, resolves imports against the standard library in GOROOT, the main module, local replacements,
/// <c>vendor/</c> and the module cache, and type-checks them with <see cref="Checker"/>.
/// </summary>
internal sealed class Loader : IImporter
{
    public const string StdlibModule = "github.com/golang/go/src";

    private readonly LoadOptions _opts;
    private readonly FileSet _fset = new();
    private readonly Dictionary<string, GoPackage> _byPath = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Package> _fake = new(StringComparer.Ordinal);
    private readonly List<GoPackage> _project = [];
    private readonly string? _goRoot;
    private readonly string? _modCache;
    private GoMod _mainMod = new();
    private string _mainModDir = "";
    private string _mainModPath = ".";
    private readonly List<(string Path, string Dir, ModuleInfo Info)> _localModules = [];
    private readonly Dictionary<string, ModuleVersion> _vendorModules = new(StringComparer.Ordinal);
    private bool _vendor;
    private bool _isStdlibModule;

    public Loader(LoadOptions opts)
    {
        _opts = opts;
        _goRoot = FindGoRoot(opts.GoRoot);
        _modCache = FindModCache(opts.GoModCache);
        opts.Build.Experiments ??= BuildContext.DefaultExperiments(_goRoot, opts.Build.GOARCH);
    }

    public FileSet FileSet => _fset;

    public IReadOnlyList<GoPackage> ProjectPackages => _project;

    public IEnumerable<GoPackage> AllPackages => _byPath.Values.Concat(_project.Where(p => !_byPath.ContainsValue(p)));

    public string? GoRoot => _goRoot;

    public string MainModulePath => _mainModPath;

    public int ParseErrors { get; private set; }

    public static string? FindGoRoot(string? explicitRoot)
    {
        foreach (var candidate in new[] { explicitRoot, Environment.GetEnvironmentVariable("GOROOT"), "/usr/local/go", "/usr/lib/go", "C:\\Program Files\\Go" })
        {
            if (!string.IsNullOrEmpty(candidate) && Directory.Exists(Path.Combine(candidate, "src", "fmt")))
            {
                return Path.GetFullPath(candidate);
            }
        }

        return null;
    }

    public static string? FindModCache(string? explicitCache)
    {
        if (!string.IsNullOrEmpty(explicitCache))
        {
            return explicitCache;
        }

        if (Environment.GetEnvironmentVariable("GOMODCACHE") is { Length: > 0 } env)
        {
            return env;
        }

        var gopath = Environment.GetEnvironmentVariable("GOPATH");
        if (string.IsNullOrEmpty(gopath))
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (string.IsNullOrEmpty(home))
            {
                return null;
            }

            gopath = Path.Combine(home, "go");
        }

        return Path.Combine(gopath.Split(Path.PathSeparator)[0], "pkg", "mod");
    }

    /// <summary>Reads the Go release minor version from GOROOT/VERSION (e.g. 24 for go1.24.7).</summary>
    public static int? GoRootReleaseMinor(string? goRoot)
    {
        if (goRoot is null)
        {
            return null;
        }

        var f = Path.Combine(goRoot, "VERSION");
        if (!File.Exists(f))
        {
            return null;
        }

        var first = File.ReadLines(f).FirstOrDefault() ?? "";
        if (first.StartsWith("go1.", StringComparison.Ordinal))
        {
            var rest = first[4..];
            var end = 0;
            while (end < rest.Length && char.IsAsciiDigit(rest[end]))
            {
                end++;
            }

            if (int.TryParse(rest[..end], out var minor))
            {
                return minor;
            }
        }

        return null;
    }

    // ---- module setup ----

    /// <summary>Finds and parses the main module's go.mod (searching parent directories like the go command).</summary>
    public void InitModule()
    {
        var root = Path.GetFullPath(_opts.ModuleRoot);
        for (var dir = root; dir is not null; dir = Path.GetDirectoryName(dir))
        {
            var gomod = Path.Combine(dir, "go.mod");
            if (File.Exists(gomod))
            {
                _mainMod = GoMod.Parse(File.ReadAllText(gomod));
                _mainModDir = dir;
                _mainModPath = _mainMod.Module.Length > 0 ? _mainMod.Module : ".";
                break;
            }
        }

        if (_mainModDir.Length == 0)
        {
            _mainModDir = root;
            _mainModPath = _opts.ModulePath.Length > 0 ? _opts.ModulePath : ".";
            _opts.Warn?.Invoke("No go.mod file found in current directory.");
        }

        _isStdlibModule = _mainModPath == "std";
        if (_opts.GoStdlibVersion.Length == 0 && _mainMod.GoVersion.Length > 0)
        {
            _opts.GoStdlibVersion = "go" + _mainMod.GoVersion;
        }

        foreach (var r in _mainMod.Replace)
        {
            if (r.IsLocal)
            {
                var dir = Path.GetFullPath(Path.Combine(_mainModDir, r.New.Path));
                var modPath = r.Old.Path;
                var gomod = Path.Combine(dir, "go.mod");
                var infoPath = r.New.Path;
                if (File.Exists(gomod))
                {
                    var m = GoMod.Parse(File.ReadAllText(gomod));
                    if (m.Module.Length > 0)
                    {
                        infoPath = m.Module;
                    }
                }

                _localModules.Add((modPath, dir, new ModuleInfo(infoPath, _opts.ModuleVersion)));
            }
        }

        // go.work: workspace modules are local modules too.
        for (var dir = _mainModDir; dir is not null; dir = Path.GetDirectoryName(dir))
        {
            var gowork = Path.Combine(dir, "go.work");
            if (!File.Exists(gowork))
            {
                continue;
            }

            var work = GoMod.Parse(File.ReadAllText(gowork));
            foreach (var use in work.Use)
            {
                var udir = Path.GetFullPath(Path.Combine(dir, use));
                var gomod = Path.Combine(udir, "go.mod");
                if (!File.Exists(gomod) || udir == _mainModDir)
                {
                    continue;
                }

                var m = GoMod.Parse(File.ReadAllText(gomod));
                if (m.Module.Length > 0)
                {
                    _localModules.Add((m.Module, udir, new ModuleInfo(m.Module, _opts.ModuleVersion)));
                }
            }

            break;
        }

        var modulesTxt = Path.Combine(_mainModDir, "vendor", "modules.txt");
        if (File.Exists(modulesTxt))
        {
            _vendor = true;
            foreach (var line in File.ReadLines(modulesTxt))
            {
                if (line.StartsWith("# ", StringComparison.Ordinal))
                {
                    var parts = line[2..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2 && !parts[1].StartsWith('=') && !parts[1].StartsWith('('))
                    {
                        _vendorModules[parts[0]] = new ModuleVersion(parts[0], parts[1]);
                    }
                }
            }
        }
    }

    // ---- project packages ----

    /// <summary>Discovers, parses and type-checks the packages below the module root.</summary>
    public void LoadProject()
    {
        InitModule();
        var root = Path.GetFullPath(_opts.ModuleRoot);
        foreach (var dir in PackageDirs(root))
        {
            LoadProjectDir(dir);
        }

        // Collect all project packages first so that imports between them resolve to the same objects.
        foreach (var p in _project)
        {
            p.Checker!.CollectObjects();
        }

        foreach (var p in _project.OrderBy(p => p.ImportPath, StringComparer.Ordinal))
        {
            p.Checker!.CheckPackage(checkBodies: true);
        }
    }

    private static IEnumerable<string> PackageDirs(string root)
    {
        var stack = new Stack<string>();
        stack.Push(root);
        var result = new List<string>();
        while (stack.Count > 0)
        {
            var dir = stack.Pop();
            result.Add(dir);
            IEnumerable<string> subdirs;
            try
            {
                subdirs = Directory.EnumerateDirectories(dir).ToList();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (var sub in subdirs.OrderByDescending(s => s, StringComparer.Ordinal))
            {
                var name = Path.GetFileName(sub);
                if (name.StartsWith('.') || name.StartsWith('_') || name is "testdata" or "vendor")
                {
                    continue;
                }

                if (File.Exists(Path.Combine(sub, "go.mod")))
                {
                    continue;
                }

                if ((File.GetAttributes(sub) & FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }

                stack.Push(sub);
            }
        }

        result.Sort(StringComparer.Ordinal);
        return result;
    }

    private string ImportPathForDir(string dir)
    {
        var rel = Path.GetRelativePath(_mainModDir, dir).Replace('\\', '/');
        if (_isStdlibModule)
        {
            return rel == "." ? "std" : rel;
        }

        if (rel == ".")
        {
            return _mainModPath;
        }

        return _mainModPath == "." ? rel : _mainModPath + "/" + rel;
    }

    private ModuleInfo MainModuleInfo() => Normalize(_mainModPath, _opts.ModuleVersion, isStd: _isStdlibModule, nested: true);

    private ModuleInfo Normalize(string path, string version, bool isStd, bool nested)
    {
        if (_opts.UniformModule)
        {
            return new ModuleInfo(_opts.ModulePath.Length > 0 ? _opts.ModulePath : ".", _opts.ModuleVersion.Length > 0 ? _opts.ModuleVersion : ".");
        }

        if (isStd || _isStdlibModule)
        {
            return new ModuleInfo(StdlibModule, _opts.GoStdlibVersion);
        }

        if (path.Length == 0)
        {
            path = ".";
        }

        if (version.Length == 0)
        {
            version = nested || path == _opts.ModulePath || path == _mainModPath ? _opts.ModuleVersion : ".";
        }
        else if (GoMod.PseudoVersionRev(version) is { } rev)
        {
            version = rev;
        }
        else if (version.IndexOf('+', StringComparison.Ordinal) is var plus and >= 0)
        {
            version = version[..plus];
        }

        return new ModuleInfo(path, version);
    }

    private void LoadProjectDir(string dir)
    {
        var importPath = ImportPathForDir(dir);
        if (importPath == "unsafe")
        {
            // A pseudo-package of the compiler (go/packages loads it without syntax).
            return;
        }

        var (main, xtest) = ReadDir(dir, includeTests: !_opts.SkipTests);
        if (main.Count == 0 && xtest.Count == 0)
        {
            return;
        }

        var module = MainModuleInfo();
        IImporter xtestImporter = this;
        if (main.Count > 0)
        {
            var pkg = NewPackage(importPath, dir, main, module, isProject: true, isStd: _isStdlibModule);
            _project.Add(pkg);
            var nonTest = main.Where(f => !f.Source.Name.EndsWith("_test.go", StringComparison.Ordinal)).ToList();
            if (nonTest.Count > 0 && nonTest.Count != main.Count)
            {
                // Like go/packages: importers see the package without its _test.go files ("p"), while the indexed
                // variant and the external test package use the test variant ("p [p.test]"). Both share the syntax
                // trees, so positions agree, but their types are distinct.
                var plain = NewPackage(importPath, dir, nonTest, module, isProject: false, isStd: _isStdlibModule);
                _byPath[importPath] = plain;
                xtestImporter = new VariantImporter(this, importPath, pkg.Types);
            }
            else
            {
                _byPath[importPath] = pkg;
            }
        }

        if (xtest.Count > 0)
        {
            var path = importPath + "_test";
            var pkg = NewPackage(path, dir, xtest, module, isProject: true, isStd: _isStdlibModule, xtestImporter);
            _project.Add(pkg);
        }
    }

    private sealed class VariantImporter(IImporter inner, string path, Package variant) : IImporter
    {
        public Package Import(string importPath, string fromDir) => importPath == path ? variant : inner.Import(importPath, fromDir);
    }

    private GoPackage NewPackage(string importPath, string dir, List<GoFile> files, ModuleInfo module, bool isProject, bool isStd, IImporter? importer = null)
    {
        var name = files.Count > 0 ? files[0].Name.Name : "";
        var types = new Package(importPath, name);
        var info = isProject ? new Info() : null;
        var pkg = new GoPackage
        {
            ImportPath = importPath,
            Dir = dir,
            Files = files,
            Types = types,
            Module = module,
            IsProject = isProject,
            IsStdlib = isStd,
            Info = info,
        };
        pkg.Checker = new Checker(types, files, importer ?? this, info);
        return pkg;
    }

    /// <summary>Reads and parses the buildable Go files of a directory: (package files incl. in-package tests, external test files).</summary>
    private (List<GoFile> Main, List<GoFile> XTest) ReadDir(string dir, bool includeTests)
    {
        var main = new List<GoFile>();
        var xtest = new List<GoFile>();
        List<string> files;
        try
        {
            files = Directory.EnumerateFiles(dir, "*.go").ToList();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return (main, xtest);
        }

        files.Sort(StringComparer.Ordinal);
        string? pkgName = null;
        var tests = new List<GoFile>();
        foreach (var path in files)
        {
            var fname = Path.GetFileName(path);
            if (fname.StartsWith('.') || fname.StartsWith('_'))
            {
                continue;
            }

            var isTest = fname.EndsWith("_test.go", StringComparison.Ordinal);
            if (isTest && !includeTests)
            {
                continue;
            }

            if (!_opts.Build.GoodOSArchFile(fname))
            {
                continue;
            }

            byte[] content;
            try
            {
                content = File.ReadAllBytes(path);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            if (!_opts.Build.ShouldBuild(content))
            {
                continue;
            }

            var file = Parse(path, content);
            if (file is null || file.BadHeader)
            {
                continue;
            }

            if (!_opts.Build.CgoEnabled && file.Imports.Exists(i => i.Path.Value == "\"C\""))
            {
                continue;
            }

            if (isTest)
            {
                tests.Add(file);
                continue;
            }

            if (file.Name.Name == "documentation" && pkgName is not null)
            {
                continue;
            }

            pkgName ??= file.Name.Name;
            if (file.Name.Name != pkgName)
            {
                // Mixed package names: keep the first one (the go command reports an error).
                continue;
            }

            main.Add(file);
        }

        foreach (var t in tests)
        {
            var n = t.Name.Name;
            if (pkgName is null && !n.EndsWith("_test", StringComparison.Ordinal))
            {
                pkgName = n;
            }

            if (n == pkgName)
            {
                main.Add(t);
            }
            else if (n.EndsWith("_test", StringComparison.Ordinal))
            {
                xtest.Add(t);
            }
        }

        return (main, xtest);
    }

    private GoFile? Parse(string path, byte[] content)
    {
        var src = _fset.AddFile(path, content);
        var f = Parser.Parse(src);
        ParseErrors += f.ParseErrors;
        return f;
    }

    // ---- imports ----

    public Package Import(string path, string fromDir)
    {
        // Standard library packages vendor golang.org/x/... under GOROOT/src/vendor.
        if (_goRoot is not null && IsUnder(fromDir, Path.Combine(_goRoot, "src")) && !IsStdPath(path))
        {
            var vendored = "vendor/" + path;
            if (Directory.Exists(Path.Combine(_goRoot, "src", "vendor", path)))
            {
                return ImportResolved(vendored, Path.Combine(_goRoot, "src", "vendor", path), isStd: true, null);
            }
        }

        if (_byPath.TryGetValue(path, out var existing))
        {
            existing.Checker?.CollectObjects();
            return existing.Types;
        }

        if (path == "unsafe")
        {
            _byPath[path] = new GoPackage { ImportPath = path, Dir = "", Types = Universe.Unsafe, Module = Normalize("", "", true, false), IsStdlib = true };
            return Universe.Unsafe;
        }

        if (_fake.TryGetValue(path, out var fake))
        {
            return fake;
        }

        // Standard library.
        if (IsStdPath(path) && _goRoot is not null)
        {
            var dir = Path.Combine(_goRoot, "src", path);
            if (Directory.Exists(dir))
            {
                return ImportResolved(path, dir, isStd: true, null);
            }
        }

        // Main module (packages outside the indexed root, e.g. when indexing a subdirectory).
        if (_mainModPath != "." && (path == _mainModPath || path.StartsWith(_mainModPath + "/", StringComparison.Ordinal)))
        {
            var dir = Path.Combine(_mainModDir, path.Length == _mainModPath.Length ? "" : path[(_mainModPath.Length + 1)..]);
            if (Directory.Exists(dir))
            {
                return ImportResolved(path, dir, isStd: false, MainModuleInfo());
            }
        }

        // Local replacements and workspace modules.
        foreach (var (modPath, modDir, info) in _localModules.OrderByDescending(m => m.Path.Length))
        {
            if (path == modPath || path.StartsWith(modPath + "/", StringComparison.Ordinal))
            {
                var dir = Path.Combine(modDir, path.Length == modPath.Length ? "" : path[(modPath.Length + 1)..]);
                if (Directory.Exists(dir))
                {
                    return ImportResolved(path, dir, isStd: false, Normalize(info.Path, info.Version, false, nested: true));
                }
            }
        }

        // vendor/
        if (_vendor)
        {
            var dir = Path.Combine(_mainModDir, "vendor", path);
            if (Directory.Exists(dir))
            {
                var mod = _vendorModules.Keys.Where(m => path == m || path.StartsWith(m + "/", StringComparison.Ordinal)).MaxBy(m => m.Length);
                var info = mod is not null ? Normalize(mod, _vendorModules[mod].Version, false, false) : Normalize(path, "", false, false);
                return ImportResolved(path, dir, isStd: false, info);
            }
        }

        // Module cache.
        var req = FindRequirement(path);
        if (req is not null && _modCache is not null)
        {
            var (modPath, version) = req.Value;
            var replaced = _mainMod.Replace.FirstOrDefault(r => r.Old.Path == modPath && !r.IsLocal && (r.Old.Version.Length == 0 || r.Old.Version == version));
            var diskPath = replaced?.New.Path ?? modPath;
            var diskVersion = replaced?.New.Version ?? version;
            var modDir = Path.Combine(_modCache, GoMod.Escape(diskPath) + "@" + GoMod.Escape(diskVersion));
            var dir = Path.Combine(modDir, path.Length == modPath.Length ? "" : path[(modPath.Length + 1)..]);
            if (Directory.Exists(dir))
            {
                return ImportResolved(path, dir, isStd: false, Normalize(diskPath, diskVersion, false, false));
            }
        }

        // Unresolvable: a placeholder package whose members are invented on use.
        var name = DefaultPackageName(path);
        var p = new Package(path, name) { Fake = true };
        _fake[path] = p;
        var finfo = req is { } r2 ? Normalize(r2.Path, r2.Version, false, false) : IsStdPath(path) ? Normalize("", "", true, false) : Normalize(path, "", false, false);
        _byPath[path] = new GoPackage { ImportPath = path, Dir = "", Types = p, Module = finfo };
        _opts.Warn?.Invoke($"could not resolve import \"{path}\"; emitting best-effort symbols");
        return p;
    }

    private static bool IsUnder(string dir, string root)
    {
        var rel = Path.GetRelativePath(root, dir);
        return !rel.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(rel);
    }

    public static bool IsStdPath(string path)
    {
        var first = path.Split('/')[0];
        return !first.Contains('.', StringComparison.Ordinal);
    }

    private (string Path, string Version)? FindRequirement(string path)
    {
        ModuleVersion? best = null;
        foreach (var r in _mainMod.Require)
        {
            if ((path == r.Path || path.StartsWith(r.Path + "/", StringComparison.Ordinal)) && (best is null || r.Path.Length > best.Path.Length))
            {
                best = r;
            }
        }

        return best is null ? null : (best.Path, best.Version);
    }

    public static string DefaultPackageName(string path)
    {
        var parts = path.Split('/');
        var last = parts[^1];
        if (parts.Length > 1 && last.Length > 1 && last[0] == 'v' && last[1..].All(char.IsAsciiDigit))
        {
            last = parts[^2];
        }

        if (last.StartsWith("go-", StringComparison.Ordinal))
        {
            last = last[3..];
        }

        var dot = last.IndexOf('.', StringComparison.Ordinal);
        if (dot > 0)
        {
            last = last[..dot];
        }

        return last.Replace('-', '_');
    }

    private Package ImportResolved(string importPath, string dir, bool isStd, ModuleInfo? info)
    {
        if (_byPath.TryGetValue(importPath, out var existing))
        {
            return existing.Types;
        }

        var (files, _) = ReadDir(dir, includeTests: false);
        var module = info ?? Normalize("", "", isStd, false);
        var pkg = NewPackage(importPath, dir, files, module, isProject: false, isStd: isStd);
        if (files.Count == 0)
        {
            pkg.Types.Name = DefaultPackageName(importPath);
        }

        _byPath[importPath] = pkg;
        pkg.Checker!.CollectObjects();
        return pkg.Types;
    }

    public GoPackage? PackageOf(Package p)
    {
        if (_byPath.TryGetValue(p.Path, out var gp) && ReferenceEquals(gp.Types, p))
        {
            return gp;
        }

        return _project.FirstOrDefault(x => ReferenceEquals(x.Types, p));
    }
}
