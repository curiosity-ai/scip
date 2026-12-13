using System.Globalization;
using System.Text;
using ScipSharp.Indexer.Lean.Syntax;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>
/// Walks the commands of one file, keeping Lean's scope state (namespaces, sections, <c>open</c>, <c>variable</c>,
/// <c>universe</c>). Pass 1 (<see cref="Declare"/>) registers declarations, namespaces, aliases and notations in the
/// <see cref="Workspace"/>; pass 2 (<see cref="Resolve"/>) replays the same scopes and emits occurrences.
/// </summary>
internal sealed partial class FileAnalyzer
{
    private readonly Workspace _ws;
    private readonly LeanFile _file;
    private readonly List<Token> _t;
    private readonly DocumentBuilder? _doc;
    private readonly Func<string, SymbolInformation>? _external;
    private bool Declaring => _doc is null;

    /// <summary>The declaration whose header/body is being walked (enclosing symbol of locals).</summary>
    private Decl? _currentDecl;

    private FileAnalyzer(Workspace ws, LeanFile file, DocumentBuilder? doc, Func<string, SymbolInformation>? external)
    {
        _ws = ws;
        _file = file;
        _t = file.Tokens;
        _doc = doc;
        _external = external;
        _frames.Add(new Frame { Kind = "root", Namespace = "" });
    }

    /// <summary>Pass 1: registers the file's declarations, namespaces, aliases and notations.</summary>
    public static void Declare(Workspace ws, LeanFile file) => new FileAnalyzer(ws, file, null, null).Run();

    /// <summary>Pass 2: emits the document. <paramref name="external"/> records external symbols (shared by all documents).</summary>
    public static Document Resolve(Workspace ws, LeanFile file, Func<string, SymbolInformation> external)
    {
        var doc = new DocumentBuilder(file);
        var analyzer = new FileAnalyzer(ws, file, doc, external);
        analyzer.Run();
        return doc.Build();
    }

    private void Run()
    {
        if (!Declaring)
        {
            // the module itself
            var module = Workspace.ModuleSymbol(_file.Module, _file.Package);
            _doc!.Info(module, () => new SymbolInformation { Kind = SymbolInformation.Types.Kind.Module, DisplayName = _file.Module });
            _doc.Add(0, 0, module, SymbolRole.Definition, (0, _file.Text.Length));
        }

        List<OpenDecl>? pendingIn = null;
        foreach (var cmd in _file.Commands)
        {
            Frame? temp = null;
            if (pendingIn is not null)
            {
                temp = new Frame { Kind = "in", Namespace = CurrentNamespace };
                temp.Opens.AddRange(pendingIn);
                _frames.Add(temp);
                pendingIn = null;
            }

            try
            {
                pendingIn = Command(cmd);
            }
            catch (InsufficientExecutionStackException)
            {
                // too deeply nested to walk: the command keeps what was emitted so far
            }

            if (temp is not null && _frames.Contains(temp))
            {
                _frames.Remove(temp);
            }
        }
    }

    private Token T(int i) => _t[i];

    private bool At(int i, string text) => i < _t.Count && _t[i].Is(text);

    /// <summary>Processes a command; returns the opens of a trailing <c>in</c> (they apply to the next command only).</summary>
    private List<OpenDecl>? Command(Command cmd)
    {
        _currentDecl = null;
        var k = cmd.KeywordIndex;
        switch (cmd.Keyword)
        {
            case "import":
                Import(cmd);
                return null;
            case "namespace":
                Namespace(cmd);
                return null;
            case "section":
                _frames.Add(new Frame { Kind = "section", Label = k + 1 < cmd.End && T(k + 1).IsIdent ? T(k + 1).Name : null, Namespace = CurrentNamespace });
                return null;
            case "mutual":
                _frames.Add(new Frame { Kind = "mutual", Namespace = CurrentNamespace });
                return null;
            case "end":
                End(cmd);
                return null;
            case "open":
                return Open(cmd);
            case "set_option":
                return SetOption(cmd);
            case "export":
                Export(cmd);
                return null;
            case "variable":
            case "universe":
                Variables(cmd);
                return null;
            case "include":
            case "omit":
                if (!Declaring)
                {
                    Walk(k + 1, cmd.End);
                }

                return null;
            case "attribute":
                Attribute(cmd);
                return null;
            case "notation":
            case "notation3":
            case "infix":
            case "infixl":
            case "infixr":
            case "prefix":
            case "postfix":
            case "macro":
            case "syntax":
            case "elab":
                Notation(cmd);
                return null;
            case "alias":
                Alias(cmd);
                return null;
            case "macro_rules":
            case "elab_rules":
            case "declare_syntax_cat":
            case "module":
            case "prelude":
            case "binder_predicate":
            case "run_cmd":
            case "add_decl_doc":
                return null;
            default:
                if (CommandSplitter.DeclKeywords.Contains(cmd.Keyword))
                {
                    Declaration(cmd);
                    return null;
                }

                // #check, #eval, deriving instance, initialize, recall, ...: references only
                if (!Declaring)
                {
                    Walk(k + 1, cmd.End);
                }

                return null;
        }
    }

    // ---------------------------------------------------------------- module header

    private void Import(Command cmd)
    {
        for (var i = cmd.KeywordIndex + 1; i < cmd.End; i++)
        {
            var t = T(i);
            if (!t.IsIdent || Declaring)
            {
                continue;
            }

            var module = t.Name;
            if (_ws.Modules.TryGetValue(module, out var target))
            {
                var symbol = Workspace.ModuleSymbol(target.Module, target.Package);
                _doc!.Add(t.Start, t.End, symbol, SymbolRole.Import);
            }
            else
            {
                var symbol = Workspace.ModuleSymbol(module, _ws.Env.FindModule(module)?.Package);
                External(symbol, SymbolInformation.Types.Kind.Module, module);
                _doc!.Add(t.Start, t.End, symbol, SymbolRole.Import);
            }
        }
    }

    // ---------------------------------------------------------------- namespaces and sections

    private void Namespace(Command cmd)
    {
        var k = cmd.KeywordIndex;
        if (k + 1 >= cmd.End || !T(k + 1).IsIdent)
        {
            return;
        }

        var id = T(k + 1);
        foreach (var part in id.Parts!)
        {
            var ns = Join(CurrentNamespace, Workspace.Escape(part.Text));
            if (part.Text == "_root_")
            {
                continue;
            }

            _frames.Add(new Frame { Kind = "namespace", Label = part.Text, Namespace = ns });
            if (Declaring)
            {
                _ws.Namespaces.Add(ns);
            }
            else
            {
                NamespaceOccurrence(part.Start, part.End, ns, SymbolRole.Definition);
            }
        }
    }

    private void NamespaceOccurrence(int start, int end, string ns, SymbolRole role)
    {
        var symbol = _ws.NamespaceSymbol(ns, _file.Package);
        if (!_ws.IsType(ns))
        {
            _doc!.Info(symbol, () => new SymbolInformation
            {
                Kind = SymbolInformation.Types.Kind.Namespace,
                DisplayName = ns,
            });
        }
        else
        {
            role &= ~SymbolRole.Definition;
        }

        _doc!.Add(start, end, symbol, role);
    }

    private void End(Command cmd)
    {
        var k = cmd.KeywordIndex;
        var id = k + 1 < cmd.End && T(k + 1).IsIdent && T(k + 1).Line == T(k).Line ? T(k + 1) : null;
        if (id is null)
        {
            // `end` of a section, a mutual block, or an anonymous scope
            PopFrame();
            return;
        }

        var parts = id.Parts!;
        if (_frames[^1].Kind == "section" && _frames[^1].Label == id.Name)
        {
            PopFrame();
            return;
        }

        for (var p = parts.Length - 1; p >= 0; p--)
        {
            if (_frames.Count <= 1)
            {
                return;
            }

            var frame = _frames[^1];
            if (!Declaring && frame.Kind == "namespace")
            {
                NamespaceOccurrence(parts[p].Start, parts[p].End, frame.Namespace, 0);
            }

            PopFrame();
        }
    }

    private void PopFrame()
    {
        // temporary `in` frames belong to the command they precede
        while (_frames.Count > 1 && _frames[^1].Kind == "in")
        {
            _frames.RemoveAt(_frames.Count - 1);
        }

        if (_frames.Count > 1)
        {
            _frames.RemoveAt(_frames.Count - 1);
        }
    }

    private List<OpenDecl>? Open(Command cmd)
    {
        var k = cmd.KeywordIndex;
        var end = cmd.End;
        var inIndex = -1;
        for (var i = k + 1; i < end; i++)
        {
            if (T(i).Is("in"))
            {
                inIndex = i;
                break;
            }
        }

        var stop = inIndex >= 0 ? inIndex : end;
        var opens = new List<OpenDecl>();
        var i0 = k + 1;
        if (At(i0, "scoped"))
        {
            i0++;
        }

        // open A (x y) / open A hiding x / open A renaming x → y / open A B C
        if (i0 + 1 < stop && T(i0).IsIdent && (T(i0 + 1).Is("(") || T(i0 + 1).Is("hiding") || T(i0 + 1).Is("renaming")))
        {
            var nsTok = T(i0);
            var ns = OpenNamespace(nsTok);
            var mode = T(i0 + 1).Text;
            if (mode == "(")
            {
                for (var i = i0 + 2; i < stop && !T(i).Is(")"); i++)
                {
                    if (T(i).IsIdent)
                    {
                        var target = Join(ns, T(i).Name);
                        opens.Add(OpenDecl.Explicit(T(i).Name, target));
                        MemberOccurrence(T(i), target);
                    }
                }
            }
            else if (mode == "hiding")
            {
                var hidden = new HashSet<string>(StringComparer.Ordinal);
                for (var i = i0 + 2; i < stop; i++)
                {
                    if (T(i).IsIdent)
                    {
                        hidden.Add(T(i).Name);
                        MemberOccurrence(T(i), Join(ns, T(i).Name));
                    }
                }

                opens.Add(OpenDecl.Simple(ns, hidden));
            }
            else
            {
                // renaming a → b, c → d
                for (var i = i0 + 2; i + 2 < stop; i++)
                {
                    if (T(i).IsIdent && (T(i + 1).Is("→") || T(i + 1).Is("->")) && T(i + 2).IsIdent)
                    {
                        var target = Join(ns, T(i).Name);
                        opens.Add(OpenDecl.Explicit(T(i + 2).Name, target));
                        MemberOccurrence(T(i), target);
                        if (!Declaring && _ws.Find(target, _file.Module) is { } d)
                        {
                            _doc!.Add(T(i + 2).Start, T(i + 2).End, _ws.SymbolOf(d));
                        }
                        else if (!Declaring && _ws.Env.Find(target) is not null)
                        {
                            ExternalOccurrence(T(i + 2).Start, T(i + 2).End, target);
                        }

                        i += 2;
                    }
                }
            }
        }
        else
        {
            for (var i = i0; i < stop; i++)
            {
                if (T(i).IsIdent)
                {
                    opens.Add(OpenDecl.Simple(OpenNamespace(T(i))));
                }
            }
        }

        if (inIndex >= 0)
        {
            // `open A in <term>` inside the same command, or `open A in` + next command
            if (inIndex + 1 < end)
            {
                var frame = new Frame { Kind = "in", Namespace = CurrentNamespace };
                frame.Opens.AddRange(opens);
                _frames.Add(frame);
                RestOfCommand(cmd, inIndex + 1);
                _frames.Remove(frame);
                return null;
            }

            return opens;
        }

        _frames[^1].Opens.AddRange(opens);
        return null;
    }

    /// <summary>The namespace an <c>open</c>ed identifier names (project namespace, or the name as written), with its occurrence.</summary>
    private string OpenNamespace(Token t)
    {
        var id = t.Name;
        if (Declaring)
        {
            // namespaces are not all known yet: keep the first candidate that is (pass 2 recomputes)
            return NamespaceCandidates(id).FirstOrDefault(IsKnownNamespace) ?? id;
        }

        var ns = ResolveNamespace(id);
        if (ns is not null && _ws.Namespaces.Contains(ns))
        {
            NamespaceOccurrence(t.Start, t.End, ns, 0);
            return ns;
        }

        // a dependency's namespace (full name, its package), else the name as written
        ns ??= id;
        var symbol = _ws.ExternalSymbolOf(ns, isNamespace: true);
        External(symbol, _ws.Env.IsType(ns) ? SymbolInformation.Types.Kind.Type : SymbolInformation.Types.Kind.Namespace, ns);
        _doc!.Add(t.Start, t.End, symbol);
        return ns;
    }

    /// <summary>An occurrence of <c>ns.x</c> named in an <c>open</c>/<c>export</c> list.</summary>
    private void MemberOccurrence(Token t, string full)
    {
        if (Declaring)
        {
            return;
        }

        if (_ws.Find(full, _file.Module) is { } d)
        {
            _doc!.Add(t.Start, t.End, _ws.SymbolOf(d));
        }
        else
        {
            ExternalOccurrence(t.Start, t.End, full);
        }
    }

    /// <summary>A command after <c>open … in</c> / <c>set_option … in</c> on the same command range.</summary>
    private void RestOfCommand(Command cmd, int from)
    {
        if (from >= cmd.End)
        {
            return;
        }

        var keyword = T(from);
        if (keyword.Kind == TokenKind.Keyword && (CommandSplitter.DeclKeywords.Contains(keyword.Text) || keyword.Text is "open" or "set_option" or "instance")
            || keyword.Kind == TokenKind.DocComment || keyword.Is("@[") || (keyword.Kind == TokenKind.Keyword && CommandSplitter.Modifiers.Contains(keyword.Text)))
        {
            var j = from;
            Token? doc = null;
            while (j < cmd.End && (T(j).Kind == TokenKind.DocComment || T(j).Is("@[") || (T(j).Kind == TokenKind.Keyword && CommandSplitter.Modifiers.Contains(T(j).Text))))
            {
                if (T(j).Kind == TokenKind.DocComment)
                {
                    doc = T(j);
                }

                j = T(j).Is("@[") && T(j).Match > 0 ? T(j).Match + 1 : j + 1;
            }

            if (j < cmd.End)
            {
                var inner = new Command
                {
                    Start = from,
                    End = cmd.End,
                    KeywordIndex = j,
                    Keyword = T(j).Text,
                    Doc = doc,
                    Private = Enumerable.Range(from, j - from).Any(x => T(x).Is("private")),
                    Protected = Enumerable.Range(from, j - from).Any(x => T(x).Is("protected")),
                };
                Command(inner);
                return;
            }
        }

        if (!Declaring)
        {
            Walk(from, cmd.End);
        }
    }

    private List<OpenDecl>? SetOption(Command cmd)
    {
        var k = cmd.KeywordIndex;
        if (k + 2 < cmd.End && T(k + 1).IsIdent && T(k + 1).Name is "autoImplicit" && T(k + 2).Kind is TokenKind.Ident or TokenKind.Keyword)
        {
            var on = T(k + 2).Text == "true";
            var inIndex = Enumerable.Range(k, cmd.End - k).FirstOrDefault(i => T(i).Is("in"), -1);
            if (inIndex < 0)
            {
                _frames[^1].AutoImplicit = on;
            }
        }

        for (var i = k + 1; i < cmd.End; i++)
        {
            if (T(i).Is("in"))
            {
                if (i + 1 < cmd.End)
                {
                    RestOfCommand(cmd, i + 1);
                    return null;
                }

                return [];
            }
        }

        return null;
    }

    private void Export(Command cmd)
    {
        var k = cmd.KeywordIndex;
        if (k + 1 >= cmd.End || !T(k + 1).IsIdent)
        {
            return;
        }

        var nsTok = T(k + 1);
        string ns;
        if (Declaring)
        {
            ns = NamespaceCandidates(nsTok.Name).FirstOrDefault(IsKnownNamespace) ?? nsTok.Name;
        }
        else
        {
            ns = OpenNamespace(nsTok);
        }

        for (var i = k + 2; i < cmd.End; i++)
        {
            if (!T(i).IsIdent)
            {
                continue;
            }

            var target = Join(ns, T(i).Name);
            if (Declaring)
            {
                _ws.Aliases.TryAdd(Join(CurrentNamespace, T(i).Name), target);
            }
            else
            {
                MemberOccurrence(T(i), target);
            }
        }
    }

    private void Attribute(Command cmd)
    {
        if (Declaring)
        {
            return;
        }

        var k = cmd.KeywordIndex;
        var i = k + 1;
        if (At(i, "[") && T(i).Match > i)
        {
            i = T(i).Match + 1;
        }

        Walk(i, cmd.End);
    }

    // ---------------------------------------------------------------- variable / universe

    private void Variables(Command cmd)
    {
        var frame = _frames[^1];
        if (Declaring)
        {
            return;
        }

        var k = cmd.KeywordIndex;
        if (cmd.Keyword == "universe")
        {
            for (var i = k + 1; i < cmd.End; i++)
            {
                if (T(i).IsIdent)
                {
                    frame.Variables[T(i).Name] = DefineLocal(T(i), SymbolInformation.Types.Kind.TypeParameter, T(i).Text);
                }
            }

            return;
        }

        BeginScopes();
        var scope = PushScope(_depth, ScopeEnd.Never);
        Binders(k + 1, cmd.End, scope, isVariable: true);
        foreach (var (name, v) in scope.Vars)
        {
            frame.Variables[name] = v;
        }

        EndScopes();
    }

    // ---------------------------------------------------------------- notations

    private static readonly HashSet<string> NotationKinds = new(StringComparer.Ordinal)
    {
        "notation", "notation3", "infix", "infixl", "infixr", "prefix", "postfix", "macro", "syntax", "elab",
    };

    /// <summary>The string atoms of a notation/macro/syntax head (the part Lean adds to the token table).</summary>
    internal static List<Token> NotationAtoms(List<Token> tokens, Command cmd, out int arrow)
    {
        var atoms = new List<Token>();
        arrow = cmd.End;
        for (var i = cmd.KeywordIndex + 1; i < cmd.End; i++)
        {
            var t = tokens[i];
            if (t.Is("=>"))
            {
                arrow = i;
                break;
            }

            if (t.Is("(") && i + 2 < cmd.End && tokens[i + 1].IsIdent && tokens[i + 1].Text is "name" or "priority" && tokens[i + 2].Is(":=") && t.Match > i)
            {
                i = t.Match;
                continue;
            }

            if (t.Kind == TokenKind.String)
            {
                var atom = Unquote(t.Text).Trim();
                if (atom.Length > 0 && !atom.Any(char.IsWhiteSpace))
                {
                    atoms.Add(t);
                }
            }
        }

        return atoms;
    }

    internal static string Unquote(string s) => s.Length >= 2 && s[0] == '"' && s[^1] == '"' ? s[1..^1].Replace("\\\"", "\"", StringComparison.Ordinal).Replace("\\\\", "\\", StringComparison.Ordinal) : s;

    private void Notation(Command cmd)
    {
        var k = cmd.KeywordIndex;
        var atoms = NotationAtoms(_t, cmd, out var arrow);
        string? explicitName = null;
        Token? nameTok = null;
        for (var i = k + 1; i < arrow; i++)
        {
            if (T(i).Is("(") && i + 3 < cmd.End && T(i + 1).IsIdent && T(i + 1).Text == "name" && T(i + 2).Is(":=") && T(i + 3).Kind is TokenKind.Ident or TokenKind.Keyword)
            {
                // the name may itself be one of the notation's atoms, which the re-lex made a keyword
                explicitName = T(i + 3).IsIdent ? T(i + 3).Name : T(i + 3).Text;
                nameTok = T(i + 3);
            }
        }

        var category = cmd.Keyword switch
        {
            "macro" or "syntax" or "elab" => CategoryOf(k, arrow, cmd.End) ?? "term",
            _ => "term",
        };

        Decl? decl = null;
        var key = atoms.Count > 0 ? atoms[0].Start : T(k).Start;
        if (Declaring)
        {
            if (atoms.Count == 0 && explicitName is null)
            {
                return;
            }

            var name = explicitName ?? GeneratedNotationName(category, k, arrow);
            var full = Join(CurrentNamespace, name);
            var baseName = full;
            for (var n = 1; _ws.Find(full, _file.Module) is not null; n++)
            {
                full = baseName + "_" + n.ToString(CultureInfo.InvariantCulture);
            }

            var span = nameTok is not null ? (nameTok.Start, nameTok.End) : atoms.Count > 0 ? (atoms[0].Start, atoms[0].End) : (T(k).Start, T(k).End);
            decl = new Decl
            {
                FullName = full,
                Kind = cmd.Keyword is "macro" or "elab" ? DeclKind.Macro : cmd.Keyword == "syntax" ? DeclKind.Syntax : DeclKind.Notation,
                File = _file,
                NameStart = span.Item1,
                NameEnd = span.Item2,
                EnclosingStart = T(cmd.Start).Start,
                EnclosingEnd = T(cmd.End - 1).End,
                Private = cmd.Private,
                Signature = Lexer.Squash(_file.Text[T(k).Start..(arrow < cmd.End ? T(arrow).Start : T(cmd.End - 1).End)]),
                Doc = DocText(cmd.Doc),
            };
            _ws.Add(decl);
            _file.DeclAt[key] = decl;
            foreach (var a in atoms)
            {
                _ws.AddAtom(Unquote(a.Text).Trim(), decl);
            }

            return;
        }

        if (!_file.DeclAt.TryGetValue(key, out decl))
        {
            return;
        }

        _currentDecl = decl;
        EmitDefinition(decl);

        // variables of the head are locals of the notation; the right-hand side is a term over them
        BeginScopes();
        var scope = PushScope(-1, ScopeEnd.Never);
        for (var i = k + 1; i < arrow; i++)
        {
            var t = T(i);
            if (t.Is("(") && t.Match > i && i + 1 < cmd.End && T(i + 1).IsIdent && T(i + 1).Text is "name" or "priority")
            {
                i = t.Match;
                continue;
            }

            // `notation`: every name is a variable (x:prec); `macro`/`elab`: only `x:cat`, a bare name is a category;
            // `syntax` has no variables
            var named = cmd.Keyword is "macro" or "elab"
                ? i + 1 < arrow && T(i + 1).Is(":") && !T(i + 1).SpaceBefore
                : cmd.Keyword != "syntax";
            if (named && t.IsIdent && t.Parts!.Length == 1 && !(i > 0 && T(i - 1).Is(":")))
            {
                scope.Vars[t.Name] = DefineLocal(t, SymbolInformation.Types.Kind.Parameter, t.Text);
            }
        }

        if (arrow < cmd.End && cmd.Keyword is "notation" or "notation3" or "infix" or "infixl" or "infixr" or "prefix" or "postfix")
        {
            Walk(arrow + 1, cmd.End);
        }
        else
        {
            // a macro's quotation: `$x` antiquotations refer to the head's variables
            for (var i = arrow + 1; i + 1 < cmd.End; i++)
            {
                if (T(i).Is("$") && T(i + 1).IsIdent && !T(i + 1).SpaceBefore && scope.Vars.TryGetValue(T(i + 1).Parts![0].Text, out var v))
                {
                    _doc!.Add(T(i + 1).Start, T(i + 1).Parts![0].End, v.Symbol);
                }
            }
        }

        EndScopes();
    }

    private string? CategoryOf(int k, int arrow, int end)
    {
        // `macro … : tactic =>`, `syntax … : term`: the last `: cat` of the head
        for (var i = Math.Min(arrow, end) - 1; i > k; i--)
        {
            if (T(i).IsIdent && T(i - 1).Is(":") && T(i - 1).SpaceBefore)
            {
                return T(i).Name;
            }
        }

        return null;
    }

    private string GeneratedNotationName(string category, int k, int arrow)
    {
        // approximates Lean's mkNameFromParserSyntax: category, then each atom, `_` for each argument
        var sb = new StringBuilder(category);
        for (var i = k + 1; i < arrow; i++)
        {
            var t = T(i);
            if (t.Is("(") && t.Match > i)
            {
                i = t.Match;
                continue;
            }

            if (t.Is(":") && i + 1 < arrow)
            {
                i++;
                continue;
            }

            if (t.Kind == TokenKind.String)
            {
                sb.Append(Unquote(t.Text).Trim());
            }
            else if (t.IsIdent && !(i > 0 && T(i - 1).Is(":")) && !(t.Text is "term" or "tactic" or "ident" or "num" or "str" or "max" or "arg" or "lead"))
            {
                sb.Append('_');
            }
        }

        if (k + 1 < arrow && T(k).Text is "infix" or "infixl" or "infixr" or "postfix")
        {
            sb.Insert(category.Length, '_');
        }

        if (T(k).Text is "infix" or "infixl" or "infixr" or "prefix")
        {
            sb.Append('_');
        }

        return Workspace.Escape(sb.ToString());
    }

    // ---------------------------------------------------------------- alias (Mathlib)

    private void Alias(Command cmd)
    {
        var k = cmd.KeywordIndex;
        if (k + 3 >= cmd.End || !T(k + 1).IsIdent || !T(k + 2).Is(":="))
        {
            if (!Declaring)
            {
                Walk(k + 1, cmd.End);
            }

            return;
        }

        var nameTok = T(k + 1);
        if (Declaring)
        {
            var decl = new Decl
            {
                FullName = DeclName(nameTok),
                Kind = DeclKind.Alias,
                File = _file,
                NameStart = nameTok.Start,
                NameEnd = nameTok.End,
                EnclosingStart = T(cmd.Start).Start,
                EnclosingEnd = T(cmd.End - 1).End,
                Private = cmd.Private,
                Protected = cmd.Protected,
                Signature = Lexer.Squash(_file.Text[T(k).Start..T(cmd.End - 1).End]),
                Doc = DocText(cmd.Doc),
            };
            _ws.Add(decl);
            _file.DeclAt[nameTok.Start] = decl;
            return;
        }

        if (_file.DeclAt.TryGetValue(nameTok.Start, out var d))
        {
            _currentDecl = d;
            EmitDefinition(d);
        }

        Walk(k + 3, cmd.End);
    }

    // ---------------------------------------------------------------- helpers

    private static string? DocText(Token? doc)
    {
        if (doc is null)
        {
            return null;
        }

        var text = doc.Text;
        text = text.StartsWith("/--", StringComparison.Ordinal) ? text[3..] : text;
        text = text.EndsWith("-/", StringComparison.Ordinal) ? text[..^2] : text;
        var lines = text.Replace("\r", "", StringComparison.Ordinal).Split('\n');
        var indent = lines.Skip(1).Where(static l => l.Trim().Length > 0).Select(static l => l.Length - l.TrimStart().Length).DefaultIfEmpty(0).Min();
        var sb = new StringBuilder();
        for (var i = 0; i < lines.Length; i++)
        {
            var line = i == 0 ? lines[i].Trim() : (lines[i].Length >= indent ? lines[i][indent..] : lines[i].TrimStart()).TrimEnd();
            sb.Append(line).Append('\n');
        }

        var result = sb.ToString().Trim();
        return result.Length == 0 ? null : result;
    }

    private void External(string symbol, SymbolInformation.Types.Kind kind, string displayName)
    {
        var info = _external!(symbol);
        if (info.Kind == SymbolInformation.Types.Kind.UnspecifiedKind)
        {
            info.Kind = kind;
        }

        if (info.DisplayName.Length == 0)
        {
            info.DisplayName = displayName;
        }
    }

    private void ExternalOccurrence(int start, int end, string name)
    {
        var symbol = _ws.ExternalSymbolOf(name);
        var dot = Workspace.LastDot(name);
        var display = dot < 0 ? name : name[(dot + 1)..];
        if (_ws.Env.Find(name) is { } c)
        {
            EnvExternal(symbol, c, display);
        }
        else
        {
            External(symbol, SymbolInformation.Types.Kind.UnspecifiedKind, display);
        }

        _doc!.Add(start, end, symbol);
    }

    /// <summary>Records a dependency's declaration: its kind when known and the docstring from its <c>.olean</c>.</summary>
    private void EnvExternal(string symbol, LeanEnvironment.Constant c, string displayName)
    {
        var info = _external!(symbol);
        if (info.DisplayName.Length == 0)
        {
            info.DisplayName = displayName;
            if (c.IsType)
            {
                info.Kind = SymbolInformation.Types.Kind.Type;
            }

            if (_ws.Env.DocOf(c) is { } doc)
            {
                info.Documentation.Add(doc);
            }
        }
    }
}
