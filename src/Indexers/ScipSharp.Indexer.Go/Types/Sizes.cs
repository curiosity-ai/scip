namespace ScipSharp.Indexer.Go.Types;

/// <summary>Sizes and alignments for 64-bit gc targets (port of <c>gcsizes.go</c>), used for <c>unsafe.Sizeof</c> and friends.</summary>
internal static class Sizes
{
    private const long WordSize = 8;
    private const long MaxAlign = 8;

    private static long BasicSize(BasicKind k) => k switch
    {
        BasicKind.Bool or BasicKind.Int8 or BasicKind.Uint8 => 1,
        BasicKind.Int16 or BasicKind.Uint16 => 2,
        BasicKind.Int32 or BasicKind.Uint32 or BasicKind.Float32 => 4,
        BasicKind.Int64 or BasicKind.Uint64 or BasicKind.Float64 or BasicKind.Complex64 => 8,
        BasicKind.Complex128 => 16,
        BasicKind.String => WordSize * 2,
        _ => WordSize,
    };

    public static long Alignof(GoType t, int depth = 0)
    {
        if (depth > 50)
        {
            return 1;
        }

        switch (TypeUtil.Under(t))
        {
            case ArrayT a:
                return Alignof(a.Elem, depth + 1);
            case Struct s:
                {
                    if (s.Fields.Count == 0 && TypeUtil.Unalias(t) is Named { Obj: { Name: "align64", Pkg.Path: "sync/atomic" or "internal/runtime/atomic" } })
                    {
                        return 8;
                    }

                    long max = 1;
                    foreach (var f in s.Fields)
                    {
                        max = Math.Max(max, Alignof(f.Type, depth + 1));
                    }

                    return max;
                }

            case Slice or Interface:
                return WordSize;
            case Basic b when b.Is(BasicInfo.IsString):
                return WordSize;
        }

        var a2 = Sizeof(t, depth + 1);
        if (a2 < 1)
        {
            return 1;
        }

        if (TypeUtil.Under(t) is Basic { } cb && cb.Is(BasicInfo.IsComplex))
        {
            a2 /= 2;
        }

        return Math.Min(a2, MaxAlign);
    }

    public static long Sizeof(GoType t, int depth = 0)
    {
        if (depth > 50)
        {
            return WordSize;
        }

        switch (TypeUtil.Under(t))
        {
            case Basic b:
                return BasicSize(b.Kind);
            case ArrayT a:
                {
                    if (a.Len <= 0)
                    {
                        return 0;
                    }

                    var es = Sizeof(a.Elem, depth + 1);
                    return es <= 0 ? 0 : es * a.Len;
                }

            case Slice:
                return WordSize * 3;
            case Struct s:
                {
                    var n = s.Fields.Count;
                    if (n == 0)
                    {
                        return 0;
                    }

                    var offsets = Offsetsof(s, depth + 1);
                    var offs = offsets[n - 1];
                    var size = Sizeof(s.Fields[n - 1].Type, depth + 1);
                    if (offs > 0 && size == 0)
                    {
                        size = 1;
                    }

                    return Align(offs + size, Alignof(t, depth + 1));
                }

            case Interface:
                return WordSize * 2;
        }

        return WordSize;
    }

    public static long[] Offsetsof(Struct s, int depth = 0)
    {
        var offsets = new long[s.Fields.Count];
        long offs = 0;
        for (var i = 0; i < s.Fields.Count; i++)
        {
            var a = Alignof(s.Fields[i].Type, depth + 1);
            offs = Align(offs, a);
            offsets[i] = offs;
            offs += Sizeof(s.Fields[i].Type, depth + 1);
        }

        return offsets;
    }

    private static long Align(long x, long a) => a <= 0 ? x : (x + a - 1) / a * a;
}
