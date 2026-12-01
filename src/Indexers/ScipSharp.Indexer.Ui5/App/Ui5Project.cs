using ScipSharp.Indexer.Ui5.Controls;
using ScipSharp.Indexer.Ui5.OData;
using ScipSharp.Indexer.Ui5.Scripts;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5.App;

/// <summary>What kind of UI5 artefact a module name denotes.</summary>
internal enum ArtefactKind
{
    View,
    Fragment,
    Controller,
    Module,
}

/// <summary>
/// Everything the document indexers resolve names against: the components (apps), the UI5 libraries, the OData model,
/// and the views, fragments, controllers and JavaScript modules found in the project.
/// </summary>
internal sealed class Ui5Project(string packageName, string packageVersion)
{
    private readonly List<AppInfo> _appsByIdLength = [];

    public Ui5Libraries Libraries { get; } = new();

    /// <summary>Control metadata: the embedded OpenUI5 libraries plus the project's custom controls.</summary>
    public Ui5ClassRegistry Controls { get; } = new(Ui5Metadata.Default);

    /// <summary>Predicts the TypeScript indexer's symbols of scripts (null: linking disabled).</summary>
    public TypeScriptSymbols? TypeScript { get; set; }

    /// <summary>(module name, member) → the TypeScript indexer's symbol of that controller/module member.</summary>
    public Dictionary<(string Module, string Member), string> LinkedMembers { get; } = [];

    public EdmRegistry Edm { get; } = new();

    public List<AppInfo> Apps { get; } = [];

    /// <summary>The pseudo component of files that no manifest covers.</summary>
    public AppInfo DefaultApp { get; } = AppInfo.Default(packageName, packageVersion);

    /// <summary>Project-relative path → EDMX document.</summary>
    public Dictionary<string, EdmxDocument> Edmx { get; } = new(StringComparer.Ordinal);

    /// <summary>Module name → kind for views, fragments, controllers and script modules found in the project.</summary>
    public Dictionary<string, ArtefactKind> Artefacts { get; } = new(StringComparer.Ordinal);

    /// <summary>View or fragment module name → element ids defined in it.</summary>
    public Dictionary<string, HashSet<string>> Ids { get; } = new(StringComparer.Ordinal);

    /// <summary>View module name → its controller (<c>controllerName</c>).</summary>
    public Dictionary<string, string> ViewControllers { get; } = new(StringComparer.Ordinal);

    /// <summary>Fragment module name → controllers of the views (or controllers) that use it.</summary>
    public Dictionary<string, HashSet<string>> FragmentOwners { get; } = new(StringComparer.Ordinal);

    /// <summary>Controller module name → methods found in its source (cheap scan).</summary>
    public Dictionary<string, HashSet<string>> ModuleMembers { get; } = new(StringComparer.Ordinal);

    /// <summary>i18n bundle module name → keys.</summary>
    public Dictionary<string, HashSet<string>> I18nKeys { get; } = new(StringComparer.Ordinal);

    public void AddApp(AppInfo app)
    {
        Apps.Add(app);
        _appsByIdLength.Add(app);
        _appsByIdLength.Sort((a, b) => b.Id.Length.CompareTo(a.Id.Length));
    }

    /// <summary>The component whose directory contains <paramref name="relativePath"/> (the deepest one), or the default.</summary>
    public AppInfo AppOf(string relativePath)
    {
        AppInfo? best = null;
        foreach (var app in Apps)
        {
            if (app.RelativeToRoot(relativePath) is not null && (best is null || app.RootDirectory.Length > best.RootDirectory.Length))
            {
                best = app;
            }
        }

        return best ?? DefaultApp;
    }

    /// <summary>
    /// The package of a dotted UI5 name: the component whose id prefixes it, else the UI5 library (for <c>sap.*</c> and
    /// for names in namespaces of declared libraries), else the current component for the default (manifest-less) one,
    /// else the name's namespace as a library.
    /// </summary>
    public ScipPackage PackageFor(string dottedName, AppInfo? current)
    {
        foreach (var app in _appsByIdLength)
        {
            if (app.Id.Length > 0 && (dottedName == app.Id || dottedName.StartsWith(app.Id + ".", StringComparison.Ordinal)))
            {
                return app.Package;
            }
        }

        if (dottedName.StartsWith("sap.", StringComparison.Ordinal))
        {
            return ScipPackage.Ui5(Libraries.LibraryOf(dottedName));
        }

        if (current is not null && (current.Id.Length == 0 || Artefacts.ContainsKey(dottedName)))
        {
            return current.Package;
        }

        return ScipPackage.Ui5(Libraries.LibraryOf(dottedName));
    }

    /// <summary>The symbol of a module (control class, controller, view, fragment, JS module) given by dotted or slashed name.</summary>
    public string ModuleSymbol(string name, AppInfo? current, string typeSuffix = "")
    {
        var dotted = name.Replace('/', '.');
        return Symbols.Format(PackageFor(dotted, current), Symbols.Module(Symbols.ToModulePath(dotted), typeSuffix));
    }

    public string ViewSymbol(string viewName, AppInfo? current) => ModuleSymbol(viewName, current, ".view");

    public string FragmentSymbol(string fragmentName, AppInfo? current) => ModuleSymbol(fragmentName, current, ".fragment");

    /// <summary>
    /// The symbol of a member of a project controller or module (<c>my.app.controller.Main</c> + <c>onPress</c>): the
    /// TypeScript indexer's symbol when the script's member has a predictable one, else this indexer's
    /// <c>my/app/controller/Main#onPress().</c>.
    /// </summary>
    public string ScriptMemberSymbol(string module, string member, Suffix suffix, AppInfo? current)
    {
        var dotted = module.Replace('/', '.');
        return LinkedMembers.TryGetValue((dotted, member), out var linked) ? linked : MemberSymbol(ModuleSymbol(dotted, current), member, suffix);
    }

    public static Kind MemberKindOf(MemberKind kind) => kind switch
    {
        MemberKind.Event => Kind.Event,
        MemberKind.Aggregation or MemberKind.Association => Kind.Field,
        _ => Kind.Property,
    };

    /// <summary>A member of a module (<c>Button#press.</c>, <c>Controller#onPress().</c>).</summary>
    public static string MemberSymbol(string moduleSymbol, string member, Suffix suffix) => Symbols.Append(moduleSymbol, (member, suffix));

    /// <summary>The component class of an app: <c>&lt;id path&gt;/Component#</c>.</summary>
    public static string ComponentSymbol(AppInfo app) => Symbols.Format(app.Package, Symbols.Module((app.Id.Length > 0 ? app.ModuleRoot + "/" : "") + "Component"));

    /// <summary>A descriptor entry of an app: <c>Component#routes.detail.</c>, <c>Component#models.invoice.</c>, ...</summary>
    public static string DescriptorSymbol(AppInfo app, string section, string name) => Symbols.Append(ComponentSymbol(app), (section, Suffix.Term), (name, Suffix.Term));

    /// <summary>An i18n text key of a resource bundle: <c>&lt;bundle path&gt;#key.</c>.</summary>
    public string I18nSymbol(string bundle, string key, AppInfo? current) => Symbols.Append(ModuleSymbol(bundle, current), (key, Suffix.Term));

    /// <summary>The metadata document of the OData model <paramref name="modelName"/> of <paramref name="app"/>, if it is in the project.</summary>
    public EdmxDocument? ServiceOf(AppInfo app, string? modelName)
    {
        if (app.Model(modelName) is not { DataSource: { } dsName } || !app.DataSources.TryGetValue(dsName, out var ds) || ds.LocalFile is null)
        {
            return null;
        }

        return Edmx.GetValueOrDefault(ds.LocalFile);
    }

    public string ArtefactSymbol(string name, ArtefactKind kind, AppInfo? current) => kind switch
    {
        ArtefactKind.View => ViewSymbol(name, current),
        ArtefactKind.Fragment => FragmentSymbol(name, current),
        _ => ModuleSymbol(name, current),
    };
}
