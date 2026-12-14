namespace ScipSharp.Indexer.Ruby;

/// <summary>
/// What a reference does, as <see cref="OccurrenceRole"/>s on the occurrences the walker records (none is added for them). The
/// walker reads them off the tokens; the second pass keeps each only where the resolved symbol is of the right kind
/// (<see cref="KeptRoles"/>):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: a method resolved at a call (<c>foo</c>, <c>recv.foo</c>, <c>recv.foo = v</c>, <c>recv[i]</c>).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: the class of <c>X.new</c> / <c>A::X.new</c>.</item>
/// <item><see cref="OccurrenceRole.Raise"/>: the class of <c>raise X</c>, <c>raise X, msg</c>, <c>raise X.new(…)</c> (and <c>fail</c>).</item>
/// <item><see cref="OccurrenceRole.Catch"/>: each class of <c>rescue A, B =&gt; e</c>, and <c>StandardError</c> at a bare <c>rescue</c>.</item>
/// </list>
/// </summary>
internal sealed partial class RubyWalker
{
    /// <summary>The roles of <paramref name="roles"/> that fit the resolved <paramref name="symbol"/>: a call on a method, the others on a class.</summary>
    internal static OccurrenceRole KeptRoles(string symbol, OccurrenceRole roles)
    {
        var method = symbol.EndsWith(").", StringComparison.Ordinal);
        var type = symbol.EndsWith('#');
        var kept = OccurrenceRole.UnspecifiedOccurrenceRole;
        if (method)
        {
            kept |= roles & OccurrenceRole.Call;
        }

        if (type)
        {
            kept |= roles & (OccurrenceRole.Instantiation | OccurrenceRole.Raise | OccurrenceRole.Catch);
        }

        return kept;
    }

    /// <summary>The role of the method named at the current token: a call, unless it is the operand of <c>defined?</c>, which does not call it.</summary>
    private OccurrenceRole CallRole()
    {
        var operandOfDefined = Tok(_i - 1) is { Kind: Tk.Keyword, Text: "defined?" }
            || Tok(_i - 1) is { Kind: Tk.Punct, Text: "(" } && Tok(_i - 2) is { Kind: Tk.Keyword, Text: "defined?" };
        return operandOfDefined ? OccurrenceRole.UnspecifiedOccurrenceRole : OccurrenceRole.Call;
    }

    /// <summary>The roles of the constant that ends the chain <c>_t[start..lastIdx]</c> (<c>A::B</c>): created, raised, caught.</summary>
    private OccurrenceRole ConstantChainRoles(int start, int lastIdx)
    {
        var after = Tok(lastIdx + 1);
        var created = after is { Kind: Tk.Punct, Text: "." } && Tok(lastIdx + 2) is { Kind: Tk.Ident, Text: "new" };
        var roles = created ? OccurrenceRole.Instantiation : OccurrenceRole.UnspecifiedOccurrenceRole;
        var argumentEnds = after.Kind is Tk.Newline or Tk.Eof || after is { Kind: Tk.Punct, Text: "," or ";" or ")" } || after is { Kind: Tk.Keyword, Text: "if" or "unless" };
        if ((created || argumentEnds) && IsRaiseArgument(start))
        {
            roles |= OccurrenceRole.Raise;
        }

        var clauseEnds = after.Kind is Tk.Newline or Tk.Eof || after is { Kind: Tk.Punct, Text: "," or ";" or "=>" } || after is { Kind: Tk.Keyword, Text: "then" };
        if (clauseEnds && IsRescueClass(start))
        {
            roles |= OccurrenceRole.Catch;
        }

        return roles;
    }

    /// <summary>Whether the token at <paramref name="start"/> is the first argument of Kernel's <c>raise</c> / <c>fail</c> (not <c>x.raise</c>).</summary>
    private bool IsRaiseArgument(int start)
    {
        var j = start - 1;
        if (Tok(j) is { Kind: Tk.Punct, Text: "(", SpaceBefore: false })
        {
            j--;
        }
        else if (!_t[start].SpaceBefore)
        {
            return false;
        }

        return Tok(j) is { Kind: Tk.Ident, Text: "raise" or "fail" } && Tok(j - 1) is not { Kind: Tk.Punct, Text: "." or "&." or "::" }
            && Scope.Lookup(Tok(j).Text) is null;
    }

    /// <summary>Whether the chain at <paramref name="start"/> is one of the classes listed by a <c>rescue</c> clause (not the value of a <c>x rescue y</c> modifier).</summary>
    private bool IsRescueClass(int start)
    {
        for (var j = start - 1; j >= 0; j--)
        {
            switch (_t[j])
            {
                case { Kind: Tk.Keyword, Text: "rescue" }:
                    return StatementStartBefore(j);
                case { Kind: Tk.Const }:
                case { Kind: Tk.Punct, Text: "," or "::" }:
                    continue;
                default:
                    return false;
            }
        }

        return false;
    }
}
