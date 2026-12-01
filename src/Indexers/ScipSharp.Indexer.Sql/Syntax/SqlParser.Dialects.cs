using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Syntax;

/// <summary>
/// Syntax of the dialects that share a family parser (Snowflake, BigQuery, the Spark family, Trino, DuckDB, ClickHouse,
/// Db2, Teradata, ...): lambdas, semi-structured paths, angle-bracket types, <c>IDENTIFIER('x')</c>, lateral views,
/// <c>ARRAY JOIN</c>, <c>COPY INTO</c> and the object kinds that only some dialects have.
/// </summary>
public sealed partial class SqlParser
{
    /// <summary>At <c>x -&gt;</c>: a single-parameter lambda (not the PostgreSQL/DuckDB JSON operator <c>col -&gt; 'key'</c>).</summary>
    private bool AtLambda() =>
        _r.Lambdas && IsNameToken(Cur) && At(1).IsOp("->") && At(2).Kind is not (TokenKind.String or TokenKind.Number);

    /// <summary>At <c>(a, b) -&gt;</c>: the length in tokens of the parameter list, or 0.</summary>
    private int ParenLambdaLength()
    {
        if (!_r.Lambdas || !IsOp("("))
        {
            return 0;
        }

        var k = 1;
        while (k < 40 && IsNameToken(At(k)))
        {
            if (At(k + 1).IsWord && (At(k + 2).IsOp(",") || At(k + 2).IsOp(")")))
            {
                k++; // typed parameter: (i INT, j VARIANT) ->
            }

            if (At(k + 1).IsOp(")"))
            {
                return At(k + 2).IsOp("->") ? k + 2 : 0;
            }

            if (!At(k + 1).IsOp(","))
            {
                return 0;
            }

            k += 2;
        }

        return 0;
    }

    /// <summary>Parses <c>x -&gt; body</c>, <c>(a, b) -&gt; body</c> or DuckDB <c>lambda a, b: body</c>.</summary>
    private LambdaExpr ParseLambda(bool paren)
    {
        var parameters = new List<Ident>();
        if (IsOp("("))
        {
            _p++;
            while (IsNameToken(Cur))
            {
                parameters.Add(MakeIdent(Cur));
                _p++;
                if (Cur.IsWord && (At(1).IsOp(",") || At(1).IsOp(")")))
                {
                    _p++; // parameter type
                }

                if (!AcceptOp(","))
                {
                    break;
                }
            }

            AcceptOp(")");
            AcceptOp("->");
        }
        else if (Is("LAMBDA"))
        {
            _p++;
            while (IsNameToken(Cur))
            {
                parameters.Add(MakeIdent(Cur));
                _p++;
                if (!AcceptOp(","))
                {
                    break;
                }
            }

            AcceptOp(":");
        }
        else
        {
            parameters.Add(MakeIdent(Cur));
            _p += 2;
        }

        return new LambdaExpr(parameters, ParseExpr(paren));
    }

    /// <summary>DuckDB <c>lambda x, y: body</c>.</summary>
    private bool AtPythonLambda()
    {
        if (_v != SqlDialect.DuckDb || !Is("LAMBDA") || !IsNameToken(At(1)))
        {
            return false;
        }

        for (var k = 2; k < 40; k += 2)
        {
            if (At(k).IsOp(":"))
            {
                return true;
            }

            if (!At(k).IsOp(",") || !IsNameToken(At(k + 1)))
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// After an operand at <c>:</c> (Snowflake, Databricks): skips a semi-structured path <c>:a.b[0]."c"</c>. Path
    /// elements are field names, not columns; only expressions in brackets are bound.
    /// </summary>
    private bool TrySkipColonPath(List<ExprItem> items)
    {
        if (!_r.ColonPaths || !IsOp(":") || !(At(1).IsName || At(1).IsOp("[")))
        {
            return false;
        }

        _p++;
        if (Cur.IsName)
        {
            _p++;
        }

        while (!AtEnd)
        {
            if (IsOp(".") && At(1).IsName)
            {
                _p += 2;
            }
            else if (IsOp("[") || (IsOp(":") && At(1).IsName))
            {
                if (IsOp(":"))
                {
                    _p += 2;
                    continue;
                }

                _p++;
                while (!AtEnd && !IsOp("]") && !Cur.IsTerminator)
                {
                    var before = _p;
                    items.AddRange(ParseExpr(paren: true).Items);
                    if (_p == before)
                    {
                        _p++;
                    }
                }

                AcceptOp("]");
            }
            else
            {
                break;
            }
        }

        return true;
    }

    /// <summary>At <c>&lt;</c> after <c>ARRAY</c>/<c>STRUCT</c>/<c>MAP</c>: skips the balanced type arguments.</summary>
    private void SkipAngleArguments()
    {
        var depth = 0;
        while (!AtEnd && !Cur.IsTerminator)
        {
            var t = Cur;
            if (t.IsOp("<"))
            {
                depth++;
            }
            else if (t.IsOp("<<"))
            {
                depth += 2;
            }
            else if (t.IsOp(">"))
            {
                depth--;
            }
            else if (t.IsOp(">>"))
            {
                depth -= 2;
            }
            else if (t.IsOp("<>"))
            {
                // ARRAY<> is not valid; treat as open+close.
            }
            else if (t.IsOp(">=") || t.IsOp("->>"))
            {
                depth--;
            }

            _p++;
            if (depth <= 0)
            {
                return;
            }
        }
    }

    private bool IsAngleTypeName(Token t) =>
        _r.AngleTypes && t.IsWord && t.Upper is "ARRAY" or "STRUCT" or "MAP" or "ROW" or "MULTISET";

    /// <summary>
    /// Snowflake/Databricks <c>IDENTIFIER('db.schema.t')</c>: a name given as a string literal. The parts share the
    /// string token. A variable argument (<c>IDENTIFIER($t)</c>, <c>IDENTIFIER(:t)</c>) cannot be resolved: null.
    /// </summary>
    private QName? TryParseIdentifierFunction(out bool consumed)
    {
        consumed = false;
        if (!Is("IDENTIFIER") || !At(1).IsOp("(") || !At(3).IsOp(")") || At(2).Kind is not (TokenKind.String or TokenKind.Variable))
        {
            return null;
        }

        var arg = At(2);
        _p += 4;
        consumed = true;
        if (arg.Kind != TokenKind.String)
        {
            return null;
        }

        var parts = new List<Ident>();
        foreach (var raw in arg.Value.Split('.'))
        {
            var quoted = raw.Length >= 2 && raw[0] == '"' && raw[^1] == '"';
            var text = quoted ? raw[1..^1] : raw;
            if (text.Length == 0)
            {
                return null;
            }

            parts.Add(new Ident(arg, text, _v.Normalize(text, quoted), quoted));
        }

        return new QName(parts);
    }

    /// <summary>
    /// Hive/Spark <c>LATERAL VIEW [OUTER] explode(arr) t AS a, b</c>: a lateral source whose columns are the aliases
    /// (bound against the sources before it).
    /// </summary>
    private DerivedTableRef ParseLateralView()
    {
        _p += 2; // LATERAL VIEW
        Accept("OUTER");
        var items = new List<ExprItem>();
        while (!AtEnd && !Cur.IsTerminator && !(IsNameToken(Cur) && !At(1).IsOp("(") && !At(1).IsOp(".")))
        {
            var before = _p;
            items.AddRange(ParseExpr().Items);
            if (_p == before)
            {
                break;
            }
        }

        var s = new SelectQuery();
        Ident? tableAlias = null;
        if (IsNameToken(Cur) && !Is("AS"))
        {
            tableAlias = MakeIdent(Cur);
            _p++;
        }

        var first = true;
        if (Accept("AS"))
        {
            while (IsNameToken(Cur))
            {
                s.Items.Add(new SelectItem(first ? new Expr(items) : Expr.Empty, MakeIdent(Cur), null));
                first = false;
                _p++;
                if (!AcceptOp(","))
                {
                    break;
                }
            }
        }

        if (first)
        {
            s.Items.Add(new SelectItem(new Expr(items), null, null));
        }

        return new DerivedTableRef(s, lateral: true) { Alias = tableAlias };
    }

    /// <summary>ClickHouse <c>[LEFT] ARRAY JOIN arr AS a, other AS b</c>: a lateral source whose columns are the aliases.</summary>
    private DerivedTableRef ParseArrayJoin()
    {
        var s = new SelectQuery();
        while (!AtEnd && !Cur.IsTerminator)
        {
            var e = ParseExpr();
            Ident? alias = null;
            if (Accept("AS"))
            {
                alias = ParseIdent(allowReserved: true);
            }
            else if (IsAliasCandidate(Cur))
            {
                alias = MakeIdent(Cur);
                _p++;
            }

            if (e.Items.Count == 0 && alias is null)
            {
                break;
            }

            s.Items.Add(new SelectItem(e, alias, null) { Element = true });
            if (!AcceptOp(","))
            {
                break;
            }
        }

        return new DerivedTableRef(s, lateral: true);
    }

    /// <summary>
    /// Snowflake/Databricks <c>COPY INTO target [(cols)] FROM source</c>: loading into a table (an insert whose source
    /// is a query or a table), or unloading a table or query into a stage/location.
    /// </summary>
    private Stmt? ParseCopyInto()
    {
        _p += 2; // COPY INTO
        QName? target = null;
        if (Cur.Kind is TokenKind.Variable or TokenKind.String)
        {
            _p++; // @stage / 's3://...'
        }
        else
        {
            target = ParseQName(allowReserved: true);
        }

        List<Ident>? columns = IsOp("(") && !IsQueryStart(1) ? ParseIdentList() : null;
        Query? source = null;
        QName? sourceTable = null;
        if (Accept("FROM"))
        {
            if (IsOp("(") && IsQueryStart(1))
            {
                _p++;
                source = ParseQuery();
                SkipToClose();
            }
            else if (Cur.Kind is TokenKind.Variable or TokenKind.String)
            {
                _p++;
            }
            else if (IsNameToken(Cur))
            {
                sourceTable = ParseQName(allowReserved: true);
            }
        }

        // FILES = (...), PATTERN = '...', FILE_FORMAT = (...), VALIDATION_MODE, ...: options only.
        SkipToStatementEnd();
        if (target is not null)
        {
            var ins = new InsertStmt(new NamedTableRef(target)) { Columns = columns };
            if (source is not null)
            {
                ins.Source = source;
            }
            else if (sourceTable is not null)
            {
                var s = new SelectQuery();
                s.Items.Add(new SelectItem(Expr.Empty, null, new StarRef(null, sourceTable.Last.Token)));
                s.From.Add(new NamedTableRef(sourceTable));
                ins.Source = s;
            }

            return ins;
        }

        if (source is not null)
        {
            return new QueryStmt(source);
        }

        if (sourceTable is not null)
        {
            var refs = new TableRefsStmt();
            refs.Tables.Add(sourceTable);
            refs.Columns.Add([]);
            return refs;
        }

        return null;
    }

    /// <summary>DuckDB <c>PIVOT t ON col USING agg(x) GROUP BY g</c> (and <c>UNPIVOT t ON cols INTO NAME n VALUE v</c>).</summary>
    private QueryStmt? ParsePivotStatement()
    {
        _p++; // PIVOT / UNPIVOT
        if (ParseTablePrimary() is not { } source)
        {
            SkipToStatementEnd();
            return null;
        }

        var s = new SelectQuery();
        s.Items.Add(new SelectItem(Expr.Empty, null, new StarRef(null, Prev)));
        s.From.Add(source);
        while (!StmtEnd)
        {
            if (Cur.IsWord && Cur.Upper is "ON" or "USING" or "GROUP" or "BY" or "INTO" or "NAME" or "VALUE" or "IN")
            {
                var into = Cur.Upper is "INTO" or "NAME" or "VALUE";
                _p++;
                if (into)
                {
                    if (IsNameToken(Cur) && !Cur.Is("NAME") && !Cur.Is("VALUE"))
                    {
                        _p++; // output column names of UNPIVOT
                    }

                    continue;
                }

                continue;
            }

            var before = _p;
            var e = ParseExpr();
            if (e.Items.Count > 0)
            {
                s.Misc.Add(e);
            }

            if (Accept("AS"))
            {
                _p++;
            }

            if (!AcceptOp(",") && _p == before)
            {
                _p++;
            }
        }

        return new QueryStmt(s);
    }

    /// <summary>A query held in a string literal (Redshift <c>UNLOAD ('select ...')</c>): parsed in place, positions stay exact.</summary>
    private GenericStmt? ParseQueryInString(Token str)
    {
        var body = ParseEmbedded(str);
        var g = new GenericStmt();
        foreach (var s in body)
        {
            if (s is QueryStmt q)
            {
                g.Exprs.Add(new Expr([new SubqueryExpr(q.Query)]));
            }
        }

        return g.Exprs.Count > 0 ? g : null;
    }

    /// <summary>Snowflake Scripting <c>LET x [type] := expr</c>, <c>LET c CURSOR FOR query</c>, <c>LET rs RESULTSET := (query)</c>.</summary>
    private DeclareStmt ParseLet()
    {
        _p++; // LET
        var start = _p;
        var v = new VarDecl(MakeIdent(Cur));
        _p++;
        ParseVarDeclRest(v);
        var decl = new DeclareStmt([]);
        decl.Vars.Add(Finish(v, start));
        SkipToStatementEnd();
        return decl;
    }

    /// <summary>
    /// <c>USE x</c> and its qualified forms: <c>USE [DATABASE|CATALOG|SCHEMA|NAMESPACE] name</c>, <c>USE db.schema</c>
    /// (Snowflake, Databricks, Trino). <c>USE WAREHOUSE</c>, <c>USE ROLE</c> and <c>USE SECONDARY ROLES</c> name no schema.
    /// </summary>
    private SetSchemaStmt? ParseUse()
    {
        _p++; // USE
        if (Cur.IsWord && Cur.Upper is "WAREHOUSE" or "ROLE" or "SECONDARY")
        {
            SkipToStatementEnd();
            return null;
        }

        var database = Cur.IsWord && Cur.Upper is "DATABASE" or "CATALOG" && IsNameToken(At(1)) || (_v == SqlDialect.Snowflake && !Is("SCHEMA") && !At(1).IsOp("."));
        if (_d != SqlDialect.TSql)
        {
            if (Cur.IsWord && Cur.Upper is "DATABASE" or "CATALOG" or "SCHEMA" or "NAMESPACE" && (IsNameToken(At(1)) || IsAt(1, "IDENTIFIER")))
            {
                _p++;
            }
        }

        if (_d == SqlDialect.TSql || _d == SqlDialect.MySql)
        {
            var db = ParseIdent(allowReserved: true);
            return db is null ? null : new SetSchemaStmt([db], isUse: true);
        }

        var name = ParseQName(allowReserved: true);
        SkipToStatementEnd();
        if (name is null)
        {
            return null;
        }

        if (name.Parts.Count >= 2)
        {
            return new SetSchemaStmt([name.Last], isUse: true) { Database = name.Parts[^2] };
        }

        return database ? new SetSchemaStmt([], isUse: true) { Database = name.Last } : new SetSchemaStmt([name.Last], isUse: true);
    }

    /// <summary>Snowflake <c>CREATE STREAM s ON TABLE|VIEW t</c>: a relation with the columns of its source.</summary>
    private CreateTableStmt? ParseCreateStream()
    {
        _p++; // STREAM
        AcceptSeq("IF", "NOT", "EXISTS");
        if (ParseQName(allowReserved: true) is not { } name)
        {
            SkipToStatementEnd();
            return null;
        }

        var ct = new CreateTableStmt(name) { What = "STREAM" };
        while (!StmtEnd)
        {
            if (Accept("ON") && Cur.IsWord && Cur.Upper is "TABLE" or "VIEW" or "STAGE" or "EXTERNAL" or "DYNAMIC" or "EVENT" or "DIRECTORY")
            {
                var isStage = Cur.Upper is "STAGE" or "DIRECTORY";
                while (Cur.IsWord && Cur.Upper is "TABLE" or "VIEW" or "EXTERNAL" or "DYNAMIC" or "EVENT" or "STAGE" or "DIRECTORY")
                {
                    _p++;
                }

                if (!isStage && ParseQName(allowReserved: true) is { } source)
                {
                    ct.Parents.Add(source);
                }

                continue;
            }

            if (Accept("CLONE") && ParseQName(allowReserved: true) is { } cloned)
            {
                ct.Parents.Add(cloned);
                continue;
            }

            SkipBalanced();
        }

        return ct;
    }

    /// <summary>Snowflake <c>CREATE TASK t ... AS stmt</c>, <c>CREATE PIPE p ... AS COPY INTO ...</c>: the statement is indexed.</summary>
    private Stmt? ParseCreateWithBody()
    {
        _p++; // TASK / PIPE
        while (!StmtEnd && !Is("AS"))
        {
            if (Is("WHEN"))
            {
                _p++;
                var start = _p;
                var cond = new GenericStmt();
                cond.Exprs.Add(ParseExpr());
                if (Is("AS"))
                {
                    _p++;
                    return StmtEnd ? Finish(cond, start) : ParseStatement();
                }

                continue;
            }

            SkipBalanced();
        }

        if (!Accept("AS") || StmtEnd)
        {
            return null;
        }

        return ParseStatement();
    }

    /// <summary>
    /// Macros: Teradata <c>CREATE MACRO m (p INT) AS (stmt; stmt;)</c> (run with <c>EXEC m(1)</c>), DuckDB
    /// <c>CREATE MACRO m(a, b) AS a + b</c> / <c>AS TABLE SELECT ...</c>, Hive <c>CREATE TEMPORARY MACRO m(x INT) expr</c>.
    /// Modelled as routines whose parameters are locals of the body.
    /// </summary>
    private CreateRoutineStmt? ParseCreateMacro()
    {
        _p++; // MACRO
        AcceptSeq("IF", "NOT", "EXISTS");
        if (ParseQName(allowReserved: true) is not { } name)
        {
            SkipToStatementEnd();
            return null;
        }

        var r = new CreateRoutineStmt(name, _v == SqlDialect.Teradata ? ObjectKind.Procedure : ObjectKind.Function) { Language = "macro" };
        if (IsOp("(") && _v == SqlDialect.DuckDb)
        {
            // DuckDB macro parameters are names (with optional defaults): (a, b := 5)
            _p++;
            while (!StmtEnd && !IsOp(")"))
            {
                var pstart = _p;
                if (IsNameToken(Cur))
                {
                    var p = new ParamDef(MakeIdent(Cur), "", "IN");
                    _p++;
                    if (AcceptOp(":=") || AcceptOp("="))
                    {
                        p.Default = ParseExpr(paren: true);
                    }

                    r.Params.Add(Finish(p, pstart));
                }

                SkipClause();
                if (!AcceptOp(","))
                {
                    break;
                }
            }

            AcceptOp(")");
        }
        else if (IsOp("("))
        {
            ParseParams(r.Params);
        }

        var hasAs = Accept("AS");
        if (_v == SqlDialect.Teradata && IsOp("("))
        {
            // AS ( stmt; stmt; ): the statements inside the parentheses.
            var open = _p;
            var close = open + 1;
            for (var depth = 1; close < _end && _t[close].Kind != TokenKind.EndOfFile; close++)
            {
                depth += _t[close].IsOp("(") ? 1 : _t[close].IsOp(")") ? -1 : 0;
                if (depth == 0)
                {
                    break; // the statements inside end with ';', which SkipBalanced stops at
                }
            }

            var saveEnd = _end;
            _p = open + 1;
            _end = close;
            r.Body = ParseStatements();
            _end = saveEnd;
            _p = close + 1;
            SkipToStatementEnd();
            return r;
        }

        Accept("TABLE");
        var start = _p;
        if (IsQueryStart())
        {
            r.Body = [Finish(new QueryStmt(ParseQuery()), start)];
        }
        else if (hasAs || _v == SqlDialect.Hive)
        {
            var g = new GenericStmt();
            g.Exprs.Add(ParseExpr());
            r.Body = [Finish(g, start)];
        }

        SkipToStatementEnd();
        return r;
    }

    /// <summary>
    /// BigQuery project names may contain dashes unquoted: <c>FROM my-project.dataset.t</c>. Joins the adjacent
    /// <c>-</c>-separated parts into one identifier when a <c>.</c> follows (a subtraction is never followed by one).
    /// </summary>
    private Ident HyphenatedProject(Ident first)
    {
        var k = 0;
        while (At(k).IsOp("-") && At(k).Start == (k == 0 ? Prev.End : At(k - 1).End) && At(k + 1).Kind is TokenKind.Word or TokenKind.Number && At(k + 1).Start == At(k).End)
        {
            k += 2;
            while (At(k).Kind is TokenKind.Word or TokenKind.Number && At(k).Start == At(k - 1).End)
            {
                k++; // 1a -> Number "1", Word "a"
            }
        }

        if (k == 0 || !At(k).IsOp("."))
        {
            return first;
        }

        var start = first.Token.Start;
        var end = At(k - 1).End;
        _p += k;
        var text = _text[start..end];
        var token = new Token(TokenKind.Word, start, end, text, text);
        return new Ident(token, text, _v.Normalize(text, quoted: false), false);
    }

    /// <summary>
    /// BigQuery pipe syntax after a FROM-first source: <c>FROM t |&gt; WHERE ... |&gt; SELECT ... |&gt; JOIN u ON ...</c>.
    /// The stages' expressions are bound against the sources; aliases introduced by earlier stages are not tracked.
    /// </summary>
    private void ParsePipeStages(SelectQuery s)
    {
        while (IsOp("|") && At(1).IsOp(">") && At(1).Start == Cur.End)
        {
            _p += 2;
            var u = Cur.Upper;
            if (u is "JOIN" or "LEFT" or "RIGHT" or "INNER" or "FULL" or "CROSS")
            {
                while (Cur.IsWord && Cur.Upper is "LEFT" or "RIGHT" or "INNER" or "FULL" or "CROSS" or "OUTER")
                {
                    _p++;
                }

                Accept("JOIN");
                if (ParseTablePrimary() is { } right)
                {
                    Expr? on = Accept("ON") ? ParseExpr() : null;
                    var usingCols = Accept("USING") ? ParseIdentList() : null;
                    s.From.Add(new JoinRef(s.From.Count > 0 ? s.From[^1] : right, right, on, usingCols));
                    if (s.From.Count > 1)
                    {
                        s.From.RemoveAt(s.From.Count - 2);
                    }
                }

                continue;
            }

            if (u is "WHERE" or "SELECT" or "EXTEND" or "AGGREGATE" or "SET" or "ORDER" or "GROUP" or "LIMIT" or "DISTINCT" or "WINDOW")
            {
                _p++;
                Accept("BY");
                while (!AtEnd && !Cur.IsTerminator && !(IsOp("|") && At(1).IsOp(">")))
                {
                    var before = _p;
                    var e = ParseExpr();
                    if (e.Items.Count > 0)
                    {
                        s.Misc.Add(e);
                    }

                    if (Accept("AS"))
                    {
                        _p++;
                    }

                    if (!AcceptOp(",") && !AcceptOp("=") && _p == before)
                    {
                        _p++;
                    }
                }

                continue;
            }

            while (!AtEnd && !Cur.IsTerminator && !(IsOp("|") && At(1).IsOp(">")))
            {
                SkipBalanced(); // DROP, RENAME, AS, PIVOT, UNION, TABLESAMPLE, CALL, ...
            }
        }
    }

    /// <summary>Object kinds that DESCRIBE / GRANT ... ON name but that are not relations (warehouses, stages, users, ...).</summary>
    private static readonly HashSet<string> NonRelationKinds =
    [
        "WAREHOUSE", "ALERT", "USER", "ROLE", "SHARE", "STAGE", "FILE", "PIPE", "TASK", "FUNCTION", "PROCEDURE", "SCHEMA", "DATABASE",
        "INTEGRATION", "STORAGE", "NETWORK", "SECRET", "RESULT", "SEQUENCE", "CATALOG", "VOLUME", "CONNECTION", "NOTEBOOK", "GIT",
        "COMPUTE", "CORTEX", "MODEL", "MASKING", "ROW", "SESSION", "API", "PACKAGE", "TYPE", "SEMANTIC", "SERVICE", "IMAGE",
        "AGGREGATION", "PROJECTION", "POLICY", "TAG", "PROVIDER", "RECIPIENT", "ACCOUNT", "FUTURE", "APPLICATION", "REPLICATION",
        "FAILOVER", "RESOURCE", "SNAPSHOT", "STREAMLIT", "DATASET", "WIDGET", "MACRO", "DICTIONARY", "CLUSTER", "SETTINGS", "QUOTA",
        "PROFILE", "DATASHARE", "LIBRARY", "EXTENSION", "LANGUAGE", "TABLESPACE", "DOMAIN", "FOREIGN", "SERVER", "LOCATION",
        "CREDENTIAL", "METASTORE", "EXTERNAL", "ORGANIZATION", "WORKSPACE", "SYSTEM", "INDEX", "TRIGGER", "ROUTINE", "PIVOT",
        "STREAM", "AUTHENTICATION", "NOTIFICATION", "SECURITY", "ACCESS", "MCP", "SEMANTIC", "PASSWORD", "BUDGET", "LISTING",
        "WAREHOUSES", "DATABASES", "SCHEMAS", "FUNCTIONS", "PROCEDURES", "TASKS", "STAGES", "PIPES", "STREAMS", "USERS", "ROLES",
        "INPUT", "OUTPUT",
    ];
}
