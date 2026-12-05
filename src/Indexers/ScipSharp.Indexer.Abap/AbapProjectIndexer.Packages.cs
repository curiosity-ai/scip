using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// The repository settings of abapGit (<c>.abapgit.xml</c>) and the packages (<c>package.devc.xml</c>). abapGit serializes only the
/// objects below <c>STARTING_FOLDER</c>, skips the files <c>IGNORE</c> lists, and names a folder's package by <c>FOLDER_LOGIC</c>
/// from the root package, which the repository does not store: it is chosen when the repository is linked, so it is
/// <c>--root-package</c> here.
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    private AbapGitSettings _abapGit = AbapGitSettings.None;

    /// <summary>
    /// A package per <c>package.devc.xml</c>, defined at its description: <c>DEVC/ZROOT_SUB#</c> when its name follows from the folder
    /// logic, else <c>DEVC/`src/sub`#</c> by its folder.
    /// </summary>
    private void DeclarePackages()
    {
        foreach (var f in _files.Values.Where(f => Path.GetFileName(f.Path).Equals("package.devc.xml", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f.Path, StringComparer.Ordinal))
        {
            var folder = Path.GetDirectoryName(f.Path)?.Replace('\\', '/') ?? "";
            var name = _abapGit.PackageName(folder, _settings.RootPackage);
            var symbol = ObjectSymbol("DEVC", name ?? (folder.Length == 0 ? "/" : folder));
            var description = f.ElementValues("CTEXT").FirstOrDefault();
            Info(symbol, name ?? folder, Kind.Package, f, description.Value is { } text ? Unescape(text) : null, name != null ? $"package {name}" : $"package of folder {(folder.Length == 0 ? "/" : folder)}", fence: "text");
            if (description.Value is { Length: > 0 } value)
            {
                f.Add([description.Row, description.Col, description.Col + value.Length], symbol, SymbolRole.Definition);
            }
        }
    }
}

/// <summary>What the indexer reads of <c>.abapgit.xml</c>: the starting folder, the folder logic and the ignored files.</summary>
internal sealed class AbapGitSettings
{
    public static readonly AbapGitSettings None = new("", "PREFIX", []);

    private readonly List<Regex> _ignore;

    private AbapGitSettings(string startingFolder, string folderLogic, List<Regex> ignore)
    {
        StartingFolder = startingFolder;
        FolderLogic = folderLogic;
        _ignore = ignore;
    }

    /// <summary>The folder the objects are serialized in, relative to the repository and without slashes around it; empty for the root.</summary>
    public string StartingFolder { get; }

    /// <summary><c>PREFIX</c> (the default), <c>FULL</c> or <c>MIXED</c>.</summary>
    public string FolderLogic { get; }

    public static AbapGitSettings Read(string root, Action<string> log)
    {
        var path = Path.Combine(root, ".abapgit.xml");
        if (!File.Exists(path))
        {
            return None;
        }

        XElement data;
        try
        {
            data = XDocument.Load(path).Descendants("DATA").FirstOrDefault() ?? new XElement("DATA");
        }
        catch (XmlException e)
        {
            // abapGit itself refuses such a repository; the files are still worth indexing
            log($".abapgit.xml is not valid XML, its settings are not used: {e.Message}");
            return None;
        }

        var starting = (data.Element("STARTING_FOLDER")?.Value ?? "/").Trim().Trim('/');
        var logic = (data.Element("FOLDER_LOGIC")?.Value ?? "PREFIX").Trim().ToUpperInvariant();
        var ignore = data.Element("IGNORE")?.Elements("item").Select(i => i.Value.Trim()).Where(i => i.Length > 0).Select(Pattern).ToList() ?? [];
        return new AbapGitSettings(starting, logic, ignore);
    }

    /// <summary>An abapGit ignore entry (a <c>CP</c> pattern on <c>/path</c>: <c>*</c> any characters, <c>+</c> one, case-insensitive).</summary>
    private static Regex Pattern(string entry) =>
        new("^" + Regex.Escape(entry.StartsWith('/') ? entry : "/" + entry).Replace(@"\*", ".*", StringComparison.Ordinal).Replace(@"\+", ".", StringComparison.Ordinal) + "$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public bool IsIgnored(string relativePath) => _ignore.Any(r => r.IsMatch("/" + relativePath));

    /// <summary>Whether abapGit reads <paramref name="relativePath"/> as an object file: it is below the starting folder.</summary>
    public bool IsObjectFile(string relativePath) =>
        StartingFolder.Length == 0 || relativePath.StartsWith(StartingFolder + "/", StringComparison.Ordinal);

    /// <summary>
    /// The package of a folder (relative to the repository): the root package for the starting folder, below it
    /// <c>ROOT_SUB_SUBSUB</c> with <c>PREFIX</c>, the folder's own name with <c>FULL</c>, and with <c>MIXED</c> the folder's name when it
    /// starts with the root package's, else the prefixed one. Null when it depends on a root package that is not known.
    /// </summary>
    public string? PackageName(string folder, string? rootPackage)
    {
        var root = rootPackage?.Trim().ToUpperInvariant();
        var relative = StartingFolder.Length == 0 ? folder : folder == StartingFolder ? "" : folder.StartsWith(StartingFolder + "/", StringComparison.Ordinal) ? folder[(StartingFolder.Length + 1)..] : null;
        if (relative == null)
        {
            return null;
        }

        var segments = relative.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Replace('#', '/').ToUpperInvariant()).ToList();
        if (segments.Count == 0)
        {
            return root;
        }

        var name = root;
        foreach (var segment in segments)
        {
            var full = FolderLogic == "FULL" || (FolderLogic == "MIXED" && root != null && segment.StartsWith(root, StringComparison.Ordinal));
            name = full ? segment : name == null ? null : name + "_" + segment;
        }

        return name;
    }
}
