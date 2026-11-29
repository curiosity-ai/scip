using System.Text.Json;

namespace ScipSharp.Indexer.Cap.Model;

/// <summary>An npm package that owns model files. <see cref="Version"/> is empty when unknown.</summary>
/// <param name="Name">The <c>package.json</c> name (or a directory name).</param>
/// <param name="Version">The <c>package.json</c> version.</param>
/// <param name="Directory">The package directory (null for virtual packages).</param>
public sealed record PackageInfo(string Name, string Version, string? Directory)
{
    public const string CdsPackage = "@sap/cds";
}

/// <summary>Finds the package of a file and resolves npm package names to directories (workspaces and node_modules).</summary>
internal sealed class PackageRegistry
{
    private readonly string _root;
    private readonly Dictionary<string, PackageInfo?> _byDirectory = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _workspaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, PackageInfo> _virtual = new(StringComparer.Ordinal);

    public PackageRegistry(string root, PackageInfo rootPackage)
    {
        _root = root;
        RootPackage = rootPackage;
    }

    public PackageInfo RootPackage { get; }

    /// <summary>Records a package directory found in the project (an npm workspace).</summary>
    public void AddWorkspace(string directory)
    {
        if (Read(directory) is { } info && !_workspaces.ContainsKey(info.Name))
        {
            _workspaces[info.Name] = directory;
        }
    }

    /// <summary>The package owning <paramref name="file"/>: the nearest <c>package.json</c> at or below the project root,
    /// or inside <c>node_modules</c>.</summary>
    public PackageInfo PackageOf(string file)
    {
        var dir = Path.GetDirectoryName(file);
        while (dir is not null)
        {
            if (_byDirectory.TryGetValue(dir, out var cached))
            {
                if (cached is not null)
                {
                    return cached;
                }
            }
            else
            {
                var info = string.Equals(dir, _root, StringComparison.Ordinal) ? RootPackage : Read(dir);
                _byDirectory[dir] = info;
                if (info is not null)
                {
                    return info;
                }
            }

            if (string.Equals(dir, _root, StringComparison.Ordinal))
            {
                return RootPackage;
            }

            dir = Path.GetDirectoryName(dir);
        }

        return RootPackage;
    }

    public PackageInfo Virtual(string name, string version = "")
    {
        if (!_virtual.TryGetValue(name, out var info))
        {
            _virtual[name] = info = new PackageInfo(name, version, null);
        }

        return info;
    }

    /// <summary>Resolves an npm package name to its directory: a workspace of the project, else the nearest node_modules.</summary>
    public string? FindPackageDirectory(string name, string fromDirectory, bool allowNodeModules)
    {
        if (_workspaces.TryGetValue(name, out var ws))
        {
            return ws;
        }

        if (!allowNodeModules)
        {
            return null;
        }

        for (var dir = fromDirectory; dir is not null; dir = Path.GetDirectoryName(dir))
        {
            var candidate = Path.Combine(dir, "node_modules", name.Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Reads <c>package.json</c> in <paramref name="directory"/>, if any.</summary>
    public static PackageInfo? Read(string directory)
    {
        var path = Path.Combine(directory, "package.json");
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            var name = doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                ? n.GetString()
                : null;
            var version = doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString()
                : null;
            if (IsDeployer(doc.RootElement))
            {
                // db/package.json of SAP HANA projects configures the HDI deployer; its files belong to the app.
                return null;
            }
            return new PackageInfo(string.IsNullOrWhiteSpace(name) ? Path.GetFileName(directory) : name!, version ?? "", directory);
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            return new PackageInfo(Path.GetFileName(directory), "", directory);
        }
    }

    private static bool IsDeployer(JsonElement root)
    {
        foreach (var section in new[] { "dependencies", "devDependencies" })
        {
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty(section, out var deps) && deps.ValueKind == JsonValueKind.Object
                && deps.TryGetProperty("@sap/hdi-deploy", out _))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The <c>cds.requires.*.model</c> entries and <c>cds.folders</c> of a package.json.</summary>
    public static (List<string> Models, List<string> Folders) ReadCdsConfig(string directory)
    {
        var models = new List<string>();
        var folders = new List<string>();
        var path = Path.Combine(directory, "package.json");
        if (!File.Exists(path))
        {
            return (models, folders);
        }

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("cds", out var cds) || cds.ValueKind != JsonValueKind.Object)
            {
                return (models, folders);
            }

            if (cds.TryGetProperty("requires", out var requires) && requires.ValueKind == JsonValueKind.Object)
            {
                foreach (var req in requires.EnumerateObject())
                {
                    CollectModels(req.Value, models, 0);
                }
            }

            if (cds.TryGetProperty("folders", out var f) && f.ValueKind == JsonValueKind.Object)
            {
                foreach (var folder in f.EnumerateObject())
                {
                    if (folder.Value.ValueKind == JsonValueKind.String)
                    {
                        folders.Add(folder.Value.GetString()!);
                    }
                }
            }
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
        }

        return (models, folders);
    }

    private static void CollectModels(JsonElement e, List<string> models, int depth)
    {
        if (depth > 4 || e.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var p in e.EnumerateObject())
        {
            if (p.Name == "model")
            {
                if (p.Value.ValueKind == JsonValueKind.String)
                {
                    models.Add(p.Value.GetString()!);
                }
                else if (p.Value.ValueKind == JsonValueKind.Array)
                {
                    models.AddRange(p.Value.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!));
                }
            }
            else if (p.Name.StartsWith('['))
            {
                CollectModels(p.Value, models, depth + 1);
            }
        }
    }
}
