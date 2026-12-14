using System.Text.Json;
using ScipSharp.Indexer.Lean.Semantics;
using ScipSharp.Lean.Kernel.Olean;

namespace ScipSharp.Indexer.Lean;

/// <summary>Finding and loading the dependencies' <c>.olean</c> files.</summary>
public sealed partial class LeanProjectIndexer
{
    /// <summary>The import closure of the project's imports that are not project modules, from the search roots.</summary>
    private LeanEnvironment LoadEnvironment(List<LeanFile> files, Workspace ws)
    {
        var imports = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var f in files)
        {
            foreach (var cmd in f.Commands)
            {
                if (cmd.Keyword != "import")
                {
                    continue;
                }

                for (var i = cmd.KeywordIndex + 1; i < cmd.End; i++)
                {
                    var t = f.Tokens[i];
                    if (t.IsIdent && t.Name != "all" && !ws.Modules.ContainsKey(t.Name))
                    {
                        imports.Add(t.Name);
                    }
                }
            }
        }

        // a file without imports imports Init (unless it is a `prelude`)
        imports.Add("Init");

        var roots = SearchRoots();
        if (roots.Count == 0)
        {
            return LeanEnvironment.Empty;
        }

        var env = LeanEnvironment.Load(roots, imports, ws.Modules.Keys.ToHashSet(StringComparer.Ordinal), progress);
        progress?.Message($"lean: {env.ModuleCount} dependency module(s), {env.ConstantCount} declarations read from .olean files");
        return env;
    }

    /// <summary>
    /// The <c>.olean</c> search roots, in order, with the package each belongs to: <c>--olean-path</c> directories, the
    /// project's own <c>.lake/build/lib/lean</c>, each <c>.lake/packages/*/.lake/build/lib/lean</c> (also the older
    /// <c>lake-packages/</c> and <c>build/lib</c> layouts), the path dependencies of <c>lake-manifest.json</c>, and the toolchain named by <c>lean-toolchain</c> if elan has it.
    /// </summary>
    internal IReadOnlyList<(string Root, LeanPackage? Package)> SearchRoots()
    {
        var roots = new List<(string, LeanPackage?)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        void Add(string dir, LeanPackage? package)
        {
            var full = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (Directory.Exists(full) && seen.Add(full))
            {
                roots.Add((full, package));
            }
        }

        foreach (var p in _options.OleanPaths)
        {
            var dir = Path.IsPathRooted(p) ? p : Path.Combine(_root, p);
            Add(dir, PackageOfOleanRoot(dir));
        }

        foreach (var build in BuildDirs(_root))
        {
            Add(build, PackageOfLakeDir(_root));
        }

        foreach (var packages in new[] { Path.Combine(_root, ".lake", "packages"), Path.Combine(_root, "lake-packages") })
        {
            if (!Directory.Exists(packages))
            {
                continue;
            }

            foreach (var pkg in Directory.GetDirectories(packages).Order(StringComparer.Ordinal))
            {
                foreach (var build in BuildDirs(pkg))
                {
                    Add(build, PackageOfLakeDir(pkg));
                }
            }
        }

        foreach (var dir in ManifestPathPackages(_root))
        {
            foreach (var build in BuildDirs(dir))
            {
                Add(build, PackageOfLakeDir(dir));
            }
        }

        if (_options.Toolchain && ToolchainLib(_root) is { } lib)
        {
            Add(lib, ToolchainPackage(lib));
        }

        return roots;
    }

    /// <summary>The directories of the path dependencies in <c>lake-manifest.json</c> (git dependencies live in <c>.lake/packages</c>).</summary>
    internal static List<string> ManifestPathPackages(string root)
    {
        var dirs = new List<string>();
        var manifest = Path.Combine(root, "lake-manifest.json");
        if (!File.Exists(manifest))
        {
            return dirs;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(manifest));
            if (!json.RootElement.TryGetProperty("packages", out var packages) || packages.ValueKind != JsonValueKind.Array)
            {
                return dirs;
            }

            foreach (var p in packages.EnumerateArray())
            {
                if (p.ValueKind == JsonValueKind.Object
                    && p.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String && type.GetString() == "path"
                    && p.TryGetProperty("dir", out var dir) && dir.ValueKind == JsonValueKind.String && dir.GetString() is { Length: > 0 } d)
                {
                    dirs.Add(Path.GetFullPath(Path.Combine(root, d)));
                }
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }

        return dirs;
    }

    private static IEnumerable<string> BuildDirs(string packageDir)
    {
        yield return Path.Combine(packageDir, ".lake", "build", "lib", "lean");
        yield return Path.Combine(packageDir, ".lake", "build", "lib");
        yield return Path.Combine(packageDir, "build", "lib", "lean");
        yield return Path.Combine(packageDir, "build", "lib");
    }

    /// <summary>
    /// A dependency's package coordinates, the way the indexer names that package when it indexes it: the lakefile's
    /// <c>name</c> (else the directory name) and <c>version</c> (else <c>.</c>), manager <c>lake</c>.
    /// </summary>
    private LeanPackage PackageOfLakeDir(string dir)
    {
        if (string.Equals(Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar), _root, StringComparison.Ordinal))
        {
            // the project's own build: modules that are not sources of the project (generated, or deleted since)
            var cache = new Dictionary<string, LeanPackage>(StringComparer.Ordinal);
            return PackageOf(_root, cache);
        }

        var config = LakeConfig.Load(dir);
        return new LeanPackage
        {
            Root = dir,
            Manager = config is null ? "" : "lake",
            Name = config?.Name ?? Path.GetFileName(dir),
            Version = config?.Version ?? "",
        };
    }

    /// <summary>The package of an explicit search root: a Lake package's build directory, a toolchain library, or none.</summary>
    private LeanPackage? PackageOfOleanRoot(string dir)
    {
        if (File.Exists(Path.Combine(dir, "Init", "Prelude.olean")))
        {
            return ToolchainPackage(dir);
        }

        for (var d = Path.GetFullPath(dir); d is not null; d = Path.GetDirectoryName(d))
        {
            if (LakeConfig.Load(d) is not null)
            {
                return PackageOfLakeDir(d);
            }
        }

        return null;
    }

    /// <summary>Lean's own libraries (Init, Std, Lean, Lake): package <c>lean4</c> at the toolchain's Lean version.</summary>
    private static LeanPackage ToolchainPackage(string lib)
    {
        var version = "";
        try
        {
            using var prelude = new OleanModule(Path.Combine(lib, "Init", "Prelude.olean"), includePrivate: false);
            version = prelude.LeanVersion;
        }
        catch (Exception e) when (e is OleanFormatException or IOException or UnauthorizedAccessException)
        {
        }

        return new LeanPackage { Root = lib, Manager = "", Name = "lean4", Version = version };
    }

    /// <summary>
    /// The <c>lib/lean</c> directory of the toolchain the project's <c>lean-toolchain</c> names, when elan has installed it
    /// (<c>$ELAN_HOME/toolchains</c>, default <c>~/.elan/toolchains</c>). <c>leanprover/lean4:v4.36.0</c> is installed as
    /// <c>leanprover--lean4---v4.36.0</c>.
    /// </summary>
    internal static string? ToolchainLib(string root)
    {
        string? spec = null;
        for (var d = root; d is not null && spec is null; d = Path.GetDirectoryName(d))
        {
            var file = Path.Combine(d, "lean-toolchain");
            if (File.Exists(file))
            {
                try
                {
                    spec = File.ReadAllText(file).Trim();
                }
                catch (IOException)
                {
                    return null;
                }
            }
        }

        if (string.IsNullOrEmpty(spec))
        {
            return null;
        }

        var elan = System.Environment.GetEnvironmentVariable("ELAN_HOME");
        if (string.IsNullOrEmpty(elan))
        {
            elan = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), ".elan");
        }

        var dirName = spec.Replace(":", "---", StringComparison.Ordinal).Replace("/", "--", StringComparison.Ordinal);
        var lib = Path.Combine(elan, "toolchains", dirName, "lib", "lean");
        return File.Exists(Path.Combine(lib, "Init", "Prelude.olean")) ? lib : null;
    }
}
