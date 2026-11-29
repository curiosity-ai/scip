namespace ScipSharp.Indexer.Cap.Lexing;

#pragma warning disable CA1720 // token kinds are named after the lexical class
public enum TokenKind
{
    /// <summary>An unquoted word (CDS keywords are not reserved, so every word may be an identifier).</summary>
    Identifier,

    /// <summary><c>![x]</c> or <c>"x"</c>; <see cref="Token.Value"/> holds the unescaped name.</summary>
    DelimitedIdentifier,

    /// <summary><c>'x'</c> (also <c>x'..'</c>, <c>date'..'</c>, …) or a backtick string; <see cref="Token.Value"/> holds the content.</summary>
    String,
    Number,

    /// <summary>Operators and punctuation.</summary>
    Punctuation,
    EndOfFile,
}
#pragma warning restore CA1720

/// <summary>A lexical token. Offsets are UTF-16 indices into the source text.</summary>
/// <param name="Kind">Lexical class.</param>
/// <param name="Start">Offset of the first character.</param>
/// <param name="End">Offset after the last character.</param>
/// <param name="Value">Identifier name (unescaped), string content, or the raw text for other kinds.</param>
/// <param name="Doc">The <c>/** … */</c> doc comment directly preceding this token, if any (cleaned up).</param>
public sealed record Token(TokenKind Kind, int Start, int End, string Value, string? Doc = null)
{
    public bool IsName => Kind is TokenKind.Identifier or TokenKind.DelimitedIdentifier;

    /// <summary>True for an unquoted word equal (case-insensitively) to <paramref name="keyword"/>.</summary>
    public bool Is(string keyword) => Kind == TokenKind.Identifier && string.Equals(Value, keyword, StringComparison.OrdinalIgnoreCase);

    /// <summary>True for the punctuation <paramref name="punct"/>.</summary>
    public bool IsPunct(string punct) => Kind == TokenKind.Punctuation && Value == punct;

    public bool IsEof => Kind == TokenKind.EndOfFile;

    public override string ToString() => $"{Kind}:{Value}@{Start}";
}

/// <summary>Source text with a line index, mapping offsets to (line, UTF-16 column).</summary>
public sealed class SourceText
{
    private readonly int[] _lineStarts;

    public SourceText(string text)
    {
        Text = text;
        var starts = new List<int> { 0 };
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n')
            {
                starts.Add(i + 1);
            }
        }

        _lineStarts = [.. starts];
    }

    public string Text { get; }

    public (int Line, int Column) Position(int offset)
    {
        offset = Math.Clamp(offset, 0, Text.Length);
        var i = Array.BinarySearch(_lineStarts, offset);
        var line = i >= 0 ? i : ~i - 1;
        return (line, offset - _lineStarts[line]);
    }

    public string Slice(int start, int end) => start >= 0 && end <= Text.Length && end >= start ? Text[start..end] : "";
}
