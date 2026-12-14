namespace ScipSharp.Indexer.Dart;

/// <summary>
/// What a reference does, read off the tokens around the references the resolution passes record (this adds no occurrence):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: a function or method name followed by its arguments (<c>f()</c>, <c>x.m&lt;T&gt;()</c>,
/// <c>..m()</c>).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: the class of <c>X()</c>, <c>new X()</c>, <c>const X()</c>, <c>X.named()</c> when
/// the name resolved to a class constructor; with <c>throw</c> directly before it also <see cref="OccurrenceRole.Raise"/>.</item>
/// <item><see cref="OccurrenceRole.Catch"/>: the class of <c>on X catch</c> / <c>on X {</c>.</item>
/// <item><see cref="SymbolRole.WriteAccess"/> / <see cref="SymbolRole.ReadAccess"/>: a variable, field, getter/setter or parameter
/// assigned (<c>=</c>: write; <c>+=</c>, <c>??=</c>, <c>++</c>: both; <c>for (x in …)</c>: write) or otherwise used as a value.</item>
/// </list>
/// </summary>
internal sealed partial class ProjectIndexer
{
    private static readonly string[] CompoundAssignments = ["~/=", ">>>=", "<<=", ">>=", "??=", "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^="];

    private static void AddRoles(FileModel f, List<Occ> occs)
    {
        var t = f.Tokens;
        var indexByOffset = new Dictionary<int, int>(t.Count);
        for (var i = 0; i < t.Count; i++)
        {
            indexByOffset.TryAdd(t[i].Offset, i);
        }

        var occByOffset = new Dictionary<int, int>();
        for (var n = 0; n < occs.Count; n++)
        {
            if (!occs[n].Definition) { occByOffset.TryAdd(occs[n].Start, n); }
        }

        var (enclosingOpen, closeOf) = Brackets(t);
        var directives = DirectiveTokens(t);
        var thisRefs = f.ThisFieldRefs.Select(r => r.Name.Offset).ToHashSet();
        for (var n = 0; n < occs.Count; n++)
        {
            var o = occs[n];
            if (o.Definition || o.Target is not { } d || thisRefs.Contains(o.Start) || !indexByOffset.TryGetValue(o.Start, out var k) || directives.Contains(k))
            {
                continue;
            }

            var prev = k > 0 ? t[k - 1] : NoToken;
            var after = k + 1 < t.Count && t[k + 1].Is("<") ? SkipAngleTokens(t, k + 1) : k + 1;
            var calledWith = after < t.Count && t[after].Is("(") && !IsAnnotation(t, k);
            if (d.Kind == DeclKind.Constructor)
            {
                if (calledWith && d.Parent is { Kind: DeclKind.Class } cls)
                {
                    // X.named(): the class names what is created; X(): the constructor's occurrence is the only one
                    var at = k >= 2 && t[k - 1].Is(".") && occByOffset.TryGetValue(t[k - 2].Offset, out var c) && occs[c].Target == cls ? c : n;
                    var start = at == n ? k : k - 2;
                    var role = OccurrenceRole.Instantiation | (IsThrown(t, start) ? OccurrenceRole.Raise : 0);
                    occs[at] = occs[at] with { Roles = occs[at].Roles | role };
                }
            }
            else if (d.Kind is DeclKind.Method or DeclKind.Function)
            {
                if (calledWith) { occs[n] = o with { Roles = o.Roles | OccurrenceRole.Call }; }
            }
            else if (d.Kind == DeclKind.Class && prev.Is("on") && k >= 2 && t[k - 2].Is("}"))
            {
                occs[n] = o with { Roles = o.Roles | OccurrenceRole.Catch };
            }
            else if (d.Kind == DeclKind.Class && prev.Is(".") && k >= 3 && t[k - 2].Kind == TokenKind.Identifier && t[k - 3].Is("on") && k >= 4 && t[k - 4].Is("}"))
            {
                occs[n] = o with { Roles = o.Roles | OccurrenceRole.Catch }; // on prefix.X catch
            }
            else if (d.Kind is DeclKind.Variable or DeclKind.Field or DeclKind.Property or DeclKind.Parameter or DeclKind.LocalVariable)
            {
                occs[n] = o with { Access = DataAccess(t, k, enclosingOpen, closeOf) };
            }
        }
    }

    /// <summary>Write for an assignment target, read and write for a compound assignment or <c>++</c>/<c>--</c>, read for any other value use.</summary>
    private static SymbolRole DataAccess(List<Token> t, int k, int[] enclosingOpen, int[] closeOf)
    {
        var prev = k > 0 ? t[k - 1] : NoToken;
        var next = k + 1 < t.Count ? t[k + 1] : NoToken;
        if (next.Is(":") && (prev.Is("(") || prev.Is(",") || prev.Is("{")))
        {
            return SymbolRole.UnspecifiedSymbolRole; // a label or a map key position
        }

        if (next.Is("(") || next.Is("<") && SkipAngleTokens(t, k + 1) is var a && a < t.Count && t[a].Is("("))
        {
            return SymbolRole.UnspecifiedSymbolRole; // a function-typed value called: neither a call of a function nor a plain read
        }

        if (InPatternAssignment(t, k, enclosingOpen, closeOf))
        {
            return SymbolRole.UnspecifiedSymbolRole;
        }

        if (prev.Is("(") && next.Is("in") && k >= 2 && t[k - 2].Is("for")) { return SymbolRole.WriteAccess; }

        var run = OperatorRun(t, k + 1);
        if (run.StartsWith('=') && !run.StartsWith("==", StringComparison.Ordinal) && !run.StartsWith("=>", StringComparison.Ordinal))
        {
            return SymbolRole.WriteAccess;
        }

        if (CompoundAssignments.Any(op => run.StartsWith(op, StringComparison.Ordinal)) || run.StartsWith("++", StringComparison.Ordinal) || run.StartsWith("--", StringComparison.Ordinal))
        {
            return SymbolRole.ReadAccess | SymbolRole.WriteAccess;
        }

        if (!next.Is(".") && !next.Is("?.") && !next.Is("[") && IsIncrementedBefore(t, ChainStart(t, k)))
        {
            return SymbolRole.ReadAccess | SymbolRole.WriteAccess;
        }

        return SymbolRole.ReadAccess;
    }

    /// <summary>The punctuation written without spaces from token <paramref name="i"/> on (the lexer splits <c>+=</c> into <c>+</c> and <c>=</c>).</summary>
    private static string OperatorRun(List<Token> t, int i)
    {
        if (i >= t.Count || t[i].Kind != TokenKind.Punctuation) { return ""; }
        var text = t[i].Text;
        for (var j = i + 1; j < t.Count && t[j].Kind == TokenKind.Punctuation && t[j].Offset == t[j - 1].End && text.Length < 4; j++)
        {
            text += t[j].Text;
        }

        return text;
    }

    private static bool IsIncrementedBefore(List<Token> t, int s) =>
        s >= 2 && t[s - 2].End == t[s - 1].Offset && ((t[s - 1].Is("+") && t[s - 2].Is("+")) || (t[s - 1].Is("-") && t[s - 2].Is("-")))
        && !(s >= 3 && t[s - 3].Kind == TokenKind.Punctuation && t[s - 3].End == t[s - 2].Offset && t[s - 3].Text is "+" or "-");

    /// <summary>The first token of the qualified name ending at <paramref name="k"/> (<c>a.b.c</c>, <c>this.x</c>, <c>prefix.X</c>).</summary>
    private static int ChainStart(List<Token> t, int k)
    {
        var s = k;
        while (s >= 2 && (t[s - 1].Is(".") || t[s - 1].Is("?.")) && t[s - 2].Kind == TokenKind.Identifier) { s -= 2; }
        return s;
    }

    private static bool IsAnnotation(List<Token> t, int k)
    {
        var s = ChainStart(t, k);
        return s > 0 && t[s - 1].Is("@");
    }

    /// <summary>Whether the creation expression whose type name starts at <paramref name="k"/> is what a <c>throw</c> throws.</summary>
    private static bool IsThrown(List<Token> t, int k)
    {
        var s = ChainStart(t, k);
        if (s > 0 && (t[s - 1].Is("new") || t[s - 1].Is("const"))) { s--; }
        return s > 0 && t[s - 1].Is("throw");
    }

    /// <summary>Whether the token is inside a pattern being assigned to (<c>(a, b) = r;</c>, <c>[x, y] = l;</c>).</summary>
    private static bool InPatternAssignment(List<Token> t, int k, int[] enclosingOpen, int[] closeOf)
    {
        for (var open = enclosingOpen[k]; open >= 0; open = enclosingOpen[open])
        {
            var close = closeOf[open];
            if (close < 0 || close + 1 >= t.Count) { continue; }
            var run = OperatorRun(t, close + 1);
            var statementStart = open == 0 || t[open - 1].Is(";") || t[open - 1].Is("{") || t[open - 1].Is("}");
            if (statementStart && run.StartsWith('=') && !run.StartsWith("==", StringComparison.Ordinal) && !run.StartsWith("=>", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>For each token the innermost bracket opened before it and not yet closed (or -1), and for each opening bracket its closing one.</summary>
    private static (int[] EnclosingOpen, int[] CloseOf) Brackets(List<Token> t)
    {
        var enclosing = new int[t.Count];
        var closeOf = new int[t.Count];
        Array.Fill(closeOf, -1);
        var stack = new Stack<int>();
        for (var i = 0; i < t.Count; i++)
        {
            enclosing[i] = stack.Count > 0 ? stack.Peek() : -1;
            if (t[i].Kind != TokenKind.Punctuation) { continue; }
            switch (t[i].Text)
            {
                case "(" or "[" or "{": stack.Push(i); break;
                case ")" or "]" or "}" when stack.Count > 0: closeOf[stack.Pop()] = i; break;
            }
        }

        return (enclosing, closeOf);
    }

    /// <summary>The tokens of <c>import</c>, <c>export</c>, <c>part</c> and <c>library</c> directives (their names are not data).</summary>
    private static HashSet<int> DirectiveTokens(List<Token> t)
    {
        var result = new HashSet<int>();
        for (var i = 0; i < t.Count; i++)
        {
            if (t[i].Kind != TokenKind.Identifier || t[i].Text is not ("import" or "export" or "part" or "library") || (i > 0 && !(t[i - 1].Is(";") || t[i - 1].Is("}"))))
            {
                continue;
            }

            for (; i < t.Count && !t[i].Is(";"); i++) { result.Add(i); }
        }

        return result;
    }
}
