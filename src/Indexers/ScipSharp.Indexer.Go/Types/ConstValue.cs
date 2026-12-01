using System.Globalization;
using System.Numerics;
using System.Text;
using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

internal enum ConstKind
{
    Unknown,
    Bool,
    String,
    Int,
    Float,
    Complex,
}

/// <summary>
/// A compile-time constant (simplified port of <c>go/constant</c>): integers are exact (<see cref="BigInteger"/>),
/// floats and complex numbers use <see cref="double"/> precision.
/// </summary>
internal sealed class ConstValue
{
    private ConstValue(ConstKind kind) => Kind = kind;

    public ConstKind Kind { get; }

    public bool BoolVal { get; private init; }

    public string StringVal { get; private init; } = "";

    public BigInteger IntVal { get; private init; }

    public double FloatVal { get; private init; }

    public double ImagVal { get; private init; }

    public static readonly ConstValue Unknown = new(ConstKind.Unknown);

    public static ConstValue MakeBool(bool b) => new(ConstKind.Bool) { BoolVal = b };

    public static ConstValue MakeString(string s) => new(ConstKind.String) { StringVal = s };

    public static ConstValue MakeInt(BigInteger i) => new(ConstKind.Int) { IntVal = i };

    public static ConstValue MakeFloat(double f) => new(ConstKind.Float) { FloatVal = f };

    public static ConstValue MakeComplex(double re, double im) => new(ConstKind.Complex) { FloatVal = re, ImagVal = im };

    public double ToDouble() => Kind switch
    {
        ConstKind.Int => (double)IntVal,
        ConstKind.Float => FloatVal,
        ConstKind.Complex => FloatVal,
        _ => 0,
    };

    public ConstValue ToFloat() => Kind switch
    {
        ConstKind.Int => new ConstValue(ConstKind.Float) { FloatVal = (double)IntVal },
        ConstKind.Float => this,
        ConstKind.Complex when ImagVal == 0 => new ConstValue(ConstKind.Float) { FloatVal = FloatVal },
        _ => Unknown,
    };

    public ConstValue ToInt()
    {
        switch (Kind)
        {
            case ConstKind.Int:
                return this;
            case ConstKind.Float when double.IsFinite(FloatVal) && FloatVal == Math.Floor(FloatVal):
                return MakeInt(new BigInteger(FloatVal));
            case ConstKind.Complex when ImagVal == 0 && double.IsFinite(FloatVal) && FloatVal == Math.Floor(FloatVal):
                return MakeInt(new BigInteger(FloatVal));
            default:
                return Unknown;
        }
    }

    public ConstValue ToComplex() => Kind switch
    {
        ConstKind.Int => MakeComplex((double)IntVal, 0),
        ConstKind.Float => MakeComplex(FloatVal, 0),
        ConstKind.Complex => this,
        _ => Unknown,
    };

    public bool IsIntegral => Kind == ConstKind.Int || (Kind == ConstKind.Float && double.IsFinite(FloatVal) && FloatVal == Math.Floor(FloatVal));

    /// <summary>Port of <c>constant.Value.String</c> (short, quoted for strings).</summary>
    public override string ToString()
    {
        switch (Kind)
        {
            case ConstKind.Bool:
                return BoolVal ? "true" : "false";
            case ConstKind.String:
                {
                    const int maxLen = 72;
                    var s = Quote(StringVal);
                    var runes = 0;
                    foreach (var _ in s.EnumerateRunes())
                    {
                        runes++;
                    }

                    if (runes > maxLen)
                    {
                        var sb = new StringBuilder();
                        var n = 0;
                        foreach (var r in s.EnumerateRunes())
                        {
                            if (n++ >= maxLen - 3)
                            {
                                break;
                            }

                            sb.Append(r);
                        }

                        s = sb + "...";
                    }

                    return s;
                }

            case ConstKind.Int:
                return IntVal.ToString(CultureInfo.InvariantCulture);
            case ConstKind.Float:
                return FormatFloat(FloatVal);
            case ConstKind.Complex:
                return $"({FormatFloat(FloatVal)} + {FormatFloat(ImagVal)}i)";
            default:
                return "unknown";
        }
    }

    private static string FormatFloat(double x)
    {
        if (double.IsInfinity(x))
        {
            return x > 0 ? "+Inf" : "-Inf";
        }

        var s = FormatG(x, 6);
        if (x != Math.Floor(x) && !s.Contains('.', StringComparison.Ordinal))
        {
            s = FormatG(x, -1);
        }

        return s;
    }

    /// <summary>Port of <c>strconv.FormatFloat(x, 'g', prec, 64)</c> (prec &lt; 0: shortest).</summary>
    internal static string FormatG(double x, int prec)
    {
        if (double.IsNaN(x))
        {
            return "NaN";
        }

        var neg = double.IsNegative(x);
        x = Math.Abs(x);
        var shortest = prec < 0;
        string digits;
        int dp;
        if (x == 0)
        {
            digits = "";
            dp = 0;
        }
        else
        {
            var e = shortest
                ? x.ToString("E16", CultureInfo.InvariantCulture)
                : x.ToString("E" + (Math.Max(prec, 1) - 1), CultureInfo.InvariantCulture);
            if (shortest)
            {
                // Find the shortest digit string that round-trips.
                for (var p = 1; p <= 17; p++)
                {
                    var cand = x.ToString("E" + (p - 1), CultureInfo.InvariantCulture);
                    if (double.Parse(cand, CultureInfo.InvariantCulture) == x)
                    {
                        e = cand;
                        break;
                    }
                }
            }

            var i = e.IndexOf('E', StringComparison.Ordinal);
            digits = e[..i].Replace(".", "", StringComparison.Ordinal).TrimEnd('0');
            dp = int.Parse(e[(i + 1)..], CultureInfo.InvariantCulture) + 1;
        }

        var nd = digits.Length;
        if (shortest)
        {
            prec = nd;
        }
        else if (prec == 0)
        {
            prec = 1;
        }

        var eprec = prec;
        if (eprec > nd && nd >= dp)
        {
            eprec = nd;
        }

        if (shortest)
        {
            eprec = 6;
        }

        var sb = new StringBuilder();
        if (neg)
        {
            sb.Append('-');
        }

        var exp = dp - 1;
        if (nd == 0)
        {
            exp = 0;
        }

        if (exp < -4 || exp >= eprec)
        {
            if (prec > nd)
            {
                prec = nd;
            }

            sb.Append(nd > 0 ? digits[0] : '0');
            if (prec - 1 > 0)
            {
                sb.Append('.');
                for (var k = 1; k < prec; k++)
                {
                    sb.Append(k < nd ? digits[k] : '0');
                }
            }

            sb.Append('e').Append(exp < 0 ? '-' : '+');
            var ae = Math.Abs(exp);
            sb.Append(ae < 10 ? "0" + ae : ae.ToString(CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        if (prec > dp)
        {
            prec = nd;
        }

        var fracDigits = Math.Max(prec - dp, 0);
        if (dp > 0)
        {
            for (var k = 0; k < dp; k++)
            {
                sb.Append(k < nd ? digits[k] : '0');
            }
        }
        else
        {
            sb.Append('0');
        }

        if (fracDigits > 0)
        {
            sb.Append('.');
            for (var k = 0; k < fracDigits; k++)
            {
                var j = dp + k;
                sb.Append(j >= 0 && j < nd ? digits[j] : '0');
            }
        }

        return sb.ToString();
    }

    /// <summary>Port of <c>strconv.Quote</c>.</summary>
    public static string Quote(string s)
    {
        var sb = new StringBuilder("\"");
        foreach (var r in s.EnumerateRunes())
        {
            var c = r.Value;
            switch (c)
            {
                case '"':
                    sb.Append("\\\"");
                    continue;
                case '\\':
                    sb.Append("\\\\");
                    continue;
                case '\a':
                    sb.Append("\\a");
                    continue;
                case '\b':
                    sb.Append("\\b");
                    continue;
                case '\f':
                    sb.Append("\\f");
                    continue;
                case '\n':
                    sb.Append("\\n");
                    continue;
                case '\r':
                    sb.Append("\\r");
                    continue;
                case '\t':
                    sb.Append("\\t");
                    continue;
                case '\v':
                    sb.Append("\\v");
                    continue;
            }

            if (c < 0x20 || c == 0x7F)
            {
                sb.Append("\\x").Append(c.ToString("x2", CultureInfo.InvariantCulture));
            }
            else if (c == 0xFFFD && !IsRealReplacement(s))
            {
                sb.Append("\\ufffd");
            }
            else if (c >= 0x80 && !IsPrint(r))
            {
                sb.Append(c > 0xFFFF ? "\\U" + c.ToString("x8", CultureInfo.InvariantCulture) : "\\u" + c.ToString("x4", CultureInfo.InvariantCulture));
            }
            else
            {
                sb.Append(r);
            }
        }

        return sb.Append('"').ToString();
    }

    private static bool IsRealReplacement(string s) => true;

    private static bool IsPrint(Rune r)
    {
        var cat = Rune.GetUnicodeCategory(r);
        return cat is not (UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.Surrogate or UnicodeCategory.PrivateUse
            or UnicodeCategory.OtherNotAssigned or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator
            or UnicodeCategory.SpaceSeparator) || r.Value == ' ';
    }

    // ---- literal parsing ----

    public static ConstValue FromLiteral(Tok kind, string lit)
    {
        try
        {
            switch (kind)
            {
                case Tok.Int:
                    return ParseInt(lit) is { } i ? MakeInt(i) : Unknown;
                case Tok.Float:
                    return ParseFloat(lit) is { } f ? MakeFloat(f) : Unknown;
                case Tok.Imag:
                    {
                        var body = lit[..^1];
                        var v = ParseInt(body) is { } bi && !body.Contains('.', StringComparison.Ordinal) && !LooksFloat(body) ? (double)bi : ParseFloat(body) ?? 0;
                        return MakeComplex(0, v);
                    }

                case Tok.Char:
                    {
                        var s = Unquote(lit);
                        if (s is null)
                        {
                            return Unknown;
                        }

                        var e = s.EnumerateRunes().GetEnumerator();
                        return e.MoveNext() ? MakeInt(e.Current.Value) : Unknown;
                    }

                case Tok.String:
                    return Unquote(lit) is { } str ? MakeString(str) : Unknown;
            }
        }
        catch (FormatException)
        {
        }
        catch (OverflowException)
        {
        }

        return Unknown;
    }

    private static bool LooksFloat(string s) =>
        !(s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || s.StartsWith("0b", StringComparison.OrdinalIgnoreCase) || s.StartsWith("0o", StringComparison.OrdinalIgnoreCase))
        && (s.Contains('e', StringComparison.OrdinalIgnoreCase) || s.Contains('.', StringComparison.Ordinal));

    public static BigInteger? ParseInt(string lit)
    {
        var s = lit.Replace("_", "", StringComparison.Ordinal);
        var b = 10;
        if (s.Length > 1 && s[0] == '0')
        {
            switch (char.ToLowerInvariant(s[1]))
            {
                case 'x':
                    b = 16;
                    s = s[2..];
                    break;
                case 'b':
                    b = 2;
                    s = s[2..];
                    break;
                case 'o':
                    b = 8;
                    s = s[2..];
                    break;
                default:
                    b = 8;
                    s = s[1..];
                    break;
            }
        }

        if (s.Length == 0)
        {
            return BigInteger.Zero;
        }

        var v = BigInteger.Zero;
        foreach (var c in s)
        {
            int d = c switch
            {
                >= '0' and <= '9' => c - '0',
                >= 'a' and <= 'f' => c - 'a' + 10,
                >= 'A' and <= 'F' => c - 'A' + 10,
                _ => 99,
            };
            if (d >= b)
            {
                return null;
            }

            v = (v * b) + d;
        }

        return v;
    }

    public static double? ParseFloat(string lit)
    {
        var s = lit.Replace("_", "", StringComparison.Ordinal);
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            // Hex float: 0x1.8p3
            var body = s[2..];
            var pIdx = body.IndexOfAny(['p', 'P']);
            var mant = pIdx >= 0 ? body[..pIdx] : body;
            var exp = pIdx >= 0 ? int.Parse(body[(pIdx + 1)..], CultureInfo.InvariantCulture) : 0;
            var dot = mant.IndexOf('.', StringComparison.Ordinal);
            var intPart = dot >= 0 ? mant[..dot] : mant;
            var frac = dot >= 0 ? mant[(dot + 1)..] : "";
            double v = 0;
            foreach (var c in intPart + frac)
            {
                v = (v * 16) + Convert.ToInt32(c.ToString(), 16);
            }

            return v * Math.Pow(2, exp - (4 * frac.Length));
        }

        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
        {
            return d;
        }

        return null;
    }

    /// <summary>Port of <c>strconv.Unquote</c> for Go string, raw string and rune literals.</summary>
    public static string? Unquote(string lit)
    {
        if (lit.Length < 2)
        {
            return null;
        }

        var q = lit[0];
        if (q != lit[^1])
        {
            return null;
        }

        var body = lit[1..^1];
        if (q == '`')
        {
            return body.Replace("\r", "", StringComparison.Ordinal);
        }

        if (q != '"' && q != '\'')
        {
            return null;
        }

        if (!body.Contains('\\', StringComparison.Ordinal))
        {
            return body;
        }

        var bytes = new List<byte>();
        var i = 0;
        Span<byte> buf = stackalloc byte[4];
        while (i < body.Length)
        {
            var c = body[i];
            if (c != '\\')
            {
                var r = char.IsHighSurrogate(c) && i + 1 < body.Length ? new Rune(c, body[i + 1]) : new Rune(char.IsSurrogate(c) ? '�' : c);
                var n = r.EncodeToUtf8(buf);
                for (var k = 0; k < n; k++)
                {
                    bytes.Add(buf[k]);
                }

                i += r.Utf16SequenceLength;
                continue;
            }

            i++;
            if (i >= body.Length)
            {
                return null;
            }

            var e = body[i++];
            switch (e)
            {
                case 'a': bytes.Add(7); break;
                case 'b': bytes.Add(8); break;
                case 'f': bytes.Add(12); break;
                case 'n': bytes.Add(10); break;
                case 'r': bytes.Add(13); break;
                case 't': bytes.Add(9); break;
                case 'v': bytes.Add(11); break;
                case '\\': bytes.Add((byte)'\\'); break;
                case '\'': bytes.Add((byte)'\''); break;
                case '"': bytes.Add((byte)'"'); break;
                case 'x':
                    if (i + 2 > body.Length)
                    {
                        return null;
                    }

                    bytes.Add(Convert.ToByte(body.Substring(i, 2), 16));
                    i += 2;
                    break;
                case >= '0' and <= '7':
                    if (i + 2 > body.Length)
                    {
                        return null;
                    }

                    bytes.Add((byte)Convert.ToInt32(body.Substring(i - 1, 3), 8));
                    i += 2;
                    break;
                case 'u' or 'U':
                    {
                        var n = e == 'u' ? 4 : 8;
                        if (i + n > body.Length)
                        {
                            return null;
                        }

                        var v = Convert.ToInt32(body.Substring(i, n), 16);
                        i += n;
                        if (!Rune.IsValid(v))
                        {
                            v = 0xFFFD;
                        }

                        var len = new Rune(v).EncodeToUtf8(buf);
                        for (var k = 0; k < len; k++)
                        {
                            bytes.Add(buf[k]);
                        }

                        break;
                    }

                default:
                    return null;
            }
        }

        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    // ---- arithmetic ----

    public static ConstValue Match(ConstValue x, ConstValue y, out ConstValue y2)
    {
        y2 = y;
        if (x.Kind == y.Kind || x.Kind == ConstKind.Unknown || y.Kind == ConstKind.Unknown)
        {
            return x;
        }

        if (x.Kind < y.Kind)
        {
            return Promote(x, y.Kind);
        }

        y2 = Promote(y, x.Kind);
        return x;
    }

    private static ConstValue Promote(ConstValue v, ConstKind to) => to switch
    {
        ConstKind.Float => v.ToFloat(),
        ConstKind.Complex => v.ToComplex(),
        _ => v,
    };

    public static ConstValue UnaryOp(Tok op, ConstValue x)
    {
        switch (op)
        {
            case Tok.Add:
                return x;
            case Tok.Sub:
                return x.Kind switch
                {
                    ConstKind.Int => MakeInt(-x.IntVal),
                    ConstKind.Float => MakeFloat(-x.FloatVal),
                    ConstKind.Complex => MakeComplex(-x.FloatVal, -x.ImagVal),
                    _ => Unknown,
                };
            case Tok.Xor:
                return x.Kind == ConstKind.Int ? MakeInt(-x.IntVal - 1) : Unknown;
            case Tok.Not:
                return x.Kind == ConstKind.Bool ? MakeBool(!x.BoolVal) : Unknown;
        }

        return Unknown;
    }

    public static ConstValue BinaryOp(ConstValue x, Tok op, ConstValue y, bool integerDivision)
    {
        if (x.Kind == ConstKind.Unknown || y.Kind == ConstKind.Unknown)
        {
            return Unknown;
        }

        x = Match(x, y, out y);
        try
        {
            switch (x.Kind)
            {
                case ConstKind.Bool:
                    return op switch
                    {
                        Tok.LAnd => MakeBool(x.BoolVal && y.BoolVal),
                        Tok.LOr => MakeBool(x.BoolVal || y.BoolVal),
                        _ => Unknown,
                    };
                case ConstKind.String:
                    return op == Tok.Add ? MakeString(x.StringVal + y.StringVal) : Unknown;
                case ConstKind.Int:
                    {
                        var a = x.IntVal;
                        var b = y.IntVal;
                        switch (op)
                        {
                            case Tok.Add: return MakeInt(a + b);
                            case Tok.Sub: return MakeInt(a - b);
                            case Tok.Mul: return MakeInt(a * b);
                            case Tok.Quo:
                                if (b.IsZero)
                                {
                                    return Unknown;
                                }

                                if (integerDivision)
                                {
                                    return MakeInt(BigInteger.Divide(a, b));
                                }

                                return BigInteger.Remainder(a, b).IsZero ? MakeInt(a / b) : MakeFloat((double)a / (double)b);
                            case Tok.Rem: return b.IsZero ? Unknown : MakeInt(BigInteger.Remainder(a, b));
                            case Tok.And: return MakeInt(a & b);
                            case Tok.Or: return MakeInt(a | b);
                            case Tok.Xor: return MakeInt(a ^ b);
                            case Tok.AndNot: return MakeInt(a & ~b);
                        }

                        return Unknown;
                    }

                case ConstKind.Float:
                    {
                        var a = x.FloatVal;
                        var b = y.FloatVal;
                        return op switch
                        {
                            Tok.Add => MakeFloat(a + b),
                            Tok.Sub => MakeFloat(a - b),
                            Tok.Mul => MakeFloat(a * b),
                            Tok.Quo => b == 0 ? Unknown : MakeFloat(a / b),
                            _ => Unknown,
                        };
                    }

                case ConstKind.Complex:
                    {
                        var a = new Complex(x.FloatVal, x.ImagVal);
                        var b = new Complex(y.FloatVal, y.ImagVal);
                        var r = op switch
                        {
                            Tok.Add => a + b,
                            Tok.Sub => a - b,
                            Tok.Mul => a * b,
                            Tok.Quo => b == Complex.Zero ? Complex.NaN : a / b,
                            _ => Complex.NaN,
                        };
                        return Complex.IsNaN(r) ? Unknown : MakeComplex(r.Real, r.Imaginary);
                    }
            }
        }
        catch (ArithmeticException)
        {
        }

        return Unknown;
    }

    public static ConstValue Shift(ConstValue x, Tok op, int s)
    {
        if (x.Kind != ConstKind.Int || s < 0 || s > 10_000)
        {
            return Unknown;
        }

        return op == Tok.Shl ? MakeInt(x.IntVal << s) : MakeInt(x.IntVal >> s);
    }

    public static bool? Compare(ConstValue x, Tok op, ConstValue y)
    {
        if (x.Kind == ConstKind.Unknown || y.Kind == ConstKind.Unknown)
        {
            return null;
        }

        x = Match(x, y, out y);
        int c;
        switch (x.Kind)
        {
            case ConstKind.Bool:
                return op switch
                {
                    Tok.Eql => x.BoolVal == y.BoolVal,
                    Tok.Neq => x.BoolVal != y.BoolVal,
                    _ => null,
                };
            case ConstKind.String:
                c = string.CompareOrdinal(x.StringVal, y.StringVal);
                break;
            case ConstKind.Int:
                c = x.IntVal.CompareTo(y.IntVal);
                break;
            case ConstKind.Float:
                c = x.FloatVal.CompareTo(y.FloatVal);
                break;
            case ConstKind.Complex:
                return op switch
                {
                    Tok.Eql => x.FloatVal == y.FloatVal && x.ImagVal == y.ImagVal,
                    Tok.Neq => x.FloatVal != y.FloatVal || x.ImagVal != y.ImagVal,
                    _ => null,
                };
            default:
                return null;
        }

        return op switch
        {
            Tok.Eql => c == 0,
            Tok.Neq => c != 0,
            Tok.Lss => c < 0,
            Tok.Leq => c <= 0,
            Tok.Gtr => c > 0,
            Tok.Geq => c >= 0,
            _ => null,
        };
    }

    /// <summary>Converts the constant to a representation suitable for the basic type <paramref name="b"/> (port of <c>representable</c>, without overflow errors).</summary>
    public ConstValue Represent(Basic b)
    {
        if (Kind == ConstKind.Unknown)
        {
            return this;
        }

        if (b.Is(BasicInfo.IsInteger))
        {
            var i = ToInt();
            if (i.Kind != ConstKind.Int)
            {
                return Unknown;
            }

            return TruncateInt(i, b.Kind);
        }

        if (b.Is(BasicInfo.IsFloat))
        {
            var f = ToFloat();
            if (f.Kind == ConstKind.Float && b.Kind == BasicKind.Float32)
            {
                return MakeFloat((float)f.FloatVal);
            }

            return f.Kind == ConstKind.Unknown ? this : f;
        }

        if (b.Is(BasicInfo.IsComplex))
        {
            return ToComplex();
        }

        return this;
    }

    private static ConstValue TruncateInt(ConstValue i, BasicKind k) => i;
}
