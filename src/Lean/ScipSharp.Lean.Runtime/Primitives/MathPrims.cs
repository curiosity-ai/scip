using System.Numerics;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The libm functions <c>Float</c> and <c>Float32</c> bind to directly (<c>@[extern "sin"]</c>, <c>"sinf"</c>, …), the
/// remaining <c>Float32</c> operations, and <c>frExp</c>.
/// </summary>
internal static class MathPrims
{
    private static double D(Value v) => v.AsFloat;

    private static float F(Value v) => BitConverter.UInt32BitsToSingle((uint)v.Bits);

    private static Value F32(float f) => Value.Box(BitConverter.SingleToUInt32Bits(f));

    internal static void Register(Dictionary<string, Extern> map)
    {
        foreach (var (name, f, g) in new (string, Func<double, double>, Func<float, float>)[]
        {
            ("sin", Math.Sin, MathF.Sin), ("cos", Math.Cos, MathF.Cos), ("tan", Math.Tan, MathF.Tan),
            ("asin", Math.Asin, MathF.Asin), ("acos", Math.Acos, MathF.Acos), ("atan", Math.Atan, MathF.Atan),
            ("sinh", Math.Sinh, MathF.Sinh), ("cosh", Math.Cosh, MathF.Cosh), ("tanh", Math.Tanh, MathF.Tanh),
            ("asinh", Math.Asinh, MathF.Asinh), ("acosh", Math.Acosh, MathF.Acosh), ("atanh", Math.Atanh, MathF.Atanh),
            ("exp", Math.Exp, MathF.Exp), ("exp2", d => Math.Pow(2, d), x => MathF.Pow(2, x)),
            ("log", Math.Log, MathF.Log), ("log2", Math.Log2, MathF.Log2), ("log10", Math.Log10, MathF.Log10),
            ("sqrt", Math.Sqrt, MathF.Sqrt), ("cbrt", Math.Cbrt, MathF.Cbrt),
            ("ceil", Math.Ceiling, MathF.Ceiling), ("floor", Math.Floor, MathF.Floor),
            ("round", d => Math.Round(d, MidpointRounding.AwayFromZero), x => MathF.Round(x, MidpointRounding.AwayFromZero)), // C round: half away from zero
            ("fabs", Math.Abs, MathF.Abs),
        })
        {
            map.TryAdd(name, a => Value.Float(f(D(a[0]))));
            map.TryAdd(name + "f", a => F32(g(F(a[0]))));
        }
        map.TryAdd("pow", a => Value.Float(Math.Pow(D(a[0]), D(a[1]))));
        map.TryAdd("powf", a => F32(MathF.Pow(F(a[0]), F(a[1]))));
        map.TryAdd("atan2", a => Value.Float(Math.Atan2(D(a[0]), D(a[1]))));
        map.TryAdd("atan2f", a => F32(MathF.Atan2(F(a[0]), F(a[1]))));
        map.TryAdd("fma", a => Value.Float(Math.FusedMultiplyAdd(D(a[0]), D(a[1]), D(a[2]))));
        map.TryAdd("fmaf", a => F32(MathF.FusedMultiplyAdd(F(a[0]), F(a[1]), F(a[2]))));

        map.TryAdd("lean_float32_isnan", a => Value.Bool(float.IsNaN(F(a[0]))));
        map.TryAdd("lean_float32_isinf", a => Value.Bool(float.IsInfinity(F(a[0]))));
        map.TryAdd("lean_float32_isfinite", a => Value.Bool(float.IsFinite(F(a[0]))));
        map.TryAdd("lean_float32_minimum", a => F32(MathF.Min(F(a[0]), F(a[1]))));
        map.TryAdd("lean_float32_maximum", a => F32(MathF.Max(F(a[0]), F(a[1]))));
        map.TryAdd("lean_float32_minimum_number", a => F32(float.MinNumber(F(a[0]), F(a[1]))));
        map.TryAdd("lean_float32_maximum_number", a => F32(float.MaxNumber(F(a[0]), F(a[1]))));
        map.TryAdd("lean_float32_to_bits", a => Value.Box(a[0].Bits & uint.MaxValue));
        map.TryAdd("lean_float32_of_bits", a => Value.Box(a[0].Bits & uint.MaxValue));
        map.TryAdd("lean_float32_scaleb", a => F32(MathF.ScaleB(F(a[0]), (int)BigInteger.Clamp(IntPrims.Get(a[1]), int.MinValue, int.MaxValue))));
        map.TryAdd("lean_float_frexp", a => FrExp(D(a[0]), Value.Float));
        map.TryAdd("lean_float32_frexp", a => FrExp(F(a[0]), x => F32((float)x)));
    }

    /// <summary>
    /// C <c>frexp</c>: <c>(m, e)</c> with <c>x = m·2^e</c> and <c>0.5 ≤ |m| &lt; 1</c>; zero, infinities and NaN come back
    /// unchanged with exponent 0. The pair is a <c>Float × Int</c>.
    /// </summary>
    private static Value FrExp(double x, Func<double, Value> box)
    {
        if (x == 0 || !double.IsFinite(x))
        {
            return Value.Of(new CtorObject(0, [box(x), IntPrims.Make(0)]));
        }
        int e = Math.ILogB(x) + 1;
        return Value.Of(new CtorObject(0, [box(Math.ScaleB(x, -e)), IntPrims.Make(e)]));
    }
}
