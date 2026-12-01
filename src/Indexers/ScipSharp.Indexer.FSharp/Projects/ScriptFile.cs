using System.Text;
using System.Text.RegularExpressions;

namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>
/// The directives of an F# script (<c>.fsx</c>): <c>#r</c> assemblies, <c>#r "nuget: ..."</c> packages, <c>#load</c>ed
/// files and <c>#I</c> search folders. The indexer resolves them itself, so it hands the compiler the script with those
/// lines blanked out (same length, so every position is unchanged): the compiler would otherwise try to restore NuGet
/// packages for <c>#r "nuget:"</c>, which needs the network and a .NET SDK.
/// </summary>
internal sealed partial class ScriptFile
{
    private ScriptFile(string path, string text)
    {
        Path = path;
        Text = text;
    }

    public string Path { get; }

    /// <summary>The script with its reference, load and include directives replaced by spaces.</summary>
    public string Text { get; private set; }

    public List<string> Assemblies { get; } = [];

    public List<PackageRef> Packages { get; } = [];

    public List<string> Loads { get; } = [];

    public List<string> Unresolved { get; } = [];

    [GeneratedRegex(@"^[ \t]*#(r|reference|load|I|i|include)\b(.*)$", RegexOptions.Multiline)]
    private static partial Regex DirectiveRegex();

    [GeneratedRegex(@"@?""""""(.*?)""""""|@""((?:[^""]|"""")*)""|""((?:[^""\\]|\\.)*)""")]
    private static partial Regex StringRegex();

    public static ScriptFile Read(string path, string text)
    {
        var script = new ScriptFile(path, text);
        var directory = System.IO.Path.GetDirectoryName(path)!;
        var searchPaths = new List<string> { directory };
        var blanked = new StringBuilder(text);

        foreach (Match match in DirectiveRegex().Matches(text))
        {
            var kind = match.Groups[1].Value;
            var arguments = StringRegex().Matches(match.Groups[2].Value)
                .Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Success ? m.Groups[2].Value.Replace("\"\"", "\"", StringComparison.Ordinal) : Regex.Unescape(m.Groups[3].Value))
                .ToList();

            // A directive that does not quote its argument (or one inside a block comment) is left to the compiler.
            if (arguments.Count == 0) continue;

            for (var i = match.Index; i < match.Index + match.Length; i++)
            {
                if (blanked[i] is not '\r' and not '\n') blanked[i] = ' ';
            }

            foreach (var argument in arguments)
            {
                switch (kind)
                {
                    case "I" or "i" or "include":
                        searchPaths.Add(FsProjectFile.FullPath(directory, argument));
                        break;
                    case "load":
                        var load = FsProjectFile.FullPath(directory, argument);
                        if (File.Exists(load)) script.Loads.Add(load);
                        else script.Unresolved.Add("#load \"" + argument + "\"");
                        break;
                    default:
                        script.AddReference(argument, searchPaths);
                        break;
                }
            }
        }

        script.Text = blanked.ToString();
        return script;
    }

    private void AddReference(string argument, List<string> searchPaths)
    {
        var colon = argument.IndexOf(':', StringComparison.Ordinal);
        if (colon > 1 && argument[..colon].Trim() is var manager && !manager.Contains('\\', StringComparison.Ordinal) && !manager.Contains('/', StringComparison.Ordinal))
        {
            if (manager.Equals("nuget", StringComparison.OrdinalIgnoreCase))
            {
                // nuget: Id, Version (the version is optional).
                var parts = argument[(colon + 1)..].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0) Packages.Add(new PackageRef(parts[0], parts.Length > 1 ? parts[1] : null));
            }
            else
            {
                Unresolved.Add("#r \"" + argument + "\"");
            }

            return;
        }

        var name = argument.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || argument.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? argument : argument + ".dll";
        var found = searchPaths.Select(dir => FsProjectFile.FullPath(dir, name)).FirstOrDefault(File.Exists);
        if (found is not null) Assemblies.Add(found);
        else if (argument.Contains('/', StringComparison.Ordinal) || argument.Contains('\\', StringComparison.Ordinal) || argument.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
        {
            Unresolved.Add("#r \"" + argument + "\"");
        }

        // A bare assembly name (#r "System.Xml") is a framework assembly, which every script references already.
    }
}
