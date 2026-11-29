using ScipSharp.Indexer.Ui5.App;
using ScipSharp.Indexer.Ui5.Xml;

namespace ScipSharp.Indexer.Ui5.Views;

/// <summary>A UI5 XML view or fragment, with the facts other documents resolve against (name, controller, ids, used fragments).</summary>
internal sealed class ViewFile
{
    public const string CoreNamespace = "sap.ui.core";
    public const string MvcNamespace = "sap.ui.core.mvc";
    public const string CustomDataNamespace = "http://schemas.sap.com/sapui5/extension/sap.ui.core.CustomData/1";
    public const string TemplateNamespace = "http://schemas.sap.com/sapui5/preprocessorextension/sap.ui.core.template/1";

    private ViewFile(string relativePath, string text, XmlElement root, ArtefactKind kind, string name, AppInfo app)
    {
        RelativePath = relativePath;
        Text = text;
        Root = root;
        Kind = kind;
        Name = name;
        App = app;
    }

    public string RelativePath { get; }

    public string Text { get; }

    public XmlElement Root { get; }

    public ArtefactKind Kind { get; }

    /// <summary>Module name: <c>&lt;component id&gt;.view.App</c>.</summary>
    public string Name { get; }

    public AppInfo App { get; }

    public string? ControllerName { get; private set; }

    public HashSet<string> Ids { get; } = new(StringComparer.Ordinal);

    public HashSet<string> UsedFragments { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Loads <paramref name="text"/> as a view (<c>*.view.xml</c>, or a root <c>mvc:View</c>) or fragment
    /// (<c>*.fragment.xml</c>, or a root <c>core:FragmentDefinition</c>); null for other XML.
    /// </summary>
    public static ViewFile? TryLoad(string relativePath, string text, XmlDocument xml, AppInfo app)
    {
        if (xml.Root is not { } root)
        {
            return null;
        }

        var fileName = relativePath[(relativePath.LastIndexOf('/') + 1)..];
        ArtefactKind kind;
        string suffix;
        if (fileName.EndsWith(".view.xml", StringComparison.OrdinalIgnoreCase))
        {
            (kind, suffix) = (ArtefactKind.View, ".view.xml");
        }
        else if (fileName.EndsWith(".fragment.xml", StringComparison.OrdinalIgnoreCase))
        {
            (kind, suffix) = (ArtefactKind.Fragment, ".fragment.xml");
        }
        else if (root.NamespaceUri == MvcNamespace && root.LocalName == "View")
        {
            (kind, suffix) = (ArtefactKind.View, ".xml");
        }
        else if (root.NamespaceUri == CoreNamespace && root.LocalName == "FragmentDefinition")
        {
            (kind, suffix) = (ArtefactKind.Fragment, ".xml");
        }
        else
        {
            return null;
        }

        var name = app.ModuleName(app.RelativeToRoot(relativePath) ?? relativePath, suffix);
        var view = new ViewFile(relativePath, text, root, kind, name, app);
        view.Scan();
        return view;
    }

    private void Scan()
    {
        if (Kind == ArtefactKind.View && Root.Value("controllerName") is { Length: > 0 } controller)
        {
            ControllerName = controller.Trim();
        }

        foreach (var e in Root.DescendantsAndSelf())
        {
            if (!IsUi5Namespace(e.NamespaceUri))
            {
                continue;
            }

            if (e.Value("id") is { Length: > 0 } id && !id.Contains('{', StringComparison.Ordinal))
            {
                Ids.Add(id);
            }

            if (e.NamespaceUri == CoreNamespace && e.LocalName == "Fragment" && e.Value("fragmentName") is { Length: > 0 } fragment)
            {
                UsedFragments.Add(fragment.Trim());
            }
        }
    }

    /// <summary>XML namespaces that UI5 maps to library/module namespaces (<c>sap.m</c>, <c>my.app.control</c>).</summary>
    public static bool IsUi5Namespace(string uri)
    {
        if (uri.Length == 0 || !JsIdentStart(uri[0]))
        {
            return false;
        }

        var segmentStart = true;
        foreach (var c in uri)
        {
            if (c == '.')
            {
                if (segmentStart)
                {
                    return false;
                }

                segmentStart = true;
                continue;
            }

            if (segmentStart ? !JsIdentStart(c) : !(JsIdentStart(c) || char.IsDigit(c)))
            {
                return false;
            }

            segmentStart = false;
        }

        return !segmentStart;
    }

    private static bool JsIdentStart(char c) => char.IsLetter(c) || c is '_' or '$';
}
