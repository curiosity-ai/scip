using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>
/// What is in scope at an element: <c>xmlns</c> prefixes (and which ones are <c>x:</c> and <c>d:</c>), and the types
/// bindings, <c>x:Bind</c> and setters resolve against.
/// </summary>
internal sealed record XamlScope(
    ImmutableDictionary<string, string> Namespaces,
    XamlType? DataType,
    XamlType? BindType,
    XamlType? TargetType,
    bool InTemplate,
    string? XPrefix,
    string? DesignPrefix);

/// <summary>
/// An element's analysis: its scope, the type it names (the owner type for a property element such as
/// <c>&lt;Grid.RowDefinitions&gt;</c>) and the object type its attributes are members of.
/// </summary>
internal sealed record XamlElementInfo(XamlScope Scope, XamlType? Type, XamlType? ObjectType, bool IsTemplate);

/// <summary>An element with <c>x:Name</c> (or <c>Name</c>); <see cref="GeneratesField"/> when the XAML compiler would generate a field for it.</summary>
internal sealed record XamlNamedElement(XamlElement Element, XamlAttribute Attribute, string Name, XamlType? Type, bool GeneratesField, string? FieldModifier);

/// <summary>
/// The type-level analysis of one XAML file against a compilation: per element, the namespaces in scope, its type and
/// the data/bind/target types; plus the named elements, resource keys and merged dictionaries. Iterative and linear in
/// the number of elements and attributes (scopes are immutable maps shared down the tree), so deep nesting costs neither
/// stack nor quadratic time.
/// </summary>
internal sealed class XamlAnalysis
{
    private XamlAnalysis(XamlFile file, XamlTypeResolver resolver, INamedTypeSymbol? classType)
    {
        File = file;
        Resolver = resolver;
        ClassType = classType;
    }

    public XamlFile File { get; }

    public XamlTypeResolver Resolver { get; }

    /// <summary>The code-behind class named by <c>x:Class</c>, when the project's compilation has it in source.</summary>
    public INamedTypeSymbol? ClassType { get; }

    public Dictionary<XamlElement, XamlElementInfo> Infos { get; } = new(ReferenceEqualityComparer.Instance);

    public List<XamlNamedElement> Names { get; } = [];

    /// <summary>Literal <c>x:Key</c>s defined in the file.</summary>
    public HashSet<string> Keys { get; } = new(StringComparer.Ordinal);

    /// <summary>The <c>Source</c> values of the file's merged dictionaries and includes.</summary>
    public List<string> Sources { get; } = [];

    public static XamlAnalysis Run(XamlFile file, XamlTypeResolver resolver)
    {
        var classType = file.ClassName is { } className ? resolver.FindType(className, resolver.Compilation.AssemblyName) : null;
        if (classType is not null && !SymbolEqualityComparer.Default.Equals(classType.ContainingAssembly, resolver.Compilation.Assembly))
        {
            classType = null;
        }

        var analysis = new XamlAnalysis(file, resolver, classType);
        analysis.Walk();
        return analysis;
    }

    private void Walk()
    {
        var root = File.Document.Root;
        var bindType = ClassType is null ? null : XamlType.Of(ClassType);
        var initial = new XamlScope(ImmutableDictionary<string, string>.Empty.Add("xml", XamlFrameworks.Xml), null, bindType, null, false, null, null);
        var stack = new Stack<(XamlElement Element, XamlScope Parent, XamlType? ParentObject)>();
        for (var i = File.Document.Roots.Count - 1; i >= 0; i--)
        {
            stack.Push((File.Document.Roots[i], initial, null));
        }

        while (stack.Count > 0)
        {
            var (element, parent, parentObject) = stack.Pop();
            var info = Analyze(element, parent, parentObject, ReferenceEquals(element, root));
            Infos[element] = info;
            var childScope = info.IsTemplate && !info.Scope.InTemplate ? info.Scope with { InTemplate = true } : info.Scope;
            for (var i = element.Children.Count - 1; i >= 0; i--)
            {
                stack.Push((element.Children[i], childScope, info.ObjectType));
            }
        }
    }

    private XamlElementInfo Analyze(XamlElement element, XamlScope parent, XamlType? parentObject, bool isRoot)
    {
        var namespaces = WithDeclarations(parent.Namespaces, element);
        var (x, d) = (parent.XPrefix, parent.DesignPrefix);
        if (!ReferenceEquals(namespaces, parent.Namespaces))
        {
            // Only this element's declarations can change which prefixes are x: and d: (no scan of every prefix in scope).
            foreach (var attribute in element.Attributes)
            {
                var declared = attribute.Name.Prefix == "xmlns" ? attribute.Name.LocalName
                    : attribute.Name.Prefix.Length == 0 && attribute.Name.LocalName == "xmlns" ? "" : null;
                if (declared is null)
                {
                    continue;
                }

                var uri = attribute.Value.Trim();
                x = XamlFrameworks.IsXamlLanguage(uri) ? declared : x == declared ? null : x;
                d = uri == XamlFrameworks.Blend ? declared : d == declared ? null : d;
            }
        }

        XamlType? type, objectType;
        var isTemplate = false;
        if (element.IsPropertyElement)
        {
            var dot = element.Name.LocalName.LastIndexOf('.');
            type = ResolveType(namespaces, element.Name.Prefix, element.Name.LocalName[..dot]);
            objectType = parentObject;
        }
        else
        {
            type = ResolveType(namespaces, element.Name.Prefix, element.Name.LocalName);
            objectType = type;
            isTemplate = element.Name.LocalName.EndsWith("Template", StringComparison.Ordinal);
        }

        var dataType = parent.DataType;
        var bindType = parent.BindType;
        var targetType = parent.TargetType;
        string? fieldModifier = null;

        foreach (var attribute in element.Attributes)
        {
            var (prefix, local) = (attribute.Name.Prefix, attribute.Name.LocalName);
            if (x is not null && prefix == x)
            {
                switch (local)
                {
                    case "DataType":
                        if (TypeOfValue(namespaces, attribute.Value) is { } declared)
                        {
                            dataType = bindType = declared;
                        }

                        break;
                    case "Key":
                        if (!attribute.Value.TrimStart().StartsWith('{') && attribute.Value.Trim().Length > 0)
                        {
                            Keys.Add(attribute.Value.Trim());
                        }

                        break;
                    case "FieldModifier":
                        fieldModifier = attribute.Value.Trim();
                        break;
                }
            }
            else if (d is not null && prefix == d && local == "DataContext")
            {
                if (DesignInstanceType(namespaces, attribute.Value) is { } design)
                {
                    dataType = design;
                }
            }
            else if (prefix.Length == 0)
            {
                switch (local)
                {
                    case "TargetType":
                        targetType = TypeOfValue(namespaces, attribute.Value) ?? targetType;
                        break;
                    case "DataType" when isTemplate:
                        dataType = TypeOfValue(namespaces, attribute.Value) ?? dataType;
                        break;
                    case "Selector" when File.Dialect == XamlDialect.Avalonia:
                        foreach (var (qualified, _) in SelectorTypes(attribute.Value, 0))
                        {
                            targetType = ResolveQualified(namespaces, qualified, '|') ?? targetType;
                        }

                        break;
                    case "Source" when IsDictionaryReference(attribute.Value):
                        Sources.Add(attribute.Value.Trim());
                        break;
                }
            }
        }

        // <Design.DataContext> (Avalonia) or <d:DesignProperties.DataContext>: the design-time view model is the child element.
        foreach (var child in element.Children)
        {
            if (child.IsPropertyElement && child.Name.LocalName.EndsWith(".DataContext", StringComparison.Ordinal)
                && (child.Name.LocalName.StartsWith("Design.", StringComparison.Ordinal) || (d is not null && child.Name.Prefix == d))
                && child.Children.Count > 0)
            {
                var model = child.Children[0];
                dataType = ResolveType(WithDeclarations(namespaces, model), model.Name.Prefix, model.Name.LocalName) ?? dataType;
            }
        }

        var scope = new XamlScope(namespaces, dataType, bindType, targetType, parent.InTemplate, x, d);

        if (!element.IsPropertyElement)
        {
            foreach (var attribute in element.Attributes)
            {
                var isName = (x is not null && attribute.Name.Prefix == x && attribute.Name.LocalName == "Name")
                             || (attribute.Name.Prefix.Length == 0 && attribute.Name.LocalName == "Name");
                var name = attribute.Value.Trim();
                if (isName && name.Length > 0 && !name.StartsWith('{'))
                {
                    var generatesField = ClassType is not null && !isRoot && !scope.InTemplate && IsIdentifier(name);
                    Names.Add(new XamlNamedElement(element, attribute, name, type, generatesField, fieldModifier));
                }
            }
        }

        return new XamlElementInfo(scope, type, objectType, isTemplate);
    }

    private static ImmutableDictionary<string, string> WithDeclarations(ImmutableDictionary<string, string> namespaces, XamlElement element)
    {
        foreach (var attribute in element.Attributes)
        {
            if (attribute.Name.Prefix.Length == 0 && attribute.Name.LocalName == "xmlns")
            {
                namespaces = namespaces.SetItem("", attribute.Value.Trim());
            }
            else if (attribute.Name.Prefix == "xmlns")
            {
                namespaces = namespaces.SetItem(attribute.Name.LocalName, attribute.Value.Trim());
            }
        }

        return namespaces;
    }

    private static bool IsDictionaryReference(string value)
    {
        var trimmed = value.Trim();
        return trimmed.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) || trimmed.EndsWith(".axaml", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A type in XAML namespace <paramref name="prefix"/>; the language types of the <c>x:</c> namespace (<c>x:String</c>) map to <c>System</c>.</summary>
    public XamlType? ResolveType(ImmutableDictionary<string, string> namespaces, string prefix, string name, bool fallback = true)
    {
        if (!namespaces.TryGetValue(prefix, out var uri))
        {
            return null;
        }

        if (XamlFrameworks.IsXamlLanguage(uri))
        {
            return name is "String" or "Int16" or "Int32" or "Int64" or "Double" or "Single" or "Boolean" or "Char" or "Byte" or "Decimal" or "Object" or "TimeSpan" or "Uri"
                   && Resolver.FindType("System." + name, null) is { } primitive
                ? XamlType.Of(primitive)
                : null;
        }

        return Resolver.Resolve(uri, name, File.Dialect, fallback);
    }

    /// <summary>A type written as <c>prefix:Name</c> (or <c>prefix|Name</c> in an Avalonia selector).</summary>
    public XamlType? ResolveQualified(ImmutableDictionary<string, string> namespaces, string qualified, char separator = ':')
    {
        var at = qualified.IndexOf(separator);
        return at < 0
            ? ResolveType(namespaces, "", qualified.Trim())
            : ResolveType(namespaces, qualified[..at].Trim(), qualified[(at + 1)..].Trim());
    }

    /// <summary>The type an attribute value names: <c>local:Foo</c> or <c>{x:Type local:Foo}</c>.</summary>
    public XamlType? TypeOfValue(ImmutableDictionary<string, string> namespaces, string value)
    {
        var trimmed = value.Trim();
        if (!trimmed.StartsWith('{'))
        {
            return trimmed.Length > 0 ? ResolveQualified(namespaces, trimmed) : null;
        }

        return MarkupExtension.Parse(trimmed, 0) is { } extension ? TypeOfExtension(namespaces, extension) : null;
    }

    /// <summary>The type of an <c>{x:Type ...}</c> extension; null for any other extension.</summary>
    public XamlType? TypeOfExtension(ImmutableDictionary<string, string> namespaces, MarkupExtension extension) =>
        XamlFrameworks.IsXamlLanguage(namespaces.GetValueOrDefault(extension.TypeName.Prefix))
        && extension.TypeName.LocalName == "Type"
        && (extension.ArgumentOrFirst("TypeName") ?? extension.Argument("Type")) is { Extension: null } argument
            ? ResolveQualified(namespaces, argument.Text)
            : null;

    /// <summary>The type of <c>{d:DesignInstance Type=vm:MainViewModel}</c> (or <c>{d:DesignInstance vm:MainViewModel}</c>).</summary>
    public XamlType? DesignInstanceType(ImmutableDictionary<string, string> namespaces, string value)
    {
        var extension = MarkupExtension.Parse(value.Trim(), 0);
        return extension is null ? null : DesignInstanceType(namespaces, extension);
    }

    public XamlType? DesignInstanceType(ImmutableDictionary<string, string> namespaces, MarkupExtension extension)
    {
        if (extension.TypeName.LocalName != "DesignInstance")
        {
            return null;
        }

        return extension.ArgumentOrFirst("Type") switch
        {
            { Extension: null } text => ResolveQualified(namespaces, text.Text),
            { Extension: { } nested } => TypeOfExtension(namespaces, nested),
            _ => null,
        };
    }

    /// <summary>
    /// The type names in an Avalonia style selector (<c>Button.primary:pointerover /template/ local|Badge#PART_Text</c>), each
    /// with its offset in <paramref name="selector"/> plus <paramref name="offset"/>; classes, names, pseudo-classes and
    /// property matches are skipped.
    /// </summary>
    public static IEnumerable<(string Qualified, int Offset)> SelectorTypes(string selector, int offset)
    {
        var atStart = true;
        var i = 0;
        while (i < selector.Length)
        {
            var c = selector[i];
            if (atStart && XamlDocument.IsNameStart(c))
            {
                var start = i;
                while (i < selector.Length && (char.IsLetterOrDigit(selector[i]) || selector[i] is '_' or '|'))
                {
                    i++;
                }

                yield return (selector[start..i], offset + start);
                atStart = false;
                continue;
            }

            switch (c)
            {
                case '/':
                    var close = selector.IndexOf('/', i + 1);
                    i = close < 0 ? selector.Length : close + 1;
                    atStart = true;
                    continue;
                case '[':
                    var end = selector.IndexOf(']', i + 1);
                    i = end < 0 ? selector.Length : end + 1;
                    atStart = false;
                    continue;
                case '.' or '#' or ':' or '^':
                    i++;
                    while (i < selector.Length && (char.IsLetterOrDigit(selector[i]) || selector[i] is '_' or '-'))
                    {
                        i++;
                    }

                    atStart = false;
                    continue;
                case '(' or ',' or '>':
                    atStart = true;
                    break;
                default:
                    if (char.IsWhiteSpace(c))
                    {
                        atStart = true;
                    }

                    break;
            }

            i++;
        }
    }

    public static bool IsIdentifier(string name)
    {
        if (name.Length == 0 || !XamlDocument.IsNameStart(name[0]))
        {
            return false;
        }

        foreach (var c in name)
        {
            if (!char.IsLetterOrDigit(c) && c != '_')
            {
                return false;
            }
        }

        return true;
    }
}
