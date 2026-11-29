using System.Globalization;
using System.Text;

namespace ScipSharp.Indexer.Sql.Hdi;

/// <summary>An XML attribute: <see cref="Start"/>/<see cref="End"/> delimit the raw value inside the quotes.</summary>
internal sealed record XmlAttr(string Name, int Start, int End, string Value);

/// <summary>An XML element with source offsets (names are local: the namespace prefix is dropped).</summary>
internal sealed class XmlElement(string name, int start)
{
    public string Name { get; } = name;

    /// <summary>Offset of the <c>&lt;</c> of the start tag.</summary>
    public int Start { get; } = start;

    /// <summary>Offset after the <c>&gt;</c> of the end tag (or of a self-closing start tag).</summary>
    public int End { get; set; } = start;

    /// <summary>Raw content range between the start and end tags (empty for self-closing elements).</summary>
    public int InnerStart { get; set; } = -1;

    public int InnerEnd { get; set; } = -1;

    public List<XmlAttr> Attributes { get; } = [];

    public List<XmlElement> Children { get; } = [];

    public XmlAttr? Attr(string name)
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

    public XmlElement? Child(string name) => Children.FirstOrDefault(c => c.Name == name);

    public IEnumerable<XmlElement> ChildrenNamed(string name) => Children.Where(c => c.Name == name);

    /// <summary>The element's text content (entities decoded, CDATA unwrapped) and its trimmed raw range.</summary>
    public (string Text, int Start, int End)? Text(string source)
    {
        if (InnerStart < 0 || InnerEnd <= InnerStart)
        {
            return null;
        }

        var s = InnerStart;
        var e = InnerEnd;
        while (s < e && char.IsWhiteSpace(source[s]))
        {
            s++;
        }

        while (e > s && char.IsWhiteSpace(source[e - 1]))
        {
            e--;
        }

        if (e - s >= 12 && string.CompareOrdinal(source, s, "<![CDATA[", 0, 9) == 0 && string.CompareOrdinal(source, e - 3, "]]>", 0, 3) == 0)
        {
            return (source[(s + 9)..(e - 3)], s + 9, e - 3);
        }

        return e > s ? (MiniXml.Decode(source.AsSpan(s, e - s)), s, e) : null;
    }
}

/// <summary>
/// A small tolerant XML scanner that keeps source positions (XmlReader reports line/column pairs only and stops at
/// the first error). It builds an element tree iteratively (no recursion), skips comments, processing instructions,
/// DOCTYPE and CDATA, never resolves external entities and never throws.
/// </summary>
internal static class MiniXml
{
    public static XmlElement? Parse(string s)
    {
        XmlElement? root = null;
        var stack = new Stack<XmlElement>();
        var open = new Dictionary<string, int>(StringComparer.Ordinal); // names on the stack (keeps closing linear)
        var i = 0;
        while (i < s.Length)
        {
            var lt = s.IndexOf('<', i);
            if (lt < 0)
            {
                break;
            }

            i = lt;
            if (Starts(s, i, "<!--"))
            {
                i = After(s, i + 4, "-->");
                continue;
            }

            if (Starts(s, i, "<![CDATA["))
            {
                i = After(s, i + 9, "]]>");
                continue;
            }

            if (Starts(s, i, "<?") || Starts(s, i, "<!"))
            {
                i = After(s, i + 2, ">");
                continue;
            }

            if (Starts(s, i, "</"))
            {
                var nameEnd = i + 2;
                while (nameEnd < s.Length && !char.IsWhiteSpace(s[nameEnd]) && s[nameEnd] != '>')
                {
                    nameEnd++;
                }

                var name = LocalName(s[(i + 2)..nameEnd]);
                var close = After(s, nameEnd, ">");
                if (open.GetValueOrDefault(name) > 0)
                {
                    while (stack.TryPop(out var closed))
                    {
                        open[closed.Name]--;
                        closed.InnerEnd = i;
                        closed.End = close;
                        if (closed.Name == name)
                        {
                            break;
                        }
                    }
                }

                i = close;
                continue;
            }

            // Start tag.
            var p = i + 1;
            while (p < s.Length && !char.IsWhiteSpace(s[p]) && s[p] is not ('>' or '/'))
            {
                p++;
            }

            if (p == i + 1)
            {
                i++;
                continue;
            }

            var element = new XmlElement(LocalName(s[(i + 1)..p]), i);
            var selfClosing = false;
            while (p < s.Length)
            {
                while (p < s.Length && char.IsWhiteSpace(s[p]))
                {
                    p++;
                }

                if (p >= s.Length)
                {
                    break;
                }

                if (s[p] == '>')
                {
                    p++;
                    break;
                }

                if (s[p] == '/' && p + 1 < s.Length && s[p + 1] == '>')
                {
                    selfClosing = true;
                    p += 2;
                    break;
                }

                if (s[p] == '<')
                {
                    break; // malformed: a new tag starts
                }

                var attrStart = p;
                while (p < s.Length && !char.IsWhiteSpace(s[p]) && s[p] is not ('=' or '>' or '/' or '<'))
                {
                    p++;
                }

                var attrName = LocalName(s[attrStart..p]);
                while (p < s.Length && char.IsWhiteSpace(s[p]))
                {
                    p++;
                }

                if (p < s.Length && s[p] == '=')
                {
                    p++;
                    while (p < s.Length && char.IsWhiteSpace(s[p]))
                    {
                        p++;
                    }

                    if (p < s.Length && s[p] is '"' or '\'')
                    {
                        var q = s[p];
                        var vs = p + 1;
                        var ve = s.IndexOf(q, vs);
                        if (ve < 0)
                        {
                            ve = s.Length;
                        }

                        element.Attributes.Add(new XmlAttr(attrName, vs, ve, Decode(s.AsSpan(vs, ve - vs))));
                        p = Math.Min(ve + 1, s.Length);
                    }
                }
                else if (p == attrStart)
                {
                    p++;
                }
            }

            if (stack.TryPeek(out var parent))
            {
                parent.Children.Add(element);
            }
            else
            {
                root ??= element;
            }

            if (selfClosing)
            {
                element.End = p;
            }
            else
            {
                element.InnerStart = p;
                element.End = p;
                stack.Push(element);
                open[element.Name] = open.GetValueOrDefault(element.Name) + 1;
            }

            i = p;
        }

        // Unclosed elements end at the end of the text.
        while (stack.TryPop(out var unclosed))
        {
            unclosed.InnerEnd = s.Length;
            unclosed.End = s.Length;
        }

        return root;
    }

    private static bool Starts(string s, int i, string prefix) => string.CompareOrdinal(s, i, prefix, 0, prefix.Length) == 0;

    private static int After(string s, int from, string terminator)
    {
        var e = s.IndexOf(terminator, Math.Min(from, s.Length), StringComparison.Ordinal);
        return e < 0 ? s.Length : e + terminator.Length;
    }

    private static string LocalName(string qualified)
    {
        var colon = qualified.IndexOf(':');
        return colon >= 0 ? qualified[(colon + 1)..] : qualified;
    }

    /// <summary>Decodes the predefined and numeric character references.</summary>
    public static string Decode(ReadOnlySpan<char> raw)
    {
        if (raw.IndexOf('&') < 0)
        {
            return raw.ToString();
        }

        var b = new StringBuilder(raw.Length);
        for (var i = 0; i < raw.Length; i++)
        {
            if (raw[i] == '&' && raw.Slice(i, Math.Min(12, raw.Length - i)).IndexOf(';') is var semi and > 1)
            {
                var entity = raw.Slice(i + 1, semi - 1);
                string? decoded = entity switch
                {
                    "lt" => "<",
                    "gt" => ">",
                    "amp" => "&",
                    "quot" => "\"",
                    "apos" => "'",
                    _ => null,
                };
                if (decoded is null && entity.Length > 1 && entity[0] == '#')
                {
                    var hex = entity[1] is 'x' or 'X';
                    if (int.TryParse(entity[(hex ? 2 : 1)..], hex ? NumberStyles.HexNumber : NumberStyles.Integer, CultureInfo.InvariantCulture, out var code) && code is > 0 and < 0x110000)
                    {
                        decoded = char.ConvertFromUtf32(code is >= 0xD800 and <= 0xDFFF ? 0xFFFD : code);
                    }
                }

                if (decoded is not null)
                {
                    b.Append(decoded);
                    i += semi;
                    continue;
                }
            }

            b.Append(raw[i]);
        }

        return b.ToString();
    }
}
