using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>
/// Finds the assemblies a project compiles against, without MSBuild, NuGet restore or a running SDK: framework reference
/// assemblies from a targeting pack on disk (else the ones bundled with the indexer), FSharp.Core, and NuGet packages
/// from the global packages folder (<c>~/.nuget/packages</c>, read only) when they are there.
/// </summary>
internal sealed class ReferenceResolver(Action<string> warn)
{
    private readonly Dictionary<string, IReadOnlyList<string>> _frameworkCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _bundled = new(StringComparer.OrdinalIgnoreCase);
    private string? _bundledDirectory;

    /// <summary>
    /// The framework package assets should be chosen for: the project's, unless its reference assemblies were not
    /// found and the bundled .NET 11 ones stand in (a netstandard build of FSharp.Core would then not bind to them).
    /// </summary>
    public string EffectiveFramework(string tfm)
    {
        Framework(tfm, aspNetCore: false);
        return _bundled.Contains(tfm) ? "net11.0" : tfm;
    }

    /// <summary>The NuGet global packages folder (<c>NUGET_PACKAGES</c>, else <c>~/.nuget/packages</c>), if it exists.</summary>
    public static string? NuGetRoot
    {
        get
        {
            var root = Environment.GetEnvironmentVariable("NUGET_PACKAGES") is { Length: > 0 } env
                ? env
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
            return Directory.Exists(root) ? root : null;
        }
    }

    /// <summary>Directories that may hold a .NET installation (with <c>packs/</c>).</summary>
    private static IEnumerable<string> DotNetRoots()
    {
        if (Environment.GetEnvironmentVariable("DOTNET_ROOT") is { Length: > 0 } root) yield return root;

        // The running runtime: <root>/shared/Microsoft.NETCore.App/<version>/
        var runtime = System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory();
        if (new DirectoryInfo(runtime.TrimEnd(Path.DirectorySeparatorChar)).Parent?.Parent?.Parent is { } installation) yield return installation.FullName;

        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            if (File.Exists(Path.Combine(dir, "dotnet")) || File.Exists(Path.Combine(dir, "dotnet.exe"))) yield return dir;
        }

        yield return "/usr/share/dotnet";
        yield return "/usr/lib/dotnet";
        yield return "/opt/dotnet";
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".dotnet");
        if (OperatingSystem.IsWindows()) yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet");
    }

    /// <summary>The reference assemblies of a target framework (plus ASP.NET Core's when asked for).</summary>
    public IReadOnlyList<string> Framework(string tfm, bool aspNetCore)
    {
        var key = tfm + (aspNetCore ? "+aspnet" : "");
        if (_frameworkCache.TryGetValue(key, out var cached)) return cached;

        var result = new List<string>();
        var modern = Frameworks.ModernVersion(tfm);
        var directory = modern is not null
            ? FindPack("Microsoft.NETCore.App.Ref", modern)
            : Frameworks.StandardVersion(tfm) is { } standard ? FindStandard(standard)
            : Frameworks.FrameworkVersion(tfm) is { } framework ? FindNetFramework(framework)
            : null;

        if (directory is null)
        {
            warn($"no reference assemblies for '{(tfm.Length > 0 ? tfm : "(no target framework)")}' found on disk; using the bundled .NET 11 reference assemblies");
            directory = BundledDirectory();
            _bundled.Add(tfm);
        }

        result.AddRange(Dlls(directory));
        if (aspNetCore && modern is not null && FindPack("Microsoft.AspNetCore.App.Ref", modern) is { } asp)
        {
            var names = result.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            result.AddRange(Dlls(asp).Where(d => !names.Contains(Path.GetFileName(d))));
        }

        _frameworkCache[key] = result;
        return result;
    }

    private static IEnumerable<string> Dlls(string directory) =>
        Directory.EnumerateFiles(directory, "*.dll").Order(StringComparer.Ordinal);

    /// <summary><c>packs/&lt;pack&gt;/&lt;version&gt;/ref/net&lt;major.minor&gt;</c> of the newest pack version with the framework's major version.</summary>
    private static string? FindPack(string pack, Version framework)
    {
        var tfmFolder = framework.Major >= 5 ? $"net{framework.Major}.{framework.Minor}" : $"netcoreapp{framework.Major}.{framework.Minor}";
        var candidates = DotNetRoots().Select(r => Path.Combine(r, "packs", pack))
            .Concat(NuGetRoot is { } nuget ? [Path.Combine(nuget, pack.ToLowerInvariant())] : [])
            .Where(Directory.Exists)
            .SelectMany(Directory.EnumerateDirectories)
            .Select(versionDir => (Version: ParseVersion(Path.GetFileName(versionDir)), Ref: Path.Combine(versionDir, "ref", tfmFolder)))
            .Where(c => c.Version is not null && c.Version.Major == framework.Major && Directory.Exists(c.Ref))
            .OrderByDescending(c => c.Version);
        return candidates.Select(c => c.Ref).FirstOrDefault();
    }

    private static string? FindStandard(Version standard)
    {
        if (standard >= new Version(2, 1))
        {
            foreach (var root in DotNetRoots())
            {
                var dir = Path.Combine(root, "packs", "NETStandard.Library.Ref", "2.1.0", "ref", "netstandard2.1");
                if (Directory.Exists(dir)) return dir;
            }
        }

        if (NuGetRoot is { } nuget && Directory.Exists(Path.Combine(nuget, "netstandard.library")))
        {
            return Directory.EnumerateDirectories(Path.Combine(nuget, "netstandard.library"))
                .Select(d => Path.Combine(d, "build", "netstandard2.0", "ref"))
                .Where(Directory.Exists)
                .OrderDescending(StringComparer.Ordinal)
                .FirstOrDefault();
        }

        return null;
    }

    private static string? FindNetFramework(Version framework)
    {
        var id = $"microsoft.netframework.referenceassemblies.net{framework.Major}{framework.Minor}{(framework.Build > 0 ? framework.Build.ToString(System.Globalization.CultureInfo.InvariantCulture) : "")}";
        if (NuGetRoot is not { } nuget || !Directory.Exists(Path.Combine(nuget, id))) return null;
        var folder = $"v{framework.Major}.{framework.Minor}{(framework.Build > 0 ? "." + framework.Build.ToString(System.Globalization.CultureInfo.InvariantCulture) : "")}";
        return Directory.EnumerateDirectories(Path.Combine(nuget, id))
            .Select(d => Path.Combine(d, "build", ".NETFramework", folder))
            .Where(Directory.Exists)
            .OrderDescending(StringComparer.Ordinal)
            .FirstOrDefault();
    }

    /// <summary>
    /// The .NET 11 reference assemblies embedded in the indexer (Basic.Reference.Assemblies), written once to a cache
    /// directory because the F# compiler reads references from files. Their versions match what the .NET indexer
    /// compiles against without an SDK, so BCL symbols agree between the two.
    /// </summary>
    private string BundledDirectory()
    {
        if (_bundledDirectory is not null) return _bundledDirectory;

        var assembly = typeof(Basic.Reference.Assemblies.Net110).Assembly;
        var stamp = assembly.ManifestModule.ModuleVersionId.ToString("N")[..12];
        var directory = Path.Combine(Path.GetTempPath(), "scipsharp-fsharp", "net110-" + stamp);
        if (!File.Exists(Path.Combine(directory, ".complete")))
        {
            Directory.CreateDirectory(directory);
            foreach (var name in assembly.GetManifestResourceNames().Where(n => n.StartsWith("net110.", StringComparison.Ordinal)))
            {
                var target = Path.Combine(directory, name["net110.".Length..] + ".dll");
                var temporary = target + "." + Environment.ProcessId + ".tmp";
                using (var input = assembly.GetManifestResourceStream(name)!)
                using (var output = File.Create(temporary))
                {
                    input.CopyTo(output);
                }

                File.Move(temporary, target, overwrite: true);
            }

            File.WriteAllText(Path.Combine(directory, ".complete"), "");
        }

        return _bundledDirectory = directory;
    }

    /// <summary>The FSharp.Core this indexer runs with: the fallback when a project's own is not in the NuGet cache.</summary>
    public static string? BundledFSharpCore
    {
        get
        {
            var location = typeof(Microsoft.FSharp.Core.Unit).Assembly.Location;
            if (location.Length > 0 && File.Exists(location)) return location;
            var besideApp = Path.Combine(AppContext.BaseDirectory, "FSharp.Core.dll");
            return File.Exists(besideApp) ? besideApp : null;
        }
    }

    internal static Version? ParseVersion(string text)
    {
        var core = text.Split('-', '+')[0];
        return Version.TryParse(core.Contains('.', StringComparison.Ordinal) ? core : core + ".0", out var v) ? v : null;
    }

    // ── NuGet packages ─────────────────────────────────────────────────────

    /// <summary>
    /// The compile-time assemblies of a project's packages (with their dependencies): from <c>obj/project.assets.json</c>
    /// when the project was restored, else by walking the packages' nuspec dependencies in the NuGet cache. Packages
    /// that are not in the cache are reported in <paramref name="missing"/>.
    /// </summary>
    public IReadOnlyList<string> Packages(string projectDirectory, string tfm, IEnumerable<PackageRef> packages, List<string> missing)
    {
        if (FromAssetsFile(Path.Combine(projectDirectory, "obj", "project.assets.json"), tfm) is { } fromAssets) return fromAssets;

        var result = new List<string>();
        if (NuGetRoot is not { } root)
        {
            missing.AddRange(packages.Select(p => p.Id));
            return result;
        }

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<PackageRef>(packages);
        while (queue.Count > 0)
        {
            var package = queue.Dequeue();
            if (!visited.Add(package.Id) || visited.Count > 2000) continue;

            var directory = PackageDirectory(root, package);
            if (directory is null)
            {
                missing.Add(package.Id + (package.Version is null ? "" : " " + package.Version));
                continue;
            }

            result.AddRange(CompileAssemblies(directory, tfm));
            foreach (var dependency in Dependencies(directory, package.Id, tfm)) queue.Enqueue(dependency);
        }

        return result;
    }

    /// <summary>A package's folder in the cache: the version asked for, else the lowest above it, else the highest present.</summary>
    internal static string? PackageDirectory(string root, PackageRef package)
    {
        var idDirectory = Path.Combine(root, package.Id.ToLowerInvariant());
        if (!Directory.Exists(idDirectory)) return null;

        var wanted = package.Version?.Trim('[', ']', '(', ')', ' ').Split(',')[0].Trim();
        if (wanted is { Length: > 0 } && Directory.Exists(Path.Combine(idDirectory, wanted.ToLowerInvariant()))) return Path.Combine(idDirectory, wanted.ToLowerInvariant());

        var versions = Directory.EnumerateDirectories(idDirectory)
            .Select(d => (Dir: d, Version: ParseVersion(Path.GetFileName(d))))
            .Where(v => v.Version is not null)
            .OrderBy(v => v.Version)
            .ToList();
        var minimum = wanted is { Length: > 0 } ? ParseVersion(wanted) : null;
        return (minimum is null ? null : versions.FirstOrDefault(v => v.Version >= minimum).Dir) ?? versions.LastOrDefault().Dir;
    }

    /// <summary>The <c>ref/</c> (else <c>lib/</c>) assemblies of the folder best suited to the framework.</summary>
    internal static IEnumerable<string> CompileAssemblies(string packageDirectory, string tfm)
    {
        foreach (var kind in new[] { "ref", "lib" })
        {
            var baseDir = Path.Combine(packageDirectory, kind);
            if (!Directory.Exists(baseDir)) continue;

            var best = Directory.EnumerateDirectories(baseDir)
                .Select(d => (Dir: d, Score: Frameworks.Compatibility(tfm, Path.GetFileName(d))))
                .Where(c => c.Score >= 0)
                .OrderByDescending(c => c.Score)
                .FirstOrDefault();
            if (best.Dir is not null) return Directory.EnumerateFiles(best.Dir, "*.dll").Order(StringComparer.Ordinal).ToList();
        }

        return [];
    }

    private List<PackageRef> Dependencies(string packageDirectory, string id, string tfm)
    {
        var nuspec = Directory.EnumerateFiles(packageDirectory, "*.nuspec").FirstOrDefault();
        if (nuspec is null) return [];

        try
        {
            var dependencies = XDocument.Load(nuspec).Descendants().FirstOrDefault(e => e.Name.LocalName == "dependencies");
            if (dependencies is null) return [];

            var groups = dependencies.Elements().Where(e => e.Name.LocalName == "group").ToList();
            IEnumerable<XElement> chosen = groups.Count == 0
                ? dependencies.Elements()
                : groups.Select(g => (Group: g, Score: Frameworks.Compatibility(tfm, (string?)g.Attribute("targetFramework") ?? "")))
                        .Where(g => g.Score >= 0).OrderByDescending(g => g.Score).Select(g => g.Group.Elements()).FirstOrDefault() ?? [];
            return chosen.Where(e => e.Name.LocalName == "dependency" && (string?)e.Attribute("id") is { Length: > 0 })
                         .Select(e => new PackageRef((string)e.Attribute("id")!, (string?)e.Attribute("version")))
                         .ToList();
        }
        catch (XmlException e)
        {
            warn($"could not read the nuspec of {id}: {e.Message}");
            return [];
        }
    }

    /// <summary>The compile assets of a restored project, or null when there is no usable assets file.</summary>
    internal IReadOnlyList<string>? FromAssetsFile(string assetsFile, string tfm)
    {
        if (!File.Exists(assetsFile)) return null;

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(assetsFile));
            var rootElement = document.RootElement;
            if (!rootElement.TryGetProperty("targets", out var targets)) return null;

            var folders = rootElement.TryGetProperty("packageFolders", out var pf)
                ? pf.EnumerateObject().Select(p => p.Name).Where(Directory.Exists).ToList()
                : [];
            if (NuGetRoot is { } nuget) folders.Add(nuget);

            // Keys are ".NETCoreApp,Version=v8.0" (or "net8.0" in newer files), optionally with "/<rid>".
            var modern = Frameworks.ModernVersion(tfm);
            JsonElement? target = null;
            foreach (var t in targets.EnumerateObject())
            {
                var name = t.Name.Split('/')[0];
                if (string.Equals(name, tfm, StringComparison.OrdinalIgnoreCase)
                    || (modern is not null && name.EndsWith($"Version=v{modern.Major}.{modern.Minor}", StringComparison.OrdinalIgnoreCase)))
                {
                    target = t.Value;
                    break;
                }
            }

            if (target is null) return null;

            var result = new List<string>();
            foreach (var library in target.Value.EnumerateObject())
            {
                if (!library.Value.TryGetProperty("type", out var type) || type.GetString() != "package") continue;
                if (!library.Value.TryGetProperty("compile", out var compile)) continue;

                var parts = library.Name.Split('/');
                if (parts.Length != 2) continue;

                foreach (var asset in compile.EnumerateObject())
                {
                    if (!asset.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) continue;

                    var file = folders.Select(f => Path.Combine(f, parts[0].ToLowerInvariant(), parts[1].ToLowerInvariant(), asset.Name)).FirstOrDefault(File.Exists);
                    if (file is not null) result.Add(Path.GetFullPath(file));
                }
            }

            return result;
        }
        catch (JsonException e)
        {
            warn($"ignoring '{assetsFile}': {e.Message}");
            return null;
        }
    }
}
