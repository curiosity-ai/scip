using System.Globalization;
using System.Text;
using ScipSharp.Indexer.Ui5.Text;

namespace ScipSharp.Indexer.Ui5.Json;

/// <summary>A JSON value with its source range.</summary>
internal abstract class JsonNode
{
    public int Start { get; init; }

    public int End { get; set; }
}

internal sealed class JsonObject : JsonNode
{
    public List<JsonMember> Members { get; } = [];

    public JsonNode? this[string key]
    {
        get
        {
            foreach (var m in Members)
            {
                if (m.Key.Value == key)
                {
                    return m.Value;
                }
            }

            return null;
        }
    }

    public JsonMember? Member(string key) => Members.FirstOrDefault(m => m.Key.Value == key);
}

internal sealed record JsonMember(JsonString Key, JsonNode Value);

internal sealed class JsonArray : JsonNode
{
    public List<JsonNode> Items { get; } = [];
}

/// <summary>A string; <see cref="MappedText"/> maps decoded characters back to the source (escapes included).</summary>
internal sealed class JsonString : JsonNode
{
    public required MappedText Text { get; init; }

    public string Value => Text.Value;
}

/// <summary>A number, <c>true</c>, <c>false</c> or <c>null</c>.</summary>
internal sealed class JsonLiteral : JsonNode
{
    public required string Raw { get; init; }
}

/// <summary>
/// A position-preserving JSON parser (manifest.json and friends). Lenient: accepts comments, trailing commas and
/// recovers from missing separators. Iterative, so nesting depth only costs heap; linear time.
/// </summary>
internal static class JsonParser
{
    public static JsonNode? Parse(string text, List<string>? errors = null)
    {
        var p = new State(text, errors);
        return p.ParseDocument();
    }

    private sealed class State(string text, List<string>? errors)
    {
        private int _i;

        private sealed class Frame(JsonNode container)
        {
            public JsonNode Container { get; } = container;

            public JsonString? PendingKey { get; set; }
        }

        public JsonNode? ParseDocument()
        {
            SkipTrivia();
            if (_i >= text.Length)
            {
                return null;
            }

            JsonNode? result = null;
            var stack = new Stack<Frame>();
            while (true)
            {
                SkipTrivia();
                if (stack.Count > 0)
                {
                    var top = stack.Peek();
                    if (_i >= text.Length)
                    {
                        errors?.Add("unexpected end of JSON");
                        while (stack.Count > 0)
                        {
                            stack.Pop().Container.End = text.Length;
                        }

                        return result;
                    }

                    var c = text[_i];
                    if (c == ',')
                    {
                        _i++;
                        continue;
                    }

                    if ((c == '}' && top.Container is JsonObject) || (c == ']' && top.Container is JsonArray))
                    {
                        _i++;
                        top.Container.End = _i;
                        stack.Pop();
                        if (stack.Count == 0)
                        {
                            return result;
                        }

                        continue;
                    }

                    if (c is '}' or ']')
                    {
                        errors?.Add($"mismatched '{c}' at offset {_i}");
                        _i++;
                        continue;
                    }

                    if (top.Container is JsonObject && top.PendingKey is null)
                    {
                        if (c is '"' or '\'')
                        {
                            top.PendingKey = ReadString(c);
                        }
                        else if (IsBareChar(c))
                        {
                            var s = _i;
                            while (_i < text.Length && IsBareChar(text[_i]))
                            {
                                _i++;
                            }

                            top.PendingKey = new JsonString { Start = s, End = _i, Text = new MappedText { Value = text[s.._i], ValueStart = s, ValueEnd = _i } };
                        }
                        else
                        {
                            errors?.Add($"unexpected '{c}' at offset {_i}");
                            _i++;
                            continue;
                        }

                        SkipTrivia();
                        if (_i < text.Length && text[_i] == ':')
                        {
                            _i++;
                        }

                        continue;
                    }
                }

                var value = ReadScalarOrOpen(out var opened);
                if (value is null)
                {
                    if (_i < text.Length)
                    {
                        errors?.Add($"unexpected '{text[_i]}' at offset {_i}");
                        _i++;
                        if (stack.Count == 0)
                        {
                            return result;
                        }

                        continue;
                    }

                    return result;
                }

                if (stack.Count == 0)
                {
                    result = value;
                }
                else
                {
                    var top = stack.Peek();
                    if (top.Container is JsonObject o)
                    {
                        o.Members.Add(new JsonMember(top.PendingKey!, value));
                        top.PendingKey = null;
                    }
                    else
                    {
                        ((JsonArray)top.Container).Items.Add(value);
                    }
                }

                if (opened)
                {
                    stack.Push(new Frame(value));
                }
                else if (stack.Count == 0)
                {
                    return result;
                }
            }
        }

        private JsonNode? ReadScalarOrOpen(out bool opened)
        {
            opened = false;
            if (_i >= text.Length)
            {
                return null;
            }

            var c = text[_i];
            switch (c)
            {
                case '{':
                    opened = true;
                    return new JsonObject { Start = _i++ };
                case '[':
                    opened = true;
                    return new JsonArray { Start = _i++ };
                case '"' or '\'':
                    return ReadString(c);
            }

            if (IsBareChar(c))
            {
                var s = _i;
                while (_i < text.Length && IsBareChar(text[_i]))
                {
                    _i++;
                }

                return new JsonLiteral { Start = s, End = _i, Raw = text[s.._i] };
            }

            return null;
        }

        private static bool IsBareChar(char c) => char.IsLetterOrDigit(c) || c is '-' or '+' or '.' or '_' or '$';

        private JsonString ReadString(char quote)
        {
            var start = _i;
            _i++;
            var valueStart = _i;
            StringBuilder? sb = null;
            List<int>? map = null;
            while (_i < text.Length && text[_i] != quote && text[_i] != '\n')
            {
                var c = text[_i];
                if (c == '\\' && _i + 1 < text.Length)
                {
                    if (sb is null)
                    {
                        sb = new StringBuilder(text, valueStart, _i - valueStart, (_i - valueStart) + 16);
                        map = new List<int>(_i - valueStart + 16);
                        for (var k = valueStart; k < _i; k++)
                        {
                            map.Add(k);
                        }
                    }

                    var at = _i;
                    var e = text[_i + 1];
                    _i += 2;
                    char decoded;
                    if (e == 'u' && _i + 4 <= text.Length && int.TryParse(text.AsSpan(_i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var cp))
                    {
                        decoded = (char)cp;
                        _i += 4;
                    }
                    else
                    {
                        decoded = e switch
                        {
                            'n' => '\n',
                            't' => '\t',
                            'r' => '\r',
                            'b' => '\b',
                            'f' => '\f',
                            _ => e,
                        };
                    }

                    sb.Append(decoded);
                    map!.Add(at);
                    continue;
                }

                sb?.Append(c);
                map?.Add(_i);
                _i++;
            }

            var valueEnd = _i;
            if (_i < text.Length && text[_i] == quote)
            {
                _i++;
            }
            else
            {
                errors?.Add($"unterminated string at offset {start}");
            }

            var mapped = new MappedText
            {
                Value = sb?.ToString() ?? text[valueStart..valueEnd],
                ValueStart = valueStart,
                ValueEnd = valueEnd,
                Map = map is null ? null : [.. map],
            };
            return new JsonString { Start = start, End = _i, Text = mapped };
        }

        private void SkipTrivia()
        {
            while (_i < text.Length)
            {
                var c = text[_i];
                if (char.IsWhiteSpace(c) || c == '﻿')
                {
                    _i++;
                }
                else if (c == '/' && _i + 1 < text.Length && text[_i + 1] == '/')
                {
                    var nl = text.IndexOf('\n', _i);
                    _i = nl < 0 ? text.Length : nl + 1;
                }
                else if (c == '/' && _i + 1 < text.Length && text[_i + 1] == '*')
                {
                    var end = text.IndexOf("*/", _i + 2, StringComparison.Ordinal);
                    _i = end < 0 ? text.Length : end + 2;
                }
                else
                {
                    break;
                }
            }
        }
    }
}
