namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary><c>Array</c> primitives. <c>push</c>/<c>fset</c> update in place when the array is exclusive, as Lean's do.</summary>
public static class ArrayPrims
{
    private static ArrayObject A(Value v) => v.As<ArrayObject>();

    /// <summary>Copies made because an array was shared (diagnostics).</summary>
    public static long Copies, CopiedElements;

    private static readonly bool s_traceCopies = System.Environment.GetEnvironmentVariable("SCIP_DEBUG_COPIES") is not null;

    /// <summary>An exclusive array: <paramref name="a"/> when it has one owner, else a copy whose elements gain a reference.</summary>
    internal static ArrayObject Writable(Value a, int extra = 0)
    {
        ArrayObject o = A(a);
        if (Rc.IsExclusive(a))
        {
            if (o.Data.Length < o.Size + extra)
            {
                Array.Resize(ref o.Data, Math.Max(o.Size + extra, Math.Max(4, o.Data.Length * 2)));
            }
            return o;
        }
        Copies++;
        CopiedElements += o.Size;
        if (o.Size >= 64 && s_traceCopies)
        {
            Console.Error.WriteLine($"[copy] {o.Size} rc={o.Rc} " + Host.DescribeStack());
        }
        var copy = new Value[Math.Max(o.Size + extra, 4)];
        o.Items.CopyTo(copy);
        foreach (Value v in o.Items)
        {
            Rc.Inc(v);
        }
        Rc.Dec(a);
        return new ArrayObject(copy, o.Size);
    }

    /// <summary><c>Array.mk</c> / <c>List.toArray</c>: from a list (consumed; the elements move into the array).</summary>
    [LeanExtern("lean_array_mk")]
    [LeanExtern("lean_list_to_array")]
    private static Value Mk(ReadOnlySpan<Value> a)
    {
        var items = new List<Value>();
        for (Value l = a[^1]; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            Rc.Inc(cons.Objs[0]);
            items.Add(cons.Objs[0]);
        }
        Rc.Dec(a[^1]);
        return Value.Of(new ArrayObject(items.ToArray(), items.Count));
    }

    [LeanExtern("lean_mk_empty_array_with_capacity")]
    private static Value Empty(ReadOnlySpan<Value> a) => Value.Of(new ArrayObject(a[0].IsScalar ? (int)Math.Min(a[0].Bits, 1 << 20) : 0));

    [LeanExtern("lean_array_get_size")]
    [LeanExtern("lean_array_size")]
    private static Value Size(ReadOnlySpan<Value> a) => Value.Box((ulong)A(a[^1]).Size);

    /// <summary><c>Array.get</c> with a proof: borrowed array, borrowed result (the caller increments it if it keeps it).</summary>
    [LeanExtern("lean_array_fget_borrowed")]
    private static Value FGetBorrowed(ReadOnlySpan<Value> a) => A(a[^2]).Get((int)a[^1].Bits);

    [LeanExtern("lean_array_fget")]
    private static Value FGet(ReadOnlySpan<Value> a)
    {
        Value v = A(a[^2]).Get((int)a[^1].Bits);
        Rc.Inc(v);
        return v;
    }

    /// <summary><c>a[i]!</c>: element or the default (<c>Inhabited</c> instance, first argument).</summary>
    [LeanExtern("lean_array_get_borrowed")]
    private static Value GetBorrowed(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = A(a[^2]);
        return a[^1].IsScalar && a[^1].Bits < (ulong)arr.Size ? arr.Get((int)a[^1].Bits) : a[^3];
    }

    [LeanExtern("lean_array_get")]
    private static Value Get(ReadOnlySpan<Value> a)
    {
        Value v = GetBorrowed(a);
        Rc.Inc(v);
        return v;
    }

    [LeanExtern("lean_array_push")]
    private static Value Push(ReadOnlySpan<Value> a)
    {
        ArrayObject r = Writable(a[^2], 1);
        r.Data[r.Size++] = a[^1];
        return Value.Of(r);
    }

    [LeanExtern("lean_array_fset")]
    private static Value FSet(ReadOnlySpan<Value> a)
    {
        ArrayObject r = Writable(a[^3]);
        int i = (int)a[^2].Bits;
        Rc.Dec(r.Data[i]);
        r.Data[i] = a[^1];
        return Value.Of(r);
    }

    [LeanExtern("lean_array_set")]
    private static Value Set(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = A(a[^3]);
        if (!a[^2].IsScalar || a[^2].Bits >= (ulong)arr.Size)
        {
            Rc.Dec(a[^1]);
            return a[^3];
        }
        return FSet(a);
    }

    [LeanExtern("lean_array_pop")]
    private static Value Pop(ReadOnlySpan<Value> a)
    {
        ArrayObject r = Writable(a[^1]);
        if (r.Size > 0)
        {
            r.Size--;
            Rc.Dec(r.Data[r.Size]);
            r.Data[r.Size] = default;
        }
        return Value.Of(r);
    }

    /// <summary><c>Array.uget</c>: like <c>fget</c> with a <c>USize</c> index.</summary>
    [LeanExtern("lean_array_uget")]
    private static Value UGet(ReadOnlySpan<Value> a) => FGet(a);

    [LeanExtern("lean_array_uget_borrowed")]
    private static Value UGetBorrowed(ReadOnlySpan<Value> a) => FGetBorrowed(a);

    [LeanExtern("lean_array_uset")]
    private static Value USet(ReadOnlySpan<Value> a) => FSet(a);

    /// <summary><c>Array.replicate n v</c>: <paramref name="a"/> is <c>[n, v]</c>, both owned.</summary>
    [LeanExtern("lean_mk_array")]
    private static Value MkArray(ReadOnlySpan<Value> a)
    {
        int n = checked((int)a[^2].AsNat);
        Value v = a[^1];
        var data = new Value[Math.Max(n, 1)];
        for (int i = 0; i < n; i++)
        {
            data[i] = v;
        }
        if (n == 0)
        {
            Rc.Dec(v);
        }
        else
        {
            for (int i = 1; i < n; i++)
            {
                Rc.Inc(v);
            }
        }
        return Value.Of(new ArrayObject(data, n));
    }

    /// <summary><c>Array.swap a i j</c> (in bounds by proof).</summary>
    [LeanExtern("lean_array_fswap")]
    private static Value FSwap(ReadOnlySpan<Value> a)
    {
        ArrayObject r = Writable(a[^3]);
        int i = (int)a[^2].Bits, j = (int)a[^1].Bits;
        (r.Data[i], r.Data[j]) = (r.Data[j], r.Data[i]);
        return Value.Of(r);
    }

    /// <summary><c>Array.swapIfInBounds a i j</c>: unchanged when either index is out of bounds.</summary>
    [LeanExtern("lean_array_swap")]
    private static Value Swap(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = A(a[^3]);
        bool ok = a[^2].IsScalar && a[^2].Bits < (ulong)arr.Size && a[^1].IsScalar && a[^1].Bits < (ulong)arr.Size;
        return ok ? FSwap(a) : a[^3];
    }

    /// <summary><c>Array.toList</c>: the array is consumed.</summary>
    [LeanExtern("lean_array_to_list")]
    private static Value ToList(ReadOnlySpan<Value> a)
    {
        ArrayObject arr = A(a[^1]);
        Value list = Value.Box(0); // List.nil
        for (int i = arr.Size - 1; i >= 0; i--)
        {
            Value v = arr.Get(i);
            Rc.Inc(v);
            list = Value.Of(new CtorObject(1, [v, list]));
        }
        Rc.Dec(a[^1]);
        return list;
    }
}
