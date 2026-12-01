namespace ScipSharp.Indexer.Go.Loading;

/// <summary>A module requirement or replacement target.</summary>
internal sealed record ModuleVersion(string Path, string Version);

/// <summary>A <c>replace</c> directive; <see cref="New"/>'s version is empty for local directory replacements.</summary>
internal sealed record Replacement(ModuleVersion Old, ModuleVersion New)
{
    public bool IsLocal => New.Path.StartsWith("./", StringComparison.Ordinal) || New.Path.StartsWith("../", StringComparison.Ordinal)
        || New.Path == "." || New.Path == ".." || System.IO.Path.IsPathRooted(New.Path);
}

/// <summary>A lax parser for <c>go.mod</c> and <c>go.work</c> files (the subset of <c>modfile.ParseLax</c> scip-go needs).</summary>
internal sealed class GoMod
{
    public string Module { get; private set; } = "";

    public string GoVersion { get; private set; } = "";

    public List<ModuleVersion> Require { get; } = [];

    public List<Replacement> Replace { get; } = [];

    /// <summary><c>use</c> directives of a go.work file.</summary>
    public List<string> Use { get; } = [];

    public static GoMod Parse(string text)
    {
        var mod = new GoMod();
        string? block = null;
        foreach (var raw in text.Split('\n'))
        {
            var line = StripComment(raw).Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var fields = Fields(line);
            if (fields.Count == 0)
            {
                continue;
            }

            if (block is not null)
            {
                if (fields[0] == ")")
                {
                    block = null;
                    continue;
                }

                mod.Directive(block, fields);
                continue;
            }

            if (fields.Count == 2 && fields[1] == "(")
            {
                block = fields[0];
                continue;
            }

            if (fields.Count >= 2 && fields[1] == "(" )
            {
                block = fields[0];
                continue;
            }

            mod.Directive(fields[0], fields[1..]);
        }

        return mod;
    }

    private void Directive(string verb, List<string> args)
    {
        switch (verb)
        {
            case "module" when args.Count >= 1:
                Module = args[0];
                break;
            case "go" when args.Count >= 1:
                GoVersion = args[0];
                break;
            case "require" when args.Count >= 2:
                Require.Add(new ModuleVersion(args[0], args[1]));
                break;
            case "replace":
                {
                    var arrow = args.IndexOf("=>");
                    if (arrow < 1 || arrow + 1 >= args.Count)
                    {
                        break;
                    }

                    var old = new ModuleVersion(args[0], arrow > 1 ? args[1] : "");
                    var nw = new ModuleVersion(args[arrow + 1], arrow + 2 < args.Count ? args[arrow + 2] : "");
                    Replace.Add(new Replacement(old, nw));
                    break;
                }

            case "use" when args.Count >= 1:
                Use.Add(args[0]);
                break;
        }
    }

    private static string StripComment(string line)
    {
        var inQuote = false;
        for (var i = 0; i < line.Length - 1; i++)
        {
            if (line[i] == '"')
            {
                inQuote = !inQuote;
            }

            if (!inQuote && line[i] == '/' && line[i + 1] == '/')
            {
                return line[..i];
            }
        }

        return line;
    }

    private static List<string> Fields(string line)
    {
        var result = new List<string>();
        var i = 0;
        while (i < line.Length)
        {
            if (char.IsWhiteSpace(line[i]))
            {
                i++;
                continue;
            }

            if (line[i] is '"' or '`')
            {
                var q = line[i];
                var j = i + 1;
                var sb = new System.Text.StringBuilder();
                while (j < line.Length && line[j] != q)
                {
                    if (q == '"' && line[j] == '\\' && j + 1 < line.Length)
                    {
                        j++;
                    }

                    sb.Append(line[j]);
                    j++;
                }

                result.Add(sb.ToString());
                i = j + 1;
                continue;
            }

            var start = i;
            while (i < line.Length && !char.IsWhiteSpace(line[i]))
            {
                i++;
            }

            result.Add(line[start..i]);
        }

        return result;
    }

    /// <summary>Port of <c>module.IsPseudoVersion</c> and <c>PseudoVersionRev</c>: the revision of a pseudo-version, or null.</summary>
    public static string? PseudoVersionRev(string v)
    {
        // vX.Y.Z-yyyymmddhhmmss-abcdefabcdef, vX.Y.Z-pre.0.yyyymmddhhmmss-abcdef..., vX.Y.(Z+1)-0.yyyymmddhhmmss-abcdef...
        var build = v.IndexOf('+', StringComparison.Ordinal);
        if (build >= 0)
        {
            v = v[..build];
        }

        var dash = v.LastIndexOf('-');
        if (dash < 0)
        {
            return null;
        }

        var rev = v[(dash + 1)..];
        var rest = v[..dash];
        if (rev.Length != 12 || !rev.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f'))
        {
            return null;
        }

        var ts = rest.Length >= 14 ? rest[^14..] : "";
        if (ts.Length != 14 || !ts.All(char.IsAsciiDigit))
        {
            return null;
        }

        var before = rest[..^14];
        if (!(before.EndsWith('-') || before.EndsWith('.')))
        {
            return null;
        }

        return rev;
    }

    /// <summary>Port of <c>module.EscapePath</c> for module cache directory names.</summary>
    public static string Escape(string path)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var c in path)
        {
            if (c is >= 'A' and <= 'Z')
            {
                sb.Append('!').Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}
