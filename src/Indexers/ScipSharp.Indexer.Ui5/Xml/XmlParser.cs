using System.Globalization;
using System.Text;

namespace ScipSharp.Indexer.Ui5.Xml;

/// <summary>
/// A small, tolerant, position-preserving XML parser. Unlike <see cref="System.Xml.XmlReader"/> it keeps the exact source
/// offset of every element name, attribute name and of every decoded character of attribute values and text (entity
/// references included), which the indexers need to place occurrences inside binding expressions and annotation paths.
/// It never recurses (nesting depth only costs heap), runs in linear time, and recovers from malformed input: unclosed
/// elements are closed at the end, stray end tags are ignored, unquoted or missing attribute values are accepted.
/// DTDs are skipped (no entity expansion beyond the predefined and numeric references).
/// </summary>
internal static class XmlParser
{
    private const string XmlnsUri = "http://www.w3.org/2000/xmlns/";
    private const string XmlUri = "http://www.w3.org/XML/1998/namespace";

    /// <summary>Bound on the prefixes in scope, so that copying a scope stays cheap even for adversarial input.</summary>
    private const int MaxPrefixes = 256;

    public static XmlDocument Parse(string text)
    {
        var errors = new List<string>();
        XmlElement? root = null;
        var stack = new List<XmlElement>();
        var rootScope = new Dictionary<string, string>(StringComparer.Ordinal) { ["xml"] = XmlUri };
        var i = 0;
        var n = text.Length;
        while (i < n)
        {
            var c = text[i];
            if (c != '<')
            {
                var end = text.IndexOf('<', i);
                if (end < 0)
                {
                    end = n;
                }

                if (stack.Count > 0)
                {
                    stack[^1].Children.Add(MakeText(text, i, end));
                }

                i = end;
                continue;
            }

            if (Starts(text, i, "<!--"))
            {
                i = SkipPast(text, i + 4, "-->");
                continue;
            }

            if (Starts(text, i, "<![CDATA["))
            {
                var start = i + 9;
                var end = text.IndexOf("]]>", start, StringComparison.Ordinal);
                if (end < 0)
                {
                    end = n;
                }

                if (stack.Count > 0)
                {
                    stack[^1].Children.Add(new XmlText { Value = text[start..end], ValueStart = start, ValueEnd = end });
                }

                i = Math.Min(n, end + 3);
                continue;
            }

            if (Starts(text, i, "<?"))
            {
                i = SkipPast(text, i + 2, "?>");
                continue;
            }

            if (Starts(text, i, "<!"))
            {
                i = SkipDeclaration(text, i + 2);
                continue;
            }

            if (i + 1 < n && text[i + 1] == '/')
            {
                var nameStart = i + 2;
                var nameEnd = ScanName(text, nameStart);
                var name = text[nameStart..nameEnd];
                var close = text.IndexOf('>', nameEnd);
                i = close < 0 ? n : close + 1;
                var match = FindOpen(stack, name);
                if (match < 0)
                {
                    errors.Add($"unexpected end tag </{name}> at offset {nameStart}");
                    continue;
                }

                if (match != stack.Count - 1)
                {
                    errors.Add($"unclosed element <{stack[^1].Name}> before </{name}>");
                }

                for (var k = stack.Count - 1; k >= match; k--)
                {
                    stack[k].End = i;
                }

                stack.RemoveRange(match, stack.Count - match);
                continue;
            }

            var tagNameStart = i + 1;
            var tagNameEnd = ScanName(text, tagNameStart);
            if (tagNameEnd == tagNameStart)
            {
                // A '<' that does not start markup: treat it as text.
                if (stack.Count > 0)
                {
                    stack[^1].Children.Add(MakeText(text, i, i + 1));
                }

                i++;
                continue;
            }

            var parent = stack.Count > 0 ? stack[^1] : null;
            var element = new XmlElement
            {
                Name = text[tagNameStart..tagNameEnd],
                NameStart = tagNameStart,
                Start = i,
                Parent = parent,
                Depth = stack.Count,
            };
            i = ParseAttributes(text, tagNameEnd, element, out var selfClosing);
            element.End = i;
            ResolveNamespaces(element, parent?.Namespaces ?? rootScope, errors);
            if (parent is not null)
            {
                parent.Children.Add(element);
            }
            else if (root is null)
            {
                root = element;
            }
            else
            {
                errors.Add($"content after the root element at offset {element.Start}");
                continue;
            }

            if (!selfClosing)
            {
                stack.Add(element);
            }
        }

        foreach (var open in stack)
        {
            open.End = n;
            errors.Add($"unclosed element <{open.Name}>");
        }

        return new XmlDocument(root, errors);
    }

    /// <summary>The open element an end tag closes: searched from the innermost one, at most a few levels up (so that stray end tags stay O(1)).</summary>
    private static int FindOpen(List<XmlElement> stack, string name)
    {
        for (var k = stack.Count - 1; k >= Math.Max(0, stack.Count - 64); k--)
        {
            if (stack[k].Name == name)
            {
                return k;
            }
        }

        return -1;
    }

    private static int ParseAttributes(string text, int i, XmlElement element, out bool selfClosing)
    {
        var n = text.Length;
        selfClosing = false;
        while (i < n)
        {
            var c = text[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c == '>')
            {
                return i + 1;
            }

            if (c == '/' && i + 1 < n && text[i + 1] == '>')
            {
                selfClosing = true;
                return i + 2;
            }

            if (c == '<')
            {
                // Unterminated start tag: let the caller treat the '<' as the next markup.
                return i;
            }

            var nameStart = i;
            var nameEnd = ScanName(text, i);
            if (nameEnd == nameStart)
            {
                i++; // junk character inside the tag
                continue;
            }

            i = nameEnd;
            while (i < n && char.IsWhiteSpace(text[i]))
            {
                i++;
            }

            var name = text[nameStart..nameEnd];
            if (i >= n || text[i] != '=')
            {
                element.Attributes.Add(new XmlAttribute { Name = name, NameStart = nameStart, Value = "", ValueStart = nameEnd, ValueEnd = nameEnd });
                continue;
            }

            i++;
            while (i < n && char.IsWhiteSpace(text[i]))
            {
                i++;
            }

            int valueStart, valueEnd;
            if (i < n && (text[i] == '"' || text[i] == '\''))
            {
                var quote = text[i];
                valueStart = i + 1;
                valueEnd = text.IndexOf(quote, valueStart);
                if (valueEnd < 0)
                {
                    valueEnd = n;
                }

                i = Math.Min(n, valueEnd + 1);
            }
            else
            {
                valueStart = i;
                while (i < n && !char.IsWhiteSpace(text[i]) && text[i] != '>' && !(text[i] == '/' && i + 1 < n && text[i + 1] == '>'))
                {
                    i++;
                }

                valueEnd = i;
            }

            var (value, map) = Decode(text, valueStart, valueEnd, normalizeWhitespace: true);
            element.Attributes.Add(new XmlAttribute { Name = name, NameStart = nameStart, Value = value, ValueStart = valueStart, ValueEnd = valueEnd, Map = map });
        }

        return n;
    }

    private static void ResolveNamespaces(XmlElement element, Dictionary<string, string> parentScope, List<string> errors)
    {
        Dictionary<string, string>? scope = null;
        foreach (var a in element.Attributes)
        {
            if (a.Name == "xmlns" || a.Name.StartsWith("xmlns:", StringComparison.Ordinal))
            {
                var prefix = a.Name == "xmlns" ? "" : a.Name[6..];
                if (parentScope.Count >= MaxPrefixes && !parentScope.ContainsKey(prefix))
                {
                    errors.Add($"too many namespace prefixes in scope at offset {a.NameStart}");
                    continue;
                }

                scope ??= new Dictionary<string, string>(parentScope, StringComparer.Ordinal);
                scope[prefix] = a.Value.Trim();
                a.NamespaceUri = XmlnsUri;
            }
        }

        element.Namespaces = scope ?? parentScope;
        var elementPrefix = element.Prefix;
        if (element.Namespaces.TryGetValue(elementPrefix, out var uri))
        {
            element.NamespaceUri = uri;
        }
        else if (elementPrefix.Length > 0)
        {
            errors.Add($"undeclared namespace prefix '{elementPrefix}' at offset {element.NameStart}");
        }

        foreach (var a in element.Attributes)
        {
            if (a.NamespaceUri.Length == 0 && a.Prefix.Length > 0)
            {
                a.NamespaceUri = element.Namespaces.GetValueOrDefault(a.Prefix) ?? "";
            }
        }
    }

    private static XmlText MakeText(string text, int start, int end)
    {
        var (value, map) = Decode(text, start, end, normalizeWhitespace: false);
        return new XmlText { Value = value, ValueStart = start, ValueEnd = end, Map = map };
    }

    /// <summary>
    /// Decodes character/entity references in <c>text[start..end]</c>. Attribute values get whitespace normalisation
    /// (tab, CR, LF become spaces, as an XML processor would do); the mapping keeps the original offsets.
    /// </summary>
    internal static (string Value, int[]? Map) Decode(string text, int start, int end, bool normalizeWhitespace)
    {
        var amp = text.IndexOf('&', start, end - start);
        if (amp < 0)
        {
            var raw = text[start..end];
            if (normalizeWhitespace && raw.AsSpan().IndexOfAny('\t', '\n', '\r') >= 0)
            {
                raw = raw.Replace('\t', ' ').Replace('\n', ' ').Replace('\r', ' ');
            }

            return (raw, null);
        }

        var sb = new StringBuilder(end - start);
        var map = new List<int>(end - start);
        var i = start;
        while (i < end)
        {
            var c = text[i];
            if (c == '&')
            {
                var semi = text.IndexOf(';', i + 1, Math.Min(end - i - 1, 12));
                if (semi > 0 && TryEntity(text.AsSpan(i + 1, semi - i - 1), out var decoded))
                {
                    foreach (var d in decoded)
                    {
                        sb.Append(d);
                        map.Add(i);
                    }

                    i = semi + 1;
                    continue;
                }
            }

            sb.Append(normalizeWhitespace && c is '\t' or '\n' or '\r' ? ' ' : c);
            map.Add(i);
            i++;
        }

        return (sb.ToString(), [.. map]);
    }

    private static bool TryEntity(ReadOnlySpan<char> name, out string value)
    {
        value = name switch
        {
            "lt" => "<",
            "gt" => ">",
            "amp" => "&",
            "quot" => "\"",
            "apos" => "'",
            _ => "",
        };
        if (value.Length > 0)
        {
            return true;
        }

        if (name.Length > 1 && name[0] == '#')
        {
            var ok = name[1] is 'x' or 'X'
                ? int.TryParse(name[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var cp)
                : int.TryParse(name[1..], NumberStyles.None, CultureInfo.InvariantCulture, out cp);
            if (ok && cp is > 0 and <= 0x10FFFF && cp is < 0xD800 or > 0xDFFF)
            {
                value = char.ConvertFromUtf32(cp);
                return true;
            }
        }

        return false;
    }

    private static int ScanName(string text, int i)
    {
        while (i < text.Length)
        {
            var c = text[i];
            if (char.IsLetterOrDigit(c) || c is '_' or ':' or '-' or '.' || (c > 0x7F && !char.IsWhiteSpace(c)))
            {
                i++;
            }
            else
            {
                break;
            }
        }

        return i;
    }

    private static bool Starts(string text, int i, string s) => string.CompareOrdinal(text, i, s, 0, s.Length) == 0;

    private static int SkipPast(string text, int i, string terminator)
    {
        var end = text.IndexOf(terminator, i, StringComparison.Ordinal);
        return end < 0 ? text.Length : end + terminator.Length;
    }

    /// <summary>Skips <c>&lt;!DOCTYPE ...&gt;</c> (with an internal subset in brackets) and other declarations.</summary>
    private static int SkipDeclaration(string text, int i)
    {
        var bracket = 0;
        while (i < text.Length)
        {
            var c = text[i++];
            if (c == '[')
            {
                bracket++;
            }
            else if (c == ']')
            {
                bracket = Math.Max(0, bracket - 1);
            }
            else if (c == '>' && bracket == 0)
            {
                return i;
            }
        }

        return i;
    }
}
