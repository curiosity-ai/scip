using ScipSharp.Indexing;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>
/// One compilation for the F# compiler: a project file, a script with what it <c>#load</c>s, or the loose source files
/// of a folder without a project.
/// </summary>
/// <param name="Key">Unique key (the project or script path).</param>
/// <param name="Name">Display name.</param>
/// <param name="AssemblyName">Name of the assembly the compilation produces.</param>
/// <param name="AssemblyVersion">Its four-part version.</param>
/// <param name="SourceFiles">Sources in compilation order.</param>
/// <param name="References">Assemblies to reference (framework, FSharp.Core, packages, <c>#r</c>).</param>
/// <param name="ProjectReferences">Keys of referenced F# compilations.</param>
/// <param name="Flags">Other compiler flags (defines, language version, target).</param>
/// <param name="IsScript">Whether the sources are checked with script rules.</param>
internal sealed record Compilation(
    string Key,
    string Name,
    string AssemblyName,
    string AssemblyVersion,
    IReadOnlyList<string> SourceFiles,
    IReadOnlyList<string> References,
    IReadOnlyList<string> ProjectReferences,
    IReadOnlyList<string> Flags,
    bool IsScript);

/// <summary>What <see cref="Workspace.Load"/> found: the compilations, source text overrides (scripts) and problems.</summary>
internal sealed record LoadedWorkspace(
    IReadOnlyList<Compilation> Compilations,
    IReadOnlyDictionary<string, string> TextOverrides,
    IReadOnlyList<string> FailedProjects);

/// <summary>
/// Turns the indexer's inputs (a folder, solutions, <c>.fsproj</c> files, scripts) into <see cref="Compilation"/>s
/// without MSBuild: see <see cref="FsProjectFile"/> and <see cref="ReferenceResolver"/>.
/// </summary>
internal static partial class Workspace
{
    private static readonly string[] SkippedDirectories = ["bin", "obj", "node_modules", "packages", ".git", ".vs", ".idea", ".reference", "artifacts"];

    public static LoadedWorkspace Load(string root, IReadOnlyList<string> inputs, Action<string> warn)
    {
        var resolver = new ReferenceResolver(warn);
        var projectPaths = new List<string>();
        var scripts = new List<string>();
        var looseFiles = new List<string>();

        if (inputs.Count == 0)
        {
            var solutions = Directory.EnumerateFiles(root).Where(f => Path.GetExtension(f).ToLowerInvariant() is ".sln" or ".slnx").Order(StringComparer.Ordinal).ToList();
            projectPaths.AddRange(solutions.Count > 0
                ? solutions.SelectMany(s => SolutionProjects(s, warn))
                : EnumerateFiles(root, "*.fsproj"));
            scripts.AddRange(EnumerateFiles(root, "*.fsx"));
            if (projectPaths.Count == 0)
            {
                looseFiles.AddRange(EnumerateFiles(root, "*.fs*").Where(f => Path.GetExtension(f).ToLowerInvariant() is ".fs" or ".fsi"));
            }
        }
        else
        {
            foreach (var input in inputs.Select(i => Path.GetFullPath(i, root)))
            {
                switch (Path.GetExtension(input).ToLowerInvariant())
                {
                    case ".sln" or ".slnx": projectPaths.AddRange(SolutionProjects(input, warn)); break;
                    case ".fsproj": projectPaths.Add(input); break;
                    case ".fsx" or ".fsscript": scripts.Add(input); break;
                    case ".fs" or ".fsi": looseFiles.Add(input); break;
                    default:
                        if (Directory.Exists(input))
                        {
                            projectPaths.AddRange(EnumerateFiles(input, "*.fsproj"));
                            scripts.AddRange(EnumerateFiles(input, "*.fsx"));
                        }
                        else
                        {
                            warn($"ignoring input '{input}': not a solution, .fsproj, .fsx, .fs or folder");
                        }

                        break;
                }
            }
        }

        var compilations = new List<Compilation>();
        var failed = new List<string>();
        var textOverrides = new Dictionary<string, string>(FsProjectFile.PathComparer);

        // Projects, then the projects they reference.
        var models = new Dictionary<string, FsProjectFile>(FsProjectFile.PathComparer);
        var queue = new Queue<string>(projectPaths.Distinct(FsProjectFile.PathComparer));
        while (queue.Count > 0)
        {
            var path = queue.Dequeue();
            if (models.ContainsKey(path) || failed.Contains(path, FsProjectFile.PathComparer)) continue;
            if (!File.Exists(path))
            {
                warn($"project '{path}' does not exist");
                failed.Add(path);
                continue;
            }

            try
            {
                var model = FsProjectFile.Read(path, warn);
                models[path] = model;
                foreach (var reference in model.ProjectReferences.Where(r => r.EndsWith(".fsproj", StringComparison.OrdinalIgnoreCase))) queue.Enqueue(reference);
            }
            catch (XmlException e)
            {
                warn($"could not read project '{path}': {e.Message}");
                failed.Add(path);
            }
        }

        var projectSources = new HashSet<string>(FsProjectFile.PathComparer);
        foreach (var model in models.Values)
        {
            var compilation = FromProject(model, models, resolver, warn);
            compilations.Add(compilation);
            projectSources.UnionWith(compilation.SourceFiles);
        }

        foreach (var script in scripts.Distinct(FsProjectFile.PathComparer).Where(s => !projectSources.Contains(s)))
        {
            if (FromScript(script, resolver, textOverrides, warn) is { } compilation) compilations.Add(compilation);
        }

        var loose = looseFiles.Where(f => !projectSources.Contains(f)).Distinct(FsProjectFile.PathComparer).ToList();
        if (loose.Count > 0) compilations.Add(FromLooseFiles(root, loose, resolver));

        return new LoadedWorkspace(compilations, textOverrides, failed);
    }

    /// <summary>Files below a folder, skipping build output, VCS and hidden folders.</summary>
    internal static IEnumerable<string> EnumerateFiles(string directory, string pattern)
    {
        var pending = new Stack<string>();
        pending.Push(directory);
        var result = new List<string>();
        while (pending.Count > 0)
        {
            var dir = pending.Pop();
            try
            {
                result.AddRange(Directory.EnumerateFiles(dir, pattern));
                foreach (var sub in Directory.EnumerateDirectories(dir))
                {
                    var name = Path.GetFileName(sub);
                    if (name.StartsWith('.') || SkippedDirectories.Contains(name, StringComparer.OrdinalIgnoreCase)) continue;
                    if (new DirectoryInfo(sub).LinkTarget is not null) continue;
                    pending.Push(sub);
                }
            }
            catch (Exception e) when (e is UnauthorizedAccessException or IOException)
            {
                // Unreadable folders are skipped.
            }
        }

        return result.Order(StringComparer.Ordinal);
    }

    /// <summary>The F# projects a <c>.sln</c> or <c>.slnx</c> lists.</summary>
    internal static IEnumerable<string> SolutionProjects(string solution, Action<string>? warn = null)
    {
        var directory = Path.GetDirectoryName(solution)!;
        IEnumerable<string> paths;
        try
        {
            paths = string.Equals(Path.GetExtension(solution), ".slnx", StringComparison.OrdinalIgnoreCase)
                ? XDocument.Load(solution).Descendants().Where(e => e.Name.LocalName == "Project").Select(e => (string?)e.Attribute("Path")).OfType<string>().ToList()
                : File.ReadLines(solution).Select(line => SolutionProjectRegex().Match(line)).Where(m => m.Success).Select(m => m.Groups[1].Value).ToList();
        }
        catch (Exception e) when (e is XmlException or IOException)
        {
            warn?.Invoke($"could not read solution '{solution}': {e.Message}");
            return [];
        }

        return paths.Select(p => FsProjectFile.FullPath(directory, p))
                    .Where(p => p.EndsWith(".fsproj", StringComparison.OrdinalIgnoreCase))
                    .Distinct(FsProjectFile.PathComparer)
                    .ToList();
    }

    [GeneratedRegex(@"^Project\(""\{[^}]*\}""\)\s*=\s*""[^""]*""\s*,\s*""([^""]+)""")]
    private static partial Regex SolutionProjectRegex();

    private static Compilation FromProject(FsProjectFile model, Dictionary<string, FsProjectFile> models, ReferenceResolver resolver, Action<string> warn)
    {
        var tfm = model.TargetFramework;
        if (tfm.Length == 0) tfm = Frameworks.Default;

        var references = new List<string>(resolver.Framework(tfm, model.UsesAspNetCore));
        var assetFramework = resolver.EffectiveFramework(tfm);
        var missing = new List<string>();
        var packages = resolver.Packages(model.Directory, assetFramework, model.Packages.Where(p => !p.Id.Equals("FSharp.Core", StringComparison.OrdinalIgnoreCase)), missing);
        references.AddRange(packages);
        if (missing.Count > 0)
        {
            warn($"{model.Name}: packages not in the NuGet cache (their types stay unresolved): {string.Join(", ", missing.Distinct().Take(20))}");
        }

        if (!references.Any(IsFSharpCore) && FSharpCore(model, assetFramework) is { } core) references.Add(core);
        references.AddRange(model.AssemblyReferences);

        // A project reference to a C#/VB project: its built assembly, if there is one (its sources are not F#).
        foreach (var other in model.ProjectReferences.Where(r => !r.EndsWith(".fsproj", StringComparison.OrdinalIgnoreCase)))
        {
            var built = BuiltAssembly(other);
            if (built is not null) references.Add(built);
            else warn($"{model.Name}: no built assembly for the non-F# project reference '{Path.GetFileName(other)}'; its types stay unresolved");
        }

        var flags = new List<string>();
        flags.AddRange(model.Defines().Select(d => "--define:" + d));
        if (model.Property("LangVersion") is { } langVersion) flags.Add("--langversion:" + langVersion);
        if (string.Equals(model.Property("Nullable"), "enable", StringComparison.OrdinalIgnoreCase)) flags.Add("--checknulls+");
        if (model.Property("OtherFlags") is { } otherFlags)
        {
            // Only flags that change what the code means; output, warning and optimisation flags do not matter here.
            flags.AddRange(otherFlags.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(f => f.StartsWith("--define:", StringComparison.Ordinal) || f.StartsWith("-d:", StringComparison.Ordinal) || f.StartsWith("--langversion:", StringComparison.Ordinal) || f.StartsWith("--checknulls", StringComparison.Ordinal)));
        }

        flags.Add(TargetProfile(references));
        var outputType = model.Property("OutputType");
        flags.Add(outputType is not null && outputType.Contains("exe", StringComparison.OrdinalIgnoreCase) ? "--target:exe" : "--target:library");

        return new Compilation(
            model.Path,
            model.Name,
            model.AssemblyName,
            model.AssemblyVersion,
            model.SourceFiles(),
            Distinct(references),
            model.ProjectReferences.Where(models.ContainsKey).Distinct(FsProjectFile.PathComparer).ToList(),
            flags,
            IsScript: false);
    }

    private static bool IsFSharpCore(string path) => string.Equals(Path.GetFileName(path), "FSharp.Core.dll", StringComparison.OrdinalIgnoreCase);

    /// <summary>The project's FSharp.Core: the version it names, from the NuGet cache; else the indexer's own.</summary>
    private static string? FSharpCore(FsProjectFile model, string framework)
    {
        var version = model.Packages.FirstOrDefault(p => p.Id.Equals("FSharp.Core", StringComparison.OrdinalIgnoreCase))?.Version
                      ?? model.PackageVersion("FSharp.Core")
                      ?? model.Property("FSharpCoreImplicitPackageVersion");
        if (version is not null && ReferenceResolver.NuGetRoot is { } root
            && ReferenceResolver.PackageDirectory(root, new PackageRef("FSharp.Core", version)) is { } directory
            && ReferenceResolver.CompileAssemblies(directory, framework).FirstOrDefault(IsFSharpCore) is { } fromCache)
        {
            return fromCache;
        }

        return ReferenceResolver.BundledFSharpCore;
    }

    /// <summary>bin/**/&lt;AssemblyName&gt;.dll of a project that was built, newest first.</summary>
    private static string? BuiltAssembly(string projectPath)
    {
        if (!File.Exists(projectPath)) return null;
        try
        {
            var name = Path.GetFileNameWithoutExtension(projectPath);
            var bin = Path.Combine(Path.GetDirectoryName(projectPath)!, "bin");
            return Directory.Exists(bin)
                ? ProjectFiles.EnumerateFiles(bin, name + ".dll").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
                : null;
        }
        catch (IOException)
        {
            return null;
        }
    }

    private static Compilation? FromScript(string path, ReferenceResolver resolver, Dictionary<string, string> textOverrides, Action<string> warn)
    {
        // The #load closure, depth first: a loaded file comes before the file that loads it.
        var ordered = new List<string>();
        var references = new List<string>(resolver.Framework(Frameworks.Default, aspNetCore: false));
        var packages = new List<PackageRef>();
        var unresolved = new List<string>();
        var visited = new HashSet<string>(FsProjectFile.PathComparer);
        var stack = new Stack<(string Path, bool Expanded)>();
        stack.Push((path, false));
        while (stack.Count > 0)
        {
            var (file, expanded) = stack.Pop();
            if (expanded)
            {
                ordered.Add(file);
                continue;
            }

            if (!visited.Add(file)) continue;

            stack.Push((file, true));
            if (!Path.GetExtension(file).Equals(".fsx", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(file).Equals(".fsscript", StringComparison.OrdinalIgnoreCase)) continue;

            string text;
            try
            {
                text = File.ReadAllText(file);
            }
            catch (IOException e)
            {
                warn($"could not read '{file}': {e.Message}");
                continue;
            }

            var script = ScriptFile.Read(file, text);
            textOverrides[file] = script.Text;
            references.AddRange(script.Assemblies);
            packages.AddRange(script.Packages);
            unresolved.AddRange(script.Unresolved);
            for (var i = script.Loads.Count - 1; i >= 0; i--)
            {
                if (!visited.Contains(script.Loads[i])) stack.Push((script.Loads[i], false));
            }
        }

        if (packages.Count > 0)
        {
            var missing = new List<string>();
            references.AddRange(resolver.Packages(Path.GetDirectoryName(path)!, Frameworks.Default, packages.Where(p => !p.Id.Equals("FSharp.Core", StringComparison.OrdinalIgnoreCase)), missing));
            if (missing.Count > 0) warn($"{Path.GetFileName(path)}: #r \"nuget:\" packages not in the NuGet cache (their types stay unresolved): {string.Join(", ", missing.Distinct())}");
        }

        if (unresolved.Count > 0) warn($"{Path.GetFileName(path)}: unresolved directives: {string.Join(", ", unresolved.Distinct())}");
        if (!references.Any(IsFSharpCore) && ReferenceResolver.BundledFSharpCore is { } core) references.Add(core);

        var name = Path.GetFileNameWithoutExtension(path);
        return new Compilation(path, name, name, "0.0.0.0", ordered, Distinct(references), [], ["--define:INTERACTIVE", "--define:EDITING", "--target:library", TargetProfile(references)], IsScript: true);
    }

    private static Compilation FromLooseFiles(string root, List<string> files, ReferenceResolver resolver)
    {
        // Without a project the order is unknown: by folder and name, each signature file before its implementation.
        var ordered = files.OrderBy(f => Path.GetDirectoryName(f), StringComparer.Ordinal)
                           .ThenBy(f => Path.ChangeExtension(f, null), StringComparer.Ordinal)
                           .ThenBy(f => Path.GetExtension(f).Equals(".fsi", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                           .ToList();
        var references = new List<string>(resolver.Framework(Frameworks.Default, aspNetCore: false));
        if (ReferenceResolver.BundledFSharpCore is { } core) references.Add(core);
        var name = Path.GetFileName(root.TrimEnd(Path.DirectorySeparatorChar));
        return new Compilation(Path.Combine(root, "<loose files>"), name, name, "0.0.0.0", ordered, Distinct(references), [], ["--target:library", TargetProfile(references)], IsScript: false);
    }

    /// <summary>
    /// The compiler's primary assembly, from the framework references: System.Runtime (.NET), netstandard or mscorlib.
    /// It decides where the compiler looks for primitive types, so it must match the references.
    /// </summary>
    private static string TargetProfile(IEnumerable<string> references)
    {
        var names = references.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return "--targetprofile:" + (names.Contains("System.Runtime.dll") ? "netcore" : names.Contains("netstandard.dll") && !names.Contains("mscorlib.dll") ? "netstandard" : "mscorlib");
    }

    /// <summary>One reference per assembly file name, the first one winning (framework before packages).</summary>
    private static List<string> Distinct(IEnumerable<string> references)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        return references.Where(r => names.Add(Path.GetFileName(r))).ToList();
    }
}
