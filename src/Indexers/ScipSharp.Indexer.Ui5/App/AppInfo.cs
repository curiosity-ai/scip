using ScipSharp.Indexer.Ui5.Json;
using ScipSharp.Indexer.Ui5.Text;

namespace ScipSharp.Indexer.Ui5.App;

/// <summary>A <c>sap.app/dataSources</c> entry.</summary>
internal sealed record DataSourceInfo(string Name, string Type, string? Uri, string? ODataVersion, IReadOnlyList<string> Annotations)
{
    /// <summary>Project-relative path of the local metadata (or annotation) document, if found.</summary>
    public string? LocalFile { get; set; }
}

/// <summary>A <c>sap.ui5/models</c> entry.</summary>
internal sealed record ModelInfo(string Name, string? DataSource, string? Type, string? BundleName, bool Declared = true)
{
    public bool IsResourceModel => BundleName is not null || Type == "sap.ui.model.resource.ResourceModel";
}

/// <summary>
/// One UI5 application (component): the directory of its <c>manifest.json</c>, the component id (<c>sap.app/id</c>,
/// which is also the module namespace of everything below the directory) and the descriptor parts the indexers resolve
/// names against (models, data sources, routes, targets, commands, i18n bundle).
/// </summary>
internal sealed class AppInfo
{
    public required string Id { get; init; }

    public required string Version { get; init; }

    /// <summary>Project-relative directory of the component (forward slashes, empty for the project root).</summary>
    public required string RootDirectory { get; init; }

    public string? ManifestPath { get; init; }

    public JsonNode? Manifest { get; init; }

    public SourceText? ManifestSource { get; init; }

    public ScipPackage Package => ScipPackage.Ui5(Id.Length > 0 ? Id : DefaultPackageName, Version);

    /// <summary>Module path of the component namespace (<c>ui5/tutorial/walkthrough</c>).</summary>
    public string ModuleRoot => Symbols.ToModulePath(Id);

    /// <summary>The module name of the <c>sap.app/i18n</c> bundle (default <c>&lt;id&gt;.i18n.i18n</c>).</summary>
    public string I18nBundle { get; set; } = "";

    public Dictionary<string, DataSourceInfo> DataSources { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, ModelInfo> Models { get; } = new(StringComparer.Ordinal);

    public HashSet<string> Routes { get; } = new(StringComparer.Ordinal);

    public HashSet<string> Targets { get; } = new(StringComparer.Ordinal);

    public HashSet<string> Commands { get; } = new(StringComparer.Ordinal);

    public string? RootView { get; set; }

    /// <summary>The module name of a file below the component directory: <c>view/App.view.xml</c> → <c>&lt;id&gt;.view.App</c>.</summary>
    public string ModuleName(string relativeToRoot, string stripSuffix)
    {
        var path = relativeToRoot;
        if (stripSuffix.Length > 0 && path.EndsWith(stripSuffix, StringComparison.OrdinalIgnoreCase))
        {
            path = path[..^stripSuffix.Length];
        }

        var dotted = path.Replace('/', '.');
        return Id.Length == 0 ? dotted : Id + "." + dotted;
    }

    /// <summary>The path of <paramref name="projectRelativePath"/> relative to the component directory, or null if outside.</summary>
    public string? RelativeToRoot(string projectRelativePath)
    {
        if (RootDirectory.Length == 0)
        {
            return projectRelativePath;
        }

        return projectRelativePath.StartsWith(RootDirectory + "/", StringComparison.Ordinal) ? projectRelativePath[(RootDirectory.Length + 1)..] : null;
    }

    /// <summary>The project-relative path for a manifest-relative URI (<c>localService/metadata.xml</c>), or null for absolute URIs.</summary>
    public string? ResolveUri(string? uri)
    {
        if (string.IsNullOrWhiteSpace(uri) || uri.StartsWith('/') || uri.Contains("://", StringComparison.Ordinal))
        {
            return null;
        }

        var parts = new List<string>(RootDirectory.Length == 0 ? [] : RootDirectory.Split('/'));
        foreach (var segment in uri.Split('/'))
        {
            if (segment is "" or ".")
            {
                continue;
            }

            if (segment == "..")
            {
                if (parts.Count == 0)
                {
                    return null;
                }

                parts.RemoveAt(parts.Count - 1);
            }
            else
            {
                parts.Add(segment);
            }
        }

        return string.Join('/', parts);
    }

    /// <summary>The model a binding without model name (or with <paramref name="name"/>) uses.</summary>
    public ModelInfo? Model(string? name) => Models.GetValueOrDefault(name ?? "");

    /// <summary>Reads the descriptor parts the indexers need.</summary>
    public static AppInfo FromManifest(string manifestPath, string text, string fallbackId, string defaultVersion, Func<string, bool> fileExists)
    {
        var json = JsonParser.Parse(text);
        var root = json as JsonObject;
        var sapApp = root?["sap.app"] as JsonObject;
        var id = (sapApp?["id"] as JsonString)?.Value is { Length: > 0 } i ? i : fallbackId;
        var version = ((sapApp?["applicationVersion"] as JsonObject)?["version"] as JsonString)?.Value is { Length: > 0 } v ? v : defaultVersion;
        var dir = manifestPath.Contains('/', StringComparison.Ordinal) ? manifestPath[..manifestPath.LastIndexOf('/')] : "";
        var app = new AppInfo
        {
            Id = id,
            Version = version,
            RootDirectory = dir,
            ManifestPath = manifestPath,
            Manifest = json,
            ManifestSource = new SourceText(text),
        };
        app.I18nBundle = app.BundleFromI18nSetting(sapApp?["i18n"]) ?? app.ModuleName("i18n/i18n.properties", ".properties");

        if (sapApp?["dataSources"] is JsonObject dataSources)
        {
            foreach (var m in dataSources.Members)
            {
                if (m.Value is not JsonObject ds)
                {
                    continue;
                }

                var settings = ds["settings"] as JsonObject;
                var annotations = (settings?["annotations"] as JsonArray)?.Items.OfType<JsonString>().Select(s => s.Value).ToList() ?? [];
                var info = new DataSourceInfo(
                    m.Key.Value,
                    (ds["type"] as JsonString)?.Value ?? "OData",
                    (ds["uri"] as JsonString)?.Value,
                    (settings?["odataVersion"] as JsonString)?.Value,
                    annotations);
                var candidates = new List<string?>
                {
                    app.ResolveUri((settings?["localUri"] as JsonString)?.Value),
                    app.ResolveUri(info.Uri),
                };
                if (info.Type == "OData")
                {
                    candidates.Add(app.ResolveUri($"localService/{info.Name}/metadata.xml"));
                    candidates.Add(app.ResolveUri("localService/metadata.xml"));
                }

                info.LocalFile = candidates.FirstOrDefault(c => c is not null && c.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) && fileExists(c));
                app.DataSources[info.Name] = info;
            }
        }

        var sapUi5 = root?["sap.ui5"] as JsonObject;
        if (sapUi5?["models"] is JsonObject models)
        {
            foreach (var m in models.Members)
            {
                if (m.Value is not JsonObject model)
                {
                    continue;
                }

                var settings = model["settings"] as JsonObject;
                var type = (model["type"] as JsonString)?.Value;
                var bundle = (settings?["bundleName"] as JsonString)?.Value;
                if (bundle is null && (settings?["bundleUrl"] as JsonString ?? model["uri"] as JsonString) is { } url && url.Value.EndsWith(".properties", StringComparison.OrdinalIgnoreCase))
                {
                    bundle = app.ModuleName(url.Value.TrimStart('.', '/'), ".properties");
                }

                if (bundle is null && type == "sap.ui.model.resource.ResourceModel")
                {
                    bundle = app.I18nBundle;
                }

                app.Models[m.Key.Value] = new ModelInfo(m.Key.Value, (model["dataSource"] as JsonString)?.Value, type, bundle);
            }
        }

        if (!app.Models.ContainsKey("i18n"))
        {
            app.Models["i18n"] = new ModelInfo("i18n", null, "sap.ui.model.resource.ResourceModel", app.I18nBundle, Declared: false);
        }

        app.RootView = sapUi5?["rootView"] switch
        {
            JsonString s => s.Value,
            JsonObject o => (o["viewName"] as JsonString)?.Value,
            _ => null,
        };
        if (sapUi5?["routing"] is JsonObject routing)
        {
            switch (routing["routes"])
            {
                case JsonArray routes:
                    foreach (var r in routes.Items.OfType<JsonObject>())
                    {
                        if (r["name"] is JsonString n)
                        {
                            app.Routes.Add(n.Value);
                        }
                    }

                    break;
                case JsonObject routes:
                    foreach (var r in routes.Members)
                    {
                        app.Routes.Add((r.Value as JsonObject)?["name"] is JsonString n ? n.Value : r.Key.Value);
                    }

                    break;
            }

            if (routing["targets"] is JsonObject targets)
            {
                foreach (var t in targets.Members)
                {
                    app.Targets.Add(t.Key.Value);
                }
            }
        }

        if (sapUi5?["commands"] is JsonObject commands)
        {
            foreach (var c in commands.Members)
            {
                app.Commands.Add(c.Key.Value);
            }
        }

        return app;
    }

    /// <summary>A pseudo component for files that no manifest covers: module names are project-relative paths.</summary>
    public static AppInfo Default(string packageName, string version) => new() { Id = "", Version = version, RootDirectory = "", DefaultPackageName = packageName };

    /// <summary>Package name used when <see cref="Id"/> is empty.</summary>
    public string DefaultPackageName { get; init; } = "";

    private string? BundleFromI18nSetting(JsonNode? node) => node switch
    {
        JsonString s when s.Value.EndsWith(".properties", StringComparison.OrdinalIgnoreCase) => ModuleName(s.Value.TrimStart('.', '/'), ".properties"),
        JsonObject o when o["bundleName"] is JsonString bn => bn.Value,
        JsonObject o when o["bundleUrl"] is JsonString bu && bu.Value.EndsWith(".properties", StringComparison.OrdinalIgnoreCase) => ModuleName(bu.Value.TrimStart('.', '/'), ".properties"),
        _ => null,
    };
}
