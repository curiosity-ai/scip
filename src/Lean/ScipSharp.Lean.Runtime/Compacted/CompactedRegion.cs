using System.IO.MemoryMappedFiles;
using System.Numerics;
using System.Runtime.InteropServices;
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
public sealed unsafe class CompactedRegion : IDisposable, IObjectGraph, IDeferredSource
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

    /// <summary>The root object of each part, earlier parts first (each <c>.olean</c> part has its own module data).</summary>
    public IEnumerable<ulong> Roots => _parts.Select(p => p.RootAddr);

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
        // reused between reads (a read can be re-entered only through another region's lock, never on this list's thread)
        Stack<ulong> todo = t_todo ??= new Stack<ulong>();
        List<(ulong Addr, LeanObject Obj)> shells = t_shells ??= [];
        int todoBottom = todo.Count, shellsBottom = shells.Count;
        todo.Push(v);
        while (todo.Count > todoBottom)
        {
            ulong a = todo.Pop();
            if (IsScalar(a) || (NameShaped(a) && InternName(a) is not null))
            {
                continue;
            }
            ref LeanObject? slot = ref CollectionsMarshal.GetValueRefOrAddDefault(PartOf(a).Objects, a, out bool exists);
            if (exists)
            {
                continue;
            }
            LeanObject o = Shell(a, todo);
            o.Rc = 0;
            slot = o;
            shells.Add((a, o));
            Interlocked.Increment(ref ObjectsMaterialized);
        }
        for (int k = shellsBottom; k < shells.Count; k++)
        {
            var (a, o) = shells[k];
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
        CollectionsMarshal.SetCount(shells, shellsBottom);
        return Value.Of(PartOf(v).Objects[v]);
    }

    /// <summary>Objects created from mapped files so far (diagnostics).</summary>
    public static long ObjectsMaterialized;

    /// <summary>Deferred values created so far (diagnostics).</summary>
    public static long PlaceholdersMade;

    // ------------------------------------------------------------------ names shared across modules

    /// <summary>
    /// Every name materialized so far, process-wide. Each <c>.olean</c> keeps its own copy of the names it mentions (every
    /// module repeats <c>Lean.Meta</c>, <c>_private.Lean.Elab…</c>), so importing <c>Lean</c> would otherwise build millions of
    /// equal name objects. Objects read from files are persistent and never updated, so equal ones can be one object (Lean
    /// compares names structurally after a pointer test, which sharing only makes succeed sooner).
    /// </summary>
    private static readonly Dictionary<NameKey, CtorObject> s_names = new(new NameKeyComparer());

    /// <summary>A name by its prefix (the shared object), its component, and the hash Lean stored with it (a function of both).</summary>
    private readonly record struct NameKey(LeanObject? Prefix, string? Str, ulong Num, ulong Hash);

    private sealed class NameKeyComparer : IEqualityComparer<NameKey>
    {
        public bool Equals(NameKey x, NameKey y) =>
            x.Hash == y.Hash && ReferenceEquals(x.Prefix, y.Prefix) && x.Num == y.Num && string.Equals(x.Str, y.Str, StringComparison.Ordinal);

        public int GetHashCode(NameKey k) => (int)(k.Hash ^ (k.Hash >> 32));
    }

    /// <summary>Names by their stored hash; <see cref="s_names"/> holds the rare ones whose hash another name took first.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<ulong, CtorObject> s_namesByHash = new(Environment.ProcessorCount, 1 << 18);

    /// <summary>A name whose stored hash another name took first.</summary>
    private CtorObject Collided(ulong n, int tag, LeanObject? prefix, ulong c, ulong hash)
    {
        var key = new NameKey(prefix, tag == 1 ? ReadString(c) : null, tag == 1 ? 0 : Unbox(c), hash);
        lock (s_names)
        {
            if (!s_names.TryGetValue(key, out CtorObject? obj))
            {
                obj = NewName(n, tag, prefix, c);
                s_names.Add(key, obj);
                Interlocked.Increment(ref ObjectsMaterialized);
            }
            return obj;
        }
    }

    [ThreadStatic] private static List<ulong>? t_chain;

    /// <summary>Whether <paramref name="name"/> is the name with this tag, prefix and component (the component compared as bytes in the file).</summary>
    private bool SameName(CtorObject name, int tag, LeanObject? prefix, ulong c)
    {
        if (name.Tag != tag || !ReferenceEquals(name.Objs[0].Obj, prefix))
        {
            return false;
        }
        if (tag == 2)
        {
            return name.Objs[1].Obj is null && name.Objs[1].Bits == Unbox(c);
        }
        long size = (long)*(ulong*)At(c + 8);
        return name.Objs[1].Obj is StringObject so && so.ByteSize == size - 1
            && so.Utf8.AsSpan(0, so.ByteSize).SequenceEqual(new ReadOnlySpan<byte>(At(c + 32, size), (int)(size - 1)));
    }

    private CtorObject NewName(ulong n, int tag, LeanObject? prefix, ulong c)
    {
        Value component = tag == 1 ? Value.Of(Shell(c, null!)) : Value.Box(Unbox(c));
        if (component.Obj is { } co)
        {
            co.Rc = 0;
        }
        return new CtorObject(tag, [prefix is null ? Value.Box(0) : Value.Of(prefix), component], new ReadOnlySpan<byte>(At(n + 24, 8), 8).ToArray()) { Rc = 0 };
    }

    /// <summary>
    /// A <c>Name.str</c>/<c>Name.num</c>-shaped constructor: tag 1 (a string component) or 2 (a small number), two object
    /// fields (the prefix, the component) and the 8-byte hash. Anything with exactly this content is equal to the name with
    /// it whatever its type, so sharing never conflates different values.
    /// </summary>
    private bool NameShaped(ulong a)
    {
        byte* h = At(a);
        int tag = h[7];
        if ((tag != 1 && tag != 2) || h[6] != 2 || *(ushort*)(h + 4) != 32)
        {
            return false;
        }
        ulong p = Field(a, 0), c = Field(a, 1);
        if (IsScalar(p) && Unbox(p) != 0)
        {
            return false;
        }
        return tag == 1 ? !IsScalar(c) && Tag(c) == TagString : IsScalar(c);
    }

    /// <summary>The shared object for the name at <paramref name="a"/> (and each prefix), registered at their addresses; null if part of the chain is not name-shaped.</summary>
    private LeanObject? InternName(ulong a)
    {
        List<ulong> chain = t_chain ??= [];
        chain.Clear();
        LeanObject? prefix = null;
        for (ulong x = a; ;)
        {
            if (Cached(x) is { } known)
            {
                if (x == a)
                {
                    return known;
                }
                prefix = known;
                break;
            }
            if (x != a && !NameShaped(x))
            {
                return null;
            }
            chain.Add(x);
            ulong p = Field(x, 0);
            if (IsScalar(p))
            {
                break;
            }
            x = p;
        }
        for (int i = chain.Count - 1; i >= 0; i--)
        {
            ulong n = chain[i];
            ulong c = Field(n, 1);
            int tag = Tag(n);
            ulong hash = *(ulong*)At(n + 24);
            // by the hash Lean stored (distinct for all of core's and Mathlib's names), confirmed against the bytes in the
            // file; lock-free, as import workers intern names concurrently
            if (s_namesByHash.TryGetValue(hash, out CtorObject? obj))
            {
                if (!SameName(obj, tag, prefix, c))
                {
                    obj = Collided(n, tag, prefix, c, hash);
                }
            }
            else
            {
                CtorObject made = NewName(n, tag, prefix, c);
                obj = s_namesByHash.GetOrAdd(hash, made);
                if (ReferenceEquals(obj, made))
                {
                    Interlocked.Increment(ref ObjectsMaterialized);
                }
                else if (!SameName(obj, tag, prefix, c))
                {
                    obj = Collided(n, tag, prefix, c, hash);
                }
            }
            PartOf(n).Objects.TryAdd(n, obj);
            if (tag == 1)
            {
                PartOf(c).Objects.TryAdd(c, obj.Objs[1].Obj!);
            }
            prefix = obj;
        }
        return prefix;
    }

    [ThreadStatic] private static Stack<ulong>? t_todo;
    [ThreadStatic] private static List<(ulong Addr, LeanObject Obj)>? t_shells;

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
        if (i == DeferredField(a) && !IsScalar(v) && Cached(v) is null)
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
            _placeholders[v] = d = new DeferredObject(this, addr) { Rc = 0 };
            Interlocked.Increment(ref PlaceholdersMade);
        }
        return Value.Of(d);
    }

    /// <summary>An entry worth deferring: a record (constructor with three or more fields), not a name or a small pair.</summary>
    private bool Deferrable(ulong e) => !IsScalar(e) && Tag(e) <= TagMaxCtor && (NumObjs(e) >= 3 || (NumObjs(e) == 2 && !IsScalar(Field(e, 1)) && !IsScalar(Field(e, 0))));

    private HashSet<ulong>? _deferArrays;

    // ------------------------------------------------------------------ deferred ConstantInfo values

    /// <summary>Constructors with a deferred field, and which one (a value's field 1, a <c>ConstantVal</c>'s type, field 2).</summary>
    private Dictionary<ulong, int>? _defer;

    private int DeferredField(ulong a) => _defer is { } d && d.TryGetValue(a, out int i) ? i : -1;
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
            _placeholders = _defer is null ? null : new Dictionary<ulong, DeferredObject>(_defer.Count);
            // with constants' types and values deferred, core and Mathlib materialize about one object per 240 bytes of an
            // .olean or .ir part and one per 700-1000 bytes of the .server and .private parts (mostly proofs, deferred)
            Part own = _parts[^1];
            bool dense = own.Path.EndsWith(".olean", StringComparison.Ordinal) || own.Path.EndsWith(".ir", StringComparison.Ordinal);
            own.Objects.EnsureCapacity((int)Math.Min(own.Length / (dense ? 256 : 1024), 1 << 22));
            try
            {
                return Materialize(root);
            }
            finally
            {
                // only the module's top level defers anything: values forced later are read in full, so these can go
                _defer = null;
                _deferArrays = null;
                _placeholders = null;
            }
        }
    }

    Value IDeferredSource.Force(ulong addr)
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
    private Dictionary<ulong, int>? DeferredValues(ulong root)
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
        var defer = new Dictionary<ulong, int>(2 * (int)ArraySize(constants));
        for (long i = 0; i < ArraySize(constants); i++)
        {
            ulong info = ArrayElement(constants, i);
            if (IsScalar(info) || Tag(info) > 7 || NumObjs(info) != 1)
            {
                return null;
            }
            ulong val = Field(info, 0);
            if (IsScalar(val) || NumObjs(val) < 1)
            {
                continue;
            }
            if (Tag(info) is 1 or 2 or 3 && NumObjs(val) >= 3) // defnInfo, thmInfo, opaqueInfo: the value
            {
                defer[val] = 1;
            }
            ulong cv = Field(val, 0); // every kind's ConstantVal: name, levelParams, type
            if (!IsScalar(cv) && Tag(cv) == 0 && NumObjs(cv) == 3)
            {
                defer.TryAdd(cv, 2);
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
                    int deferred = DeferredField(a);
                    if (scalarBytes < 0)
                    {
                        throw new CompactedFormatException(Path, $"constructor at 0x{a:x}: size {size} is too small for {n} fields");
                    }
                    for (int i = 0; i < n; i++)
                    {
                        if (i != deferred)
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
