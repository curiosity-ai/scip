using System.Buffers.Binary;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Compacted;

namespace ScipSharp.Lean.Interpreter.Compiler;

/// <summary>
/// The operations compiled IR calls: each does exactly what <see cref="IrInterpreter"/> does for the same node, so a
/// compiled function and an interpreted one behave the same. Small and static, so the JIT inlines most of them.
/// </summary>
public static class CompiledOps
{
    public static Value Box0() => Value.Box(0);

    public static Value Ctor(int tag, Value[] objs, int scalarBytes) => Value.Of(CtorObject.Adopt(tag, objs, scalarBytes));

    public static Value Ctor0(int tag, int scalarBytes) => Value.Of(new CtorObject(tag, 0, scalarBytes));

    public static Value Ctor1(int tag, Value a0, int scalarBytes)
    {
        var c = new CtorObject(tag, 1, scalarBytes);
        c.Objs[0] = a0;
        return Value.Of(c);
    }

    public static Value Ctor2(int tag, Value a0, Value a1, int scalarBytes)
    {
        var c = new CtorObject(tag, 2, scalarBytes);
        Span<Value> o = c.Objs;
        o[0] = a0;
        o[1] = a1;
        return Value.Of(c);
    }

    public static Value Ctor3(int tag, Value a0, Value a1, Value a2, int scalarBytes)
    {
        var c = new CtorObject(tag, 3, scalarBytes);
        Span<Value> o = c.Objs;
        o[0] = a0;
        o[1] = a1;
        o[2] = a2;
        return Value.Of(c);
    }

    // values into mapped modules are read in place (MappedPart): no object is built for them
    public static Value Proj(Value x, int i) => x.RawObj is MappedPart p ? p.Field(x.Bits, i) : x.As<CtorObject>().Get(i);

    public static Value UProj(Value x, int i)
    {
        if (x.RawObj is MappedPart p)
        {
            return Value.Box(BinaryPrimitives.ReadUInt64LittleEndian(p.Scalars(x.Bits)[(8 * (i - p.NumObjs(x.Bits)))..]));
        }
        var o = x.As<CtorObject>();
        return Value.Box(BinaryPrimitives.ReadUInt64LittleEndian(o.Scalars.Slice(8 * (i - o.Objs.Length))));
    }

    public static Value SProj(Value x, int n, int offset, int ty)
    {
        var o = x.As<CtorObject>();
        ReadOnlySpan<byte> s = o.Scalars.Slice(8 * (n - o.Objs.Length) + offset);
        return Value.Box((IrType)ty switch
        {
            IrType.UInt8 => s[0],
            IrType.UInt16 => BinaryPrimitives.ReadUInt16LittleEndian(s),
            IrType.UInt32 or IrType.Float32 => BinaryPrimitives.ReadUInt32LittleEndian(s),
            _ => BinaryPrimitives.ReadUInt64LittleEndian(s),
        });
    }

    public static Value IsShared(Value x) => Value.Bool(Rc.IsShared(x));

    /// <summary>
    /// <c>unbox</c> to a type Lean boxes as an object (<c>UInt64</c>, <c>USize</c>, <c>Float</c>, <c>Float32</c>:
    /// <c>lean_box_uint64</c> and friends allocate a constructor with no fields and the value in its scalar area). Boxing
    /// here keeps such values inline, so only an object read from an <c>.olean</c> (or built by Lean's layout elsewhere)
    /// needs its payload read; reading the <c>Value</c>'s bits instead gave 0 (Aesop's rule probabilities all became 0%).
    /// </summary>
    public static Value UnboxObjectScalar(Value x, int ty)
    {
        object? raw = x.RawObj;
        if (raw is null)
        {
            return x;
        }
        ReadOnlySpan<byte> s = raw is MappedPart p ? p.Scalars(x.Bits) : x.As<CtorObject>().Scalars;
        return Value.Box((IrType)ty is IrType.Float32 ? BinaryPrimitives.ReadUInt32LittleEndian(s) : BinaryPrimitives.ReadUInt64LittleEndian(s));
    }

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
            fields.CopyTo(reused.Objs);
            if (updtHeader)
            {
                reused.Tag = cidx;
            }
            return o;
        }
        return Value.Of(new CtorObject(cidx, fields, scalarBytes));
    }

    public static void Set(Value x, int i, Value y) => x.As<CtorObject>().Objs[i] = y;

    public static void SetTag(Value x, int cidx) => x.As<CtorObject>().Tag = cidx;

    public static void USet(Value x, int i, Value y)
    {
        var o = x.As<CtorObject>();
        BinaryPrimitives.WriteUInt64LittleEndian(o.Scalars.Slice(8 * (i - o.Objs.Length)), y.Bits);
    }

    // scalar fields by width, chosen when compiling (no switch on the type at run time)
    private static ReadOnlySpan<byte> ScalarRead(Value x, int n, int offset)
    {
        if (x.RawObj is MappedPart p)
        {
            return p.Scalars(x.Bits)[(8 * (n - p.NumObjs(x.Bits)) + offset)..];
        }
        var o = x.As<CtorObject>();
        return o.Scalars.Slice(8 * (n - o.NumObjs) + offset);
    }

    private static Span<byte> ScalarAt(Value x, int n, int offset)
    {
        var o = x.As<CtorObject>();
        return o.Scalars.Slice(8 * (n - o.NumObjs) + offset);
    }

    public static Value SProj8(Value x, int n, int offset) => Value.Box(ScalarRead(x, n, offset)[0]);

    public static Value SProj16(Value x, int n, int offset) => Value.Box(BinaryPrimitives.ReadUInt16LittleEndian(ScalarRead(x, n, offset)));

    public static Value SProj32(Value x, int n, int offset) => Value.Box(BinaryPrimitives.ReadUInt32LittleEndian(ScalarRead(x, n, offset)));

    public static Value SProj64(Value x, int n, int offset) => Value.Box(BinaryPrimitives.ReadUInt64LittleEndian(ScalarRead(x, n, offset)));

    public static void SSet8(Value x, int i, int offset, Value y) => ScalarAt(x, i, offset)[0] = (byte)y.Bits;

    public static void SSet16(Value x, int i, int offset, Value y) => BinaryPrimitives.WriteUInt16LittleEndian(ScalarAt(x, i, offset), (ushort)y.Bits);

    public static void SSet32(Value x, int i, int offset, Value y) => BinaryPrimitives.WriteUInt32LittleEndian(ScalarAt(x, i, offset), (uint)y.Bits);

    public static void SSet64(Value x, int i, int offset, Value y) => BinaryPrimitives.WriteUInt64LittleEndian(ScalarAt(x, i, offset), y.Bits);

    public static void SSet(Value x, int i, int offset, int ty, Value y)
    {
        var o = x.As<CtorObject>();
        Span<byte> s = o.Scalars.Slice(8 * (i - o.Objs.Length) + offset);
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
        scalarType || s.RawObj is null ? (int)s.Bits
        : s.RawObj is CtorObject c ? c.Tag // a type test, not a virtual call, for the common case
        : s.RawObj is MappedPart p ? p.Tag(s.Bits)
        : s.Obj!.ObjTag;

    public static Exception NoAlternative(string fn, int tag, string type) =>
        new InvalidOperationException($"{fn}: no case alternative for tag {tag} of {type}");

    public static Exception Unreachable(string fn) => new InvalidOperationException($"{fn}: reached unreachable code");
}
