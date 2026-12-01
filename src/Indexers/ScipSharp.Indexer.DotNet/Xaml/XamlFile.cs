namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>A XAML file of a project: its parse, its <c>x:Class</c> and the dialect it is written in.</summary>
internal sealed class XamlFile
{
    private XamlFile(string path, XamlDocument document)
    {
        Path = path;
        Document = document;
        var root = document.Root;
        if (root is null)
        {
            return;
        }

        foreach (var attribute in root.Attributes)
        {
            if (attribute.Name.Prefix == "xmlns" || (attribute.Name.Prefix.Length == 0 && attribute.Name.LocalName == "xmlns"))
            {
                var uri = attribute.Value.Trim();
                RootNamespaces.Add(uri);
                if (XamlFrameworks.IsXamlLanguage(uri) && attribute.Name.Prefix == "xmlns")
                {
                    XPrefix = attribute.Name.LocalName;
                }
            }
        }

        if (XPrefix is not null && root.Attribute(XPrefix, "Class") is { } classAttribute && classAttribute.Value.Trim().Length > 0)
        {
            ClassAttribute = classAttribute;
            ClassName = classAttribute.Value.Trim();
        }
    }

    public string Path { get; }

    public XamlDocument Document { get; }

    /// <summary>The URIs the root element declares.</summary>
    public HashSet<string> RootNamespaces { get; } = new(StringComparer.Ordinal);

    /// <summary>The root's prefix for the XAML language namespace (normally <c>x</c>).</summary>
    public string? XPrefix { get; }

    /// <summary>The <c>x:Class</c> of the root element (the code-behind class, by CLR full name).</summary>
    public string? ClassName { get; }

    public XamlAttribute? ClassAttribute { get; }

    /// <summary>An <c>Application</c> root (App.xaml): its resources are visible to every file of the project.</summary>
    public bool IsApplication => Document.Root?.Name.LocalName == "Application";

    public XamlDialect Dialect { get; set; } = XamlDialect.Wpf;

    public static XamlFile Parse(string path, string text) => new(path, XamlDocument.Parse(text));

    /// <summary>
    /// The dialect from the file alone: Avalonia (<c>.axaml</c> or its URI), MAUI/Xamarin.Forms (their URIs), WinUI for a
    /// presentation-URI file that uses <c>using:</c> namespaces or <c>x:Bind</c> (WPF has neither); null when undecided.
    /// </summary>
    public XamlDialect? ContentDialect()
    {
        if (Path.EndsWith(".axaml", StringComparison.OrdinalIgnoreCase) || RootNamespaces.Contains(XamlFrameworks.Avalonia))
        {
            return XamlDialect.Avalonia;
        }

        if (RootNamespaces.Contains(XamlFrameworks.Maui) || RootNamespaces.Contains(XamlFrameworks.MauiGlobal) || RootNamespaces.Contains(XamlFrameworks.XamarinForms))
        {
            return XamlDialect.Maui;
        }

        if (RootNamespaces.Contains(XamlFrameworks.Presentation)
            && (RootNamespaces.Any(uri => uri.StartsWith("using:", StringComparison.Ordinal))
                || (XPrefix is not null && Document.Text.Contains("{" + XPrefix + ":Bind", StringComparison.Ordinal))))
        {
            return XamlDialect.WinUI;
        }

        return null;
    }
}
