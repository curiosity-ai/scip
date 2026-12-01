using System.Globalization;
using System.Text;

namespace ScipSharp.Indexer.Go.Syntax;

/// <summary>
/// Go tokenizer (port of <c>go/scanner</c>), working on UTF-8 bytes so that offsets are the byte offsets SCIP needs.
/// Comments are returned as <see cref="Tok.Comment"/> tokens; semicolons are inserted automatically.
/// </summary>
internal sealed class Scanner
{
    private const int Eof = -1;
    private const int Bom = 0xFEFF;

    private readonly SourceFile _file;
    private readonly byte[] _src;
    private int _ch;
    private int _offset;
    private int _rdOffset;
    private bool _insertSemi;
    private int _nlPos;

    public Scanner(SourceFile file)
    {
        _file = file;
        _src = file.Content;
        _ch = ' ';
        Next();
        if (_ch == Bom)
        {
            Next();
        }
    }

    public int ErrorCount { get; private set; }

    private void Error() => ErrorCount++;

    private void Next()
    {
        if (_rdOffset < _src.Length)
        {
            _offset = _rdOffset;
            if (_ch == '\n')
            {
                _file.AddLine(_offset);
            }

            int r = _src[_rdOffset];
            var w = 1;
            if (r >= 0x80)
            {
                (r, w) = DecodeRune(_src, _rdOffset);
            }

            _rdOffset += w;
            _ch = r;
        }
        else
        {
            _offset = _src.Length;
            if (_ch == '\n')
            {
                _file.AddLine(_offset);
            }

            _ch = Eof;
        }
    }

    internal static (int Rune, int Width) DecodeRune(byte[] s, int i)
    {
        var b0 = s[i];
        if (b0 < 0x80)
        {
            return (b0, 1);
        }

        if (b0 >= 0xC2 && b0 <= 0xDF && i + 1 < s.Length && (s[i + 1] & 0xC0) == 0x80)
        {
            return (((b0 & 0x1F) << 6) | (s[i + 1] & 0x3F), 2);
        }

        if (b0 >= 0xE0 && b0 <= 0xEF && i + 2 < s.Length && (s[i + 1] & 0xC0) == 0x80 && (s[i + 2] & 0xC0) == 0x80)
        {
            var r = ((b0 & 0x0F) << 12) | ((s[i + 1] & 0x3F) << 6) | (s[i + 2] & 0x3F);
            return r < 0x800 || r is >= 0xD800 and <= 0xDFFF ? (0xFFFD, 1) : (r, 3);
        }

        if (b0 >= 0xF0 && b0 <= 0xF4 && i + 3 < s.Length && (s[i + 1] & 0xC0) == 0x80 && (s[i + 2] & 0xC0) == 0x80 && (s[i + 3] & 0xC0) == 0x80)
        {
            var r = ((b0 & 0x07) << 18) | ((s[i + 1] & 0x3F) << 12) | ((s[i + 2] & 0x3F) << 6) | (s[i + 3] & 0x3F);
            return r is < 0x10000 or > 0x10FFFF ? (0xFFFD, 1) : (r, 4);
        }

        return (0xFFFD, 1);
    }

    private byte Peek() => _rdOffset < _src.Length ? _src[_rdOffset] : (byte)0;

    public static bool IsLetter(int ch) =>
        ch is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_' || (ch >= 0x80 && IsUnicodeLetter(ch));

    private static bool IsUnicodeLetter(int ch)
    {
        if (ch > 0x10FFFF || ch is >= 0xD800 and <= 0xDFFF)
        {
            return false;
        }

        var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
        return cat is UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter
            or UnicodeCategory.ModifierLetter or UnicodeCategory.OtherLetter;
    }

    public static bool IsDigit(int ch) =>
        ch is >= '0' and <= '9' || (ch >= 0x80 && ch <= 0x10FFFF && ch is not (>= 0xD800 and <= 0xDFFF)
            && CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.DecimalDigitNumber);

    private static bool IsDecimal(int ch) => ch is >= '0' and <= '9';

    private static bool IsHex(int ch) => ch is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F';

    private static int Lower(int ch) => ('a' - 'A') | ch;

    private void SkipWhitespace()
    {
        while (_ch == ' ' || _ch == '\t' || (_ch == '\n' && !_insertSemi) || _ch == '\r')
        {
            Next();
        }
    }

    /// <summary>Scans the next token: (position, token, literal).</summary>
    public (int Pos, Tok Tok, string Lit) Scan()
    {
    scanAgain:
        if (_nlPos != 0)
        {
            var p = _nlPos;
            _nlPos = 0;
            return (p, Tok.Semicolon, "\n");
        }

        SkipWhitespace();
        var pos = _file.Pos(_offset);
        var insertSemi = false;
        Tok tok;
        var lit = "";
        var ch = _ch;
        if (IsLetter(ch))
        {
            lit = ScanIdentifier();
            if (lit.Length > 1)
            {
                tok = Tokens.Lookup(lit);
                if (tok is Tok.Ident or Tok.Break or Tok.Continue or Tok.Fallthrough or Tok.Return)
                {
                    insertSemi = true;
                }
            }
            else
            {
                insertSemi = true;
                tok = Tok.Ident;
            }
        }
        else if (IsDecimal(ch) || (ch == '.' && IsDecimal(Peek())))
        {
            insertSemi = true;
            (tok, lit) = ScanNumber();
        }
        else
        {
            Next();
            switch (ch)
            {
                case Eof:
                    if (_insertSemi)
                    {
                        _insertSemi = false;
                        return (pos, Tok.Semicolon, "\n");
                    }

                    tok = Tok.Eof;
                    break;
                case '\n':
                    _insertSemi = false;
                    return (pos, Tok.Semicolon, "\n");
                case '"':
                    insertSemi = true;
                    tok = Tok.String;
                    lit = ScanString();
                    break;
                case '\'':
                    insertSemi = true;
                    tok = Tok.Char;
                    lit = ScanRune();
                    break;
                case '`':
                    insertSemi = true;
                    tok = Tok.String;
                    lit = ScanRawString();
                    break;
                case ':':
                    tok = Switch2(Tok.Colon, Tok.Define);
                    break;
                case '.':
                    tok = Tok.Period;
                    if (_ch == '.' && Peek() == '.')
                    {
                        Next();
                        Next();
                        tok = Tok.Ellipsis;
                    }

                    break;
                case ',':
                    tok = Tok.Comma;
                    break;
                case ';':
                    tok = Tok.Semicolon;
                    lit = ";";
                    break;
                case '(':
                    tok = Tok.LParen;
                    break;
                case ')':
                    insertSemi = true;
                    tok = Tok.RParen;
                    break;
                case '[':
                    tok = Tok.LBrack;
                    break;
                case ']':
                    insertSemi = true;
                    tok = Tok.RBrack;
                    break;
                case '{':
                    tok = Tok.LBrace;
                    break;
                case '}':
                    insertSemi = true;
                    tok = Tok.RBrace;
                    break;
                case '+':
                    tok = Switch3(Tok.Add, Tok.AddAssign, '+', Tok.Inc);
                    insertSemi = tok == Tok.Inc;
                    break;
                case '-':
                    tok = Switch3(Tok.Sub, Tok.SubAssign, '-', Tok.Dec);
                    insertSemi = tok == Tok.Dec;
                    break;
                case '*':
                    tok = Switch2(Tok.Mul, Tok.MulAssign);
                    break;
                case '/':
                    if (_ch is '/' or '*')
                    {
                        var (comment, nlOffset) = ScanComment();
                        if (_insertSemi && nlOffset != 0)
                        {
                            _nlPos = _file.Pos(nlOffset);
                            _insertSemi = false;
                        }
                        else
                        {
                            insertSemi = _insertSemi;
                        }

                        tok = Tok.Comment;
                        lit = comment;
                    }
                    else
                    {
                        tok = Switch2(Tok.Quo, Tok.QuoAssign);
                    }

                    break;
                case '%':
                    tok = Switch2(Tok.Rem, Tok.RemAssign);
                    break;
                case '^':
                    tok = Switch2(Tok.Xor, Tok.XorAssign);
                    break;
                case '<':
                    if (_ch == '-')
                    {
                        Next();
                        tok = Tok.Arrow;
                    }
                    else
                    {
                        tok = Switch4(Tok.Lss, Tok.Leq, '<', Tok.Shl, Tok.ShlAssign);
                    }

                    break;
                case '>':
                    tok = Switch4(Tok.Gtr, Tok.Geq, '>', Tok.Shr, Tok.ShrAssign);
                    break;
                case '=':
                    tok = Switch2(Tok.Assign, Tok.Eql);
                    break;
                case '!':
                    tok = Switch2(Tok.Not, Tok.Neq);
                    break;
                case '&':
                    if (_ch == '^')
                    {
                        Next();
                        tok = Switch2(Tok.AndNot, Tok.AndNotAssign);
                    }
                    else
                    {
                        tok = Switch3(Tok.And, Tok.AndAssign, '&', Tok.LAnd);
                    }

                    break;
                case '|':
                    tok = Switch3(Tok.Or, Tok.OrAssign, '|', Tok.LOr);
                    break;
                case '~':
                    tok = Tok.Tilde;
                    break;
                default:
                    if (ch != Bom)
                    {
                        Error();
                    }

                    insertSemi = _insertSemi;
                    tok = Tok.Illegal;
                    lit = char.ConvertFromUtf32(ch is >= 0 and <= 0x10FFFF and not (>= 0xD800 and <= 0xDFFF) ? ch : 0xFFFD);
                    if (ch == Bom)
                    {
                        goto scanAgain;
                    }

                    break;
            }
        }

        _insertSemi = insertSemi;
        return (pos, tok, lit);
    }

    private Tok Switch2(Tok tok0, Tok tok1)
    {
        if (_ch == '=')
        {
            Next();
            return tok1;
        }

        return tok0;
    }

    private Tok Switch3(Tok tok0, Tok tok1, int ch2, Tok tok2)
    {
        if (_ch == '=')
        {
            Next();
            return tok1;
        }

        if (_ch == ch2)
        {
            Next();
            return tok2;
        }

        return tok0;
    }

    private Tok Switch4(Tok tok0, Tok tok1, int ch2, Tok tok2, Tok tok3)
    {
        if (_ch == '=')
        {
            Next();
            return tok1;
        }

        if (_ch == ch2)
        {
            Next();
            if (_ch == '=')
            {
                Next();
                return tok3;
            }

            return tok2;
        }

        return tok0;
    }

    private string ScanIdentifier()
    {
        var offs = _offset;
        var ascii = true;
        while (IsLetter(_ch) || IsDigit(_ch))
        {
            ascii &= _ch < 0x80;
            Next();
        }

        return ascii ? Encoding.ASCII.GetString(_src, offs, _offset - offs) : Encoding.UTF8.GetString(_src, offs, _offset - offs);
    }

    private string Lit(int from) => Encoding.UTF8.GetString(_src, from, _offset - from);

    private int Digits(int @base, ref int invalid)
    {
        var digsep = 0;
        if (@base <= 10)
        {
            var max = '0' + @base;
            while (IsDecimal(_ch) || _ch == '_')
            {
                var ds = 1;
                if (_ch == '_')
                {
                    ds = 2;
                }
                else if (_ch >= max && invalid < 0)
                {
                    invalid = _offset;
                }

                digsep |= ds;
                Next();
            }
        }
        else
        {
            while (IsHex(_ch) || _ch == '_')
            {
                digsep |= _ch == '_' ? 2 : 1;
                Next();
            }
        }

        return digsep;
    }

    private (Tok, string) ScanNumber()
    {
        var offs = _offset;
        var tok = Tok.Illegal;
        var @base = 10;
        var prefix = 0;
        var digsep = 0;
        var invalid = -1;
        if (_ch != '.')
        {
            tok = Tok.Int;
            if (_ch == '0')
            {
                Next();
                switch (Lower(_ch))
                {
                    case 'x':
                        Next();
                        (@base, prefix) = (16, 'x');
                        break;
                    case 'o':
                        Next();
                        (@base, prefix) = (8, 'o');
                        break;
                    case 'b':
                        Next();
                        (@base, prefix) = (2, 'b');
                        break;
                    default:
                        (@base, prefix) = (8, '0');
                        digsep = 1;
                        break;
                }
            }

            digsep |= Digits(@base, ref invalid);
        }

        if (_ch == '.')
        {
            tok = Tok.Float;
            Next();
            digsep |= Digits(@base, ref invalid);
        }

        if ((digsep & 1) == 0)
        {
            Error();
        }

        var e = Lower(_ch);
        if (e is 'e' or 'p')
        {
            Next();
            tok = Tok.Float;
            if (_ch is '+' or '-')
            {
                Next();
            }

            var dummy = -1;
            var ds = Digits(10, ref dummy);
            if ((ds & 1) == 0)
            {
                Error();
            }
        }

        if (_ch == 'i')
        {
            tok = Tok.Imag;
            Next();
        }

        var lit = Lit(offs);
        if (tok == Tok.Int && invalid >= 0)
        {
            Error();
        }

        return (tok, lit);
    }

    private void ScanEscape(int quote)
    {
        int n;
        int @base;
        switch (_ch)
        {
            case 'a' or 'b' or 'f' or 'n' or 'r' or 't' or 'v' or '\\':
                Next();
                return;
            case var c when c == quote:
                Next();
                return;
            case >= '0' and <= '7':
                (n, @base) = (3, 8);
                break;
            case 'x':
                Next();
                (n, @base) = (2, 16);
                break;
            case 'u':
                Next();
                (n, @base) = (4, 16);
                break;
            case 'U':
                Next();
                (n, @base) = (8, 16);
                break;
            default:
                Error();
                return;
        }

        while (n > 0)
        {
            var d = DigitVal(_ch);
            if (d >= @base)
            {
                Error();
                return;
            }

            Next();
            n--;
        }
    }

    private static int DigitVal(int ch) => ch switch
    {
        >= '0' and <= '9' => ch - '0',
        >= 'a' and <= 'f' => ch - 'a' + 10,
        >= 'A' and <= 'F' => ch - 'A' + 10,
        _ => 16,
    };

    private string ScanRune()
    {
        var offs = _offset - 1;
        var n = 0;
        while (true)
        {
            var ch = _ch;
            if (ch is '\n' or < 0)
            {
                Error();
                break;
            }

            Next();
            if (ch == '\'')
            {
                break;
            }

            n++;
            if (ch == '\\')
            {
                ScanEscape('\'');
            }
        }

        if (n != 1)
        {
            Error();
        }

        return Lit(offs);
    }

    private string ScanString()
    {
        var offs = _offset - 1;
        while (true)
        {
            var ch = _ch;
            if (ch is '\n' or < 0)
            {
                Error();
                break;
            }

            Next();
            if (ch == '"')
            {
                break;
            }

            if (ch == '\\')
            {
                ScanEscape('"');
            }
        }

        return Lit(offs);
    }

    private string ScanRawString()
    {
        var offs = _offset - 1;
        var hasCR = false;
        while (true)
        {
            var ch = _ch;
            if (ch < 0)
            {
                Error();
                break;
            }

            Next();
            if (ch == '`')
            {
                break;
            }

            hasCR |= ch == '\r';
        }

        var lit = Lit(offs);
        return hasCR ? lit.Replace("\r", "", StringComparison.Ordinal) : lit;
    }

    private (string, int) ScanComment()
    {
        var offs = _offset - 1;
        var nlOffset = 0;
        if (_ch == '/')
        {
            Next();
            while (_ch != '\n' && _ch >= 0)
            {
                Next();
            }

            var text = Lit(offs);
            if (text.EndsWith('\r'))
            {
                text = text[..^1];
            }

            return (text.Contains('\r', StringComparison.Ordinal) ? text.Replace("\r", "", StringComparison.Ordinal) : text, 0);
        }

        Next();
        var terminated = false;
        while (_ch >= 0)
        {
            var ch = _ch;
            if (ch == '\n' && nlOffset == 0)
            {
                nlOffset = _offset;
            }

            Next();
            if (ch == '*' && _ch == '/')
            {
                Next();
                terminated = true;
                break;
            }
        }

        if (!terminated)
        {
            Error();
        }

        var lit = Lit(offs);
        return (lit.Contains('\r', StringComparison.Ordinal) ? lit.Replace("\r", "", StringComparison.Ordinal) : lit, nlOffset);
    }
}
