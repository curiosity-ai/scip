using System.Globalization;
using System.Text;

namespace ScipSharp.Indexer.Sql.Hdi;

/// <summary>A JSON value with its source range (UTF-16 offsets into the artefact text).</summary>
internal abstract class JsonNode(int start, int end)
{
    public int Start { get; } = start;

    public int End { get; } = end;
}

/// <summary>A string; <see cref="JsonNode.Start"/>/<see cref="JsonNode.End"/> delimit the content inside the quotes.</summary>
internal sealed class JsonString(int start, int end, string value) : JsonNode(start, end)
{
    public string Value { get; } = value;
}

internal sealed class JsonObject(int start, int end, List<(JsonString Key, JsonNode Value)> members) : JsonNode(start, end)
{
    public List<(JsonString Key, JsonNode Value)> Members { get; } = members;

    public JsonNode? Get(string key)
    {
        foreach (var (k, v) in Members)
        {
            if (k.Value == key)
            {
                return v;
            }
        }

        return null;
    }

    public JsonString? Str(string key) => Get(key) as JsonString;

    public IEnumerable<JsonObject> Objects(string key) => (Get(key) as JsonArray)?.Items.OfType<JsonObject>() ?? [];
}

internal sealed class JsonArray(int start, int end, List<JsonNode> items) : JsonNode(start, end)
{
    public List<JsonNode> Items { get; } = items;
}

/// <summary>A number, <c>true</c>, <c>false</c>, <c>null</c>, or a value skipped because it nests too deeply.</summary>
internal sealed class JsonScalar(int start, int end) : JsonNode(start, end);

/// <summary>
/// A small tolerant JSON reader that keeps source positions (System.Text.Json reports UTF-8 byte offsets and rejects
/// the comments and trailing commas found in hand-written HDI artefacts). It never throws: malformed input yields
/// whatever was read up to the error. Nesting deeper than <see cref="MaxDepth"/> is skipped without recursion.
/// </summary>
internal sealed class MiniJson
{
    private const int MaxDepth = 64;
    private readonly string _s;
    private int _i;

    private MiniJson(string text) => _s = text;

    public static JsonNode? Parse(string text)
    {
        var reader = new MiniJson(text);
        reader.SkipTrivia();
        return reader._i < text.Length ? reader.Value(0) : null;
    }

    private char Peek(int k = 0) => _i + k < _s.Length ? _s[_i + k] : '\0';

    private void SkipTrivia()
    {
        while (_i < _s.Length)
        {
            var c = _s[_i];
            if (char.IsWhiteSpace(c) || c == '﻿')
            {
                _i++;
            }
            else if (c == '/' && Peek(1) == '/')
            {
                var e = _s.IndexOf('\n', _i);
                _i = e < 0 ? _s.Length : e;
            }
            else if (c == '/' && Peek(1) == '*')
            {
                var e = _s.IndexOf("*/", _i + 2, StringComparison.Ordinal);
                _i = e < 0 ? _s.Length : e + 2;
            }
            else
            {
                return;
            }
        }
    }

    private JsonNode Value(int depth)
    {
        SkipTrivia();
        var start = _i;
        if (depth > MaxDepth && Peek() is '{' or '[')
        {
            SkipNested();
            return new JsonScalar(start, _i);
        }

        switch (Peek())
        {
            case '{':
                return Object(depth);
            case '[':
                return Array(depth);
            case '"':
                return String();
            default:
                while (_i < _s.Length && !(_s[_i] is ',' or '}' or ']' or ':' || char.IsWhiteSpace(_s[_i])))
                {
                    _i++;
                }

                if (_i == start && _i < _s.Length)
                {
                    _i++; // stray character
                }

                return new JsonScalar(start, _i);
        }
    }

    private JsonObject Object(int depth)
    {
        var start = _i;
        _i++; // {
        var members = new List<(JsonString, JsonNode)>();
        while (true)
        {
            SkipTrivia();
            if (_i >= _s.Length)
            {
                break;
            }

            if (Peek() == '}')
            {
                _i++;
                break;
            }

            if (Peek() == ',')
            {
                _i++;
                continue;
            }

            if (Peek() != '"')
            {
                // Malformed member: skip to the next separator.
                var before = _i;
                Value(depth + 1);
                if (_i == before)
                {
                    _i++;
                }

                continue;
            }

            var key = String();
            SkipTrivia();
            if (Peek() != ':')
            {
                continue;
            }

            _i++;
            members.Add((key, Value(depth + 1)));
        }

        return new JsonObject(start, _i, members);
    }

    private JsonArray Array(int depth)
    {
        var start = _i;
        _i++; // [
        var items = new List<JsonNode>();
        while (true)
        {
            SkipTrivia();
            if (_i >= _s.Length)
            {
                break;
            }

            if (Peek() == ']')
            {
                _i++;
                break;
            }

            if (Peek() == ',')
            {
                _i++;
                continue;
            }

            var before = _i;
            items.Add(Value(depth + 1));
            if (_i == before)
            {
                _i++;
            }
        }

        return new JsonArray(start, _i, items);
    }

    private JsonString String()
    {
        _i++; // "
        var contentStart = _i;
        var b = new StringBuilder();
        while (_i < _s.Length && _s[_i] != '"')
        {
            var c = _s[_i];
            if (c == '\n')
            {
                break; // unterminated
            }

            if (c == '\\' && _i + 1 < _s.Length)
            {
                var e = _s[_i + 1];
                _i += 2;
                switch (e)
                {
                    case 'n':
                        b.Append('\n');
                        break;
                    case 't':
                        b.Append('\t');
                        break;
                    case 'r':
                        b.Append('\r');
                        break;
                    case 'b':
                        b.Append('\b');
                        break;
                    case 'f':
                        b.Append('\f');
                        break;
                    case 'u' when _i + 4 <= _s.Length && int.TryParse(_s.AsSpan(_i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code):
                        b.Append((char)code);
                        _i += 4;
                        break;
                    default:
                        b.Append(e);
                        break;
                }

                continue;
            }

            b.Append(c);
            _i++;
        }

        var contentEnd = _i;
        if (_i < _s.Length && _s[_i] == '"')
        {
            _i++;
        }

        return new JsonString(contentStart, contentEnd, b.ToString());
    }

    /// <summary>Skips a balanced <c>{}</c>/<c>[]</c> value iteratively (strings are honoured).</summary>
    private void SkipNested()
    {
        var depth = 0;
        while (_i < _s.Length)
        {
            var c = _s[_i];
            if (c == '"')
            {
                String();
                continue;
            }

            _i++;
            if (c is '{' or '[')
            {
                depth++;
            }
            else if (c is '}' or ']' && --depth <= 0)
            {
                return;
            }
        }
    }
}
