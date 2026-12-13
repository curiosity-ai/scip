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
public sealed unsafe class CompactedRegion : IDisposable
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

        public void Dispose()
        {
            View.SafeMemoryMappedViewHandle.ReleasePointer();
            View.Dispose();
        }
    }

    private readonly List<Part> _parts = [];

    /// <summary>Map <paramref name="paths"/> in order (earlier parts first, as Lean saves them). Missing optional parts are skipped by the caller.</summary>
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

    public void Dispose()
    {
        foreach (Part p in _parts)
        {
            p.Dispose();
        }
    }
}
