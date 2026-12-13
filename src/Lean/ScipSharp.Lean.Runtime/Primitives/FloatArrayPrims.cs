namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>FloatArray</c> primitives, the shared scalar-array ones (<c>lean_sarray_*</c>, used by both byte and float arrays)
/// and the rest of <c>ByteArray</c> (<c>copySlice</c>, ordering).
/// </summary>
internal static class FloatArrayPrims
{
    private static FloatArrayObject F(Value v) => v.As<FloatArrayObject>();

    private static FloatArrayObject Writable(Value a, int extra = 0)
    {
        FloatArrayObject o = F(a);
        if (Rc.IsExclusive(a))
        {
            if (o.Data.Length < o.Size + extra)
            {
                Array.Resize(ref o.Data, Math.Max(o.Size + extra, Math.Max(8, o.Data.Length * 2)));
            }
            return o;
        }
        var copy = new double[Math.Max(o.Size + extra, 8)];
        o.Data.AsSpan(0, o.Size).CopyTo(copy);
        Rc.Dec(a);
        return new FloatArrayObject(copy, o.Size);
    }

    private static bool InBounds(Value i, int size) => i.IsScalar && i.Bits < (ulong)size;

    [LeanExtern("lean_mk_empty_float_array")]
    private static Value Empty(ReadOnlySpan<Value> a) => Value.Of(new FloatArrayObject(new double[a[0].IsScalar ? (int)Math.Min(a[0].Bits, 1 << 20) : 0], 0));

    /// <summary><c>FloatArray.mk</c>: from an <c>Array Float</c> (consumed; boxed floats).</summary>
    [LeanExtern("lean_float_array_mk")]
    private static Value Mk(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = a[0].As<ArrayObject>();
        var data = new double[arr.Size];
        for (int i = 0; i < arr.Size; i++)
        {
            data[i] = arr.Data[i].AsFloat;
        }
        Rc.Dec(a[0]);
        return Value.Of(new FloatArrayObject(data, data.Length));
    }

    /// <summary><c>FloatArray.data</c>: to an <c>Array Float</c> of boxed floats (the float array is consumed).</summary>
    [LeanExtern("lean_float_array_data")]
    private static Value Data(ReadOnlySpan<Value> a)
    {
        FloatArrayObject f = F(a[0]);
        var data = new Value[f.Size];
        for (int i = 0; i < f.Size; i++)
        {
            data[i] = Value.Float(f.Data[i]);
        }
        Rc.Dec(a[0]);
        return Value.Of(new ArrayObject(data, data.Length));
    }

    [LeanExtern("lean_float_array_size")]
    private static Value Size(ReadOnlySpan<Value> a) => Value.Box((ulong)F(a[0]).Size);

    [LeanExtern("lean_float_array_fget")]
    [LeanExtern("lean_float_array_uget")]
    private static Value FGet(ReadOnlySpan<Value> a) => Value.Float(F(a[0]).Data[(int)a[1].Bits]);

    [LeanExtern("lean_float_array_get")]
    private static Value Get(ReadOnlySpan<Value> a) => Value.Float(InBounds(a[1], F(a[0]).Size) ? F(a[0]).Data[(int)a[1].Bits] : 0.0);

    [LeanExtern("lean_float_array_push")]
    private static Value Push(ReadOnlySpan<Value> a)
    {
        FloatArrayObject r = Writable(a[0], 1);
        r.Data[r.Size++] = a[1].AsFloat;
        return Value.Of(r);
    }

    [LeanExtern("lean_float_array_fset")]
    [LeanExtern("lean_float_array_uset")]
    private static Value FSet(ReadOnlySpan<Value> a)
    {
        FloatArrayObject r = Writable(a[0]);
        r.Data[(int)a[1].Bits] = a[2].AsFloat;
        return Value.Of(r);
    }

    [LeanExtern("lean_float_array_set")]
    private static Value Set(ReadOnlySpan<Value> a) => InBounds(a[1], F(a[0]).Size) ? FSet(a) : a[0];

    /// <summary><c>lean_sarray_size</c>: the element count of a byte or float array.</summary>
    [LeanExtern("lean_sarray_size")]
    private static Value SArraySize(ReadOnlySpan<Value> a) => Value.Box((ulong)(a[0].Obj switch
    {
        ByteArrayObject b => b.Size,
        FloatArrayObject f => f.Size,
        var o => throw new InvalidCastException($"expected a scalar array, found {o?.GetType().Name ?? "scalar"}"),
    }));

    /// <summary><c>lean_sarray_dec_eq</c>: element-wise (bitwise for floats, as <c>memcmp</c>).</summary>
    [LeanExtern("lean_sarray_dec_eq")]
    private static Value SArrayEq(ReadOnlySpan<Value> a) => Value.Bool((a[0].Obj, a[1].Obj) switch
    {
        (ByteArrayObject x, ByteArrayObject y) => x.Data.AsSpan(0, x.Size).SequenceEqual(y.Data.AsSpan(0, y.Size)),
        (FloatArrayObject x, FloatArrayObject y) => System.Runtime.InteropServices.MemoryMarshal.AsBytes(x.Data.AsSpan(0, x.Size))
            .SequenceEqual(System.Runtime.InteropServices.MemoryMarshal.AsBytes(y.Data.AsSpan(0, y.Size))),
        _ => false,
    });

    /// <summary><c>ByteArray.decidableLT</c>: lexicographic.</summary>
    [LeanExtern("lean_byte_array_dec_lt")]
    private static Value ByteArrayLt(ReadOnlySpan<Value> a)
    {
        ByteArrayObject x = a[0].As<ByteArrayObject>(), y = a[1].As<ByteArrayObject>();
        return Value.Bool(x.Data.AsSpan(0, x.Size).SequenceCompareTo(y.Data.AsSpan(0, y.Size)) < 0);
    }

    /// <summary>
    /// <c>ByteArray.copySlice src srcOff dest destOff len exact</c>: copy up to <c>len</c> bytes of <c>src</c> from
    /// <c>srcOff</c> into <c>dest</c> at <c>min destOff dest.size</c>, growing <c>dest</c> as needed (as <c>lean_byte_array_copy_slice</c>).
    /// </summary>
    [LeanExtern("lean_byte_array_copy_slice")]
    private static Value CopySlice(ReadOnlySpan<Value> a)
    {
        ByteArrayObject src = a[0].As<ByteArrayObject>(), dest = a[2].As<ByteArrayObject>();
        int ssz = src.Size, dsz = dest.Size;
        if (!a[1].IsScalar || a[1].Bits > (ulong)ssz)
        {
            return a[2];
        }
        int srcOff = (int)a[1].Bits;
        int len = a[4].IsScalar ? (int)Math.Min(a[4].Bits, (ulong)(ssz - srcOff)) : ssz - srcOff;
        int destOff = a[3].IsScalar ? (int)Math.Min(a[3].Bits, (ulong)dsz) : dsz;
        int newSize = Math.Max(dsz, destOff + len);
        ByteArrayObject r;
        if (Rc.IsExclusive(a[2]) && !ReferenceEquals(src, dest))
        {
            r = dest;
            if (r.Data.Length < newSize)
            {
                Array.Resize(ref r.Data, a[5].Bits != 0 ? newSize : Math.Max(newSize, r.Data.Length * 2));
            }
        }
        else
        {
            r = new ByteArrayObject(new byte[newSize], dsz);
            dest.Data.AsSpan(0, dsz).CopyTo(r.Data);
        }
        src.Data.AsSpan(srcOff, len).CopyTo(r.Data.AsSpan(destOff)); // Span.CopyTo handles overlap like memmove
        r.Size = newSize;
        if (!ReferenceEquals(r, dest))
        {
            Rc.Dec(a[2]);
        }
        return Value.Of(r);
    }

    [LeanExtern("lean_get_usize_size")]
    private static Value USizeSize(ReadOnlySpan<Value> a) => Value.Box(64);

    [LeanExtern("lean_max_small_nat")]
    private static Value MaxSmallNat(ReadOnlySpan<Value> a) => Value.Nat(ulong.MaxValue >> 1);
}
