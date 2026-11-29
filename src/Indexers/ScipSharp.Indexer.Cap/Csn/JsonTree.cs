using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace ScipSharp.Indexer.Cap.Csn;

/// <summary>A JSON value with source offsets (UTF-16, end exclusive).</summary>
internal abstract record JsonNode(int Start, int End);

internal sealed record JsonProperty(string Key, int KeyStart, int KeyEnd, bool KeyIsExact, JsonNode Value);

internal sealed record JsonObject(List<JsonProperty> Properties, int Start, int End) : JsonNode(Start, End)
{
    public JsonNode? this[string key] => Properties.FirstOrDefault(p => p.Key == key)?.Value;
}

internal sealed record JsonArray(List<JsonNode> Items, int Start, int End) : JsonNode(Start, End);

/// <summary>A string; <see cref="IsExact"/> when the content has no escapes, so that content offsets equal source offsets.</summary>
internal sealed record JsonString(string Value, bool IsExact, int Start, int End) : JsonNode(Start, End)
{
    public int ContentStart => Start + 1;
}

internal sealed record JsonLiteral(string Raw, int Start, int End) : JsonNode(Start, End);

/// <summary>A small, tolerant JSON parser that keeps offsets (System.Text.Json does not expose UTF-16 positions).</summary>
internal sealed class JsonTree
{
    private const int MaxDepth = 400;
    private readonly string _text;
    private int _pos;
    private int _depth;

    private JsonTree(string text) => _text = text;

    public static JsonNode? Parse(string text)
    {
        var p = new JsonTree(text);
        p.SkipWhitespace();
        return p._pos < text.Length ? p.ParseValue() : null;
    }

    private void SkipWhitespace()
    {
        while (_pos < _text.Length)
        {
            var c = _text[_pos];
            if (char.IsWhiteSpace(c) || c == '﻿')
            {
                _pos++;
            }
            else if (c == '/' && _pos + 1 < _text.Length && _text[_pos + 1] == '/')
            {
                while (_pos < _text.Length && _text[_pos] != '\n')
                {
                    _pos++;
                }
            }
            else
            {
                break;
            }
        }
    }

    private JsonNode? ParseValue()
    {
        SkipWhitespace();
        if (_pos >= _text.Length)
        {
            return null;
        }

        var c = _text[_pos];
        if ((c == '{' || c == '[') && (_depth >= MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack()))
        {
            var start = _pos;
            SkipNested();
            return new JsonLiteral("", start, _pos);
        }

        return c switch
        {
            '{' => ParseObject(),
            '[' => ParseArray(),
            '"' => ParseString(),
            _ => ParseLiteral(),
        };
    }

    /// <summary>Skips a nested object/array iteratively (too deep to parse).</summary>
    private void SkipNested()
    {
        var depth = 0;
        while (_pos < _text.Length)
        {
            var c = _text[_pos];
            if (c == '"')
            {
                ParseString();
                continue;
            }

            if (c is '{' or '[')
            {
                depth++;
            }
            else if (c is '}' or ']')
            {
                depth--;
                if (depth == 0)
                {
                    _pos++;
                    return;
                }
            }

            _pos++;
        }
    }

    private JsonObject ParseObject()
    {
        var start = _pos++;
        _depth++;
        var props = new List<JsonProperty>();
        while (true)
        {
            SkipWhitespace();
            if (_pos >= _text.Length)
            {
                break;
            }

            if (_text[_pos] == '}')
            {
                _pos++;
                break;
            }

            if (_text[_pos] == ',')
            {
                _pos++;
                continue;
            }

            if (_text[_pos] != '"')
            {
                // Not JSON: skip to the next separator.
                _pos++;
                continue;
            }

            var key = ParseString();
            SkipWhitespace();
            if (_pos < _text.Length && _text[_pos] == ':')
            {
                _pos++;
            }

            var value = ParseValue() ?? new JsonLiteral("null", _pos, _pos);
            props.Add(new JsonProperty(key.Value, key.Start, key.End, key.IsExact, value));
        }

        _depth--;
        return new JsonObject(props, start, _pos);
    }

    private JsonArray ParseArray()
    {
        var start = _pos++;
        _depth++;
        var items = new List<JsonNode>();
        while (true)
        {
            SkipWhitespace();
            if (_pos >= _text.Length)
            {
                break;
            }

            if (_text[_pos] == ']')
            {
                _pos++;
                break;
            }

            if (_text[_pos] == ',')
            {
                _pos++;
                continue;
            }

            var before = _pos;
            if (ParseValue() is { } v)
            {
                items.Add(v);
            }

            if (_pos == before)
            {
                _pos++;
            }
        }

        _depth--;
        return new JsonArray(items, start, _pos);
    }

    private JsonString ParseString()
    {
        var start = _pos++;
        var b = new StringBuilder();
        var exact = true;
        while (_pos < _text.Length)
        {
            var c = _text[_pos];
            if (c == '"')
            {
                _pos++;
                return new JsonString(b.ToString(), exact, start, _pos);
            }

            if (c == '\\' && _pos + 1 < _text.Length)
            {
                exact = false;
                var e = _text[_pos + 1];
                _pos += 2;
                switch (e)
                {
                    case 'n': b.Append('\n'); break;
                    case 't': b.Append('\t'); break;
                    case 'r': b.Append('\r'); break;
                    case 'b': b.Append('\b'); break;
                    case 'f': b.Append('\f'); break;
                    case 'u' when _pos + 4 <= _text.Length && int.TryParse(_text.AsSpan(_pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code):
                        b.Append((char)code);
                        _pos += 4;
                        break;
                    default: b.Append(e); break;
                }

                continue;
            }

            if (c == '\n')
            {
                break;
            }

            b.Append(c);
            _pos++;
        }

        return new JsonString(b.ToString(), false, start, _pos);
    }

    private JsonLiteral ParseLiteral()
    {
        var start = _pos;
        while (_pos < _text.Length && !char.IsWhiteSpace(_text[_pos]) && _text[_pos] is not (',' or '}' or ']' or ':'))
        {
            _pos++;
        }

        if (_pos == start)
        {
            _pos++;
        }

        return new JsonLiteral(_text[start.._pos], start, _pos);
    }
}
