using System.Numerics;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The fixed-width integer primitives (<c>lean_uint8_add</c> … <c>lean_isize_to_float32</c>, about 250), generated from a
/// table rather than written out: values travel as their bit pattern zero-extended in <see cref="Value.Bits"/>, and each
/// operation follows its <c>lean.h</c> definition: wrapping arithmetic; division by zero gives 0 and modulo by zero the
/// dividend; shift amounts are taken modulo the width (signed types: <c>smod</c>); signed division never traps
/// (<c>MIN / -1</c> wraps); conversions go through the mathematical value, then truncate.
/// </summary>
internal static class FixedWidthPrims
{
    private sealed record IntType(string Name, int Bits, bool Signed)
    {
        public ulong Mask => Bits == 64 ? ulong.MaxValue : (1UL << Bits) - 1;

        /// <summary>The mathematical value of a bit pattern.</summary>
        public long Signed64(ulong v) => Bits == 64 ? (long)v : (long)(v << (64 - Bits)) >> (64 - Bits);

        public BigInteger Math(ulong v) => Signed ? Signed64(v) : v & Mask;

        public ulong Wrap(BigInteger x) => (ulong)(x & Mask);

        public ulong Wrap(long x) => (ulong)x & Mask;
    }

    private static readonly IntType[] Types =
    [
        new("uint8", 8, false), new("uint16", 16, false), new("uint32", 32, false), new("uint64", 64, false), new("usize", 64, false),
        new("int8", 8, true), new("int16", 16, true), new("int32", 32, true), new("int64", 64, true), new("isize", 64, true),
    ];

    internal static void Register(Dictionary<string, Extern> map)
    {
        foreach (IntType t in Types)
        {
            void Def(string op, Extern f) => map.TryAdd($"lean_{t.Name}_{op}", f);
            ulong M(ulong v) => v & t.Mask;

            Def("add", a => Value.Box(M(a[0].Bits + a[1].Bits)));
            Def("sub", a => Value.Box(M(a[0].Bits - a[1].Bits)));
            Def("mul", a => Value.Box(M(a[0].Bits * a[1].Bits)));
            Def("land", a => Value.Box(M(a[0].Bits & a[1].Bits)));
            Def("lor", a => Value.Box(M(a[0].Bits | a[1].Bits)));
            Def("xor", a => Value.Box(M(a[0].Bits ^ a[1].Bits)));
            Def("complement", a => Value.Box(M(~a[0].Bits)));
            Def("neg", a => Value.Box(M(0 - a[0].Bits)));
            Def("dec_eq", a => Value.Bool(M(a[0].Bits) == M(a[1].Bits)));
            if (t.Signed)
            {
                Def("div", a =>
                {
                    long x = t.Signed64(a[0].Bits), y = t.Signed64(a[1].Bits);
                    return Value.Box(y == 0 ? 0 : t.Wrap(y == -1 ? -(BigInteger)x : x / y));
                });
                Def("mod", a =>
                {
                    long x = t.Signed64(a[0].Bits), y = t.Signed64(a[1].Bits);
                    return Value.Box(y == 0 ? M(a[0].Bits) : y == -1 ? 0 : t.Wrap(x % y));
                });
                Def("shift_left", a => Value.Box(M(a[0].Bits << (int)(((t.Signed64(a[1].Bits) % t.Bits) + t.Bits) % t.Bits))));
                Def("shift_right", a => Value.Box(t.Wrap(t.Signed64(a[0].Bits) >> (int)(((t.Signed64(a[1].Bits) % t.Bits) + t.Bits) % t.Bits))));
                Def("dec_lt", a => Value.Bool(t.Signed64(a[0].Bits) < t.Signed64(a[1].Bits)));
                Def("dec_le", a => Value.Bool(t.Signed64(a[0].Bits) <= t.Signed64(a[1].Bits)));
                Def("abs", a => Value.Box(t.Wrap(BigInteger.Abs(t.Signed64(a[0].Bits)))));
                Def("of_int", a => Value.Box(t.Wrap(IntPrims.Get(a[0]))));
                Def("to_int", a => IntPrims.Make(t.Signed64(a[0].Bits)));
            }
            else
            {
                Def("div", a => Value.Box(M(a[1].Bits) == 0 ? 0 : M(a[0].Bits) / M(a[1].Bits)));
                Def("mod", a => Value.Box(M(a[1].Bits) == 0 ? M(a[0].Bits) : M(a[0].Bits) % M(a[1].Bits)));
                Def("shift_left", a => Value.Box(M(a[0].Bits << (int)(M(a[1].Bits) % (ulong)t.Bits))));
                Def("shift_right", a => Value.Box(M(a[0].Bits) >> (int)(M(a[1].Bits) % (ulong)t.Bits)));
                Def("dec_lt", a => Value.Bool(M(a[0].Bits) < M(a[1].Bits)));
                Def("dec_le", a => Value.Bool(M(a[0].Bits) <= M(a[1].Bits)));
                Def("log2", a => Value.Box(M(a[0].Bits) == 0 ? 0 : (ulong)(63 - BitOperations.LeadingZeroCount(M(a[0].Bits)))));
                Def("to_nat", a => Value.Nat(M(a[0].Bits)));
            }
            Def("of_nat", a => Value.Box(a[0].IsScalar ? M(a[0].Bits) : t.Wrap(a[0].AsNat)));
            Def("of_nat_mk", a => Value.Box(a[0].IsScalar ? M(a[0].Bits) : t.Wrap(a[0].AsNat)));
            Def("to_float", a => Value.Float((double)t.Math(a[0].Bits)));
            Def("to_float32", a => Value.Box(BitConverter.SingleToUInt32Bits((float)t.Math(a[0].Bits))));
            foreach (IntType u in Types)
            {
                IntType target = u;
                Def("to_" + u.Name, a => Value.Box(target.Wrap(t.Math(a[0].Bits))));
            }
            map.TryAdd($"lean_bool_to_{t.Name}", a => Value.Box(a[0].Bits & 1));
        }
        // a few that take or return other shapes
        map.TryAdd("lean_uint64_of_nat", a => Value.Box(a[0].IsScalar ? a[0].Bits : (ulong)(a[0].AsNat & ulong.MaxValue)));
    }
}
