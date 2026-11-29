using System.Runtime.CompilerServices;
using System.Text;

namespace ScipSharp.Indexer.Ui5.Binding;

/// <summary>A value of the JavaScript-object-literal subset used by UI5 binding infos and <c>core:require</c>.</summary>
internal abstract record JsValue(int Start, int End);

/// <summary>A quoted string; <see cref="Offset"/> maps value indices to indices of the parsed text.</summary>
internal sealed record JsString(string Value, int Start, int End, int[]? Offsets) : JsValue(Start, End)
{
    public int Offset(int index) => Offsets is null ? Start + 1 + index : index < Offsets.Length ? Offsets[index] : End - 1;
}

internal sealed record JsAtom(string Raw, int Start, int End) : JsValue(Start, End);

internal sealed record JsMember(string Key, int KeyStart, JsValue Value);

internal sealed record JsObject(List<JsMember> Members, int Start, int End) : JsValue(Start, End)
{
    public JsValue? this[string key] => Members.FirstOrDefault(m => m.Key == key)?.Value;
}

internal sealed record JsArray(List<JsValue> Items, int Start, int End) : JsValue(Start, End);

/// <summary>
/// Parses the relaxed object-literal syntax of UI5 binding infos (<c>{path: 'x', parts: ['a', {path: 'b'}]}</c>): unquoted
/// or quoted keys, single/double-quoted strings, numbers, identifiers, nested objects/arrays. Nesting is bounded by
/// <see cref="MaxDepth"/> and the execution stack is checked, so hostile input cannot overflow the stack.
/// </summary>
internal static class JsLiteral
{
    public const int MaxDepth = 64;

    /// <summary>Parses a value at <paramref name="i"/>; returns null (and leaves <paramref name="i"/> undefined) when the text is not a literal.</summary>
    public static JsValue? Parse(string text, ref int i, int end, int depth = 0)
    {
        SkipWs(text, ref i, end);
        if (i >= end || depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return null;
        }

        var c = text[i];
        if (c == '{')
        {
            var start = i++;
            var members = new List<JsMember>();
            while (true)
            {
                SkipWs(text, ref i, end);
                if (i >= end)
                {
                    return null;
                }

                if (text[i] == '}')
                {
                    i++;
                    return new JsObject(members, start, i);
                }

                if (text[i] == ',')
                {
                    i++;
                    continue;
                }

                string key;
                int keyStart;
                if (text[i] is '\'' or '"')
                {
                    if (ParseString(text, ref i, end) is not { } ks)
                    {
                        return null;
                    }

                    key = ks.Value;
                    keyStart = ks.Start + 1;
                }
                else if (IsIdentStart(text[i]))
                {
                    keyStart = i;
                    while (i < end && IsIdentPart(text[i]))
                    {
                        i++;
                    }

                    key = text[keyStart..i];
                }
                else
                {
                    return null;
                }

                SkipWs(text, ref i, end);
                if (i >= end || text[i] != ':')
                {
                    return null;
                }

                i++;
                if (Parse(text, ref i, end, depth + 1) is not { } value)
                {
                    return null;
                }

                members.Add(new JsMember(key, keyStart, value));
            }
        }

        if (c == '[')
        {
            var start = i++;
            var items = new List<JsValue>();
            while (true)
            {
                SkipWs(text, ref i, end);
                if (i >= end)
                {
                    return null;
                }

                if (text[i] == ']')
                {
                    i++;
                    return new JsArray(items, start, i);
                }

                if (text[i] == ',')
                {
                    i++;
                    continue;
                }

                if (Parse(text, ref i, end, depth + 1) is not { } item)
                {
                    return null;
                }

                items.Add(item);
            }
        }

        if (c is '\'' or '"')
        {
            return ParseString(text, ref i, end);
        }

        if (IsIdentPart(c) || c is '-' or '+' or '.')
        {
            var start = i;
            while (i < end && (IsIdentPart(text[i]) || text[i] is '-' or '+' or '.'))
            {
                i++;
            }

            return new JsAtom(text[start..i], start, i);
        }

        return null;
    }

    /// <summary>Parses a whole text as one literal (surrounding whitespace allowed).</summary>
    public static JsValue? ParseAll(string text)
    {
        var i = 0;
        var v = Parse(text, ref i, text.Length);
        SkipWs(text, ref i, text.Length);
        return v is not null && i == text.Length ? v : null;
    }

    public static JsString? ParseString(string text, ref int i, int end)
    {
        var quote = text[i];
        var start = i++;
        StringBuilder? sb = null;
        List<int>? offsets = null;
        var contentStart = i;
        while (i < end && text[i] != quote)
        {
            if (text[i] == '\\' && i + 1 < end)
            {
                if (sb is null)
                {
                    sb = new StringBuilder(text, contentStart, i - contentStart, i - contentStart + 16);
                    offsets = [.. Enumerable.Range(contentStart, i - contentStart)];
                }

                sb.Append(text[i + 1]);
                offsets!.Add(i + 1);
                i += 2;
                continue;
            }

            sb?.Append(text[i]);
            offsets?.Add(i);
            i++;
        }

        if (i >= end)
        {
            return null;
        }

        var value = sb?.ToString() ?? text[contentStart..i];
        i++;
        return new JsString(value, start, i, offsets is null ? null : [.. offsets]);
    }

    public static void SkipWs(string text, ref int i, int end)
    {
        while (i < end && char.IsWhiteSpace(text[i]))
        {
            i++;
        }
    }

    public static bool IsIdentStart(char c) => char.IsLetter(c) || c is '_' or '$';

    public static bool IsIdentPart(char c) => char.IsLetterOrDigit(c) || c is '_' or '$';
}
