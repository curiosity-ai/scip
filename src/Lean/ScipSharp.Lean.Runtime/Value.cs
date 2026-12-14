using System.Numerics;
using System.Runtime.CompilerServices;

namespace ScipSharp.Lean.Runtime;

/// <summary>
/// One slot of the Lean runtime: an object reference, or a scalar. A scalar is either an unboxed value of an IR scalar
/// type (<c>UInt8</c> … <c>UInt64</c>, <c>USize</c>, <c>Float</c> bits) or what Lean calls a boxed scalar
/// (<c>lean_box(n)</c>): small <c>Nat</c>s, enum-like constructors, <c>Unit</c>. Both are the 64 bits in
/// <see cref="Bits"/> with <see cref="Obj"/> null. Lean's C runtime tells them apart by the low pointer bit; the IR is
/// typed, so here the distinction is never needed, and boxing a scalar is the identity.
/// </summary>
public readonly struct Value : IEquatable<Value>
{
    public readonly LeanObject? Obj;
    public readonly ulong Bits;

    private Value(LeanObject? obj, ulong bits)
    {
        Obj = obj;
        Bits = bits;
    }

    /// <summary>The largest <c>Nat</c> stored as a scalar (<c>LEAN_MAX_SMALL_NAT</c>); larger ones are <see cref="MpzObject"/>s.</summary>
    public const ulong MaxSmallNat = ulong.MaxValue >> 1;

    public static readonly Value Unit = Box(0);

    public static Value Of(LeanObject obj) => new(obj, 0);

    /// <summary><c>lean_box(n)</c>, and any unboxed scalar.</summary>
    public static Value Box(ulong n) => new(null, n);

    public static Value Bool(bool b) => new(null, b ? 1UL : 0UL);

    public static Value Float(double d) => new(null, (ulong)BitConverter.DoubleToInt64Bits(d));

    /// <summary>A <c>Nat</c>: a scalar when it fits, otherwise a big number object.</summary>
    public static Value Nat(BigInteger n) =>
        n.Sign < 0 ? throw new ArgumentOutOfRangeException(nameof(n), "Nat cannot be negative")
        : n <= MaxSmallNat ? Box((ulong)n) : Of(new MpzObject(n));

    public bool IsScalar => Obj is null;

    public bool AsBool => Bits != 0;

    public double AsFloat => BitConverter.Int64BitsToDouble((long)Bits);

    /// <summary>The value of a <c>Nat</c> (scalar or big).</summary>
    public BigInteger AsNat => Obj switch
    {
        null => Bits,
        MpzObject m => m.Value,
        _ => throw new InvalidCastException($"expected a Nat, found {Obj.GetType().Name}"),
    };

    /// <summary>The object as <typeparamref name="T"/> (forcing a deferred one). Inlined, so the test is one exact type check where the call site names a sealed type.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T As<T>() where T : LeanObject => Obj is T t ? t : AsSlow<T>();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private T AsSlow<T>() where T : LeanObject => Obj is DeferredObject d ? d.Force().As<T>()
        : throw new InvalidCastException($"expected {typeof(T).Name}, found {(Obj is null ? $"scalar {Bits}" : Obj.GetType().Name)}");

    public bool Equals(Value other) => ReferenceEquals(Obj, other.Obj) && Bits == other.Bits;

    public override bool Equals(object? obj) => obj is Value v && Equals(v);

    public override int GetHashCode() => Obj is null ? Bits.GetHashCode() : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Obj);

    public static bool operator ==(Value a, Value b) => a.Equals(b);

    public static bool operator !=(Value a, Value b) => !a.Equals(b);

    public override string ToString() => Obj is null ? $"#{Bits}" : Obj.ToString() ?? "?";
}
