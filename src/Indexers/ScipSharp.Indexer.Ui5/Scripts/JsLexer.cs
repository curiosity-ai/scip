namespace ScipSharp.Indexer.Ui5.Scripts;

internal enum TokenKind
{
    Identifier,
    String,

    /// <summary>A complete template chunk: <c>`…`</c> or the tail <c>}…`</c> after a substitution.</summary>
    Template,

    /// <summary>A template chunk that opens a substitution: <c>`…${</c> or <c>}…${</c>.</summary>
    TemplateHead,
    Number,
    Punctuator,
    Regex,
    PrivateName,
}

/// <summary>A JavaScript/TypeScript token: [Start, End) in the source; <see cref="NewLineBefore"/> for ASI-like decisions.</summary>
internal readonly record struct JsToken(TokenKind Kind, int Start, int End, bool NewLineBefore);

/// <summary>
/// A linear, non-recursive JavaScript/TypeScript tokenizer: comments are skipped, strings and regular expressions are
/// single tokens, template literals are split into chunks around their <c>${…}</c> substitutions, whose contents are
/// tokenized like any other code (nesting is tracked with an explicit stack). It is not a validating lexer: anything
/// unexpected becomes a one-character punctuator.
/// </summary>
internal static class JsLexer
{
    private static readonly string[] Punctuators =
    [
        ">>>=", "...", "===", "!==", "**=", "<<=", ">>=", ">>>", "&&=", "||=", "??=",
        "=>", "==", "!=", "<=", ">=", "&&", "||", "??", "?.", "++", "--", "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=", "**", "<<", ">>",
    ];

    private static readonly HashSet<string> RegexPrefixKeywords = new(StringComparer.Ordinal)
    {
        "return", "typeof", "instanceof", "in", "of", "new", "delete", "void", "throw", "case", "do", "else", "yield", "await",
    };

    public static List<JsToken> Tokenize(string text)
    {
        var tokens = new List<JsToken>(text.Length / 4);
        // One entry per open template substitution: the number of `{` opened inside it and not yet closed.
        var substitutions = new Stack<int>();
        var i = 0;
        var n = text.Length;
        var newLine = true;
        while (i < n)
        {
            var c = text[i];
            if (c == '\n')
            {
                newLine = true;
                i++;
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c == '/' && i + 1 < n && text[i + 1] == '/')
            {
                var nl = text.IndexOf('\n', i);
                i = nl < 0 ? n : nl;
                continue;
            }

            if (c == '/' && i + 1 < n && text[i + 1] == '*')
            {
                var close = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                var end = close < 0 ? n : close + 2;
                if (text.AsSpan(i, end - i).Contains('\n'))
                {
                    newLine = true;
                }

                i = end;
                continue;
            }

            var start = i;
            TokenKind kind;
            if (c is '\'' or '"')
            {
                i = SkipString(text, i);
                kind = TokenKind.String;
            }
            else if (c == '`' || (c == '}' && substitutions.Count > 0 && substitutions.Peek() == 0))
            {
                if (c == '}')
                {
                    substitutions.Pop();
                }

                (i, var head) = TemplateChunk(text, i);
                kind = head ? TokenKind.TemplateHead : TokenKind.Template;
                if (head)
                {
                    substitutions.Push(0);
                }
            }
            else if (IsIdentStart(c) || c == '\\')
            {
                i++;
                while (i < n && IsIdentPart(text[i]))
                {
                    i++;
                }

                kind = TokenKind.Identifier;
            }
            else if (c == '#' && i + 1 < n && IsIdentStart(text[i + 1]))
            {
                i += 2;
                while (i < n && IsIdentPart(text[i]))
                {
                    i++;
                }

                kind = TokenKind.PrivateName;
            }
            else if (char.IsAsciiDigit(c) || (c == '.' && i + 1 < n && char.IsAsciiDigit(text[i + 1])))
            {
                i++;
                while (i < n && (char.IsAsciiLetterOrDigit(text[i]) || text[i] is '.' or '_'))
                {
                    i++;
                }

                kind = TokenKind.Number;
            }
            else if (c == '/' && RegexAllowed(text, tokens) && SkipRegex(text, i) is var re and > 0)
            {
                i = re;
                kind = TokenKind.Regex;
            }
            else
            {
                var len = 1;
                foreach (var p in Punctuators)
                {
                    if (string.CompareOrdinal(text, i, p, 0, p.Length) == 0)
                    {
                        len = p.Length;
                        break;
                    }
                }

                // `a?.5:b` is a conditional, not optional chaining.
                if (len == 2 && c == '?' && text[i + 1] == '.' && i + 2 < n && char.IsAsciiDigit(text[i + 2]))
                {
                    len = 1;
                }

                if (substitutions.Count > 0 && len == 1 && c is '{' or '}')
                {
                    substitutions.Push(substitutions.Pop() + (c == '{' ? 1 : -1));
                }

                i += len;
                kind = TokenKind.Punctuator;
            }

            tokens.Add(new JsToken(kind, start, i, newLine));
            newLine = false;
        }

        return tokens;
    }

    public static bool IsIdentStart(char c) => char.IsLetter(c) || c is '_' or '$';

    public static bool IsIdentPart(char c) => char.IsLetterOrDigit(c) || c is '_' or '$' or '‌' or '‍';

    private static int SkipString(string text, int i)
    {
        var quote = text[i++];
        while (i < text.Length && text[i] != quote && text[i] != '\n')
        {
            i += text[i] == '\\' ? 2 : 1;
        }

        return Math.Min(text.Length, i + 1);
    }

    /// <summary>A template chunk starting at a backtick or at the <c>}</c> closing a substitution: its end, and whether it opens a substitution.</summary>
    private static (int End, bool Head) TemplateChunk(string text, int i)
    {
        var n = text.Length;
        var j = i + 1;
        while (j < n)
        {
            var c = text[j];
            if (c == '\\')
            {
                j += 2;
            }
            else if (c == '`')
            {
                return (j + 1, false);
            }
            else if (c == '$' && j + 1 < n && text[j + 1] == '{')
            {
                return (j + 2, true);
            }
            else
            {
                j++;
            }
        }

        return (n, false);
    }

    private static bool RegexAllowed(string text, List<JsToken> tokens)
    {
        if (tokens.Count == 0)
        {
            return true;
        }

        var prev = tokens[^1];
        var s = text.AsSpan(prev.Start, prev.End - prev.Start);
        return prev.Kind switch
        {
            TokenKind.Punctuator => !(s is ")" or "]" or "}" or "++" or "--"),
            TokenKind.Identifier => RegexPrefixKeywords.Contains(s.ToString()),
            TokenKind.TemplateHead => true,
            _ => false,
        };
    }

    /// <summary>The end of a regular expression literal starting at <paramref name="i"/>, or -1 when there is none on this line.</summary>
    private static int SkipRegex(string text, int i)
    {
        var inClass = false;
        for (var j = i + 1; j < text.Length; j++)
        {
            var c = text[j];
            if (c is '\n' or '\r')
            {
                return -1;
            }

            if (c == '\\')
            {
                j++;
            }
            else if (c == '[')
            {
                inClass = true;
            }
            else if (c == ']')
            {
                inClass = false;
            }
            else if (c == '/' && !inClass)
            {
                j++;
                while (j < text.Length && IsIdentPart(text[j]))
                {
                    j++;
                }

                return j;
            }
        }

        return -1;
    }
}
