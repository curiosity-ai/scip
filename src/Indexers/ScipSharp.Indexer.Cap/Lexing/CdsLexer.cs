using System.Text;

namespace ScipSharp.Indexer.Cap.Lexing;

/// <summary>
/// Tokenizer for CDL (CDS Definition Language) including embedded CQL/CXL. Comments are dropped except for
/// <c>/** … */</c> doc comments, which are attached to the following token. The lexer never fails: unterminated
/// constructs end at the end of the line (strings) or file (comments).
/// </summary>
public static class CdsLexer
{
    private static readonly string[] MultiCharPunctuation = ["...", "..", "::", "<=", ">=", "<>", "!=", "==", "||", "=>"];

    public static List<Token> Tokenize(string text)
    {
        var tokens = new List<Token>();
        var i = 0;
        string? pendingDoc = null;
        while (true)
        {
            // Whitespace and comments.
            while (i < text.Length)
            {
                var c = text[i];
                if (char.IsWhiteSpace(c) || c == '﻿')
                {
                    i++;
                }
                else if (c == '/' && At(text, i + 1) == '/')
                {
                    while (i < text.Length && text[i] != '\n')
                    {
                        i++;
                    }
                }
                else if (c == '/' && At(text, i + 1) == '*')
                {
                    var start = i;
                    var close = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    var end = close < 0 ? text.Length : close + 2;
                    if (At(text, start + 2) == '*' && At(text, start + 3) != '/' && end - start >= 5)
                    {
                        pendingDoc = CleanDocComment(text.AsSpan(start + 3, Math.Max(0, (close < 0 ? text.Length : close) - start - 3)));
                    }

                    i = end;
                }
                else
                {
                    break;
                }
            }

            if (i >= text.Length)
            {
                tokens.Add(new Token(TokenKind.EndOfFile, text.Length, text.Length, "", pendingDoc));
                return tokens;
            }

            var tokenStart = i;
            var ch = text[i];
            Token token;
            if (IsIdentifierStart(ch))
            {
                i++;
                while (i < text.Length && IsIdentifierPart(text[i]))
                {
                    i++;
                }

                var word = text[tokenStart..i];
                if (At(text, i) == '\'' && IsLiteralPrefix(word))
                {
                    var (end, value) = ReadQuoted(text, i, '\'');
                    i = end;
                    token = new Token(TokenKind.String, tokenStart, i, value, pendingDoc);
                }
                else
                {
                    token = new Token(TokenKind.Identifier, tokenStart, i, word, pendingDoc);
                }
            }
            else if (ch == '!' && At(text, i + 1) == '[')
            {
                var b = new StringBuilder();
                i += 2;
                while (i < text.Length && text[i] != '\n')
                {
                    if (text[i] == ']')
                    {
                        if (At(text, i + 1) == ']')
                        {
                            b.Append(']');
                            i += 2;
                            continue;
                        }

                        i++;
                        break;
                    }

                    b.Append(text[i]);
                    i++;
                }

                token = new Token(TokenKind.DelimitedIdentifier, tokenStart, i, b.ToString(), pendingDoc);
            }
            else if (ch == '"')
            {
                var (end, value) = ReadQuoted(text, i, '"');
                i = end;
                token = new Token(TokenKind.DelimitedIdentifier, tokenStart, i, value, pendingDoc);
            }
            else if (ch == '\'')
            {
                var (end, value) = ReadQuoted(text, i, '\'');
                i = end;
                token = new Token(TokenKind.String, tokenStart, i, value, pendingDoc);
            }
            else if (ch == '`')
            {
                var (end, value) = ReadBacktick(text, i);
                i = end;
                token = new Token(TokenKind.String, tokenStart, i, value, pendingDoc);
            }
            else if (char.IsAsciiDigit(ch) || (ch == '.' && char.IsAsciiDigit(At(text, i + 1)) && !PrecededByDot(tokens, tokenStart)))
            {
                i = ReadNumber(text, i);
                token = new Token(TokenKind.Number, tokenStart, i, text[tokenStart..i], pendingDoc);
            }
            else
            {
                var punct = MultiCharPunctuation.FirstOrDefault(p => string.CompareOrdinal(text, i, p, 0, p.Length) == 0);
                if (punct is null)
                {
                    // Keep surrogate pairs together so that offsets stay on character boundaries.
                    var len = char.IsHighSurrogate(ch) && char.IsLowSurrogate(At(text, i + 1)) ? 2 : 1;
                    punct = text.Substring(i, len);
                }

                i += punct.Length;
                token = new Token(TokenKind.Punctuation, tokenStart, i, punct, pendingDoc);
            }

            pendingDoc = null;
            tokens.Add(token);
        }
    }

    private static bool PrecededByDot(List<Token> tokens, int start) =>
        tokens.Count > 0 && tokens[^1].End == start && tokens[^1].Kind == TokenKind.Identifier;

    private static char At(string text, int i) => i >= 0 && i < text.Length ? text[i] : '\0';

    public static bool IsIdentifierStart(char c) => c is '_' or '$' || char.IsAsciiLetter(c) || (c > 127 && char.IsLetter(c));

    public static bool IsIdentifierPart(char c) => c is '_' or '$' || char.IsAsciiLetterOrDigit(c) || (c > 127 && char.IsLetterOrDigit(c));

    private static bool IsLiteralPrefix(string word) =>
        word.Equals("x", StringComparison.OrdinalIgnoreCase)
        || word.Equals("date", StringComparison.OrdinalIgnoreCase)
        || word.Equals("time", StringComparison.OrdinalIgnoreCase)
        || word.Equals("timestamp", StringComparison.OrdinalIgnoreCase);

    /// <summary>Reads a string delimited by <paramref name="quote"/> (doubled to escape it); ends at a newline when unterminated.</summary>
    private static (int End, string Value) ReadQuoted(string text, int i, char quote)
    {
        var b = new StringBuilder();
        i++;
        while (i < text.Length)
        {
            var c = text[i];
            if (c == quote)
            {
                if (At(text, i + 1) == quote)
                {
                    b.Append(quote);
                    i += 2;
                    continue;
                }

                return (i + 1, b.ToString());
            }

            if (c == '\n')
            {
                return (i, b.ToString());
            }

            b.Append(c);
            i++;
        }

        return (i, b.ToString());
    }

    /// <summary>Reads a backtick string (single or triple backticks, backslash escapes, may span lines).</summary>
    private static (int End, string Value) ReadBacktick(string text, int i)
    {
        var triple = string.CompareOrdinal(text, i, "```", 0, 3) == 0;
        var delimiter = triple ? "```" : "`";
        i += delimiter.Length;
        var b = new StringBuilder();
        while (i < text.Length)
        {
            if (text[i] == '\\' && i + 1 < text.Length)
            {
                b.Append(text[i + 1]);
                i += 2;
                continue;
            }

            if (string.CompareOrdinal(text, i, delimiter, 0, delimiter.Length) == 0)
            {
                return (i + delimiter.Length, b.ToString());
            }

            b.Append(text[i]);
            i++;
        }

        return (i, b.ToString());
    }

    private static int ReadNumber(string text, int i)
    {
        while (char.IsAsciiDigit(At(text, i)))
        {
            i++;
        }

        if (At(text, i) == '.' && char.IsAsciiDigit(At(text, i + 1)))
        {
            i++;
            while (char.IsAsciiDigit(At(text, i)))
            {
                i++;
            }
        }

        if (At(text, i) is 'e' or 'E' && (char.IsAsciiDigit(At(text, i + 1)) || (At(text, i + 1) is '+' or '-' && char.IsAsciiDigit(At(text, i + 2)))))
        {
            i += 2;
            while (char.IsAsciiDigit(At(text, i)))
            {
                i++;
            }
        }

        return i;
    }

    /// <summary>Strips the leading <c>*</c> decoration of each line of a doc comment body.</summary>
    public static string CleanDocComment(ReadOnlySpan<char> body)
    {
        var lines = body.ToString().Replace("\r", "", StringComparison.Ordinal).Split('\n');
        var b = new StringBuilder();
        foreach (var raw in lines)
        {
            var line = raw.TrimStart();
            if (line.StartsWith('*'))
            {
                line = line[1..];
                if (line.StartsWith(' '))
                {
                    line = line[1..];
                }
            }

            if (b.Length > 0)
            {
                b.Append('\n');
            }

            b.Append(line.TrimEnd());
        }

        return b.ToString().Trim('\n', ' ');
    }
}
