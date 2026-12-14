namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>Fixed-width integers, hashing, names, platform queries and panics.</summary>
internal static class MiscPrims
{
    /// <summary>
    /// Compacted-region hints (<c>markLinear</c>, <c>propagateMark</c>): no-ops here, the (last, owned) argument is returned.
    /// </summary>
    [LeanExtern("lean_array_mark_linear")]
    [LeanExtern("lean_sarray_mark_linear")]
    [LeanExtern("lean_string_mark_linear")]
    [LeanExtern("lean_array_propagate_mark")]
    [LeanExtern("lean_sarray_propagate_mark")]
    [LeanExtern("lean_string_propagate_mark")]
    private static Value MarkHint(ReadOnlySpan<Value> a) => a[^1];

    [LeanExtern("lean_uint8_dec_eq")]
    [LeanExtern("lean_uint16_dec_eq")]
    [LeanExtern("lean_uint32_dec_eq")]
    [LeanExtern("lean_uint64_dec_eq")]
    [LeanExtern("lean_usize_dec_eq")]
    private static Value DecEq(ReadOnlySpan<Value> a) => Value.Bool(a[0].Bits == a[1].Bits);

    [LeanExtern("lean_uint8_dec_lt")]
    [LeanExtern("lean_uint16_dec_lt")]
    [LeanExtern("lean_uint32_dec_lt")]
    [LeanExtern("lean_uint64_dec_lt")]
    [LeanExtern("lean_usize_dec_lt")]
    private static Value DecLt(ReadOnlySpan<Value> a) => Value.Bool(a[0].Bits < a[1].Bits);

    [LeanExtern("lean_uint8_dec_le")]
    [LeanExtern("lean_uint16_dec_le")]
    [LeanExtern("lean_uint32_dec_le")]
    [LeanExtern("lean_uint64_dec_le")]
    [LeanExtern("lean_usize_dec_le")]
    private static Value DecLe(ReadOnlySpan<Value> a) => Value.Bool(a[0].Bits <= a[1].Bits);

    [LeanExtern("lean_uint64_mix_hash")]
    private static Value MixHash(ReadOnlySpan<Value> a) => Value.Box(ScipSharp.Lean.Kernel.Export.LeanHash.Mix(a[0].Bits, a[1].Bits));

    [LeanExtern("lean_system_platform_nbits")]
    private static Value PlatformNBits(ReadOnlySpan<Value> a) => Value.Box(64);

    /// <summary><c>Name.beq</c>: by the stored hash first, then structurally.</summary>
    [LeanExtern("lean_name_eq")]
    private static Value NameEq(ReadOnlySpan<Value> a) => Value.Bool(Names.Equal(a[0], a[1]));

    /// <summary>A panic prints the message and returns the default value (Lean's behaviour without <c>LEAN_ABORT_ON_PANIC</c>).</summary>
    [LeanExtern("lean_panic_fn_borrowed")]
    [LeanExtern("lean_panic_fn")]
    private static Value Panic(ReadOnlySpan<Value> a)
    {
        Panics.Report(a[^1].Obj is StringObject s ? s.ToString() : "PANIC");
        Rc.Inc(a[0]);
        return a[0];
    }
}

/// <summary>Where panics go; tests read <see cref="Last"/>.</summary>
public static class Panics
{
    [ThreadStatic] private static string? t_last;

    public static string? Last => t_last;

    public static void Report(string message)
    {
        t_last = message;
        Host.Stderr.WriteLine(message);
    }
}

/// <summary>Runtime <c>Lean.Name</c> objects: <c>anonymous</c> is the scalar 0; <c>str p s</c> (tag 1) and <c>num p n</c> (tag 2) carry their hash as a 64-bit scalar field (<c>Name.hash</c> is a computed field).</summary>
public static class Names
{
    public static ulong Hash(Value n) => n.RawObj switch
    {
        Compacted.MappedPart p => BitConverter.ToUInt64(p.Scalars(n.Bits)),
        CtorObject c => BitConverter.ToUInt64(c.Scalars),
        _ => n.Obj is CtorObject d ? BitConverter.ToUInt64(d.Scalars) : 1723UL,
    };

    public static Value Str(Value pre, string s)
    {
        ulong h = ScipSharp.Lean.Kernel.Export.LeanHash.Mix(Hash(pre), ScipSharp.Lean.Kernel.Export.LeanHash.String(s));
        return Value.Of(new CtorObject(1, [pre, Value.Of(StringObject.From(s))], BitConverter.GetBytes(h)));
    }

    public static Value Num(Value pre, ulong v) =>
        Value.Of(new CtorObject(2, [pre, Value.Box(v)], BitConverter.GetBytes(ScipSharp.Lean.Kernel.Export.LeanHash.Mix(Hash(pre), v))));

    /// <summary>A dotted name (no escaping: each component is taken as written).</summary>
    public static Value Parse(string dotted)
    {
        Value n = Value.Box(0);
        foreach (string part in dotted.Split('.'))
        {
            n = Str(n, part);
        }
        return n;
    }

    public static bool Equal(Value a, Value b)
    {
        while (true)
        {
            if (a.Equals(b))
            {
                return true;
            }
            if (a.IsScalar || b.IsScalar || Hash(a) != Hash(b))
            {
                return false;
            }
            if (a.Obj is not CtorObject x || b.Obj is not CtorObject y || x.Tag != y.Tag || Hash(a) != Hash(b))
            {
                return false;
            }
            bool same = x.Tag == 1
                ? ((StringObject)x.Objs[1].Obj!).Bytes.SequenceEqual(((StringObject)y.Objs[1].Obj!).Bytes)
                : x.Objs[1].AsNat == y.Objs[1].AsNat;
            if (!same)
            {
                return false;
            }
            a = x.Objs[0];
            b = y.Objs[0];
        }
    }
}
