namespace ScipSharp.Indexer.Ui5.App;

/// <summary>
/// Maps UI5 names (controls, modules) to the library that ships them, so that <c>sap.m.Button</c> becomes a symbol of
/// package <c>sap.m</c> and <c>sap.ui.core.mvc.View</c> one of <c>sap.ui.core</c>. The list covers the OpenUI5 and SAPUI5
/// libraries; libraries named in <c>sap.ui5/dependencies/libs</c> are added per project.
/// </summary>
internal sealed class Ui5Libraries
{
    private static readonly string[] Known =
    [
        "sap.m", "sap.ui.core", "sap.ui.layout", "sap.ui.table", "sap.ui.unified", "sap.ui.commons", "sap.ui.ux3", "sap.ui.suite",
        "sap.f", "sap.uxap", "sap.tnt", "sap.ui.comp", "sap.ui.mdc", "sap.ui.fl", "sap.ui.integration", "sap.ui.codeeditor",
        "sap.ui.richtexteditor", "sap.ui.support", "sap.ui.dt", "sap.ui.rta", "sap.ui.export", "sap.ui.vk", "sap.ui.vbm",
        "sap.ui.webc.main", "sap.ui.webc.fiori", "sap.ui.webc.common", "sap.ui.testrecorder", "sap.ui.documentation",
        "sap.ui.generic.app", "sap.ui.generic.template", "sap.ui.mdc", "sap.ushell", "sap.suite.ui.commons",
        "sap.suite.ui.microchart", "sap.suite.ui.generic.template", "sap.suite.ui.commons.collaboration", "sap.viz", "sap.gantt",
        "sap.fe.core", "sap.fe.macros", "sap.fe.templates", "sap.fe.navigation", "sap.fe.placeholder", "sap.fe.plugins",
        "sap.fe.test", "sap.fe.controls", "sap.fe.base", "sap.fe.ariba", "sap.fe.tools", "sap.collaboration", "sap.chart",
        "sap.ovp", "sap.ndc", "sap.me", "sap.makit", "sap.landvisz", "sap.apf", "sap.ca.ui", "sap.insights", "sap.cards.ap",
        "sap.esh.search.ui", "sap.zen.commons", "sap.zen.crosstab", "sap.zen.dsh", "sap.uiext.inbox", "sap.rules.ui",
        "sap.feedback.ui", "sap.ui.layout.form", "sap.ui.mdc.field", "sap.ui.unified.calendar",
    ];

    private readonly HashSet<string> _libraries = new(StringComparer.Ordinal);

    public Ui5Libraries()
    {
        foreach (var l in Known)
        {
            _libraries.Add(l);
        }

        // Namespaces that live inside a library but share its prefix with another one.
        _libraries.Remove("sap.ui.layout.form");
        _libraries.Remove("sap.ui.mdc.field");
        _libraries.Remove("sap.ui.unified.calendar");
    }

    public void Add(string library)
    {
        if (library.Length > 0)
        {
            _libraries.Add(library);
        }
    }

    public bool IsLibrary(string name) => _libraries.Contains(name);

    /// <summary>
    /// The library of a dotted UI5 name (<c>sap.m.Button</c> → <c>sap.m</c>): the longest known library prefix; otherwise
    /// <c>sap.ui.core</c> for <c>sap.ui.*</c> and <c>sap.base.*</c> (modules of the core library), else the first two
    /// segments of <c>sap.*</c> names, else the namespace (all but the last segment).
    /// </summary>
    public string LibraryOf(string dottedName)
    {
        var best = "";
        var i = dottedName.Length;
        while (i > 0)
        {
            var prefix = dottedName[..i];
            if (_libraries.Contains(prefix))
            {
                best = prefix;
                break;
            }

            i = dottedName.LastIndexOf('.', i - 1);
        }

        if (best.Length > 0)
        {
            return best;
        }

        if (dottedName.StartsWith("sap.ui.", StringComparison.Ordinal) || dottedName.StartsWith("sap.base.", StringComparison.Ordinal))
        {
            return "sap.ui.core";
        }

        var parts = dottedName.Split('.');
        if (parts.Length > 2 && parts[0] == "sap")
        {
            return parts[0] + "." + parts[1];
        }

        var last = dottedName.LastIndexOf('.');
        return last > 0 ? dottedName[..last] : dottedName;
    }
}
