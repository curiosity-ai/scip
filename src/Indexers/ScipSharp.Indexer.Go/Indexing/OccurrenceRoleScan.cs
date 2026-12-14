namespace ScipSharp.Indexer.Go.Indexing;

using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

/// <summary>
/// What the identifiers of a file do, read off the syntax and the checker's objects before the occurrences are emitted: which
/// name a call calls, which type a composite literal or <c>new(T)</c> creates, and how a variable, field or constant is accessed.
/// It records nothing of its own: <see cref="FileVisitor"/> asks it about the references it emits.
/// </summary>
internal sealed class OccurrenceRoleScan
{
    private enum Access : byte
    {
        Write,
        ReadWrite,
        None,
    }

    private readonly Info _info;
    private readonly Dictionary<Ident, int> _roles = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Ident, Access> _access = new(ReferenceEqualityComparer.Instance);

    public OccurrenceRoleScan(Info info, GoFile file)
    {
        _info = info;
        foreach (var declaration in file.Decls)
        {
            AstWalk.Inspect(declaration, Scan);
        }
    }

    /// <summary>The <see cref="OccurrenceRole"/> bits of the reference at <paramref name="id"/>.</summary>
    public int RolesOf(Ident id) => _roles.GetValueOrDefault(id);

    /// <summary>
    /// The upstream access bits of the reference at <paramref name="id"/> to <paramref name="target"/>: only a variable, field or
    /// constant is accessed. A name in value position is read, an assignment target written (read and written by <c>+=</c> and
    /// <c>++</c>), the operand of <c>&amp;x</c> neither.
    /// </summary>
    public SymbolRole AccessOf(Ident id, GoObject target)
    {
        if (target is not (Var or Const))
        {
            return SymbolRole.UnspecifiedSymbolRole;
        }

        return _access.TryGetValue(id, out var access)
            ? access switch
            {
                Access.Write => SymbolRole.WriteAccess,
                Access.ReadWrite => SymbolRole.ReadAccess | SymbolRole.WriteAccess,
                _ => SymbolRole.UnspecifiedSymbolRole,
            }
            : SymbolRole.ReadAccess;
    }

    private bool Scan(Node n)
    {
        switch (n)
        {
            case CallExpr call:
                if (NameOf(Unwrap(call.Fun)) is { } callee && _info.Uses.TryGetValue(callee, out var called))
                {
                    if (called is Func)
                    {
                        Add(callee, (int)OccurrenceRole.Call);
                    }
                    else if (called is Builtin { BuiltinId: BuiltinId.New } && call.Args is [var allocated])
                    {
                        MarkCreated(allocated);
                    }
                }

                break;
            case CompositeLit literal:
                if (literal.Type is { } type)
                {
                    MarkCreated(type);
                }

                foreach (var element in literal.Elts)
                {
                    // T{F: v} sets the field F; a map or slice literal's keys are values
                    if (element is KeyValueExpr { Key: Ident key } && _info.Uses.TryGetValue(key, out var field) && field is Var { IsField: true })
                    {
                        _access[key] = Access.Write;
                    }
                }

                break;
            case AssignStmt assign when assign.Tok != Tok.Define:
                foreach (var target in assign.Lhs)
                {
                    MarkTarget(target, assign.Tok == Tok.Assign ? Access.Write : Access.ReadWrite);
                }

                break;
            case AssignStmt define:
                // a := redeclares nothing: a name already declared in the scope is assigned
                foreach (var target in define.Lhs)
                {
                    if (target is Ident id && _info.Uses.ContainsKey(id))
                    {
                        _access[id] = Access.Write;
                    }
                }

                break;
            case IncDecStmt step:
                MarkTarget(step.X, Access.ReadWrite);
                break;
            case RangeStmt { Tok: Tok.Assign } loop:
                MarkTarget(loop.Key, Access.Write);
                MarkTarget(loop.Value, Access.Write);
                break;
            case UnaryExpr { Op: Tok.And } addressOf when NameOf(Unparen(addressOf.X)) is { } operand:
                // &x neither reads nor certainly writes x
                _access.TryAdd(operand, Access.None);
                break;
        }

        return true;
    }

    /// <summary>
    /// The access of an assignment target: a name or field is <paramref name="access"/>; the base of an element assignment
    /// (<c>s[i] = v</c>, <c>m[k] = v</c>) is read and written, its contents change; anything else in the target is read.
    /// </summary>
    private void MarkTarget(Expr? target, Access access)
    {
        switch (target is null ? null : Unparen(target))
        {
            case Ident id:
                _access[id] = access;
                break;
            case SelectorExpr selector:
                _access[selector.Sel] = access;
                break;
            case IndexExpr element when NameOf(Unparen(element.X)) is { } container && !IsType(element.X):
                _access[container] = Access.ReadWrite;
                break;
        }
    }

    /// <summary>Marks the named type of <c>T{…}</c>, <c>pkg.T{…}</c>, <c>T[int]{…}</c> or <c>new(T)</c> as instantiated.</summary>
    private void MarkCreated(Expr type)
    {
        if (NameOf(Unwrap(type)) is { } name && _info.Uses.TryGetValue(name, out var created) && created is TypeName)
        {
            Add(name, (int)OccurrenceRole.Instantiation);
        }
    }

    private bool IsType(Expr e) => NameOf(Unparen(e)) is { } name && _info.Uses.TryGetValue(name, out var obj) && obj is TypeName;

    private void Add(Ident id, int role) => _roles[id] = _roles.GetValueOrDefault(id) | role;

    /// <summary>The name an expression ends in: <c>x</c>, or <c>M</c> of <c>x.M</c> / <c>pkg.F</c>.</summary>
    private static Ident? NameOf(Expr e) => e switch
    {
        Ident id => id,
        SelectorExpr selector => selector.Sel,
        _ => null,
    };

    private static Expr Unparen(Expr e)
    {
        while (e is ParenExpr p)
        {
            e = p.X;
        }

        return e;
    }

    /// <summary>Strips parentheses and the type arguments of a generic function or type (<c>F[int]</c>, <c>T[K, V]</c>).</summary>
    private static Expr Unwrap(Expr e)
    {
        while (true)
        {
            switch (e)
            {
                case ParenExpr p:
                    e = p.X;
                    continue;
                case IndexExpr index:
                    e = index.X;
                    continue;
                case IndexListExpr list:
                    e = list.X;
                    continue;
                default:
                    return e;
            }
        }
    }
}
