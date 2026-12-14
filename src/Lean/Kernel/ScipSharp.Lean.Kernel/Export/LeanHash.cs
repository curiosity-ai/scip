using System.Text;
using ScipSharp.Lean.Kernel;

namespace ScipSharp.Lean.Kernel.Export;

/// <summary>
/// Lean's own hash of strings and names, and <c>Name.quickCmp</c>, which orders a <c>NameSet</c> by it. The exporter
/// needs them because lean4export writes the recursors of an inductive block in <c>NameSet</c> order. Ported from the
/// runtime (<c>lean_string_hash</c>: MurmurHash64A over the UTF-8 bytes with seed 11; <c>lean_uint64_mix_hash</c> in
/// <c>lean.h</c>) and <c>Init/Prelude.lean</c> (<c>Name.hash</c>); checked against <c>String.hash</c> and <c>Name.hash</c> of
/// Lean 4.36.0 in the tests.
/// </summary>
public static class LeanHash
{
    private const ulong M = 0xc6a4a7935bd1e995UL;
    private const int R = 47;

    /// <summary><c>String.hash</c>.</summary>
    public static ulong String(string s)
    {
        int max = Encoding.UTF8.GetMaxByteCount(s.Length);
        byte[]? rented = max > 256 ? System.Buffers.ArrayPool<byte>.Shared.Rent(max) : null;
        Span<byte> buffer = rented ?? stackalloc byte[256];
        int n = Encoding.UTF8.GetBytes(s, buffer);
        ulong h = Murmur64A(buffer[..n], 11);
        if (rented is not null)
        {
            System.Buffers.ArrayPool<byte>.Shared.Return(rented);
        }
        return h;
    }

    /// <summary>MurmurHash64A, as Lean's runtime <c>hash_str</c> computes it.</summary>
    public static ulong Murmur64A(ReadOnlySpan<byte> data, ulong seed)
    {
        ulong h = seed ^ ((ulong)data.Length * M);
        int blocks = data.Length / 8;
        for (int i = 0; i < blocks; i++)
        {
            ulong k = System.Buffers.Binary.BinaryPrimitives.ReadUInt64LittleEndian(data.Slice(i * 8, 8));
            k *= M;
            k ^= k >> R;
            k *= M;
            h ^= k;
            h *= M;
        }
        ReadOnlySpan<byte> tail = data[(blocks * 8)..];
        switch (tail.Length)
        {
            case 7: h ^= (ulong)tail[6] << 48; goto case 6;
            case 6: h ^= (ulong)tail[5] << 40; goto case 5;
            case 5: h ^= (ulong)tail[4] << 32; goto case 4;
            case 4: h ^= (ulong)tail[3] << 24; goto case 3;
            case 3: h ^= (ulong)tail[2] << 16; goto case 2;
            case 2: h ^= (ulong)tail[1] << 8; goto case 1;
            case 1:
                h ^= tail[0];
                h *= M;
                break;
        }
        h ^= h >> R;
        h *= M;
        h ^= h >> R;
        return h;
    }

    /// <summary><c>mixHash</c> (<c>lean_uint64_mix_hash</c>), verbatim.</summary>
    public static ulong Mix(ulong h, ulong k)
    {
        k *= M;
        k ^= k >> R;
        k ^= M;
        h ^= k;
        h *= M;
        return h;
    }

    /// <summary><c>Name.hash</c>.</summary>
    public static ulong Name(Name n)
    {
        if (n.IsAnonymous)
        {
            return 1723;
        }
        ulong pre = Name(n.Prefix);
        if (n.TryGetStr(out _, out string? s))
        {
            return Mix(pre, String(s));
        }
        n.TryGetNum(out _, out ulong v);
        return Mix(pre, v);
    }

    /// <summary><c>Name.quickCmp</c>: by hash, then structurally (<c>quickCmpAux</c>).</summary>
    public static int QuickCompare(Name a, Name b)
    {
        int byHash = Name(a).CompareTo(Name(b));
        return byHash != 0 ? byHash : QuickCompareAux(a, b);
    }

    /// <summary>Lean's <c>compare</c> on strings: lexicographic by Unicode scalar value (UTF-16 order differs for astral characters).</summary>
    public static int CompareCodePoints(string a, string b)
    {
        int i = 0, j = 0;
        while (i < a.Length && j < b.Length)
        {
            int ca = ScalarAt(a, i);
            int cb = ScalarAt(b, j);
            if (ca != cb)
            {
                return ca < cb ? -1 : 1;
            }
            i += ca > 0xFFFF ? 2 : 1;
            j += cb > 0xFFFF ? 2 : 1;
        }
        return (a.Length - i).CompareTo(b.Length - j);
    }

    private static int ScalarAt(string s, int i) =>
        char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1]) ? char.ConvertToUtf32(s[i], s[i + 1]) : s[i];

    private static int QuickCompareAux(Name a, Name b)
    {
        if (a.IsAnonymous || b.IsAnonymous)
        {
            return a.IsAnonymous ? (b.IsAnonymous ? 0 : -1) : 1;
        }
        bool aNum = a.TryGetNum(out _, out ulong av);
        bool bNum = b.TryGetNum(out _, out ulong bv);
        if (aNum && bNum)
        {
            int c = av.CompareTo(bv);
            return c != 0 ? c : QuickCompareAux(a.Prefix, b.Prefix);
        }
        if (aNum != bNum)
        {
            return aNum ? -1 : 1;
        }
        a.TryGetStr(out _, out string? sa);
        b.TryGetStr(out _, out string? sb);
        int cs = CompareCodePoints(sa!, sb!);
        return cs != 0 ? cs : QuickCompareAux(a.Prefix, b.Prefix);
    }
}
