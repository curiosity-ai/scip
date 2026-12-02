using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis.VisualBasic;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.DotNet;

/// <summary>
/// Loads solutions and projects into Roslyn without MSBuild, for a machine with no .NET SDK: it reads the project files
/// itself (properties, compile items, project references, implicit and explicit usings, Visual Basic imports, shared
/// <c>.projitems</c>) and compiles against reference assemblies bundled with the indexer (<see cref="ReferenceSets"/>).
/// </summary>
/// <remarks>
/// What MSBuild would add and this does not: NuGet packages (there is no restore, so their types stay unresolved and the
/// code that uses them is still indexed), conditions beyond <c>==</c>, <c>!=</c>, <c>and</c>, <c>or</c> and <c>Exists</c>,
/// property functions, imported <c>.props</c>/<c>.targets</c> other than <c>Directory.Build.props</c> and <c>.projitems</c>,
/// source generators, and the Windows desktop reference assemblies. A project directory nested in another project's is
/// left to the inner project rather than compiled by both.
/// </remarks>
internal static partial class ProjectFileWorkspace
{
    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    /// <summary>The loaded solution, the projects to index (those the inputs name) and what could not be read.</summary>
    public sealed record Loaded(Solution Solution, IReadOnlyList<ProjectId> Roots, IReadOnlyList<string> FailedProjects);

    public static Loaded Load(IReadOnlyList<FileInfo> inputs, AdhocWorkspace workspace, Action<string>? warn = null)
    {
        var rootPaths = new List<string>();

        foreach (var input in inputs)
        {
            var extension = input.Extension.ToLowerInvariant();

            if (extension is ".sln" or ".slnx")
            {
                rootPaths.AddRange(SolutionProjects(input));
            }
            else if (extension is ".csproj" or ".vbproj")
            {
                rootPaths.Add(input.FullName);
            }
        }

        var models = new Dictionary<string, ProjectModel>(PathComparer);
        var failed = new List<string>();
        var queue = new Queue<string>(rootPaths);

        // Project references are loaded too, so what a root project uses from them resolves; only the roots are indexed.
        while (queue.Count > 0)
        {
            var path = queue.Dequeue();

            if (models.ContainsKey(path) || failed.Contains(path, PathComparer)) continue;

            if (!File.Exists(path))
            {
                warn?.Invoke($"warning: project '{path}' does not exist");
                failed.Add(path);
                continue;
            }

            try
            {
                var model = ProjectModel.Read(path, warn);
                models[path] = model;

                foreach (var reference in model.ProjectReferences) queue.Enqueue(reference);
            }
            catch (XmlException e)
            {
                warn?.Invoke($"error: could not read project '{path}': {e.Message}");
                failed.Add(path);
            }
        }

        var ids = models.Keys.ToDictionary(path => path, path => ProjectId.CreateNewId(path), PathComparer);
        var projects = models.Values.Select(model => model.ToProjectInfo(ids)).ToList();
        var solution = workspace.AddSolution(SolutionInfo.Create(SolutionId.CreateNewId(), VersionStamp.Default, projects: projects));
        var roots = rootPaths.Where(ids.ContainsKey).Select(path => ids[path]).Distinct().ToList();

        return new Loaded(solution, roots, failed);
    }

    /// <summary>The C# and Visual Basic project files a <c>.sln</c> or <c>.slnx</c> lists.</summary>
    internal static IEnumerable<string> SolutionProjects(FileInfo solution)
    {
        var directory = solution.DirectoryName!;
        IEnumerable<string> paths;

        if (string.Equals(solution.Extension, ".slnx", StringComparison.OrdinalIgnoreCase))
        {
            paths = XDocument.Load(solution.FullName).Descendants()
                .Where(e => e.Name.LocalName == "Project")
                .Select(e => (string?)e.Attribute("Path"))
                .OfType<string>();
        }
        else
        {
            paths = File.ReadLines(solution.FullName)
                .Select(line => SolutionProjectRegex().Match(line))
                .Where(match => match.Success)
                .Select(match => match.Groups[1].Value);
        }

        return paths.Select(path => FullPath(directory, path))
                    .Where(path => path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".vbproj", StringComparison.OrdinalIgnoreCase))
                    .Distinct(PathComparer)
                    .ToList();
    }

    [GeneratedRegex(@"^Project\(""\{[^}]*\}""\)\s*=\s*""[^""]*""\s*,\s*""([^""]+)""")]
    private static partial Regex SolutionProjectRegex();

    internal static string FullPath(string directory, string path) =>
        Path.GetFullPath(Path.Combine(directory, path.Replace('\\', Path.DirectorySeparatorChar)));

    /// <summary>One project file as far as it can be read without MSBuild.</summary>
    internal sealed partial class ProjectModel
    {
        private readonly Dictionary<string, string> _properties = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> _compileIncludes = [];
        private readonly List<string> _compileRemoves = [];
        private readonly List<(string Directory, string Include)> _linkedCompiles = [];
        private readonly List<string> _usings = [];
        private readonly List<string> _usingRemoves = [];
        private readonly List<string> _vbImports = [];
        private readonly List<string> _frameworkReferences = [];
        private readonly List<(string Directory, string Include)> _xamlIncludes = [];
        private readonly List<string> _xamlRemoves = [];

        // The .projitems being evaluated (an import of one of them is a cycle) and those already evaluated (each is imported
        // once): MSBuild's own rules, without which a self-import recurses until the stack overflows and a diamond adds its
        // items twice.
        private readonly HashSet<string> _importing = new(PathComparer);
        private readonly HashSet<string> _imported = new(PathComparer);
        private Action<string>? _warn;

        private ProjectModel(string path)
        {
            Path = path;
            Directory = System.IO.Path.GetDirectoryName(path)!;
            IsVisualBasic = path.EndsWith(".vbproj", StringComparison.OrdinalIgnoreCase);

            _properties["MSBuildProjectDirectory"]    = Directory;
            _properties["MSBuildProjectName"]         = System.IO.Path.GetFileNameWithoutExtension(path);
            _properties["MSBuildProjectFile"]         = System.IO.Path.GetFileName(path);
            _properties["MSBuildProjectFullPath"]     = path;
            _properties["Configuration"]              = "Debug";
            _properties["Platform"]                   = "AnyCPU";
        }

        public string Path { get; }

        public string Directory { get; }

        public bool IsVisualBasic { get; }

        public string? Sdk { get; private set; }

        public bool IsSdkStyle => Sdk is not null;

        public List<string> ProjectReferences { get; } = [];

        public string? Property(string name) => _properties.TryGetValue(name, out var value) && value.Length > 0 ? value : null;

        public static ProjectModel Read(string path, Action<string>? warn = null)
        {
            var model = new ProjectModel(path) { _warn = warn };
            var project = XDocument.Load(path).Root ?? throw new XmlException("The project file has no root element.");

            model.Sdk = (string?)project.Attribute("Sdk")
                        ?? project.Elements().Where(e => e.Name.LocalName == "Sdk").Select(e => (string?)e.Attribute("Name")).FirstOrDefault()
                        ?? project.Elements().Where(e => e.Name.LocalName == "Import").Select(e => (string?)e.Attribute("Sdk")).FirstOrDefault(s => s is not null);

            if (model.IsSdkStyle && FindAbove(model.Directory, "Directory.Build.props") is { } props)
            {
                try
                {
                    model.Evaluate(XDocument.Load(props).Root!, System.IO.Path.GetDirectoryName(props)!);
                }
                catch (XmlException e)
                {
                    warn?.Invoke($"warning: ignoring '{props}': {e.Message}");
                }
            }

            model._importing.Add(System.IO.Path.GetFullPath(path));
            model.Evaluate(project, model.Directory);

            return model;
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

        /// <summary>Properties and items of one file, in document order, as MSBuild's first passes read them.</summary>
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

                    case "Import":
                        var imported = Expand((string?)element.Attribute("Project") ?? "");

                        // A shared project's items are this project's own sources; other imports are build logic.
                        if (imported.EndsWith(".projitems", StringComparison.OrdinalIgnoreCase))
                        {
                            var path = FullPath(thisFileDirectory, imported);

                            if (_importing.Contains(path))
                            {
                                _warn?.Invoke($"warning: ignoring the import of '{path}': it imports itself (circular import)");
                            }
                            else if (_imported.Contains(path))
                            {
                                _warn?.Invoke($"warning: ignoring the import of '{path}': it was already imported");
                            }
                            else if (File.Exists(path))
                            {
                                _imported.Add(path);
                                _importing.Add(path);
                                try
                                {
                                    Evaluate(XDocument.Load(path).Root!, System.IO.Path.GetDirectoryName(path)!);
                                }
                                finally
                                {
                                    _importing.Remove(path);
                                }

                                _properties["MSBuildThisFileDirectory"] = thisFileDirectory + System.IO.Path.DirectorySeparatorChar;
                            }
                        }

                        break;
                }
            }
        }

        private void ReadItem(XElement item, string thisFileDirectory)
        {
            var include = Expand((string?)item.Attribute("Include") ?? "");
            var remove  = Expand((string?)item.Attribute("Remove") ?? "");

            switch (item.Name.LocalName)
            {
                case "Compile":
                    if (include.Length > 0) _linkedCompiles.Add((thisFileDirectory, include));
                    if (remove.Length > 0)  _compileRemoves.Add(remove);
                    break;

                case "ProjectReference":
                    foreach (var path in Split(include)) ProjectReferences.Add(FullPath(thisFileDirectory, path));
                    break;

                case "Using":
                    if (include.Length > 0) _usings.Add(UsingDirective(item, include));
                    if (remove.Length > 0)  _usingRemoves.Add(remove);
                    break;

                case "Import":
                    if (include.Length > 0) _vbImports.Add(include);
                    break;

                case "FrameworkReference":
                    if (include.Length > 0) _frameworkReferences.Add(include);
                    break;

                // The item types XAML files arrive in (WPF, UWP/WinUI, MAUI, Avalonia, or plain None/Content items).
                case "Page" or "ApplicationDefinition" or "MauiXaml" or "AvaloniaXaml" or "AvaloniaResource" or "None" or "Content":
                    if (include.Length > 0) _xamlIncludes.Add((thisFileDirectory, include));
                    if (remove.Length > 0)  _xamlRemoves.Add(remove);
                    break;
            }
        }

        private static string UsingDirective(XElement item, string include)
        {
            string? Metadata(string name) => (string?)item.Attribute(name) ?? item.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value;

            if (Metadata("Alias") is { Length: > 0 } alias) return $"global using {alias} = global::{include};";
            if (string.Equals(Metadata("Static"), "true", StringComparison.OrdinalIgnoreCase)) return $"global using static global::{include};";

            return $"global using global::{include};";
        }

        /// <summary>Whether an element's <c>Condition</c> holds; one this cannot evaluate does not.</summary>
        private bool Holds(XElement element) =>
            element.Attribute("Condition") is not { } condition || ConditionEvaluator.Evaluate(Expand(condition.Value), path => File.Exists(FullPath(Directory, path)) || System.IO.Directory.Exists(FullPath(Directory, path)));

        private string Expand(string value) =>
            PropertyFunctionRegex().Replace(PropertyRegex().Replace(value, match => _properties.TryGetValue(match.Groups[1].Value, out var v) ? v : ""), "");

        [GeneratedRegex(@"\$\(([A-Za-z_][\w.]*)\)")]
        private static partial Regex PropertyRegex();

        [GeneratedRegex(@"\$\(\[[^)]*\)")]
        private static partial Regex PropertyFunctionRegex();

        private static IEnumerable<string> Split(string items) =>
            items.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // ── what Roslyn is given ──────────────────────────────────────────────

        public string TargetFramework
        {
            get
            {
                if (Property("TargetFramework") is { } single) return single;

                if (Property("TargetFrameworks") is { } many)
                {
                    var all = Split(many).ToList();
                    var modern = all.Where(f => ReferenceSets.IsModernNet(f)).OrderByDescending(ReferenceSets.FrameworkVersion).FirstOrDefault();

                    return modern ?? all.FirstOrDefault() ?? "";
                }

                // A project file from before SDK-style projects: TargetFrameworkVersion v4.7.2 is net472.
                if (Property("TargetFrameworkVersion") is { } version) return "net" + version.TrimStart('v', 'V').Replace(".", "");

                return "";
            }
        }

        public bool UsesAspNetCore =>
            Sdk is { } sdk && (sdk.StartsWith("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase) || sdk.StartsWith("Microsoft.NET.Sdk.Razor", StringComparison.OrdinalIgnoreCase))
            || _frameworkReferences.Contains("Microsoft.AspNetCore.App", StringComparer.OrdinalIgnoreCase);

        /// <summary>The source files MSBuild would compile: the SDK's default glob for an SDK-style project, then the Compile items.</summary>
        public IReadOnlyList<string> SourceFiles()
        {
            var extension = IsVisualBasic ? "vb" : "cs";
            var files = new List<string>();

            var defaults = IsSdkStyle
                           && !string.Equals(Property("EnableDefaultItems"), "false", StringComparison.OrdinalIgnoreCase)
                           && !string.Equals(Property("EnableDefaultCompileItems"), "false", StringComparison.OrdinalIgnoreCase);

            if (defaults)
            {
                files.AddRange(DefaultGlob($"**/*.{extension}"));
            }

            foreach (var (directory, include) in _linkedCompiles)
            {
                foreach (var item in Split(include)) files.AddRange(ExpandItem(directory, item, extension));
            }

            var removed = new HashSet<string>(_compileRemoves.SelectMany(Split).SelectMany(item => ExpandItem(Directory, item, extension)), PathComparer);

            return files.Where(file => !removed.Contains(file)).Distinct(PathComparer).Order(PathComparer).ToList();
        }

        /// <summary>Files under the project directory matching <paramref name="patterns"/>, as the SDK's default item globs find them.</summary>
        private IEnumerable<string> DefaultGlob(params string[] patterns)
        {
            var matcher = new Matcher(PathComparer == StringComparer.Ordinal ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
            foreach (var pattern in patterns) matcher.AddInclude(pattern);
            matcher.AddExclude("bin/**");
            matcher.AddExclude("obj/**");

            // A project in a sub-folder compiles its own files; MSBuild would compile them in both, which would index them twice.
            foreach (var nested in ProjectFiles.EnumerateFiles(Directory, "*.*proj", skipDirectory: IsOutputDirectory))
            {
                var folder = System.IO.Path.GetDirectoryName(nested)!;

                if (!PathComparer.Equals(folder, Directory)) matcher.AddExclude(System.IO.Path.GetRelativePath(Directory, folder).Replace('\\', '/') + "/**");
            }

            return Glob(matcher, Directory);
        }

        /// <summary>The project's own <c>bin</c> and <c>obj</c> folders, which the default globs leave out.</summary>
        private bool IsOutputDirectory(string directory) =>
            PathComparer.Equals(System.IO.Path.GetDirectoryName(directory), Directory)
            && (PathComparer.Equals(System.IO.Path.GetFileName(directory), "bin") || PathComparer.Equals(System.IO.Path.GetFileName(directory), "obj"));

        /// <summary>
        /// The XAML files of the project: for an SDK-style project the default globs (<c>**/*.xaml</c> as the WPF, WinUI and
        /// MAUI SDKs add them as <c>Page</c>/<c>MauiXaml</c> items, <c>**/*.axaml</c> as Avalonia's targets do), then the
        /// <c>Page</c>, <c>ApplicationDefinition</c>, <c>MauiXaml</c>, <c>AvaloniaXaml</c>, <c>AvaloniaResource</c>, <c>None</c>
        /// and <c>Content</c> items with a <c>.xaml</c>/<c>.axaml</c> extension, less their <c>Remove</c>s.
        /// </summary>
        public IReadOnlyList<string> XamlFiles()
        {
            var files = new List<string>();

            if (IsSdkStyle && !string.Equals(Property("EnableDefaultItems"), "false", StringComparison.OrdinalIgnoreCase))
            {
                files.AddRange(DefaultGlob("**/*.xaml", "**/*.axaml"));
            }

            foreach (var (directory, include) in _xamlIncludes)
            {
                foreach (var item in Split(include)) files.AddRange(ExpandItem(directory, item, "xaml").Concat(ExpandItem(directory, item, "axaml")));
            }

            var removed = new HashSet<string>(_xamlRemoves.SelectMany(Split).SelectMany(item => ExpandItem(Directory, item, "xaml").Concat(ExpandItem(Directory, item, "axaml"))), PathComparer);

            return files.Where(file => !removed.Contains(file)).Distinct(PathComparer).Order(PathComparer).ToList();
        }

        /// <summary>The files under <paramref name="root"/> that <paramref name="matcher"/> matches, without descending into linked directories.</summary>
        private static IEnumerable<string> Glob(Matcher matcher, string root) =>
            matcher.Execute(new UnlinkedDirectory(new DirectoryInfo(root), isParentPath: false))
                .Files
                .Select(match => System.IO.Path.GetFullPath(System.IO.Path.Combine(root, match.Path)));

        /// <summary>One item spec: a path, or a glob whose fixed part may lead outside the project directory (<c>..\Shared\**\*.cs</c>).</summary>
        private static IEnumerable<string> ExpandItem(string directory, string item, string extension)
        {
            var normalized = item.Replace('\\', '/');

            if (normalized.IndexOfAny(['*', '?']) < 0)
            {
                var path = FullPath(directory, normalized);

                return File.Exists(path) && path.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase) ? [path] : [];
            }

            var segments = normalized.Split('/');
            var fixedCount = Array.FindIndex(segments, s => s.IndexOfAny(['*', '?']) >= 0);
            var root = FullPath(directory, string.Join('/', segments.Take(fixedCount)));

            if (!System.IO.Directory.Exists(root)) return [];

            var matcher = new Matcher(PathComparer == StringComparer.Ordinal ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
            matcher.AddInclude(string.Join('/', segments.Skip(fixedCount)));

            return Glob(matcher, root).Where(path => path.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The conditional-compilation symbols: the configuration's, the target framework's and DefineConstants.</summary>
        public IReadOnlyList<KeyValuePair<string, object>> Defines()
        {
            var defines = new List<KeyValuePair<string, object>>();

            // An SDK-style project defines DEBUG and TRACE for the Debug configuration; an older one says so in DefineConstants.
            if (IsSdkStyle)
            {
                defines.Add(new("DEBUG", true));
                defines.Add(new("TRACE", true));
                defines.AddRange(ReferenceSets.FrameworkSymbols(TargetFramework).Select(symbol => new KeyValuePair<string, object>(symbol, true)));
            }

            foreach (var define in (Property("DefineConstants") ?? "").Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var eq = define.IndexOf('=');

                defines.Add(eq < 0 ? new(define, true) : new(define[..eq].Trim(), DefineValue(define[(eq + 1)..].Trim())));
            }

            return defines.DistinctBy(d => d.Key, IsVisualBasic ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal).ToList();
        }

        private static object DefineValue(string value) =>
            value.StartsWith('"') && value.EndsWith('"') && value.Length >= 2 ? value[1..^1]
            : int.TryParse(value, out var number) ? number
            : bool.TryParse(value, out var flag) ? flag
            : value;

        /// <summary>The <c>global using</c> lines the SDK generates (ImplicitUsings) plus the project's Using items.</summary>
        public string? GlobalUsings()
        {
            var usings = new List<string>();

            if (IsSdkStyle && Property("ImplicitUsings") is { } implicitUsings && (implicitUsings.Equals("enable", StringComparison.OrdinalIgnoreCase) || implicitUsings.Equals("true", StringComparison.OrdinalIgnoreCase)))
            {
                usings.AddRange(ImplicitNamespaces(Sdk!).Where(ns => !_usingRemoves.Contains(ns)).Select(ns => $"global using global::{ns};"));
            }

            usings.AddRange(_usings);

            return usings.Count == 0 ? null : string.Join('\n', usings.Distinct()) + "\n";
        }

        private static string[] ImplicitNamespaces(string sdk)
        {
            string[] common = ["System", "System.Collections.Generic", "System.IO", "System.Linq", "System.Net.Http", "System.Threading", "System.Threading.Tasks"];
            string[] hosting = ["Microsoft.Extensions.Configuration", "Microsoft.Extensions.DependencyInjection", "Microsoft.Extensions.Hosting", "Microsoft.Extensions.Logging"];

            if (sdk.StartsWith("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase))
            {
                return [.. common, "System.Net.Http.Json", "Microsoft.AspNetCore.Builder", "Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Http", "Microsoft.AspNetCore.Routing", .. hosting];
            }

            return sdk.StartsWith("Microsoft.NET.Sdk.Worker", StringComparison.OrdinalIgnoreCase) ? [.. common, .. hosting] : common;
        }

        /// <summary>The namespaces a Visual Basic project imports everywhere: its Import items, or the SDK's defaults.</summary>
        public IReadOnlyList<string> VisualBasicImports() =>
            _vbImports.Count > 0 || !IsSdkStyle
                ? _vbImports.Distinct().ToList()
                : ["Microsoft.VisualBasic", "System", "System.Collections", "System.Collections.Generic", "System.Data", "System.Diagnostics", "System.Linq", "System.Xml.Linq", "System.Threading.Tasks"];

        public ProjectInfo ToProjectInfo(IReadOnlyDictionary<string, ProjectId> ids)
        {
            var id = ids[Path];
            var name = System.IO.Path.GetFileNameWithoutExtension(Path);
            var assemblyName = Property("AssemblyName") ?? name;
            var language = IsVisualBasic ? LanguageNames.VisualBasic : LanguageNames.CSharp;
            var defines = Defines();

            var documents = SourceFiles().Select(file => DocumentInfo.Create(
                DocumentId.CreateNewId(id, file),
                System.IO.Path.GetFileName(file),
                loader: new FileTextLoader(file, Encoding.UTF8),
                filePath: file)).ToList();

            // Generated by the SDK into obj/ under MSBuild; here it has no file, so nothing indexes it.
            if (!IsVisualBasic && GlobalUsings() is { } globalUsings)
            {
                documents.Add(DocumentInfo.Create(
                    DocumentId.CreateNewId(id, "GlobalUsings.g.cs"),
                    "GlobalUsings.g.cs",
                    loader: TextLoader.From(TextAndVersion.Create(SourceText.From(globalUsings, Encoding.UTF8), VersionStamp.Default))));
            }

            CompilationOptions compilationOptions;
            ParseOptions parseOptions;

            if (IsVisualBasic)
            {
                parseOptions = new VisualBasicParseOptions(Microsoft.CodeAnalysis.VisualBasic.LanguageVersion.Latest, preprocessorSymbols: defines);
                compilationOptions = new VisualBasicCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary,
                    rootNamespace: Property("RootNamespace") ?? "",
                    globalImports: VisualBasicImports().Select(GlobalImport.Parse),
                    optionStrict: OnOff(Property("OptionStrict"), false) ? OptionStrict.On : OptionStrict.Off,
                    optionInfer: OnOff(Property("OptionInfer"), true),
                    optionExplicit: OnOff(Property("OptionExplicit"), true),
                    optionCompareText: string.Equals(Property("OptionCompare"), "Text", StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                var version = Microsoft.CodeAnalysis.CSharp.LanguageVersion.Latest;

                if (Property("LangVersion") is { } langVersion && Microsoft.CodeAnalysis.CSharp.LanguageVersionFacts.TryParse(langVersion, out var parsed)) version = parsed;

                parseOptions = new CSharpParseOptions(version, preprocessorSymbols: defines.Select(d => d.Key));
                compilationOptions = new CSharpCompilationOptions(
                    OutputKind.DynamicallyLinkedLibrary,
                    allowUnsafe: string.Equals(Property("AllowUnsafeBlocks"), "true", StringComparison.OrdinalIgnoreCase),
                    nullableContextOptions: Property("Nullable")?.ToLowerInvariant() switch
                    {
                        "enable"      => NullableContextOptions.Enable,
                        "warnings"    => NullableContextOptions.Warnings,
                        "annotations" => NullableContextOptions.Annotations,
                        _             => NullableContextOptions.Disable,
                    });
            }

            return ProjectInfo.Create(
                id,
                VersionStamp.Default,
                name,
                assemblyName,
                language,
                filePath: Path,
                compilationOptions: compilationOptions,
                parseOptions: parseOptions,
                documents: documents,
                projectReferences: ProjectReferences.Where(ids.ContainsKey).Distinct(PathComparer).Select(path => new ProjectReference(ids[path])),
                metadataReferences: ReferenceSets.For(TargetFramework, UsesAspNetCore));
        }

        private static bool OnOff(string? value, bool fallback) => value is null ? fallback : value.Equals("On", StringComparison.OrdinalIgnoreCase) || value.Equals("true", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// A directory for <see cref="Matcher"/> that leaves out its linked subdirectories (symbolic links, junctions) and tolerates
    /// one that cannot be listed. The globbing library's own <see cref="DirectoryInfoWrapper"/> follows a link, so a link back
    /// to an ancestor makes <c>**</c> list the tree again on every level, or, with two such links, forever.
    /// </summary>
    private sealed class UnlinkedDirectory(DirectoryInfo directory, bool isParentPath) : DirectoryInfoBase
    {
        public override string Name => isParentPath ? ".." : directory.Name;

        public override string FullName => directory.FullName;

        public override DirectoryInfoBase? ParentDirectory =>
            directory.Parent is { } parent ? new UnlinkedDirectory(parent, isParentPath: false) : null;

        public override IEnumerable<FileSystemInfoBase> EnumerateFileSystemInfos()
        {
            List<FileSystemInfo> entries;
            try
            {
                entries = [.. directory.EnumerateFileSystemInfos()];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                yield break;
            }

            foreach (var entry in entries)
            {
                if (entry is DirectoryInfo sub)
                {
                    if (!ProjectFiles.IsLinkedDirectory(sub.FullName)) yield return new UnlinkedDirectory(sub, isParentPath: false);
                }
                else if (entry is FileInfo file)
                {
                    yield return new FileInfoWrapper(file);
                }
            }
        }

        public override DirectoryInfoBase? GetDirectory(string path)
        {
            var parent = string.Equals(path, "..", StringComparison.Ordinal);
            var target = new DirectoryInfo(System.IO.Path.Combine(directory.FullName, path));
            return parent ? new UnlinkedDirectory(target, isParentPath: true) : target.Exists ? new UnlinkedDirectory(target, isParentPath: false) : null;
        }

        public override FileInfoBase? GetFile(string path) => new FileInfoWrapper(new FileInfo(System.IO.Path.Combine(directory.FullName, path)));
    }
}
