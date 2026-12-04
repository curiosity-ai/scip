using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Lean.Syntax;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>
/// Terms and tactic blocks: local binders and the identifiers they shadow. There is no elaborator, so binders are found
/// syntactically (<c>fun</c>, <c>∀</c>/<c>∃</c>/big-operator binder notation, <c>let</c>/<c>have</c>, match alternatives,
/// and the binding tactics: <c>intro</c>, <c>obtain</c>, <c>rcases … with</c>, <c>case … =&gt;</c>, …), each in scope from
/// where it is introduced to the end of its enclosing bracket — or, for term binders, to the next comma or
/// match alternative at the same depth.
/// </summary>
internal sealed partial class FileAnalyzer
{
    private enum ScopeEnd
    {
        /// <summary>Until the walker is reset (declaration binders).</summary>
        Never,

        /// <summary>Until the enclosing bracket closes (tactic binders, <c>let</c>/<c>have</c>).</summary>
        Bracket,

        /// <summary>Until a comma or a closing bracket at the same depth (<c>fun</c>, <c>∀</c>, …).</summary>
        Comma,

        /// <summary>Until the next alternative at the same depth (match patterns).</summary>
        Alt,
    }

    private sealed class Scope(int depth, ScopeEnd end)
    {
        public int Depth { get; } = depth;

        public ScopeEnd End { get; } = end;

        public Dictionary<string, LocalVar> Vars { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>An active match-alternative context: <c>|</c> at <see cref="Depth"/> starts an alternative.</summary>
    private sealed record AltContext(int Depth, bool Tags);

    private readonly List<Scope> _scopes = [];
    private readonly List<AltContext> _alts = [];
    private int _depth;

    /// <summary>While walking a declaration header with <c>autoImplicit</c> on: where auto-bound implicits go.</summary>
    private Scope? _autoBoundScope;

    /// <summary>Depths at which a tactic awaits its <c>with</c> clause (true: alternatives with constructor tags follow).</summary>
    private readonly List<(int Depth, bool Tags)> _pendingWith = [];

    private readonly List<int> _pendingMatch = [];

    private static readonly HashSet<string> BinderNotations = new(StringComparer.Ordinal)
    {
        "∀", "∃", "∃!", "Π", "Σ", "Σ'", "Π'", "∑", "∏", "∑'", "∏'", "⋃", "⋂", "⨆", "⨅", "∫", "∮", "∀ᶠ", "∃ᶠ", "⨁", "∐", "⨂", "λ",
    };

    private static readonly HashSet<string> BinderPredicates = new(StringComparer.Ordinal)
    {
        ":", "∈", "∉", "⊆", "⊂", "⊇", "⊃", "<", "≤", ">", "≥", "≠", "in", "∣",
    };

    /// <summary>Tactics followed by binder patterns up to the end of the tactic.</summary>
    private static readonly HashSet<string> IntroTactics = new(StringComparer.Ordinal)
    {
        "intro", "intros", "rintro", "rintros", "introv", "rename_i", "ext", "ext1", "funext", "by_contra", "by_contra!",
        "by_contra'", "contrapose!", "rcongr", "intro!", "set!",
    };

    /// <summary>Tactics whose <c>with</c> clause binds names (with constructor tags when followed by <c>|</c> alternatives).</summary>
    private static readonly HashSet<string> WithTactics = new(StringComparer.Ordinal)
    {
        "rcases", "cases'", "induction'", "filter_upwards", "peel", "gcongr", "congr!", "lift", "wlog", "cases", "induction",
        "obtain", "set", "ext", "rcases'", "fin_cases", "refine_lift", "trans", "convert", "congrm", "choose",
    };

    private static readonly HashSet<string> TacticSeparators = new(StringComparer.Ordinal)
    {
        "by", ";", "<;>", "·", ".", "=>", "try", "all_goals", "any_goals", "repeat", "focus", "first", "|", "(", "iterate", "on_goal",
        "case", "next", "classical", "then", "else", "do",
    };

    private void BeginScopes()
    {
        _scopes.Clear();
        _alts.Clear();
        _pendingWith.Clear();
        _pendingMatch.Clear();
        _depth = 0;
    }

    private void EndScopes() => BeginScopes();

    private Scope PushScope(int depth, ScopeEnd end)
    {
        var s = new Scope(depth, end);
        _scopes.Add(s);
        return s;
    }

    private void PopScope(Scope s) => _scopes.Remove(s);

    private void PushAlt(int depth, bool tags) => _alts.Add(new AltContext(depth, tags));

    private LocalVar? Lookup(string name)
    {
        for (var i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].Vars.TryGetValue(name, out var v))
            {
                return v;
            }
        }

        for (var i = _frames.Count - 1; i >= 0; i--)
        {
            if (_frames[i].Variables.TryGetValue(name, out var v))
            {
                return v;
            }
        }

        return null;
    }

    private LocalVar DefineLocal(Token t, SymbolInformation.Types.Kind kind, string display)
    {
        var symbol = _doc!.NewLocal();
        var enclosing = _currentDecl is null ? "" : _ws.SymbolOf(_currentDecl);
        _doc.Info(symbol, () => new SymbolInformation { Kind = kind, DisplayName = display, EnclosingSymbol = enclosing });
        _doc.Add(t.Start, t.Parts is { Length: > 0 } p ? p[0].End : t.End, symbol, SymbolRole.Definition);
        return new LocalVar(display, symbol);
    }

    private void Bind(Scope scope, Token t, SymbolInformation.Types.Kind kind = SymbolInformation.Types.Kind.Variable)
    {
        if (!t.IsIdent || t.Parts!.Length != 1 || t.Text is "_" or "rfl")
        {
            return;
        }

        scope.Vars[t.Text] = DefineLocal(t, kind, t.Text);
    }

    // ---------------------------------------------------------------- binders of headers and `variable`

    /// <summary>
    /// Binder groups <c>(x y : T)</c>, <c>{x}</c>, <c>[inst : C]</c>, <c>⦃x⦄</c> and bare identifiers in [from, to). Names are
    /// defined in <paramref name="scope"/> as they appear, so later binder types see them.
    /// </summary>
    private void Binders(int from, int to, Scope scope, bool isVariable = false)
    {
        for (var i = from; i < to; i++)
        {
            var t = T(i);
            if (t.Kind == TokenKind.Symbol && t.Text is "(" or "{" or "[" or "⦃" or "⟨" && t.Match > i && t.Match <= to)
            {
                var close = t.Match;
                var colon = Scan(i + 1, close, j => T(j).Is(":") || T(j).Is(":="));
                if (t.Text == "[" && colon >= close)
                {
                    // [Group α]: an anonymous instance binder is a type
                    Walk(i + 1, close);
                    i = close;
                    continue;
                }

                if (t.Text == "{" && colon < close && T(colon).Is(":") && Scan(colon, close, j => T(j).Is("|")) < close)
                {
                    // a set-builder `{x : T | p}` is not a binder group
                    Walk(i, close + 1);
                    i = close;
                    continue;
                }

                var nameEnd = colon < close ? colon : close;
                for (var j = i + 1; j < nameEnd; j++)
                {
                    var n = T(j);
                    if (!n.IsIdent)
                    {
                        continue;
                    }

                    if (isVariable && colon >= close && Lookup(n.Text) is { } existing)
                    {
                        // `variable (B)` updates the binder of an existing variable
                        _doc!.Add(n.Start, n.End, existing.Symbol);
                        continue;
                    }

                    Bind(scope, n, isVariable ? SymbolInformation.Types.Kind.Variable : SymbolInformation.Types.Kind.Parameter);
                }

                if (colon < close)
                {
                    Walk(colon + 1, close);
                }

                i = close;
                continue;
            }

            if (t.IsIdent && t.Parts!.Length == 1)
            {
                Bind(scope, t, SymbolInformation.Types.Kind.Parameter);
                continue;
            }

            if (t.Kind != TokenKind.Symbol || !t.Is("_"))
            {
                // anything else in a binder list (a stray type, `@`): walk it as a term
                Walk(i, i + 1);
            }
        }
    }

    // ---------------------------------------------------------------- terms

    private bool InTacticPosition(int i)
    {
        if (T(i).FirstOnLine || i == 0)
        {
            return true;
        }

        var prev = T(i - 1);
        return prev.Kind is TokenKind.Keyword or TokenKind.Symbol && TacticSeparators.Contains(prev.Text);
    }

    /// <summary>Is the <c>|</c> at <paramref name="bar"/> the start of a match alternative (a <c>=&gt;</c> follows at its depth)?</summary>
    private bool LooksLikeAlt(int bar, int end)
    {
        var col = T(bar).Column;
        for (var j = bar + 1; j < end; j++)
        {
            var t = T(j);
            if (t.Is("=>") || t.Is("↦"))
            {
                return true;
            }

            if (t.Is(":=") || (t.FirstOnLine && t.Column < col) || t.Text is ")" or "]" or "}" or "⟩")
            {
                return false;
            }

            if (t.Match > j && Lexer.Brackets.ContainsKey(t.Text))
            {
                j = t.Match;
            }
        }

        return false;
    }

    /// <summary>End of a tactic's argument list: before the next line, <c>;</c>, <c>&lt;;&gt;</c> or a closing bracket.</summary>
    private int TacticEnd(int from, int end, params string[] stops)
    {
        for (var j = from; j < end; j++)
        {
            var t = T(j);
            // a tactic's arguments end with its line (`intro` alone on a line takes nothing from the next)
            if (t.FirstOnLine && (j > from || (from > 0 && T(from - 1).Line != t.Line)))
            {
                return j;
            }

            if (t.Is(";") || t.Is("<;>") || t.Is("=>") || (t.Kind == TokenKind.Symbol && t.Text is ")" or "]" or "}" or "⟩" or ","))
            {
                return j;
            }

            if (stops.Contains(t.Text) && t.Kind is TokenKind.Keyword or TokenKind.Symbol)
            {
                return j;
            }

            if (t.Match > j && Lexer.Brackets.ContainsKey(t.Text))
            {
                j = Math.Min(t.Match, end - 1);
            }
        }

        return end;
    }

    /// <summary>
    /// Binds the names of a pattern in [from, to): rcases patterns, <c>fun</c> binders, match patterns. In a match pattern
    /// (<paramref name="match"/>) an applied identifier is a constructor (a reference); otherwise every atomic identifier
    /// outside a type ascription is a binder.
    /// </summary>
    private void Pattern(int from, int to, Scope scope, bool match)
    {
        // after a constructor head (`.rect a b`, `cons x xs`) the simple names are its arguments, hence binders
        var afterHead = false;
        for (var i = from; i < to; i++)
        {
            var t = T(i);
            if (t.Kind == TokenKind.Symbol && t.Text is "(" or "⟨" or "[" or "{" or "⦃" && t.Match > i && t.Match <= to)
            {
                var close = t.Match;
                var colon = Scan(i + 1, close, j => T(j).Is(":"));
                Pattern(i + 1, colon < close ? colon : close, scope, match);
                if (colon < close)
                {
                    Walk(colon + 1, close);
                }

                i = close;
                continue;
            }

            if (t.Is(":") && !match)
            {
                // `fun x : T => …`: the rest is the type
                Walk(i + 1, to);
                return;
            }

            if (t.Kind == TokenKind.DotIdent || t.Kind != TokenKind.Ident)
            {
                if (t.Kind == TokenKind.Keyword && t.Text is "with" or "using" or "at")
                {
                    Walk(i, to);
                    return;
                }

                afterHead = t.Kind == TokenKind.DotIdent || (afterHead && (t.Kind == TokenKind.Number || t.Is("_") || t.Is("@")));
                continue;
            }

            if (t.Parts!.Length > 1 || t.Text == "rfl")
            {
                ResolveIdent(t);
                afterHead = t.Parts.Length > 1;
                continue;
            }

            if (match && !afterHead)
            {
                var next = i + 1 < to ? T(i + 1) : null;
                var applied = next is not null && (next.Kind is TokenKind.Ident or TokenKind.Number or TokenKind.DotIdent or TokenKind.Hole
                    || next.Kind == TokenKind.Symbol && next.Text is "(" or "⟨" or "_" or "@");
                if (applied || ResolveGlobal([t.Text]).Decl is { Kind: DeclKind.Constructor })
                {
                    ResolveIdent(t);
                    afterHead = applied;
                    continue;
                }
            }

            Bind(scope, t);
        }
    }

    /// <summary>Walks the tokens [from, to) as terms / tactics, emitting references and introducing local binders.</summary>
    private void Walk(int from, int to)
    {
        if (Declaring)
        {
            return;
        }

        RuntimeHelpers.EnsureSufficientExecutionStack();
        var baseDepth = _depth;
        var i = from;
        while (i < to)
        {
            i = Step(i, to, baseDepth);
        }

        // unbalanced input: drop what was opened inside
        while (_depth > baseDepth)
        {
            CloseBracket();
        }
    }

    private void CloseBracket()
    {
        _scopes.RemoveAll(s => s.Depth >= _depth && s.Depth >= 0);
        _alts.RemoveAll(a => a.Depth >= _depth);
        _pendingWith.RemoveAll(a => a.Depth >= _depth);
        _pendingMatch.RemoveAll(a => a >= _depth);
        _depth--;
    }

    private int Step(int i, int to, int baseDepth)
    {
        var t = T(i);
        switch (t.Kind)
        {
            case TokenKind.DocComment or TokenKind.ModuleDoc or TokenKind.String or TokenKind.Char or TokenKind.Number
                or TokenKind.NameLiteral or TokenKind.Hole or TokenKind.DotIdent:
                return i + 1;
            case TokenKind.Ident:
                return Ident(i, to);
            case TokenKind.Keyword:
                return Keyword(i, to);
            default:
                break;
        }

        // symbols
        if (t.Is("@[") || t.Is("`(") || t.Is("%["))
        {
            return t.Match > i ? Math.Min(t.Match + 1, to) : i + 1;
        }

        // a project notation may use a bracket as its atom (`notation "⌊" x "⌋" => …`)
        if (_ws.NotationAtoms.TryGetValue(t.Text, out var bracketNotation))
        {
            _doc!.Add(t.Start, t.End, _ws.SymbolOf(bracketNotation));
        }

        if (Lexer.Brackets.ContainsKey(t.Text))
        {
            _depth++;
            return i + 1;
        }

        if (t.Text is ")" or "]" or "}" or "⟩" or "⦄" or "⟧" or "⌋" or "⌉" or "⁆")
        {
            if (_depth > baseDepth)
            {
                CloseBracket();
            }

            return i + 1;
        }

        if (t.Is(","))
        {
            _scopes.RemoveAll(s => s.Depth == _depth && s.End == ScopeEnd.Comma);
            return i + 1;
        }

        if (t.Is("|"))
        {
            if (_alts.LastOrDefault(a => a.Depth == _depth) is { } alt && LooksLikeAlt(i, to))
            {
                return Alternative(i, to, alt.Tags);
            }

            return i + 1;
        }

        if (BinderNotations.Contains(t.Text))
        {
            return BinderNotation(i, to);
        }

        return i + 1;
    }

    private int Keyword(int i, int to)
    {
        var t = T(i);
        if (_ws.NotationAtoms.TryGetValue(t.Text, out var notation))
        {
            _doc!.Add(t.Start, t.End, _ws.SymbolOf(notation));
            return i + 1;
        }

        switch (t.Text)
        {
            case "fun":
            case "λ":
                return Fun(i, to);
            case "let":
            case "have":
            case "suffices":
                return LetHave(i, to);
            case "match":
                _pendingMatch.Add(_depth);

                // `match h : e with`
                if (i + 2 < to && T(i + 1).IsIdent && T(i + 2).Is(":"))
                {
                    var s = PushScope(_depth, ScopeEnd.Bracket);
                    Bind(s, T(i + 1));
                    return i + 3;
                }

                return i + 1;
            case "with":
                return With(i, to);
            case "Type":
            case "Sort":
                // universe level names
                if (i + 1 < to && T(i + 1).IsIdent && T(i + 1).Parts!.Length == 1 && !T(i + 1).FirstOnLine)
                {
                    LevelName(T(i + 1));
                    return i + 2;
                }

                return i + 1;
            case "generalizing":
            case "at":
            case "using":
                return i + 1;
            default:
                return i + 1;
        }
    }

    private void LevelName(Token t)
    {
        if (Lookup(t.Text) is { } v)
        {
            _doc!.Add(t.Start, t.End, v.Symbol);
        }
        else if (_autoBoundScope is not null && IsStrictAutoBoundName(t.Text))
        {
            _autoBoundScope.Vars[t.Text] = DefineLocal(t, SymbolInformation.Types.Kind.TypeParameter, t.Text);
        }
    }

    private int With(int i, int to)
    {
        var matchIdx = _pendingMatch.LastIndexOf(_depth);
        if (matchIdx >= 0)
        {
            _pendingMatch.RemoveAt(matchIdx);
            PushAlt(_depth, tags: false);
            return i + 1;
        }

        var pending = _pendingWith.FindLastIndex(p => p.Depth == _depth);
        if (pending < 0)
        {
            return i + 1;
        }

        var tags = _pendingWith[pending].Tags;
        _pendingWith.RemoveAt(pending);
        if (i + 1 < to && T(i + 1).Is("|"))
        {
            PushAlt(_depth, tags: true);
            return i + 1;
        }

        if (tags && i + 1 < to && T(i + 1).FirstOnLine && T(i + 1).Is("|"))
        {
            PushAlt(_depth, tags: true);
            return i + 1;
        }

        // `with x hx`, `with ⟨x, hx⟩ | h`
        var end = TacticEnd(i + 1, to, "generalizing", "using");
        Pattern(i + 1, end, PushScope(_depth, ScopeEnd.Bracket), match: false);
        return end;
    }

    private int Fun(int i, int to)
    {
        if (i + 1 < to && T(i + 1).Is("|"))
        {
            PushAlt(_depth, tags: false);
            return i + 1;
        }

        var arrow = Scan(i + 1, to, j => T(j).Is("=>") || T(j).Is("↦") || T(j).Is(":="));
        if (arrow >= to || T(arrow).Is(":="))
        {
            return i + 1;
        }

        var scope = PushScope(_depth, ScopeEnd.Comma);
        Pattern(i + 1, arrow, scope, match: false);
        return arrow + 1;
    }

    private int BinderNotation(int i, int to)
    {
        // `∀ x y, P`, `∃ x ∈ s, P`, `∑ k ∈ range n, f k`, `∀ (x : α) [C x], P`
        var comma = -1;
        for (var j = i + 1; j < to && j < i + 400; j++)
        {
            var t = T(j);
            if (t.Is(","))
            {
                comma = j;
                break;
            }

            if (t.Is(":=") || t.Is("=>") || t.Is("↦") || t.Is("|") || t.Kind == TokenKind.Keyword && t.Text is "by" or "fun" or "have" or "let" or "with"
                || t.Kind == TokenKind.Symbol && t.Text is ")" or "]" or "}" or "⟩" or "⦄")
            {
                break;
            }

            if (t.Match > j && Lexer.Brackets.ContainsKey(t.Text))
            {
                j = t.Match;
            }
        }

        var first = i + 1 < to ? T(i + 1) : null;
        if (comma < 0 || first is null || !(first.IsIdent || first.Kind == TokenKind.Symbol && first.Text is "(" or "{" or "[" or "⦃" or "⟨" or "_"))
        {
            return i + 1;
        }

        var scope = PushScope(_depth, ScopeEnd.Comma);
        var predicate = Scan(i + 1, comma, j => T(j).Kind is TokenKind.Symbol or TokenKind.Keyword && BinderPredicates.Contains(T(j).Text));
        Binders(i + 1, predicate, scope);
        if (predicate < comma)
        {
            Walk(predicate + 1, comma);
        }

        return comma + 1;
    }

    private int LetHave(int i, int to)
    {
        var j = i + 1;
        if (j < to && T(j).IsIdent && T(j).Text == "rec")
        {
            j++;
        }

        if (j >= to)
        {
            return j;
        }

        var scope = PushScope(_depth, ScopeEnd.Bracket);
        var t = T(j);
        if (t.Is("⟨") && t.Match > j && t.Match < to)
        {
            Pattern(j + 1, t.Match, scope, match: false);
            return t.Match + 1;
        }

        if (t.IsIdent && t.Parts!.Length == 1)
        {
            // `have h (x : α) : T := …`: the name, then its binders up to the type / value
            var stop = Scan(j + 1, to, x => T(x).Is(":") || T(x).Is(":=") || T(x).Is("|") || T(x).FirstOnLine);
            var name = t;
            var paramScope = PushScope(_depth, ScopeEnd.Bracket);
            Binders(j + 1, stop, paramScope);
            Bind(scope, name);
            return stop;
        }

        return j;
    }

    private int Alternative(int bar, int to, bool tags)
    {
        _scopes.RemoveAll(s => s.Depth == _depth && s.End is ScopeEnd.Alt or ScopeEnd.Comma);
        var arrow = Scan(bar + 1, to, j => T(j).Is("=>") || T(j).Is("↦"));
        if (arrow >= to)
        {
            return bar + 1;
        }

        var scope = PushScope(_depth, ScopeEnd.Alt);
        var start = bar + 1;
        if (tags)
        {
            // `| succ n ih =>`, `| inl h =>`: the constructor tag is not a name in scope
            while (start < arrow && (T(start).Is("@") || T(start).Is("_")))
            {
                start++;
            }

            if (start < arrow && (T(start).IsIdent || T(start).Kind == TokenKind.DotIdent))
            {
                start++;
            }
        }

        Pattern(start, arrow, scope, match: !tags);
        return arrow + 1;
    }

    private int Ident(int i, int to)
    {
        var t = T(i);
        var atomic = t.Parts!.Length == 1;

        // named arguments `(x := e)` and structure-instance fields `{ x := e }`: parameter / field names
        if (i + 1 < to && T(i + 1).Is(":=") && i > 0 && (T(i - 1).Is("(") || T(i - 1).Is("{") || T(i - 1).Is(",") || T(i - 1).Is("with") || T(i).FirstOnLine))
        {
            return i + 1;
        }

        if (atomic && InTacticPosition(i) && Lookup(t.Text) is null)
        {
            var name = t.Text;
            if (IntroTactics.Contains(name) || (name is "case" or "case'" or "next"))
            {
                return IntroTactic(i, to);
            }

            if (name is "obtain" or "rcases" or "set" or "choose" or "choose!" or "by_cases" or "generalize" or "replace" or "wlog" or "haveI" or "letI" or "lift")
            {
                return BindingTactic(i, to);
            }

            if (WithTactics.Contains(name))
            {
                _pendingWith.Add((_depth, name is "cases" or "induction" or "rcases" or "obtain" or "cases'" or "induction'"));
            }
        }

        ResolveIdent(t);
        return i + 1;
    }

    private int IntroTactic(int i, int to)
    {
        var name = T(i).Text;
        var end = TacticEnd(i + 1, to);
        var start = i + 1;
        if (name is "case" or "case'")
        {
            // the goal tag
            while (start < end && (T(start).IsIdent || T(start).Is("_") || T(start).Kind == TokenKind.DotIdent) && start == i + 1)
            {
                start++;
            }
        }

        if (name is "by_contra" or "by_contra!" or "by_contra'" or "contrapose!")
        {
            var colon = Scan(start, end, j => T(j).Is(":"));
            Pattern(start, colon, PushScope(_depth, ScopeEnd.Bracket), match: false);
            if (colon < end)
            {
                Walk(colon + 1, end);
            }

            return end;
        }

        Pattern(start, end, PushScope(_depth, ScopeEnd.Bracket), match: false);
        return end;
    }

    private int BindingTactic(int i, int to)
    {
        var name = T(i).Text;
        var end = TacticEnd(i + 1, to, "with", "using");
        var scope = PushScope(_depth, ScopeEnd.Bracket);
        switch (name)
        {
            case "obtain":
            {
                // obtain ⟨x, hx⟩ | h : T := e
                var stop = Scan(i + 1, TacticEnd(i + 1, to), j => T(j).Is(":=") || T(j).Is(":"));
                Pattern(i + 1, stop, scope, match: false);
                return stop;
            }

            case "choose":
            case "choose!":
                Pattern(i + 1, end, scope, match: false);
                return end;
            case "rcases":
                _pendingWith.Add((_depth, false));
                if (i + 2 < to && T(i + 1).IsIdent && T(i + 2).Is(":"))
                {
                    Bind(scope, T(i + 1));
                    return i + 3;
                }

                return i + 1;
            case "set":
            case "by_cases":
            case "replace":
            case "haveI":
            case "letI":
            case "wlog":
            case "generalize":
            case "lift":
            {
                if (name is "set" or "wlog" or "lift")
                {
                    _pendingWith.Add((_depth, false));
                }

                if (name == "generalize")
                {
                    // generalize h : e = x
                    var eq = Scan(i + 1, TacticEnd(i + 1, to), j => T(j).Is("="));
                    if (eq + 1 < to && T(eq + 1).IsIdent)
                    {
                        if (T(i + 1).IsIdent && T(i + 2).Is(":"))
                        {
                            Bind(scope, T(i + 1));
                            Walk(i + 3, eq);
                        }
                        else
                        {
                            Walk(i + 1, eq);
                        }

                        Bind(scope, T(eq + 1));
                        return eq + 2;
                    }

                    return i + 1;
                }

                if (name == "lift")
                {
                    return i + 1;
                }

                if (i + 1 < to && T(i + 1).IsIdent && T(i + 1).Parts!.Length == 1 && i + 2 < to && (T(i + 2).Is(":") || T(i + 2).Is(":=")))
                {
                    Bind(scope, T(i + 1));
                    return i + 2;
                }

                if (name is "haveI" or "letI" or "replace")
                {
                    return LetHave(i, to);
                }

                return i + 1;
            }

            default:
                return i + 1;
        }
    }

    // ---------------------------------------------------------------- identifiers

    /// <summary>Unresolved atomic names that are tactics (or tactic keywords): never emitted as external symbols.</summary>
    internal static readonly HashSet<string> TacticNames = new(StringComparer.Ordinal)
    {
        "simp", "simp_all", "simpa", "simp?", "simp_rw", "simp_arith", "dsimp", "rw", "rwa", "rewrite", "erw", "nth_rw", "nth_rewrite",
        "rw_mod_cast", "exact", "exacts", "exact?", "exact_mod_cast", "apply", "apply?", "apply_fun", "apply_rules", "refine", "refine'",
        "intro", "intros", "rintro", "cases", "cases'", "rcases", "obtain", "induction", "induction'", "constructor", "use", "use!",
        "exists", "existsi", "norm_num", "norm_num1", "ring", "ring_nf", "ring1", "field_simp", "linarith", "nlinarith", "positivity",
        "omega", "decide", "native_decide", "tauto", "aesop", "aesop_cat", "gcongr", "grw", "congr", "congr!", "congrm", "ext", "ext1",
        "funext", "push_cast", "norm_cast", "assumption", "assumption_mod_cast", "contradiction", "exfalso", "trivial", "symm", "trans",
        "calc", "unfold", "unfold_let", "delta", "change", "specialize", "subst", "subst_vars", "by_cases", "by_contra", "by_contra!",
        "push_neg", "contrapose", "contrapose!", "filter_upwards", "choose", "choose!", "lift", "set", "generalize", "clear", "revert",
        "rename_i", "rename", "replace", "convert", "convert_to", "conv", "conv_lhs", "conv_rhs", "first", "repeat", "repeat'",
        "iterate", "all_goals", "any_goals", "focus", "on_goal", "case", "case'", "next", "swap", "rotate_left", "rotate_right",
        "pick_goal", "interval_cases", "fin_cases", "linear_combination", "polyrith", "bound", "fun_prop", "continuity",
        "measurability", "infer_instance", "split", "split_ifs", "split_ands", "constructorm", "casesm", "ac_rfl", "abel", "abel_nf",
        "group", "noncomm_ring", "module", "compute_degree", "monotonicity", "mono", "wlog", "peel", "classical", "haveI", "letI",
        "left", "right", "injection", "injections", "grind", "cutsat", "admit", "done", "skip", "stop", "clear_value", "solve_by_elim",
        "apply_assumption", "cancel_denoms", "zify", "qify", "rify", "lia", "show_term", "beta_reduce", "observe", "plausible",
        "bv_decide", "exact!", "apply!", "nontriviality", "inhabit", "borelize", "tfae_have", "tfae_finish", "fconstructor",
        "econstructor", "refine_lift", "simp_intro", "squeeze_scope", "says", "with_reducible", "rcongr", "introv", "rintros",
        "unfold_projs", "eta_reduce", "norm_num!", "field_simp!", "positivity!", "set!", "rfl", "eq_refl", "exact_rfl",
        "subsingleton", "aesop?", "decreasing_tactic", "decreasing_trivial", "simp_wf", "omega_nat", "norm_fin", "slim_check",
        "nlinarith!", "linarith!", "match_scalars", "module_nf", "reduce_mod_char", "extract_goal", "push", "fail_if_success",
        "guard_target", "guard_hyp", "success_if_fail_with_msg", "trace", "trace_state", "sorry", "constructor_matching",
        "and_intros", "refine_struct", "mfld_set_tac", "measurability!", "continuity?", "gcongr?", "says?", "hint", "count_heartbeats",
    };

    /// <summary>Resolves an identifier token: locals first, then project declarations, then an external name as written.</summary>
    private void ResolveIdent(Token t)
    {
        var parts = t.Parts!;
        var first = parts[0].Text;
        if (Lookup(first) is { } local)
        {
            _doc!.Add(t.Start, parts[0].End, local.Symbol);
            return;
        }

        // `this.mono`: the anonymous `have`'s hypothesis has no binding occurrence, and the rest are projections
        if (first == "this")
        {
            return;
        }

        var names = parts.Select(static p => p.Text).ToList();
        var r = ResolveGlobal(names);
        if (r.Decl is not null)
        {
            _doc!.Add(t.Start, parts[r.Consumed - 1].End, _ws.SymbolOf(r.Decl));
            return;
        }

        if (r.External is not null)
        {
            ExternalOccurrence(t.Start, parts[r.Consumed - 1].End, r.External);
            return;
        }

        if (parts.Length == 1 && _autoBoundScope is not null && IsStrictAutoBoundName(first))
        {
            _autoBoundScope.Vars[first] = DefineLocal(t, SymbolInformation.Types.Kind.TypeParameter, first);
            return;
        }

        if (parts.Length == 1 && (TacticNames.Contains(first) || first == "_"))
        {
            return;
        }

        var written = Workspace.JoinName(names.Where(static p => p != "_root_"));
        if (written.Length > 0)
        {
            ExternalOccurrence(t.Start, t.End, written);
        }
    }
}
