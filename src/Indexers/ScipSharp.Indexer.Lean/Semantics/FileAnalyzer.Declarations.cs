using System.Globalization;
using System.Text;
using ScipSharp.Indexer.Lean.Syntax;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>Declarations: <c>def</c>, <c>theorem</c>, <c>lemma</c>, <c>abbrev</c>, <c>instance</c>, <c>axiom</c>, <c>opaque</c>,
/// <c>example</c>, <c>structure</c>/<c>class</c> with fields, <c>inductive</c> with constructors, and <c>where</c> declarations.</summary>
internal sealed partial class FileAnalyzer
{
    private sealed record Member(Token Name, int Start, int End, int Colon, Token? Doc, DeclKind Kind);

    /// <summary>The full name of a declaration written as <paramref name="id"/> in the current namespace.</summary>
    private string DeclName(Token id)
    {
        var parts = id.Parts!.Select(static p => p.Text).ToList();
        return parts[0] == "_root_" && parts.Count > 1
            ? Workspace.JoinName(parts.Skip(1))
            : Join(CurrentNamespace, Workspace.JoinName(parts));
    }

    /// <summary>The first depth-0 token in [from, end) satisfying <paramref name="stop"/>, or <paramref name="end"/>.</summary>
    private int Scan(int from, int end, Func<int, bool> stop)
    {
        for (var i = from; i < end; i++)
        {
            if (stop(i))
            {
                return i;
            }

            var t = T(i);
            if (t.Match > i && Lexer.Brackets.ContainsKey(t.Text))
            {
                i = Math.Min(t.Match, end - 1);
            }
        }

        return end;
    }

    private void Declaration(Command cmd)
    {
        var k = cmd.KeywordIndex;
        var keyword = T(k).Text;
        var i = k + 1;
        var kind = keyword switch
        {
            "theorem" => DeclKind.Theorem,
            "lemma" => DeclKind.Lemma,
            "abbrev" => DeclKind.Abbrev,
            "instance" => DeclKind.Instance,
            "axiom" => DeclKind.Axiom,
            "opaque" => DeclKind.Opaque,
            "structure" => DeclKind.Structure,
            "class" => DeclKind.Class,
            "inductive" or "coinductive" => DeclKind.Inductive,
            _ => DeclKind.Def,
        };
        if (keyword == "class" && (At(i, "inductive") || At(i, "abbrev")))
        {
            kind = At(i, "inductive") ? DeclKind.Class : DeclKind.Class;
            keyword = At(i, "inductive") ? "class inductive" : "class abbrev";
            i++;
        }

        if (kind == DeclKind.Instance && At(i, "(") && T(i).Match > i)
        {
            i = T(i).Match + 1; // (priority := …)
        }

        Token? nameTok = null;
        if (keyword != "example" && i < cmd.End && T(i).IsIdent)
        {
            nameTok = T(i);
            i++;
        }
        else if (keyword != "example" && keyword != "instance")
        {
            if (!Declaring)
            {
                Walk(i, cmd.End);
            }

            return;
        }

        var universes = -1;
        if (At(i, ".{") && T(i).Match > i)
        {
            universes = i;
            i = T(i).Match + 1;
        }

        var headerStart = i;
        var isType = kind is DeclKind.Structure or DeclKind.Inductive || keyword is "class" or "class inductive";
        var bodyStart = Scan(headerStart, cmd.End, j =>
        {
            var t = T(j);
            if (t.Is(":=") || t.Is("where") || (t.Is("deriving") && t.FirstOnLine))
            {
                return true;
            }

            if (isType && t.Is("extends"))
            {
                return true;
            }

            return t.Is("|") && (keyword is "inductive" or "coinductive" or "class inductive" || LooksLikeAlt(j, cmd.End));
        });
        var typeColon = Scan(headerStart, bodyStart, j => T(j).Is(":"));
        if (typeColon >= bodyStart)
        {
            typeColon = -1;
        }

        var sigStart = cmd.Start;
        while (sigStart < k && (T(sigStart).Kind == TokenKind.DocComment || T(sigStart).Is("@[")))
        {
            sigStart = T(sigStart).Is("@[") && T(sigStart).Match > sigStart ? T(sigStart).Match + 1 : sigStart + 1;
        }

        var signature = Lexer.Squash(_file.Text[T(sigStart).Start..(bodyStart < cmd.End ? T(bodyStart).Start : T(cmd.End - 1).End)]);
        var keyOffset = nameTok?.Start ?? T(k).Start;
        Decl? decl = null;
        if (Declaring && keyword != "example")
        {
            var full = nameTok is not null ? DeclName(nameTok) : Join(CurrentNamespace, InstanceName(typeColon, bodyStart));
            decl = new Decl
            {
                FullName = full,
                Kind = kind,
                File = _file,
                NameStart = nameTok?.Start ?? T(k).Start,
                NameEnd = nameTok?.End ?? T(k).End,
                EnclosingStart = T(cmd.Start).Start,
                EnclosingEnd = T(cmd.End - 1).End,
                Private = cmd.Private,
                Protected = cmd.Protected,
                Signature = signature,
                Doc = DocText(cmd.Doc),
            };
            _ws.Add(decl);
            _file.DeclAt[keyOffset] = decl;
        }
        else if (!Declaring)
        {
            _file.DeclAt.TryGetValue(keyOffset, out decl);
        }

        // `def Foo.bar` elaborates inside `namespace Foo`
        var pushed = 0;
        if (nameTok is not null && nameTok.Parts!.Length > 1 && nameTok.Parts[0].Text != "_root_")
        {
            foreach (var part in nameTok.Parts[..^1])
            {
                _frames.Add(new Frame { Kind = "decl", Namespace = Join(CurrentNamespace, Workspace.Escape(part.Text)) });
                pushed++;
            }
        }
        else if (nameTok is not null && nameTok.Parts![0].Text == "_root_" && nameTok.Parts.Length > 2)
        {
            _frames.Add(new Frame { Kind = "decl", Namespace = Workspace.JoinName(nameTok.Parts[1..^1].Select(static p => p.Text)) });
            pushed++;
        }

        try
        {
            if (Declaring)
            {
                if (decl is not null)
                {
                    DeclareMembers(decl, keyword, bodyStart, cmd);
                }

                return;
            }

            _currentDecl = decl;
            if (decl is not null)
            {
                EmitDefinition(decl);
            }

            BeginScopes();
            var scope = PushScope(-1, ScopeEnd.Never);
            if (universes >= 0)
            {
                for (var u = universes + 1; u < T(universes).Match; u++)
                {
                    if (T(u).IsIdent)
                    {
                        scope.Vars[T(u).Name] = DefineLocal(T(u), SymbolInformation.Types.Kind.TypeParameter, T(u).Text);
                    }
                }
            }

            _autoBoundScope = AutoImplicit ? scope : null;
            Binders(headerStart, typeColon >= 0 ? typeColon : bodyStart, scope);
            if (typeColon >= 0)
            {
                Walk(typeColon + 1, bodyStart);
            }

            if (kind == DeclKind.Instance && decl is not null)
            {
                InstanceRelationship(decl, typeColon, bodyStart);
            }

            _autoBoundScope = null;
            if (isType)
            {
                TypeBody(decl, keyword, bodyStart, cmd, scope);
            }
            else
            {
                ValueBody(decl, bodyStart, cmd.End, typeColon);
            }

            EndScopes();
        }
        finally
        {
            for (var p = 0; p < pushed; p++)
            {
                _frames.RemoveAt(_frames.Count - 1);
            }
        }
    }

    /// <summary>Approximates <c>Lean.Elab.Command.NameGen</c>: <c>inst</c> followed by the constants of the class type.</summary>
    private string InstanceName(int typeColon, int bodyStart)
    {
        var sb = new StringBuilder("inst");
        if (typeColon >= 0)
        {
            for (var i = typeColon + 1; i < bodyStart; i++)
            {
                var t = T(i);
                if (t.IsIdent)
                {
                    var last = t.Parts![^1].Text;
                    if (last.Length > 0 && last != "_")
                    {
                        sb.Append(char.ToUpperInvariant(last[0])).Append(last.AsSpan(1));
                    }
                }
                else if (t.Is("Type") || t.Is("Sort") || t.Is("Prop"))
                {
                    sb.Append(t.Text);
                }
            }
        }

        var baseName = Workspace.Escape(sb.ToString());
        var name = baseName;
        for (var n = 1; _ws.Find(Join(CurrentNamespace, name), _file.Module) is not null; n++)
        {
            name = Workspace.Escape(sb + "_" + n.ToString(CultureInfo.InvariantCulture));
        }

        return name;
    }

    // ---------------------------------------------------------------- pass 1: members

    private void DeclareMembers(Decl decl, string keyword, int bodyStart, Command cmd)
    {
        foreach (var m in Members(decl, keyword, bodyStart, cmd.End))
        {
            var member = new Decl
            {
                FullName = Join(decl.FullName, Workspace.Escape(m.Name.Parts![^1].Text)),
                Kind = m.Kind,
                File = _file,
                NameStart = m.Name.Start,
                NameEnd = m.Name.End,
                EnclosingStart = T(m.Start).Start,
                EnclosingEnd = T(m.End - 1).End,
                Private = decl.Private,
                Protected = m.Kind is DeclKind.Field or DeclKind.Constructor ? false : decl.Protected,
                Parent = m.Kind is DeclKind.Field or DeclKind.Constructor ? decl : null,
                Signature = MemberSignature(decl, m),
                Doc = DocText(m.Doc),
            };
            _ws.Add(member);
            _file.DeclAt[m.Name.Start] = member;
        }

        if (decl.IsType && keyword is "structure" or "class")
        {
            // the default constructor `mk`, unless the structure names its own
            var hasCtor = Members(decl, keyword, bodyStart, cmd.End).Any(static m => m.Kind == DeclKind.Constructor);
            if (!hasCtor)
            {
                _ws.Add(new Decl
                {
                    FullName = Join(decl.FullName, "mk"),
                    Kind = DeclKind.Constructor,
                    File = _file,
                    NameStart = decl.NameStart,
                    NameEnd = decl.NameEnd,
                    EnclosingStart = decl.EnclosingStart,
                    EnclosingEnd = decl.EnclosingEnd,
                    Private = decl.Private,
                    Parent = decl,
                    Implicit = true,
                    Signature = decl.FullName + ".mk",
                });
            }
        }
    }

    private string MemberSignature(Decl parent, Member m)
    {
        var text = Lexer.Squash(_file.Text[T(m.Start).Start..T(m.End - 1).End]);
        return m.Kind switch
        {
            DeclKind.Constructor => parent.FullName + "." + text.TrimStart('|', ' '),
            DeclKind.Field => parent.FullName + "." + text.Trim('(', ')', '{', '}', '[', ']', '⦃', '⦄', ' '),
            _ => text,
        };
    }

    /// <summary>Fields, constructors and <c>where</c> declarations of a declaration body.</summary>
    private List<Member> Members(Decl decl, string keyword, int bodyStart, int end)
    {
        var members = new List<Member>();
        if (bodyStart >= end)
        {
            return members;
        }

        if (keyword is "structure" or "class")
        {
            var whereIdx = Scan(bodyStart, end, j => T(j).Is("where") || T(j).Is(":="));
            if (whereIdx < end)
            {
                Fields(whereIdx + 1, end, members);
            }

            return members;
        }

        if (keyword is "inductive" or "coinductive" or "class inductive")
        {
            Constructors(bodyStart, end, members);
            return members;
        }

        // `where` declarations after a `:=` body (not `def … where` structure-instance fields)
        if (T(bodyStart).Is("where"))
        {
            return members;
        }

        var where = Scan(bodyStart, end, j => T(j).Is("where"));
        if (where < end)
        {
            WhereDecls(where + 1, end, members);
        }

        return members;
    }

    private void Fields(int from, int end, List<Member> members)
    {
        var i = from;

        // an explicit constructor `name ::`
        var lineEnd = Scan(i, end, j => j > i && T(j).FirstOnLine);
        var colons = Scan(i, lineEnd, j => T(j).Is("::"));
        if (colons < lineEnd)
        {
            var c = i;
            while (c < colons && !T(c).IsIdent)
            {
                c++;
            }

            if (c < colons)
            {
                members.Add(new Member(T(c), i, colons + 1, -1, null, DeclKind.Constructor));
            }

            i = colons + 1;
        }

        var fieldCol = -1;
        Token? doc = null;
        while (i < end)
        {
            var t = T(i);
            if (t.Is("deriving") && t.FirstOnLine)
            {
                return;
            }

            if (t.Kind == TokenKind.DocComment)
            {
                doc = t;
                i++;
                continue;
            }

            var start = i;
            while (i < end && (T(i).Is("@[") || (T(i).Kind == TokenKind.Keyword && CommandSplitter.Modifiers.Contains(T(i).Text))))
            {
                i = T(i).Is("@[") && T(i).Match > i ? T(i).Match + 1 : i + 1;
            }

            if (i >= end)
            {
                return;
            }

            t = T(i);
            if (fieldCol < 0)
            {
                fieldCol = T(start).Column;
            }

            if (t.Kind == TokenKind.Symbol && t.Text is "(" or "{" or "[" or "⦃" && t.Match > i && t.Match < end)
            {
                var colon = Scan(i + 1, t.Match, j => T(j).Is(":"));
                if (colon < t.Match)
                {
                    for (var j = i + 1; j < colon; j++)
                    {
                        if (T(j).IsIdent)
                        {
                            members.Add(new Member(T(j), start, t.Match + 1, colon, doc, DeclKind.Field));
                        }
                    }
                }

                doc = null;
                i = t.Match + 1;
                continue;
            }

            if (t.IsIdent)
            {
                var fieldEnd = Scan(i + 1, end, j => T(j).FirstOnLine && T(j).Column <= fieldCol);
                var colon = Scan(i + 1, fieldEnd, j => T(j).Is(":") || T(j).Is(":="));
                if (colon < fieldEnd && !T(colon).Is(":"))
                {
                    colon = -1;
                }
                else if (colon >= fieldEnd)
                {
                    colon = -1;
                }

                // `x y : T` is the field `x` with a binder `y` (structSimpleBinder takes one identifier)
                members.Add(new Member(t, start, fieldEnd, colon, doc, DeclKind.Field));

                doc = null;
                i = fieldEnd;
                continue;
            }

            i++;
        }
    }

    private void Constructors(int from, int end, List<Member> members)
    {
        var bars = new List<int>();
        Scan(from, end, j =>
        {
            if (T(j).Is("|"))
            {
                bars.Add(j);
            }

            return T(j).Is("deriving") && T(j).FirstOnLine;
        });
        var stop = Scan(from, end, j => T(j).Is("deriving") && T(j).FirstOnLine);
        for (var b = 0; b < bars.Count; b++)
        {
            var bar = bars[b];
            var ctorEnd = b + 1 < bars.Count ? bars[b + 1] : stop;
            var j = bar + 1;
            while (j < ctorEnd && (T(j).Is("@[") || (T(j).Kind == TokenKind.Keyword && CommandSplitter.Modifiers.Contains(T(j).Text))))
            {
                j = T(j).Is("@[") && T(j).Match > j ? T(j).Match + 1 : j + 1;
            }

            if (j >= ctorEnd || !T(j).IsIdent)
            {
                continue;
            }

            // a doc comment of the next constructor sits before its `|`
            var last = ctorEnd - 1;
            while (last > j && T(last).Kind == TokenKind.DocComment)
            {
                last--;
            }

            var doc = bar > from && T(bar - 1).Kind == TokenKind.DocComment ? T(bar - 1) : null;
            var colon = Scan(j + 1, last + 1, x => T(x).Is(":"));
            members.Add(new Member(T(j), bar, last + 1, colon <= last ? colon : -1, doc, DeclKind.Constructor));
        }
    }

    private void WhereDecls(int from, int end, List<Member> members)
    {
        var i = from;
        var col = -1;
        while (i < end)
        {
            var start = i;
            Token? doc = null;
            while (i < end && (T(i).Kind == TokenKind.DocComment || T(i).Is("@[") || (T(i).Kind == TokenKind.Keyword && CommandSplitter.Modifiers.Contains(T(i).Text))))
            {
                if (T(i).Kind == TokenKind.DocComment)
                {
                    doc = T(i);
                }

                i = T(i).Is("@[") && T(i).Match > i ? T(i).Match + 1 : i + 1;
            }

            if (i >= end)
            {
                return;
            }

            if (col < 0)
            {
                col = T(start).Column;
            }

            var declEnd = Scan(i + 1, end, j => T(j).FirstOnLine && T(j).Column <= col && T(j).Kind is not TokenKind.Symbol);
            if (T(i).IsIdent)
            {
                var colon = Scan(i + 1, declEnd, j => T(j).Is(":") || T(j).Is(":=") || T(j).Is("|"));
                members.Add(new Member(T(i), start, declEnd, colon < declEnd && T(colon).Is(":") ? colon : -1, doc, DeclKind.Def));
            }

            i = declEnd;
        }
    }

    // ---------------------------------------------------------------- pass 2: bodies

    private void EmitDefinition(Decl d)
    {
        var symbol = _ws.SymbolOf(d);
        var info = _doc!.Info(symbol, () => DeclInfo(d));
        _ = info;
        if (!d.Implicit)
        {
            _doc.Add(d.NameStart, d.NameEnd, symbol, SymbolRole.Definition, (d.EnclosingStart, d.EnclosingEnd));
        }
    }

    private SymbolInformation DeclInfo(Decl d)
    {
        var info = new SymbolInformation
        {
            Kind = d.Kind switch
            {
                DeclKind.Theorem => SymbolInformation.Types.Kind.Theorem,
                DeclKind.Lemma => SymbolInformation.Types.Kind.Lemma,
                DeclKind.Axiom => SymbolInformation.Types.Kind.Axiom,
                DeclKind.Instance => SymbolInformation.Types.Kind.Instance,
                DeclKind.Structure => SymbolInformation.Types.Kind.Struct,
                DeclKind.Class => SymbolInformation.Types.Kind.TypeClass,
                DeclKind.Inductive => SymbolInformation.Types.Kind.Type,
                DeclKind.Constructor => SymbolInformation.Types.Kind.Constructor,
                DeclKind.Field => d.Parent?.Kind == DeclKind.Class ? SymbolInformation.Types.Kind.TypeClassMethod : SymbolInformation.Types.Kind.Field,
                DeclKind.Notation or DeclKind.Syntax => SymbolInformation.Types.Kind.Macro,
                DeclKind.Macro => SymbolInformation.Types.Kind.Macro,
                DeclKind.Abbrev or DeclKind.Alias => SymbolInformation.Types.Kind.TypeAlias,
                DeclKind.Opaque => SymbolInformation.Types.Kind.Constant,
                _ => SymbolInformation.Types.Kind.Function,
            },
            DisplayName = Workspace.SplitName(d.FullName)[^1],
        };
        if (d.Kind == DeclKind.Abbrev)
        {
            info.Kind = SymbolInformation.Types.Kind.Function;
        }

        if (d.Signature.Length > 0)
        {
            info.SignatureDocumentation = new Signature { Language = "lean", Text = d.Signature };
        }

        if (d.Doc is not null)
        {
            info.Documentation.Add(d.Doc);
        }

        if (d.Parent is not null)
        {
            info.EnclosingSymbol = _ws.SymbolOf(d.Parent);
        }

        return info;
    }

    private void InstanceRelationship(Decl decl, int typeColon, int bodyStart)
    {
        if (typeColon < 0)
        {
            return;
        }

        var head = ClassHead(typeColon, bodyStart);
        if (head is null)
        {
            return;
        }

        var symbol = head.Value.Decl is { } d ? _ws.SymbolOf(d) : _ws.ExternalSymbolOf(head.Value.Name);
        if (head.Value.Decl is null)
        {
            if (_ws.Env.Find(head.Value.Name) is { } c)
            {
                EnvExternal(symbol, c, Workspace.SplitName(head.Value.Name)[^1]);
            }
            else
            {
                External(symbol, SymbolInformation.Types.Kind.UnspecifiedKind, Workspace.SplitName(head.Value.Name)[^1]);
            }
        }

        var info = _doc!.Info(_ws.SymbolOf(decl), () => DeclInfo(decl));
        if (info.Relationships.All(r => r.Symbol != symbol))
        {
            info.Relationships.Add(new Relationship { Symbol = symbol, IsImplementation = true });
        }
    }

    /// <summary>The class an instance type applies (its head constant), resolved.</summary>
    private (Decl? Decl, string Name)? ClassHead(int typeColon, int bodyStart)
    {
        for (var i = typeColon + 1; i < bodyStart; i++)
        {
            var t = T(i);
            if (t.Is("@"))
            {
                continue;
            }

            if (!t.IsIdent || Lookup(t.Parts![0].Text) is not null)
            {
                return null;
            }

            var parts = t.Parts!.Select(static p => p.Text).ToList();
            var r = ResolveGlobal(parts);
            if (r.Decl is not null && r.Consumed == parts.Count)
            {
                return (r.Decl, r.Decl.FullName);
            }

            if (r.Decl is null)
            {
                return (null, r.External ?? Workspace.JoinName(parts.Where(static p => p != "_root_")));
            }

            return null;
        }

        return null;
    }

    private void TypeBody(Decl? decl, string keyword, int bodyStart, Command cmd, Scope scope)
    {
        var end = cmd.End;
        var i = bodyStart;
        if (At(i, "extends"))
        {
            var stop = Scan(i + 1, end, j => T(j).Is("where") || T(j).Is(":=") || (T(j).Is("deriving") && T(j).FirstOnLine));
            ExtendsRelationships(decl, i + 1, stop);
            Walk(i + 1, stop);
            i = stop;
        }

        var deriving = Scan(i, end, j => T(j).Is("deriving") && T(j).FirstOnLine);
        if (decl is not null)
        {
            // the generated `mk` has no occurrence of its own, but its information belongs to this document
            if (_ws.Find(Join(decl.FullName, "mk"), _file.Module) is { Implicit: true } mk && mk.Parent == decl)
            {
                EmitDefinition(mk);
            }

            var members = Members(decl, keyword, bodyStart, deriving);
            foreach (var m in members)
            {
                if (!_file.DeclAt.TryGetValue(m.Name.Start, out var md))
                {
                    continue;
                }

                EmitDefinition(md);
                if (md.Kind == DeclKind.Field)
                {
                    // earlier fields are in scope in later field types
                    scope.Vars[m.Name.Text] = new LocalVar(m.Name.Text, _ws.SymbolOf(md));
                }
            }

            WalkMembers(members, scope, decl);
        }

        if (deriving < end)
        {
            Walk(deriving + 1, end);
        }
    }

    private void ExtendsRelationships(Decl? decl, int from, int to)
    {
        if (decl is null)
        {
            return;
        }

        var itemStart = from;
        for (var i = from; i <= to; i++)
        {
            if (i < to && !T(i).Is(","))
            {
                if (T(i).Match > i && Lexer.Brackets.ContainsKey(T(i).Text))
                {
                    i = Math.Min(T(i).Match, to - 1);
                }

                continue;
            }

            // `name : Parent args` or `Parent args`
            var h = itemStart;
            if (h + 1 < i && T(h).IsIdent && T(h + 1).Is(":"))
            {
                h += 2;
            }

            if (h < i && T(h).IsIdent && Lookup(T(h).Parts![0].Text) is null)
            {
                var parts = T(h).Parts!.Select(static p => p.Text).ToList();
                var r = ResolveGlobal(parts);
                if (r.Decl is { IsType: true } parent && r.Consumed == parts.Count)
                {
                    var info = _doc!.Info(_ws.SymbolOf(decl), () => DeclInfo(decl));
                    var symbol = _ws.SymbolOf(parent);
                    if (info.Relationships.All(x => x.Symbol != symbol))
                    {
                        info.Relationships.Add(new Relationship { Symbol = symbol, IsImplementation = true });
                    }
                }
            }

            itemStart = i + 1;
        }
    }

    private void WalkMembers(List<Member> members, Scope scope, Decl parent)
    {
        Member? previous = null;
        foreach (var m in members)
        {
            // fields `x y : T` share one region: walk it once
            if (previous is not null && previous.Start == m.Start && previous.End == m.End)
            {
                continue;
            }

            previous = m;
            if (_file.DeclAt.TryGetValue(m.Name.Start, out var md))
            {
                _currentDecl = md;
            }

            var memberScope = PushScope(0, ScopeEnd.Never);
            if (m.Kind == DeclKind.Constructor)
            {
                _autoBoundScope = AutoImplicit ? memberScope : null;
            }

            var nameIdx = m.Name.Index;
            var close = T(m.Start).Match > m.Start && T(m.Start).Text is "(" or "{" or "[" or "⦃" ? T(m.Start).Match : -1;
            // a bracketed field group `(x y : T)` names several fields; a simple field one, followed by its binders
            var binderStart = nameIdx + 1;
            if (close >= 0)
            {
                while (binderStart < m.End && T(binderStart).IsIdent)
                {
                    binderStart++;
                }
            }

            var stop = close >= 0 ? close : m.End;
            if (m.Kind == DeclKind.Constructor && m.Colon < 0 && T(m.End - 1).Is("::"))
            {
                Binders(binderStart, m.End - 1, memberScope);
            }
            else if (m.Colon >= 0)
            {
                Binders(binderStart, m.Colon, memberScope);
                Walk(m.Colon + 1, stop);
            }
            else
            {
                var assign = Scan(binderStart, stop, j => T(j).Is(":="));
                Binders(binderStart, assign, memberScope);
                Walk(assign, stop);
            }

            _autoBoundScope = null;
            PopScope(memberScope);
        }

        _currentDecl = parent;
    }

    /// <summary>The value of a definition: <c>:= term</c>, equations, or <c>where</c> structure-instance fields, then
    /// <c>where</c> declarations.</summary>
    private void ValueBody(Decl? decl, int bodyStart, int end, int typeColon)
    {
        if (bodyStart >= end)
        {
            return;
        }

        if (T(bodyStart).Is("where"))
        {
            StructInstFields(bodyStart + 1, end, typeColon, bodyStart);
            return;
        }

        var where = Scan(bodyStart, end, j => T(j).Is("where"));
        if (T(bodyStart).Is("|"))
        {
            PushAlt(0, tags: false);
        }

        // `where` declarations are in scope by their short names (they elaborate as `let rec`s), in the body and in each other
        var members = new List<Member>();
        if (where < end && decl is not null)
        {
            WhereDecls(where + 1, end, members);
        }

        var whereScope = new Dictionary<string, LocalVar>(StringComparer.Ordinal);
        foreach (var m in members)
        {
            if (_file.DeclAt.TryGetValue(m.Name.Start, out var md))
            {
                whereScope[m.Name.Name] = new LocalVar(m.Name.Name, _ws.SymbolOf(md));
            }
        }

        if (whereScope.Count > 0)
        {
            AddVars(PushScope(-1, ScopeEnd.Never), whereScope);
        }

        Walk(bodyStart, where);
        if (where >= end || decl is null)
        {
            return;
        }

        // ... but they do not see the main declaration's binders
        var saved = _scopes.ToList();
        foreach (var m in members)
        {
            if (!_file.DeclAt.TryGetValue(m.Name.Start, out var md))
            {
                continue;
            }

            _currentDecl = md;
            EmitDefinition(md);
            _scopes.Clear();
            _depth = 0;
            AddVars(PushScope(-1, ScopeEnd.Never), whereScope);
            var scope = PushScope(-1, ScopeEnd.Never);
            _autoBoundScope = AutoImplicit ? scope : null;
            var nameIdx = m.Name.Index;
            var valueStart = Scan(nameIdx + 1, m.End, j => T(j).Is(":=") || T(j).Is("|"));
            Binders(nameIdx + 1, m.Colon >= 0 ? m.Colon : valueStart, scope);
            if (m.Colon >= 0)
            {
                Walk(m.Colon + 1, valueStart);
            }

            _autoBoundScope = null;
            if (valueStart < m.End && T(valueStart).Is("|"))
            {
                PushAlt(0, tags: false);
            }

            Walk(valueStart, m.End);
        }

        _scopes.Clear();
        _scopes.AddRange(saved);
        _currentDecl = decl;
    }

    private static void AddVars(Scope scope, Dictionary<string, LocalVar> vars)
    {
        foreach (var (name, v) in vars)
        {
            scope.Vars[name] = v;
        }
    }

    /// <summary><c>instance : C α where f := …</c>: the field names refer to the class's fields.</summary>
    private void StructInstFields(int from, int end, int typeColon, int whereIdx)
    {
        var head = typeColon >= 0 ? ClassHead(typeColon, whereIdx) : null;
        var i = from;
        var col = -1;
        while (i < end)
        {
            if (col < 0)
            {
                col = T(i).Column;
            }

            var fieldEnd = Scan(i + 1, end, j => T(j).FirstOnLine && T(j).Column <= col);
            var t = T(i);
            if (t.IsIdent && t.Parts!.Length == 1)
            {
                var full = head is { } h ? Join(h.Name, Workspace.Escape(t.Text)) : null;
                if (full is not null)
                {
                    if (head!.Value.Decl is not null && _ws.Find(full, _file.Module) is { } field)
                    {
                        _doc!.Add(t.Start, t.End, _ws.SymbolOf(field));
                    }
                    else if (head.Value.Decl is null)
                    {
                        ExternalOccurrence(t.Start, t.End, full);
                    }
                }

                var scope = PushScope(0, ScopeEnd.Never);
                var valueStart = Scan(i + 1, fieldEnd, j => T(j).Is(":=") || T(j).Is("|"));
                Binders(i + 1, valueStart, scope);
                if (valueStart < fieldEnd && T(valueStart).Is("|"))
                {
                    PushAlt(0, tags: false);
                }

                Walk(valueStart, fieldEnd);
                PopScope(scope);
            }
            else
            {
                Walk(i, fieldEnd);
            }

            i = fieldEnd;
        }
    }
}
