namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// What a replace-style traversal (<c>instantiate</c>, <c>abstract</c>, lifting loose bound variables) remembers, as
/// Lean's <c>replace_rec_fn</c> does: results for shared subterms only (an exclusively owned node is reached once), keyed by
/// node identity and binder offset, hashed by the hash every expression carries. The map is made on first use.
/// </summary>
internal sealed class ExprVisitCache
{
    private Dictionary<Key, Value>? _map;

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
