using System.Text;
namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary><c>ByteArray</c> primitives (in-place when exclusive, like <see cref="ArrayPrims"/>).</summary>
internal static class ByteArrayPrims
{
    private static ByteArrayObject B(Value v) => v.As<ByteArrayObject>();

    private static ByteArrayObject Writable(Value a, int extra = 0)
    {
        ByteArrayObject o = B(a);
        if (Rc.IsExclusive(a))
        {
            if (o.Data.Length < o.Size + extra)
            {
                Array.Resize(ref o.Data, Math.Max(o.Size + extra, Math.Max(8, o.Data.Length * 2)));
            }
            return o;
        }
        var copy = new byte[Math.Max(o.Size + extra, 8)];
        o.Data.AsSpan(0, o.Size).CopyTo(copy);
        Rc.Dec(a);
        return new ByteArrayObject(copy, o.Size);
    }

    [LeanExtern("lean_mk_empty_byte_array")]
    private static Value Empty(ReadOnlySpan<Value> a) => Value.Of(new ByteArrayObject(new byte[a[0].IsScalar ? (int)Math.Min(a[0].Bits, 1 << 20) : 0], 0));

    /// <summary><c>ByteArray.mk</c>: from an <c>Array UInt8</c> (consumed).</summary>
    [LeanExtern("lean_byte_array_mk")]
    private static Value Mk(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = a[0].As<ArrayObject>();
        var data = new byte[arr.Size];
        for (int i = 0; i < arr.Size; i++)
        {
            data[i] = (byte)arr.Data[i].Bits;
        }
        Rc.Dec(a[0]);
        return Value.Of(new ByteArrayObject(data, data.Length));
    }

    [LeanExtern("lean_byte_array_data")]
    private static Value Data(ReadOnlySpan<Value> a)
    {
        ByteArrayObject b = B(a[0]);
        var items = new Value[b.Size];
        for (int i = 0; i < b.Size; i++)
        {
            items[i] = Value.Box(b.Data[i]);
        }
        Rc.Dec(a[0]);
        return Value.Of(new ArrayObject(items, items.Length));
    }

    [LeanExtern("lean_byte_array_size")] private static Value Size(ReadOnlySpan<Value> a) => Value.Box((ulong)B(a[0]).Size);
    [LeanExtern("lean_byte_array_fget")] private static Value FGet(ReadOnlySpan<Value> a) => Value.Box(B(a[0]).Data[(int)a[1].Bits]);
    [LeanExtern("lean_byte_array_uget")] private static Value UGet(ReadOnlySpan<Value> a) => Value.Box(B(a[0]).Data[(int)a[1].Bits]);

    [LeanExtern("lean_byte_array_get")]
    private static Value Get(ReadOnlySpan<Value> a) => a[1].IsScalar && a[1].Bits < (ulong)B(a[0]).Size ? Value.Box(B(a[0]).Data[(int)a[1].Bits]) : Value.Box(0);

    [LeanExtern("lean_byte_array_push")]
    private static Value Push(ReadOnlySpan<Value> a)
    {
        ByteArrayObject r = Writable(a[0], 1);
        r.Data[r.Size++] = (byte)a[1].Bits;
        return Value.Of(r);
    }

    [LeanExtern("lean_byte_array_fset")]
    [LeanExtern("lean_byte_array_uset")]
    private static Value FSet(ReadOnlySpan<Value> a)
    {
        ByteArrayObject r = Writable(a[0]);
        r.Data[(int)a[1].Bits] = (byte)a[2].Bits;
        return Value.Of(r);
    }

    [LeanExtern("lean_byte_array_set")]
    private static Value Set(ReadOnlySpan<Value> a) => a[1].IsScalar && a[1].Bits < (ulong)B(a[0]).Size ? FSet(a) : a[0];

    [LeanExtern("lean_byte_array_hash")]
    private static Value Hash(ReadOnlySpan<Value> a) => Value.Box(ScipSharp.Lean.Kernel.Export.LeanHash.Murmur64A(B(a[0]).Data.AsSpan(0, B(a[0]).Size), 11));

    [LeanExtern("lean_byte_array_compare")]
    private static Value Compare(ReadOnlySpan<Value> a)
    {
        int c = B(a[0]).Data.AsSpan(0, B(a[0]).Size).SequenceCompareTo(B(a[1]).Data.AsSpan(0, B(a[1]).Size));
        return Value.Box(c < 0 ? 0UL : c == 0 ? 1UL : 2UL); // Ordering.lt / eq / gt
    }

    /// <summary><c>String.toUTF8</c>.</summary>
    [LeanExtern("lean_string_to_utf8")]
    private static Value ToUtf8(ReadOnlySpan<Value> a)
    {
        StringObject s = a[0].As<StringObject>();
        return Value.Of(new ByteArrayObject(s.Bytes.ToArray(), s.ByteSize));
    }

    [LeanExtern("lean_string_validate_utf8")]
    private static Value ValidateUtf8(ReadOnlySpan<Value> a) => Value.Bool(System.Text.Unicode.Utf8.IsValid(B(a[0]).Data.AsSpan(0, B(a[0]).Size)));

    /// <summary>
    /// <c>Lean.decodeLossyUTF8</c> (4.35's shell): invalid sequences become U+FFFD, as .NET's decoder replaces them.
    /// The byte array is borrowed.
    /// </summary>
    [LeanExtern("lean_decode_lossy_utf8")]
    private static Value DecodeLossyUtf8(ReadOnlySpan<Value> a)
    {
        ByteArrayObject b = B(a[0]);
        string s = Encoding.UTF8.GetString(b.Data, 0, b.Size);
        byte[] bytes = Encoding.UTF8.GetBytes(s);
        return Value.Of(new StringObject(bytes, bytes.Length, s.EnumerateRunes().Count()));
    }

    [LeanExtern("lean_string_from_utf8_unchecked")]
    private static Value FromUtf8(ReadOnlySpan<Value> a)
    {
        ByteArrayObject b = B(a[0]);
        string s = System.Text.Encoding.UTF8.GetString(b.Data, 0, b.Size);
        return Value.Of(new StringObject(b.Data.AsSpan(0, b.Size).ToArray(), b.Size, s.EnumerateRunes().Count()));
    }
}
