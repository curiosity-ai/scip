using ScipSharp.Lean.Runtime.Compacted;
using ScipSharp.Tenet.Kernel;

namespace ScipSharp.Lean.Interpreter.IR;

/// <summary>
/// Reads <c>Lean.IR.Decl</c> values out of a compacted region (an <c>.ir</c> file). Layout, from Lean's object
/// representation: object fields in declaration order, then scalar fields; nullary constructors are boxed scalars;
/// single-field structures (<c>VarId</c>, <c>JoinPointId</c>, <c>ExternAttrData</c>) are stored as their field.
/// </summary>
public sealed class IrDecoder(IObjectGraph region)
{
    // sized for a module's declaration names (about one per 400 bytes of an .ir file), so indexing does not regrow it
    private readonly Dictionary<ulong, Name> _names = new(region is CompactedRegion c ? (int)Math.Min(c.Length / 400, 1 << 20) : 0);
    private readonly Dictionary<ulong, CtorInfo> _ctorInfos = new();
    private int _maxVar;
    private int _maxJp;

    /// <summary>The region decoded from (when decoding an <c>.ir</c> file).</summary>
    public CompactedRegion Region => (CompactedRegion)region;

    public Name DecodeName(ulong v)
    {
        if (CompactedRegion.IsScalar(v))
        {
            return Name.Anonymous;
        }
        if (_names.TryGetValue(v, out Name? n))
        {
            return n;
        }
        Name pre = DecodeName(region.Field(v, 0));
        ulong f = region.Field(v, 1);
        n = region.Tag(v) == 1 ? pre.Str(region.ReadString(f)) : pre.Num((ulong)region.Nat(f));
        _names[v] = n;
        return n;
    }

    /// <summary>The name of a declaration without decoding its body.</summary>
    public Name DeclName(ulong decl) => DecodeName(region.Field(decl, 0));

    public Decl DecodeDecl(ulong d)
    {
        Name name = DeclName(d);
        Param[] ps = Params(region.Field(d, 1));
        IrType ty = Type(region.Field(d, 2));
        if (region.Tag(d) == 1)
        {
            var entries = new List<ExternEntry>();
            for (ulong l = region.Field(d, 3); !CompactedRegion.IsScalar(l); l = region.Field(l, 1))
            {
                ulong e = region.Field(l, 0);
                var kind = (ExternEntryKind)region.Tag(e);
                string backend = DecodeName(region.Field(e, 0)).ToString();
                string? text = kind is ExternEntryKind.Inline or ExternEntryKind.Standard ? region.ReadString(region.Field(e, 1)) : null;
                entries.Add(new ExternEntry(kind, backend, text));
            }
            return new ExternDecl(name, ps, ty, entries);
        }
        _maxVar = ps.Length == 0 ? 0 : ps.Max(p => p.X);
        _maxJp = 0;
        FnBody body = Body(region.Field(d, 3));
        return new FDecl(name, ps, ty, body, _maxVar, _maxJp);
    }

    private int Var(ulong v)
    {
        int x = (int)CompactedRegion.Unbox(v);
        if (x > _maxVar)
        {
            _maxVar = x;
        }
        return x;
    }

    private static int Index(ulong v) => (int)CompactedRegion.Unbox(v);

    private int Arg(ulong v) => CompactedRegion.IsScalar(v) ? -1 : Var(region.Field(v, 0));

    private int[] Args(ulong arr)
    {
        long n = region.ArraySize(arr);
        var r = new int[n];
        for (long i = 0; i < n; i++)
        {
            r[i] = Arg(region.ArrayElement(arr, i));
        }
        return r;
    }

    private IrType Type(ulong v) => CompactedRegion.IsScalar(v) ? (IrType)CompactedRegion.Unbox(v) : (IrType)region.Tag(v);

    private Param[] Params(ulong arr)
    {
        long n = region.ArraySize(arr);
        var r = new Param[n];
        for (long i = 0; i < n; i++)
        {
            ulong p = region.ArrayElement(arr, i);
            r[i] = new Param(Var(region.Field(p, 0)), region.ScalarU8(p, 0) != 0, Type(region.Field(p, 1)));
        }
        return r;
    }

    private CtorInfo Ctor(ulong v)
    {
        if (_ctorInfos.TryGetValue(v, out CtorInfo? c))
        {
            return c;
        }
        c = new CtorInfo(DecodeName(region.Field(v, 0)), Index(region.Field(v, 1)), Index(region.Field(v, 2)), Index(region.Field(v, 3)), Index(region.Field(v, 4)));
        _ctorInfos[v] = c;
        return c;
    }

    private IrExpr Expr(ulong e)
    {
        ulong F(int i) => region.Field(e, i);
        return region.Tag(e) switch
        {
            0 => new CtorExpr(Ctor(F(0)), Args(F(1))),
            1 => new ResetExpr(Index(F(0)), Var(F(1))),
            2 => new ReuseExpr(Var(F(0)), Ctor(F(1)), region.ScalarU8(e, 0) != 0, Args(F(2))),
            3 => new ProjExpr(Index(F(0)), Var(F(1))),
            4 => new UProjExpr(Index(F(0)), Var(F(1))),
            5 => new SProjExpr(Index(F(0)), Index(F(1)), Var(F(2))),
            6 => new FapExpr(DecodeName(F(0)), Args(F(1))),
            7 => new PapExpr(DecodeName(F(0)), Args(F(1))),
            8 => new ApExpr(Var(F(0)), Args(F(1))),
            9 => new BoxExpr(Type(F(0)), Var(F(1))),
            10 => new UnboxExpr(Var(F(0))),
            11 => new LitExpr(Lit(F(0))),
            12 => new IsSharedExpr(Var(F(0))),
            int t => throw new CompactedFormatException(region.Path, $"unknown IR Expr tag {t}"),
        };
    }

    private LitVal Lit(ulong v) => region.Tag(v) == 0
        ? new NumLit(region.Nat(region.Field(v, 0)))
        : new StrLit(region.ReadString(region.Field(v, 0)), region.StringBytes(region.Field(v, 0)));

    private FnBody Body(ulong b)
    {
        if (CompactedRegion.IsScalar(b))
        {
            return UnreachableBody.Instance;
        }
        ulong F(int i) => region.Field(b, i);
        switch (region.Tag(b))
        {
            case 0:
                return new VDecl(Var(F(0)), Type(F(1)), Expr(F(2)), Body(F(3)));
            case 1:
                {
                    int j = Index(F(0));
                    _maxJp = Math.Max(_maxJp, j);
                    return new JDecl(j, Params(F(1)), Body(F(2)), Body(F(3)));
                }
            case 2:
                return new SetBody(Var(F(0)), Index(F(1)), Arg(F(2)), Body(F(3)));
            case 3:
                return new SetTagBody(Var(F(0)), Index(F(1)), Body(F(2)));
            case 4:
                return new USetBody(Var(F(0)), Index(F(1)), Var(F(2)), Body(F(3)));
            case 5:
                return new SSetBody(Var(F(0)), Index(F(1)), Index(F(2)), Var(F(3)), Type(F(4)), Body(F(5)));
            case 6:
                return new IncBody(Var(F(0)), Index(F(1)), region.ScalarU8(b, 0) != 0, region.ScalarU8(b, 1) != 0, Body(F(2)));
            case 7:
                return new DecBody(Var(F(0)), Index(F(1)), region.ScalarU8(b, 0) != 0, region.ScalarU8(b, 1) != 0, Body(F(2)));
            case 8:
                return new DelBody(Var(F(0)), Body(F(1)));
            case 9:
                {
                    ulong arr = F(3);
                    long n = region.ArraySize(arr);
                    var alts = new Alt[n];
                    for (long i = 0; i < n; i++)
                    {
                        ulong a = region.ArrayElement(arr, i);
                        alts[i] = region.Tag(a) == 0
                            ? new Alt(Ctor(region.Field(a, 0)), Body(region.Field(a, 1)))
                            : new Alt(null, Body(region.Field(a, 0)));
                    }
                    return new CaseBody(DecodeName(F(0)), Var(F(1)), Type(F(2)), alts);
                }
            case 10:
                return new RetBody(Arg(F(0)));
            case 11:
                return new JmpBody(Index(F(0)), Args(F(1)));
            case 12:
                return UnreachableBody.Instance;
            default:
                throw new CompactedFormatException(region.Path, $"unknown IR FnBody tag {region.Tag(b)}");
        }
    }
}
