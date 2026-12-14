using System.Globalization;
using System.Text;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The address conversions of <c>Std.Net</c> (libuv's <c>uv_inet_pton</c>/<c>uv_inet_ntop</c>, which are BIND's
/// <c>inet_pton4/6</c> and <c>inet_ntop4/6</c>): pure functions, no networking. <c>IPv4Addr</c> and <c>IPv6Addr</c> are
/// single-field structures, so at runtime they are their <c>Vector</c>: an array of boxed <c>UInt8</c>/<c>UInt16</c>.
/// </summary>
internal static class NetPrims
{
    private static Value Some(Value v) => Value.Of(new CtorObject(1, [v]));

    private static Value Bytes(IEnumerable<ulong> items)
    {
        Value[] data = [.. items.Select(Value.Box)];
        return Value.Of(new ArrayObject(data, data.Length));
    }

    [LeanExtern("lean_uv_pton_v4")]
    private static Value PtonV4(ReadOnlySpan<Value> a) =>
        ParseV4(a[0].As<StringObject>().ToString()) is { } octets ? Some(Bytes(octets.Select(o => (ulong)o))) : Value.Box(0);

    [LeanExtern("lean_uv_ntop_v4")]
    private static Value NtopV4(ReadOnlySpan<Value> a)
    {
        var arr = a[0].As<ArrayObject>();
        return Value.Of(StringObject.From(string.Join('.', Enumerable.Range(0, 4).Select(i => (arr.Get(i).Bits & 0xFF).ToString(CultureInfo.InvariantCulture)))));
    }

    [LeanExtern("lean_uv_pton_v6")]
    private static Value PtonV6(ReadOnlySpan<Value> a) =>
        ParseV6(a[0].As<StringObject>().ToString()) is { } words ? Some(Bytes(words.Select(w => (ulong)w))) : Value.Box(0);

    [LeanExtern("lean_uv_ntop_v6")]
    private static Value NtopV6(ReadOnlySpan<Value> a)
    {
        var arr = a[0].As<ArrayObject>();
        return Value.Of(StringObject.From(FormatV6([.. Enumerable.Range(0, 8).Select(i => (ushort)arr.Get(i).Bits)])));
    }

    /// <summary><c>inet_pton4</c>: exactly four decimal octets, each at most 255, no leading zeros.</summary>
    internal static byte[]? ParseV4(string s)
    {
        var octets = new byte[4];
        int n = 0, value = 0;
        bool sawDigit = false;
        foreach (char ch in s)
        {
            if (ch is >= '0' and <= '9')
            {
                if (sawDigit && value == 0)
                {
                    return null; // leading zero
                }
                value = value * 10 + (ch - '0');
                if (value > 255)
                {
                    return null;
                }
                if (!sawDigit)
                {
                    if (++n > 4)
                    {
                        return null;
                    }
                    sawDigit = true;
                }
                octets[n - 1] = (byte)value;
            }
            else if (ch == '.' && sawDigit)
            {
                if (n == 4)
                {
                    return null;
                }
                value = 0;
                sawDigit = false;
            }
            else
            {
                return null;
            }
        }
        return n == 4 && sawDigit ? octets : null;
    }

    /// <summary><c>inet_pton6</c> (a <c>%zone</c> suffix is ignored, as <c>uv_inet_pton</c> does): hex groups, one <c>::</c>, an IPv4 tail.</summary>
    internal static ushort[]? ParseV6(string s)
    {
        int zone = s.IndexOf('%', StringComparison.Ordinal);
        if (zone >= 0)
        {
            s = s[..zone];
        }
        var words = new ushort[8];
        int count = 0, gap = -1, i = 0;
        if (s.StartsWith("::", StringComparison.Ordinal))
        {
            gap = 0;
            i = 2;
            if (s.Length == 2)
            {
                return words;
            }
        }
        else if (s.StartsWith(':'))
        {
            return null;
        }
        while (i < s.Length)
        {
            int start = i;
            while (i < s.Length && Uri.IsHexDigit(s[i]))
            {
                i++;
            }
            if (i < s.Length && s[i] == '.')
            {
                // an IPv4 tail fills the last two groups
                if (count > 6 || ParseV4(s[start..]) is not { } v4)
                {
                    return null;
                }
                words[count++] = (ushort)(v4[0] << 8 | v4[1]);
                words[count++] = (ushort)(v4[2] << 8 | v4[3]);
                i = s.Length;
                break;
            }
            int len = i - start;
            if (len is 0 or > 4 || count == 8)
            {
                return null;
            }
            words[count++] = ushort.Parse(s.AsSpan(start, len), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (i == s.Length)
            {
                break;
            }
            if (s[i] != ':')
            {
                return null;
            }
            i++;
            if (i < s.Length && s[i] == ':')
            {
                if (gap >= 0)
                {
                    return null;
                }
                gap = count;
                i++;
                if (i == s.Length)
                {
                    break;
                }
            }
            else if (i == s.Length)
            {
                return null; // trailing single colon
            }
        }
        if (gap >= 0)
        {
            if (count == 8)
            {
                return null;
            }
            int tail = count - gap;
            Array.Copy(words, gap, words, 8 - tail, tail);
            Array.Clear(words, gap, 8 - tail - gap);
        }
        else if (count != 8)
        {
            return null;
        }
        return words;
    }

    /// <summary>
    /// <c>inet_ntop6</c>: lowercase hex without leading zeros, the longest run of two or more zero groups as <c>::</c>
    /// (the first such run on ties), and an embedded IPv4 address for <c>::a.b.c.d</c> and <c>::ffff:a.b.c.d</c>.
    /// </summary>
    internal static string FormatV6(ushort[] w)
    {
        int bestBase = -1, bestLen = 0, curBase = -1, curLen = 0;
        for (int i = 0; i < 8; i++)
        {
            if (w[i] == 0)
            {
                if (curBase < 0)
                {
                    curBase = i;
                    curLen = 1;
                }
                else
                {
                    curLen++;
                }
            }
            else if (curBase >= 0)
            {
                if (bestBase < 0 || curLen > bestLen)
                {
                    (bestBase, bestLen) = (curBase, curLen);
                }
                curBase = -1;
            }
        }
        if (curBase >= 0 && (bestBase < 0 || curLen > bestLen))
        {
            (bestBase, bestLen) = (curBase, curLen);
        }
        if (bestBase >= 0 && bestLen < 2)
        {
            bestBase = -1;
        }
        var sb = new StringBuilder();
        for (int i = 0; i < 8; i++)
        {
            if (bestBase >= 0 && i >= bestBase && i < bestBase + bestLen)
            {
                if (i == bestBase)
                {
                    sb.Append(':');
                }
                continue;
            }
            if (i != 0)
            {
                sb.Append(':');
            }
            if (i == 6 && bestBase == 0 && (bestLen == 6 || (bestLen == 7 && w[7] != 1) || (bestLen == 5 && w[5] == 0xffff)))
            {
                sb.Append(CultureInfo.InvariantCulture, $"{w[6] >> 8}.{w[6] & 0xFF}.{w[7] >> 8}.{w[7] & 0xFF}");
                return sb.ToString();
            }
            sb.Append(w[i].ToString("x", CultureInfo.InvariantCulture));
        }
        if (bestBase >= 0 && bestBase + bestLen == 8)
        {
            sb.Append(':');
        }
        return sb.ToString();
    }
}
