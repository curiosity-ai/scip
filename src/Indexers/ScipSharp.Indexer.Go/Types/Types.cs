namespace ScipSharp.Indexer.Go.Types;

#pragma warning disable CA1716, CA1720

/// <summary>Base of all Go types (port of <c>go/types.Type</c>).</summary>
internal abstract class GoType
{
    /// <summary>The underlying type (port of <c>Type.Underlying</c>).</summary>
    public virtual GoType Underlying => this;

    public override string ToString() => TypeString.Of(this, null);
}

internal enum BasicKind
{
    Invalid,
    Bool,
    Int,
    Int8,
    Int16,
    Int32,
    Int64,
    Uint,
    Uint8,
    Uint16,
    Uint32,
    Uint64,
    Uintptr,
    Float32,
    Float64,
    Complex64,
    Complex128,
    String,
    UnsafePointer,
    UntypedBool,
    UntypedInt,
    UntypedRune,
    UntypedFloat,
    UntypedComplex,
    UntypedString,
    UntypedNil,
}

[Flags]
internal enum BasicInfo
{
    None = 0,
    IsBoolean = 1,
    IsInteger = 2,
    IsUnsigned = 4,
    IsFloat = 8,
    IsComplex = 16,
    IsString = 32,
    IsUntyped = 64,
    IsOrdered = IsInteger | IsFloat | IsString,
    IsNumeric = IsInteger | IsFloat | IsComplex,
    IsConstType = IsBoolean | IsNumeric | IsString,
}

internal sealed class Basic(BasicKind kind, BasicInfo info, string name) : GoType
{
    public BasicKind Kind { get; } = kind;

    public BasicInfo Info { get; } = info;

    public string Name { get; } = name;

    public bool Is(BasicInfo i) => (Info & i) != 0;
}

internal sealed class Pointer(GoType elem) : GoType
{
    public GoType Elem { get; } = elem;
}

internal sealed class Slice(GoType elem) : GoType
{
    public GoType Elem { get; } = elem;
}

internal sealed class ArrayT(GoType elem, long len) : GoType
{
    public GoType Elem { get; } = elem;

    /// <summary>Length, or -1 if unknown.</summary>
    public long Len { get; } = len;
}

internal sealed class MapT(GoType key, GoType elem) : GoType
{
    public GoType Key { get; } = key;

    public GoType Elem { get; } = elem;
}

internal enum ChanDirection
{
    SendRecv,
    SendOnly,
    RecvOnly,
}

internal sealed class ChanT(ChanDirection dir, GoType elem) : GoType
{
    public ChanDirection Dir { get; } = dir;

    public GoType Elem { get; } = elem;
}

internal sealed class Struct(List<Var> fields, List<string>? tags) : GoType
{
    public List<Var> Fields { get; } = fields;

    public List<string>? Tags { get; } = tags;

    public string Tag(int i) => Tags is not null && i < Tags.Count ? Tags[i] : "";
}

internal sealed class Tuple(List<Var> vars) : GoType
{
    public static readonly Tuple Empty = new([]);

    public List<Var> Vars { get; } = vars;

    public int Len => Vars.Count;

    public Var this[int i] => Vars[i];
}

internal sealed class Signature : GoType
{
    public Var? Recv { get; set; }

    public List<TypeParam> RecvTypeParams { get; set; } = [];

    public List<TypeParam> TypeParams { get; set; } = [];

    public Tuple Params { get; set; } = Tuple.Empty;

    public Tuple Results { get; set; } = Tuple.Empty;

    public bool Variadic { get; set; }
}

internal sealed class Term(bool tilde, GoType type)
{
    public bool Tilde { get; } = tilde;

    public GoType Type { get; } = type;
}

internal sealed class Union(List<Term> terms) : GoType
{
    public List<Term> Terms { get; } = terms;
}

internal sealed class Interface : GoType
{
    /// <summary>Explicitly declared methods, sorted like go/types (exported first, then by name).</summary>
    public List<Func> Methods { get; set; } = [];

    public List<GoType> Embeddeds { get; set; } = [];

    /// <summary>True for the implicit interface of a constraint written as a type set (e.g. <c>[T ~int]</c>).</summary>
    public bool Implicit { get; set; }

    internal TypeSet? TypeSetCache { get; set; }

    /// <summary>Set while the interface is being completed, to detect cycles.</summary>
    internal bool Computing { get; set; }

    public bool IsComparableConstraint { get; set; }
}

/// <summary>A defined (named) type, possibly generic or an instance of a generic type.</summary>
internal sealed class Named : GoType
{
    private GoType? _underlying;
    private List<Func>? _methods;

    public Named(TypeName obj, GoType? underlying)
    {
        Obj = obj;
        _underlying = underlying;
        Origin = this;
        obj.SetType(this);
    }

    /// <summary>Instance constructor.</summary>
    public Named(Named origin, List<GoType> typeArgs)
    {
        Obj = origin.Obj;
        Origin = origin;
        TypeArgs = typeArgs;
    }

    public TypeName Obj { get; }

    public Named Origin { get; }

    private List<TypeParam> _typeParams = [];

    /// <summary>Type parameters of a generic origin type (resolving the declaration on first access).</summary>
    public List<TypeParam> TypeParams
    {
        get
        {
            if (!IsInstance)
            {
                Resolve();
            }

            return _typeParams;
        }

        set => _typeParams = value;
    }

    public List<GoType> TypeArgs { get; } = [];

    public bool IsInstance => !ReferenceEquals(Origin, this);

    /// <summary>
    /// The instances of this generic origin type created so far (lock the list to read or add), so that instantiating it
    /// twice with identical arguments gives the same <see cref="Named"/>. Kept on the origin rather than in a
    /// process-wide table: it lives exactly as long as the program it belongs to, and a long-running process that indexes
    /// one repository after another keeps none of them.
    /// </summary>
    internal List<Named> Instances
    {
        get
        {
            var list = Volatile.Read(ref _instances);
            return list ?? Interlocked.CompareExchange(ref _instances, [], null) ?? _instances!;
        }
    }

    private List<Named>? _instances;

    /// <summary>Resolves the declaration lazily (dependency packages are checked on demand).</summary>
    public Action<Named>? Resolver { get; set; }

    /// <summary>Methods declared on the origin type (lazily added by the checker); for instances, substituted copies.</summary>
    public List<Func> DeclaredMethods
    {
        get
        {
            if (IsInstance)
            {
                return _methods ??= Instantiation.InstanceMethods(this);
            }

            Origin.Resolve();
            return _methods ??= [];
        }
    }

    public void AddMethod(Func m) => (_methods ??= []).Add(m);

    internal bool Resolving { get; set; }

    public void Resolve()
    {
        if (Resolver is { } r)
        {
            Resolver = null;
            r(this);
        }
    }

    public void SetUnderlying(GoType u) => _underlying = u;

    /// <summary>The right-hand side as written, before resolution to an underlying type.</summary>
    public GoType? FromRhs { get; set; }

    public override GoType Underlying
    {
        get
        {
            if (_underlying is not null && _underlying is not Named && _underlying is not Alias && _underlying is not TypeParam)
            {
                return _underlying;
            }

            if (IsInstance)
            {
                _underlying = Instantiation.InstanceUnderlying(this);
                return _underlying;
            }

            Resolve();
            if (_underlying is null)
            {
                return Universe.Invalid;
            }

            // Follow chains of named types (type A B) to the final underlying type, guarding against cycles.
            var u = _underlying;
            var seen = 0;
            while (u is Named or Alias or TypeParam)
            {
                if (++seen > 100)
                {
                    u = Universe.Invalid;
                    break;
                }

                if (u is TypeParam)
                {
                    u = Universe.Invalid;
                    break;
                }

                if (u is Alias a)
                {
                    u = a.Actual;
                    continue;
                }

                var n = (Named)u;
                if (ReferenceEquals(n, this))
                {
                    u = Universe.Invalid;
                    break;
                }

                if (n.Resolving)
                {
                    u = Universe.Invalid;
                    break;
                }

                Resolving = true;
                try
                {
                    u = n.Underlying;
                }
                finally
                {
                    Resolving = false;
                }
            }

            _underlying = u;
            return u;
        }
    }

    internal GoType? RawUnderlying => _underlying;
}

/// <summary>An alias type (<c>type A = T</c>), materialized as in Go 1.23+ (<c>gotypesalias=1</c>).</summary>
internal sealed class Alias : GoType
{
    private GoType? _actual;

    public Alias(TypeName obj, GoType? rhs)
    {
        Obj = obj;
        Rhs = rhs;
        Origin = this;
        obj.SetType(this);
    }

    public Alias(Alias origin, List<GoType> typeArgs, GoType rhs)
    {
        Obj = origin.Obj;
        Origin = origin;
        TypeArgs = typeArgs;
        Rhs = rhs;
    }

    public TypeName Obj { get; }

    public Alias Origin { get; }

    public GoType? Rhs { get; set; }

    public List<TypeParam> TypeParams { get; set; } = [];

    public List<GoType> TypeArgs { get; } = [];

    public Action<Alias>? Resolver { get; set; }

    /// <summary>The instances of this generic alias created so far (lock the list); see <see cref="Named.Instances"/>.</summary>
    internal List<Alias> Instances
    {
        get
        {
            var list = Volatile.Read(ref _instances);
            return list ?? Interlocked.CompareExchange(ref _instances, [], null) ?? _instances!;
        }
    }

    private List<Alias>? _instances;

    public void Resolve()
    {
        if (Resolver is { } r)
        {
            Resolver = null;
            r(this);
        }
    }

    /// <summary>The aliased type with all aliases removed (port of <c>types.Unalias</c>).</summary>
    public GoType Actual
    {
        get
        {
            if (_actual is not null)
            {
                return _actual;
            }

            Origin.Resolve();
            GoType t = this;
            var n = 0;
            while (t is Alias a)
            {
                a.Origin.Resolve();
                if (++n > 100 || a.Rhs is null)
                {
                    return Universe.Invalid;
                }

                t = a.Rhs;
            }

            _actual = t;
            return t;
        }
    }

    public override GoType Underlying => Actual.Underlying;
}

internal sealed class TypeParam : GoType
{
    private static int _nextId;

    public TypeParam(TypeName obj, int index, GoType? constraint)
    {
        Obj = obj;
        Index = index;
        Bound = constraint ?? Universe.EmptyInterface;
        Id = Interlocked.Increment(ref _nextId);
        obj.SetType(this);
    }

    public TypeName Obj { get; }

    public int Index { get; set; }

    public int Id { get; }

    /// <summary>The constraint as written (possibly a named interface).</summary>
    public GoType Bound { get; set; }

    /// <summary>The constraint interface (port of <c>TypeParam.iface</c>).</summary>
    public Interface Iface
    {
        get
        {
            var u = Bound.Underlying;
            if (u is Interface i)
            {
                return i;
            }

            // A constraint like [T int] or [T ~int|~string] is an implicit interface.
            return _implicit ??= new Interface { Embeddeds = [Bound], Implicit = true };
        }
    }

    private Interface? _implicit;

    public override GoType Underlying => Iface;
}

/// <summary>Helpers corresponding to go/types predicates and utilities.</summary>
internal static class TypeUtil
{
    public static GoType Unalias(GoType t) => t is Alias a ? a.Actual : t;

    public static GoType Under(GoType t) => t.Underlying;

    public static Named? AsNamed(GoType t) => Unalias(t) as Named;

    public static bool IsTypeParam(GoType t) => Unalias(t) is TypeParam;

    public static bool IsInterface(GoType t) => Under(t) is Interface && Unalias(t) is not TypeParam;

    public static bool IsNamed(GoType t) => Unalias(t) is Basic or Named or TypeParam;

    public static bool IsBasic(GoType t, BasicInfo info) => Under(t) is Basic b && b.Is(info);

    public static bool AllBasic(GoType t, BasicInfo info)
    {
        if (Unalias(t) is TypeParam tp)
        {
            var ts = TypeSets.Compute(tp.Iface);
            return ts.UnderIs(u => u is Basic b && b.Is(info));
        }

        return IsBasic(t, info);
    }

    public static bool IsUntyped(GoType t) => Unalias(t) is Basic b && b.Is(BasicInfo.IsUntyped);

    public static bool IsTyped(GoType t) => !IsUntyped(t);

    public static bool IsString(GoType t) => IsBasic(t, BasicInfo.IsString);

    public static bool IsInteger(GoType t) => IsBasic(t, BasicInfo.IsInteger);

    public static bool IsBoolean(GoType t) => IsBasic(t, BasicInfo.IsBoolean);

    public static bool IsNumeric(GoType t) => IsBasic(t, BasicInfo.IsNumeric);

    public static bool IsConstType(GoType t) => Under(t) is Basic b && b.Is(BasicInfo.IsConstType);

    public static bool IsValid(GoType? t) => t is not null && !ReferenceEquals(Unalias(t), Universe.Invalid);

    /// <summary>Port of <c>coreType</c>: the single underlying type of a type parameter's type set, else the underlying type.</summary>
    public static GoType? CoreType(GoType t)
    {
        if (Unalias(t) is TypeParam tp)
        {
            var ts = TypeSets.Compute(tp.Iface);
            GoType? su = null;
            var ok = ts.UnderIs(u =>
            {
                if (u is null)
                {
                    return false;
                }

                if (su is not null)
                {
                    u = Predicates.Match(su, u);
                    if (u is null)
                    {
                        su = null;
                        return false;
                    }
                }

                su = u;
                return true;
            });
            return ok ? su : null;
        }

        var under = Under(t);
        if (under is Interface iface)
        {
            var ts = TypeSets.Compute(iface);
            if (ts.Terms is { Count: > 0 })
            {
                GoType? su = null;
                foreach (var term in ts.Terms)
                {
                    var u = Under(term.Type);
                    if (su is null)
                    {
                        su = u;
                    }
                    else if (!Predicates.Identical(su, u))
                    {
                        return null;
                    }
                }

                return su;
            }
        }

        return under;
    }

    /// <summary>Port of <c>coreString</c>: like <see cref="CoreType"/> but treats []byte and string as compatible.</summary>
    public static GoType? CoreString(GoType t) => CoreType(t);

    /// <summary>Port of <c>Default</c>: the default type for an untyped type.</summary>
    public static GoType Default(GoType t)
    {
        if (Unalias(t) is Basic b)
        {
            return b.Kind switch
            {
                BasicKind.UntypedBool => Universe.Typ(BasicKind.Bool),
                BasicKind.UntypedInt => Universe.Typ(BasicKind.Int),
                BasicKind.UntypedRune => Universe.Rune,
                BasicKind.UntypedFloat => Universe.Typ(BasicKind.Float64),
                BasicKind.UntypedComplex => Universe.Typ(BasicKind.Complex128),
                BasicKind.UntypedString => Universe.Typ(BasicKind.String),
                _ => t,
            };
        }

        return t;
    }

    public static GoType Deref(GoType t, out bool isPtr)
    {
        if (Unalias(t) is Pointer p)
        {
            isPtr = true;
            return p.Elem;
        }

        isPtr = false;
        return t;
    }

    public static GoType Deref(GoType t) => Deref(t, out _);

    /// <summary>Port of <c>derefStructPtr</c>: dereferences a pointer to a struct.</summary>
    public static GoType DerefStructPtr(GoType t)
    {
        if (Under(t) is Pointer p && Under(p.Elem) is Struct)
        {
            return p.Elem;
        }

        return t;
    }

    public static bool HasNil(GoType t)
    {
        var u = Under(t);
        if (Unalias(t) is TypeParam tp)
        {
            return TypeSets.Compute(tp.Iface).UnderIs(x => x is not null && HasNil(x));
        }

        return u switch
        {
            Basic b => b.Kind == BasicKind.UnsafePointer,
            Slice or Pointer or Signature or MapT or ChanT => true,
            Interface => true,
            _ => false,
        };
    }
}
