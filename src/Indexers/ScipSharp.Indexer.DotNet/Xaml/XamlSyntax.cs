using Microsoft.CodeAnalysis.Text;

namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>A qualified XML name (<c>prefix:Local</c>) and where it starts in the document.</summary>
internal readonly record struct XamlName(string Prefix, string LocalName, int Start)
{
    /// <summary>Offset of the local name (after <c>prefix:</c>).</summary>
    public int LocalStart => Prefix.Length == 0 ? Start : Start + Prefix.Length + 1;

    public override string ToString() => Prefix.Length == 0 ? LocalName : $"{Prefix}:{LocalName}";
}

/// <summary>An attribute: its name, its raw (undecoded) value and the offset of the value's first character.</summary>
internal sealed record XamlAttribute(XamlName Name, string Value, int ValueStart);

/// <summary>An element of a XAML document. Text content is not kept: nothing in it names a symbol.</summary>
internal sealed class XamlElement(XamlName name, XamlElement? parent)
{
    public XamlName Name { get; } = name;

    public XamlElement? Parent { get; } = parent;

    public List<XamlAttribute> Attributes { get; } = [];

    public List<XamlElement> Children { get; } = [];

    /// <summary>Offset of the name in the closing tag, or -1 for an empty or unclosed element.</summary>
    public int EndTagNameStart { get; set; } = -1;

    /// <summary>A property element such as <c>&lt;Button.Content&gt;</c>.</summary>
    public bool IsPropertyElement => Name.LocalName.Contains('.', StringComparison.Ordinal);

    public XamlAttribute? Attribute(string prefix, string localName)
    {
        foreach (var attribute in Attributes)
        {
            if (attribute.Name.LocalName == localName && attribute.Name.Prefix == prefix)
            {
                return attribute;
            }
        }

        return null;
    }
}

/// <summary>A parsed XAML file: its top-level elements and a map from offsets to SCIP (UTF-16) positions.</summary>
internal sealed class XamlDocument
{
    private readonly int[] _lineStarts;

    private XamlDocument(string text, List<XamlElement> roots, int[] lineStarts)
    {
        Text = text;
        Roots = roots;
        _lineStarts = lineStarts;
    }

    public string Text { get; }

    public List<XamlElement> Roots { get; }

    /// <summary>The root element (the first top-level element), if any.</summary>
    public XamlElement? Root => Roots.Count > 0 ? Roots[0] : null;

    public LinePosition Position(int offset)
    {
        var line = Array.BinarySearch(_lineStarts, offset);
        if (line < 0)
        {
            line = ~line - 1;
        }

        return new LinePosition(line, offset - _lineStarts[line]);
    }

    /// <summary>
    /// Parses XAML with a tolerant, iterative tokenizer that keeps the offset of every name and attribute value
    /// (<see cref="System.Xml.IXmlLineInfo"/> gives only element and attribute starts). Malformed markup never throws:
    /// unclosed elements end at the end of the file, stray or mismatched end tags are dropped, unquoted attribute values
    /// run to the next blank or <c>&gt;</c>. Linear in the length of the text, whatever the nesting depth.
    /// </summary>
    public static XamlDocument Parse(string text)
    {
        var roots = new List<XamlElement>();
        var open = new List<XamlElement>();
        // How many open elements have each qualified name, so a mismatched end tag is dropped without a stack search.
        var openNames = new Dictionary<string, int>(StringComparer.Ordinal);
        var i = 0;
        var n = text.Length;
        while (i < n)
        {
            var lt = text.IndexOf('<', i);
            if (lt < 0 || lt + 1 >= n)
            {
                break;
            }

            i = lt + 1;
            var c = text[i];
            if (c == '!')
            {
                i = SkipDeclaration(text, i);
                continue;
            }

            if (c == '?')
            {
                var end = text.IndexOf("?>", i, StringComparison.Ordinal);
                i = end < 0 ? n : end + 2;
                continue;
            }

            if (c == '/')
            {
                var nameStart = SkipBlanks(text, i + 1);
                var nameEnd = ScanName(text, nameStart);
                var name = text[nameStart..nameEnd];
                var gt = text.IndexOf('>', nameEnd);
                i = gt < 0 ? n : gt + 1;
                if (name.Length == 0 || !openNames.TryGetValue(name, out var count) || count == 0)
                {
                    continue;
                }

                while (open.Count > 0)
                {
                    var top = open[^1];
                    open.RemoveAt(open.Count - 1);
                    var topName = top.Name.ToString();
                    openNames[topName]--;
                    if (topName == name)
                    {
                        top.EndTagNameStart = nameStart;
                        break;
                    }
                }

                continue;
            }

            if (!IsNameStart(c))
            {
                continue;
            }

            var start = i;
            i = ScanName(text, i);
            var parent = open.Count > 0 ? open[^1] : null;
            var element = new XamlElement(Split(text[start..i], start), parent);
            (parent?.Children ?? roots).Add(element);

            var selfClosing = false;
            while (i < n)
            {
                i = SkipBlanks(text, i);
                if (i >= n)
                {
                    break;
                }

                c = text[i];
                if (c == '>')
                {
                    i++;
                    break;
                }

                if (c == '/' && i + 1 < n && text[i + 1] == '>')
                {
                    selfClosing = true;
                    i += 2;
                    break;
                }

                if (c == '<')
                {
                    // An unterminated tag: the next markup starts here.
                    break;
                }

                if (!IsNameStart(c))
                {
                    i++;
                    continue;
                }

                var attributeStart = i;
                i = ScanName(text, i);
                var attributeName = Split(text[attributeStart..i], attributeStart);
                i = SkipBlanks(text, i);
                if (i >= n || text[i] != '=')
                {
                    element.Attributes.Add(new XamlAttribute(attributeName, "", i));
                    continue;
                }

                i = SkipBlanks(text, i + 1);
                if (i < n && text[i] is '"' or '\'')
                {
                    var quote = text[i];
                    var close = text.IndexOf(quote, i + 1);
                    var valueEnd = close < 0 ? n : close;
                    element.Attributes.Add(new XamlAttribute(attributeName, text[(i + 1)..valueEnd], i + 1));
                    i = close < 0 ? n : close + 1;
                }
                else
                {
                    var valueStart = i;
                    while (i < n && !char.IsWhiteSpace(text[i]) && text[i] != '>' && text[i] != '<' && !(text[i] == '/' && i + 1 < n && text[i + 1] == '>'))
                    {
                        i++;
                    }

                    element.Attributes.Add(new XamlAttribute(attributeName, text[valueStart..i], valueStart));
                }
            }

            if (!selfClosing)
            {
                open.Add(element);
                var key = element.Name.ToString();
                openNames[key] = openNames.GetValueOrDefault(key) + 1;
            }
        }

        return new XamlDocument(text, roots, LineStarts(text));
    }

    private static int SkipDeclaration(string text, int i)
    {
        // i is at '!'
        if (string.CompareOrdinal(text, i, "!--", 0, 3) == 0)
        {
            var end = text.IndexOf("-->", i + 3, StringComparison.Ordinal);
            return end < 0 ? text.Length : end + 3;
        }

        if (string.CompareOrdinal(text, i, "![CDATA[", 0, 8) == 0)
        {
            var end = text.IndexOf("]]>", i + 8, StringComparison.Ordinal);
            return end < 0 ? text.Length : end + 3;
        }

        // <!DOCTYPE ...> with an optional internal subset in brackets.
        var depth = 0;
        for (var j = i; j < text.Length; j++)
        {
            switch (text[j])
            {
                case '[': depth++; break;
                case ']': depth = Math.Max(0, depth - 1); break;
                case '>' when depth == 0: return j + 1;
            }
        }

        return text.Length;
    }

    private static XamlName Split(string qualified, int start)
    {
        var colon = qualified.IndexOf(':');
        return colon < 0
            ? new XamlName("", qualified, start)
            : new XamlName(qualified[..colon], qualified[(colon + 1)..], start);
    }

    private static int SkipBlanks(string text, int i)
    {
        while (i < text.Length && char.IsWhiteSpace(text[i]))
        {
            i++;
        }

        return i;
    }

    private static int ScanName(string text, int i)
    {
        while (i < text.Length && IsNameChar(text[i]))
        {
            i++;
        }

        return i;
    }

    internal static bool IsNameStart(char c) => char.IsLetter(c) || c == '_';

    private static bool IsNameChar(char c) => char.IsLetterOrDigit(c) || c is '_' or '-' or '.' or ':' || char.GetUnicodeCategory(c) is System.Globalization.UnicodeCategory.NonSpacingMark or System.Globalization.UnicodeCategory.SpacingCombiningMark;

    private static int[] LineStarts(string text)
    {
        var starts = new List<int> { 0 };
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c == '\r')
            {
                if (i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }

                starts.Add(i + 1);
            }
            else if (c == '\n')
            {
                starts.Add(i + 1);
            }
        }

        return [.. starts];
    }
}
