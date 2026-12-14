namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The C++ helpers on <c>Lean.Expr</c>/<c>Lean.Level</c> runtime objects that the frontend calls as externs (kernel/expr.cpp,
/// expr_eq_fn.cpp, level.cpp). <c>Expr</c> constructors (Lean/Expr.lean): bvar 0 [idx], fvar 1 [id], mvar 2 [id],
/// sort 3 [u], const 4 [name, us], app 5 [f, a], lam 6 / forallE 7 [name, type, body] + binderInfo byte, letE 8
/// [name, type, value, body] + nonDep byte, lit 9 [literal], mdata 10 [data, e], proj 11 [struct name, idx, e]; every
/// node carries its cached <c>Expr.Data</c> as the first 8 scalar bytes. <c>Expr.Data</c>: hash (32 bits), approxDepth
/// (8), hasFVar, hasExprMVar, hasLevelMVar, hasLevelParam (1 each, bits 40–43), looseBVarRange (20 bits from 44).
/// </summary>
public static class ExprPrims
{
    public const int BVar = 0, FVar = 1, MVar = 2, Sort = 3, Const = 4, App = 5, Lam = 6, ForallE = 7, LetE = 8, Lit = 9, MData = 10, Proj = 11;

    private const ulong MaxLooseBVarRange = (1UL << 20) - 1;

    /// <summary>The <c>Level.Data</c> of <c>Level.zero</c>, a nullary constructor and so the scalar <c>box(0)</c> with no stored data.</summary>
    public const ulong LevelZeroData = 2221;

    /// <summary>The cached <c>Expr.Data</c> (or <c>Level.Data</c>) of a node; <c>Level.zero</c> is a scalar and has <see cref="LevelZeroData"/>.</summary>
    public static ulong Data(Value e) => e.RawObj switch
    {
        null => LevelZeroData,
        Compacted.MappedPart p => BitConverter.ToUInt64(p.Scalars(e.Bits)), // an imported node, read in place
        _ => BitConverter.ToUInt64(e.As<CtorObject>().Scalars),
    };

    public static uint Hash(ulong data) => (uint)data;

    public static uint ApproxDepth(ulong data) => (uint)((data >> 32) & 255);

    public static uint LooseBVarRange(ulong data) => (uint)(data >> 44);

    /// <summary><c>Expr.data</c>: the cached data word, stored in the node.</summary>
    [LeanExtern("lean_expr_data")]
    private static Value ExprData(ReadOnlySpan<Value> a) => Value.Box(Data(a[^1]));

    /// <summary><c>Expr.mkData</c>: packs the fields; the depth saturates at 255; a loose bound variable range over 2^20 - 1 is an error, as in C++.</summary>
    [LeanExtern("lean_expr_mk_data")]
    private static Value MkData(ReadOnlySpan<Value> a)
    {
        ulong range = a[1].IsScalar ? a[1].Bits : ulong.MaxValue;
        if (range > MaxLooseBVarRange)
        {
            throw new InvalidOperationException("bound variable index is too big");
        }
        ulong depth = Math.Min(a[2].Bits & uint.MaxValue, 255);
        ulong r = (a[0].Bits & uint.MaxValue) | (depth << 32) | (a[3].Bits & 1) << 40 | (a[4].Bits & 1) << 41 | (a[5].Bits & 1) << 42 | (a[6].Bits & 1) << 43 | range << 44;
        return Value.Box(r);
    }

    /// <summary>
    /// <c>Expr.mkAppData</c>: depth + 1 (saturating), the larger loose range, the flags or-ed, and as hash the low 32 bits
    /// of <c>mixHash</c> of the two whole data words (checked against every application stored in core's <c>.olean</c> files).
    /// </summary>
    [LeanExtern("lean_expr_mk_app_data")]
    private static Value MkAppData(ReadOnlySpan<Value> a) => Value.Box(AppData(a[0].Bits, a[1].Bits));

    public static ulong AppData(ulong f, ulong x)
    {
        ulong depth = Math.Min(Math.Max(ApproxDepth(f), ApproxDepth(x)) + 1UL, 255);
        ulong range = Math.Max(LooseBVarRange(f), LooseBVarRange(x));
        ulong hash = (uint)ScipSharp.Lean.Kernel.Export.LeanHash.Mix(f, x);
        return ((f | x) & (15UL << 40)) | hash | (depth << 32) | (range << 44);
    }

    /// <summary><c>Level.mkData</c>: hash (32 bits), hasMVar (bit 32), hasParam (bit 33), depth (24 bits from 40).</summary>
    [LeanExtern("lean_level_mk_data")]
    private static Value LevelMkData(ReadOnlySpan<Value> a)
    {
        ulong depth = a[1].IsScalar ? a[1].Bits : ulong.MaxValue;
        if (depth >= 1UL << 24)
        {
            throw new InvalidOperationException("universe level depth is too big");
        }
        return Value.Box((a[0].Bits & uint.MaxValue) | (a[2].Bits & 1) << 32 | (a[3].Bits & 1) << 33 | depth << 40);
    }

    [LeanExtern("lean_level_eq")]
    private static Value LevelEq(ReadOnlySpan<Value> a) => Value.Bool(StructurallyEqual(a[0], a[1]));

    /// <summary><c>Expr.eqv</c> for C# callers.</summary>
    public static bool ExprEqv(Value a, Value b) => new ExprEq(compareBinderInfo: false).Equal(a, b);

    [LeanExtern("lean_expr_eqv")]
    private static Value Eqv(ReadOnlySpan<Value> a) => Value.Bool(new ExprEq(compareBinderInfo: false).Equal(a[0], a[1]));

    [LeanExtern("lean_expr_equal")]
    private static Value EqualPrim(ReadOnlySpan<Value> a) => Value.Bool(new ExprEq(compareBinderInfo: true).Equal(a[0], a[1]));

    /// <summary>Generic structural equality of runtime values (names, levels, literals, metadata): same shape, scalars and fields.</summary>
    public static bool StructurallyEqual(Value x, Value y)
    {
        if (x.Obj is null || y.Obj is null)
        {
            return x.Obj is null && y.Obj is null && x.Bits == y.Bits;
        }
        if (ReferenceEquals(x.Obj, y.Obj))
        {
            return true;
        }
        var stack = new Stack<(LeanObject, LeanObject)>();
        stack.Push((x.Obj, y.Obj));
        while (stack.Count > 0)
        {
            var (a, b) = stack.Pop();
            if (ReferenceEquals(a, b))
            {
                continue;
            }
            switch (a, b)
            {
                case (CtorObject c, CtorObject d):
                    if (c.Tag != d.Tag || c.Objs.Length != d.Objs.Length || !ScalarsEqual(c.Scalars, d.Scalars))
                    {
                        return false;
                    }
                    for (int i = 0; i < c.Objs.Length; i++)
                    {
                        Value p = c.Objs[i], q = d.Objs[i];
                        if (p.Obj is null || q.Obj is null)
                        {
                            if (!(p.Obj is null && q.Obj is null && p.Bits == q.Bits))
                            {
                                return false;
                            }
                        }
                        else
                        {
                            stack.Push((p.Obj, q.Obj));
                        }
                    }
                    break;
                case (StringObject s, StringObject t):
                    if (!s.Bytes.SequenceEqual(t.Bytes))
                    {
                        return false;
                    }
                    break;
                case (MpzObject m, MpzObject n):
                    if (m.Value != n.Value)
                    {
                        return false;
                    }
                    break;
                case (ArrayObject p, ArrayObject q):
                    if (p.Size != q.Size)
                    {
                        return false;
                    }
                    for (int i = 0; i < p.Size; i++)
                    {
                        if (!StructurallyEqual(p.Data[i], q.Data[i]))
                        {
                            return false;
                        }
                    }
                    break;
                case (ByteArrayObject p, ByteArrayObject q):
                    if (!p.Data.AsSpan(0, p.Size).SequenceEqual(q.Data.AsSpan(0, q.Size)))
                    {
                        return false;
                    }
                    break;
                default:
                    return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Scalar areas compared up to padding: objects read from files are padded to 8 bytes, objects the interpreter builds
    /// hold exactly the declared scalar bytes; padding is zero.
    /// </summary>
    private static bool ScalarsEqual(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
    {
        int n = Math.Min(a.Length, b.Length);
        return a[..n].SequenceEqual(b[..n]) && !a[n..].ContainsAnyExcept((byte)0) && !b[n..].ContainsAnyExcept((byte)0);
    }

    /// <summary>
    /// <c>expr_eq_fn</c>: structural equality of expressions, comparing the cached hashes first and remembering pairs
    /// already found equal (expressions are DAGs). With <c>compareBinderInfo</c> (<c>Expr.equal</c>) binder names,
    /// binder annotations and <c>letE</c>'s <c>nonDep</c> count; without (<c>Expr.eqv</c>) they are ignored.
    /// </summary>
    private sealed class ExprEq(bool compareBinderInfo)
    {
        private HashSet<(LeanObject, LeanObject)>? _equal;

        [ThreadStatic] private static Stack<(Value, Value)>? t_stack;

        public bool Equal(Value a, Value b)
        {
            if (ReferenceEquals(a.Obj, b.Obj) && (a.Obj is not null || a.Bits == b.Bits))
            {
                return true;
            }
            // one work stack per thread, reused: a fresh one per comparison spent most of its time growing
            Stack<(Value, Value)> stack = t_stack ??= new Stack<(Value, Value)>(64);
            stack.Clear();
            stack.Push((a, b));
            while (stack.Count > 0)
            {
                var (x, y) = stack.Pop();
                if (ReferenceEquals(x.Obj, y.Obj) && (x.Obj is not null || x.Bits == y.Bits))
                {
                    continue;
                }
                var c = x.As<CtorObject>();
                var d = y.As<CtorObject>();
                if (c.Tag != d.Tag || Hash(Data(x)) != Hash(Data(y)))
                {
                    return false;
                }
                if (c.Tag is App or Lam or ForallE or LetE or MData or Proj)
                {
                    _equal ??= new HashSet<(LeanObject, LeanObject)>(ReferencePairComparer.Instance);
                    if (!_equal.Add((c, d)))
                    {
                        continue; // already being compared (or found equal): if it differs, that comparison fails
                    }
                }
                switch (c.Tag)
                {
                    case BVar or FVar or MVar or Sort or Const or Lit:
                        for (int i = 0; i < c.Objs.Length; i++)
                        {
                            if (!StructurallyEqual(c.Objs[i], d.Objs[i]))
                            {
                                return false;
                            }
                        }
                        break;
                    case App:
                        stack.Push((c.Objs[1], d.Objs[1]));
                        stack.Push((c.Objs[0], d.Objs[0]));
                        break;
                    case Lam or ForallE:
                        if (compareBinderInfo && (!StructurallyEqual(c.Objs[0], d.Objs[0]) || c.Scalars![8] != d.Scalars![8]))
                        {
                            return false;
                        }
                        stack.Push((c.Objs[2], d.Objs[2]));
                        stack.Push((c.Objs[1], d.Objs[1]));
                        break;
                    case LetE:
                        // nonDep always counts (expr_eq_fn.cpp); the name only when binder information does
                        if (c.Scalars![8] != d.Scalars![8] || (compareBinderInfo && !StructurallyEqual(c.Objs[0], d.Objs[0])))
                        {
                            return false;
                        }
                        stack.Push((c.Objs[3], d.Objs[3]));
                        stack.Push((c.Objs[2], d.Objs[2]));
                        stack.Push((c.Objs[1], d.Objs[1]));
                        break;
                    case MData:
                        if (!StructurallyEqual(c.Objs[0], d.Objs[0]))
                        {
                            return false;
                        }
                        stack.Push((c.Objs[1], d.Objs[1]));
                        break;
                    case Proj:
                        if (!StructurallyEqual(c.Objs[0], d.Objs[0]) || !StructurallyEqual(c.Objs[1], d.Objs[1]))
                        {
                            return false;
                        }
                        stack.Push((c.Objs[2], d.Objs[2]));
                        break;
                    default:
                        throw new InvalidOperationException($"not an Expr: constructor {c.Tag}");
                }
            }
            return true;
        }
    }

    private sealed class ReferencePairComparer : IEqualityComparer<(LeanObject, LeanObject)>
    {
        public static readonly ReferencePairComparer Instance = new();

        public bool Equals((LeanObject, LeanObject) x, (LeanObject, LeanObject) y) => ReferenceEquals(x.Item1, y.Item1) && ReferenceEquals(x.Item2, y.Item2);

        public int GetHashCode((LeanObject, LeanObject) p) =>
            HashCode.Combine(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(p.Item1), System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(p.Item2));
    }
}
