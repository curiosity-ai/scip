using ScipSharp.Indexer.Delphi.Syntax;

namespace ScipSharp.Indexer.Delphi.Semantics;

/// <summary>
/// Occurrence roles (<see cref="Occurrence.OccurrenceRoles"/>) and data access (<see cref="SymbolRole.ReadAccess"/> /
/// <see cref="SymbolRole.WriteAccess"/>) of the names of a designator chain. A data reference is recorded as read and the place the
/// chain ends in corrects that (an assignment target is written, <c>@x</c> or a <c>var</c> argument has no access); a routine named
/// without an argument list is a call only where the tokens around the chain say so (see README, "Occurrence roles"). The rules are
/// the Pascal indexer's.
/// </summary>
internal sealed partial class Walker
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    /// <summary>The intrinsic System types that are plain values (an aliased intrinsic cannot be told apart by its kind).</summary>
    private static readonly HashSet<string> SystemValueTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "string", "Integer", "Cardinal", "ShortInt", "SmallInt", "LongInt", "Int8", "Int16", "Int32", "Int64", "UInt8", "UInt16", "UInt32",
        "UInt64", "Byte", "Word", "LongWord", "FixedInt", "FixedUInt", "NativeInt", "NativeUInt", "IntPtr", "UIntPtr", "Boolean", "ByteBool",
        "WordBool", "LongBool", "Char", "AnsiChar", "WideChar", "UCS4Char", "AnsiString", "WideString", "UnicodeString", "ShortString",
        "RawByteString", "UTF8String", "Real", "Single", "Double", "Extended", "Currency", "Comp", "Variant", "OleVariant", "HRESULT",
        "TDateTime", "TDate", "TTime", "THandle", "TThreadID",
    };

    /// <summary>The intrinsic System types that are references (pointers and IUnknown).</summary>
    private static readonly HashSet<string> SystemReferenceTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pointer", "PChar", "PAnsiChar", "PWideChar", "PByte", "PInteger", "PCardinal", "PWord", "PPointer", "PTypeInfo", "IUnknown",
    };

    private static readonly HashSet<string> Operators = new(StringComparer.OrdinalIgnoreCase)
    {
        "+", "-", "*", "/", "=", "<>", "<", ">", "<=", ">=", "not", "and", "or", "xor", "div", "mod", "shl", "shr", "in", "is", "as",
    };

    /// <summary>Walking statements (a routine body, the main block), not a declaration's value: bare routine names may be calls.</summary>
    private bool _inStatements;

    /// <summary>Walking a property's <c>read</c> / <c>write</c> specifier: it names the accessor, it does not access it.</summary>
    private bool _inSpecifier;

    /// <summary>The <c>:=</c> last seen after a designator, and that target's type.</summary>
    private int _assignAt = -1;

    private Ty? _assignTy;

    /// <summary>The argument being walked: its tokens <c>[Start, End)</c>, the routine and the argument's index.</summary>
    private (int Start, int End, Entity Routine, int Index)? _arg;

    /// <summary>The chain the last <see cref="Designator"/> resolved (for <c>with</c> and exception handlers).</summary>
    private Chain? _lastChain;

    /// <summary>The names of one designator chain (<c>A.B(x)[i].C</c>) as it is resolved.</summary>
    private sealed class Chain(int start)
    {
        /// <summary>The first token (the <c>inherited</c> keyword for <c>inherited Foo</c>): what precedes it is the context.</summary>
        public int Start { get; } = start;

        /// <summary>The entity named last and its occurrence (null after <c>(…)</c>, <c>[…]</c>, <c>^</c>).</summary>
        public Entity? Ent { get; set; }

        public Occurrence? Occ { get; set; }

        /// <summary>A routine named without an argument list, not marked as called yet.</summary>
        public bool Bare { get; set; }

        /// <summary>The occurrence of the type named last (for its constructor).</summary>
        public Occurrence? TypeOcc { get; set; }

        /// <summary>The class a constructor named through it creates, while nothing but an argument list follows.</summary>
        public Occurrence? Created { get; set; }

        /// <summary>Qualifiers whose access is that of the whole chain (values: <c>rec</c> of <c>rec.f</c>).</summary>
        public List<Occurrence>? Shared { get; set; }

        public void Named(Entity e, Occurrence? occ)
        {
            Ent = e;
            Occ = occ;
            Bare = false;
            Created = null;
            TypeOcc = e.IsType ? occ : null;
        }

        public void Unnamed()
        {
            Ent = null;
            Occ = null;
            Bare = false;
            TypeOcc = null;
        }
    }

    private static bool IsData(Entity? e) => e?.Kind is EntityKind.Field or EntityKind.Property or EntityKind.Var or EntityKind.Param or EntityKind.Const;

    private static void SetAccess(Occurrence? occ, int access)
    {
        if (occ is not null)
        {
            occ.SymbolRoles = (occ.SymbolRoles & ~(Read | Write)) | access;
        }
    }

    private static void ClearAccess(List<Occurrence>? occurrences)
    {
        foreach (var q in occurrences ?? [])
        {
            SetAccess(q, 0);
        }
    }

    /// <summary>The token after the class name of <c>on EFoo do</c> starting at <paramref name="i"/> (the <c>do</c>), or -1.</summary>
    private int HandlerTypeEnd(int i)
    {
        var k = i;
        while (T(k + 1).IsSymbol(".") && T(k + 2).IsIdentifier)
        {
            k += 2;
        }

        return T(k + 1).IsKeyword("do") ? k + 1 : -1;
    }

    /// <summary>Gives the whole chain the access <paramref name="access"/> (0: none).</summary>
    private static void Access(Chain c, int access)
    {
        if (IsData(c.Ent))
        {
            SetAccess(c.Occ, access);
        }

        foreach (var q in c.Shared ?? [])
        {
            SetAccess(q, access);
        }
    }

    private static void Called(Chain c)
    {
        if (c.Bare)
        {
            c.Occ?.Add(OccurrenceRole.Call);
            c.Bare = false;
        }
    }

    /// <summary>A data name was resolved: recorded as read until the chain's context says otherwise.</summary>
    private void Named(Chain c, Entity e, Occurrence? occ)
    {
        c.Named(e, occ);
        if (IsData(e) && occ is not null && !_inSpecifier)
        {
            occ.SymbolRoles |= Read;
        }
    }

    /// <summary>
    /// A routine was resolved: with an argument list (or a constructor named through a class) it is called, and the class created;
    /// otherwise its context decides. <paramref name="created"/> is the occurrence of the class a constructor is named through.
    /// </summary>
    private static void NamedRoutine(Chain c, Entity routine, Occurrence? occ, bool withArgs, Occurrence? created)
    {
        c.Named(routine, occ);
        c.Bare = true;
        if (withArgs || created is not null)
        {
            Called(c);
            created?.Add(OccurrenceRole.Instantiation);
            c.Created = created;
        }
    }

    private bool IsReference(Ty? ty) => _model.Normalize(ty) switch
    {
        PointerTy or ClassOfTy => true,
        NamedTy { Decl.Kind: EntityKind.Class or EntityKind.Interface or EntityKind.ClassRef or EntityKind.PointerType } => true,
        NamedTy { Decl: var d } when d.Kind is EntityKind.Alias or EntityKind.OtherType && ReferenceEquals(d.Unit, _model.SystemUnit) => SystemReferenceTypes.Contains(d.Name),
        _ => false,
    };

    private bool IsValue(Ty? ty) => _model.Normalize(ty) switch
    {
        ArrayTy => true,
        NamedTy { Decl.Kind: EntityKind.Record or EntityKind.Object or EntityKind.Enum or EntityKind.SetType or EntityKind.ArrayType or EntityKind.Subrange } => true,
        NamedTy { Decl: var d } when d.Kind is EntityKind.Alias or EntityKind.OtherType && ReferenceEquals(d.Unit, _model.SystemUnit) => SystemValueTypes.Contains(d.Name),
        _ => false,
    };

    /// <summary>
    /// The chain is gone through (<c>.</c>, <c>[</c>, <c>^</c>): a routine named so far is called; the qualifiers that keep sharing the
    /// access are returned (values of a known type, an indexed property); a reference is read and drops out; a qualifier of an
    /// unknown type gets no access.
    /// </summary>
    private List<Occurrence>? Through(Chain c, Ty? ty, bool deref = false, bool index = false)
    {
        Called(c);
        c.Created = null;
        var indexedProperty = index && c.Ent?.Kind == EntityKind.Property;
        if (deref || (IsReference(ty) && !indexedProperty))
        {
            return null;
        }

        if (!indexedProperty && !IsValue(ty))
        {
            Access(c, 0);
            return null;
        }

        var shared = c.Shared is null ? new List<Occurrence>() : [.. c.Shared];
        if (IsData(c.Ent) && c.Occ is not null)
        {
            shared.Add(c.Occ);
        }

        return shared.Count == 0 ? null : shared;
    }

    /// <summary>The chain ended before token <paramref name="next"/>: its context gives the access and decides a bare routine.</summary>
    private void Finish(Chain c, int next, Ty? ty)
    {
        _lastChain = c;
        var after = T(next);
        var before = T(c.Start - 1);
        if (after.IsSymbol(":="))
        {
            // the target is written; a function's own name as its result is no data and no call
            Access(c, Write);
            _assignAt = next;
            _assignTy = ty;
            return;
        }

        if ((before.IsSymbol("@") || before.IsSymbol("@@")))
        {
            Access(c, 0);
            return;
        }

        if (before.IsKeyword("for") && after.IsKeyword("in"))
        {
            Access(c, Write);
            return;
        }

        if (_arg is { } arg && arg.Start == c.Start && arg.End == next)
        {
            Argument(arg.Routine, arg.Index, c);
            return;
        }

        if (c.Bare && _inStatements && IsCallContext(before, after, c.Start))
        {
            Called(c);
        }

        if (before.IsKeyword("raise"))
        {
            c.Created?.Add(OccurrenceRole.Raise);
        }
    }

    private bool IsCallContext(Token before, Token after, int start) =>
        IsOperator(before) || IsOperator(after)
        || before.IsKeyword("if") || before.IsKeyword("while") || before.IsKeyword("until") || before.IsKeyword("case") || before.IsKeyword("raise")
        || before.IsKeyword("to") || before.IsKeyword("downto") || before.IsKeyword("with")
        || after.IsKeyword("then") || after.IsKeyword("do") || after.IsKeyword("of") || after.IsKeyword("to") || after.IsKeyword("downto")
        || (StartsStatement(before) && EndsStatement(after))
        || (start == _assignAt + 1 && (EndsStatement(after) || after.IsKeyword("to") || after.IsKeyword("downto")) && CallableTarget(_assignTy));

    private static bool IsOperator(Token t) => (t.Kind == TokenKind.Symbol || t.Kind == TokenKind.Keyword) && Operators.Contains(t.Text);

    private static bool StartsStatement(Token t) =>
        t.IsSymbol(";") || t.IsSymbol(":") || t.IsKeyword("begin") || t.IsKeyword("then") || t.IsKeyword("else") || t.IsKeyword("do")
        || t.IsKeyword("try") || t.IsKeyword("finally") || t.IsKeyword("except") || t.IsKeyword("repeat") || t.IsKeyword("initialization")
        || t.IsKeyword("finalization");

    private static bool EndsStatement(Token t) =>
        t.IsEof || t.IsSymbol(";") || t.IsKeyword("end") || t.IsKeyword("else") || t.IsKeyword("until") || t.IsKeyword("except") || t.IsKeyword("finally");

    /// <summary>A known type that cannot hold a routine: a function named on the right is called.</summary>
    private bool CallableTarget(Ty? ty) =>
        ty is not null && (IsValue(ty) || _model.Normalize(ty) is ClassOfTy or NamedTy { Decl.Kind: EntityKind.Class or EntityKind.Interface });

    /// <summary>A chain passed whole as argument <paramref name="index"/> of <paramref name="routine"/>: by the parameter's kind.</summary>
    private void Argument(Entity routine, int index, Chain c)
    {
        if (index == 0 && ReferenceEquals(routine.Unit, _model.SystemUnit) && routine.Name.ToLowerInvariant() is "inc" or "dec" or "include" or "exclude")
        {
            Access(c, Read | Write);
            return;
        }

        if (index >= routine.Params.Count || routine.IsSynthetic)
        {
            Access(c, 0); // a parameter not known
            return;
        }

        switch (routine.Params[index].ParamModifier?.ToLowerInvariant())
        {
            case null or "" or "const" or "constref":
                return; // read, as recorded
            case "out":
                Access(c, Write);
                return;
            default:
                Access(c, 0); // var: read, written or both
                return;
        }
    }

    /// <summary>Walks the arguments <c>(…)</c> of <paramref name="routine"/> at <paramref name="open"/>, one by one.</summary>
    private void WalkArgs(int open, int close, Scope scope, Entity routine)
    {
        var saved = _arg;
        var start = open + 1;
        var index = 0;
        for (var j = open + 1; j <= close; j++)
        {
            var t = T(j);
            if (j < close && (t.IsSymbol("(") || t.IsSymbol("[")))
            {
                j = _parser.SkipParens(j) - 1;
                continue;
            }

            if (j < close && (t.IsKeyword("begin") || t.IsKeyword("case") || t.IsKeyword("try")))
            {
                j = Math.Min(_parser.MatchEnd(j), close) - 1;
                continue;
            }

            if (j == close || t.IsSymbol(","))
            {
                if (j > start)
                {
                    _arg = (start, j, routine, index);
                    Walk(start, j, scope);
                }

                index++;
                start = j + 1;
            }
        }

        _arg = saved;
    }
}
