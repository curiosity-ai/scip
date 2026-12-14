using System.IO.MemoryMappedFiles;
using System.Numerics;
using System.Text;

namespace ScipSharp.Lean.Runtime.Compacted;

/// <summary>The file is not a compacted region this reader understands.</summary>
public sealed class CompactedFormatException(string path, string message) : Exception($"{path}: {message}");

/// <summary>
/// The parts of one compacted Lean module (<c>X.olean</c> + <c>.server</c> + <c>.private</c>, or <c>X.ir.sig</c> +
/// <c>X.ir</c>), memory-mapped. Lean writes each part as a graph of runtime objects laid out for a fixed base address;
/// later parts may point into earlier ones, so all are mapped and pointers resolve across them. The accessors read the
/// C object layout (8-byte header: rc, cs_sz, number of object fields, tag; then fields), the same layout Tenet's
/// <c>.olean</c> reader decodes. The header follows format versions 2 to 4 (Lean 4.13 and later).
/// </summary>
public sealed unsafe class CompactedRegion : IDisposable, IObjectGraph
{
    public const int TagMaxCtor = 244;
    public const int TagClosure = 245;
    public const int TagArray = 246;
    public const int TagScalarArray = 248;
    public const int TagString = 249;
    public const int TagMpz = 250;

    private const int HeaderSize = 5 + 1 + 1 + 33 + 40 + 8;

    private sealed class Part : IDisposable
    {
        public required string Path;
        public required MemoryMappedViewAccessor View;
        public required byte* Base;
        public required long Length;
        public required ulong BaseAddr;
        public required ulong RootAddr;
        public required string LeanVersion;
        public required bool Gmp;

        /// <summary>Objects materialized from this part, by address (shared by every region that has this part as a dependency).</summary>
        public readonly Dictionary<ulong, LeanObject> Objects = new();

        public void Dispose()
        {
            View.SafeMemoryMappedViewHandle.ReleasePointer();
            View.Dispose();
        }
    }

    private readonly List<Part> _parts = [];
    private readonly int _owned; // parts from index _owned on are this region's own; earlier ones belong to dependencies

    /// <summary>Map <paramref name="paths"/> in order (earlier parts first, as Lean saves them). Missing optional parts are skipped by the caller.</summary>
    /// <summary>
    /// One file read as a region whose pointers may also point into <paramref name="dependencies"/> (as
    /// <c>lean_compacted_region_read</c> does with its <c>depRegions</c>: a module's <c>.olean.server</c> part points into
    /// its <c>.olean</c>). The dependencies' parts are shared, not owned, so objects already materialized from them are reused.
    /// </summary>
    public CompactedRegion(string path, IEnumerable<CompactedRegion> dependencies)
    {
        foreach (CompactedRegion d in dependencies)
        {
            foreach (Part p in d._parts)
            {
                if (!_parts.Contains(p))
                {
                    _parts.Add(p);
                }
            }
        }
        _owned = _parts.Count;
        _parts.Add(Open(path));
    }

    public CompactedRegion(IEnumerable<string> paths)
    {
        foreach (string p in paths)
        {
            _parts.Add(Open(p));
        }
        if (_parts.Count == 0)
        {
            throw new ArgumentException("no parts", nameof(paths));
        }
    }

    /// <summary>The root object of the last part (for <c>.ir</c>, its <c>ModuleData</c>).</summary>
    public ulong Root => _parts[^1].RootAddr;

    public string LeanVersion => _parts[0].LeanVersion;

    public string Path => _parts[^1].Path;

    /// <summary>The file length of the region's own (last) part.</summary>
    public long Length => _parts[^1].Length;

    /// <summary>The address the region's own part is laid out for (<c>olean_header.base_addr</c>).</summary>
    public ulong BaseAddress => _parts[^1].BaseAddr;

    private static Part Open(string path)
    {
        var info = new FileInfo(path);
        if (!info.Exists || info.Length < HeaderSize + 8)
        {
            throw new CompactedFormatException(path, "missing or too small");
        }
        MemoryMappedViewAccessor view;
        using (MemoryMappedFile file = MemoryMappedFile.CreateFromFile(path, FileMode.Open, null, 0, MemoryMappedFileAccess.Read))
        {
            view = file.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
        }
        byte* p = null;
        view.SafeMemoryMappedViewHandle.AcquirePointer(ref p);
        if (!(p[0] == 'o' && p[1] == 'l' && p[2] == 'e' && p[3] == 'a' && p[4] == 'n'))
        {
            view.SafeMemoryMappedViewHandle.ReleasePointer();
            view.Dispose();
            throw new CompactedFormatException(path, "missing 'olean' marker");
        }
        int version = p[5];
        long dataStart = version switch
        {
            2 => HeaderSize,
            3 or 4 => HeaderSize + 8,
            _ => throw new CompactedFormatException(path, $"unsupported format version {version} (2 to 4 are read)"),
        };
        int vEnd = 7;
        while (vEnd < 40 && p[vEnd] != 0)
        {
            vEnd++;
        }
        return new Part
        {
            Path = path,
            View = view,
            Base = p,
            Length = info.Length,
            BaseAddr = *(ulong*)(p + 80),
            RootAddr = *(ulong*)(p + dataStart),
            LeanVersion = Encoding.ASCII.GetString(p + 7, vEnd - 7),
            Gmp = (p[6] & 1) != 0,
        };
    }

    // ------------------------------------------------------------------ raw access

    public static bool IsScalar(ulong v) => (v & 1) == 1;

    public static ulong Unbox(ulong v) => v >> 1;

    private byte* At(ulong addr, long len = 8)
    {
        foreach (Part part in _parts)
        {
            if (addr >= part.BaseAddr && addr - part.BaseAddr + (ulong)len <= (ulong)part.Length)
            {
                return part.Base + (long)(addr - part.BaseAddr);
            }
        }
        throw new CompactedFormatException(Path, $"pointer 0x{addr:x} is outside every mapped part");
    }

    public int Tag(ulong obj) => At(obj)[7];

    public int NumObjs(ulong obj) => At(obj)[6];

    /// <summary>Object field <paramref name="i"/> (a pointer or a boxed scalar).</summary>
    public ulong Field(ulong obj, int i) => *(ulong*)At(obj + 8 + 8 * (ulong)i);

    /// <summary>A scalar byte <paramref name="offset"/> bytes after the object fields.</summary>
    public byte ScalarU8(ulong obj, int offset) => *At(obj + 8 + 8 * (ulong)NumObjs(obj) + (ulong)offset, 1);

    public ulong ScalarU64(ulong obj, int offset) => *(ulong*)At(obj + 8 + 8 * (ulong)NumObjs(obj) + (ulong)offset);

    public long ArraySize(ulong arr)
    {
        if (Tag(arr) != TagArray)
        {
            throw new CompactedFormatException(Path, $"expected an Array at 0x{arr:x}, found tag {Tag(arr)}");
        }
        return (long)*(ulong*)At(arr + 8);
    }

    public ulong ArrayElement(ulong arr, long i) => *(ulong*)At(arr + 24 + 8 * (ulong)i);

    public string ReadString(ulong v)
    {
        if (IsScalar(v) || Tag(v) != TagString)
        {
            throw new CompactedFormatException(Path, $"expected a String at 0x{v:x}");
        }
        long size = (long)*(ulong*)At(v + 8);
        return Encoding.UTF8.GetString(At(v + 32, size), (int)(size - 1));
    }

    public byte[] StringBytes(ulong v)
    {
        long size = (long)*(ulong*)At(v + 8);
        return new ReadOnlySpan<byte>(At(v + 32, size), (int)(size - 1)).ToArray();
    }

    /// <summary>A <c>Nat</c>: a boxed scalar, or an mpz object (GMP layout: alloc, size, limb pointer).</summary>
    public BigInteger Nat(ulong v)
    {
        if (IsScalar(v))
        {
            return Unbox(v);
        }
        if (Tag(v) != TagMpz)
        {
            throw new CompactedFormatException(Path, $"expected a Nat at 0x{v:x}, found tag {Tag(v)}");
        }
        byte* p = At(v, 24);
        int size = *(int*)(p + 12);
        long nbytes = Math.Abs((long)size) * 8;
        byte* limbs = At(*(ulong*)(p + 16), nbytes);
        var bytes = new byte[nbytes + 1];
        new ReadOnlySpan<byte>(limbs, (int)nbytes).CopyTo(bytes);
        var r = new BigInteger(bytes);
        return size < 0 ? -r : r;
    }

    // ------------------------------------------------------------------ materialization

    private const int TagThunk = 251;

    /// <summary>
    /// The runtime value of the compacted value <paramref name="v"/>: a boxed scalar, or the object at that address with
    /// everything reachable from it, as persistent objects (count 0: never updated in place). Objects are created once per
    /// address and shared, as in the mapped file. Iterative: lists in <c>.olean</c> files are long enough to overflow
    /// any recursive walk.
    /// </summary>
    public Value Materialize(ulong v)
    {
        if (IsScalar(v))
        {
            return Value.Box(Unbox(v));
        }
        if (Cached(v) is { } done)
        {
            return Value.Of(done);
        }
        var todo = new Stack<ulong>();
        var shells = new List<(ulong Addr, LeanObject Obj)>();
        todo.Push(v);
        while (todo.Count > 0)
        {
            ulong a = todo.Pop();
            if (IsScalar(a) || Cached(a) is not null)
            {
                continue;
            }
            LeanObject o = Shell(a, todo);
            o.Rc = 0;
            PartOf(a).Objects[a] = o;
            shells.Add((a, o));
        }
        foreach (var (a, o) in shells)
        {
            switch (o)
            {
                case CtorObject c:
                    for (int i = 0; i < c.Objs.Length; i++)
                    {
                        c.Objs[i] = ResolveField(a, i);
                    }
                    break;
                case ArrayObject arr:
                    bool lazyArray = _deferArrays is { } dArr && dArr.Contains(a);
                    for (int i = 0; i < arr.Size; i++)
                    {
                        ulong e = ArrayElement(a, i);
                        arr.Data[i] = lazyArray && Deferrable(e) && Cached(e) is null ? Placeholder(e) : Resolve(e);
                    }
                    break;
                case ThunkObject t:
                    t.Result = Resolve(*(ulong*)At(a + 8)); // m_value (the closure, at 16, is gone once compacted)
                    break;
            }
        }
        return Value.Of(PartOf(v).Objects[v]);
    }

    private Value Resolve(ulong v)
    {
        if (IsScalar(v))
        {
            return Value.Box(Unbox(v));
        }
        return Value.Of(PartOf(v).Objects[v]);
    }

    /// <summary>Field <paramref name="i"/> of the constructor at <paramref name="a"/>: deferred if it is a <c>ConstantInfo</c> value not materialized by another path.</summary>
    private Value ResolveField(ulong a, int i)
    {
        ulong v = Field(a, i);
        if (i == 1 && _defer is { } defer && defer.Contains(a) && !IsScalar(v) && Cached(v) is null)
        {
            return Placeholder(v);
        }
        return Resolve(v);
    }

    private Value Placeholder(ulong v)
    {
        if (!_placeholders!.TryGetValue(v, out DeferredObject? d))
        {
            ulong addr = v;
            _placeholders[v] = d = new DeferredObject(() => Force(addr)) { Rc = 0 };
        }
        return Value.Of(d);
    }

    /// <summary>An entry worth deferring: a record (constructor with three or more fields), not a name or a small pair.</summary>
    private bool Deferrable(ulong e) => !IsScalar(e) && Tag(e) <= TagMaxCtor && NumObjs(e) >= 3;

    private HashSet<ulong>? _deferArrays;

    // ------------------------------------------------------------------ deferred ConstantInfo values

    private HashSet<ulong>? _defer;
    private Dictionary<ulong, DeferredObject>? _placeholders;

    /// <summary>
    /// Materialize a module's root (<c>ModuleData</c>) leaving every definition body, theorem proof and opaque value of its
    /// <c>constants</c> deferred (<see cref="DeferredObject"/>): materialized when first read. For any other root (an
    /// <c>.ir</c> file) this is <see cref="Materialize"/>.
    /// </summary>
    public Value MaterializeModule(ulong root)
    {
        lock (this)
        {
            _defer = DeferredValues(root);
            _deferArrays = _defer is null ? null : EntryArrays(root);
            _placeholders = _defer is null ? null : [];
            return Materialize(root);
        }
    }

    private Value Force(ulong addr)
    {
        lock (this)
        {
            return Materialize(addr);
        }
    }

    /// <summary>The entry arrays of a <c>ModuleData</c>'s environment extensions (<c>entries : Array (Name × Array EnvExtensionEntry)</c>).</summary>
    private HashSet<ulong> EntryArrays(ulong root)
    {
        var arrays = new HashSet<ulong>();
        ulong entries = Field(root, 4);
        if (IsScalar(entries) || Tag(entries) != TagArray)
        {
            return arrays;
        }
        for (long i = 0; i < ArraySize(entries); i++)
        {
            ulong pair = ArrayElement(entries, i);
            if (!IsScalar(pair) && Tag(pair) == 0 && NumObjs(pair) == 2 && Field(pair, 1) is var arr && !IsScalar(arr) && Tag(arr) == TagArray)
            {
                arrays.Add(arr);
            }
        }
        return arrays;
    }

    /// <summary>
    /// The addresses of a <c>ModuleData</c>'s <c>DefinitionVal</c>/<c>TheoremVal</c>/<c>OpaqueVal</c> records, whose field 1
    /// (<c>value</c>) is deferred; null when <paramref name="root"/> is not shaped as one
    /// (<c>ModuleData</c>'s object fields: imports, constNames, constants, extraConstNames, entries).
    /// </summary>
    private HashSet<ulong>? DeferredValues(ulong root)
    {
        if (IsScalar(root) || Tag(root) != 0 || NumObjs(root) != 5)
        {
            return null;
        }
        ulong names = Field(root, 1), constants = Field(root, 2);
        if (IsScalar(names) || IsScalar(constants) || Tag(names) != TagArray || Tag(constants) != TagArray || ArraySize(names) != ArraySize(constants))
        {
            return null;
        }
        var defer = new HashSet<ulong>();
        for (long i = 0; i < ArraySize(constants); i++)
        {
            ulong info = ArrayElement(constants, i);
            if (IsScalar(info) || Tag(info) > 7 || NumObjs(info) != 1)
            {
                return null;
            }
            if (Tag(info) is 1 or 2 or 3) // defnInfo, thmInfo, opaqueInfo
            {
                ulong val = Field(info, 0);
                if (!IsScalar(val) && NumObjs(val) >= 3)
                {
                    defer.Add(val);
                }
            }
        }
        return defer;
    }

    private LeanObject? Cached(ulong a) => PartOf(a).Objects.GetValueOrDefault(a);

    private Part PartOf(ulong addr)
    {
        foreach (Part part in _parts)
        {
            if (addr >= part.BaseAddr && addr - part.BaseAddr < (ulong)part.Length)
            {
                return part;
            }
        }
        throw new CompactedFormatException(Path, $"pointer 0x{addr:x} is outside every mapped part");
    }

    /// <summary>An object with its scalar contents, its object fields still to be filled in (their addresses pushed on <paramref name="todo"/>).</summary>
    private LeanObject Shell(ulong a, Stack<ulong> todo)
    {
        byte* h = At(a);
        int tag = h[7];
        switch (tag)
        {
            case <= TagMaxCtor:
                {
                    int n = h[6];
                    int size = *(ushort*)(h + 4); // m_cs_sz: the object's size in bytes
                    int scalarBytes = size - 8 - 8 * n;
                    if (scalarBytes < 0)
                    {
                        throw new CompactedFormatException(Path, $"constructor at 0x{a:x}: size {size} is too small for {n} fields");
                    }
                    for (int i = 0; i < n; i++)
                    {
                        if (i != 1 || _defer is null || !_defer.Contains(a))
                        {
                            todo.Push(Field(a, i));
                        }
                    }
                    byte[]? scalars = scalarBytes == 0 ? null : new ReadOnlySpan<byte>(At(a + 8 + 8 * (ulong)n, scalarBytes), scalarBytes).ToArray();
                    return new CtorObject(tag, new Value[n], scalars);
                }
            case TagArray:
                {
                    long count = (long)*(ulong*)At(a + 8);
                    bool lazy = _deferArrays is { } da && da.Contains(a);
                    for (long i = 0; i < count; i++)
                    {
                        ulong e = ArrayElement(a, i);
                        if (!lazy || !Deferrable(e))
                        {
                            todo.Push(e);
                        }
                    }
                    return new ArrayObject(new Value[count], (int)count);
                }
            case TagScalarArray:
                {
                    int elem = h[6];
                    long count = (long)*(ulong*)At(a + 8);
                    var bytes = new ReadOnlySpan<byte>(At(a + 24, count * elem), (int)(count * elem));
                    if (elem == 8)
                    {
                        var d = new double[count];
                        bytes.CopyTo(System.Runtime.InteropServices.MemoryMarshal.AsBytes(d.AsSpan()));
                        return new FloatArrayObject(d, (int)count);
                    }
                    return new ByteArrayObject(bytes.ToArray(), (int)count);
                }
            case TagString:
                {
                    long size = (long)*(ulong*)At(a + 8);
                    long length = (long)*(ulong*)At(a + 24);
                    byte[] utf8 = new ReadOnlySpan<byte>(At(a + 32, size), (int)(size - 1)).ToArray();
                    return new StringObject(utf8, utf8.Length, (int)length);
                }
            case TagMpz:
                return new MpzObject(Nat(a));
            case TagThunk:
                todo.Push(*(ulong*)At(a + 8));
                return new ThunkObject(Value.Box(0));
            default:
                throw new CompactedFormatException(Path, $"object at 0x{a:x} has tag {tag}, which compacted regions do not hold");
        }
    }

    public void Dispose()
    {
        for (int i = _owned; i < _parts.Count; i++)
        {
            _parts[i].Dispose();
        }
    }
}
