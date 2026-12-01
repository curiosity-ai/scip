using System.Text.Json;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5.Scripts;

/// <summary>
/// Predicts the symbols <c>scip index typescript</c> (the port of scip-typescript) emits for a script, so that view
/// handlers can reference the same symbols: the file symbol is <c>scip-typescript npm &lt;name&gt; &lt;version&gt;
/// &lt;dir&gt;/…/`&lt;file&gt;`/</c>, where the package is the <c>name</c>/<c>version</c> of the nearest <c>package.json</c>
/// (version <c>HEAD</c> when missing; <c>. .</c> and a path from the project root when there is none), mirroring
/// <c>Packages</c> of the TypeScript indexer. Members: <c>Class#method().</c>, <c>Class#field.</c>, and for object-literal
/// properties <c>name&lt;n&gt;:</c> (n = how many object-literal properties of that name precede it in the file).
/// </summary>
internal sealed class TypeScriptSymbols(string projectRoot)
{
    public const string Scheme = "scip-typescript";

    private readonly string _root = Normalize(Path.GetFullPath(projectRoot));
    private readonly Dictionary<string, Symbol?> _directories = new(StringComparer.Ordinal);

    private static string Normalize(string path) => path.Replace('\\', '/').TrimEnd('/');

    /// <summary>The symbol of the file at <paramref name="relativePath"/> (project-relative, forward slashes).</summary>
    public Symbol FileSymbol(string relativePath)
    {
        var full = Normalize(Path.GetFullPath(Path.Combine(_root, relativePath)));
        var slash = full.LastIndexOf('/');
        var directory = slash <= 0 ? "/" : full[..slash];
        var owner = Directory(directory) ?? Anonymous();
        return With(owner, full[(slash + 1)..], Suffix.Namespace);
    }

    public static string Format(Symbol owner, params ReadOnlySpan<(string Name, Suffix Suffix)> descriptors)
    {
        var symbol = owner.Clone();
        foreach (var (name, suffix) in descriptors)
        {
            symbol.Descriptors.Add(new SymbolDescriptor { Name = name, Suffix = suffix });
        }

        return SymbolFormatter.Verbose.Format(symbol);
    }

    /// <summary>The symbol of a container member, or null when the TypeScript indexer gives it a local symbol.</summary>
    public static string? MemberSymbol(Symbol file, string? className, ScriptMember member) => member.Shape switch
    {
        MemberShape.ClassMethod when className is not null => Format(file, (className, Suffix.Type), (member.Name, Suffix.Method)),
        MemberShape.ClassField when className is not null => Format(file, (className, Suffix.Type), (member.Name, Suffix.Term)),
        MemberShape.Property when className is null && member.Counter >= 0 => Format(file, (member.RawName + member.Counter.ToString(System.Globalization.CultureInfo.InvariantCulture), Suffix.Meta)),
        _ => null,
    };

    private static Symbol Package(string name, string version) => new()
    {
        Scheme = Scheme,
        Package = new Package { Manager = "npm", Name = name.Length == 0 ? "." : name, Version = version.Length == 0 ? "." : version },
    };

    private static Symbol Anonymous() => Package(".", ".");

    private static Symbol With(Symbol owner, string name, Suffix suffix)
    {
        var s = owner.Clone();
        s.Descriptors.Add(new SymbolDescriptor { Name = name, Suffix = suffix });
        return s;
    }

    /// <summary>Port of <c>Packages.DirectorySymbol</c> (iterative): null means "no package" (outside the project, no package.json).</summary>
    private Symbol? Directory(string directory)
    {
        var chain = new List<string>();
        Symbol? result = null;
        var resolved = false;
        var dir = directory;
        for (var guard = 0; guard < 256; guard++)
        {
            if (_directories.TryGetValue(dir, out var cached))
            {
                result = cached;
                resolved = true;
                break;
            }

            if (ReadPackage(dir) is { } package)
            {
                _directories[dir] = package;
                result = package;
                resolved = true;
                break;
            }

            if (dir == _root)
            {
                _directories[dir] = Anonymous();
                result = _directories[dir];
                resolved = true;
                break;
            }

            var slash = dir.LastIndexOf('/');
            var parent = slash <= 0 ? "/" : dir[..slash];
            if (parent == dir || dir == "/")
            {
                _directories[dir] = null;
                resolved = true;
                break;
            }

            chain.Add(dir);
            dir = parent;
        }

        if (!resolved)
        {
            return null;
        }

        for (var i = chain.Count - 1; i >= 0; i--)
        {
            var d = chain[i];
            result = result is null ? null : With(result, d[(d.LastIndexOf('/') + 1)..], Suffix.Namespace);
            _directories[d] = result;
        }

        return result;
    }

    private static Symbol? ReadPackage(string directory)
    {
        var path = directory.TrimEnd('/') + "/package.json";
        try
        {
            if (!File.Exists(path))
            {
                return null;
            }

            using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("name", out var n) || n.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            var version = root.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "HEAD";
            return Package(n.GetString()!, version);
        }
        catch (JsonException)
        {
            return Anonymous();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
