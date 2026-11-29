using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Syntax;

public sealed partial class SqlParser
{
    private static readonly HashSet<string> NotAliases =
    [
        "LIMIT", "OFFSET", "FETCH", "WINDOW", "QUALIFY", "PIVOT", "UNPIVOT", "SAMPLE", "TABLESAMPLE", "USE", "FORCE", "IGNORE",
        "PARTITION", "START", "CONNECT", "LOCK", "OPTION", "RETURNING", "NATURAL", "OUTER", "CROSS", "SEMI", "ANTI", "INNER",
        "LEFT", "RIGHT", "FULL", "JOIN", "APPLY", "ON", "USING", "WHERE", "GROUP", "ORDER", "HAVING", "UNION", "EXCEPT",
        "INTERSECT", "MINUS", "INTO", "VALUES", "SET", "FROM", "WITH", "FOR", "LOOP", "THEN", "OVERRIDING", "DEFAULT",
        "EXCEPTION", "MODEL", "MATCH_RECOGNIZE", "HASH", "MERGE", "ASOF", "GLOBAL", "LATERAL", "OUTPUT", "LANGUAGE",
        "RETURNS", "AS", "WHEN", "INCLUDE", "NOLOCK", "ONLY", "SEARCH", "CYCLE", "ASC", "DESC", "PREWHERE", "FINAL",
        "MATCH_CONDITION",
    ];

    /// <summary>A table alias here: not a clause that merely starts with a non-reserved word (<c>DISTRIBUTE BY</c>, <c>ARRAY JOIN</c>, ...).</summary>
    private bool IsTableAliasHere() =>
        IsAliasCandidate(Cur)
        && !(Cur.Upper is "CLUSTER" or "DISTRIBUTE" or "SORT" && IsAt(1, "BY"))
        && !(Cur.Upper is "ARRAY" && IsAt(1, "JOIN"))
        && !(Cur.Upper is "VERSION" or "TIMESTAMP" && IsAt(1, "AS") && IsAt(2, "OF"))
        && !(_v == SqlDialect.Snowflake && Cur.Upper is "BEFORE" or "CHANGES" && At(1).IsOp("("))
        && !(Cur.Upper is "SETTINGS" or "FORMAT" && _v == SqlDialect.ClickHouse);

    private static bool IsAliasCandidate(Token t) =>
        t.Kind == TokenKind.QuotedIdent
        || (t.Kind == TokenKind.Word && !Keywords.IsReserved(t.Upper) && !Keywords.ClauseStops.Contains(t.Upper) && !NotAliases.Contains(t.Upper));

    private QueryStmt ParseQueryStatement(bool perform = false)
    {
        if (perform)
        {
            // PERFORM is SELECT without a result: parse it as one.
            return new QueryStmt(ParseSelect());
        }

        return new QueryStmt(ParseQuery());
    }

    private Stmt? ParseWithStatement()
    {
        var ctes = new List<Cte>();
        var recursive = ParseWithClause(ctes);
        List<Cte>? target = null;
        Stmt? stmt = null;
        switch (Cur.Upper)
        {
            case "INSERT":
                var ins = ParseInsert();
                target = ins.With;
                stmt = ins;
                break;
            case "UPDATE":
                var upd = ParseUpdate();
                target = upd.With;
                stmt = upd;
                break;
            case "DELETE":
                var del = ParseDelete();
                target = del.With;
                stmt = del;
                break;
            case "MERGE":
                var merge = ParseMerge();
                target = merge?.With;
                stmt = merge;
                break;
        }

        if (stmt is not null)
        {
            target!.InsertRange(0, ctes);
            return stmt;
        }

        var q = ParseSetOps();
        q.With.InsertRange(0, ctes);
        q.Recursive |= recursive;
        ParseOrderLimit(q);
        return new QueryStmt(q);
    }

    private Query ParseQuery()
    {
        EnsureStack();
        var ctes = new List<Cte>();
        var recursive = Is("WITH") && ParseWithClause(ctes);
        var q = ParseSetOps();
        q.With.InsertRange(0, ctes);
        q.Recursive |= recursive;
        ParseOrderLimit(q);
        return q;
    }

    private bool ParseWithClause(List<Cte> ctes)
    {
        _p++; // WITH
        var recursive = Accept("RECURSIVE");
        while (!AtEnd)
        {
            if (_v == SqlDialect.ClickHouse && !(IsNameToken(Cur) && IsAt(1, "AS")))
            {
                // ClickHouse: WITH <expression> AS <identifier>
                var value = ParseExpr();
                if (!Accept("AS") || ParseIdent(allowReserved: true) is not { } valueName)
                {
                    break;
                }

                ctes.Add(ScalarCte(valueName, value));
                if (!AcceptOp(","))
                {
                    break;
                }

                continue;
            }

            var name = ParseIdent(allowReserved: false);
            if (name is null)
            {
                break;
            }

            List<Ident>? cols = IsOp("(") ? ParseIdentList() : null;
            Accept("AS");
            Accept("NOT");
            Accept("MATERIALIZED");
            Query? q = null;
            Stmt? dml = null;
            if (IsOp("(") && _v == SqlDialect.ClickHouse && !IsQueryStart(1))
            {
                // ClickHouse scalar CTE: WITH x AS (expr)
                ctes.Add(ScalarCte(name, ParseExpr()));
                if (!AcceptOp(","))
                {
                    break;
                }

                continue;
            }

            if (IsOp("("))
            {
                _p++;
                if (IsQueryStart())
                {
                    q = ParseQuery();
                }
                else if (Cur.Upper is "INSERT" or "UPDATE" or "DELETE" or "MERGE")
                {
                    var start = _p;
                    dml = ParseStatement();
                    if (dml is not null)
                    {
                        Finish(dml, start);
                    }
                }

                SkipToClose();
            }

            // PostgreSQL SEARCH / CYCLE clauses.
            while (Is("SEARCH") || Is("CYCLE"))
            {
                while (!AtEnd && !IsOp(",") && !IsQueryStart() && !Cur.IsTerminator && !(Cur.Upper is "INSERT" or "UPDATE" or "DELETE" or "MERGE"))
                {
                    SkipBalanced();
                }
            }

            ctes.Add(new Cte(name, cols, q, dml));
            if (!AcceptOp(","))
            {
                break;
            }
        }

        return recursive;
    }

    private static Cte ScalarCte(Ident name, Expr value)
    {
        var s = new SelectQuery();
        s.Items.Add(new SelectItem(value, null, null));
        return new Cte(name, null, s, null) { Scalar = true };
    }

    private Query ParseSetOps()
    {
        var left = ParseQueryPrimary();
        while (Cur.IsWord && Cur.Upper is "UNION" or "INTERSECT" or "EXCEPT" or "MINUS")
        {
            var op = Cur.Upper;
            _p++;
            if (!Accept("ALL"))
            {
                Accept("DISTINCT");
            }

            Accept("CORRESPONDING");
            var right = ParseQueryPrimary();
            left = new SetOpQuery(left, right, op);
        }

        return left;
    }

    private Query ParseQueryPrimary()
    {
        if (IsOp("(") && IsQueryStart(1))
        {
            _p++;
            var q = ParseQuery();
            SkipToClose();
            return q;
        }

        if (Is("SELECT"))
        {
            return ParseSelect();
        }

        if (Is("VALUES"))
        {
            return ParseValues();
        }

        if (Is("WITH"))
        {
            return ParseQuery();
        }

        if (Is("TABLE") && At(1).IsName)
        {
            _p++;
            var s = new SelectQuery();
            if (ParseQName() is { } name)
            {
                s.Items.Add(new SelectItem(Expr.Empty, null, new StarRef(null, Prev)));
                s.From.Add(new NamedTableRef(name));
            }

            return s;
        }

        return new SelectQuery();
    }

    private ValuesQuery ParseValues()
    {
        _p++; // VALUES
        var rows = new List<Expr>();
        var arity = 0;
        while (!AtEnd)
        {
            Accept("ROW");
            if (!IsOp("("))
            {
                break;
            }

            var items = new List<ExprItem>();
            _p++;
            var n = 0;
            while (!AtEnd && !IsOp(")") && !Cur.IsTerminator)
            {
                var before = _p;
                items.AddRange(ParseExpr(paren: true).Items);
                n++;
                if (!AcceptOp(",") && _p == before)
                {
                    _p++;
                }
            }

            AcceptOp(")");
            if (rows.Count == 0)
            {
                arity = n;
            }

            rows.Add(new Expr(items));
            if (!AcceptOp(","))
            {
                break;
            }
        }

        return new ValuesQuery(rows) { Arity = arity };
    }

    private void ParseOrderLimit(Query q)
    {
        while (!AtEnd)
        {
            if (Is("ORDER") && IsAt(1, "BY"))
            {
                _p += 2;
                Accept("SIBLINGS");
                ParseOrderItems(q.OrderBy);
            }
            else if (Is("LIMIT"))
            {
                _p++;
                q.Tail.Add(ParseExpr());
                if (AcceptOp(","))
                {
                    q.Tail.Add(ParseExpr());
                }

                if (Accept("BY"))
                {
                    // ClickHouse LIMIT n BY expr, ...
                    while (!AtEnd)
                    {
                        q.Tail.Add(ParseExpr());
                        if (!AcceptOp(","))
                        {
                            break;
                        }
                    }
                }
            }
            else if (Cur.Upper is "CLUSTER" or "DISTRIBUTE" or "SORT" && IsAt(1, "BY"))
            {
                // Spark / Hive: CLUSTER BY, DISTRIBUTE BY, SORT BY (like ORDER BY).
                _p += 2;
                ParseOrderItems(q.OrderBy);
            }
            else if (_v == SqlDialect.ClickHouse && Cur.Upper is "SETTINGS" or "FORMAT")
            {
                SkipToStatementEnd();
            }
            else if (AcceptSeq("USING", "SAMPLE"))
            {
                SkipSampleClause();
            }
            else if (Is("OFFSET"))
            {
                _p++;
                q.Tail.Add(ParseLimitExpr());
                if (!Accept("ROWS"))
                {
                    Accept("ROW");
                }
            }
            else if (Is("FETCH") && At(1).Upper is "FIRST" or "NEXT")
            {
                _p += 2;
                q.Tail.Add(ParseLimitExpr());
                while (Cur.IsWord && Cur.Upper is "ROW" or "ROWS" or "ONLY" or "WITH" or "TIES" or "PERCENT")
                {
                    _p++;
                }
            }
            else if (Is("FOR") && At(1).Upper is "UPDATE" or "SHARE" or "NO" or "KEY" or "XML" or "JSON" or "BROWSE" or "READ")
            {
                _p++;
                while (!AtEnd && !Cur.IsTerminator && !IsOp(")") && !(Cur.IsWord && Cur.Upper is "UNION" or "INTERSECT" or "EXCEPT" or "OPTION" or "INTO" or "LOOP"))
                {
                    if (Cur.IsWord && Keywords.StatementStarts.Contains(Cur.Upper) && !Cur.Is("UPDATE"))
                    {
                        break;
                    }

                    SkipBalanced();
                }
            }
            else if (Is("OPTION") && At(1).IsOp("("))
            {
                _p++;
                SkipBalanced();
            }
            else if (Is("LOCK") && IsAt(1, "IN"))
            {
                _p += 4; // LOCK IN SHARE MODE
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>An OFFSET / FETCH count, which is followed by <c>ROW[S] [ONLY]</c> keywords rather than an alias.</summary>
    private Expr ParseLimitExpr()
    {
        var save = _stop;
        _stop = static t => t.IsWord && t.Upper is "ROW" or "ROWS" or "ONLY" or "PERCENT" or "WITH" or "FETCH";
        try
        {
            return ParseExpr();
        }
        finally
        {
            _stop = save;
        }
    }

    private void ParseOrderItems(List<Expr> into)
    {
        while (!AtEnd)
        {
            var e = ParseExpr();
            into.Add(e);
            while (Cur.IsWord && Cur.Upper is "ASC" or "DESC" or "NULLS" or "FIRST" or "LAST")
            {
                _p++;
            }

            if (Is("USING"))
            {
                _p += 2;
            }

            if (AcceptSeq("WITH", "FILL"))
            {
                // ClickHouse ORDER BY x WITH FILL FROM a TO b STEP c
                while (Cur.IsWord && Cur.Upper is "FROM" or "TO" or "STEP" or "STALENESS")
                {
                    _p++;
                    into.Add(ParseExpr());
                }
            }

            if (!AcceptOp(","))
            {
                break;
            }
        }
    }

    private SelectQuery ParseSelect()
    {
        var s = new SelectQuery();
        _p++; // SELECT / PERFORM
        if (Is("AS") && At(1).Upper is "STRUCT" or "VALUE")
        {
            _p += 2; // BigQuery SELECT AS STRUCT / AS VALUE
        }

        while (Cur.IsWord)
        {
            if (Is("DISTINCT") && IsAt(1, "ON") && At(2).IsOp("("))
            {
                _p += 2;
                var items = new List<ExprItem>();
                ParseParenGroup(items);
                s.DistinctOn.Add(new Expr(items));
                continue;
            }

            if (Is("TOP"))
            {
                _p++;
                if (IsOp("("))
                {
                    var items = new List<ExprItem>();
                    ParseParenGroup(items);
                    s.Top.Add(new Expr(items));
                }
                else
                {
                    _p++;
                }

                Accept("PERCENT");
                AcceptSeq("WITH", "TIES");
                continue;
            }

            if (Is("NORMALIZE") && _v == SqlDialect.Teradata)
            {
                _p++; // SELECT NORMALIZE [ON MEETS OR OVERLAPS]
                _ = AcceptSeq("ON", "MEETS", "OR", "OVERLAPS") || AcceptSeq("ON", "OVERLAPS", "OR", "MEETS") || AcceptSeq("ON", "MEETS") || AcceptSeq("ON", "OVERLAPS");
                continue;
            }

            if (Cur.Upper is "ALL" or "DISTINCT" or "DISTINCTROW" or "UNIQUE" or "HIGH_PRIORITY" or "STRAIGHT_JOIN" or "SQL_CALC_FOUND_ROWS"
                or "SQL_NO_CACHE" or "SQL_CACHE" or "SQL_SMALL_RESULT" or "SQL_BIG_RESULT" or "SQL_BUFFER_RESULT")
            {
                _p++;
                continue;
            }

            break;
        }

        if (Is("INTO") && _d == SqlDialect.Postgres)
        {
            // PL/pgSQL SELECT INTO [STRICT] v1, v2 expr, ... FROM ...
            _p++;
            Accept("STRICT");
            while (!AtEnd)
            {
                if (Cur.Kind == TokenKind.Variable)
                {
                    s.Into.Add(new Expr([ParseVarRef()]));
                }
                else if (IsNameToken(Cur) && ParseQName() is { } target)
                {
                    s.Into.Add(new Expr([new NameRef(target)]));
                }
                else
                {
                    break;
                }

                if (!AcceptOp(","))
                {
                    break;
                }
            }
        }

        while (!AtEnd)
        {
            if (Is("FROM") || Is("INTO") || Cur.IsTerminator)
            {
                break;
            }

            if (ParseSelectItem() is { } item)
            {
                s.Items.Add(item);
            }

            if (!AcceptOp(","))
            {
                break;
            }
        }

        ParseSelectTail(s);
        return s;
    }

    /// <summary>The clauses after the select list: INTO, FROM, WHERE, GROUP BY, HAVING, WINDOW, QUALIFY, ...</summary>
    private void ParseSelectTail(SelectQuery s)
    {
        while (!AtEnd)
        {
            if (Is("INTO") || AcceptSeq("BULK", "COLLECT") && Is("INTO"))
            {
                _p++;
                while (Cur.IsWord && Cur.Upper is "TEMP" or "TEMPORARY" or "UNLOGGED" or "TABLE" or "OUTFILE" or "DUMPFILE" or "LOCAL")
                {
                    _p++;
                }

                while (!AtEnd)
                {
                    var before = _p;
                    var e = ParseExpr();
                    if (e.Items.Count > 0)
                    {
                        s.Into.Add(e);
                    }

                    if (!AcceptOp(",") || _p == before)
                    {
                        break;
                    }
                }
            }
            else if (Accept("FROM"))
            {
                s.From.AddRange(ParseFromList());
            }
            else if (Accept("WHERE"))
            {
                if (AcceptSeq("CURRENT", "OF"))
                {
                    _p++;
                }
                else
                {
                    s.Where = ParseExpr();
                }
            }
            else if (Is("GROUP") && IsAt(1, "BY"))
            {
                _p += 2;
                if (!Accept("ALL"))
                {
                    Accept("DISTINCT");
                }

                while (!AtEnd)
                {
                    s.GroupBy.Add(ParseExpr());
                    if (!AcceptOp(","))
                    {
                        break;
                    }
                }

                if (Is("WITH") && At(1).Upper is "ROLLUP" or "CUBE" or "TOTALS")
                {
                    _p += 2;
                }
            }
            else if (Accept("HAVING"))
            {
                s.Having = ParseExpr();
            }
            else if (Is("WINDOW") && At(1).IsName)
            {
                _p++;
                while (ParseIdent() is { } w)
                {
                    Accept("AS");
                    var items = new List<ExprItem>();
                    if (IsOp("("))
                    {
                        ParseParenGroup(items);
                    }

                    s.Windows.Add((w, new Expr(items)));
                    if (!AcceptOp(","))
                    {
                        break;
                    }
                }
            }
            else if (Accept("QUALIFY") || Accept("PREWHERE"))
            {
                s.Misc.Add(ParseExpr());
            }
            else if (AcceptSeq("START", "WITH") || AcceptSeq("CONNECT", "BY"))
            {
                Accept("NOCYCLE");
                Accept("PRIOR");
                s.Misc.Add(ParseExpr());
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>
    /// DuckDB / Hive FROM-first statements: <c>FROM t [WHERE ...]</c> (a <c>SELECT *</c>), <c>FROM t SELECT a</c>, and Hive's
    /// multi-insert <c>FROM src INSERT OVERWRITE TABLE t1 SELECT a INSERT INTO t2 SELECT b</c>.
    /// </summary>
    private Stmt? ParseFromFirst()
    {
        _p++; // FROM
        var from = ParseFromList();
        if (Is("INSERT"))
        {
            var body = new List<Stmt>();
            while (Is("INSERT"))
            {
                var start = _p;
                var ins = ParseInsert();
                if (ins.Source is SelectQuery sq)
                {
                    sq.From.InsertRange(0, from);
                }

                body.Add(Finish(ins, start));
                if (_p == start)
                {
                    break;
                }
            }

            return new AnonymousBlockStmt(body);
        }

        SelectQuery s;
        if (Is("SELECT"))
        {
            s = ParseSelect();
        }
        else
        {
            s = new SelectQuery();
            s.Items.Add(new SelectItem(Expr.Empty, null, new StarRef(null, Prev)));
            ParseSelectTail(s);
        }

        s.From.InsertRange(0, from);
        ParseOrderLimit(s);
        ParsePipeStages(s);
        return new QueryStmt(s);
    }

    private SelectItem? ParseSelectItem()
    {
        if (IsOp("*"))
        {
            var star = Cur;
            _p++;
            SkipStarModifiers();
            return new SelectItem(Expr.Empty, null, new StarRef(null, star));
        }

        Token? assign = null;
        if (_d == SqlDialect.TSql && (Cur.Kind == TokenKind.Variable || IsNameToken(Cur)) && At(1).IsOp("=") && !At(2).IsOp("="))
        {
            assign = Cur;
            _p += 2;
        }

        var e = ParseExpr();
        if (e.Items is [StarRef { Qualifier: not null } qs])
        {
            SkipStarModifiers();
            return new SelectItem(e, null, qs);
        }

        Ident? alias = null;
        if (Accept("AS"))
        {
            if (Cur.Kind == TokenKind.String)
            {
                alias = new Ident(Cur, Cur.Value, _v.Normalize(Cur.Value, quoted: true), true);
                _p++;
            }
            else
            {
                alias = ParseIdent(allowReserved: true);
            }
        }
        else if (IsAliasCandidate(Cur))
        {
            alias = MakeIdent(Cur);
            _p++;
        }
        else if (Cur.Kind == TokenKind.String && _d == SqlDialect.TSql)
        {
            alias = new Ident(Cur, Cur.Value, _v.Normalize(Cur.Value, quoted: true), true);
            _p++;
        }

        if (assign is not null && assign.Kind != TokenKind.Variable && alias is null)
        {
            alias = MakeIdent(assign);
            assign = null;
        }

        return new SelectItem(e, alias, null) { AssignTarget = assign };
    }

    private void SkipStarModifiers()
    {
        while (Cur.IsWord)
        {
            if (Cur.Upper is "EXCEPT" or "EXCLUDE" or "REPLACE" or "RENAME" or "APPLY" && At(1).IsOp("("))
            {
                _p++;
                SkipBalanced();
            }
            else if (Cur.Upper is "EXCLUDE" && IsNameToken(At(1)) && _v is SqlDialect.Snowflake or SqlDialect.DuckDb)
            {
                _p += 2; // Snowflake * EXCLUDE col
            }
            else if (Cur.Upper is "RENAME" && IsNameToken(At(1)) && IsAt(2, "AS") && _v == SqlDialect.Snowflake)
            {
                _p += 4; // * RENAME a AS b
            }
            else if (Cur.Upper is "ILIKE" or "LIKE" && At(1).Kind == TokenKind.String && _v is SqlDialect.Snowflake or SqlDialect.DuckDb)
            {
                _p += 2; // * ILIKE '%id'
            }
            else
            {
                break;
            }
        }
    }

    private List<TableRef> ParseFromList()
    {
        var list = new List<TableRef>();
        while (!AtEnd)
        {
            var r = ParseJoinChain();
            if (r is null)
            {
                break;
            }

            list.Add(r);
            if (!AcceptOp(","))
            {
                break;
            }
        }

        return list;
    }

    private TableRef? ParseJoinChain()
    {
        var left = ParseTablePrimary();
        if (left is null)
        {
            return null;
        }

        while (!AtEnd)
        {
            var save = _p;
            var sawJoinWord = false;
            if (Is("LATERAL") && IsAt(1, "VIEW"))
            {
                left = new JoinRef(left, ParseLateralView(), null, null);
                continue;
            }

            while (Cur.IsWord && (Cur.Upper is "NATURAL" or "INNER" or "LEFT" or "RIGHT" or "FULL" or "OUTER" or "CROSS" or "SEMI" or "ANTI" or "HASH" or "LOOP" or "MERGE" or "REMOTE" or "ASOF" or "GLOBAL" or "ANY" or "POSITIONAL" or "REDUCE" or "DIRECTED"
                || (Cur.Upper is "ALL" or "PASTE" && _v == SqlDialect.ClickHouse)))
            {
                _p++;
                sawJoinWord = true;
            }

            if (Is("ARRAY") && IsAt(1, "JOIN"))
            {
                _p += 2;
                left = new JoinRef(left, ParseArrayJoin(), null, null);
                continue;
            }

            if ((!sawJoinWord || !Accept("APPLY")) && !Accept("JOIN") && !Accept("STRAIGHT_JOIN"))
            {
                _p = save;
                break;
            }

            var right = ParseTablePrimary();
            if (right is null)
            {
                break;
            }

            Expr? on = null;
            List<Ident>? usingCols = null;
            if (Is("MATCH_CONDITION") && At(1).IsOp("("))
            {
                // Snowflake ASOF JOIN ... MATCH_CONDITION (a.t >= b.t)
                _p++;
                var items = new List<ExprItem>();
                ParseParenGroup(items);
                right.Misc.Add(new Expr(items));
            }

            if (Accept("ON"))
            {
                on = ParseExpr();
            }
            else if (Accept("USING"))
            {
                usingCols = ParseIdentList();
            }

            left = new JoinRef(left, right, on, usingCols);
        }

        return left;
    }

    private void SkipSampleClause()
    {
        while (!AtEnd && !Cur.IsTerminator && (Cur.Kind is TokenKind.Number || IsOp("%") || IsOp("(") || Cur.IsWord && Cur.Upper is "PERCENT" or "ROWS" or "REPEATABLE" or "RESERVOIR" or "BERNOULLI" or "SYSTEM"))
        {
            SkipBalanced();
        }
    }

    private bool IsFilePathTable() =>
        _v is SqlDialect.SparkSql or SqlDialect.Databricks or SqlDialect.Hive && Cur.IsWord && At(1).IsOp(".") && At(2).Kind == TokenKind.QuotedIdent && At(2).Value.Contains('/')
        && Cur.Upper is "PARQUET" or "DELTA" or "JSON" or "CSV" or "ORC" or "AVRO" or "TEXT" or "BINARYFILE" or "ICEBERG" or "HUDI" or "JDBC";

    private TableRef? ParseTablePrimary()
    {
        EnsureStack();
        var lateral = Accept("LATERAL");
        Accept("ONLY");
        if (Is("STREAM") && (IsNameToken(At(1)) && !At(1).IsOp(".") || At(1).IsOp("(")) && _v is SqlDialect.Databricks or SqlDialect.SparkSql)
        {
            _p++; // Databricks DLT: FROM STREAM raw_events, STREAM(live.x)
            if (IsOp("("))
            {
                _p++;
                var inner = ParseTablePrimary();
                SkipToClose();
                return inner;
            }
        }

        TableRef? r;
        if (IsFilePathTable())
        {
            // Spark: FROM parquet.`/data/x`, DELTA.`/tmp/t`: a path, not a table.
            _p += 3;
            r = new DerivedTableRef(new SelectQuery(), false);
        }
        else if (IsOp("("))
        {
            if (IsQueryStart(1))
            {
                _p++;
                var q = ParseQuery();
                SkipToClose();
                r = new DerivedTableRef(q, lateral);
            }
            else if (IsAt(1, "VALUES"))
            {
                _p++;
                var v = ParseValues();
                SkipToClose();
                r = new DerivedTableRef(v, lateral);
            }
            else
            {
                var save = _p;
                _p++;
                var inner = ParseJoinChain();
                if (inner is null || !IsOp(")"))
                {
                    _p = save;
                    SkipBalanced();
                    return null;
                }

                _p++;
                r = inner;
            }
        }
        else if (Is("VALUES"))
        {
            r = new DerivedTableRef(ParseValues(), false);
        }
        else if (Cur.Kind == TokenKind.Variable)
        {
            r = new VariableTableRef(Cur);
            _p++;
        }
        else if (Is("IDENTIFIER") && At(1).IsOp("(") && At(2).Kind == TokenKind.Variable && At(3).IsOp(")"))
        {
            r = new VariableTableRef(At(2)); // Snowflake IDENTIFIER($table)
            _p += 4;
        }
        else if (Is("TABLE") && At(1).IsOp("("))
        {
            var tableTok = Cur;
            _p++;
            r = new FunctionTableRef(ParseFunctionCall(new QName([MakeIdent(tableTok)])));
        }
        else if ((Cur.Kind == TokenKind.Template && Cur.Value.Length > 0) || IsNameToken(Cur) || (Cur.IsWord && Keywords.FunctionLike.Contains(Cur.Upper) && At(1).IsOp("(")))
        {
            var name = ParseQName(allowReserved: true)!;
            if (IsOp("(") && !name.IsTemplate)
            {
                r = new FunctionTableRef(ParseFunctionCall(name));
            }
            else
            {
                r = new NamedTableRef(name);
            }

            if (IsOp("@") && At(1).IsName)
            {
                _p += 2; // Oracle database link
            }

            while (IsOp("[") && _d is SqlDialect.Postgres or SqlDialect.Ansi)
            {
                // Redshift PartiQL navigation: FROM t AS a, a.topic[0].extension
                while (!AtEnd && !IsOp("]") && !Cur.IsTerminator)
                {
                    _p++;
                }

                AcceptOp("]");
                while (IsOp(".") && At(1).IsName)
                {
                    _p += 2;
                }
            }
        }
        else
        {
            return null;
        }

        ParseTableModifiers(r);
        if (Accept("AS"))
        {
            r.Alias = ParseIdent(allowReserved: true);
        }
        else if (IsTableAliasHere())
        {
            r.Alias = MakeIdent(Cur);
            _p++;
        }

        if (r.Alias is not null && IsOp("(") && At(1).IsName)
        {
            r.ColumnAliases = ParseIdentList();
        }

        ParseTableModifiers(r);
        while (Cur.IsWord && Cur.Upper is "PIVOT" or "UNPIVOT" && (At(1).IsOp("(") || At(2).IsOp("(")))
        {
            _p++;
            if (Cur.IsWord)
            {
                _p++; // INCLUDE/EXCLUDE NULLS
            }

            var items = new List<ExprItem>();
            ParseParenGroup(items);
            r.Misc.Add(new Expr(items));
            if (Accept("AS"))
            {
                r.Alias = ParseIdent(allowReserved: true);
            }
            else if (IsAliasCandidate(Cur))
            {
                r.Alias = MakeIdent(Cur);
                _p++;
            }
        }

        return r;
    }

    private void ParseTableModifiers(TableRef r)
    {
        while (!AtEnd)
        {
            if (Is("WITH") && At(1).IsOp("("))
            {
                _p++;
                SkipBalanced();
            }
            else if (AcceptSeq("WITH", "ORDINALITY") || AcceptOp("*") || (_v == SqlDialect.ClickHouse && Accept("FINAL")))
            {
            }
            else if (AcceptSeq("USING", "SAMPLE"))
            {
                SkipSampleClause(); // DuckDB USING SAMPLE 10% (bernoulli)
            }
            else if (_v == SqlDialect.Redshift && Is("AT") && IsNameToken(At(1)))
            {
                _p += 2; // Redshift PartiQL: FROM t AS c, c.orders AS o AT idx
            }
            else if (AcceptSeq("WITH", "OFFSET"))
            {
                // BigQuery UNNEST(...) AS x WITH OFFSET [AS] pos
                Accept("AS");
                if (IsNameToken(Cur))
                {
                    _p++;
                }
            }
            else if ((Cur.Upper is "VERSION" or "TIMESTAMP" && IsAt(1, "AS") && IsAt(2, "OF")) || (Is("FOR") && At(1).Upper is "TIMESTAMP" or "VERSION" && IsAt(2, "AS")))
            {
                // Databricks / Trino time travel: VERSION AS OF 3, FOR TIMESTAMP AS OF ...
                Accept("FOR");
                _p += 3;
                r.Misc.Add(ParseExpr());
            }
            else if (_v == SqlDialect.Snowflake && Cur.Upper is "AT" or "BEFORE" or "CHANGES" or "END" && At(1).IsOp("("))
            {
                // Snowflake time travel / change tracking: AT (TIMESTAMP => ...), CHANGES (INFORMATION => DEFAULT): options only.
                _p++;
                SkipBalanced();
            }
            else if (Is("TABLESAMPLE") || Is("SAMPLE"))
            {
                _p++;
                while (Cur.IsWord && !IsAliasCandidate(Cur) && !Keywords.ClauseStops.Contains(Cur.Upper))
                {
                    _p++;
                }

                if (Cur.IsName && At(1).IsOp("("))
                {
                    _p++;
                }

                if (IsOp("("))
                {
                    var items = new List<ExprItem>();
                    ParseParenGroup(items);
                    r.Misc.Add(new Expr(items));
                }

                if (Accept("REPEATABLE"))
                {
                    SkipBalanced();
                }
            }
            else if (Is("PARTITION") && At(1).IsOp("("))
            {
                _p++;
                SkipBalanced();
            }
            else if (Cur.IsWord && Cur.Upper is "USE" or "FORCE" or "IGNORE" && At(1).Upper is "INDEX" or "KEY")
            {
                _p += 2;
                if (AcceptSeq("FOR", "JOIN") || AcceptSeq("FOR", "GROUP", "BY") || AcceptSeq("FOR", "ORDER", "BY"))
                {
                }

                SkipBalanced();
            }
            else if (Is("FOR") && At(1).Upper is "SYSTEM_TIME" or "PORTION")
            {
                _p += 2;
                while (!AtEnd && !Cur.IsTerminator && !(Cur.IsWord && (Keywords.ClauseStops.Contains(Cur.Upper) && !Cur.Is("AS") && !Cur.Is("FROM")) || IsAliasCandidate(Cur) && Prev.Kind != TokenKind.Word))
                {
                    if (Is("AS") && IsAt(1, "OF"))
                    {
                        _p += 2;
                        continue;
                    }

                    if (Is("AS"))
                    {
                        break;
                    }

                    _p++;
                }
            }
            else if (Is("AS") && IsAt(1, "OF"))
            {
                _p += 2;
                ParseExpr();
            }
            else
            {
                break;
            }
        }
    }
}
