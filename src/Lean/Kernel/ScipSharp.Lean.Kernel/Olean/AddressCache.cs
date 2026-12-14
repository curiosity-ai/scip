namespace ScipSharp.Lean.Kernel.Olean;

/// <summary>
/// Decoded objects of a mapped module by address. Workers resolve constants of other modules concurrently, so the table
/// is shared; it replaces a <c>ConcurrentDictionary</c>, which allocated a node object per entry (about 48 bytes on top
/// of the entry itself, and the largest single cost of decoding after the terms). Here each of 32 stripes is a plain
/// <see cref="Dictionary{TKey, TValue}"/> under its own lock: about 28 bytes an entry, no per-entry object, and readers
/// rarely meet, because addresses spread over the stripes. Two threads may decode the same object at once; both results
/// are equal, and whichever is stored first is kept.
/// </summary>
internal sealed class AddressCache<T> where T : class
{
    private const int StripeBits = 5;
    private const int Stripes = 1 << StripeBits;
    private readonly Dictionary<ulong, T>[] _stripes = new Dictionary<ulong, T>[Stripes];
    private int _count;

    public AddressCache()
    {
        for (int i = 0; i < Stripes; i++)
        {
            _stripes[i] = new Dictionary<ulong, T>();
        }
    }

    /// <summary>Entries currently cached (approximate under concurrency).</summary>
    public int Count => Volatile.Read(ref _count);

    // Objects are 8-byte aligned, so the low three bits carry nothing; mix the rest so neighbouring objects spread.
    private Dictionary<ulong, T> StripeOf(ulong addr) => _stripes[(int)((addr >> 3) * 0x9E3779B97F4A7C15UL >> (64 - StripeBits))];

    public bool TryGetValue(ulong addr, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T value)
    {
        Dictionary<ulong, T> d = StripeOf(addr);
        lock (d)
        {
            return d.TryGetValue(addr, out value);
        }
    }

    /// <summary>Store <paramref name="value"/> unless another thread stored one first; returns the stored one.</summary>
    public T GetOrAdd(ulong addr, T value)
    {
        Dictionary<ulong, T> d = StripeOf(addr);
        lock (d)
        {
            if (d.TryGetValue(addr, out T? existing))
            {
                return existing;
            }
            d[addr] = value;
        }
        Interlocked.Increment(ref _count);
        return value;
    }

    /// <summary>Drop every entry and the tables' storage (a cleared Dictionary keeps its arrays; a new one does not).</summary>
    public void Clear()
    {
        for (int i = 0; i < Stripes; i++)
        {
            Dictionary<ulong, T> d = _stripes[i];
            lock (d)
            {
                if (d.Count > 0)
                {
                    d.Clear();
                    d.TrimExcess();
                }
            }
        }
        Volatile.Write(ref _count, 0);
    }
}
