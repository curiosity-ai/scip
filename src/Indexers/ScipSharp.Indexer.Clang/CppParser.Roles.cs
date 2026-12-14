namespace ScipSharp.Indexer.Clang;

/// <summary>
/// What a reference does, read off the tokens around the references the parser emits (this adds no occurrence):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: a function or method followed by its arguments (<c>f(x)</c>, <c>ns::f(x)</c>,
/// <c>o.m(x)</c>, <c>p-&gt;m(x)</c>, <c>f&lt;T&gt;(x)</c>, <c>operator new(n)</c>).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: a class after <c>new</c>, or followed by <c>(…)</c> / <c>{…}</c> (a temporary,
/// <c>T(1)</c>, <c>T{}</c>); the constructor a variable's declaration selects (<c>T x(1);</c>), set by its caller.</item>
/// <item><see cref="OccurrenceRole.Raise"/>: the class constructed after <c>throw</c> (<c>throw E("x")</c>, <c>throw E{}</c>). <see cref="OccurrenceRole.Catch"/>: a class in the
/// parentheses of <c>catch</c>.</item>
/// <item><see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>: a variable, field, parameter, local or
/// enumerator: written as the target of <c>=</c>, read and written by a compound assignment, <c>++</c> and <c>--</c>; neither
/// when its address is taken; otherwise read.</item>
/// </list>
/// </summary>
public sealed partial class CppParser
{
    private static readonly HashSet<string> CompoundAssignments = ["+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=", "<<=", ">>="];

    private Dictionary<(int File, int Line, int Col), int>? _tokenAt;

    /// <summary>Tokens that name a class without creating an object: a base clause, the bases of a constructor's initializer list.</summary>
    private readonly HashSet<int> _notConstructed = [];

    private void NotConstructed(int a, int b)
    {
        for (var k = a; k < b; k++)
        {
            _notConstructed.Add(k);
        }
    }

    private int IndexOf(Tok at)
    {
        if (_tokenAt is null)
        {
            _tokenAt = [];
            for (var k = 0; k < _t.Count; k++)
            {
                if (!_t[k].Macro)
                {
                    _tokenAt.TryAdd((_t[k].File, _t[k].Line, _t[k].Col), k);
                }
            }
        }

        return _tokenAt.TryGetValue((at.File, at.Line, at.Col), out var i) && _t[i].Len == at.Len ? i : -1;
    }

    /// <summary>The roles of a reference to <paramref name="e"/> at <paramref name="i"/>.</summary>
    private OccurrenceRole RolesAt(int i, Entity e)
    {
        if (!Id(i))
        {
            // an operator token (a + b, x[i]) calls an overload implicitly: not marked
            return OccurrenceRole.UnspecifiedOccurrenceRole;
        }

        var after = AfterTemplateArgs(i);
        switch (e.Kind)
        {
            case EKind.Func when P(after, "("):
                return OccurrenceRole.Call;
            case EKind.Class:
                {
                    var start = NameStart(i);
                    var roles = OccurrenceRole.UnspecifiedOccurrenceRole;
                    if (P(start - 1, "new") || P(start - 1, ")") && P(M(start - 1) - 1, "new"))
                    {
                        roles |= OccurrenceRole.Instantiation;
                    }
                    else if ((P(after, "(") || P(after, "{")) && !_notConstructed.Contains(i) && !P(start - 1, "~") && !P(start - 1, "->"))
                    {
                        roles |= OccurrenceRole.Instantiation;
                    }

                    var created = P(after, "(") || P(after, "{");
                    if (created && (P(start - 1, "throw") || P(start - 1, "new") && P(start - 2, "throw")))
                    {
                        roles |= OccurrenceRole.Raise;
                    }

                    if (_enclosing[i] is var open and >= 0 && P(open, "(") && P(open - 1, "catch"))
                    {
                        roles |= OccurrenceRole.Catch;
                    }

                    return roles;
                }

            default:
                return OccurrenceRole.UnspecifiedOccurrenceRole;
        }
    }

    /// <summary>The token after a name and its template arguments (<c>f&lt;int&gt;</c>, <c>std::vector&lt;T&gt;</c>).</summary>
    private int AfterTemplateArgs(int i)
    {
        if (P(i + 1, "<") && SkipAngles(i + 1, _t.Count) is var close and > 0)
        {
            return close + 1;
        }

        return i + 1;
    }

    /// <summary>The first token of the qualified name ending at <paramref name="i"/> (<c>a::b::C</c>, <c>::C</c>).</summary>
    private int NameStart(int i)
    {
        while (P(i - 1, "::") && Id(i - 2))
        {
            i -= 2;
        }

        return P(i - 1, "::") ? i - 1 : i;
    }

    /// <summary>
    /// The access of a reference to data at <paramref name="i"/>: the target of <c>=</c> is written (<c>x = v</c>, <c>o.f = v</c>,
    /// <c>p-&gt;f = v</c>, a designated initializer <c>.f = v</c>), of a compound assignment, <c>++</c> or <c>--</c> read and written;
    /// <c>&amp;x</c> is neither; the pointer of <c>*p = v</c> is only read; anything else is read.
    /// </summary>
    private SymbolRole AccessAt(int i, Entity e)
    {
        if (e.Kind is not (EKind.Var or EKind.Field or EKind.Param or EKind.Local or EKind.EnumConst) || !Id(i))
        {
            return SymbolRole.UnspecifiedSymbolRole;
        }

        // the start of a member chain: a.b.c, p->q->r
        var start = i;
        while ((P(start - 1, ".") || P(start - 1, "->")) && Id(start - 2))
        {
            start -= 2;
        }

        start = NameStart(start);
        if (P(start - 1, "&") && IsPrefix(start - 1))
        {
            return SymbolRole.UnspecifiedSymbolRole;
        }

        var deref = P(start - 1, "*") && IsPrefix(start - 1);
        var next = i + 1;
        if (P(next, "="))
        {
            return deref ? SymbolRole.ReadAccess : SymbolRole.WriteAccess;
        }

        if (_t.Count > next && _t[next].Kind == TokKind.Punct && CompoundAssignments.Contains(_t[next].Text) || P(next, "++") || P(next, "--")
            || (P(start - 1, "++") || P(start - 1, "--")) && IsPrefix(start - 1))
        {
            return deref ? SymbolRole.ReadAccess : SymbolRole.ReadAccess | SymbolRole.WriteAccess;
        }

        return SymbolRole.ReadAccess;
    }

    /// <summary>Whether the operator at <paramref name="k"/> has no left operand.</summary>
    private bool IsPrefix(int k)
    {
        if (k <= 0)
        {
            return true;
        }

        var p = _t[k - 1];
        return p.Kind switch
        {
            TokKind.Ident => Keywords.Contains(p.Text) && p.Text is not ("this" or "true" or "false" or "nullptr"),
            TokKind.Punct => p.Text is not (")" or "]" or "++" or "--"),
            _ => false,
        };
    }
}
