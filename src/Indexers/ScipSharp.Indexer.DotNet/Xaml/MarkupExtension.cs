namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>A value inside a markup extension: plain text (trimmed, with its offset) or a nested extension.</summary>
internal sealed record MarkupValue(string Text, int Start, MarkupExtension? Extension);

/// <summary>A named argument <c>Key=Value</c> of a markup extension.</summary>
internal sealed record MarkupArgument(string Key, int KeyStart, MarkupValue Value);

/// <summary>
/// A parsed markup extension such as <c>{Binding Path=Name, Mode=TwoWay}</c> or <c>{x:Static local:Constants.Title}</c>.
/// Offsets are absolute (in the document), so names inside attribute values get exact ranges.
/// </summary>
internal sealed record MarkupExtension(XamlName TypeName, List<MarkupValue> Positional, List<MarkupArgument> Named)
{
    /// <summary>Extensions nest at most this deep; anything deeper is kept as text (no recursion limit is hit).</summary>
    public const int MaxDepth = 32;

    public MarkupValue? Argument(string key)
    {
        foreach (var argument in Named)
        {
            if (string.Equals(argument.Key, key, StringComparison.Ordinal))
            {
                return argument.Value;
            }
        }

        return null;
    }

    /// <summary>The named argument <paramref name="key"/>, else the first positional argument.</summary>
    public MarkupValue? ArgumentOrFirst(string key) => Argument(key) ?? (Positional.Count > 0 ? Positional[0] : null);

    /// <summary>
    /// Parses an attribute value that is a markup extension (starts with <c>{</c> but not the <c>{}</c> escape).
    /// Returns null for anything else. Tolerant: a missing <c>}</c> ends the extension at the end of the value.
    /// </summary>
    public static MarkupExtension? Parse(string value, int valueStart)
    {
        if (value.Length < 2 || value[0] != '{' || value[1] == '}')
        {
            return null;
        }

        var position = 0;
        return ParseExtension(value, ref position, valueStart, 0);
    }

    private static MarkupExtension? ParseExtension(string s, ref int i, int baseOffset, int depth)
    {
        // s[i] == '{'
        i++;
        SkipBlanks(s, ref i);
        var nameStart = i;
        while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] is '_' or ':' or '.' or '-'))
        {
            i++;
        }

        if (i == nameStart)
        {
            SkipToClose(s, ref i);
            return null;
        }

        var qualified = s[nameStart..i];
        var colon = qualified.IndexOf(':');
        var name = colon < 0
            ? new XamlName("", qualified, baseOffset + nameStart)
            : new XamlName(qualified[..colon], qualified[(colon + 1)..], baseOffset + nameStart);
        var extension = new MarkupExtension(name, [], []);

        while (i < s.Length)
        {
            SkipBlanks(s, ref i);
            if (i >= s.Length)
            {
                break;
            }

            if (s[i] == '}')
            {
                i++;
                break;
            }

            if (s[i] == ',')
            {
                i++;
                continue;
            }

            // A key (if followed by '=') or a positional value.
            var tokenStart = i;
            var value = ParseValue(s, ref i, baseOffset, depth);
            SkipBlanks(s, ref i);
            if (i < s.Length && s[i] == '=' && value.Extension is null)
            {
                i++;
                SkipBlanks(s, ref i);
                var argument = ParseValue(s, ref i, baseOffset, depth);
                extension.Named.Add(new MarkupArgument(value.Text, baseOffset + tokenStart, argument));
            }
            else
            {
                extension.Positional.Add(value);
            }
        }

        return extension;
    }

    private static MarkupValue ParseValue(string s, ref int i, int baseOffset, int depth)
    {
        if (i < s.Length && s[i] == '{')
        {
            var start = i;
            if (depth + 1 >= MaxDepth)
            {
                SkipToClose(s, ref i);
                return new MarkupValue(s[start..i], baseOffset + start, null);
            }

            var nested = ParseExtension(s, ref i, baseOffset, depth + 1);
            return new MarkupValue(s[start..i], baseOffset + start, nested);
        }

        if (i < s.Length && s[i] is '\'' or '"')
        {
            var quote = s[i];
            var start = ++i;
            while (i < s.Length && s[i] != quote)
            {
                if (s[i] == '\\')
                {
                    i++;
                }

                i++;
            }

            var end = Math.Min(i, s.Length);
            if (i < s.Length)
            {
                i++;
            }

            return new MarkupValue(s[start..end], baseOffset + start, null);
        }

        var textStart = i;
        var nesting = 0;
        while (i < s.Length)
        {
            var c = s[i];
            if (c == '\\')
            {
                i += 2;
                continue;
            }

            // Text may hold brackets (an indexer in a binding path: Items[0]) or a parenthesised attached property.
            if (c is '[' or '(')
            {
                nesting++;
            }
            else if (c is ']' or ')')
            {
                nesting = Math.Max(0, nesting - 1);
            }
            else if (nesting == 0 && c is ',' or '}' or '=')
            {
                break;
            }
            else if (c == '{')
            {
                break;
            }

            i++;
        }

        i = Math.Min(i, s.Length);
        var text = s[textStart..i];
        var trimmedStart = textStart;
        while (trimmedStart < i && char.IsWhiteSpace(s[trimmedStart]))
        {
            trimmedStart++;
        }

        return new MarkupValue(text.Trim(), baseOffset + trimmedStart, null);
    }

    /// <summary>Skips past the brace that closes the extension starting at (or containing) <paramref name="i"/>.</summary>
    private static void SkipToClose(string s, ref int i)
    {
        var depth = 0;
        for (; i < s.Length; i++)
        {
            if (s[i] == '{')
            {
                depth++;
            }
            else if (s[i] == '}')
            {
                if (depth <= 1)
                {
                    i++;
                    return;
                }

                depth--;
            }
        }
    }

    private static void SkipBlanks(string s, ref int i)
    {
        while (i < s.Length && char.IsWhiteSpace(s[i]))
        {
            i++;
        }
    }
}
