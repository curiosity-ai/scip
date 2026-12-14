using ScipSharp.Indexer.Php.Syntax;

namespace ScipSharp.Indexer.Php;

/// <summary>
/// What a reference does, from the syntax around the references <see cref="DocIndexer.Index"/> records (this adds no occurrence):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: the method of <c>$x-&gt;m()</c>, <c>$x?-&gt;m()</c>, <c>X::m()</c> and the function of
/// <c>f()</c>; not a first-class callable (<c>f(...)</c>).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: the class of <c>new X</c>, <c>new self</c>, <c>new parent</c>; with
/// <c>throw</c> around it also <see cref="OccurrenceRole.Raise"/>.</item>
/// <item><see cref="OccurrenceRole.Catch"/>: each class of <c>catch (A | B $e)</c>.</item>
/// <item><see cref="SymbolRole.WriteAccess"/> / <see cref="SymbolRole.ReadAccess"/>: a property assigned (<c>=</c>, <c>=&amp;</c>:
/// write; <c>.=</c>, <c>??=</c>, <c>++</c>: both) or read where its value is used; a constant or enum case read.</item>
/// </list>
/// </summary>
internal sealed partial class DocIndexer
{
    /// <summary>The roles of a reference at a name resolved to <paramref name="symbol"/>.</summary>
    private static (SymbolRole Access, OccurrenceRole Roles) NameRoles(Name name, string symbol)
    {
        var isClass = symbol.EndsWith('#');
        switch (name.Parent)
        {
            case FuncCall fc when ReferenceEquals(fc.Callee, name) && symbol.EndsWith("().", StringComparison.Ordinal) && !fc.FirstClassCallable:
                return (SymbolRole.UnspecifiedSymbolRole, OccurrenceRole.Call);
            case NewExpr ne when ReferenceEquals(ne.Class, name) && isClass && !name.Text.Equals("static", StringComparison.OrdinalIgnoreCase):
                return (SymbolRole.UnspecifiedSymbolRole,
                    OccurrenceRole.Instantiation | (ne.Parent is GenericExpr { Kind: "throw" } ? OccurrenceRole.Raise : 0));
            case GenericStmt { Kind: "catch" } when isClass:
                return (SymbolRole.UnspecifiedSymbolRole, OccurrenceRole.Catch);
            case ConstFetch cf when ReferenceEquals(cf.Name, name) && !isClass && !symbol.EndsWith("().", StringComparison.Ordinal):
                return (SymbolRole.ReadAccess, OccurrenceRole.UnspecifiedOccurrenceRole);
            default:
                return (SymbolRole.UnspecifiedSymbolRole, OccurrenceRole.UnspecifiedOccurrenceRole);
        }
    }

    /// <summary>Write for an assignment target, read and write for a compound assignment or <c>++</c>/<c>--</c>, read where the value is used.</summary>
    private static SymbolRole PropertyAccess(Expr fetch)
    {
        switch (fetch.Parent)
        {
            case Assign a when ReferenceEquals(a.Var, fetch):
            case GenericExpr { Kind: "assignref" } r when ReferenceEquals(r.Kids[0], fetch):
                return SymbolRole.WriteAccess;
            case GenericExpr { Kind: "assignop" or "++" or "--" or "postfix" } g when ReferenceEquals(g.Kids[0], fetch):
                return SymbolRole.ReadAccess | SymbolRole.WriteAccess;
        }

        return IsValueUse(fetch) ? SymbolRole.ReadAccess : SymbolRole.UnspecifiedSymbolRole;
    }

    /// <summary>Whether <paramref name="e"/> is evaluated for its value where it stands (not assigned to, not passed by reference, not destructured into).</summary>
    private static bool IsValueUse(Expr e) => e.Parent switch
    {
        BinaryOp or Ternary or MatchExpr or MatchArm or CloneExpr or TemplateExpr or ExprStmt => true,
        Assign a => ReferenceEquals(a.Value, e),
        // $this->items[] = … changes an array in place, or calls offsetSet on an object: only a plain read is certain
        ArrayDimFetch d => ReferenceEquals(d.Dim, e) || (ReferenceEquals(d.Var, e) && IsValueUse(d)),
        PropertyFetch or MethodCall => true, // $this->a->b, $this->a->m(): the object in $this->a is read
        StaticPropertyFetch or ClassConstFetch or StaticCall => true, // $this->cls::X
        GenericExpr { Kind: "assignop" } g => ReferenceEquals(g.Kids[1], e),
        GenericExpr { Kind: "!" or "-" or "+" or "~" or "@" or "cast" or "print" or "throw" or "isset" or "empty" or "include" or "exit" or "yield" } => true,
        GenericExpr { Kind: "instanceof" } g => ReferenceEquals(g.Kids[0], e),
        GenericStmt { Kind: "echo" or "return" or "if" or "while" or "do" or "switch" or "for" } => true,
        GenericStmt { Kind: "foreach" } f => ReferenceEquals(f.Kids[0], e),
        ArrayItem { ByRef: false, Parent: ArrayLit list } item => ReferenceEquals(item.Value, e) || ReferenceEquals(item.Key, e) ? !IsDestructured(list) : false,
        _ => false,
    };

    /// <summary>Whether the array literal is assigned to (<c>[$a, $b] = …</c>) or is the value of a <c>foreach</c>.</summary>
    private static bool IsDestructured(ArrayLit list)
    {
        Node current = list;
        while (current.Parent is ArrayItem { Parent: ArrayLit outer })
        {
            current = outer;
        }

        return current.Parent switch
        {
            Assign a => ReferenceEquals(a.Var, current),
            GenericStmt { Kind: "foreach" } f => !ReferenceEquals(f.Kids[0], current),
            _ => false,
        };
    }
}
