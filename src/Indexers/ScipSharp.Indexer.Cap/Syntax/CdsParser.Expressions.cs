using ScipSharp.Indexer.Cap.Lexing;

namespace ScipSharp.Indexer.Cap.Syntax;

public sealed partial class CdsParser
{
    /// <summary>Keywords skipped where an operand is expected (<c>not</c>, <c>exists</c>, <c>case</c>, …).</summary>
    private static readonly HashSet<string> OperandPrefixKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "not", "exists", "case", "when", "then", "else", "new", "distinct", "all", "any", "some",
    };

    private static readonly HashSet<string> LiteralKeywords = new(StringComparer.OrdinalIgnoreCase) { "null", "true", "false" };

    /// <summary>Keywords that may follow an operand and continue the expression.</summary>
    private static readonly HashSet<string> InfixKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "and", "or", "is", "not", "like", "between", "in", "escape", "when", "then", "else", "over",
    };

    /// <summary>Window/ordering keywords accepted inside parentheses (<c>over (partition by x order by y desc)</c>).</summary>
    private static readonly HashSet<string> GroupedKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "partition", "by", "order", "asc", "desc", "nulls", "first", "last", "rows", "range", "unbounded", "preceding", "following", "current", "row", "as",
    };

    private static readonly HashSet<string> OperatorPunctuation = ["=", "!=", "<>", "==", "<", ">", "<=", ">=", "+", "-", "*", "/", "||", "%", "&", "|", "^", "?"];

    /// <summary>Parses a CXL expression up to the first token that cannot continue it.</summary>
    private Expr ParseExpression(bool grouped = false)
    {
        var start = Cur.Start;
        if (!Enter())
        {
            SkipToStatementEnd();
            return new LiteralExpr("", new TextSpan(start, Prev.End));
        }

        var items = new List<Expr>();
        var expectOperand = true;
        var ternary = 0;
        while (!Cur.IsEof)
        {
            var t = Cur;
            if (expectOperand)
            {
                if (t.Kind == TokenKind.Identifier && LiteralKeywords.Contains(t.Value) && !Peek().IsPunct("."))
                {
                    items.Add(new LiteralExpr(t.Value, Span(Next())));
                    expectOperand = false;
                }
                else if (t.Kind == TokenKind.Identifier && OperandPrefixKeywords.Contains(t.Value) && !IsPathContinuation(Peek()))
                {
                    Next();
                }
                else if (t.Kind == TokenKind.Identifier && t.Is("cast") && Peek().IsPunct("("))
                {
                    items.Add(ParseCast());
                    expectOperand = false;
                }
                else if (t.Kind == TokenKind.Identifier && (t.Is("select") || t.Is("projection")) && grouped)
                {
                    var q = ParseQuery();
                    if (q is not null)
                    {
                        items.Add(new QueryExpr(q, q.Span));
                    }

                    expectOperand = false;
                }
                else if (t.IsName)
                {
                    items.Add(ParsePath());
                    expectOperand = false;
                }
                else if (t.Kind is TokenKind.String or TokenKind.Number)
                {
                    items.Add(new LiteralExpr(t.Value, Span(Next())));
                    expectOperand = false;
                }
                else if (t.IsPunct("#"))
                {
                    Next();
                    var end = Cur.IsName ? Next().End : t.End;
                    items.Add(new LiteralExpr("#", new TextSpan(t.Start, end)));
                    expectOperand = false;
                }
                else if (t.IsPunct(":") && Peek().IsName)
                {
                    Next();
                    var path = ParsePath();
                    items.Add(new ParamRefExpr(path, new TextSpan(t.Start, path.Span.End)));
                    expectOperand = false;
                }
                else if (t.IsPunct("?") || t.IsPunct("*"))
                {
                    items.Add(new LiteralExpr(t.Value, Span(Next())));
                    expectOperand = false;
                }
                else if (t.IsPunct("("))
                {
                    items.Add(ParseGroup());
                    expectOperand = false;
                }
                else if (t.IsPunct("-") || t.IsPunct("+") || t.IsPunct("!") || t.IsPunct("~"))
                {
                    Next();
                }
                else
                {
                    break;
                }
            }
            else
            {
                if (t.Kind == TokenKind.Punctuation && OperatorPunctuation.Contains(t.Value))
                {
                    if (t.Value == "?")
                    {
                        ternary++;
                    }

                    Next();
                    expectOperand = true;
                }
                else if (t.IsPunct(":") && ternary > 0)
                {
                    ternary--;
                    Next();
                    expectOperand = true;
                }
                else if (t.Kind == TokenKind.Identifier && InfixKeywords.Contains(t.Value))
                {
                    Next();
                    expectOperand = true;
                }
                else if (t.Is("end"))
                {
                    Next();
                }
                else if (grouped && t.Kind == TokenKind.Identifier && GroupedKeywords.Contains(t.Value))
                {
                    Next();
                    expectOperand = true;
                }
                else
                {
                    break;
                }
            }
        }

        Leave();
        var span = new TextSpan(start, Math.Max(start, Prev.End));
        return items.Count == 1 ? items[0] : new SequenceExpr(items, span);
    }

    private static TextSpan Span(Token t) => new(t.Start, t.End);

    private static bool IsPathContinuation(Token t) => t.IsPunct(".") || t.IsPunct("[");

    /// <summary><c>( … )</c>: a parenthesised expression list or a sub-query.</summary>
    private Expr ParseGroup()
    {
        var start = Next().Start; // (
        var items = new List<Expr>();
        if (!Enter())
        {
            SkipToClose(")");
            Accept(")");
            return new LiteralExpr("", new TextSpan(start, Prev.End));
        }

        while (!Cur.IsEof && !Cur.IsPunct(")"))
        {
            var before = _pos;
            if (Cur.Is("select") || (Cur.Is("projection") && Peek().Is("on")) || (Cur.IsPunct("(") && (Peek().Is("select"))))
            {
                if (ParseQuery() is { } q)
                {
                    items.Add(new QueryExpr(q, q.Span));
                }
            }
            else
            {
                items.Add(ParseExpression(grouped: true));
            }

            if (!Accept(","))
            {
                if (!Cur.IsPunct(")"))
                {
                    SkipToClose(")");
                }

                break;
            }

            if (_pos == before)
            {
                break;
            }
        }

        Leave();
        Expect(")");
        return new ListExpr(items, new TextSpan(start, Prev.End));
    }

    private CastExpr ParseCast()
    {
        var start = Next().Start; // cast
        Next(); // (
        var operand = ParseExpression(grouped: false);
        TypeExpr? type = null;
        if (AcceptKeyword("as"))
        {
            type = ParseTypeExpression([], out _);
        }

        SkipToClose(")");
        Expect(")");
        return new CastExpr(operand, type, new TextSpan(start, Prev.End));
    }

    /// <summary>A path <c>a.b[filter](args).c</c>; stops before <c>.{</c> and <c>.*</c>.</summary>
    private PathExpr ParsePath()
    {
        var start = Cur.Start;
        var steps = new List<PathStep>();
        while (Cur.IsName)
        {
            var name = Part(Next());
            List<Expr>? args = null;
            List<(NamePart, Expr)>? named = null;
            if (Cur.IsPunct("(") && steps.Count == 0)
            {
                ParseArguments(out args, out named);
            }

            Expr? filter = null;
            if (Cur.IsPunct("["))
            {
                filter = ParseFilter();
            }

            steps.Add(new PathStep(name, filter, args, named));
            if (Cur.IsPunct(".") && Peek().IsName)
            {
                Next();
                continue;
            }

            break;
        }

        return new PathExpr(steps, new TextSpan(start, Prev.End));
    }

    private void ParseArguments(out List<Expr>? args, out List<(NamePart, Expr)>? named)
    {
        args = [];
        named = null;
        Next(); // (
        if (!Enter())
        {
            SkipToClose(")");
            Accept(")");
            return;
        }

        while (!Cur.IsEof && !Cur.IsPunct(")"))
        {
            var before = _pos;
            if (Cur.IsName && (Peek().IsPunct(":") || Peek().IsPunct("=>")) && !Peek(2).IsPunct(":"))
            {
                var key = Part(Next());
                Next();
                named ??= [];
                named.Add((key, ParseExpression(grouped: true)));
            }
            else if (Cur.Is("select"))
            {
                if (ParseQuery() is { } q)
                {
                    args.Add(new QueryExpr(q, q.Span));
                }
            }
            else
            {
                args.Add(ParseExpression(grouped: true));
            }

            if (!Accept(","))
            {
                if (!Cur.IsPunct(")"))
                {
                    SkipToClose(")");
                }

                break;
            }

            if (_pos == before)
            {
                break;
            }
        }

        Leave();
        Expect(")");
    }

    /// <summary><c>[ [n:] [where] expr ]</c>.</summary>
    private Expr? ParseFilter()
    {
        Next(); // [
        if (Cur.Kind == TokenKind.Number && Peek().IsPunct(":"))
        {
            Next();
            Next();
        }

        AcceptKeyword("where");
        Expr? filter = null;
        if (!Cur.IsPunct("]"))
        {
            filter = ParseExpression(grouped: true);
        }

        SkipToClose("]");
        Expect("]");
        return filter;
    }

    // ---------------------------------------------------------------------------------------------------------
    // Annotations
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Parses any number of <c>@…</c> annotations.</summary>
    private void ParseAnnotations(List<Annotation> into)
    {
        while (Cur.IsPunct("@"))
        {
            var start = Next().Start;
            if (Cur.IsPunct("("))
            {
                Next();
                while (!Cur.IsEof && !Cur.IsPunct(")"))
                {
                    var before = _pos;
                    if (Accept(","))
                    {
                        continue;
                    }

                    Accept("@");
                    if (ParseAnnotationAssignment(Cur.Start) is { } a)
                    {
                        into.Add(a);
                    }

                    if (_pos == before)
                    {
                        SkipToClose(")");
                        break;
                    }
                }

                Expect(")");
            }
            else if (ParseAnnotationAssignment(start) is { } a)
            {
                into.Add(a);
            }
            else
            {
                return;
            }
        }
    }

    private List<NamePart>? ParseAnnotationName()
    {
        if (!Cur.IsName)
        {
            return null;
        }

        var parts = new List<NamePart> { Part(Next()) };
        while (true)
        {
            if (Cur.IsPunct(".") && Peek().IsName)
            {
                Next();
                parts.Add(Part(Next()));
            }
            else if (Cur.IsPunct(".") && Peek().IsPunct("@") && Peek(2).IsName)
            {
                // `@Common.Text.@UI.TextArrangement`: an annotation of the annotation; the part keeps its `@`.
                Next();
                var at = Next();
                var n = Next();
                parts.Add(new NamePart("@" + n.Value, new TextSpan(at.Start, n.End)));
            }
            else if (Cur.IsPunct("#") && Peek().IsName)
            {
                Next();
                var q = Next();
                parts.Add(new NamePart("#" + q.Value, new TextSpan(q.Start - 1, q.End)));
            }
            else
            {
                return parts;
            }
        }
    }

    private Annotation? ParseAnnotationAssignment(int start)
    {
        var name = ParseAnnotationName();
        if (name is null)
        {
            return null;
        }

        AnnotationValue? value = null;
        if (Accept(":"))
        {
            value = ParseAnnotationValue();
        }

        return new Annotation(name, value, new TextSpan(start, Prev.End));
    }

    private AnnotationValue ParseAnnotationValue()
    {
        var t = Cur;
        if (!Enter())
        {
            SkipBalanced();
            return new LiteralValue("", false, Span(t));
        }

        try
        {
            if (t.IsPunct("["))
            {
                Next();
                var items = new List<AnnotationValue>();
                while (!Cur.IsEof && !Cur.IsPunct("]"))
                {
                    var before = _pos;
                    if (Accept(","))
                    {
                        continue;
                    }

                    if (Accept("..."))
                    {
                        if (AcceptKeyword("up") && AcceptKeyword("to"))
                        {
                            items.Add(ParseAnnotationValue());
                        }

                        continue;
                    }

                    items.Add(ParseAnnotationValue());
                    if (_pos == before)
                    {
                        SkipToClose("]");
                        break;
                    }
                }

                Expect("]");
                return new ArrayValue(items, new TextSpan(t.Start, Prev.End));
            }

            if (t.IsPunct("{"))
            {
                Next();
                var entries = new List<(List<NamePart>, AnnotationValue?)>();
                while (!Cur.IsEof && !Cur.IsPunct("}"))
                {
                    var before = _pos;
                    if (Accept(","))
                    {
                        continue;
                    }

                    var at = Cur.IsPunct("@") ? Next() : null;
                    var key = ParseAnnotationName();
                    if (key is not null)
                    {
                        if (at is not null)
                        {
                            // `{ …, @UI.Importance: #High }`: an annotation of the record; the first part keeps its `@`.
                            key[0] = new NamePart("@" + key[0].Text, new TextSpan(at.Start, key[0].Span.End));
                        }

                        AnnotationValue? v = null;
                        if (Accept(":"))
                        {
                            v = ParseAnnotationValue();
                        }

                        entries.Add((key, v));
                    }

                    if (_pos == before)
                    {
                        SkipToClose("}");
                        break;
                    }
                }

                Expect("}");
                return new RecordValue(entries, new TextSpan(t.Start, Prev.End));
            }

            if (t.IsPunct("("))
            {
                var group = ParseGroup();
                var inner = group is ListExpr { Items.Count: 1 } l ? l.Items[0] : group;
                return new ExpressionValue(inner, group.Span);
            }

            if (t.IsPunct("#"))
            {
                Next();
                var end = Cur.IsName ? Next().End : t.End;
                return new EnumSymbolValue(Prev.Value, new TextSpan(t.Start, end));
            }

            if (t.Kind is TokenKind.String or TokenKind.Number)
            {
                Next();
                return new LiteralValue(t.Value, t.Kind == TokenKind.String, Span(t));
            }

            if ((t.IsPunct("-") || t.IsPunct("+")) && Peek().Kind == TokenKind.Number)
            {
                Next();
                var n = Next();
                return new LiteralValue(t.Value + n.Value, false, new TextSpan(t.Start, n.End));
            }

            if (t.Kind == TokenKind.Identifier && LiteralKeywords.Contains(t.Value) && !Peek().IsPunct("."))
            {
                Next();
                return new LiteralValue(t.Value, false, Span(t));
            }

            if (t.IsName)
            {
                var path = ParsePath();
                return new ExpressionValue(path, path.Span);
            }

            Error("unexpected annotation value");
            SkipBalanced();
            return new LiteralValue("", false, Span(t));
        }
        finally
        {
            Leave();
        }
    }
}
