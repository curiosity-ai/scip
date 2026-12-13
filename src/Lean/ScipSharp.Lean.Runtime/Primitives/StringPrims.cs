using System.Buffers;
using System.Text;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>String</c> primitives (<c>lean_string_*</c>), on UTF-8 bytes. A <c>String.Pos</c> is a byte offset (a
/// <c>Nat</c>); a <c>Char</c> is a Unicode scalar value in a <c>UInt32</c>.
/// </summary>
internal static class StringPrims
{
    private static StringObject S(Value v) => v.As<StringObject>();

    /// <summary>An exclusive string to append to: <paramref name="s"/> itself when it has one owner, else a copy (dropping the reference).</summary>
    private static StringObject Writable(Value s, int extra)
    {
        StringObject o = S(s);
        if (Rc.IsExclusive(s))
        {
            if (o.Utf8.Length < o.ByteSize + extra)
            {
                Array.Resize(ref o.Utf8, Math.Max(o.ByteSize + extra, o.Utf8.Length * 2));
            }
            return o;
        }
        var copy = new byte[Math.Max(o.ByteSize + extra, 16)];
        o.Bytes.CopyTo(copy);
        Rc.Dec(s);
        return new StringObject(copy, o.ByteSize, o.Length);
    }

    [LeanExtern("lean_string_append")]
    private static Value Append(ReadOnlySpan<Value> a)
    {
        StringObject b = S(a[1]);
        if (b.ByteSize == 0)
        {
            return a[0];
        }
        StringObject r = Writable(a[0], b.ByteSize);
        b.Bytes.CopyTo(r.Utf8.AsSpan(r.ByteSize));
        r.ByteSize += b.ByteSize;
        r.Length += b.Length;
        return Value.Of(r);
    }

    [LeanExtern("lean_string_push")]
    private static Value Push(ReadOnlySpan<Value> a)
    {
        Span<byte> buf = stackalloc byte[4];
        int n = new Rune((int)a[1].Bits).EncodeToUtf8(buf);
        StringObject r = Writable(a[0], n);
        buf[..n].CopyTo(r.Utf8.AsSpan(r.ByteSize));
        r.ByteSize += n;
        r.Length++;
        return Value.Of(r);
    }

    /// <summary><c>String.mk</c> / <c>List.asString</c>: from a <c>List Char</c> (consumed).</summary>
    [LeanExtern("lean_string_mk")]
    private static Value Mk(ReadOnlySpan<Value> a)
    {
        var sb = new StringBuilder();
        for (Value l = a[0]; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            sb.Append(char.ConvertFromUtf32((int)cons.Objs[0].Bits));
        }
        Rc.Dec(a[0]);
        return Value.Of(StringObject.From(sb.ToString()));
    }

    [LeanExtern("lean_string_of_usize")]
    private static Value OfUSize(ReadOnlySpan<Value> a) => Value.Of(StringObject.From(a[0].Bits.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    [LeanExtern("lean_string_utf8_byte_size")]
    private static Value ByteSize(ReadOnlySpan<Value> a) => Value.Box((ulong)S(a[0]).ByteSize);

    [LeanExtern("lean_string_length")]
    private static Value Length(ReadOnlySpan<Value> a) => Value.Box((ulong)S(a[0]).Length);

    /// <summary>The code point at byte <paramref name="i"/> and its UTF-8 width; the default char (A) past the end or inside a code point.</summary>
    private static (uint Char, int Width) Decode(StringObject s, ulong i)
    {
        if (i >= (ulong)s.ByteSize)
        {
            return ('A', 1);
        }
        OperationStatus st = Rune.DecodeFromUtf8(s.Bytes[(int)i..], out Rune r, out int w);
        return st == OperationStatus.Done ? ((uint)r.Value, w) : ('A', 1);
    }

    [LeanExtern("lean_string_utf8_get")]
    [LeanExtern("lean_string_utf8_get_fast")]
    private static Value Get(ReadOnlySpan<Value> a) => Value.Box(a[1].IsScalar ? Decode(S(a[0]), a[1].Bits).Char : 'A');

    /// <summary><c>String.next</c>: the position after the char at <c>i</c> (<c>i + 1</c> at or past the end, as Lean's C does).</summary>
    [LeanExtern("lean_string_utf8_next")]
    [LeanExtern("lean_string_utf8_next_fast")]
    private static Value Next(ReadOnlySpan<Value> a)
    {
        if (!a[1].IsScalar)
        {
            return Value.Nat(a[1].AsNat + 1);
        }
        StringObject s = S(a[0]);
        ulong i = a[1].Bits;
        if (i >= (ulong)s.ByteSize)
        {
            return Value.Box(i + 1);
        }
        return Value.Box(i + (ulong)Decode(s, i).Width);
    }

    [LeanExtern("lean_string_get_byte_fast")]
    private static Value GetByte(ReadOnlySpan<Value> a) => Value.Box(S(a[0]).Utf8[(int)a[1].Bits]);

    /// <summary>A position is valid at a char boundary or the end.</summary>
    [LeanExtern("lean_string_is_valid_pos")]
    private static Value IsValidPos(ReadOnlySpan<Value> a)
    {
        StringObject s = S(a[0]);
        if (!a[1].IsScalar || a[1].Bits > (ulong)s.ByteSize)
        {
            return Value.Bool(false);
        }
        int i = (int)a[1].Bits;
        return Value.Bool(i == s.ByteSize || (s.Utf8[i] & 0xC0) != 0x80);
    }

    /// <summary><c>String.memcmp s1 s2 lstart rstart len</c>: equal byte ranges.</summary>
    [LeanExtern("lean_string_memcmp")]
    private static Value Memcmp(ReadOnlySpan<Value> a)
    {
        StringObject s1 = S(a[0]), s2 = S(a[1]);
        int l = (int)a[2].Bits, r = (int)a[3].Bits, n = (int)a[4].Bits;
        return Value.Bool(s1.Bytes.Slice(l, n).SequenceEqual(s2.Bytes.Slice(r, n)));
    }

    [LeanExtern("lean_string_contains")]
    private static Value Contains(ReadOnlySpan<Value> a)
    {
        Span<byte> buf = stackalloc byte[4];
        int n = new Rune((int)a[1].Bits).EncodeToUtf8(buf);
        return Value.Bool(S(a[0]).Bytes.IndexOf(buf[..n]) >= 0);
    }

    [LeanExtern("lean_string_dec_eq")]
    private static Value DecEq(ReadOnlySpan<Value> a) => Value.Bool(S(a[0]).Bytes.SequenceEqual(S(a[1]).Bytes));

    [LeanExtern("lean_string_dec_lt")]
    private static Value DecLt(ReadOnlySpan<Value> a) => Value.Bool(S(a[0]).Bytes.SequenceCompareTo(S(a[1]).Bytes) < 0);

    /// <summary><c>String.hash</c>: MurmurHash64A over the UTF-8 bytes, seed 11 (shared with Tenet's <c>LeanHash</c>).</summary>
    [LeanExtern("lean_string_hash")]
    private static Value Hash(ReadOnlySpan<Value> a) => Value.Box(ScipSharp.Tenet.Export.LeanHash.Murmur64A(S(a[0]).Bytes, 11));
}
