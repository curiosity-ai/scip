using System.Collections.Concurrent;
using System.IO.MemoryMappedFiles;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace ScipSharp.Lean.Runtime.Compacted;

/// <summary>
/// One memory-mapped part of a compacted Lean module (an <c>.olean</c>, <c>.olean.server</c>, <c>.olean.private</c>,
/// <c>.ir.sig</c> or <c>.ir</c> file), and what imported values point into: a <see cref="Value"/> whose object is a
/// part and whose bits are an address names the object Lean laid out there, as native Lean uses the mapped file in
/// place. Nothing is copied when a module is imported.
/// </summary>
/// <remarks>
/// Compiled code reads such values directly (<see cref="Tag"/>, <see cref="Field"/>, <see cref="Scalars"/>,
/// <see cref="ArraySize"/>, <see cref="ArrayElement"/>). Anything else that asks for the object
/// (<see cref="Value.Obj"/>) gets a runtime object built on first use and cached per address (<see cref="Materialize"/>):
/// shallow, its fields mapped values in turn, so only what is touched is ever built. Names are built shared across
/// modules (each file repeats every prefix). Imported data is persistent, as Lean treats it: never updated in place,
/// never freed, so reference counting leaves it alone (a part's count is 0).
/// </remarks>
public sealed unsafe class MappedPart : LeanObject
{
    public const int TagMaxCtor = 244;
    public const int TagArray = 246;
    public const int TagScalarArray = 248;
    public const int TagString = 249;
    public const int TagMpz = 250;
    public const int TagThunk = 251;

    internal string Path = "";
    internal MemoryMappedViewAccessor View = null!;
    internal byte* Base;
    internal long Length;
    internal ulong BaseAddr;
    internal ulong RootAddr;
    internal string LeanVersion = "";

    /// <summary>The parts this part's pointers may target: the parts it was read after (its dependencies), then itself.</summary>
    internal MappedPart[] Reachable = [];

    /// <summary>Runtime objects built for addresses of this part (only those something asked for).</summary>
    private readonly ConcurrentDictionary<ulong, LeanObject> _objects = new();

    /// <summary>Objects built from mapped files so far, all parts (diagnostics).</summary>
    public static long ObjectsBuilt;

    public MappedPart()
    {
        Rc = 0;
    }

    /// <summary>A part is never itself the object of a value: <see cref="Value.Obj"/> builds the object at the address.</summary>
    public override int ObjTag => throw new InvalidOperationException("a mapped part is not a Lean object");

    public override string ToString() => $"mapped({System.IO.Path.GetFileName(Path)})";

    internal void Release()
    {
        View.SafeMemoryMappedViewHandle.ReleasePointer();
        View.Dispose();
    }

    // ------------------------------------------------------------------ raw reads (addresses inside this part)

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal byte* At(ulong addr) => Base + (long)(addr - BaseAddr);

    internal bool Contains(ulong addr) => addr >= BaseAddr && addr - BaseAddr < (ulong)Length;

    public int Tag(ulong a) => At(a)[7];

    public int NumObjs(ulong a) => At(a)[6];

    /// <summary>Object field <paramref name="i"/> of the constructor at <paramref name="a"/>, as a value (a scalar or another mapped object).</summary>
    public Value Field(ulong a, int i) => ValueOf(*(ulong*)At(a + 8 + 8 * (ulong)i));

    /// <summary>The scalar bytes of the constructor at <paramref name="a"/>, after its object fields.</summary>
    public ReadOnlySpan<byte> Scalars(ulong a)
    {
        byte* h = At(a);
        int n = h[6];
        int size = *(ushort*)(h + 4); // m_cs_sz: the object's size in bytes
        return new ReadOnlySpan<byte>(h + 8 + 8 * n, size - 8 - 8 * n);
    }

    public long ArraySize(ulong a) => *(long*)At(a + 8);

    public Value ArrayElement(ulong a, long i) => ValueOf(*(ulong*)At(a + 24 + 8 * (ulong)i));

    /// <summary>The value a compacted pointer or boxed scalar stands for.</summary>
    public Value ValueOf(ulong v)
    {
        if ((v & 1) == 1)
        {
            return Value.Box(v >> 1);
        }
        if (Contains(v))
        {
            return Value.Mapped(this, v);
        }
        foreach (MappedPart p in Reachable)
        {
            if (p.Contains(v))
            {
                return Value.Mapped(p, v);
            }
        }
        throw new CompactedFormatException(Path, $"pointer 0x{v:x} is outside every mapped part");
    }

    private string ReadString(ulong a)
    {
        long size = *(long*)At(a + 8);
        return Encoding.UTF8.GetString(At(a + 32), (int)(size - 1));
    }

    private BigInteger Nat(ulong a)
    {
        byte* p = At(a);
        int size = *(int*)(p + 12);
        long nbytes = Math.Abs((long)size) * 8;
        ulong limbsAddr = *(ulong*)(p + 16);
        Value limbs = ValueOf(limbsAddr); // the limbs live in the region too
        var part = (MappedPart)limbs.RawObj!;
        var bytes = new byte[nbytes + 1];
        new ReadOnlySpan<byte>(part.At(limbsAddr), (int)nbytes).CopyTo(bytes);
        var r = new BigInteger(bytes);
        return size < 0 ? -r : r;
    }

    // ------------------------------------------------------------------ runtime objects on demand

    /// <summary>The runtime object for the address <paramref name="a"/> of this part: built once (shallow), then shared.</summary>
    public LeanObject Materialize(ulong a)
    {
        if (_objects.TryGetValue(a, out LeanObject? o))
        {
            return o;
        }
        o = NameShaped(a) ? InternName(a) : Build(a);
        o.Rc = 0;
        LeanObject winner = _objects.GetOrAdd(a, o);
        if (ReferenceEquals(winner, o))
        {
            Interlocked.Increment(ref ObjectsBuilt);
        }
        return winner;
    }

    /// <summary>The object at <paramref name="a"/> with its scalar contents; object fields stay mapped values.</summary>
    private LeanObject Build(ulong a)
    {
        byte* h = At(a);
        int tag = h[7];
        switch (tag)
        {
            case <= TagMaxCtor:
                {
                    int n = h[6];
                    int size = *(ushort*)(h + 4);
                    int scalarBytes = size - 8 - 8 * n;
                    if (scalarBytes < 0)
                    {
                        throw new CompactedFormatException(Path, $"constructor at 0x{a:x}: size {size} is too small for {n} fields");
                    }
                    var ctor = new CtorObject(tag, n, scalarBytes);
                    Span<Value> fields = ctor.Objs;
                    for (int i = 0; i < n; i++)
                    {
                        fields[i] = Field(a, i);
                    }
                    new ReadOnlySpan<byte>(h + 8 + 8 * n, scalarBytes).CopyTo(ctor.Scalars);
                    return ctor;
                }
            case TagArray:
                {
                    long count = ArraySize(a);
                    var data = new Value[Math.Max(count, 1)];
                    for (long i = 0; i < count; i++)
                    {
                        data[i] = ArrayElement(a, i);
                    }
                    return new ArrayObject(data, (int)count);
                }
            case TagScalarArray:
                {
                    int elem = h[6];
                    long count = *(long*)At(a + 8);
                    var bytes = new ReadOnlySpan<byte>(At(a + 24), (int)(count * elem));
                    if (elem == 8)
                    {
                        var d = new double[count];
                        bytes.CopyTo(MemoryMarshal.AsBytes(d.AsSpan()));
                        return new FloatArrayObject(d, (int)count);
                    }
                    return new ByteArrayObject(bytes.ToArray(), (int)count);
                }
            case TagString:
                {
                    long size = *(long*)At(a + 8);
                    long length = *(long*)At(a + 24);
                    byte[] utf8 = new ReadOnlySpan<byte>(At(a + 32), (int)(size - 1)).ToArray();
                    return new StringObject(utf8, utf8.Length, (int)length);
                }
            case TagMpz:
                return new MpzObject(Nat(a));
            case TagThunk:
                return new ThunkObject(Value.Box(0)) { Result = ValueOf(*(ulong*)At(a + 8)) }; // m_value (the closure is gone once compacted)
            default:
                throw new CompactedFormatException(Path, $"object at 0x{a:x} has tag {tag}, which compacted regions do not hold");
        }
    }

    // ------------------------------------------------------------------ names shared across modules

    /// <summary>
    /// Every name built so far, process-wide, by the hash Lean stored with it (distinct for all of core's and Mathlib's
    /// names), confirmed against the bytes in the file; <see cref="s_collisions"/> holds the rare names whose hash another
    /// took first. Each <c>.olean</c> repeats every prefix it mentions, so without this importing Mathlib would build
    /// millions of equal names. Objects read from files are persistent, so equal ones can be one object (Lean compares
    /// names structurally after a pointer test, which sharing only makes succeed sooner).
    /// </summary>
    private static readonly ConcurrentDictionary<ulong, CtorObject> s_namesByHash = new(Environment.ProcessorCount, 1 << 18);

    private static readonly Dictionary<NameKey, CtorObject> s_collisions = new(new NameKeyComparer());

    private readonly record struct NameKey(LeanObject? Prefix, string? Str, ulong Num, ulong Hash);

    private sealed class NameKeyComparer : IEqualityComparer<NameKey>
    {
        public bool Equals(NameKey x, NameKey y) =>
            x.Hash == y.Hash && ReferenceEquals(x.Prefix, y.Prefix) && x.Num == y.Num && string.Equals(x.Str, y.Str, StringComparison.Ordinal);

        public int GetHashCode(NameKey k) => (int)(k.Hash ^ (k.Hash >> 32));
    }

    /// <summary>
    /// A <c>Name.str</c>/<c>Name.num</c>-shaped constructor: tag 1 (a string component) or 2 (a small number), two object
    /// fields (the prefix: anonymous or another such constructor; the component) and the 8-byte hash. Anything with exactly
    /// this content equals the name with it whatever its type, so sharing never conflates different values.
    /// </summary>
    private bool NameShaped(ulong a)
    {
        byte* h = At(a);
        int tag = h[7];
        if ((tag != 1 && tag != 2) || h[6] != 2 || *(ushort*)(h + 4) != 32)
        {
            return false;
        }
        ulong p = *(ulong*)(h + 8), c = *(ulong*)(h + 16);
        if ((p & 1) == 1 && p >> 1 != 0)
        {
            return false;
        }
        if (tag == 2)
        {
            return (c & 1) == 1;
        }
        return (c & 1) == 0 && ValueOf(c).RawObj is MappedPart cp && cp.Tag(c) == TagString;
    }

    /// <summary>The shared object for the name at <paramref name="a"/>, its prefix built (shared) first.</summary>
    private CtorObject InternName(ulong a)
    {
        Value prefixValue = Field(a, 0);
        LeanObject? prefix = null;
        if (prefixValue.RawObj is MappedPart pp)
        {
            prefix = pp.NameShaped(prefixValue.Bits) ? pp.Materialize(prefixValue.Bits) : null;
            if (prefix is null)
            {
                return (CtorObject)Build(a); // a prefix that is not a name: no sharing
            }
        }
        int tag = Tag(a);
        ulong c = *(ulong*)(At(a) + 16);
        ulong hash = *(ulong*)(At(a) + 24);
        if (s_namesByHash.TryGetValue(hash, out CtorObject? obj))
        {
            return SameName(obj, tag, prefix, c) ? obj : Collided(a, tag, prefix, c, hash);
        }
        CtorObject made = NewName(a, tag, prefix, c);
        obj = s_namesByHash.GetOrAdd(hash, made);
        return ReferenceEquals(obj, made) || SameName(obj, tag, prefix, c) ? obj : Collided(a, tag, prefix, c, hash);
    }

    private CtorObject Collided(ulong a, int tag, LeanObject? prefix, ulong c, ulong hash)
    {
        var key = new NameKey(prefix, tag == 1 ? StringAt(c) : null, tag == 1 ? 0 : c >> 1, hash);
        lock (s_collisions)
        {
            if (!s_collisions.TryGetValue(key, out CtorObject? obj))
            {
                obj = NewName(a, tag, prefix, c);
                s_collisions.Add(key, obj);
            }
            return obj;
        }
    }

    private string StringAt(ulong c) => ((MappedPart)ValueOf(c).RawObj!).ReadString(c);

    /// <summary>Whether <paramref name="name"/> has this tag, prefix and component (the component compared as bytes in the file).</summary>
    private bool SameName(CtorObject name, int tag, LeanObject? prefix, ulong c)
    {
        if (name.Tag != tag || !ReferenceEquals(name.Objs[0].RawObj, prefix))
        {
            return false;
        }
        if (tag == 2)
        {
            return name.Objs[1].RawObj is null && name.Objs[1].Bits == c >> 1;
        }
        var cp = (MappedPart)ValueOf(c).RawObj!;
        long size = *(long*)cp.At(c + 8);
        return name.Objs[1].RawObj is StringObject so && so.ByteSize == size - 1
            && so.Utf8.AsSpan(0, so.ByteSize).SequenceEqual(new ReadOnlySpan<byte>(cp.At(c + 32), (int)(size - 1)));
    }

    private CtorObject NewName(ulong a, int tag, LeanObject? prefix, ulong c)
    {
        Value component = Value.Box(c >> 1);
        if (tag == 1)
        {
            var cp = (MappedPart)ValueOf(c).RawObj!;
            LeanObject s = cp.Build(c);
            s.Rc = 0;
            component = Value.Of(s);
        }
        return new CtorObject(tag, [prefix is null ? Value.Box(0) : Value.Of(prefix), component], new ReadOnlySpan<byte>(At(a) + 24, 8)) { Rc = 0 };
    }
}
