namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// What a replace-style traversal (<c>instantiate</c>, <c>abstract</c>, lifting loose bound variables) remembers, as
/// Lean's <c>replace_rec_fn</c> does: results for shared subterms only (an exclusively owned node is reached once), keyed by
/// node identity and binder offset, hashed by the hash every expression carries. The map is made on first use.
/// </summary>
internal sealed class ExprVisitCache
{
    private Dictionary<Key, Value>? _map;

    // Traversals run constantly (every instantiate of a binder body) and nest (instantiate lifts its substitutes), so caches
    // are kept per thread and reused: a dictionary keeps its storage across Clear, instead of regrowing for every call.
    [ThreadStatic] private static Stack<ExprVisitCache>? t_pool;

    /// <summary>An empty cache (return it with <see cref="Return"/> when the traversal is done).</summary>
    public static ExprVisitCache Rent() => (t_pool ??= new()).TryPop(out ExprVisitCache? c) ? c : new ExprVisitCache();

    public static void Return(ExprVisitCache c)
    {
        if (c._map is { } m)
        {
            if (m.EnsureCapacity(0) > 4096)
            {
                c._map = null; // clearing wipes the whole table: keep only small ones, which most traversals need
            }
            else
            {
                m.Clear();
            }
        }
        (t_pool ??= new()).Push(c);
    }

    private readonly record struct Key(CtorObject Node, int Offset);

    private sealed class KeyComparer : IEqualityComparer<Key>
    {
        public static readonly KeyComparer Instance = new();

        public bool Equals(Key x, Key y) => ReferenceEquals(x.Node, y.Node) && x.Offset == y.Offset;

        public int GetHashCode(Key k) => (int)Exprs.Hash(Value.Of(k.Node)) ^ (k.Offset * -1640531535);
    }

    public bool TryGet(CtorObject node, int offset, out Value result)
    {
        if (_map is null || node.Rc == 1)
        {
            result = default;
            return false;
        }
        return _map.TryGetValue(new Key(node, offset), out result);
    }

    public void Add(CtorObject node, int offset, Value result)
    {
        if (node.Rc != 1)
        {
            (_map ??= new Dictionary<Key, Value>(KeyComparer.Instance))[new Key(node, offset)] = result;
        }
    }
}
