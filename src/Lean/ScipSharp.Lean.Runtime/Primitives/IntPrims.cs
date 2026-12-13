using System.Numerics;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>Int</c> primitives. Like Lean on 64-bit platforms, an <c>Int</c> in the 32-bit range is a boxed scalar holding the
/// sign-extended value; larger ones are <see cref="MpzObject"/>s. Also the remaining <c>Nat</c> operations.
/// </summary>
internal static class IntPrims
{
    public static BigInteger Get(Value v) => v.Obj is MpzObject m ? m.Value : (long)(int)(uint)v.Bits;

    public static Value Make(BigInteger n) => n >= int.MinValue && n <= int.MaxValue ? Value.Box((ulong)(long)(int)n) : Value.Of(new MpzObject(n));

    [LeanExtern("lean_int_add")] private static Value Add(ReadOnlySpan<Value> a) => Make(Get(a[0]) + Get(a[1]));
    [LeanExtern("lean_int_sub")] private static Value Sub(ReadOnlySpan<Value> a) => Make(Get(a[0]) - Get(a[1]));
    [LeanExtern("lean_int_mul")] private static Value Mul(ReadOnlySpan<Value> a) => Make(Get(a[0]) * Get(a[1]));
    [LeanExtern("lean_int_neg")] private static Value Neg(ReadOnlySpan<Value> a) => Make(-Get(a[0]));

    /// <summary><c>Int.tdiv</c>: truncating; division by zero gives 0.</summary>
    [LeanExtern("lean_int_div")]
    [LeanExtern("lean_int_div_exact")]
    private static Value TDiv(ReadOnlySpan<Value> a) => Get(a[1]).IsZero ? Make(0) : Make(BigInteger.Divide(Get(a[0]), Get(a[1])));

    /// <summary><c>Int.tmod</c>: sign of the dividend; modulo zero gives the dividend.</summary>
    [LeanExtern("lean_int_mod")]
    private static Value TMod(ReadOnlySpan<Value> a) => Get(a[1]).IsZero ? Make(Get(a[0])) : Make(BigInteger.Remainder(Get(a[0]), Get(a[1])));

    /// <summary><c>Int.ediv</c>: Euclidean (remainder never negative); division by zero gives 0.</summary>
    [LeanExtern("lean_int_ediv")]
    private static Value EDiv(ReadOnlySpan<Value> a)
    {
        BigInteger x = Get(a[0]), y = Get(a[1]);
        if (y.IsZero)
        {
            return Make(0);
        }
        BigInteger q = BigInteger.DivRem(x, y, out BigInteger r);
        if (r.Sign < 0)
        {
            q = y.Sign > 0 ? q - 1 : q + 1;
        }
        return Make(q);
    }

    [LeanExtern("lean_int_emod")]
    private static Value EMod(ReadOnlySpan<Value> a)
    {
        BigInteger x = Get(a[0]), y = Get(a[1]);
        if (y.IsZero)
        {
            return Make(x);
        }
        BigInteger r = BigInteger.Remainder(x, y);
        return Make(r.Sign < 0 ? r + BigInteger.Abs(y) : r);
    }

    [LeanExtern("lean_int_dec_eq")] private static Value DecEq(ReadOnlySpan<Value> a) => Value.Bool(Get(a[0]) == Get(a[1]));
    [LeanExtern("lean_int_dec_lt")] private static Value DecLt(ReadOnlySpan<Value> a) => Value.Bool(Get(a[0]) < Get(a[1]));
    [LeanExtern("lean_int_dec_le")] private static Value DecLe(ReadOnlySpan<Value> a) => Value.Bool(Get(a[0]) <= Get(a[1]));
    [LeanExtern("lean_int_dec_nonneg")] private static Value DecNonneg(ReadOnlySpan<Value> a) => Value.Bool(Get(a[0]).Sign >= 0);
    [LeanExtern("lean_nat_to_int")] private static Value OfNat(ReadOnlySpan<Value> a) => Make(a[0].AsNat);
    [LeanExtern("lean_int_neg_succ_of_nat")] private static Value NegSucc(ReadOnlySpan<Value> a) => Make(-(a[0].AsNat + 1));
    [LeanExtern("lean_nat_abs")] private static Value NatAbs(ReadOnlySpan<Value> a) => Value.Nat(BigInteger.Abs(Get(a[0])));
    [LeanExtern("lean_int_to_nat")] private static Value ToNat(ReadOnlySpan<Value> a) => Value.Nat(BigInteger.Max(0, Get(a[0])));

    [LeanExtern("lean_nat_gcd")] private static Value Gcd(ReadOnlySpan<Value> a) => Value.Nat(BigInteger.GreatestCommonDivisor(a[0].AsNat, a[1].AsNat));
    [LeanExtern("lean_nat_lxor")] private static Value Lxor(ReadOnlySpan<Value> a) => Value.Nat(a[0].AsNat ^ a[1].AsNat);
    [LeanExtern("lean_nat_pred")] private static Value Pred(ReadOnlySpan<Value> a) => Value.Nat(BigInteger.Max(0, a[0].AsNat - 1));
    [LeanExtern("lean_nat_div_exact")] private static Value DivExact(ReadOnlySpan<Value> a) => a[1].AsNat.IsZero ? Value.Box(0) : Value.Nat(a[0].AsNat / a[1].AsNat);

    [LeanExtern("lean_nat_powmod")]
    private static Value PowMod(ReadOnlySpan<Value> a) => a[2].AsNat.IsZero ? Value.Nat(BigInteger.Pow(a[0].AsNat, (int)a[1].AsNat)) : Value.Nat(BigInteger.ModPow(a[0].AsNat, a[1].AsNat, a[2].AsNat));
}
