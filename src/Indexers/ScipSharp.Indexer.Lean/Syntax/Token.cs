namespace ScipSharp.Indexer.Lean.Syntax;

internal enum TokenKind
{
    /// <summary>An identifier, possibly dotted (<c>Nat.succ</c>) and with «escaped» components.</summary>
    Ident,

    /// <summary>An identifier-shaped token of the token table (<c>fun</c>, <c>theorem</c>, <c>by</c>, ...).</summary>
    Keyword,

    /// <summary><c>.name</c>: anonymous-constructor / generalized field notation, resolved by the expected type.</summary>
    DotIdent,

    /// <summary>Any other token: punctuation, operators, brackets.</summary>
    Symbol,

    Number,
    String,
    Char,

    /// <summary><c>`name</c> / <c>``name</c> name literals.</summary>
    NameLiteral,

    /// <summary><c>?x</c> / <c>?_</c> synthetic holes.</summary>
    Hole,

    /// <summary><c>/-- … -/</c>.</summary>
    DocComment,

    /// <summary><c>/-! … -/</c>.</summary>
    ModuleDoc,
}

/// <summary>One component of a dotted identifier: its text (without «») and its span in the source.</summary>
internal readonly record struct NamePart(string Text, int Start, int End);

/// <summary>A lexed token. Offsets are UTF-16 indices into the file text.</summary>
internal sealed class Token(TokenKind kind, string text, int start, int end)
{
    public TokenKind Kind { get; set; } = kind;

    public string Text { get; } = text;

    public int Start { get; } = start;

    public int End { get; } = end;

    /// <summary>Components of an identifier (null for other tokens).</summary>
    public NamePart[]? Parts { get; init; }

    /// <summary>The first token on its source line.</summary>
    public bool FirstOnLine { get; set; }

    /// <summary>UTF-16 column of the token start.</summary>
    public int Column { get; set; }

    public int Line { get; set; }

    /// <summary>Whitespace or a comment precedes the token.</summary>
    public bool SpaceBefore { get; set; }

    /// <summary>Index in the token list.</summary>
    public int Index { get; set; }

    /// <summary>Index of the matching bracket for openers and closers, else -1.</summary>
    public int Match { get; set; } = -1;

    public bool Is(string text) => Text == text && Kind is TokenKind.Keyword or TokenKind.Symbol;

    public bool IsIdent => Kind == TokenKind.Ident;

    /// <summary>The identifier as a Lean name string (components joined with '.').</summary>
    public string Name => Parts is null ? Text : string.Join('.', Parts.Select(static p => p.Text));

    public override string ToString() => $"{Kind} '{Text}' @{Line}:{Column}";
}
