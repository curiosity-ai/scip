using ScipSharp.Indexer.Ui5.Text;

namespace ScipSharp.Indexer.Ui5.Xml;

/// <summary>An attribute value or character data.</summary>
internal abstract class XmlValueNode : MappedText;

/// <summary>An attribute: <c>prefix:local="value"</c>.</summary>
internal sealed class XmlAttribute : XmlValueNode
{
    public required string Name { get; init; }

    public required int NameStart { get; init; }

    public string Prefix => Name.IndexOf(':', StringComparison.Ordinal) is var i and >= 0 ? Name[..i] : "";

    public string LocalName => Name.IndexOf(':', StringComparison.Ordinal) is var i and >= 0 ? Name[(i + 1)..] : Name;

    public int NameEnd => NameStart + Name.Length;

    public int LocalNameStart => NameStart + (Prefix.Length > 0 ? Prefix.Length + 1 : 0);

    /// <summary>Namespace URI of the attribute (empty for unprefixed attributes, which belong to no namespace).</summary>
    public string NamespaceUri { get; set; } = "";
}

/// <summary>Character data (text or CDATA) inside an element.</summary>
internal sealed class XmlText : XmlValueNode;

/// <summary>An element with its attributes and children.</summary>
internal sealed class XmlElement
{
    public required string Name { get; init; }

    public required int NameStart { get; init; }

    public required int Start { get; init; }

    public int End { get; set; }

    public XmlElement? Parent { get; init; }

    public int Depth { get; init; }

    public List<XmlAttribute> Attributes { get; } = [];

    public List<object> Children { get; } = [];

    /// <summary>In-scope prefix → namespace URI bindings (shared with the parent unless this element declares namespaces).</summary>
    public Dictionary<string, string> Namespaces { get; set; } = [];

    public string NamespaceUri { get; set; } = "";

    public string Prefix => Name.IndexOf(':', StringComparison.Ordinal) is var i and >= 0 ? Name[..i] : "";

    public string LocalName => Name.IndexOf(':', StringComparison.Ordinal) is var i and >= 0 ? Name[(i + 1)..] : Name;

    public int LocalNameStart => NameStart + (Prefix.Length > 0 ? Prefix.Length + 1 : 0);

    public int LocalNameEnd => NameStart + Name.Length;

    public IEnumerable<XmlElement> Elements => Children.OfType<XmlElement>();

    public XmlAttribute? Attribute(string name)
    {
        foreach (var a in Attributes)
        {
            if (a.Name == name)
            {
                return a;
            }
        }

        return null;
    }

    /// <summary>The attribute with local name <paramref name="localName"/> and no namespace.</summary>
    public string? Value(string localName) => Attribute(localName)?.Value;

    /// <summary>All character data directly inside this element.</summary>
    public XmlText? SingleText()
    {
        XmlText? found = null;
        foreach (var c in Children)
        {
            if (c is XmlText t && !string.IsNullOrWhiteSpace(t.Value))
            {
                if (found is not null)
                {
                    return null;
                }

                found = t;
            }
        }

        return found;
    }

    /// <summary>Resolves an XML namespace prefix in this element's scope (null if undeclared).</summary>
    public string? LookupNamespace(string prefix) => Namespaces.TryGetValue(prefix, out var uri) ? uri : null;

    /// <summary>This element and all its descendants in document order, without recursion.</summary>
    public IEnumerable<XmlElement> DescendantsAndSelf()
    {
        var stack = new Stack<(XmlElement Element, int Child)>();
        yield return this;
        stack.Push((this, 0));
        while (stack.Count > 0)
        {
            var (e, i) = stack.Pop();
            for (; i < e.Children.Count; i++)
            {
                if (e.Children[i] is XmlElement child)
                {
                    stack.Push((e, i + 1));
                    yield return child;
                    stack.Push((child, 0));
                    break;
                }
            }
        }
    }
}

/// <summary>A parsed XML document: its root element (if any) and the problems found while parsing.</summary>
internal sealed record XmlDocument(XmlElement? Root, IReadOnlyList<string> Errors);
