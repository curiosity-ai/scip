using System.Globalization;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary><c>Float</c> (bits in <see cref="Value.Bits"/>) and <c>Float32</c> (bits in the low 32) primitives.</summary>
internal static class FloatPrims
{
    private static double D(Value v) => v.AsFloat;

    private static float F(Value v) => BitConverter.UInt32BitsToSingle((uint)v.Bits);

    private static Value F32(float f) => Value.Box(BitConverter.SingleToUInt32Bits(f));

    /// <summary><c>Float.toString</c>: C's <c>%f</c> (six decimals, exact expansion), <c>inf</c>/<c>-inf</c>, <c>NaN</c>.</summary>
    internal static string Format(double d) =>
        double.IsNaN(d) ? "NaN"
        : double.IsPositiveInfinity(d) ? "inf"
        : double.IsNegativeInfinity(d) ? "-inf"
        : d.ToString("F6", CultureInfo.InvariantCulture);

    internal static void Register(Dictionary<string, Extern> map)
    {
        map.TryAdd("lean_float_add", a => Value.Float(D(a[0]) + D(a[1])));
        map.TryAdd("lean_float_sub", a => Value.Float(D(a[0]) - D(a[1])));
        map.TryAdd("lean_float_mul", a => Value.Float(D(a[0]) * D(a[1])));
        map.TryAdd("lean_float_div", a => Value.Float(D(a[0]) / D(a[1])));
        map.TryAdd("lean_float_negate", a => Value.Float(-D(a[0])));
        map.TryAdd("lean_float_beq", a => Value.Bool(D(a[0]) == D(a[1])));
        map.TryAdd("lean_float_decLt", a => Value.Bool(D(a[0]) < D(a[1])));
        map.TryAdd("lean_float_decLe", a => Value.Bool(D(a[0]) <= D(a[1])));
        map.TryAdd("lean_float_isnan", a => Value.Bool(double.IsNaN(D(a[0]))));
        map.TryAdd("lean_float_isinf", a => Value.Bool(double.IsInfinity(D(a[0]))));
        map.TryAdd("lean_float_isfinite", a => Value.Bool(double.IsFinite(D(a[0]))));
        map.TryAdd("lean_float_to_bits", a => Value.Box(a[0].Bits));
        map.TryAdd("lean_float_of_bits", a => Value.Box(a[0].Bits));
        map.TryAdd("lean_float_to_string", a => Value.Of(StringObject.From(Format(D(a[0])))));
        map.TryAdd("lean_float_to_float32", a => F32((float)D(a[0])));
        map.TryAdd("lean_float_scaleb", a => Value.Float(Math.ScaleB(D(a[0]), (int)System.Numerics.BigInteger.Clamp(IntPrims.Get(a[1]), int.MinValue, int.MaxValue))));
        map.TryAdd("lean_float_minimum", a => Value.Float(Math.Min(D(a[0]), D(a[1]))));
        map.TryAdd("lean_float_maximum", a => Value.Float(Math.Max(D(a[0]), D(a[1]))));
        map.TryAdd("lean_float_minimum_number", a => Value.Float(double.MinNumber(D(a[0]), D(a[1]))));
        map.TryAdd("lean_float_maximum_number", a => Value.Float(double.MaxNumber(D(a[0]), D(a[1]))));
        map.TryAdd("lean_float_of_nat", a => Value.Float((double)a[0].AsNat));
        map.TryAdd("lean_float_of_scientific", a =>
        {
            // Float.ofScientific m s e = m * 10^(±e), correctly rounded
            System.Numerics.BigInteger m = a[0].AsNat, e = a[2].AsNat;
            string text = m.ToString(CultureInfo.InvariantCulture) + "e" + (a[1].AsBool ? "-" : "") + e.ToString(CultureInfo.InvariantCulture);
            return Value.Float(double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture));
        });
        // saturating conversions, as lean.h: NaN → 0, out of range → the nearest bound
        foreach (var (name, lo, hi) in new (string, double, double)[]
        {
            ("uint8", 0, byte.MaxValue), ("uint16", 0, ushort.MaxValue), ("uint32", 0, uint.MaxValue), ("uint64", 0, ulong.MaxValue), ("usize", 0, ulong.MaxValue),
            ("int8", sbyte.MinValue, sbyte.MaxValue), ("int16", short.MinValue, short.MaxValue), ("int32", int.MinValue, int.MaxValue), ("int64", long.MinValue, long.MaxValue), ("isize", long.MinValue, long.MaxValue),
        })
        {
            bool signed = lo < 0;
            int bits = name.EndsWith("16", StringComparison.Ordinal) ? 16 : name.EndsWith("32", StringComparison.Ordinal) ? 32 : name.EndsWith('8') ? 8 : 64;
            ulong mask = bits == 64 ? ulong.MaxValue : (1UL << bits) - 1;
            Value Conv(double d)
            {
                if (double.IsNaN(d))
                {
                    return Value.Box(0);
                }
                if (d <= lo)
                {
                    return Value.Box(signed ? (ulong)(long)lo & mask : 0);
                }
                if (d >= hi)
                {
                    return Value.Box(signed ? (ulong)(long)hi & mask : mask);
                }
                return Value.Box(signed ? (ulong)(long)d & mask : (ulong)d & mask);
            }
            map.TryAdd($"lean_float_to_{name}", a => Conv(D(a[0])));
            map.TryAdd($"lean_float32_to_{name}", a => Conv(F(a[0])));
        }
        map.TryAdd("lean_float32_add", a => F32(F(a[0]) + F(a[1])));
        map.TryAdd("lean_float32_sub", a => F32(F(a[0]) - F(a[1])));
        map.TryAdd("lean_float32_mul", a => F32(F(a[0]) * F(a[1])));
        map.TryAdd("lean_float32_div", a => F32(F(a[0]) / F(a[1])));
        map.TryAdd("lean_float32_negate", a => F32(-F(a[0])));
        map.TryAdd("lean_float32_beq", a => Value.Bool(F(a[0]) == F(a[1])));
        map.TryAdd("lean_float32_decLt", a => Value.Bool(F(a[0]) < F(a[1])));
        map.TryAdd("lean_float32_decLe", a => Value.Bool(F(a[0]) <= F(a[1])));
        map.TryAdd("lean_float32_to_float", a => Value.Float(F(a[0])));
        map.TryAdd("lean_float32_to_string", a => Value.Of(StringObject.From(Format(F(a[0])))));
    }
}
