namespace ScipSharp.Indexer.Go.Types;

/// <summary>The universe scope with Go's predeclared objects (port of <c>go/types/universe.go</c>).</summary>
internal static class Universe
{
    private static readonly Basic[] Basics =
    [
        new(BasicKind.Invalid, BasicInfo.None, "invalid type"),
        new(BasicKind.Bool, BasicInfo.IsBoolean, "bool"),
        new(BasicKind.Int, BasicInfo.IsInteger, "int"),
        new(BasicKind.Int8, BasicInfo.IsInteger, "int8"),
        new(BasicKind.Int16, BasicInfo.IsInteger, "int16"),
        new(BasicKind.Int32, BasicInfo.IsInteger, "int32"),
        new(BasicKind.Int64, BasicInfo.IsInteger, "int64"),
        new(BasicKind.Uint, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uint"),
        new(BasicKind.Uint8, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uint8"),
        new(BasicKind.Uint16, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uint16"),
        new(BasicKind.Uint32, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uint32"),
        new(BasicKind.Uint64, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uint64"),
        new(BasicKind.Uintptr, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "uintptr"),
        new(BasicKind.Float32, BasicInfo.IsFloat, "float32"),
        new(BasicKind.Float64, BasicInfo.IsFloat, "float64"),
        new(BasicKind.Complex64, BasicInfo.IsComplex, "complex64"),
        new(BasicKind.Complex128, BasicInfo.IsComplex, "complex128"),
        new(BasicKind.String, BasicInfo.IsString, "string"),
        new(BasicKind.UnsafePointer, BasicInfo.None, "Pointer"),
        new(BasicKind.UntypedBool, BasicInfo.IsBoolean | BasicInfo.IsUntyped, "untyped bool"),
        new(BasicKind.UntypedInt, BasicInfo.IsInteger | BasicInfo.IsUntyped, "untyped int"),
        new(BasicKind.UntypedRune, BasicInfo.IsInteger | BasicInfo.IsUntyped, "untyped rune"),
        new(BasicKind.UntypedFloat, BasicInfo.IsFloat | BasicInfo.IsUntyped, "untyped float"),
        new(BasicKind.UntypedComplex, BasicInfo.IsComplex | BasicInfo.IsUntyped, "untyped complex"),
        new(BasicKind.UntypedString, BasicInfo.IsString | BasicInfo.IsUntyped, "untyped string"),
        new(BasicKind.UntypedNil, BasicInfo.IsUntyped, "untyped nil"),
    ];

    public static readonly Basic Byte = new(BasicKind.Uint8, BasicInfo.IsInteger | BasicInfo.IsUnsigned, "byte");

    public static readonly Basic Rune = new(BasicKind.Int32, BasicInfo.IsInteger, "rune");

    public static Basic Typ(BasicKind k) => Basics[(int)k];

    public static Basic Invalid => Basics[0];

    public static readonly Scope Scope = new(null, 0, 0, false);

    /// <summary>The empty interface that <c>any</c> denotes (pointer identity matters for printing).</summary>
    public static readonly Interface EmptyInterface = new();

    public static readonly TypeName AnyObj;

    public static readonly TypeName ErrorObj;

    public static readonly Named ErrorType;

    public static readonly TypeName ComparableObj;

    public static readonly Named ComparableType;

    public static readonly Package Unsafe;

    public static readonly GoObject Iota;

    public static readonly GoObject NilObj;

    static Universe()
    {
        foreach (var b in Basics)
        {
            if (b.Kind is BasicKind.Invalid or BasicKind.UnsafePointer || b.Is(BasicInfo.IsUntyped))
            {
                continue;
            }

            Def(new TypeName(0, null, b.Name, b));
        }

        Def(new TypeName(0, null, "byte", Byte));
        Def(new TypeName(0, null, "rune", Rune));

        AnyObj = new TypeName(0, null, "any", null);
        _ = new Alias(AnyObj, EmptyInterface);
        Def(AnyObj);

        ErrorObj = new TypeName(0, null, "error", null);
        ErrorType = new Named(ErrorObj, null);
        var errSig = new Signature { Results = new Tuple([new Var(0, null, "", Typ(BasicKind.String))]) };
        var errorMethod = new Func(0, null, "Error", errSig);
        var errIface = new Interface { Methods = [errorMethod] };
        errSig.Recv = new Var(0, null, "", ErrorType);
        ErrorType.SetUnderlying(errIface);
        Def(ErrorObj);

        ComparableObj = new TypeName(0, null, "comparable", null);
        ComparableType = new Named(ComparableObj, null);
        ComparableType.SetUnderlying(new Interface { IsComparableConstraint = true });
        Def(ComparableObj);

        Def(new Const(0, null, "true", Typ(BasicKind.UntypedBool), ConstValue.MakeBool(true)));
        Def(new Const(0, null, "false", Typ(BasicKind.UntypedBool), ConstValue.MakeBool(false)));
        Iota = new Const(0, null, "iota", Typ(BasicKind.UntypedInt), ConstValue.MakeInt(0));
        Def(Iota);
        NilObj = new Nil();
        Def(NilObj);

        (string, BuiltinId)[] builtins =
        [
            ("append", BuiltinId.Append), ("cap", BuiltinId.Cap), ("clear", BuiltinId.Clear), ("close", BuiltinId.Close),
            ("complex", BuiltinId.Complex), ("copy", BuiltinId.Copy), ("delete", BuiltinId.Delete), ("imag", BuiltinId.Imag),
            ("len", BuiltinId.Len), ("make", BuiltinId.Make), ("max", BuiltinId.Max), ("min", BuiltinId.Min), ("new", BuiltinId.New),
            ("panic", BuiltinId.Panic), ("print", BuiltinId.Print), ("println", BuiltinId.Println), ("real", BuiltinId.Real),
            ("recover", BuiltinId.Recover),
        ];
        foreach (var (n, id) in builtins)
        {
            Def(new Builtin(n, id));
        }

        Unsafe = new Package("unsafe", "unsafe");
        var ptrObj = new TypeName(0, Unsafe, "Pointer", Typ(BasicKind.UnsafePointer));
        Unsafe.Scope.Insert(ptrObj);
        (string, BuiltinId)[] unsafeBuiltins =
        [
            ("Add", BuiltinId.Add), ("Alignof", BuiltinId.Alignof), ("Offsetof", BuiltinId.Offsetof), ("Sizeof", BuiltinId.Sizeof),
            ("Slice", BuiltinId.Slice), ("SliceData", BuiltinId.SliceData), ("String", BuiltinId.String), ("StringData", BuiltinId.StringData),
        ];
        foreach (var (n, id) in unsafeBuiltins)
        {
            Unsafe.Scope.Insert(new Builtin(n, id, Unsafe));
        }
    }

    public static TypeName UnsafePointerObj => (TypeName)Unsafe.Scope.Lookup("Pointer")!;

    private static void Def(GoObject obj) => Scope.Insert(obj);

    public static GoObject? Lookup(string name) => Scope.Lookup(name);
}
