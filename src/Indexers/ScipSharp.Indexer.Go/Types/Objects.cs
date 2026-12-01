using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

#pragma warning disable CA1716

/// <summary>A named language entity (port of <c>go/types.Object</c>).</summary>
internal abstract class GoObject(int pos, Package? pkg, string name, GoType? type)
{
    private GoType? _type = type;

    public int Pos { get; } = pos;

    public Package? Pkg { get; } = pkg;

    public string Name { get; } = name;

    public Scope? Parent { get; set; }

    /// <summary>Position from which the object is visible in its scope (port of <c>scopePos</c>).</summary>
    public int ScopePos { get; set; }

    /// <summary>Called when the type is requested before the object was type-checked (package-level objects).</summary>
    public Action<GoObject>? Resolver { get; set; }

    public GoType Type
    {
        get
        {
            if (_type is null && Resolver is { } r)
            {
                Resolver = null;
                r(this);
            }

            return _type ?? Universe.Invalid;
        }
    }

    public GoType? RawType => _type;

    public void SetType(GoType t) => _type = t;

    public bool Exported => IsExported(Name);

    public static bool IsExported(string name) =>
        name.Length > 0 && System.Text.Rune.TryGetRuneAt(name, 0, out var r) && System.Text.Rune.IsUpper(r);

    /// <summary>Port of <c>Object.Id</c>: the name, qualified by the package path if unexported.</summary>
    public string Id => MakeId(Pkg, Name);

    public static string MakeId(Package? pkg, string name)
    {
        if (IsExported(name))
        {
            return name;
        }

        var path = pkg is null || pkg.Path.Length == 0 ? "_" : pkg.Path;
        return path + "." + name;
    }

    public bool SameId(Package? pkg, string name)
    {
        if (name != Name)
        {
            return false;
        }

        if (IsExported(name))
        {
            return true;
        }

        if (pkg is null || Pkg is null)
        {
            return ReferenceEquals(pkg, Pkg);
        }

        return pkg.Path == Pkg.Path;
    }

    public override string ToString() => TypeString.ObjectString(this, null);
}

internal sealed class PkgName(int pos, Package? pkg, string name, Package imported) : GoObject(pos, pkg, name, Universe.Invalid)
{
    public Package Imported { get; } = imported;

    public bool Used { get; set; }
}

internal sealed class Const(int pos, Package? pkg, string name, GoType? type, ConstValue? val) : GoObject(pos, pkg, name, type)
{
    public ConstValue? Val { get; set; } = val;
}

internal sealed class TypeName(int pos, Package? pkg, string name, GoType? type) : GoObject(pos, pkg, name, type)
{
    /// <summary>Port of <c>TypeName.IsAlias</c>.</summary>
    public bool IsAlias
    {
        get
        {
            var t = RawType;
            switch (t)
            {
                case null:
                    return false;
                case Alias:
                    return true;
                case Basic b:
                    // byte/rune and unsafe.Pointer-like special cases.
                    if (ReferenceEquals(Pkg, Universe.Unsafe))
                    {
                        return false;
                    }

                    return Pkg is not null || Name != b.Name || ReferenceEquals(b, Universe.Byte) || ReferenceEquals(b, Universe.Rune);
                case Named n:
                    return !ReferenceEquals(n.Obj, this);
                case TypeParam tp:
                    return !ReferenceEquals(tp.Obj, this);
                default:
                    return true;
            }
        }
    }

    /// <summary>Set for alias declarations (<c>type A = T</c>) before their type is known.</summary>
    public bool DeclaredAsAlias { get; set; }
}

internal sealed class Var(int pos, Package? pkg, string name, GoType? type) : GoObject(pos, pkg, name, type)
{
    public bool IsField { get; init; }

    public bool Embedded { get; init; }

    public bool IsParam { get; init; }

    private Var? _origin;

    /// <summary>The generic field or parameter this one was substituted from (port of <c>Var.Origin</c>).</summary>
    public Var Origin
    {
        get => _origin ?? this;
        set => _origin = value;
    }

    /// <summary>The struct type that declares this field (for fields of named structs).</summary>
    public Struct? OwnerStruct { get; set; }
}

internal sealed class Func(int pos, Package? pkg, string name, Signature? sig) : GoObject(pos, pkg, name, sig)
{
    private Func? _origin;

    public Func Origin
    {
        get => _origin ?? this;
        set => _origin = value;
    }

    public Signature? Sig => Type as Signature;

    /// <summary>Whether the method has a pointer receiver, known from syntax before the signature is checked.</summary>
    public bool HasPtrRecv { get; set; }

    /// <summary>For interface methods: the interface type declaring it (as in go/types, the receiver type).</summary>
    public FuncDecl? Decl { get; set; }
}

internal sealed class Label(int pos, Package? pkg, string name) : GoObject(pos, pkg, name, Universe.Invalid)
{
    public bool Used { get; set; }
}

internal enum BuiltinId
{
    Append,
    Cap,
    Clear,
    Close,
    Complex,
    Copy,
    Delete,
    Imag,
    Len,
    Make,
    Max,
    Min,
    New,
    Panic,
    Print,
    Println,
    Real,
    Recover,
    Add,
    Alignof,
    Offsetof,
    Sizeof,
    Slice,
    SliceData,
    String,
    StringData,
    Assert,
    Trace,
}

internal sealed class Builtin(string name, BuiltinId id, Package? pkg = null) : GoObject(0, pkg, name, Universe.Invalid)
{
    public BuiltinId BuiltinId { get; } = id;
}

internal sealed class Nil() : GoObject(0, null, "nil", Universe.Typ(BasicKind.UntypedNil));

/// <summary>A Go package being or having been type-checked.</summary>
internal sealed class Package(string path, string name)
{
    public string Path { get; } = path;

    public string Name { get; set; } = name;

    public Scope Scope { get; } = new(Universe.Scope, 0, 0, false);

    public List<Package> Imports { get; } = [];

    /// <summary>True when the package's sources could not be found: lookups create placeholder objects.</summary>
    public bool Fake { get; set; }

    public override string ToString() => $"package {Name} (\"{Path}\")";
}

/// <summary>A lexical scope (port of <c>go/types.Scope</c>).</summary>
internal sealed class Scope(Scope? parent, int pos, int end, bool isFunc)
{
    private Dictionary<string, GoObject>? _elems;
    private List<string>? _order;

    public Scope? Parent { get; } = parent;

    public int Pos { get; } = pos;

    public int End { get; } = end;

    public bool IsFunc { get; } = isFunc;

    public GoObject? Lookup(string name) => _elems is not null && _elems.TryGetValue(name, out var o) ? o : null;

    /// <summary>Inserts <paramref name="obj"/> unless an object with the same name exists; returns the existing object.</summary>
    public GoObject? Insert(GoObject obj)
    {
        _elems ??= new Dictionary<string, GoObject>(StringComparer.Ordinal);
        if (_elems.TryGetValue(obj.Name, out var alt))
        {
            return alt;
        }

        _elems[obj.Name] = obj;
        (_order ??= []).Add(obj.Name);
        obj.Parent ??= this;
        return null;
    }

    /// <summary>Names in insertion order.</summary>
    public IReadOnlyList<string> NamesInOrder => _order ?? (IReadOnlyList<string>)[];

    /// <summary>Sorted names (port of <c>Scope.Names</c>).</summary>
    public List<string> Names()
    {
        var names = new List<string>(NamesInOrder);
        names.Sort(StringComparer.Ordinal);
        return names;
    }

    public (Scope? Scope, GoObject? Obj) LookupParent(string name, int pos)
    {
        for (var s = this; s is not null; s = s.Parent)
        {
            var obj = s.Lookup(name);
            if (obj is not null && (pos == 0 || obj.ScopePos <= pos))
            {
                return (s, obj);
            }
        }

        return (null, null);
    }
}
