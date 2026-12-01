using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Extensions.FileSystemGlobbing;

namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>A <c>PackageReference</c>: id and the version it asks for (from the item, or central package management).</summary>
internal sealed record PackageRef(string Id, string? Version);

/// <summary>
/// One <c>.fsproj</c> as far as it can be read without MSBuild: properties (with <c>Directory.Build.props</c> and
/// <c>Directory.Packages.props</c> above it), and the items F# compilation needs, in document order.
/// </summary>
/// <remarks>
/// The F# SDK has no default compile glob: the <c>Compile</c> items, in order, are the compilation order (which matters
/// in F#: a file only sees the files above it). <c>CompileBefore</c> items go first and <c>CompileAfter</c> items last,
/// as the F# targets do. Conditions are evaluated with <see cref="ConditionEvaluator"/>; property functions expand to
/// nothing; other imports than the two props files are not followed.
/// </remarks>
internal sealed partial class FsProjectFile
{
    internal static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private readonly Dictionary<string, string> _properties = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(string Directory, string Include, string Kind)> _compiles = [];
    private readonly List<string> _compileRemoves = [];
    private readonly Dictionary<string, string> _packageVersions = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(string Id, string? Version)> _packages = [];

    private FsProjectFile(string path)
    {
        Path = path;
        Directory = System.IO.Path.GetDirectoryName(path)!;
        _properties["MSBuildProjectDirectory"] = Directory;
        _properties["MSBuildProjectName"] = System.IO.Path.GetFileNameWithoutExtension(path);
        _properties["MSBuildProjectFile"] = System.IO.Path.GetFileName(path);
        _properties["MSBuildProjectFullPath"] = path;
        _properties["MSBuildProjectExtension"] = System.IO.Path.GetExtension(path);
        _properties["Configuration"] = "Debug";
        _properties["Platform"] = "AnyCPU";
    }

    public string Path { get; }

    public string Directory { get; }

    public string? Sdk { get; private set; }

    public List<string> ProjectReferences { get; } = [];

    /// <summary><c>Reference</c> items with a <c>HintPath</c> (or a path as Include) that exists.</summary>
    public List<string> AssemblyReferences { get; } = [];

    public List<string> FrameworkReferences { get; } = [];

    public string? Property(string name) => _properties.TryGetValue(name, out var value) && value.Length > 0 ? value : null;

    public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);

    public string AssemblyName => Property("AssemblyName") ?? Name;

    public static FsProjectFile Read(string path, Action<string>? warn = null)
    {
        var model = new FsProjectFile(path);
        var project = XDocument.Load(path).Root ?? throw new XmlException("The project file has no root element.");
        model.Sdk = (string?)project.Attribute("Sdk")
                    ?? project.Elements().Where(e => e.Name.LocalName == "Sdk").Select(e => (string?)e.Attribute("Name")).FirstOrDefault()
                    ?? project.Elements().Where(e => e.Name.LocalName == "Import").Select(e => (string?)e.Attribute("Sdk")).FirstOrDefault(s => s is not null);

        if (FindAbove(model.Directory, "Directory.Build.props") is { } props) model.EvaluateFile(props, warn);

        model.Evaluate(project, model.Directory);

        if (string.Equals(model.Property("ManagePackageVersionsCentrally"), "true", StringComparison.OrdinalIgnoreCase)
            && FindAbove(model.Directory, "Directory.Packages.props") is { } central)
        {
            model.EvaluateFile(central, warn);
        }

        return model;
    }

    private void EvaluateFile(string file, Action<string>? warn)
    {
        try
        {
            Evaluate(XDocument.Load(file).Root!, System.IO.Path.GetDirectoryName(file)!);
        }
        catch (XmlException e)
        {
            warn?.Invoke($"ignoring '{file}': {e.Message}");
        }
    }

    private static string? FindAbove(string directory, string file)
    {
        for (var dir = new DirectoryInfo(directory); dir is not null; dir = dir.Parent)
        {
            var candidate = System.IO.Path.Combine(dir.FullName, file);
            if (File.Exists(candidate)) return candidate;
        }

        return null;
    }

    private void Evaluate(XElement root, string thisFileDirectory)
    {
        _properties["MSBuildThisFileDirectory"] = thisFileDirectory + System.IO.Path.DirectorySeparatorChar;
        foreach (var element in root.Elements())
        {
            if (!Holds(element)) continue;

            switch (element.Name.LocalName)
            {
                case "PropertyGroup":
                    foreach (var property in element.Elements().Where(Holds))
                    {
                        _properties[property.Name.LocalName] = Expand(property.Value.Trim());
                    }

                    break;
                case "ItemGroup":
                    foreach (var item in element.Elements().Where(Holds)) ReadItem(item, thisFileDirectory);
                    break;
                case "Choose":
                    // <Choose><When Condition>...</When><Otherwise>...</Otherwise></Choose>: the first When that holds.
                    var branch = element.Elements().FirstOrDefault(e => e.Name.LocalName == "When" && Holds(e))
                                 ?? element.Elements().FirstOrDefault(e => e.Name.LocalName == "Otherwise");
                    if (branch is not null) Evaluate(branch, thisFileDirectory);
                    break;
            }
        }
    }

    private static string? Metadata(XElement item, string name) =>
        (string?)item.Attribute(name) ?? item.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value.Trim();

    private void ReadItem(XElement item, string thisFileDirectory)
    {
        var include = Expand((string?)item.Attribute("Include") ?? "");
        var update = Expand((string?)item.Attribute("Update") ?? "");
        var remove = Expand((string?)item.Attribute("Remove") ?? "");
        switch (item.Name.LocalName)
        {
            case "Compile" or "CompileBefore" or "CompileAfter":
                if (include.Length > 0) _compiles.Add((thisFileDirectory, include, item.Name.LocalName));
                if (remove.Length > 0) _compileRemoves.Add(remove);
                break;
            case "ProjectReference":
                foreach (var path in Split(include)) ProjectReferences.Add(FullPath(thisFileDirectory, path));
                break;
            case "PackageReference":
                foreach (var id in Split(include.Length > 0 ? include : update))
                {
                    var version = Metadata(item, "VersionOverride") ?? Metadata(item, "Version");
                    if (include.Length > 0) _packages.Add((id, version is null ? null : Expand(version)));
                    else if (version is not null)
                    {
                        // <PackageReference Update="X" Version="..."/> sets the version of an implicit reference.
                        _packageVersions[id] = Expand(version);
                    }
                }

                break;
            case "PackageVersion":
                if (include.Length > 0 && Metadata(item, "Version") is { } v) _packageVersions[include] = Expand(v);
                break;
            case "Reference":
                if (Metadata(item, "HintPath") is { } hint)
                {
                    var full = FullPath(thisFileDirectory, Expand(hint));
                    if (File.Exists(full)) AssemblyReferences.Add(full);
                }
                else if (include.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && File.Exists(FullPath(thisFileDirectory, include)))
                {
                    AssemblyReferences.Add(FullPath(thisFileDirectory, include));
                }

                break;
            case "FrameworkReference":
                if (include.Length > 0) FrameworkReferences.Add(include);
                break;
        }
    }

    private bool Holds(XElement element) =>
        element.Attribute("Condition") is not { } condition
        || ConditionEvaluator.Evaluate(Expand(condition.Value), p => File.Exists(FullPath(Directory, p)) || System.IO.Directory.Exists(FullPath(Directory, p)));

    private string Expand(string value) =>
        PropertyFunctionRegex().Replace(PropertyRegex().Replace(value, m => _properties.TryGetValue(m.Groups[1].Value, out var v) ? v : ""), "");

    [GeneratedRegex(@"\$\(([A-Za-z_][\w.]*)\)")]
    private static partial Regex PropertyRegex();

    [GeneratedRegex(@"\$\(\[[^)]*\)")]
    private static partial Regex PropertyFunctionRegex();

    internal static IEnumerable<string> Split(string items) =>
        items.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    internal static string FullPath(string directory, string path) =>
        System.IO.Path.GetFullPath(System.IO.Path.Combine(directory, path.Replace('\\', System.IO.Path.DirectorySeparatorChar)));

    /// <summary>The package references with their versions resolved through central package management.</summary>
    public IReadOnlyList<PackageRef> Packages =>
        _packages.Select(p => new PackageRef(p.Id, p.Version ?? _packageVersions.GetValueOrDefault(p.Id))).DistinctBy(p => p.Id, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>The version an implicit package reference was given with <c>Update</c> (e.g. FSharp.Core).</summary>
    public string? PackageVersion(string id) => _packageVersions.GetValueOrDefault(id);

    /// <summary>The target framework to compile for; of several, the newest .NET (Core) one.</summary>
    public string TargetFramework
    {
        get
        {
            if (Property("TargetFramework") is { } single) return single;
            if (Property("TargetFrameworks") is { } many)
            {
                var all = Split(many).ToList();
                return all.Where(f => Frameworks.ModernVersion(f) is not null).OrderByDescending(Frameworks.ModernVersion).FirstOrDefault()
                       ?? all.FirstOrDefault() ?? "";
            }

            return Property("TargetFrameworkVersion") is { } version ? "net" + version.TrimStart('v', 'V').Replace(".", "", StringComparison.Ordinal) : "";
        }
    }

    public bool UsesAspNetCore =>
        Sdk is { } sdk && sdk.StartsWith("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase)
        || FrameworkReferences.Contains("Microsoft.AspNetCore.App", StringComparer.OrdinalIgnoreCase);

    /// <summary>The source files in compilation order (signature files keep their place before their implementation).</summary>
    public IReadOnlyList<string> SourceFiles()
    {
        var removed = new HashSet<string>(_compileRemoves.SelectMany(Split).SelectMany(r => ExpandItem(Directory, r)), PathComparer);
        IEnumerable<string> Of(string kind) =>
            _compiles.Where(c => c.Kind == kind).SelectMany(c => Split(c.Include).SelectMany(i => ExpandItem(c.Directory, i)));

        return Of("CompileBefore").Concat(Of("Compile")).Concat(Of("CompileAfter"))
            .Where(f => !removed.Contains(f) && IsFSharpSource(f))
            .Distinct(PathComparer)
            .ToList();
    }

    internal static bool IsFSharpSource(string path) =>
        System.IO.Path.GetExtension(path).ToLowerInvariant() is ".fs" or ".fsi" or ".fsx" or ".fsscript" or ".ml" or ".mli";

    /// <summary>One item spec: a path, or a glob (sorted, as MSBuild returns them).</summary>
    private static IEnumerable<string> ExpandItem(string directory, string item)
    {
        var normalized = item.Replace('\\', '/');
        if (normalized.IndexOfAny(['*', '?']) < 0)
        {
            var path = FullPath(directory, normalized);
            return File.Exists(path) ? [path] : [];
        }

        var segments = normalized.Split('/');
        var fixedCount = Array.FindIndex(segments, s => s.IndexOfAny(['*', '?']) >= 0);
        var root = FullPath(directory, string.Join('/', segments.Take(fixedCount)));
        if (!System.IO.Directory.Exists(root)) return [];

        var matcher = new Matcher(PathComparer == StringComparer.Ordinal ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
        matcher.AddInclude(string.Join('/', segments.Skip(fixedCount)));
        return matcher.GetResultsInFullPath(root).Order(PathComparer);
    }

    /// <summary>Conditional compilation symbols: DEBUG/TRACE, the target framework's, then DefineConstants.</summary>
    public IReadOnlyList<string> Defines()
    {
        var defines = new List<string> { "DEBUG", "TRACE" };
        defines.AddRange(Frameworks.Symbols(TargetFramework));
        defines.AddRange((Property("DefineConstants") ?? "").Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        return defines.Where(d => d.Length > 0 && !d.Contains('=', StringComparison.Ordinal)).Distinct(StringComparer.Ordinal).ToList();
    }

    /// <summary>The version of the assembly this project builds (AssemblyVersion, else Version, as four parts).</summary>
    public string AssemblyVersion
    {
        get
        {
            var raw = Property("AssemblyVersion") ?? Property("Version") ?? Property("VersionPrefix") ?? "1.0.0";
            var core = raw.Split('-', '+')[0];
            return System.Version.TryParse(core, out var v)
                ? new Version(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0)).ToString()
                : "1.0.0.0";
        }
    }
}
