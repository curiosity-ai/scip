using ScipSharp.Indexer.Sql.Lexing;
using ScipSharp.Indexer.Sql.Syntax;

namespace ScipSharp.Indexer.Sql.Hdi;

/// <summary>
/// Best-effort reader for legacy SAP HANA CDS (<c>.hdbcds</c>, XS classic <c>.hdbdd</c>). Entities become tables and
/// views become views, named the way HANA generates them: <c>namespace::Context.Entity</c> (the <c>namespace</c>
/// declaration, or the folder's <c>.hdinamespace</c> rule). Elements of built-in types are columns; association,
/// composition and structured elements are not expanded (their generated columns resolve as members of an opaque table).
/// View select lists become view columns; the <c>FROM</c> entity is resolved against the project's CDS names, trying the
/// enclosing contexts first and <c>using ... as</c> aliases. CDS types, annotations and <c>technical configuration</c>
/// are skipped.
/// </summary>
internal sealed class CdsReader
{
    private readonly List<Token> _t;
    private readonly string _text;
    private readonly IReadOnlySet<string> _known;
    private readonly List<Stmt> _out = [];
    private readonly List<string> _contexts = [];
    private readonly Stack<bool> _frames = new(); // true: a context frame
    private readonly Dictionary<string, string> _aliases = new(StringComparer.Ordinal);
    private string _namespace;
    private int _p;

    private CdsReader(string text, List<Token> tokens, string folderNamespace, IReadOnlySet<string> known)
    {
        _text = text;
        _t = tokens;
        _namespace = folderNamespace;
        _known = known;
    }

    public static ParsedScript Read(string text, SqlDialect dialect, string folderNamespace, IReadOnlySet<string> known)
    {
        var lex = SqlLexer.Lex(text, dialect);
        var reader = new CdsReader(text, lex.Tokens, folderNamespace, known);
        reader.Run();
        return new ParsedScript(new SourceText(text), lex, [], reader._out);
    }

    /// <summary>The full names of the entities and views a CDS file defines (for resolving view sources).</summary>
    public static IEnumerable<string> Names(string text, SqlDialect dialect, string folderNamespace)
    {
        var script = Read(text, dialect, folderNamespace, new HashSet<string>());
        foreach (var s in script.Statements)
        {
            switch (s)
            {
                case CreateTableStmt t:
                    yield return t.Name.Last.Key;
                    break;
                case CreateViewStmt v:
                    yield return v.Name.Last.Key;
                    break;
            }
        }
    }

    private Token Cur => _p < _t.Count ? _t[_p] : _t[^1];

    private Token At(int k) => _p + k < _t.Count ? _t[_p + k] : _t[^1];

    private bool AtEnd => _p >= _t.Count || Cur.Kind == TokenKind.EndOfFile;

    private string FullName(string name)
    {
        var path = string.Join('.', [.. _contexts, name]);
        return _namespace.Length > 0 ? _namespace + "::" + path : path;
    }

    private void Run()
    {
        while (!AtEnd)
        {
            var t = Cur;
            if (SkipAnnotation(out var comment))
            {
                PendingComment = comment ?? PendingComment;
                continue;
            }

            if (t.IsOp("{"))
            {
                _frames.Push(false);
                _p++;
                continue;
            }

            if (t.IsOp("}"))
            {
                if (_frames.TryPop(out var isContext) && isContext && _contexts.Count > 0)
                {
                    _contexts.RemoveAt(_contexts.Count - 1);
                }

                _p++;
                continue;
            }

            if (!t.IsWord)
            {
                _p++;
                continue;
            }

            switch (t.Upper)
            {
                case "NAMESPACE":
                    _p++;
                    _namespace = DottedName(out _, out _) ?? _namespace;
                    SkipToSemi();
                    break;
                case "USING":
                    Using();
                    break;
                case "CONTEXT":
                    {
                        _p++;
                        var name = DottedName(out _, out _);
                        if (name is not null && Cur.IsOp("{"))
                        {
                            _contexts.Add(name);
                            _frames.Push(true);
                            _p++;
                        }

                        break;
                    }

                case "ENTITY" or "TABLE" when At(1).IsName:
                    Entity();
                    break;
                case "VIEW" when At(1).IsName:
                    View();
                    break;
                case "TYPE" when At(1).IsName:
                    _p += 2;
                    SkipDefinition();
                    break;
                default:
                    _p++;
                    break;
            }
        }
    }

    /// <summary><c>using a.b::C.D [as X];</c> (records the alias).</summary>
    private void Using()
    {
        _p++;
        var target = DottedName(out _, out _);
        if (Cur.Is("AS") && At(1).IsName)
        {
            var alias = At(1).Value;
            if (target is not null)
            {
                _aliases[alias] = target;
            }

            _p += 2;
        }
        else if (target is not null)
        {
            var last = target.Contains("::", StringComparison.Ordinal) ? target[(target.IndexOf("::", StringComparison.Ordinal) + 2)..] : target;
            _aliases.TryAdd(last.Split('.')[^1], target);
        }

        SkipToSemi();
    }

    /// <summary>A dotted name (<c>a.b.c</c> or a quoted <c>"ns::Ctx.E"</c>); the tokens it spans are returned.</summary>
    private string? DottedName(out Token? first, out Token? last)
    {
        first = last = null;
        if (!Cur.IsName)
        {
            return null;
        }

        first = last = Cur;
        var parts = new List<string> { Cur.Value };
        _p++;
        while ((Cur.IsOp(".") || Cur.IsOp("::")) && At(1).IsName)
        {
            parts.Add(Cur.Text);
            parts.Add(At(1).Value);
            last = At(1);
            _p += 2;
        }

        return string.Concat(parts);
    }

    /// <summary>Skips <c>@Name[.x]: value</c> / <c>@Name(...)</c> / <c>@Name</c>; returns a <c>@Comment</c> text.</summary>
    private bool SkipAnnotation(out string? comment)
    {
        comment = null;
        if (!(Cur.Kind == TokenKind.Variable && Cur.Text.StartsWith('@')) && !(Cur.IsOp("@") && At(1).IsName))
        {
            return false;
        }

        var name = Cur.Text.TrimStart('@');
        _p += Cur.IsOp("@") ? 2 : 1;
        while (Cur.IsOp(".") && At(1).IsName)
        {
            _p += 2;
        }

        if (Cur.IsOp("("))
        {
            SkipBalanced();
            return true;
        }

        if (!Cur.IsOp(":"))
        {
            return true;
        }

        _p++;
        if (Cur.Kind == TokenKind.String && name.Equals("Comment", StringComparison.OrdinalIgnoreCase))
        {
            comment = Cur.Value;
        }

        if (Cur.IsOp("#"))
        {
            _p++;
        }

        SkipBalanced();
        return true;
    }

    /// <summary>Skips one token or a balanced <c>()</c>, <c>[]</c> or <c>{}</c> group (iteratively).</summary>
    private void SkipBalanced()
    {
        if (!(Cur.IsOp("(") || Cur.IsOp("[") || Cur.IsOp("{")))
        {
            _p++;
            return;
        }

        var depth = 0;
        while (!AtEnd)
        {
            if (Cur.IsOp("(") || Cur.IsOp("[") || Cur.IsOp("{"))
            {
                depth++;
            }
            else if ((Cur.IsOp(")") || Cur.IsOp("]") || Cur.IsOp("}")) && --depth <= 0)
            {
                _p++;
                return;
            }

            _p++;
        }
    }

    private void SkipToSemi()
    {
        while (!AtEnd && !Cur.IsSemi && !Cur.IsOp("}"))
        {
            SkipBalanced();
        }

        if (Cur.IsSemi)
        {
            _p++;
        }
    }

    /// <summary>Skips the rest of a definition: a <c>{...}</c> body (and a following clause) or up to <c>;</c>.</summary>
    private void SkipDefinition()
    {
        while (!AtEnd && !Cur.IsSemi && !Cur.IsOp("}"))
        {
            if (Cur.IsOp("{"))
            {
                SkipBalanced();
                if (!Is("TECHNICAL"))
                {
                    break;
                }

                continue;
            }

            SkipBalanced();
        }

        if (Cur.IsSemi)
        {
            _p++;
        }
    }

    private bool Is(string word) => Cur.Is(word);

    private string? AnnotationsBefore()
    {
        string? comment = null;
        while (SkipAnnotation(out var c))
        {
            comment = c ?? comment;
        }

        return comment;
    }

    private void Entity()
    {
        var start = _p;
        _p++; // ENTITY
        var nameTok = Cur;
        _p++;
        var full = FullName(nameTok.Value);
        var ct = new CreateTableStmt(new QName([new Ident(nameTok, full, full, true)])) { What = "ENTITY", Comment = PendingComment };
        PendingComment = null;
        while (!AtEnd && !Cur.IsOp("{") && !Cur.IsSemi && !Cur.IsOp("}"))
        {
            _p++; // : Base, ...
        }

        if (Cur.IsOp("{"))
        {
            _p++;
            while (!AtEnd && !Cur.IsOp("}"))
            {
                if (Cur.IsSemi)
                {
                    _p++;
                    continue;
                }

                var before = _p;
                Element(ct);
                if (_p == before)
                {
                    _p++;
                }
            }

            var close = _p;
            if (Cur.IsOp("}"))
            {
                _p++;
            }

            while (Is("TECHNICAL") || Is("CONFIGURATION"))
            {
                _p++;
            }

            if (Cur.IsOp("{"))
            {
                SkipBalanced();
            }

            ct.First = _t[start];
            ct.Last = _t[Math.Min(close, _t.Count - 1)];
        }
        else
        {
            ct.Opaque = true;
            ct.First = _t[start];
            ct.Last = nameTok;
        }

        if (Cur.IsSemi)
        {
            _p++;
        }

        _out.Add(ct);
    }

    /// <summary>An <c>@Comment</c> annotation seen before the next definition.</summary>
    private string? PendingComment { get; set; }

    private void Element(CreateTableStmt ct)
    {
        var comment = AnnotationsBefore();
        var start = _p;
        while (Cur.IsWord && Cur.Upper is "KEY" or "ELEMENT" or "VIRTUAL" or "MASKED" && At(1).IsName)
        {
            _p++;
        }

        if (!Cur.IsName)
        {
            return;
        }

        var nameTok = Cur;
        _p++;
        if (Cur.IsOp("{"))
        {
            SkipBalanced(); // inline structure: flattened columns are not modelled
            ct.Opaque = true;
            return;
        }

        if (!Cur.IsOp(":"))
        {
            return;
        }

        _p++;
        var typeStart = _p;
        var depth = 0;
        while (!AtEnd)
        {
            if (Cur.IsOp("(") || Cur.IsOp("[") || Cur.IsOp("{"))
            {
                depth++;
            }
            else if (Cur.IsOp(")") || Cur.IsOp("]") || Cur.IsOp("}"))
            {
                if (depth == 0)
                {
                    break;
                }

                depth--;
            }
            else if (depth == 0 && Cur.IsSemi)
            {
                break;
            }

            _p++;
        }

        var last = _p > typeStart ? _t[_p - 1] : nameTok;
        var first = _p > typeStart ? _t[typeStart] : nameTok;
        if (first.IsWord && first.Upper is "ASSOCIATION" or "COMPOSITION" || first.IsOp("{"))
        {
            ct.Opaque = true; // managed associations and structures generate columns of their own
            return;
        }

        if (!(first.IsWord && Builtin.Contains(first.Upper)))
        {
            ct.Opaque = true; // a CDS type: may be a structure whose elements become columns
        }

        var col = new ColumnDef(new Ident(nameTok, nameTok.Value, nameTok.Value, true))
        {
            TypeText = last.End > first.Start ? _text[first.Start..last.End] : "",
            Comment = comment,
            First = _t[start],
            Last = last,
        };
        ct.Columns.Add(col);
    }

    private static readonly HashSet<string> Builtin =
    [
        "STRING", "LARGESTRING", "BINARY", "LARGEBINARY", "INTEGER", "INTEGER64", "DECIMAL", "DECIMALFLOAT", "BINARYFLOAT",
        "DOUBLE", "LOCALDATE", "LOCALTIME", "UTCDATETIME", "UTCTIMESTAMP", "BOOLEAN", "DATE", "TIME", "TIMESTAMP", "UUID",
        "ST_POINT", "ST_GEOMETRY", "HANA",
    ];

    /// <summary><c>[define] view V as select from Source [as a] [mixin {...} into] { items } [where ...];</c></summary>
    private void View()
    {
        var start = _p;
        _p++; // VIEW
        var nameTok = Cur;
        _p++;
        var full = FullName(nameTok.Value);
        var view = new CreateViewStmt(new QName([new Ident(nameTok, full, full, true)]), materialized: false);
        PendingComment = null;
        while (!AtEnd && !Is("FROM") && !Cur.IsSemi && !Cur.IsOp("}"))
        {
            _p++;
        }

        var query = new SelectQuery();
        if (Is("FROM"))
        {
            _p++;
            var source = DottedName(out var first, out var last);
            if (source is not null && first is not null && last is not null)
            {
                var resolved = Resolve(source);
                var token = new Token(TokenKind.QuotedIdent, first.Start, last.End, _text[first.Start..last.End], resolved);
                var table = new NamedTableRef(new QName([new Ident(token, resolved, resolved, true)]));
                if (Is("AS") && At(1).IsName)
                {
                    table.Alias = new Ident(At(1), At(1).Value, At(1).Value, true);
                    _p += 2;
                }

                query.From.Add(table);
            }
        }

        while (!AtEnd && !Cur.IsOp("{") && !Cur.IsSemi && !Cur.IsOp("}"))
        {
            if (Is("MIXIN"))
            {
                _p++;
                SkipBalanced();
                continue;
            }

            _p++;
        }

        var end = _p;
        if (Cur.IsOp("{"))
        {
            _p++;
            SelectList(query);
            end = _p;
            if (Cur.IsOp("}"))
            {
                _p++;
            }
        }

        SkipToSemi();
        view.Query = query;
        view.First = _t[start];
        view.Last = _t[Math.Clamp(end, start, _t.Count - 1)];
        _out.Add(view);
    }

    private void SelectList(SelectQuery query)
    {
        while (!AtEnd && !Cur.IsOp("}"))
        {
            AnnotationsBefore();
            if (Cur.IsOp(","))
            {
                _p++;
                continue;
            }

            var itemStart = _p;
            if (Is("KEY") && At(1).IsName)
            {
                _p++;
            }

            var path = new List<Ident>();
            while (Cur.IsName && !(Is("AS") && path.Count > 0))
            {
                path.Add(new Ident(Cur, Cur.Value, Cur.Value, true));
                _p++;
                if (!(Cur.IsOp(".") && At(1).IsName))
                {
                    break;
                }

                _p++;
            }

            var simple = path.Count > 0 && (Cur.IsOp(",") || Cur.IsOp("}") || Is("AS"));
            var depth = 0;
            while (!AtEnd && !(depth == 0 && (Cur.IsOp(",") || Cur.IsOp("}") || Is("AS"))))
            {
                if (Cur.IsOp("(") || Cur.IsOp("[") || Cur.IsOp("{"))
                {
                    depth++;
                }
                else if ((Cur.IsOp(")") || Cur.IsOp("]") || Cur.IsOp("}")) && depth > 0)
                {
                    depth--;
                }

                _p++;
            }

            Ident? alias = null;
            if (Is("AS") && At(1).IsName)
            {
                alias = new Ident(At(1), At(1).Value, At(1).Value, true);
                _p += 2;
            }

            if (simple && path.Count <= 2)
            {
                query.Items.Add(new SelectItem(new Expr([new NameRef(new QName(path))]), alias, null));
            }
            else if (alias is not null || path.Count > 0)
            {
                query.Items.Add(new SelectItem(Expr.Empty, alias ?? path[^1], null));
            }

            if (_p == itemStart)
            {
                _p++;
            }
        }
    }

    /// <summary>Resolves a view source against the known CDS names: enclosing contexts first, then aliases, then as written.</summary>
    private string Resolve(string source)
    {
        if (source.Contains("::", StringComparison.Ordinal))
        {
            return source;
        }

        for (var k = _contexts.Count; k >= 0; k--)
        {
            var path = string.Join('.', [.. _contexts.Take(k), source]);
            var candidate = _namespace.Length > 0 ? _namespace + "::" + path : path;
            if (_known.Contains(candidate))
            {
                return candidate;
            }
        }

        var head = source.Split('.')[0];
        if (_aliases.TryGetValue(head, out var target))
        {
            var expanded = target + source[head.Length..];
            if (!expanded.Contains("::", StringComparison.Ordinal) && _namespace.Length > 0 && _known.Contains(_namespace + "::" + expanded))
            {
                return _namespace + "::" + expanded;
            }

            return expanded;
        }

        return _known.Contains(source) || _namespace.Length == 0 ? source : _namespace + "::" + source;
    }
}
