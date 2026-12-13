namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// Marks a static method <c>Value M(ReadOnlySpan&lt;Value&gt; args)</c> as the implementation of a Lean runtime primitive,
/// by its C symbol (<c>lean_nat_add</c>) or, for <c>@[extern]</c> declarations whose C side is an inline expression, by
/// the Lean declaration name (<c>UInt32.decEq</c>). Arguments are those of the C function: erased (type and proof)
/// arguments are dropped, as Lean's C backend drops them. An owned argument is the
/// primitive's to consume, a borrowed one (<c>@&amp;</c>) is not, exactly as in Lean's C runtime.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class LeanExternAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

/// <summary>A primitive's implementation.</summary>
public delegate Value Extern(ReadOnlySpan<Value> args);

/// <summary>The primitives of this assembly, by name (see <see cref="LeanExternAttribute"/>).</summary>
public static class PrimitiveRegistry
{
    private static readonly Lazy<Dictionary<string, Extern>> s_all = new(Build);

    public static IReadOnlyDictionary<string, Extern> All => s_all.Value;

    private static Dictionary<string, Extern> Build()
    {
        var map = new Dictionary<string, Extern>(StringComparer.Ordinal);
        foreach (Type t in typeof(PrimitiveRegistry).Assembly.GetTypes())
        {
            foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            {
                foreach (LeanExternAttribute a in m.GetCustomAttributes(typeof(LeanExternAttribute), false).Cast<LeanExternAttribute>())
                {
                    map[a.Name] = m.CreateDelegate<Extern>();
                }
            }
        }
        FixedWidthPrims.Register(map);
        FloatPrims.Register(map);
        MathPrims.Register(map);
        return map;
    }
}
