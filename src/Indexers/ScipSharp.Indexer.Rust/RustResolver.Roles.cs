namespace ScipSharp.Indexer.Rust;

using Kind = SymbolInformation.Types.Kind;

/// <summary>
/// What a reference does, read off the tokens around the occurrences the scanner and the resolver recorded (this pass adds none):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: a function or method followed by its argument list (<c>f(x)</c>, <c>T::new(x)</c>,
/// <c>x.m()</c>, <c>f::&lt;T&gt;(x)</c>) and a macro followed by <c>!</c>.</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: a struct or union of a struct expression (<c>S { a: 1 }</c>) or a tuple-struct
/// constructor (<c>S(1)</c>), unless the same tokens are a pattern or a type.</item>
/// <item><see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>: a local variable or parameter, a field, a const
/// or a static: written as the target of <c>=</c>, read and written by <c>+=</c> and the other compound assignments, otherwise read.</item>
/// </list>
/// </summary>
internal sealed partial class RustResolver
{
    private readonly Dictionary<int, Item> _emittedItems = [];
    private readonly HashSet<int> _fieldsInBraces = [];

    private static readonly HashSet<string> BlockKeywords =
    [
        "match", "if", "else", "loop", "while", "for", "in", "unsafe", "async", "move", "return", "break", "const", "let", "where", "impl",
    ];

    /// <summary>Sets the roles of every reference of the file (<see cref="Run"/> calls it last).</summary>
    private void ApplyRoles()
    {
        Dictionary<int, int> tokenAt = [];
        for (var i = 0; i < _t.Count; i++)
        {
            tokenAt.TryAdd(_t[i].Start, i);
        }

        var occurrences = _file.Occurrences;
        for (var o = 0; o < occurrences.Count; o++)
        {
            var record = occurrences[o];
            if (record.IsDefinition || !tokenAt.TryGetValue(record.Start, out var tok) || _t[tok].End != record.End || _t[tok].Kind is not (RustTokenKind.Ident or RustTokenKind.Number))
            {
                continue;
            }

            var item = _emittedItems.GetValueOrDefault(tok);
            var roles = item is null ? OccurrenceRole.UnspecifiedOccurrenceRole : RolesOf(tok, item);
            var access = IsData(record.Symbol, item) && !_fieldsInBraces.Contains(tok) ? AccessAt(tok) : SymbolRole.UnspecifiedSymbolRole;
            if (roles != OccurrenceRole.UnspecifiedOccurrenceRole || access != SymbolRole.UnspecifiedSymbolRole)
            {
                occurrences[o] = record with { Roles = roles, Access = access };
            }
        }
    }

    /// <summary>A value local (variable, parameter, <c>self</c>; not a generic parameter), a field, a const or a static.</summary>
    private bool IsData(string symbol, Item? item) => item is null
        ? symbol.StartsWith("local ", StringComparison.Ordinal) && fi.LocalInfo.TryGetValue(symbol, out var info) && info.Kind is Kind.Variable or Kind.Parameter or Kind.SelfParameter
        : item.Kind is Kind.Field or Kind.Constant or Kind.StaticVariable;

    private OccurrenceRole RolesOf(int tok, Item item)
    {
        var after = AfterTurbofish(tok);
        switch (item.Kind)
        {
            case Kind.Function or Kind.Method or Kind.StaticMethod or Kind.TraitMethod when Is(after, "("):
                return OccurrenceRole.Call;
            case Kind.Macro when Is(tok + 1, "!") && !Is(tok + 2, "="):
                return OccurrenceRole.Call;
            case Kind.Struct or Kind.Union:
                var created = Is(after, "(") || Is(after, "{") && LooksLikeFields(after, SkipBalanced(after));
                return created && !IsTypePosition(PathStart(tok)) && !IsPattern(after)
                    ? OccurrenceRole.Instantiation
                    : OccurrenceRole.UnspecifiedOccurrenceRole;
            default:
                return OccurrenceRole.UnspecifiedOccurrenceRole;
        }
    }

    /// <summary>The token after a name and its turbofish (<c>f::&lt;T&gt;</c>).</summary>
    private int AfterTurbofish(int tok) => Is(tok + 1, "::") && Is(tok + 2, "<") ? SkipAngles(tok + 2) : tok + 1;

    /// <summary>The first token of the path or field chain that ends at <paramref name="tok"/> (<c>a::b::c</c>, <c>self.a.b</c>).</summary>
    private int PathStart(int tok)
    {
        while ((Is(tok - 1, "::") || Is(tok - 1, ".")) && (IsIdent(tok - 2) || tok >= 2 && _t[tok - 2].Kind == RustTokenKind.Number))
        {
            tok -= 2;
        }

        return tok;
    }

    /// <summary>
    /// Whether the path starting at <paramref name="start"/> is a type followed by a body rather than an expression: the return type
    /// of <c>fn f() -&gt; S {</c> (also <c>-&gt; &amp;'a S</c>), the self type of <c>impl S {</c> / <c>impl&lt;T&gt; S {</c> /
    /// <c>impl T for S {</c>.
    /// </summary>
    private bool IsTypePosition(int start)
    {
        var j = start - 1;
        if (Is(j, "::"))
        {
            j--;
        }

        while (j >= 0 && (Is(j, "&") || Is(j, "mut") || Is(j, "*") || Is(j, "const") || Is(j, "dyn") || _t[j].Kind == RustTokenKind.Lifetime))
        {
            j--;
        }

        if (Is(j, "->"))
        {
            return true;
        }

        if (Is(j, ">"))
        {
            // impl<T: Bound> S {
            var depth = 0;
            for (; j >= 0; j--)
            {
                if (Is(j, ">"))
                {
                    depth++;
                }
                else if (Is(j, "<") && --depth == 0)
                {
                    j--;
                    break;
                }
            }
        }

        return Is(j, "impl") || Is(j, "for");
    }

    /// <summary>
    /// Whether the group opened at <paramref name="open"/> (a struct's braces or a constructor's parentheses) is, or is inside, a
    /// pattern: followed by <c>=</c> (<c>let</c>, <c>if let</c>, destructuring assignment), <c>=&gt;</c>, <c>:</c> (a parameter),
    /// <c>in</c>, <c>if</c> (a guard), <c>|</c> or <c>@</c>; after a <c>,</c> or at the end of an enclosing group, that group
    /// decides. A group inside a macro's arguments counts as a pattern too: <c>matches!(x, S { .. })</c> cannot be told apart.
    /// </summary>
    private bool IsPattern(int open)
    {
        for (var guard = 0; guard < 64; guard++)
        {
            var after = SkipBalanced(open);
            if (Is(after, "="))
            {
                return !Is(after + 1, "=");
            }

            if (Is(after, "=>") || Is(after, ":") || Is(after, "in") || Is(after, "if") || Is(after, "|") || Is(after, "@"))
            {
                return true;
            }

            if (!(Is(after, ",") || Is(after, ")") || Is(after, "]") || Is(after, "}")))
            {
                return false;
            }

            var enclosing = EnclosingOpen(open);
            if (enclosing < 0)
            {
                return false;
            }

            if (Is(enclosing - 1, "!"))
            {
                return true;
            }

            if (Is(enclosing, "{") && !(IsIdent(enclosing - 1) && !Keywords.Contains(Text(enclosing - 1)) && !BlockKeywords.Contains(Text(enclosing - 1))))
            {
                // a block or a match body: the struct or call is a value there
                return false;
            }

            open = enclosing;
        }

        return true;
    }

    /// <summary>The opening bracket of the innermost group that contains the token <paramref name="tok"/>, or -1.</summary>
    private int EnclosingOpen(int tok)
    {
        var depth = 0;
        for (var j = tok - 1; j >= 0; j--)
        {
            if (_t[j].Kind != RustTokenKind.Punct)
            {
                continue;
            }

            var p = Text(j);
            if (p is ")" or "]" or "}")
            {
                depth++;
            }
            else if (p is "(" or "[" or "{" && depth-- == 0)
            {
                return j;
            }
        }

        return -1;
    }

    /// <summary>
    /// The access of the data reference at <paramref name="tok"/>: the target of <c>=</c> is written, of a compound assignment
    /// read and written; a borrow (<c>&amp;x</c>, <c>&amp;mut self.a</c>) is neither; a dereferenced target (<c>*r = v</c>) only
    /// reads the reference; anything else is read.
    /// </summary>
    private SymbolRole AccessAt(int tok)
    {
        var start = PathStart(tok);
        var before = Is(start - 1, "mut") ? start - 2 : start - 1;
        if (Is(before, "&") && IsUnaryPosition(before))
        {
            return SymbolRole.UnspecifiedSymbolRole;
        }

        var deref = Is(start - 1, "*") && IsUnaryPosition(start - 1);
        var next = tok + 1;
        if (Is(next, "=") && !Is(next + 1, "="))
        {
            return deref ? SymbolRole.ReadAccess : SymbolRole.WriteAccess;
        }

        if (IsCompoundAssignment(next))
        {
            return deref ? SymbolRole.ReadAccess : SymbolRole.ReadAccess | SymbolRole.WriteAccess;
        }

        return SymbolRole.ReadAccess;
    }

    /// <summary><c>+=</c>, <c>-=</c>, <c>*=</c>, <c>/=</c>, <c>%=</c>, <c>^=</c>, <c>&amp;=</c>, <c>|=</c>, <c>&lt;&lt;=</c>, <c>&gt;&gt;=</c> at <paramref name="k"/>.</summary>
    private bool IsCompoundAssignment(int k)
    {
        bool Adjacent(int a) => a + 1 < _t.Count && _t[a].End == _t[a + 1].Start;

        if ((Is(k, "<") && Is(k + 1, "<") || Is(k, ">") && Is(k + 1, ">")) && Adjacent(k))
        {
            k++;
        }
        else if (!(Is(k, "+") || Is(k, "-") || Is(k, "*") || Is(k, "/") || Is(k, "%") || Is(k, "^") || Is(k, "&") || Is(k, "|")))
        {
            return false;
        }

        return Adjacent(k) && Is(k + 1, "=") && !(Adjacent(k + 1) && Is(k + 2, "="));
    }
}
