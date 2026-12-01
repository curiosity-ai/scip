namespace ScipSharp.Indexer.Go.Syntax;

/// <summary>Go lexical tokens (port of <c>go/token</c>).</summary>
internal enum Tok : byte
{
    Illegal,
    Eof,
    Comment,

    Ident,
    Int,
    Float,
    Imag,
    Char,
    String,

    Add,
    Sub,
    Mul,
    Quo,
    Rem,
    And,
    Or,
    Xor,
    Shl,
    Shr,
    AndNot,

    AddAssign,
    SubAssign,
    MulAssign,
    QuoAssign,
    RemAssign,
    AndAssign,
    OrAssign,
    XorAssign,
    ShlAssign,
    ShrAssign,
    AndNotAssign,

    LAnd,
    LOr,
    Arrow,
    Inc,
    Dec,

    Eql,
    Lss,
    Gtr,
    Assign,
    Not,

    Neq,
    Leq,
    Geq,
    Define,
    Ellipsis,

    LParen,
    LBrack,
    LBrace,
    Comma,
    Period,

    RParen,
    RBrack,
    RBrace,
    Semicolon,
    Colon,
    Tilde,

    Break,
    Case,
    Chan,
    Const,
    Continue,
    Default,
    Defer,
    Else,
    Fallthrough,
    For,
    Func,
    Go,
    Goto,
    If,
    Import,
    Interface,
    Map,
    Package,
    Range,
    Return,
    Select,
    Struct,
    Switch,
    Type,
    Var,
}

internal static class Tokens
{
    private static readonly Dictionary<string, Tok> Keywords = new(StringComparer.Ordinal)
    {
        ["break"] = Tok.Break,
        ["case"] = Tok.Case,
        ["chan"] = Tok.Chan,
        ["const"] = Tok.Const,
        ["continue"] = Tok.Continue,
        ["default"] = Tok.Default,
        ["defer"] = Tok.Defer,
        ["else"] = Tok.Else,
        ["fallthrough"] = Tok.Fallthrough,
        ["for"] = Tok.For,
        ["func"] = Tok.Func,
        ["go"] = Tok.Go,
        ["goto"] = Tok.Goto,
        ["if"] = Tok.If,
        ["import"] = Tok.Import,
        ["interface"] = Tok.Interface,
        ["map"] = Tok.Map,
        ["package"] = Tok.Package,
        ["range"] = Tok.Range,
        ["return"] = Tok.Return,
        ["select"] = Tok.Select,
        ["struct"] = Tok.Struct,
        ["switch"] = Tok.Switch,
        ["type"] = Tok.Type,
        ["var"] = Tok.Var,
    };

    public static Tok Lookup(string ident) => Keywords.TryGetValue(ident, out var t) ? t : Tok.Ident;

    public static bool IsKeyword(string ident) => Keywords.ContainsKey(ident);

    public static string Text(Tok t) => t switch
    {
        Tok.Add => "+",
        Tok.Sub => "-",
        Tok.Mul => "*",
        Tok.Quo => "/",
        Tok.Rem => "%",
        Tok.And => "&",
        Tok.Or => "|",
        Tok.Xor => "^",
        Tok.Shl => "<<",
        Tok.Shr => ">>",
        Tok.AndNot => "&^",
        Tok.AddAssign => "+=",
        Tok.SubAssign => "-=",
        Tok.MulAssign => "*=",
        Tok.QuoAssign => "/=",
        Tok.RemAssign => "%=",
        Tok.AndAssign => "&=",
        Tok.OrAssign => "|=",
        Tok.XorAssign => "^=",
        Tok.ShlAssign => "<<=",
        Tok.ShrAssign => ">>=",
        Tok.AndNotAssign => "&^=",
        Tok.LAnd => "&&",
        Tok.LOr => "||",
        Tok.Arrow => "<-",
        Tok.Inc => "++",
        Tok.Dec => "--",
        Tok.Eql => "==",
        Tok.Lss => "<",
        Tok.Gtr => ">",
        Tok.Assign => "=",
        Tok.Not => "!",
        Tok.Neq => "!=",
        Tok.Leq => "<=",
        Tok.Geq => ">=",
        Tok.Define => ":=",
        Tok.Ellipsis => "...",
        Tok.LParen => "(",
        Tok.LBrack => "[",
        Tok.LBrace => "{",
        Tok.Comma => ",",
        Tok.Period => ".",
        Tok.RParen => ")",
        Tok.RBrack => "]",
        Tok.RBrace => "}",
        Tok.Semicolon => ";",
        Tok.Colon => ":",
        Tok.Tilde => "~",
        Tok.Ident => "IDENT",
        Tok.Eof => "EOF",
        _ => t.ToString().ToLowerInvariant(),
    };

    /// <summary>Binary operator precedence (0 for non-operators).</summary>
    public static int Precedence(Tok t) => t switch
    {
        Tok.LOr => 1,
        Tok.LAnd => 2,
        Tok.Eql or Tok.Neq or Tok.Lss or Tok.Leq or Tok.Gtr or Tok.Geq => 3,
        Tok.Add or Tok.Sub or Tok.Or or Tok.Xor => 4,
        Tok.Mul or Tok.Quo or Tok.Rem or Tok.Shl or Tok.Shr or Tok.And or Tok.AndNot => 5,
        _ => 0,
    };

    /// <summary>Maps an assignment operator such as <c>+=</c> to its binary operator.</summary>
    public static Tok AssignOpToBinary(Tok t) => t switch
    {
        Tok.AddAssign => Tok.Add,
        Tok.SubAssign => Tok.Sub,
        Tok.MulAssign => Tok.Mul,
        Tok.QuoAssign => Tok.Quo,
        Tok.RemAssign => Tok.Rem,
        Tok.AndAssign => Tok.And,
        Tok.OrAssign => Tok.Or,
        Tok.XorAssign => Tok.Xor,
        Tok.ShlAssign => Tok.Shl,
        Tok.ShrAssign => Tok.Shr,
        Tok.AndNotAssign => Tok.AndNot,
        _ => Tok.Illegal,
    };

    public static bool IsComparison(Tok t) => t is Tok.Eql or Tok.Neq or Tok.Lss or Tok.Leq or Tok.Gtr or Tok.Geq;
}

/// <summary>One source file registered in a <see cref="FileSet"/>; positions inside it are <c>Base + offset</c>.</summary>
internal sealed class SourceFile(string name, int @base, byte[] content)
{
    private readonly List<int> _lines = [0];

    public string Name { get; } = name;

    public int Base { get; } = @base;

    public int Size => Content.Length;

    public byte[] Content { get; } = content;

    public void AddLine(int offset)
    {
        if (offset > _lines[^1])
        {
            _lines.Add(offset);
        }
    }

    public int Pos(int offset) => Base + offset;

    public int Offset(int pos) => pos - Base;

    /// <summary>1-based line of <paramref name="pos"/>.</summary>
    public int Line(int pos) => pos <= 0 ? 0 : LineIndex(Math.Clamp(pos - Base, 0, Size)) + 1;

    private int LineIndex(int offset)
    {
        var lo = 0;
        var hi = _lines.Count - 1;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) >> 1;
            if (_lines[mid] <= offset)
            {
                lo = mid;
            }
            else
            {
                hi = mid - 1;
            }
        }

        return lo;
    }

    /// <summary>Returns the 0-based line and the 0-based UTF-8 byte column of <paramref name="pos"/>.</summary>
    public (int Line, int Column) LineColumn(int pos)
    {
        var offset = Math.Clamp(pos - Base, 0, Size);
        var li = LineIndex(offset);
        return (li, offset - _lines[li]);
    }
}

/// <summary>Assigns disjoint position ranges to files (port of <c>token.FileSet</c>). Thread-safe.</summary>
internal sealed class FileSet
{
    private readonly List<SourceFile> _files = [];
    private int _base = 1;
    private readonly Lock _lock = new();

    public SourceFile AddFile(string name, byte[] content)
    {
        lock (_lock)
        {
            var f = new SourceFile(name, _base, content);
            _base += content.Length + 1;
            _files.Add(f);
            return f;
        }
    }

    public SourceFile? File(int pos)
    {
        if (pos <= 0)
        {
            return null;
        }

        lock (_lock)
        {
            var lo = 0;
            var hi = _files.Count - 1;
            while (lo <= hi)
            {
                var mid = (lo + hi) >> 1;
                var f = _files[mid];
                if (pos < f.Base)
                {
                    hi = mid - 1;
                }
                else if (pos > f.Base + f.Size)
                {
                    lo = mid + 1;
                }
                else
                {
                    return f;
                }
            }
        }

        return null;
    }
}
