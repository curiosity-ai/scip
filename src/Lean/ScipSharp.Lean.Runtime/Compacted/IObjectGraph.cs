using System.Numerics;

namespace ScipSharp.Lean.Runtime.Compacted;

/// <summary>
/// Read access to Lean objects by handle, as a compacted region gives it (handles are addresses; an odd handle is a
/// boxed scalar, see <see cref="CompactedRegion.IsScalar"/>). Lets the same decoders read <c>.ir</c> files and
/// runtime objects (<see cref="RuntimeObjectGraph"/>).
/// </summary>
public interface IObjectGraph
{
    string Path { get; }

    int Tag(ulong obj);

    int NumObjs(ulong obj);

    ulong Field(ulong obj, int i);

    byte ScalarU8(ulong obj, int offset);

    long ArraySize(ulong arr);

    ulong ArrayElement(ulong arr, long i);

    string ReadString(ulong v);

    byte[] StringBytes(ulong v);

    BigInteger Nat(ulong v);
}

/// <summary>Runtime objects behind handles: objects get even handles (in order of first visit), scalars <c>2n + 1</c>.</summary>
public sealed class RuntimeObjectGraph : IObjectGraph
{
    private readonly List<LeanObject> _objects = [null!]; // handle 0 is never used
    private readonly Dictionary<LeanObject, ulong> _ids = new(ReferenceEqualityComparer.Instance);

    public string Path => "<runtime objects>";

    public ulong Handle(Value v)
    {
        if (v.Obj is not { } o)
        {
            return (v.Bits << 1) | 1;
        }
        if (!_ids.TryGetValue(o, out ulong id))
        {
            id = (ulong)_objects.Count << 1;
            _objects.Add(o);
            _ids[o] = id;
        }
        return id;
    }

    private LeanObject Obj(ulong h) => _objects[(int)(h >> 1)];

    public int Tag(ulong obj) => Obj(obj) is CtorObject c ? c.Tag : Obj(obj).ObjTag;

    public int NumObjs(ulong obj) => ((CtorObject)Obj(obj)).Objs.Length;

    public ulong Field(ulong obj, int i) => Handle(((CtorObject)Obj(obj)).Get(i));

    public byte ScalarU8(ulong obj, int offset) => ((CtorObject)Obj(obj)).Scalars![offset];

    public long ArraySize(ulong arr) => ((ArrayObject)Obj(arr)).Size;

    public ulong ArrayElement(ulong arr, long i) => Handle(((ArrayObject)Obj(arr)).Get((int)i));

    public string ReadString(ulong v) => ((StringObject)Obj(v)).ToString();

    public byte[] StringBytes(ulong v) => ((StringObject)Obj(v)).Bytes.ToArray();

    public BigInteger Nat(ulong v) => CompactedRegion.IsScalar(v) ? CompactedRegion.Unbox(v) : ((MpzObject)Obj(v)).Value;
}
