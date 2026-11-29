using ScipSharp.Indexer.Cap.Lexing;

namespace ScipSharp.Indexer.Cap.Syntax;

public sealed partial class CdsParser
{
    private static readonly HashSet<string> SourceStopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "where", "group", "order", "having", "limit", "offset", "left", "right", "inner", "full", "cross", "join", "on", "mixin",
        "excluding", "actions", "union", "minus", "except", "intersect", "into", "distinct", "with", "columns",
    };

    /// <summary>Parses <c>select …</c>, <c>projection on …</c>, <c>( query )</c> and set operations.</summary>
    private Query? ParseQuery()
    {
        if (!Enter())
        {
            SkipToStatementEnd();
            return null;
        }

        try
        {
            var start = Cur.Start;
            var first = ParseQueryTerm();
            if (first is null)
            {
                return null;
            }

            List<Query>? all = null;
            while (Cur.Is("union") || Cur.Is("intersect") || Cur.Is("except") || Cur.Is("minus"))
            {
                Next();
                _ = AcceptKeyword("all") || AcceptKeyword("distinct");
                var next = ParseQueryTerm();
                if (next is null)
                {
                    break;
                }

                all ??= [first];
                all.Add(next);
            }

            if (all is null)
            {
                return first;
            }

            var set = new SetQuery(all, new TextSpan(start, Prev.End));
            if (first is SelectQuery sq)
            {
                ParseQueryClauses(sq);
            }

            return set;
        }
        finally
        {
            Leave();
        }
    }

    private Query? ParseQueryTerm()
    {
        if (Cur.IsPunct("("))
        {
            Next();
            var inner = ParseQuery();
            SkipToClose(")");
            Expect(")");
            return inner;
        }

        if (Cur.Is("select"))
        {
            return ParseSelect();
        }

        if (Cur.Is("projection") && Peek().Is("on"))
        {
            var start = Next().Start;
            Next();
            var q = new SelectQuery(new TextSpan(start, start), isProjection: true);
            if (ParseSource() is { } src)
            {
                q.Sources.Add(src);
            }

            ParseQueryBody(q);
            return WithSpan(q, start);
        }

        Error("expected a query");
        return null;
    }

    private SelectQuery WithSpan(SelectQuery q, int start)
    {
        q.Span = new TextSpan(start, Prev.End);
        return q;
    }

    private SelectQuery ParseSelect()
    {
        var start = Next().Start; // select
        var q = new SelectQuery(new TextSpan(start, start), isProjection: false);
        _ = AcceptKeyword("distinct") || AcceptKeyword("all");
        if (!Cur.Is("from"))
        {
            // SQL-style: select a, b from X
            q.Columns = [];
            while (!Cur.IsEof && !Cur.Is("from"))
            {
                var before = _pos;
                if (ParseColumn() is { } c)
                {
                    q.Columns.Add(c);
                }

                if (!Accept(",") || _pos == before)
                {
                    break;
                }
            }
        }

        if (AcceptKeyword("from"))
        {
            ParseSources(q);
        }

        ParseQueryBody(q);
        return WithSpan(q, start);
    }

    private void ParseSources(SelectQuery q)
    {
        if (ParseSource() is { } first)
        {
            q.Sources.Add(first);
        }

        while (!Cur.IsEof)
        {
            if (Accept(","))
            {
                if (ParseSource() is { } s)
                {
                    q.Sources.Add(s);
                }

                continue;
            }

            var i = 0;
            while (Peek(i).Is("inner") || Peek(i).Is("left") || Peek(i).Is("right") || Peek(i).Is("full") || Peek(i).Is("cross") || Peek(i).Is("outer")
                   || Peek(i).Is("one") || Peek(i).Is("many") || Peek(i).Is("exact") || Peek(i).Is("to"))
            {
                i++;
            }

            if (!Peek(i).Is("join"))
            {
                return;
            }

            for (var k = 0; k <= i; k++)
            {
                Next();
            }

            var joined = ParseSource();
            if (joined is null)
            {
                return;
            }

            if (AcceptKeyword("on"))
            {
                var on = ParseExpression();
                joined = joined with { On = on };
            }

            q.Sources.Add(joined);
        }
    }

    private QuerySource? ParseSource()
    {
        var start = Cur.Start;
        Name? entity = null;
        Query? sub = null;
        List<Expr>? args = null;
        if (Cur.IsPunct("("))
        {
            Next();
            sub = ParseQuery();
            SkipToClose(")");
            Expect(")");
        }
        else
        {
            entity = ParseName(allowElementPath: true);
            if (entity is null)
            {
                Error("expected a query source");
                return null;
            }

            if (Cur.IsPunct("("))
            {
                ParseArguments(out args, out var named);
                if (named is not null)
                {
                    args!.AddRange(named.Select(n => n.Item2));
                }
            }
        }

        Expr? filter = null;
        if (Cur.IsPunct("["))
        {
            filter = ParseFilter();
        }

        NamePart? alias = null;
        if (AcceptKeyword("as"))
        {
            if (Cur.IsName)
            {
                alias = Part(Next());
            }
        }
        else if (Cur.IsName && !(Cur.Kind == TokenKind.Identifier && SourceStopWords.Contains(Cur.Value)))
        {
            alias = Part(Next());
        }

        return new QuerySource(entity, sub, alias, filter, null, args, new TextSpan(start, Prev.End));
    }

    /// <summary>mixin, columns, excluding and the clauses of a query.</summary>
    private void ParseQueryBody(SelectQuery q)
    {
        if (Cur.Is("mixin") && Peek().IsPunct("{"))
        {
            Next();
            foreach (var e in ParseElementBlock())
            {
                q.Mixins.Add(new MixinDecl(e));
            }

            AcceptKeyword("into");
        }

        _ = AcceptKeyword("distinct");
        if (Cur.IsPunct("{"))
        {
            q.Columns = ParseColumnBlock();
        }

        ParseQueryClauses(q);
    }

    private void ParseQueryClauses(SelectQuery q)
    {
        while (!Cur.IsEof)
        {
            var before = _pos;
            if (Cur.Is("excluding") && Peek().IsPunct("{"))
            {
                Next();
                q.Excluding.AddRange(ParseNameBlock());
            }
            else if (Cur.Is("where") || Cur.Is("having"))
            {
                Next();
                q.Clauses.Add(ParseExpression());
            }
            else if ((Cur.Is("group") || Cur.Is("order")) && Peek().Is("by"))
            {
                Next();
                Next();
                do
                {
                    q.Clauses.Add(ParseExpression());
                    while (Cur.Is("asc") || Cur.Is("desc") || Cur.Is("nulls") || Cur.Is("first") || Cur.Is("last"))
                    {
                        Next();
                    }
                }
                while (Accept(","));
            }
            else if (Cur.Is("limit") || Cur.Is("offset"))
            {
                Next();
                q.Clauses.Add(ParseExpression());
            }
            else
            {
                return;
            }

            if (_pos == before)
            {
                return;
            }
        }
    }

    private List<NamePart> ParseNameBlock()
    {
        var names = new List<NamePart>();
        Next(); // {
        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            if (Cur.IsName)
            {
                names.Add(Part(Next()));
            }
            else if (!Accept(",") && !Accept(";"))
            {
                SkipToClose("}");
                break;
            }
        }

        Expect("}");
        return names;
    }

    /// <summary>Parses <c>{ column, … }</c> starting at <c>{</c>.</summary>
    private List<Column> ParseColumnBlock()
    {
        var columns = new List<Column>();
        Next(); // {
        if (!Enter())
        {
            SkipToClose("}");
            Accept("}");
            return columns;
        }

        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            var before = _pos;
            if (Accept(",") || Accept(";"))
            {
                continue;
            }

            if (ParseColumn() is { } c)
            {
                columns.Add(c);
            }

            if (!Cur.IsPunct("}") && !Accept(",") && !Accept(";"))
            {
                Error("expected ',' between columns");
                SkipToColumnEnd();
            }

            if (_pos == before)
            {
                Next();
            }
        }

        Leave();
        Expect("}");
        return columns;
    }

    private void SkipToColumnEnd()
    {
        while (!Cur.IsEof && !Cur.IsPunct(",") && !Cur.IsPunct(";") && !IsClose(Cur))
        {
            SkipBalanced();
        }
    }

    private Column? ParseColumn()
    {
        var startIndex = _pos;
        var start = Cur.Start;
        var annotations = new List<Annotation>();
        ParseAnnotations(annotations);
        var isKey = false;
        var isVirtual = false;
        while (true)
        {
            if (Cur.Is("key") && (Peek().IsName || Peek().IsPunct("@") || Peek().IsPunct("(")))
            {
                isKey = true;
            }
            else if (Cur.Is("virtual") && (Peek().IsName || Peek().IsPunct("@") || Peek().IsPunct("(")))
            {
                isVirtual = true;
            }
            else
            {
                break;
            }

            Next();
            ParseAnnotations(annotations);
        }

        Column column;
        if (Cur.IsPunct("*"))
        {
            column = new Column(ColumnKind.Star, Span(Next()));
        }
        else
        {
            var expr = ParseExpression();
            var kind = ColumnKind.Expression;
            List<Column>? nested = null;
            if (Cur.IsPunct(".") && Peek().IsPunct("{"))
            {
                Next();
                kind = ColumnKind.Inline;
                nested = ParseColumnBlock();
            }
            else if (Cur.IsPunct(".") && Peek().IsPunct("*"))
            {
                Next();
                Next();
                kind = ColumnKind.Inline;
                nested = [new Column(ColumnKind.Star, Span(Prev))];
            }

            NamePart? alias = null;
            if (AcceptKeyword("as") && Cur.IsName)
            {
                alias = Part(Next());
            }

            if (kind == ColumnKind.Expression && Cur.IsPunct("{"))
            {
                kind = ColumnKind.Expand;
                nested = ParseColumnBlock();
            }

            column = new Column(kind, new TextSpan(start, Prev.End)) { Expression = expr, Alias = alias, Nested = nested };
            if (Cur.Is("excluding") && Peek().IsPunct("{"))
            {
                Next();
                column.Excluding.AddRange(ParseNameBlock());
            }
        }

        column.IsKey = isKey;
        column.IsVirtual = isVirtual;
        column.Annotations.AddRange(annotations);
        column.Doc = FirstDoc(startIndex, startIndex + 2);
        ParseAnnotations(column.Annotations);
        if (Accept(":"))
        {
            ParseAnnotations(column.Annotations);
            if (Cur.Is("redirected") && Peek().Is("to"))
            {
                Next();
                Next();
                column.RedirectedTo = ParseName();
                if (Cur.IsPunct("{"))
                {
                    ParseForeignKeys();
                }

                if (AcceptKeyword("on"))
                {
                    ParseExpression();
                }
            }
            else
            {
                column.Type = ParseTypeExpression(column.Annotations, out _);
            }
        }

        ParseAnnotations(column.Annotations);
        return column;
    }
}
