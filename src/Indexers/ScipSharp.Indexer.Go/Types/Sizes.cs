namespace ScipSharp.Indexer.Go.Types;

/// <summary>Sizes and alignments for 64-bit gc targets (port of <c>gcsizes.go</c>), used for <c>unsafe.Sizeof</c> and friends.</summary>
/// <remarks>
/// Each query memoizes the size and alignment of every type it meets, by reference: a struct's size needs the sizes and
/// alignments of its fields, and types built from shared parts (<c>struct{ a, b S }</c>, nested) would otherwise be
/// measured once per path, exponentially often. A type still being measured when it is met again contains itself, which
/// is invalid Go; it measures as a word and aligns to 1, so the query ends.
/// </remarks>
internal static class Sizes
{
    private const long WordSize = 8;
    private const long MaxAlign = 8;

    /// <summary>How many levels of element and field types are followed; deeper ones measure as a word (stack safety).</summary>
    private const int MaxDepth = 50;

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

    public static long Alignof(GoType t) => new Measure().Alignof(t, 0);

    public static long Sizeof(GoType t) => new Measure().Sizeof(t, 0);

    public static long[] Offsetsof(Struct s) => new Measure().Offsetsof(s, 0);

    private static long Align(long x, long a) => a <= 0 ? x : SaturatingAdd(x, a - 1) / a * a;

    private static long SaturatingAdd(long a, long b) => a > long.MaxValue - b ? long.MaxValue : a + b;

    private static long SaturatingMul(long a, long b) => b != 0 && a > long.MaxValue / b ? long.MaxValue : a * b;

    /// <summary>One query's memo of sizes and alignments, keyed by type identity.</summary>
    private sealed class Measure
    {
        private readonly Dictionary<GoType, long> _sizes = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<GoType, long> _aligns = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<GoType> _sizing = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<GoType> _aligning = new(ReferenceEqualityComparer.Instance);

        public long Alignof(GoType t, int depth)
        {
            if (depth > MaxDepth)
            {
                return 1;
            }

            if (_aligns.TryGetValue(t, out var known))
            {
                return known;
            }

            if (!_aligning.Add(t))
            {
                return 1;
            }

            var a = AlignofImpl(t, depth);
            _aligning.Remove(t);
            _aligns[t] = a;
            return a;
        }

        private long AlignofImpl(GoType t, int depth)
        {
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

            var a2 = Sizeof(t, depth);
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

        public long Sizeof(GoType t, int depth)
        {
            if (depth > MaxDepth)
            {
                return WordSize;
            }

            if (_sizes.TryGetValue(t, out var known))
            {
                return known;
            }

            if (!_sizing.Add(t))
            {
                return WordSize;
            }

            var size = SizeofImpl(t, depth);
            _sizing.Remove(t);
            _sizes[t] = size;
            return size;
        }

        private long SizeofImpl(GoType t, int depth)
        {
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
                        return es <= 0 ? 0 : SaturatingMul(es, a.Len);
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

                        var offsets = Offsetsof(s, depth);
                        var offs = offsets[n - 1];
                        var size = Sizeof(s.Fields[n - 1].Type, depth + 1);
                        if (offs > 0 && size == 0)
                        {
                            size = 1;
                        }

                        return Align(SaturatingAdd(offs, size), Alignof(t, depth));
                    }

                case Interface:
                    return WordSize * 2;
            }

            return WordSize;
        }

        public long[] Offsetsof(Struct s, int depth)
        {
            var offsets = new long[s.Fields.Count];
            long offs = 0;
            for (var i = 0; i < s.Fields.Count; i++)
            {
                var a = Alignof(s.Fields[i].Type, depth + 1);
                offs = Align(offs, a);
                offsets[i] = offs;
                offs = SaturatingAdd(offs, Sizeof(s.Fields[i].Type, depth + 1));
            }

            return offsets;
        }
    }
}
