using ScipSharp.Lean.Interpreter.Compiler;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// Lean boxes <c>Float</c>, <c>Float32</c>, <c>UInt64</c> and <c>USize</c> as objects (a constructor with no fields and the
/// value in its scalar area), and an <c>.olean</c> stores them that way. The runtime keeps boxed scalars inline, so
/// <c>unbox</c> must read such an object's payload: reading the <c>Value</c>'s own bits gave 0, which turned every Aesop
/// rule probability imported from Mathlib into 0% and changed Aesop's search (GRH's <c>Lib.General.Groups.ArtinDefs</c>).
/// </summary>
public class BoxedScalarTests
{
    [Test]
    public async Task UnboxReadsTheObjectsPayload()
    {
        var boxedFloat = Value.Of(new CtorObject(0, [], BitConverter.GetBytes(0.75)));
        Value f = CompiledOps.UnboxObjectScalar(boxedFloat, (int)IrType.Float);
        await Assert.That(BitConverter.UInt64BitsToDouble(f.Bits)).IsEqualTo(0.75);

        var boxedU64 = Value.Of(new CtorObject(0, [], BitConverter.GetBytes(ulong.MaxValue - 7)));
        await Assert.That(CompiledOps.UnboxObjectScalar(boxedU64, (int)IrType.UInt64).Bits).IsEqualTo(ulong.MaxValue - 7);

        var boxedF32 = Value.Of(new CtorObject(0, [], BitConverter.GetBytes(1.5f)));
        await Assert.That(BitConverter.Int32BitsToSingle((int)CompiledOps.UnboxObjectScalar(boxedF32, (int)IrType.Float32).Bits)).IsEqualTo(1.5f);
    }

    [Test]
    public async Task AnInlineScalarIsLeftAlone()
    {
        Value inline = Value.Box(BitConverter.DoubleToUInt64Bits(0.9));
        await Assert.That(CompiledOps.UnboxObjectScalar(inline, (int)IrType.Float).Bits).IsEqualTo(inline.Bits);
    }
}
