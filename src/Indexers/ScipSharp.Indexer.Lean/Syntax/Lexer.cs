using System.Text;

namespace ScipSharp.Indexer.Lean.Syntax;

/// <summary>
/// Lean 4 tokenizer following <c>Lean.Parser.Basic</c> (<c>identFn</c>, <c>whitespace</c>, <c>numberLit</c>, <c>strLit</c>) and
/// the identifier character classes of <c>Init/Meta/Defs.lean</c> (<c>isIdFirst</c>, <c>isIdRest</c>, <c>isLetterLike</c>,
/// <c>isSubScriptAlnum</c>, «guillemet» escapes). Positions are UTF-16 offsets, so astral letter-like characters
/// (<c>𝓞</c>, <c>𝔽</c>) count as two code units, as SCIP's UTF-16 position encoding requires.
/// </summary>
internal sealed class Lexer
{
    /// <summary>Identifier-shaped tokens of the token table (reserved words): an identifier equal to one is a keyword.</summary>
    public static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        // terms
        "fun", "λ", "let", "have", "show", "from", "by", "at", "if", "then", "else", "do", "match", "with", "where", "in",
        "for", "unless", "return", "mut", "try", "catch", "finally", "break", "continue", "suffices", "calc", "nomatch",
        "nofun", "termination_by", "decreasing_by", "Type", "Sort", "Prop", "sorry", "this", "extends", "using", "only",
        "generalizing", "says", "hiding", "renaming", "to", "deriving",
        // commands and modifiers
        "instance", "class", "structure", "inductive", "coinductive", "theorem", "lemma", "def", "abbrev", "axiom", "opaque",
        "example", "namespace", "section", "end", "open", "export", "variable", "universe", "import", "private", "protected",
        "public", "noncomputable", "partial", "unsafe", "nonrec", "macro", "macro_rules", "syntax", "notation", "infix",
        "infixl", "infixr", "prefix", "postfix", "local", "scoped", "attribute", "set_option", "mutual", "elab", "elab_rules",
        "declare_syntax_cat", "initialize", "builtin_initialize", "prelude", "module", "meta", "include", "omit", "recall",
        "irreducible_def", "alias", "run_cmd", "binder_predicate", "notation3", "add_decl_doc",
    };

    private static readonly string[] MultiSymbols =
    [
        "...", "<;>", ":=", "::", "=>", "->", "<-", "<->", "..", "@[", ".{", "%[", "#[", "|>", "<|", "∀ᶠ", "∃ᶠ", "∃!", "∑'", "∏'",
        "Σ'", "Π'", "≠", "≤", "≥", "++", "&&", "||", "==", "!=", "^^", ">>=", ">>", "<<", "$(",
    ];

    /// <summary>Opening bracket → closing bracket.</summary>
    public static readonly Dictionary<string, string> Brackets = new(StringComparer.Ordinal)
    {
        ["("] = ")", ["["] = "]", ["{"] = "}", ["⟨"] = "⟩", ["⦃"] = "⦄", ["⟦"] = "⟧", ["@["] = "]", ["%["] = "]",
        ["#["] = "]", [".{"] = "}", ["⌊"] = "⌋", ["⌈"] = "⌉", ["⁅"] = "⁆", ["$("] = ")", ["`("] = ")",
    };

    private readonly string _text;
    private readonly HashSet<string> _extraTokens;
    private readonly List<Token> _tokens = [];
    private int _pos;
    private bool _space = true;

    private Lexer(string text, HashSet<string>? extraTokens)
    {
        _text = text;
        _extraTokens = extraTokens ?? [];
    }

    /// <summary>
    /// Tokenizes <paramref name="text"/>. <paramref name="extraTokens"/> are atoms declared by the project's own notations
    /// (Lean adds them to the token table): an identifier equal to one becomes a keyword, and symbol atoms are matched
    /// longest-first.
    /// </summary>
    public static List<Token> Lex(string text, HashSet<string>? extraTokens = null)
    {
        var lexer = new Lexer(text, extraTokens);
        lexer.Run();
        lexer.Finish();
        return lexer._tokens;
    }

    // ---- character classes (Init/Meta/Defs.lean) ----

    public static bool IsLetterLike(int c) =>
        (c >= 0x3b1 && c <= 0x3c9 && c != 0x3bb) ||
        (c >= 0x391 && c <= 0x3A9 && c != 0x3A0 && c != 0x3A3) ||
        (c >= 0x3ca && c <= 0x3fb) ||
        (c >= 0x1f00 && c <= 0x1ffe) ||
        (c >= 0x2100 && c <= 0x214f) ||
        (c >= 0x1d49c && c <= 0x1d59f) ||
        (c >= 0x00c0 && c <= 0x00ff && c != 0x00d7 && c != 0x00f7) ||
        (c >= 0x0100 && c <= 0x017f);

    public static bool IsNumericSubscript(int c) => c >= 0x2080 && c <= 0x2089;

    public static bool IsSubScriptAlnum(int c) =>
        IsNumericSubscript(c) || (c >= 0x2090 && c <= 0x209c) || (c >= 0x1d62 && c <= 0x1d6a) || c == 0x2c7c;

    private static bool IsAsciiAlpha(int c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

    public static bool IsIdFirst(int c) => IsAsciiAlpha(c) || c == '_' || IsLetterLike(c);

    public static bool IsIdRest(int c) =>
        IsAsciiAlpha(c) || (c >= '0' && c <= '9') || c == '_' || c == '\'' || c == '!' || c == '?' || IsLetterLike(c) || IsSubScriptAlnum(c);

    private int CodePointAt(int i)
    {
        if (i >= _text.Length)
        {
            return -1;
        }

        var c = _text[i];
        return char.IsHighSurrogate(c) && i + 1 < _text.Length && char.IsLowSurrogate(_text[i + 1])
            ? char.ConvertToUtf32(c, _text[i + 1])
            : c;
    }

    private static int Width(int cp) => cp > 0xFFFF ? 2 : 1;

    private char Peek(int ahead = 0) => _pos + ahead < _text.Length ? _text[_pos + ahead] : '\0';

    private void Add(TokenKind kind, int start, NamePart[]? parts = null)
    {
        _tokens.Add(new Token(kind, _text[start.._pos], start, _pos) { Parts = parts, SpaceBefore = _space });
        _space = false;
    }

    private void Run()
    {
        while (_pos < _text.Length)
        {
            var c = _text[_pos];
            if (c is ' ' or '\t' or '\r' or '\n' or '\f')
            {
                _pos++;
                _space = true;
                continue;
            }

            if (c == '-' && Peek(1) == '-')
            {
                while (_pos < _text.Length && _text[_pos] != '\n')
                {
                    _pos++;
                }

                _space = true;
                continue;
            }

            if (c == '/' && Peek(1) == '-')
            {
                var start = _pos;
                var kind = Peek(2) == '-' && Peek(3) != '/' ? TokenKind.DocComment : Peek(2) == '!' ? TokenKind.ModuleDoc : (TokenKind?)null;
                SkipBlockComment();
                if (kind is { } k)
                {
                    Add(k, start);
                }

                _space = true;
                continue;
            }

            LexToken();
        }
    }

    private void SkipBlockComment()
    {
        _pos += 2;
        var depth = 1;
        while (_pos < _text.Length && depth > 0)
        {
            if (_text[_pos] == '/' && Peek(1) == '-')
            {
                depth++;
                _pos += 2;
            }
            else if (_text[_pos] == '-' && Peek(1) == '/')
            {
                depth--;
                _pos += 2;
            }
            else
            {
                _pos++;
            }
        }
    }

    private void LexToken()
    {
        var start = _pos;
        var c = _text[_pos];
        var cp = CodePointAt(_pos);

        if (c == '"')
        {
            SkipString();
            Add(TokenKind.String, start);
            return;
        }

        if (c == 'r' && (Peek(1) == '"' || (Peek(1) == '#' && RawStringAhead(1))))
        {
            _pos++;
            SkipRawString();
            Add(TokenKind.String, start);
            return;
        }

        if (c == '\'' && CharLiteralAhead())
        {
            SkipCharLiteral();
            Add(TokenKind.Char, start);
            return;
        }

        if (c is >= '0' and <= '9')
        {
            SkipNumber();
            Add(TokenKind.Number, start);
            return;
        }

        if (c == '`' && (Peek(1) == '(' || (Peek(1) is not '`' && !IsIdFirst(CodePointAt(_pos + 1)) && Peek(1) != '«')))
        {
            if (Peek(1) == '(')
            {
                _pos += 2;
                Add(TokenKind.Symbol, start);
                return;
            }

            _pos++;
            Add(TokenKind.Symbol, start);
            return;
        }

        if (c == '`')
        {
            // `name, ``name, `(quotation); a name literal may carry a dotted identifier
            _pos++;
            if (Peek() == '`')
            {
                _pos++;
            }

            if (IsIdFirst(CodePointAt(_pos)) || Peek() == '«')
            {
                ReadIdentParts();
            }

            Add(TokenKind.NameLiteral, start);
            return;
        }

        if (c == '?' && (IsIdFirst(CodePointAt(_pos + 1)) || Peek(1) == '«'))
        {
            _pos++;
            ReadIdentParts();
            Add(TokenKind.Hole, start);
            return;
        }

        if (c == '#' && IsAsciiAlpha(Peek(1)))
        {
            // #check, #eval, #print, ...: hash commands are tokens
            _pos++;
            while (_pos < _text.Length && IsIdRest(CodePointAt(_pos)))
            {
                _pos += Width(CodePointAt(_pos));
            }

            Add(TokenKind.Keyword, start);
            return;
        }

        if (c == '.' && (IsIdFirst(CodePointAt(_pos + 1)) || Peek(1) == '«') && !(Peek(1) == '.'))
        {
            _pos++;
            var parts = ReadIdentParts();
            Add(TokenKind.DotIdent, start, parts);
            return;
        }

        if (IsIdFirst(cp) || c == '«')
        {
            var parts = ReadIdentParts();
            var text = _text[start.._pos];
            var escaped = text.Contains('«', StringComparison.Ordinal);
            if (text == "_")
            {
                Add(TokenKind.Symbol, start);
                return;
            }

            // `using!`, `only?`: a keyword with a `!`/`?` variant suffix is a token, not an identifier
            if (!escaped && parts.Length == 1 && (Keywords.Contains(text) || _extraTokens.Contains(text)
                || (text.Length > 1 && text[^1] is '!' or '?' && Keywords.Contains(text[..^1]))))
            {
                Add(TokenKind.Keyword, start);
                return;
            }

            // `s!"…"`, `m!"…"`, `f!"…"`: interpolated-string prefixes are tokens
            if (!escaped && parts.Length == 1 && text.EndsWith('!') && Peek() == '"')
            {
                Add(TokenKind.Keyword, start);
                return;
            }

            Add(TokenKind.Ident, start, parts);
            return;
        }

        // symbols: project notation atoms first (longest match), then the built-in multi-character symbols
        var best = 0;
        foreach (var t in _extraTokens)
        {
            if (t.Length > best && !IsIdFirst(CodePointAt(_pos)) && string.CompareOrdinal(_text, _pos, t, 0, t.Length) == 0)
            {
                best = t.Length;
            }
        }

        foreach (var s in MultiSymbols)
        {
            if (s.Length > best && string.CompareOrdinal(_text, _pos, s, 0, s.Length) == 0)
            {
                best = s.Length;
            }
        }

        _pos += best > 0 ? best : Width(cp);
        Add(TokenKind.Symbol, start);
    }

    /// <summary>Reads a possibly dotted identifier at the cursor; a dot continues it only when an identifier part follows.</summary>
    private NamePart[] ReadIdentParts()
    {
        var parts = new List<NamePart>();
        while (true)
        {
            var partStart = _pos;
            string text;
            if (Peek() == '«')
            {
                _pos++;
                var close = _text.IndexOf('»', _pos);
                if (close < 0)
                {
                    close = _text.Length;
                }

                text = _text[_pos..close];
                _pos = Math.Min(close + 1, _text.Length);
            }
            else
            {
                while (_pos < _text.Length && IsIdRest(CodePointAt(_pos)))
                {
                    _pos += Width(CodePointAt(_pos));
                }

                text = _text[partStart.._pos];
            }

            parts.Add(new NamePart(text, partStart, _pos));
            if (Peek() == '.' && (IsIdFirst(CodePointAt(_pos + 1)) || Peek(1) == '«'))
            {
                _pos++;
                continue;
            }

            return [.. parts];
        }
    }

    private void SkipString()
    {
        _pos++;
        while (_pos < _text.Length && _text[_pos] != '"')
        {
            _pos += _text[_pos] == '\\' ? 2 : 1;
        }

        _pos = Math.Min(_pos + 1, _text.Length);
    }

    private bool RawStringAhead(int from)
    {
        var i = _pos + from;
        while (i < _text.Length && _text[i] == '#')
        {
            i++;
        }

        return i < _text.Length && _text[i] == '"';
    }

    private void SkipRawString()
    {
        var hashes = 0;
        while (Peek() == '#')
        {
            hashes++;
            _pos++;
        }

        _pos++; // opening quote
        var close = "\"" + new string('#', hashes);
        var end = _text.IndexOf(close, _pos, StringComparison.Ordinal);
        _pos = end < 0 ? _text.Length : end + close.Length;
    }

    private bool CharLiteralAhead()
    {
        // 'a', '\n', '\x41', '\u{3bb}', '𝓞'
        if (_pos + 2 >= _text.Length)
        {
            return false;
        }

        if (_text[_pos + 1] == '\\')
        {
            var close = _text.IndexOf('\'', _pos + 2);
            return close > 0 && close - _pos <= 12 && !_text.AsSpan(_pos, close - _pos).Contains('\n');
        }

        var width = Width(CodePointAt(_pos + 1));
        return _pos + 1 + width < _text.Length && _text[_pos + 1 + width] == '\'' && _text[_pos + 1] != '\n';
    }

    private void SkipCharLiteral()
    {
        _pos++;
        if (Peek() == '\\')
        {
            _pos = _text.IndexOf('\'', _pos + 2) + 1;
            return;
        }

        _pos += Width(CodePointAt(_pos)) + 1;
    }

    private void SkipNumber()
    {
        if (Peek() == '0' && Peek(1) is 'x' or 'X' or 'b' or 'B' or 'o' or 'O')
        {
            _pos += 2;
            while (_pos < _text.Length && (char.IsAsciiHexDigit(_text[_pos]) || _text[_pos] == '_'))
            {
                _pos++;
            }

            return;
        }

        while (_pos < _text.Length && (char.IsAsciiDigit(_text[_pos]) || _text[_pos] == '_'))
        {
            _pos++;
        }

        if (Peek() == '.' && char.IsAsciiDigit(Peek(1)))
        {
            _pos++;
            while (_pos < _text.Length && char.IsAsciiDigit(_text[_pos]))
            {
                _pos++;
            }
        }

        if (Peek() is 'e' or 'E' && (char.IsAsciiDigit(Peek(1)) || (Peek(1) is '-' or '+' && char.IsAsciiDigit(Peek(2)))))
        {
            _pos += 2;
            while (_pos < _text.Length && char.IsAsciiDigit(_text[_pos]))
            {
                _pos++;
            }
        }
    }

    /// <summary>Lines, columns, first-on-line flags and bracket matching.</summary>
    private void Finish()
    {
        var line = 0;
        var lineStart = 0;
        var scanned = 0;
        var lastLine = -1;
        var stack = new Stack<Token>();
        for (var i = 0; i < _tokens.Count; i++)
        {
            var t = _tokens[i];
            t.Index = i;
            for (; scanned < t.Start; scanned++)
            {
                if (_text[scanned] == '\n')
                {
                    line++;
                    lineStart = scanned + 1;
                }
            }

            t.Line = line;
            t.Column = t.Start - lineStart;
            t.FirstOnLine = line != lastLine;
            lastLine = line;

            // the token itself may span lines (doc comments, strings): advance past it
            for (; scanned < t.End; scanned++)
            {
                if (_text[scanned] == '\n')
                {
                    line++;
                    lineStart = scanned + 1;
                }
            }

            if (line != t.Line)
            {
                lastLine = line;
            }

            if (t.Kind != TokenKind.Symbol)
            {
                continue;
            }

            if (Brackets.ContainsKey(t.Text))
            {
                stack.Push(t);
            }
            else if (t.Text is ")" or "]" or "}" or "⟩" or "⦄" or "⟧" or "⌋" or "⌉" or "⁆" && stack.Count > 0)
            {
                // tolerate mismatches: pop until the matching opener (or leave unmatched if none)
                if (stack.Any(o => Brackets[o.Text] == t.Text))
                {
                    while (stack.Count > 0)
                    {
                        var open = stack.Pop();
                        if (Brackets[open.Text] == t.Text)
                        {
                            open.Match = i;
                            t.Match = open.Index;
                            break;
                        }
                    }
                }
            }
        }
    }

    /// <summary>Normalizes whitespace runs to single spaces (signatures in hover text).</summary>
    public static string Squash(string s)
    {
        var sb = new StringBuilder(s.Length);
        var space = false;
        foreach (var c in s)
        {
            if (char.IsWhiteSpace(c))
            {
                space = sb.Length > 0;
                continue;
            }

            if (space)
            {
                sb.Append(' ');
                space = false;
            }

            sb.Append(c);
        }

        return sb.ToString();
    }
}
