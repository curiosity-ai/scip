using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Syntax;

/// <summary>SAP HANA SQL and SQLScript statements (procedural code, libraries, HDI artefacts written without <c>CREATE</c>).</summary>
public sealed partial class SqlParser
{
    private static readonly HashSet<string> HanaCreateModifiers =
        ["COLUMN", "ROW", "HISTORY", "PROJECTION", "FUZZY", "VIRTUAL", "STRUCTURED", "ANALYTIC"];

    /// <summary>
    /// SQLScript-only statement forms. Returns true when it handled the statement (<paramref name="stmt"/> may still be
    /// null for statements that produce nothing).
    /// </summary>
    private bool TryParseHanaStatement(out Stmt? stmt)
    {
        stmt = null;
        if (AtHanaAssignment())
        {
            stmt = ParseHanaAssignment();
            return true;
        }

        switch (Cur.Upper)
        {
            case "DECLARE":
                stmt = ParseHanaDeclare();
                return true;
            case "DO" when IsAt(1, "BEGIN") || At(1).IsOp("("):
                stmt = ParseHanaDoBlock();
                return true;
            case "RETURN" when IsQueryStart(1):
                _p++;
                stmt = ParseQueryStatement();
                return true;
            case "MERGE" when IsAt(1, "DELTA"):
                {
                    _p += 2;
                    Accept("OF");
                    var refs = new TableRefsStmt();
                    if (ParseQName(allowReserved: true) is { } t)
                    {
                        refs.Tables.Add(t);
                    }

                    SkipToStatementEnd();
                    stmt = refs;
                    return true;
                }

            case "SET" when IsAt(1, "SCHEMA") && At(2).IsName:
                {
                    _p += 2;
                    var id = MakeIdent(Cur);
                    _p++;
                    SkipToStatementEnd();
                    stmt = new SetSchemaStmt([id], isUse: false);
                    return true;
                }

            default:
                return false;
        }
    }

    /// <summary>True at <c>name [.field] [[index]] (= | :=)</c>: a SQLScript (table) variable assignment.</summary>
    private bool AtHanaAssignment()
    {
        if (!IsNameToken(Cur))
        {
            return false;
        }

        var k = 1;
        if (At(k).IsOp(".") && At(k + 1).IsName)
        {
            k += 2;
        }

        if (At(k).IsOp("["))
        {
            var depth = 0;
            for (; k < 64 && !At(k).IsTerminator; k++)
            {
                if (At(k).IsOp("["))
                {
                    depth++;
                }
                else if (At(k).IsOp("]") && --depth == 0)
                {
                    k++;
                    break;
                }
            }
        }

        return At(k).IsOp("=") || At(k).IsOp(":=");
    }

    private AssignStmt ParseHanaAssignment()
    {
        var target = MakeIdent(Cur);
        _p++;
        Ident? field = null;
        if (IsOp(".") && At(1).IsName)
        {
            field = MakeIdent(At(1));
            _p += 2;
        }

        var a = new AssignStmt(target) { Field = field };
        if (AcceptOp("["))
        {
            while (!StmtEnd && !IsOp("]"))
            {
                var before = _p;
                var e = ParseExpr(paren: true);
                if (e.Items.Count > 0)
                {
                    a.Indexes.Add(e);
                }

                if (!AcceptOp(",") && _p == before)
                {
                    _p++;
                }
            }

            AcceptOp("]");
        }

        if (!AcceptOp("="))
        {
            AcceptOp(":=");
        }

        if (IsQueryStart())
        {
            a.Query = ParseQuery();
        }

        var items = new List<ExprItem>();
        while (!StmtEnd)
        {
            var before = _p;
            items.AddRange(ParseExpr().Items);
            if (_p == before)
            {
                _p++;
            }
        }

        if (items.Count > 0)
        {
            a.Value = new Expr(items);
        }

        return a;
    }

    /// <summary>
    /// One SQLScript declaration: <c>DECLARE a, b [CONSTANT] type [ARRAY] [NOT NULL] [DEFAULT|:=|= expr]</c>,
    /// <c>DECLARE t TABLE (...)</c>, <c>DECLARE t LIKE :other</c>, <c>DECLARE CURSOR c (p INT) FOR SELECT ...</c>,
    /// <c>DECLARE c CONDITION ...</c> and <c>DECLARE EXIT|CONTINUE HANDLER FOR ... stmt</c>.
    /// </summary>
    private Stmt? ParseHanaDeclare()
    {
        _p++; // DECLARE
        if (Cur.IsWord && Cur.Upper is "EXIT" or "CONTINUE" && IsAt(1, "HANDLER"))
        {
            _p += 2;
            Accept("FOR");
            while (!StmtEnd)
            {
                if (Accept("SQLEXCEPTION") || Accept("SQLWARNING") || AcceptSeq("NOT", "FOUND"))
                {
                }
                else if (Accept("SQL_ERROR_CODE") || Accept("SQLSTATE"))
                {
                    if (Cur.Kind is TokenKind.Number or TokenKind.String)
                    {
                        _p++;
                    }
                }
                else if (IsNameToken(Cur) && !Keywords.StatementStarts.Contains(Cur.Upper))
                {
                    _p++; // a declared condition
                }

                if (!AcceptOp(","))
                {
                    break;
                }
            }

            return StmtEnd ? null : ParseStatement();
        }

        if (Is("CURSOR") && At(1).IsName)
        {
            var start = _p;
            _p++;
            var v = new VarDecl(MakeIdent(Cur)) { TypeText = "CURSOR" };
            _p++;
            if (IsOp("("))
            {
                ParseParams(v.CursorParams);
            }

            while (!StmtEnd && !Is("FOR"))
            {
                SkipBalanced();
            }

            if (Accept("FOR") && IsQueryStart())
            {
                v.Cursor = ParseQuery();
            }

            SkipToStatementEnd();
            return new DeclareStmt([Finish(v, start)]);
        }

        var decl = ParseHanaVariableDecls();
        SkipToStatementEnd();
        return decl.Vars.Count == 0 ? null : decl;
    }

    /// <summary>After <c>DECLARE</c> (or a library's <c>VARIABLE</c>): <c>a, b [CONSTANT] type ...</c>.</summary>
    private DeclareStmt ParseHanaVariableDecls()
    {
        var decl = new DeclareStmt([]);
        var names = new List<(Ident Name, int Start)>();
        while (IsNameToken(Cur))
        {
            names.Add((MakeIdent(Cur), _p));
            _p++;
            if (!AcceptOp(","))
            {
                break;
            }
        }

        if (names.Count == 0)
        {
            return decl;
        }

        if (Accept("CONDITION"))
        {
            return decl;
        }

        Accept("CONSTANT");
        var typeStart = _p;
        var typeText = "";
        QName? typeName = null;
        QName? anchor = null;
        var columns = new List<ColumnDef>();
        if (Is("TABLE") && At(1).IsOp("("))
        {
            _p++;
            ParseTableElements(columns, [], null);
            typeText = "TABLE";
        }
        else if (Accept("LIKE") || (Is("TABLE") && IsAt(1, "LIKE") && Accept("TABLE") && Accept("LIKE")))
        {
            if (Cur.Kind == TokenKind.Variable)
            {
                var t = Cur;
                var text = t.Text.TrimStart(':');
                anchor = new QName([new Ident(t, text, _v.Normalize(text, quoted: false), false)]);
                _p++;
            }
            else
            {
                anchor = ParseQName(allowReserved: true);
            }

            typeText = TextOf(typeStart, _p);
        }
        else
        {
            var items = new List<ExprItem>();
            ParseType(items, t => t.Is("DEFAULT") || t.Is("NOT") || t.IsOp("=") || t.IsOp(":="));
            typeName = items.OfType<TypeRef>().FirstOrDefault()?.Name;
            typeText = TextOf(typeStart, _p);
        }

        while (Cur.IsWord && Cur.Upper is "NOT" or "NULL")
        {
            _p++;
        }

        Expr? def = null;
        if (Accept("DEFAULT") || AcceptOp(":=") || AcceptOp("="))
        {
            def = IsQueryStart() ? new Expr([new SubqueryExpr(ParseQuery())]) : ParseExpr();
        }

        foreach (var (name, start) in names)
        {
            var v = new VarDecl(name) { TypeText = typeText, TypeName = typeName, Default = def, Anchor = anchor, RowAnchor = anchor is not null };
            v.TableColumns.AddRange(columns);
            decl.Vars.Add(Finish(v, start));
        }

        return decl;
    }

    /// <summary><c>DO [(IN p type => value, ...)] BEGIN ... END</c>.</summary>
    private AnonymousBlockStmt ParseHanaDoBlock()
    {
        _p++; // DO
        var parameters = new List<ParamDef>();
        if (IsOp("("))
        {
            ParseParams(parameters);
        }

        while (!StmtEnd && !Is("BEGIN"))
        {
            SkipBalanced();
        }

        List<Stmt> body = [];
        if (Is("BEGIN"))
        {
            var end = MatchEnd(_p);
            body = ParseRangeNested(_p + 1, end);
            Accept("END");
        }

        var block = new AnonymousBlockStmt(body);
        block.Params.AddRange(parameters);
        return block;
    }

    /// <summary>HDI <c>.hdbconstraint</c>: <c>CONSTRAINT name ON table FOREIGN KEY (...) REFERENCES ...</c>.</summary>
    private AlterTableStmt? ParseHanaConstraint()
    {
        var start = _p;
        _p++; // CONSTRAINT
        var name = ParseIdent(allowReserved: true);
        if (!Accept("ON") || ParseQName(allowReserved: true) is not { } table)
        {
            SkipToStatementEnd();
            return null;
        }

        var bodyStart = _p;
        if (ParseConstraint() is not { } parsed)
        {
            SkipToStatementEnd();
            return null;
        }

        var c = new ConstraintDef(name, parsed.Kind) { RefTable = parsed.RefTable };
        c.Columns.AddRange(parsed.Columns);
        c.RefColumns.AddRange(parsed.RefColumns);
        c.Exprs.AddRange(parsed.Exprs);
        Finish(c, bodyStart);
        c.First = _t[start];
        SkipToStatementEnd();
        var alter = new AlterTableStmt(table);
        var action = new AlterAction(AlterKind.AddConstraint) { Constraint = c, First = c.First, Last = c.Last };
        alter.Actions.Add(action);
        return alter;
    }

    /// <summary><c>CREATE [PUBLIC] SYNONYM name FOR target</c>.</summary>
    private CreateSynonymStmt? ParseCreateSynonym(bool isPublic)
    {
        _p++; // SYNONYM
        AcceptSeq("IF", "NOT", "EXISTS");
        if (ParseQName(allowReserved: true) is not { } name)
        {
            SkipToStatementEnd();
            return null;
        }

        QName? target = null;
        if (Accept("FOR"))
        {
            if (Cur.IsWord && Cur.Upper is "TABLE" or "SEQUENCE" or "MODULE" && IsNameToken(At(1)))
            {
                _p++; // Db2 CREATE ALIAS a FOR TABLE t
            }

            target = ParseQName(allowReserved: true);
        }

        SkipToStatementEnd();
        return new CreateSynonymStmt(name, target) { Public = isPublic };
    }

    /// <summary>
    /// <c>LIBRARY name LANGUAGE SQLSCRIPT AS BEGIN [PUBLIC|PRIVATE] VARIABLE v type; [PUBLIC|PRIVATE] PROCEDURE p ...; END</c>.
    /// Members are modelled like PL/SQL package members.
    /// </summary>
    private CreatePackageStmt? ParseHanaLibrary()
    {
        _p++; // LIBRARY
        if (ParseQName(allowReserved: true) is not { } name)
        {
            SkipToStatementEnd();
            return null;
        }

        var lib = new CreatePackageStmt(name, isBody: false) { IsLibrary = true };
        while (!StmtEnd && !Is("AS"))
        {
            SkipBalanced();
        }

        if (Accept("AS") && Is("BEGIN"))
        {
            var end = MatchEnd(_p);
            var saveEnd = _end;
            _p++;
            _end = Math.Min(end, saveEnd);
            while (!AtEnd)
            {
                if (Cur.IsTerminator)
                {
                    _p++;
                    continue;
                }

                var start = _p;
                while (Cur.IsWord && Cur.Upper is "PUBLIC" or "PRIVATE")
                {
                    _p++;
                }

                if (Is("PROCEDURE") || Is("FUNCTION"))
                {
                    var kind = Is("PROCEDURE") ? ObjectKind.Procedure : ObjectKind.Function;
                    if (ParseCreateRoutine(kind, nested: true) is { } r)
                    {
                        lib.Members.Add(Finish(r, start));
                    }
                }
                else if (Accept("VARIABLE"))
                {
                    var decl = ParseHanaVariableDecls();
                    if (decl.Vars.Count > 0)
                    {
                        lib.Members.Add(Finish(decl, start));
                    }
                }

                SkipToSemi();
                if (_p == start)
                {
                    _p++;
                }
            }

            _end = saveEnd;
            _p = Math.Min(end, saveEnd);
            Accept("END");
        }

        SkipToStatementEnd();
        return lib;
    }
}
