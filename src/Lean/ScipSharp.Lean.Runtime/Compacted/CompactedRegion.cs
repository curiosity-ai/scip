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
/// C object layout (8-byte header: rc, cs_sz, number of object fields, tag; then fields), the same layout ScipSharp.Lean.Kernel's
/// <c>.olean</c> reader decodes. The header follows format versions 2 to 4 (Lean 4.13 and later).
/// </summary>
public sealed unsafe class CompactedRegion : IDisposable, IObjectGraph
{
    public const int TagMaxCtor = MappedPart.TagMaxCtor;
    public const int TagClosure = 245;
    public const int TagArray = MappedPart.TagArray;
    public const int TagScalarArray = MappedPart.TagScalarArray;
    public const int TagString = MappedPart.TagString;
    public const int TagMpz = MappedPart.TagMpz;

    private const int HeaderSize = 5 + 1 + 1 + 33 + 40 + 8;

    private readonly List<MappedPart> _parts = [];
    private readonly int _owned; // parts from index _owned on are this region's own; earlier ones belong to dependencies

    /// <summary>
    /// One file read as a region whose pointers may also point into <paramref name="dependencies"/> (as
    /// <c>lean_compacted_region_read</c> does with its <c>depRegions</c>: a module's <c>.olean.server</c> part points into
    /// its <c>.olean</c>). The dependencies' parts are shared, not owned.
    /// </summary>
    public CompactedRegion(string path, IEnumerable<CompactedRegion> dependencies)
    {
        foreach (CompactedRegion d in dependencies)
        {
            foreach (MappedPart p in d._parts)
            {
                if (!_parts.Contains(p))
                {
                    _parts.Add(p);
                }
            }
        }
        _owned = _parts.Count;
        MappedPart own = Open(path);
        _parts.Add(own);
        own.Reachable = [.. _parts];
    }

    /// <summary>Map <paramref name="paths"/> in order (earlier parts first, as Lean saves them).</summary>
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
        MappedPart[] all = [.. _parts];
        foreach (MappedPart p in _parts)
        {
            p.Reachable = all;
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

    /// <summary>Objects built from mapped files so far (diagnostics).</summary>
    public static long ObjectsMaterialized => MappedPart.ObjectsBuilt;

    private static MappedPart Open(string path)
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
        return new MappedPart
        {
            Path = path,
            View = view,
            Base = p,
            Length = info.Length,
            BaseAddr = *(ulong*)(p + 80),
            RootAddr = *(ulong*)(p + dataStart),
            LeanVersion = Encoding.ASCII.GetString(p + 7, vEnd - 7),
        };
    }

    // ------------------------------------------------------------------ raw access by address (decoders)

    public static bool IsScalar(ulong v) => (v & 1) == 1;

    public static ulong Unbox(ulong v) => v >> 1;

    private MappedPart PartOf(ulong addr)
    {
        foreach (MappedPart part in _parts)
        {
            if (part.Contains(addr))
            {
                return part;
            }
        }
        throw new CompactedFormatException(Path, $"pointer 0x{addr:x} is outside every mapped part");
    }

    private byte* At(ulong addr) => PartOf(addr).At(addr);

    public int Tag(ulong obj) => At(obj)[7];

    public int NumObjs(ulong obj) => At(obj)[6];

    /// <summary>Object field <paramref name="i"/> (a pointer or a boxed scalar).</summary>
    public ulong Field(ulong obj, int i) => *(ulong*)At(obj + 8 + 8 * (ulong)i);

    /// <summary>A scalar byte <paramref name="offset"/> bytes after the object fields.</summary>
    public byte ScalarU8(ulong obj, int offset) => *(At(obj) + 8 + 8 * NumObjs(obj) + offset);

    public ulong ScalarU64(ulong obj, int offset) => *(ulong*)(At(obj) + 8 + 8 * NumObjs(obj) + offset);

    public long ArraySize(ulong arr)
    {
        if (Tag(arr) != TagArray)
        {
            throw new CompactedFormatException(Path, $"expected an Array at 0x{arr:x}, found tag {Tag(arr)}");
        }
        return *(long*)At(arr + 8);
    }

    public ulong ArrayElement(ulong arr, long i) => *(ulong*)At(arr + 24 + 8 * (ulong)i);

    public string ReadString(ulong v)
    {
        if (IsScalar(v) || Tag(v) != TagString)
        {
            throw new CompactedFormatException(Path, $"expected a String at 0x{v:x}");
        }
        long size = *(long*)At(v + 8);
        return Encoding.UTF8.GetString(At(v) + 32, (int)(size - 1));
    }

    public byte[] StringBytes(ulong v)
    {
        long size = *(long*)At(v + 8);
        return new ReadOnlySpan<byte>(At(v) + 32, (int)(size - 1)).ToArray();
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
        byte* p = At(v);
        int size = *(int*)(p + 12);
        long nbytes = Math.Abs((long)size) * 8;
        byte* limbs = At(*(ulong*)(p + 16));
        var bytes = new byte[nbytes + 1];
        new ReadOnlySpan<byte>(limbs, (int)nbytes).CopyTo(bytes);
        var r = new BigInteger(bytes);
        return size < 0 ? -r : r;
    }

    // ------------------------------------------------------------------ runtime values

    /// <summary>
    /// The runtime value of the compacted value <paramref name="v"/>: a boxed scalar, or a value pointing into the mapped
    /// part (<see cref="MappedPart"/>), read in place; objects are built only where something asks for them.
    /// </summary>
    public Value Materialize(ulong v) => _parts[^1].ValueOf(v);

    /// <summary>A module's root (<c>ModuleData</c>, or an <c>.ir</c> file's), as a value into the mapping: importing copies nothing.</summary>
    public Value MaterializeModule(ulong root) => Materialize(root);

    public void Dispose()
    {
        for (int i = _owned; i < _parts.Count; i++)
        {
            _parts[i].Release();
        }
    }
}
