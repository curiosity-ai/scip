using System.Numerics;
using System.Text;

namespace ScipSharp.Lean.Runtime;

/// <summary>
/// A heap object of the Lean runtime. <see cref="Rc"/> mirrors Lean's reference count exactly as the IR maintains it
/// (<c>inc</c>/<c>dec</c>): it decides whether an object may be updated in place (<c>Array.push</c>, <c>String.push</c>,
/// constructor reuse). Memory itself is reclaimed by the .NET GC, so a count reaching zero frees nothing. The invariant
/// that keeps destructive updates safe: the count may over-approximate the number of references (that only costs a
/// copy) but never under-approximate it. Persistent objects (read from files, results of closed terms) have count 0 and
/// are never exclusive.
/// </summary>
public abstract class LeanObject
{
    /// <summary>Reference count: 0 means persistent, otherwise the number of owners (single-threaded).</summary>
    public int Rc = 1;

    /// <summary>The constructor tag <c>case</c> dispatches on (<c>lean_obj_tag</c>).</summary>
    public abstract int ObjTag { get; }

    private uint _id;
    private static int s_lastId;

    /// <summary>
    /// What <c>ptrAddrUnsafe</c> answers: unique among objects asked (an id given on first request, times 8, so it is even
    /// as an aligned address is and never collides with a boxed scalar's odd one). Lean decides pointer equality
    /// (<c>ptrEq</c>, used by <c>Expr.update*</c> to keep an unchanged node) by comparing these, so a hash code, which can
    /// collide, would silently keep a stale subterm.
    /// </summary>
    public ulong Address
    {
        get
        {
            uint id = _id;
            if (id == 0)
            {
                uint fresh = (uint)Interlocked.Increment(ref s_lastId);
                id = Interlocked.CompareExchange(ref _id, fresh, 0) is var prior && prior != 0 ? prior : fresh;
            }
            return (ulong)id << 3;
        }
    }
}

/// <summary>
/// A constructor object: <see cref="Objs"/> are its boxed fields; <see cref="Scalars"/> holds the <c>USize</c> fields
/// (8 bytes each) followed by the other scalar fields, laid out as Lean's compiler does (by decreasing size).
/// </summary>
public sealed class CtorObject(int tag, Value[] objs, byte[]? scalars = null) : LeanObject
{
    public int Tag = tag;
    public readonly Value[] Objs = objs;
    public readonly byte[]? Scalars = scalars;

    public override int ObjTag => Tag;

    public override string ToString() => $"ctor{Tag}({string.Join(", ", Objs)})";
}

/// <summary>A closure (<c>pap</c>): a function, its arity, and the arguments fixed so far.</summary>
public sealed class ClosureObject(object function, int arity, Value[] fixedArgs) : LeanObject
{
    /// <summary>What to call once all <see cref="Arity"/> arguments are there (the interpreter's function handle).</summary>
    public readonly object Function = function;
    public readonly int Arity = arity;
    public readonly Value[] Fixed = fixedArgs;

    public override int ObjTag => 245; // LeanClosure

    public override string ToString() => $"closure({Function}, {Fixed.Length}/{Arity})";
}

/// <summary><c>Array α</c>: boxed elements with capacity.</summary>
public sealed class ArrayObject : LeanObject
{
    public Value[] Data;
    public int Size;

    public ArrayObject(int capacity)
    {
        Data = capacity == 0 ? [] : new Value[capacity];
    }

    public ArrayObject(Value[] data, int size)
    {
        Data = data;
        Size = size;
    }

    public override int ObjTag => 246; // LeanArray

    public ReadOnlySpan<Value> Items => new(Data, 0, Size);

    public override string ToString() => $"#[{string.Join(", ", Items.ToArray())}]";
}

/// <summary><c>ByteArray</c>.</summary>
public sealed class ByteArrayObject(byte[] data, int size) : LeanObject
{
    public byte[] Data = data;
    public int Size = size;

    public override int ObjTag => 248; // LeanScalarArray
}

/// <summary><c>FloatArray</c>: unboxed doubles (a scalar array with 8-byte elements in the C runtime).</summary>
public sealed class FloatArrayObject(double[] data, int size) : LeanObject
{
    public double[] Data = data;
    public int Size = size;

    public override int ObjTag => 248; // LeanScalarArray
}

/// <summary>
/// <c>String</c>: UTF-8 bytes (no terminator) and the number of code points. Positions (<c>String.Pos</c>) are byte
/// offsets, as in Lean, so the bytes are kept rather than a .NET string.
/// </summary>
public sealed class StringObject : LeanObject
{
    public byte[] Utf8;
    public int ByteSize;
    public int Length;

    public StringObject(byte[] utf8, int byteSize, int length)
    {
        Utf8 = utf8;
        ByteSize = byteSize;
        Length = length;
    }

    public static StringObject From(string s)
    {
        byte[] b = Encoding.UTF8.GetBytes(s);
        return new StringObject(b, b.Length, s.EnumerateRunes().Count());
    }

    public ReadOnlySpan<byte> Bytes => new(Utf8, 0, ByteSize);

    public override int ObjTag => 249; // LeanString

    public override string ToString() => Encoding.UTF8.GetString(Bytes);
}

/// <summary>A <c>Nat</c> or <c>Int</c> too large for a scalar.</summary>
public sealed class MpzObject(BigInteger value) : LeanObject
{
    public readonly BigInteger Value = value;

    public override int ObjTag => 250; // LeanMPZ

    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary><c>Thunk α</c>: a closure evaluated once.</summary>
public sealed class ThunkObject(Value closure) : LeanObject
{
    public Value Closure = closure;
    public Value? Result;

    public override int ObjTag => 251; // LeanThunk
}

/// <summary><c>IO.Ref</c> / <c>ST.Ref</c>.</summary>
public sealed class RefObject(Value value) : LeanObject
{
    public Value Value = value;

    public override int ObjTag => 253; // LeanRef
}
