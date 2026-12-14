using System.Reflection;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Compacted;
using ScipSharp.Lean.Runtime.Primitives;

namespace ScipSharp.Lean.Interpreter.Compiler;

/// <summary>
/// Primitives compiled code calls as plain static methods (no delegate, no argument buffer): the small, very frequent
/// ones (small-<c>Nat</c> arithmetic and comparisons, fixed-width integers, array size and element access, pointer
/// addresses). Each does exactly what its registered primitive does, falling back to it outside the fast path (big
/// numbers), so the result is the same either way. Parameters are the arguments the C function takes (erased ones dropped).
/// </summary>
public static class Intrinsics
{
    private static readonly Dictionary<string, MethodInfo> s_bySymbol = Build();

    /// <summary>The intrinsic for the C symbol <paramref name="symbol"/> taking <paramref name="arity"/> arguments, if there is one.</summary>
    public static MethodInfo? Find(string? symbol, int arity) =>
        symbol is not null && s_bySymbol.TryGetValue(symbol, out MethodInfo? m) && m.GetParameters().Length == arity ? m : null;

    private static Dictionary<string, MethodInfo> Build()
    {
        var map = new Dictionary<string, MethodInfo>(StringComparer.Ordinal);
        foreach (MethodInfo m in typeof(Intrinsics).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            foreach (IntrinsicAttribute a in m.GetCustomAttributes<IntrinsicAttribute>())
            {
                map[a.Symbol] = m;
            }
        }
        return map;
    }

    private static Extern Prim(string symbol) => PrimitiveRegistry.All[symbol];

    private static readonly Extern s_natAdd = Prim("lean_nat_add");
    private static readonly Extern s_natSub = Prim("lean_nat_sub");
    private static readonly Extern s_natEq = Prim("lean_nat_dec_eq");
    private static readonly Extern s_natLt = Prim("lean_nat_dec_lt");
    private static readonly Extern s_natLe = Prim("lean_nat_dec_le");
    private static readonly Extern s_usizeOfNat = Prim("lean_usize_of_nat");

    // ---- Nat (small values are scalars up to Value.MaxSmallNat)

    [Intrinsic("lean_nat_add")]
    public static Value NatAdd(Value a, Value b) =>
        a.Obj is null && b.Obj is null && a.Bits + b.Bits <= Value.MaxSmallNat ? Value.Box(a.Bits + b.Bits) : Arity.Call2(s_natAdd, a, b);

    [Intrinsic("lean_nat_sub")]
    public static Value NatSub(Value a, Value b) =>
        a.Obj is null && b.Obj is null ? Value.Box(a.Bits >= b.Bits ? a.Bits - b.Bits : 0) : Arity.Call2(s_natSub, a, b);

    [Intrinsic("lean_nat_dec_eq")]
    public static Value NatDecEq(Value a, Value b) => a.Obj is null && b.Obj is null ? Value.Bool(a.Bits == b.Bits) : Arity.Call2(s_natEq, a, b);

    [Intrinsic("lean_nat_dec_lt")]
    public static Value NatDecLt(Value a, Value b) => a.Obj is null && b.Obj is null ? Value.Bool(a.Bits < b.Bits) : Arity.Call2(s_natLt, a, b);

    [Intrinsic("lean_nat_dec_le")]
    public static Value NatDecLe(Value a, Value b) => a.Obj is null && b.Obj is null ? Value.Bool(a.Bits <= b.Bits) : Arity.Call2(s_natLe, a, b);

    [Intrinsic("lean_usize_of_nat")]
    [Intrinsic("lean_uint64_of_nat")]
    public static Value USizeOfNat(Value a) => a.Obj is null ? a : Arity.Call1(s_usizeOfNat, a);

    [Intrinsic("lean_usize_to_nat")]
    [Intrinsic("lean_uint64_to_nat")]
    public static Value USizeToNat(Value a) => a.Bits <= Value.MaxSmallNat ? Value.Box(a.Bits) : Value.Nat(a.Bits);

    // ---- 64-bit integers (USize is 64 bits); shifts are taken modulo the width, as Lean's C does

    [Intrinsic("lean_uint64_shift_right")]
    [Intrinsic("lean_usize_shift_right")]
    public static Value U64Shr(Value a, Value b) => Value.Box(a.Bits >> (int)(b.Bits % 64));

    [Intrinsic("lean_uint64_shift_left")]
    [Intrinsic("lean_usize_shift_left")]
    public static Value U64Shl(Value a, Value b) => Value.Box(a.Bits << (int)(b.Bits % 64));

    [Intrinsic("lean_uint64_xor")]
    [Intrinsic("lean_usize_xor")]
    public static Value U64Xor(Value a, Value b) => Value.Box(a.Bits ^ b.Bits);

    [Intrinsic("lean_uint64_land")]
    [Intrinsic("lean_usize_land")]
    public static Value U64And(Value a, Value b) => Value.Box(a.Bits & b.Bits);

    [Intrinsic("lean_uint64_lor")]
    [Intrinsic("lean_usize_lor")]
    public static Value U64Or(Value a, Value b) => Value.Box(a.Bits | b.Bits);

    [Intrinsic("lean_uint64_add")]
    [Intrinsic("lean_usize_add")]
    public static Value U64Add(Value a, Value b) => Value.Box(unchecked(a.Bits + b.Bits));

    [Intrinsic("lean_uint64_sub")]
    [Intrinsic("lean_usize_sub")]
    public static Value U64Sub(Value a, Value b) => Value.Box(unchecked(a.Bits - b.Bits));

    [Intrinsic("lean_uint64_mul")]
    [Intrinsic("lean_usize_mul")]
    public static Value U64Mul(Value a, Value b) => Value.Box(unchecked(a.Bits * b.Bits));

    [Intrinsic("lean_uint64_dec_eq")]
    [Intrinsic("lean_usize_dec_eq")]
    [Intrinsic("lean_uint32_dec_eq")]
    [Intrinsic("lean_uint16_dec_eq")]
    [Intrinsic("lean_uint8_dec_eq")]
    public static Value UDecEq(Value a, Value b) => Value.Bool(a.Bits == b.Bits);

    [Intrinsic("lean_uint64_dec_lt")]
    [Intrinsic("lean_usize_dec_lt")]
    [Intrinsic("lean_uint32_dec_lt")]
    [Intrinsic("lean_uint16_dec_lt")]
    [Intrinsic("lean_uint8_dec_lt")]
    public static Value UDecLt(Value a, Value b) => Value.Bool(a.Bits < b.Bits);

    [Intrinsic("lean_uint64_dec_le")]
    [Intrinsic("lean_usize_dec_le")]
    [Intrinsic("lean_uint32_dec_le")]
    [Intrinsic("lean_uint16_dec_le")]
    [Intrinsic("lean_uint8_dec_le")]
    public static Value UDecLe(Value a, Value b) => Value.Bool(a.Bits <= b.Bits);

    [Intrinsic("lean_uint64_to_usize")]
    [Intrinsic("lean_usize_to_uint64")]
    [Intrinsic("lean_uint32_to_uint64")]
    [Intrinsic("lean_uint32_to_usize")]
    [Intrinsic("lean_uint8_to_uint64")]
    [Intrinsic("lean_uint16_to_uint64")]
    public static Value Widen(Value a) => a;

    [Intrinsic("lean_uint64_to_uint32")]
    [Intrinsic("lean_usize_to_uint32")]
    public static Value ToU32(Value a) => Value.Box((uint)a.Bits);

    [Intrinsic("lean_uint64_mix_hash")]
    public static Value MixHash(Value a, Value b) => Value.Box(ScipSharp.Lean.Kernel.Export.LeanHash.Mix(a.Bits, b.Bits));

    // ---- arrays (borrowed results are not incremented; owned ones are)

    [Intrinsic("lean_array_get_size")]
    [Intrinsic("lean_array_size")]
    public static Value ArraySize(Value a) => Value.Box(a.RawObj is MappedPart p ? (ulong)p.ArraySize(a.Bits) : (ulong)a.As<ArrayObject>().Size);

    [Intrinsic("lean_array_uget_borrowed")]
    [Intrinsic("lean_array_fget_borrowed")]
    public static Value ArrayGetBorrowed(Value a, Value i) => a.RawObj is MappedPart p ? p.ArrayElement(a.Bits, (long)i.Bits) : a.As<ArrayObject>().Get((int)i.Bits);

    [Intrinsic("lean_array_uget")]
    [Intrinsic("lean_array_fget")]
    public static Value ArrayGet(Value a, Value i)
    {
        Value v = ArrayGetBorrowed(a, i);
        Rc.Inc(v);
        return v;
    }

    /// <summary><c>a[i]!</c>: the element, or the default (the <c>Inhabited</c> instance, first) when out of range.</summary>
    [Intrinsic("lean_array_get_borrowed")]
    public static Value ArrayGetOrDefaultBorrowed(Value dflt, Value a, Value i)
    {
        if (a.RawObj is MappedPart p)
        {
            return i.RawObj is null && i.Bits < (ulong)p.ArraySize(a.Bits) ? p.ArrayElement(a.Bits, (long)i.Bits) : dflt;
        }
        ArrayObject arr = a.As<ArrayObject>();
        return i.Obj is null && i.Bits < (ulong)arr.Size ? arr.Get((int)i.Bits) : dflt;
    }

    [Intrinsic("lean_array_get")]
    public static Value ArrayGetOrDefault(Value dflt, Value a, Value i)
    {
        Value v = ArrayGetOrDefaultBorrowed(dflt, a, i);
        Rc.Inc(v);
        return v;
    }

    /// <summary><c>Array.push</c>: in place when the array is exclusive (array and element owned).</summary>
    [Intrinsic("lean_array_push")]
    public static Value ArrayPush(Value a, Value v)
    {
        ArrayObject r = ArrayPrims.Writable(a, 1);
        r.Data[r.Size++] = v;
        return Value.Of(r);
    }

    [Intrinsic("lean_array_uset")]
    [Intrinsic("lean_array_fset")]
    public static Value ArraySet(Value a, Value i, Value v)
    {
        ArrayObject r = ArrayPrims.Writable(a);
        int k = (int)i.Bits;
        Rc.Dec(r.Data[k]);
        r.Data[k] = v;
        return Value.Of(r);
    }

    // ---- objects

    [Intrinsic("lean_ptr_addr")]
    public static Value PtrAddr(Value a) => Value.Box(a.Obj is { } o ? o.Address : a.Bits << 1 | 1);
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class IntrinsicAttribute(string symbol) : Attribute
{
    public string Symbol { get; } = symbol;
}
