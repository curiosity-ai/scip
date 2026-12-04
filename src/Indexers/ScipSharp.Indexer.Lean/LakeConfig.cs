using System.Text.RegularExpressions;

namespace ScipSharp.Indexer.Lean;

/// <summary>
/// What the indexer reads from a Lake package configuration (<c>lakefile.toml</c> or <c>lakefile.lean</c>): the package name
/// and version, the source directories modules are resolved against, and the <c>autoImplicit</c> option. Nothing is evaluated: <c>lakefile.lean</c> is read with patterns for the common
/// declarative forms, which is all the indexer needs.
/// </summary>
internal sealed partial class LakeConfig
{
    /// <summary>Directory holding the lakefile (the package root).</summary>
    public required string Root { get; init; }

    public string? Name { get; set; }

    public string? Version { get; set; }

    /// <summary>Source directories, absolute, the package's <c>srcDir</c> first.</summary>
    public List<string> SourceDirs { get; } = [];

    /// <summary>Lean's default is true.</summary>
    public bool AutoImplicit { get; set; } = true;

    [GeneratedRegex(@"^\s*(\w+)\s*=\s*(.+?)\s*$")]
    private static partial Regex TomlKeyValue();

    [GeneratedRegex(@"^\s*package\s+(«[^»]+»|[\w.'!?]+)", RegexOptions.Multiline)]
    private static partial Regex LeanPackage();

    [GeneratedRegex(@"srcDir\s*:=\s*""([^""]*)""")]
    private static partial Regex LeanSrcDir();

    [GeneratedRegex(@"version\s*:=\s*v!""([^""]*)""")]
    private static partial Regex LeanVersion();

    [GeneratedRegex(@"`?(autoImplicit)\s*,\s*(true|false)")]
    private static partial Regex LeanOption();

    /// <summary>Reads the lakefile in <paramref name="dir"/>, or returns null when there is none.</summary>
    public static LakeConfig? Load(string dir)
    {
        var toml = Path.Combine(dir, "lakefile.toml");
        var lean = Path.Combine(dir, "lakefile.lean");
        if (File.Exists(toml))
        {
            return FromToml(dir, File.ReadAllText(toml));
        }

        if (File.Exists(lean))
        {
            return FromLean(dir, File.ReadAllText(lean));
        }

        return null;
    }

    internal static LakeConfig FromToml(string dir, string text)
    {
        var config = new LakeConfig { Root = dir };
        string? srcDir = null;
        var libDirs = new List<string>();
        var table = "";
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            var hash = line.IndexOf('#', StringComparison.Ordinal);
            if (hash >= 0 && !line[..hash].Contains('"', StringComparison.Ordinal))
            {
                line = line[..hash].Trim();
            }

            if (line.StartsWith('['))
            {
                table = line.Trim('[', ']', ' ');
                continue;
            }

            var m = TomlKeyValue().Match(line);
            if (!m.Success)
            {
                continue;
            }

            var key = m.Groups[1].Value;
            var value = m.Groups[2].Value.Trim().Trim('"');
            switch (table)
            {
                case "" when key == "name":
                    config.Name = value;
                    break;
                case "" when key == "version":
                    config.Version = value;
                    break;
                case "" when key == "srcDir":
                    srcDir = value;
                    break;
                case "leanOptions" when key is "autoImplicit":
                    SetOption(config, key, value);
                    break;
                case "lean_lib" when key == "srcDir":
                    libDirs.Add(value);
                    break;
                default:
                    break;
            }
        }

        config.AddDirs(srcDir, libDirs);
        return config;
    }

    internal static LakeConfig FromLean(string dir, string text)
    {
        var config = new LakeConfig { Root = dir };
        if (LeanPackage().Match(text) is { Success: true } p)
        {
            config.Name = p.Groups[1].Value.Trim('«', '»');
        }

        if (LeanVersion().Match(text) is { Success: true } v)
        {
            config.Version = v.Groups[1].Value;
        }

        foreach (Match o in LeanOption().Matches(text))
        {
            SetOption(config, o.Groups[1].Value, o.Groups[2].Value);
        }

        var dirs = LeanSrcDir().Matches(text).Select(static m => m.Groups[1].Value).ToList();
        config.AddDirs(dirs.FirstOrDefault(), dirs.Skip(1).ToList());
        return config;
    }

    private static void SetOption(LakeConfig config, string key, string value)
    {
        if (key == "autoImplicit")
        {
            config.AutoImplicit = value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }
    }

    private void AddDirs(string? srcDir, List<string> libDirs)
    {
        var main = Path.GetFullPath(Path.Combine(Root, srcDir ?? "."));
        SourceDirs.Add(main);

        // a lean_lib's srcDir is relative to the package's srcDir
        foreach (var d in libDirs)
        {
            var full = Path.GetFullPath(Path.Combine(main, d));
            if (!SourceDirs.Contains(full))
            {
                SourceDirs.Add(full);
            }
        }

        var root = Path.GetFullPath(Root);
        if (!SourceDirs.Contains(root))
        {
            SourceDirs.Add(root);
        }
    }
}
