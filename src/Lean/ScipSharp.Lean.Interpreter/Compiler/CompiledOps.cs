using System.Buffers.Binary;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;

namespace ScipSharp.Lean.Interpreter.Compiler;

/// <summary>
/// The operations compiled IR calls: each does exactly what <see cref="IrInterpreter"/> does for the same node, so a
/// compiled function and an interpreted one behave the same. Small and static, so the JIT inlines most of them.
/// </summary>
public static class CompiledOps
{
    public static Value Box0() => Value.Box(0);

    public static Value Ctor(int tag, Value[] objs, int scalarBytes) =>
        Value.Of(new CtorObject(tag, objs, scalarBytes == 0 ? null : new byte[scalarBytes]));

    public static Value Proj(Value x, int i) => x.As<CtorObject>().Get(i);

    public static Value UProj(Value x, int i)
    {
        var o = x.As<CtorObject>();
        return Value.Box(BinaryPrimitives.ReadUInt64LittleEndian(o.Scalars.AsSpan(8 * (i - o.Objs.Length))));
    }

    public static Value SProj(Value x, int n, int offset, int ty)
    {
        var o = x.As<CtorObject>();
        ReadOnlySpan<byte> s = o.Scalars.AsSpan(8 * (n - o.Objs.Length) + offset);
        return Value.Box((IrType)ty switch
        {
            IrType.UInt8 => s[0],
            IrType.UInt16 => BinaryPrimitives.ReadUInt16LittleEndian(s),
            IrType.UInt32 or IrType.Float32 => BinaryPrimitives.ReadUInt32LittleEndian(s),
            _ => BinaryPrimitives.ReadUInt64LittleEndian(s),
        });
    }

    public static Value IsShared(Value x) => Value.Bool(Rc.IsShared(x));

    public static Value Str(StrLit s) => Value.Of(new StringObject((byte[])s.Utf8.Clone(), s.Utf8.Length, s.Value.EnumerateRunes().Count()));

    public static Value Reset(Value o)
    {
        if (Rc.IsExclusive(o))
        {
            foreach (Value f in o.As<CtorObject>().Objs)
            {
                Rc.Dec(f);
            }
            return o;
        }
        Rc.Dec(o);
        return Value.Box(0);
    }

    public static Value Reuse(Value o, Value[] fields, int cidx, bool updtHeader, int scalarBytes)
    {
        if (o.Obj is CtorObject reused && reused.Objs.Length == fields.Length)
        {
            fields.CopyTo(reused.Objs, 0);
            if (updtHeader)
            {
                reused.Tag = cidx;
            }
            return o;
        }
        return Value.Of(new CtorObject(cidx, fields, scalarBytes == 0 ? null : new byte[scalarBytes]));
    }

    public static void Set(Value x, int i, Value y) => x.As<CtorObject>().Objs[i] = y;

    public static void SetTag(Value x, int cidx) => x.As<CtorObject>().Tag = cidx;

    public static void USet(Value x, int i, Value y)
    {
        var o = x.As<CtorObject>();
        BinaryPrimitives.WriteUInt64LittleEndian(o.Scalars.AsSpan(8 * (i - o.Objs.Length)), y.Bits);
    }

    public static void SSet(Value x, int i, int offset, int ty, Value y)
    {
        var o = x.As<CtorObject>();
        Span<byte> s = o.Scalars.AsSpan(8 * (i - o.Objs.Length) + offset);
        switch ((IrType)ty)
        {
            case IrType.UInt8:
                s[0] = (byte)y.Bits;
                break;
            case IrType.UInt16:
                BinaryPrimitives.WriteUInt16LittleEndian(s, (ushort)y.Bits);
                break;
            case IrType.UInt32 or IrType.Float32:
                BinaryPrimitives.WriteUInt32LittleEndian(s, (uint)y.Bits);
                break;
            default:
                BinaryPrimitives.WriteUInt64LittleEndian(s, y.Bits);
                break;
        }
    }

    /// <summary>The tag a <c>case</c> dispatches on: a scalar's value, else the object's constructor tag.</summary>
    public static int Tag(Value s, bool scalarType) =>
        scalarType || s.Obj is null ? (int)s.Bits : s.Obj is CtorObject c ? c.Tag : s.Obj.ObjTag; // a type test, not a virtual call, for the common case

    public static Exception NoAlternative(string fn, int tag, string type) =>
        new InvalidOperationException($"{fn}: no case alternative for tag {tag} of {type}");

    public static Exception Unreachable(string fn) => new InvalidOperationException($"{fn}: reached unreachable code");
}
