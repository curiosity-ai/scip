using System.Numerics;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary><c>Nat</c> primitives (<c>lean_nat_*</c>). Arguments are borrowed; results are fresh.</summary>
internal static class NatPrims
{
    private static BigInteger N(Value v) => v.AsNat;

    [LeanExtern("lean_nat_add")]
    private static Value Add(ReadOnlySpan<Value> a) => a[0].IsScalar && a[1].IsScalar && a[0].Bits + a[1].Bits <= Value.MaxSmallNat
        ? Value.Box(a[0].Bits + a[1].Bits) : Value.Nat(N(a[0]) + N(a[1]));

    [LeanExtern("lean_nat_sub")]
    private static Value Sub(ReadOnlySpan<Value> a)
    {
        if (a[0].IsScalar && a[1].IsScalar)
        {
            return Value.Box(a[0].Bits >= a[1].Bits ? a[0].Bits - a[1].Bits : 0);
        }
        BigInteger d = N(a[0]) - N(a[1]);
        return Value.Nat(d.Sign < 0 ? BigInteger.Zero : d);
    }

    [LeanExtern("lean_nat_mul")]
    private static Value Mul(ReadOnlySpan<Value> a) => Value.Nat(N(a[0]) * N(a[1]));

    [LeanExtern("lean_nat_div")]
    private static Value Div(ReadOnlySpan<Value> a)
    {
        if (a[0].IsScalar && a[1].IsScalar)
        {
            return Value.Box(a[1].Bits == 0 ? 0 : a[0].Bits / a[1].Bits);
        }
        BigInteger d = N(a[1]);
        return d.IsZero ? Value.Box(0) : Value.Nat(N(a[0]) / d);
    }

    [LeanExtern("lean_nat_mod")]
    private static Value Mod(ReadOnlySpan<Value> a)
    {
        if (a[0].IsScalar && a[1].IsScalar)
        {
            return Value.Box(a[1].Bits == 0 ? a[0].Bits : a[0].Bits % a[1].Bits);
        }
        BigInteger d = N(a[1]);
        return d.IsZero ? Value.Nat(N(a[0])) : Value.Nat(N(a[0]) % d);
    }

    [LeanExtern("lean_nat_pow")]
    private static Value Pow(ReadOnlySpan<Value> a) => Value.Nat(BigInteger.Pow(N(a[0]), checked((int)N(a[1]))));

    [LeanExtern("lean_nat_dec_eq")]
    private static Value DecEq(ReadOnlySpan<Value> a) => Value.Bool(a[0].IsScalar && a[1].IsScalar ? a[0].Bits == a[1].Bits : N(a[0]) == N(a[1]));

    [LeanExtern("lean_nat_dec_lt")]
    private static Value DecLt(ReadOnlySpan<Value> a) => Value.Bool(a[0].IsScalar && a[1].IsScalar ? a[0].Bits < a[1].Bits : N(a[0]) < N(a[1]));

    [LeanExtern("lean_nat_dec_le")]
    private static Value DecLe(ReadOnlySpan<Value> a) => Value.Bool(a[0].IsScalar && a[1].IsScalar ? a[0].Bits <= a[1].Bits : N(a[0]) <= N(a[1]));

    [LeanExtern("lean_nat_log2")]
    private static Value Log2(ReadOnlySpan<Value> a) => Value.Box(N(a[0]).IsZero ? 0UL : (ulong)(N(a[0]).GetBitLength() - 1));

    [LeanExtern("lean_nat_land")]
    private static Value Land(ReadOnlySpan<Value> a) => Value.Nat(N(a[0]) & N(a[1]));

    [LeanExtern("lean_nat_lor")]
    private static Value Lor(ReadOnlySpan<Value> a) => Value.Nat(N(a[0]) | N(a[1]));

    [LeanExtern("lean_nat_shiftl")]
    private static Value Shiftl(ReadOnlySpan<Value> a) => Value.Nat(N(a[0]) << checked((int)N(a[1])));

    [LeanExtern("lean_nat_shiftr")]
    private static Value Shiftr(ReadOnlySpan<Value> a) => Value.Nat(N(a[0]) >> (int)BigInteger.Min(N(a[1]), int.MaxValue));

    /// <summary><c>USize.ofNat</c>: the value modulo 2^64.</summary>
    [LeanExtern("lean_usize_of_nat")]
    [LeanExtern("lean_uint64_of_nat")]
    private static Value USizeOfNat(ReadOnlySpan<Value> a) => a[0].IsScalar ? a[0] : Value.Box((ulong)(N(a[0]) & ulong.MaxValue));

    [LeanExtern("lean_uint32_of_nat")]
    private static Value UInt32OfNat(ReadOnlySpan<Value> a) => Value.Box((uint)(a[0].IsScalar ? a[0].Bits : (ulong)(N(a[0]) & uint.MaxValue)));

    [LeanExtern("lean_uint8_of_nat")]
    private static Value UInt8OfNat(ReadOnlySpan<Value> a) => Value.Box((byte)(a[0].IsScalar ? a[0].Bits : (ulong)(N(a[0]) & byte.MaxValue)));

    [LeanExtern("lean_usize_to_nat")]
    [LeanExtern("lean_uint64_to_nat")]
    private static Value USizeToNat(ReadOnlySpan<Value> a) => Value.Nat(a[0].Bits);

    [LeanExtern("lean_uint32_to_nat")]
    [LeanExtern("lean_uint8_to_nat")]
    [LeanExtern("lean_uint16_to_nat")]
    private static Value SmallToNat(ReadOnlySpan<Value> a) => Value.Box(a[0].Bits);
}
