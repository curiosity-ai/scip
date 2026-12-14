using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Pli.Syntax;

namespace ScipSharp.Indexer.Pli.Semantics;

/// <summary>A resolved name occurrence.</summary>
/// <param name="Token">The name token.</param>
/// <param name="Decl">What it refers to.</param>
/// <param name="Roles">SCIP symbol roles.</param>
/// <param name="OccurrenceRoles">What the reference does (<see cref="Occurrence.OccurrenceRoles"/>).</param>
internal sealed record RawOccurrence(Token Token, Decl Decl, int Roles, OccurrenceRole OccurrenceRoles = OccurrenceRole.UnspecifiedOccurrenceRole);

/// <summary>
/// Second pass: resolves the recorded token ranges against the block tree. Lookup walks from the innermost block outwards;
/// structure references may be fully or partially qualified (<c>A.B.C</c>, <c>A.C</c>, <c>C</c>) and follow
/// <c>LIKE</c>/<c>TYPE</c> templates. Unresolved names become built-in references, keywords (skipped), external entries
/// (CALL targets, <c>seg$entry</c>) or implicit declarations in the outermost procedure.
/// </summary>
internal sealed class Resolver(SymbolNamer namer, Func<string, string> normalize)
{
    private const int MaxTemplateDepth = 16;

    private readonly Dictionary<string, Decl> _implicitExternals = new(StringComparer.Ordinal);
    private Unit _unit = null!;
    private List<RawOccurrence> _out = null!;

    public List<RawOccurrence> Resolve(Unit unit)
    {
        _unit = unit;
        _out = [];
        _implicitExternals.Clear();
        _members.Clear();
        _cutMembers.Clear();
        foreach (var d in unit.Decls.ToList())
        {
            foreach (var t in d.Definitions)
            {
                _out.Add(new RawOccurrence(t, d, (int)SymbolRole.Definition));
            }

            foreach (var t in d.DeclarationReferences)
            {
                _out.Add(new RawOccurrence(t, d, 0));
            }
        }

        foreach (var site in unit.References)
        {
            Scan(site, site.Start, site.End, site.Mode == RefMode.Attributes, depth0: true, first: true);
        }

        return _out;
    }

    /// <summary>Declarations created while resolving (implicit declarations and implicit external entries).</summary>
    public IEnumerable<Decl> ImplicitExternals => _implicitExternals.Values;

    /// <param name="byReference">The range is the arguments of a procedure: the data passed may be read or written.</param>
    private void Scan(RefSite s, int from, int to, bool attributes, bool depth0, bool first, bool byReference = false)
    {
        // Parentheses and call arguments recurse: on pathological nesting leave the inner names unresolved.
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return;
        }

        var t = s.Tokens;
        var j = from;
        var isFirstChain = first;
        var sqlInto = false;
        while (j < to)
        {
            var tok = t[j];
            if (tok.Is("("))
            {
                var close = UnitParser.MatchParen(t, j, to);
                Scan(s, j + 1, close, attributes: false, depth0: false, first: false, byReference);
                j = close + 1;
                continue;
            }

            if (s.Mode == RefMode.Sql)
            {
                if (tok.Is(":") && j + 1 < to && t[j + 1].IsIdent)
                {
                    j = Chain(s, j + 1, to, attributes, depth0, ref isFirstChain, byReference, SqlHostAccess(s, sqlInto));
                    continue;
                }

                if (tok.IsWord("INTO"))
                {
                    sqlInto = true;
                }
                else if (tok.IsWord("FROM") || tok.IsWord("WHERE") || tok.IsWord("USING"))
                {
                    sqlInto = false;
                }

                j++;
                continue;
            }

            if (!tok.IsIdent)
            {
                j++;
                continue;
            }

            if (attributes && (Keywords.Attributes.Contains(tok.Text) || Keywords.AttributeListAttributes.Contains(tok.Text)) && !IsDeclared(s, tok))
            {
                j++;
                if (j < to && t[j].Is("("))
                {
                    var close = UnitParser.MatchParen(t, j, to);
                    if (!Keywords.OpaqueAttributes.Contains(tok.Text))
                    {
                        Scan(s, j + 1, close, Keywords.AttributeListAttributes.Contains(tok.Text), depth0: false, first: false);
                    }

                    j = close + 1;
                }

                continue;
            }

            if (depth0 && s.Options is { } options && options.Contains(tok.Text))
            {
                j++;
                continue;
            }

            j = Chain(s, j, to, attributes, depth0, ref isFirstChain, byReference);
        }
    }

    /// <summary>
    /// A host variable of EXEC SQL: written after INTO in SELECT / FETCH, read elsewhere in SELECT, FETCH, INSERT, UPDATE, DELETE,
    /// DECLARE and OPEN; in any other statement (CALL, SET, VALUES, …) its direction is unknown.
    /// </summary>
    private static SymbolRole SqlHostAccess(RefSite s, bool into)
    {
        var verb = s.Start < s.End && s.Tokens[s.Start].IsIdent ? s.Tokens[s.Start].Text.ToUpperInvariant() : "";
        return verb switch
        {
            "SELECT" or "FETCH" when into => SymbolRole.WriteAccess,
            "SELECT" or "FETCH" or "INSERT" or "UPDATE" or "DELETE" or "DECLARE" or "OPEN" => SymbolRole.ReadAccess,
            _ => SymbolRole.UnspecifiedSymbolRole,
        };
    }

    /// <summary>Declarations whose value a reference reads or writes.</summary>
    private static bool IsData(Decl d) => d.Kind is DeclKind.Variable or DeclKind.Member or DeclKind.Parameter or DeclKind.Implicit;

    /// <summary>Declarations a reference with arguments (or the target of CALL) calls.</summary>
    private static bool IsProcedure(Decl d) => d.Kind is DeclKind.Procedure or DeclKind.Entry or DeclKind.EntryDeclaration or DeclKind.Generic;

    /// <summary>True when an attribute keyword is redeclared as a program name (BUILTIN declarations do not count).</summary>
    private bool IsDeclared(RefSite s, Token tok) =>
        Lookup(s.Block, [normalize(tok.Text)], s.Preprocessor) is [{ Kind: not DeclKind.Builtin }, ..];

    /// <summary>Parses a reference <c>a(args).b.c(args)</c> at <paramref name="j"/>, resolves it and scans the arguments.</summary>
    private int Chain(RefSite s, int j, int to, bool attributes, bool depth0, ref bool isFirstChain, bool byReference,
        SymbolRole? sqlAccess = null)
    {
        var t = s.Tokens;
        var parts = new List<Token> { t[j] };
        var args = new List<(int, int)>();
        j++;
        while (j < to)
        {
            if (t[j].Is("("))
            {
                var close = UnitParser.MatchParen(t, j, to);
                args.Add((j + 1, close));
                j = close + 1;
                continue;
            }

            if (j + 1 < to && t[j].Is(".") && t[j + 1].IsIdent)
            {
                parts.Add(t[j + 1]);
                j += 2;
                continue;
            }

            break;
        }

        var call = s.Mode == RefMode.Call && isFirstChain && depth0;
        var write = s.Write && depth0;
        isFirstChain = false;
        var access = sqlAccess
                     ?? (write ? SymbolRole.WriteAccess | (s.Compound ? SymbolRole.ReadAccess : 0)
                         : !byReference && (s.Read || (s.Write && !depth0)) ? SymbolRole.ReadAccess
                         : SymbolRole.UnspecifiedSymbolRole);
        var target = ResolveChain(s, parts, args.Count > 0, call, write, attributes, access);

        // the arguments of a procedure are passed by reference, those of a pseudovariable assigned to are written
        var argumentsByReference = byReference || target is not null && (IsProcedure(target) || (write && target.Kind == DeclKind.Builtin));
        foreach (var (a, b) in args)
        {
            Scan(s, a, b, attributes: false, depth0: false, first: false, argumentsByReference);
        }

        return j;
    }

    /// <summary>Resolves a reference and records its occurrences; returns what its last name refers to (null if nothing).</summary>
    private Decl? ResolveChain(RefSite s, List<Token> parts, bool hasArgs, bool call, bool write, bool attributes, SymbolRole access)
    {
        var names = parts.ConvertAll(p => normalize(p.Text));
        var match = Lookup(s.Block, names, s.Preprocessor);
        if (match is not null)
        {
            Emit(s, parts, match, hasArgs, call, write, attributes, access);
            return match.Count >= parts.Count ? match[parts.Count - 1] : null;
        }

        if (parts.Count > 1 && Lookup(s.Block, [names[0]], s.Preprocessor) is { } head)
        {
            Emit(s, [parts[0]], head, hasArgs, call, write, attributes, access);
            return null;
        }

        if (s.Mode is RefMode.DeclaredOnly or RefMode.Exports or RefMode.Sql || attributes || s.Preprocessor)
        {
            return null;
        }

        var tok = parts[0];
        var name = names[0];
        Decl decl;
        if (call || name.IndexOf('$', 1) > 0)
        {
            decl = External(tok, name);
        }
        else if (hasArgs && namer.Globals.TryGetValue(name, out var global))
        {
            decl = global;
        }
        else if (Keywords.Builtins.Contains(name))
        {
            decl = namer.Builtin(tok.Text, name);
        }
        else if (Keywords.IsKeyword(name) || (s.FormatItems && Keywords.FormatItems.Contains(name)))
        {
            return null;
        }
        else
        {
            var outer = s.Block.Outermost;
            decl = new Decl(name, tok.Text, DeclKind.Implicit, outer) { Signature = $"{tok.Text} (implicitly declared)" };
            outer.Add(decl);
            _unit.Decls.Add(decl);
        }

        _out.Add(Occurrence(s, tok, decl, hasArgs, call, write, attributes, access));
        return decl;
    }

    /// <summary>
    /// The occurrence of a reference to <paramref name="decl"/>: the access only on data; <see cref="OccurrenceRole.Call"/> on a
    /// procedure or entry that is the target of CALL or is referenced with arguments in an expression (a function reference);
    /// <see cref="OccurrenceRole.Raise"/> / <see cref="OccurrenceRole.Catch"/> on a declared condition of SIGNAL / ON.
    /// </summary>
    private static RawOccurrence Occurrence(RefSite s, Token tok, Decl decl, bool hasArgs, bool call, bool write, bool attributes, SymbolRole access)
    {
        var role = OccurrenceRole.UnspecifiedOccurrenceRole;
        if (IsProcedure(decl) && !write && !attributes && !s.Preprocessor
            && (call || (hasArgs && s.Mode is RefMode.Expression or RefMode.Call)))
        {
            role = OccurrenceRole.Call;
        }
        else if (decl.Kind == DeclKind.Condition)
        {
            role = s.ConditionRole;
        }

        return new RawOccurrence(tok, decl, IsData(decl) ? (int)access : 0, role);
    }

    private Decl External(Token tok, string name)
    {
        if (namer.Globals.TryGetValue(name, out var global))
        {
            return global;
        }

        if (!_implicitExternals.TryGetValue(name, out var d))
        {
            d = new Decl(name, tok.Text, DeclKind.EntryDeclaration, _unit.Root)
            {
                Symbol = namer.ExternalEntrySymbol(name),
                Signature = $"DCL {tok.Text} ENTRY EXTERNAL (implicitly declared)",
                IsExternal = true,
            };
            _implicitExternals[name] = d;
        }

        return d;
    }

    /// <summary>Records a resolved reference: the qualifiers of <c>a.b.c</c> are named, only the last name gets roles.</summary>
    private void Emit(RefSite s, List<Token> parts, List<Decl> match, bool hasArgs, bool call, bool write, bool attributes, SymbolRole access)
    {
        for (var k = 0; k < parts.Count && k < match.Count; k++)
        {
            _out.Add(k == parts.Count - 1 ? Occurrence(s, parts[k], match[k], hasArgs, call, write, attributes, access) : new RawOccurrence(parts[k], match[k], 0));
        }
    }

    /// <summary>
    /// Finds the declarations matching a (possibly partially) qualified name: innermost block first; within a block the
    /// match with the fewest omitted qualification levels wins.
    /// </summary>
    internal List<Decl>? Lookup(Block block, List<string> names, bool preprocessor)
    {
        if (!preprocessor && names.Count == 1 && _unit.Preprocessor.TryGetValue(names[0], out var pp))
        {
            return [pp];
        }

        for (var b = block; b is not null; b = b.Parent)
        {
            if (!b.ByName.TryGetValue(names[0], out var candidates))
            {
                continue;
            }

            List<Decl>? best = null;
            var bestScore = int.MaxValue;
            Dictionary<(Decl, int), (List<Decl>? Path, int Score)> memo = [];
            foreach (var c in candidates)
            {
                var (rest, score) = Match(c, names, 1, memo);
                if (rest is not null && score + (c.Level > 1 ? 1 : 0) < bestScore)
                {
                    best = [c, .. rest];
                    bestScore = score + (c.Level > 1 ? 1 : 0);
                }
            }

            if (best is not null)
            {
                return best;
            }
        }

        if (preprocessor && names.Count == 1 && _unit.Preprocessor.TryGetValue(names[0], out var ppd))
        {
            return [ppd];
        }

        return null;
    }

    /// <summary>
    /// The best way to qualify <paramref name="names"/> from <paramref name="i"/> on below <paramref name="decl"/>: the
    /// matched members and the levels they skip. Fewest skipped levels wins, the first in declaration order on a tie.
    /// Memoised per lookup by (member, position), so a structure built from shared LIKE templates is walked once.
    /// </summary>
    private (List<Decl>? Path, int Score) Match(Decl decl, List<string> names, int i, Dictionary<(Decl, int), (List<Decl>? Path, int Score)> memo)
    {
        if (i == names.Count)
        {
            return ([], 0);
        }

        if (memo.TryGetValue((decl, i), out var known))
        {
            return known;
        }

        (List<Decl>? Path, int Score) best = (null, int.MaxValue);
        if (MembersByName(decl).TryGetValue(names[i], out var hits))
        {
            foreach (var (child, skipped) in hits)
            {
                var (rest, score) = Match(child, names, i + 1, memo);
                if (rest is not null && skipped + score < best.Score)
                {
                    best = ([child, .. rest], skipped + score);
                }
            }
        }

        memo[(decl, i)] = best;
        return best;
    }

    /// <summary>
    /// Every structure member reachable below <paramref name="decl"/> (through LIKE/TYPE templates too), by name, with the
    /// fewest levels skipped to reach it, in declaration order. Memoised by identity: a template's members are shared by
    /// every structure declared LIKE it, so enumerating paths instead of members was exponential in the nesting.
    /// </summary>
    private Dictionary<string, List<(Decl Child, int Skipped)>> MembersByName(Decl decl)
    {
        if (_members.TryGetValue(decl, out var index) || _cutMembers.TryGetValue(decl, out index))
        {
            return index;
        }

        if (!_membersInProgress.Add(decl) || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            _guardHits++; // a template cycle that no ancestor check caught, or pathological depth
            return [];
        }

        var hits = _guardHits;
        index = new Dictionary<string, List<(Decl Child, int Skipped)>>(StringComparer.Ordinal);
        Dictionary<Decl, int> position = [];
        void Add(Decl member, int skipped)
        {
            if (!index.TryGetValue(member.Name, out var list))
            {
                index[member.Name] = list = [];
            }

            if (position.TryGetValue(member, out var at))
            {
                if (skipped < list[at].Skipped)
                {
                    list[at] = (member, skipped);
                }

                return;
            }

            position[member] = list.Count;
            list.Add((member, skipped));
        }

        try
        {
            foreach (var c in EffectiveChildren(decl))
            {
                Add(c, 0);
                foreach (var list in MembersByName(c).Values)
                {
                    foreach (var (member, skipped) in list)
                    {
                        if (skipped + 1 < MaxTemplateDepth)
                        {
                            Add(member, skipped + 1);
                        }
                    }
                }
            }
        }
        finally
        {
            _membersInProgress.Remove(decl);
        }

        // a result a guard cut short is kept only for the rest of the outermost computation, never as if it were complete
        (hits == _guardHits ? _members : _cutMembers)[decl] = index;
        if (_membersInProgress.Count == 0)
        {
            _cutMembers.Clear();
        }

        return index;
    }

    private readonly Dictionary<Decl, Dictionary<string, List<(Decl Child, int Skipped)>>> _members = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Decl, Dictionary<string, List<(Decl Child, int Skipped)>>> _cutMembers = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<Decl> _membersInProgress = new(ReferenceEqualityComparer.Instance);

    /// <summary>Times a guard (template cycle, stack check) cut a computation short.</summary>
    private int _guardHits;

    private List<Decl> EffectiveChildren(Decl decl)
    {
        if (decl.Children.Count > 0)
        {
            return decl.Children;
        }

        return Template(decl)?.Children ?? [];
    }

    private Decl? Template(Decl decl)
    {
        if (decl.TemplateResolved)
        {
            return decl.ResolvedTemplate;
        }

        var chain = decl.LikeTarget ?? decl.TypeTarget;
        if (chain is not { Count: > 0 })
        {
            decl.TemplateResolved = true;
            return null;
        }

        if (!_templatesInProgress.Add(decl) || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            _guardHits++; // `dcl 1 a, 2 b like c; dcl 1 c, 2 d like a;`: a cycle between templates
            return null;
        }

        var hits = _guardHits;
        Decl? template;
        try
        {
            var path = Lookup(decl.Block, chain.ConvertAll(c => normalize(c.Text)), preprocessor: false);
            template = path is { Count: > 0 } ? path[^1] : null;
        }
        finally
        {
            _templatesInProgress.Remove(decl);
        }

        // a structure cannot be LIKE itself or a structure that contains it: `dcl 1 n, 2 l like n` is a cycle
        for (var a = decl; a is not null && template is not null; a = a.Parent)
        {
            if (a == template)
            {
                template = null;
            }
        }

        if (hits == _guardHits)
        {
            decl.TemplateResolved = true;
            decl.ResolvedTemplate = template;
        }

        return template;
    }

    private readonly HashSet<Decl> _templatesInProgress = new(ReferenceEqualityComparer.Instance);
}
