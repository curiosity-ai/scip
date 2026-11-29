namespace ScipSharp.Indexer.Cap.Syntax;

public sealed partial class CdsParser
{
    /// <summary>Parses <c>{ element; … }</c> starting at <c>{</c>.</summary>
    private List<ElementDecl> ParseElementBlock()
    {
        var result = new List<ElementDecl>();
        Next(); // {
        if (!Enter())
        {
            SkipToClose("}");
            Accept("}");
            return result;
        }

        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            if (Accept(";") || Accept(","))
            {
                continue;
            }

            var before = _pos;
            var element = ParseElement();
            if (element is not null)
            {
                result.Add(element);
            }

            if (!Cur.IsPunct("}") && !Accept(";") && !Accept(",") && !(Prev.IsPunct("}") && _pos > before))
            {
                Error("expected ';' after element");
                SkipToStatementEnd();
            }

            if (_pos == before)
            {
                Next();
            }
        }

        Leave();
        Expect("}");
        return result;
    }

    private bool AtModifier(string keyword) =>
        Cur.Is(keyword) && (Peek().IsName || Peek().IsPunct("@"));

    private ElementDecl? ParseElement()
    {
        var startIndex = _pos;
        var start = Cur.Start;
        var annotations = new List<Annotation>();
        ParseAnnotations(annotations);
        bool isKey = false, isVirtual = false;
        while (true)
        {
            if (AtModifier("key"))
            {
                isKey = true;
            }
            else if (AtModifier("virtual"))
            {
                isVirtual = true;
            }
            else if (!AtModifier("masked") && !AtModifier("element"))
            {
                break;
            }

            Next();
            ParseAnnotations(annotations);
        }

        if (!Cur.IsName)
        {
            Error("expected an element name");
            return null;
        }

        var nameToken = Next();
        var element = new ElementDecl(Part(nameToken), new TextSpan(start, nameToken.End))
        {
            IsKey = isKey,
            IsVirtual = isVirtual,
            Doc = FirstDoc(startIndex, _pos - 1),
        };
        element.Annotations.AddRange(annotations);
        ParseAnnotations(element.Annotations);
        if (Accept(":"))
        {
            ParseAnnotations(element.Annotations);
            element.Type = ParseTypeExpression(element.Annotations, out var localized);
            element.IsLocalized = localized;
        }
        else if (Cur.IsPunct("{"))
        {
            var span = Cur.Start;
            var elements = ParseElementBlock();
            element.Type = new StructType(elements, new TextSpan(span, Prev.End));
        }

        var signatureEnd = Prev.End;
        ParseTypeTail(element.Annotations, e => element.Enum = e, out var defaultValue, out var value);
        element.Default = defaultValue;
        element.Value = value;
        element.SignatureSpan = new TextSpan(nameToken.Start, Math.Max(nameToken.End, signatureEnd));
        element.Span = new TextSpan(start, Prev.End);
        return element;
    }

    /// <summary>Annotations, <c>enum { … }</c>, <c>not null</c>, <c>default x</c> and <c>= expr [stored]</c> after a type.</summary>
    private void ParseTypeTail(List<Annotation> annotations, Action<List<EnumValue>> setEnum, out Expr? defaultValue, out Expr? value)
    {
        defaultValue = null;
        value = null;
        while (!Cur.IsEof)
        {
            if (Cur.IsPunct("@"))
            {
                ParseAnnotations(annotations);
            }
            else if (Cur.Is("enum") && Peek().IsPunct("{"))
            {
                Next();
                setEnum(ParseEnumBlock());
            }
            else if (Cur.Is("not") && Peek().Is("null"))
            {
                Next();
                Next();
            }
            else if (Cur.Is("null") && !Peek().IsPunct("."))
            {
                Next();
            }
            else if (Cur.Is("default") && !Peek().IsPunct(";") && !Peek().IsPunct(":"))
            {
                Next();
                defaultValue = ParseExpression();
            }
            else if (Cur.IsPunct("="))
            {
                Next();
                value = ParseExpression();
                AcceptKeyword("stored");
            }
            else
            {
                return;
            }
        }
    }

    private List<EnumValue> ParseEnumBlock()
    {
        var result = new List<EnumValue>();
        Next(); // {
        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            if (Accept(";") || Accept(","))
            {
                continue;
            }

            var before = _pos;
            var start = Cur.Start;
            var annotations = new List<Annotation>();
            var doc = Cur.Doc;
            ParseAnnotations(annotations);
            if (Cur.IsName)
            {
                doc ??= Cur.Doc;
                var name = Part(Next());
                ParseAnnotations(annotations);
                Expr? value = null;
                if (Accept("="))
                {
                    value = ParseExpression();
                }

                ParseAnnotations(annotations);
                result.Add(new EnumValue(name, value, annotations, doc, new TextSpan(start, Prev.End)));
            }

            if (!Cur.IsPunct("}") && !Accept(";") && !Accept(","))
            {
                SkipToStatementEnd();
            }

            if (_pos == before)
            {
                Next();
            }
        }

        Expect("}");
        return result;
    }

    /// <summary>Parses a type expression after <c>:</c> (or after <c>returns</c>).</summary>
    private TypeExpr? ParseTypeExpression(List<Annotation> annotations, out bool localized)
    {
        localized = false;
        if (!Enter())
        {
            SkipToStatementEnd();
            return null;
        }

        try
        {
            var start = Cur.Start;
            if (Cur.Is("localized") && Peek().IsName)
            {
                Next();
                localized = true;
            }

            if (Cur.Is("many") && (Peek().IsName || Peek().IsPunct("{")))
            {
                Next();
                var item = ParseTypeExpression(annotations, out _);
                return item is null ? null : new ArrayType(item, new TextSpan(start, Prev.End));
            }

            if (Cur.Is("array") && Peek().Is("of"))
            {
                Next();
                Next();
                var item = ParseTypeExpression(annotations, out _);
                return item is null ? null : new ArrayType(item, new TextSpan(start, Prev.End));
            }

            if (Cur.IsPunct("{"))
            {
                var elements = ParseElementBlock();
                return new StructType(elements, new TextSpan(start, Prev.End));
            }

            if ((Cur.Is("Association") || Cur.Is("Composition")) && (Peek().Is("to") || Peek().Is("of") || Peek().IsPunct("[") || Peek().Is("many") || Peek().Is("one")))
            {
                return ParseAssociation(start);
            }

            if (Cur.Is("type") && Peek().Is("of"))
            {
                Next();
                Next();
                var name = ParseName(allowElementPath: true);
                return name is null ? null : new NamedType(name, true, new TextSpan(start, Prev.End));
            }

            if (Cur.Is("projection") && Peek().Is("on"))
            {
                var q = ParseQuery();
                return q is null ? null : new ProjectionType(q, new TextSpan(start, Prev.End));
            }

            var named = ParseName(allowElementPath: true);
            if (named is null)
            {
                Error("expected a type");
                return null;
            }

            if (Cur.IsPunct("("))
            {
                SkipBalanced();
            }

            return new NamedType(named, false, new TextSpan(start, Prev.End));
        }
        finally
        {
            Leave();
        }
    }

    private AssociationType ParseAssociation(int start)
    {
        var isComposition = Next().Is("Composition");
        var isMany = false;
        if (Cur.IsPunct("["))
        {
            isMany = TokenRangeContains("*");
            SkipBalanced();
        }

        _ = AcceptKeyword("to") || AcceptKeyword("of");
        if (Cur.Is("many") && (Peek().IsName || Peek().IsPunct("{")))
        {
            Next();
            isMany = true;
        }
        else if (Cur.Is("one") && (Peek().IsName || Peek().IsPunct("{")))
        {
            Next();
        }

        Name? target = null;
        List<ElementDecl>? inline = null;
        if (Cur.IsPunct("{"))
        {
            inline = ParseElementBlock();
        }
        else
        {
            target = ParseName();
        }

        Expr? filter = null;
        if (Cur.IsPunct("["))
        {
            filter = ParseFilter();
        }

        List<ForeignKey>? keys = null;
        if (target is not null && Cur.IsPunct("{"))
        {
            keys = ParseForeignKeys();
        }

        Expr? on = null;
        if (AcceptKeyword("on"))
        {
            on = ParseExpression();
        }

        return new AssociationType(isComposition, isMany, target, inline, on, keys, filter, new TextSpan(start, Prev.End));
    }

    private bool TokenRangeContains(string punct)
    {
        for (var i = _pos; i < _tokens.Count && i < _pos + 8; i++)
        {
            if (_tokens[i].IsPunct(punct))
            {
                return true;
            }

            if (_tokens[i].IsPunct("]"))
            {
                return false;
            }
        }

        return false;
    }

    private List<ForeignKey> ParseForeignKeys()
    {
        var keys = new List<ForeignKey>();
        Next(); // {
        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            var before = _pos;
            if (Accept(","))
            {
                continue;
            }

            if (Cur.IsName && ParsePath() is { } path)
            {
                NamePart? alias = null;
                if (AcceptKeyword("as") && Cur.IsName)
                {
                    alias = Part(Next());
                }

                keys.Add(new ForeignKey(path, alias));
            }

            if (_pos == before)
            {
                SkipToClose("}");
                break;
            }
        }

        Expect("}");
        return keys;
    }

    private void ParseParameterList(List<ElementDecl> into, bool parenthesized = true)
    {
        if (parenthesized)
        {
            Next(); // (
        }

        while (!Cur.IsEof && !Cur.IsPunct(")"))
        {
            if (!parenthesized && (Cur.Is("as") || Cur.IsPunct("{") || Cur.IsPunct(";")))
            {
                return;
            }

            if (Accept(","))
            {
                continue;
            }

            var before = _pos;
            var startIndex = _pos;
            var start = Cur.Start;
            var annotations = new List<Annotation>();
            ParseAnnotations(annotations);
            if (!Cur.IsName)
            {
                SkipToClose(")");
                break;
            }

            var nameToken = Next();
            var p = new ElementDecl(Part(nameToken), new TextSpan(start, nameToken.End)) { Doc = FirstDoc(startIndex, _pos - 1) };
            p.Annotations.AddRange(annotations);
            ParseAnnotations(p.Annotations);
            if (Accept(":"))
            {
                ParseAnnotations(p.Annotations);
                p.Type = ParseTypeExpression(p.Annotations, out _);
            }

            var signatureEnd = Prev.End;
            ParseTypeTail(p.Annotations, e => p.Enum = e, out var d, out _);
            p.Default = d;
            p.SignatureSpan = new TextSpan(nameToken.Start, signatureEnd);
            p.Span = new TextSpan(start, Prev.End);
            into.Add(p);
            if (!Cur.IsPunct(")") && !Accept(","))
            {
                if (!parenthesized)
                {
                    return;
                }

                SkipToClose(")");
            }

            if (_pos == before)
            {
                Next();
            }
        }

        Expect(")");
    }

    private void ParseActionBlock(List<ActionDecl> into)
    {
        Next(); // {
        if (!Enter())
        {
            SkipToClose("}");
            Accept("}");
            return;
        }

        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            if (Accept(";"))
            {
                continue;
            }

            var before = _pos;
            var startIndex = _pos;
            var annotations = new List<Annotation>();
            ParseAnnotations(annotations);
            if ((Cur.Is("action") || Cur.Is("function")) && Peek().IsName)
            {
                var keyword = Next();
                var name = Part(Next());
                var action = new ActionDecl(keyword.Is("action") ? DefinitionKind.Action : DefinitionKind.Function, name, new TextSpan(keyword.Start, name.Span.End))
                {
                    Doc = FirstDoc(startIndex, _pos - 1),
                };
                action.Annotations.AddRange(annotations);
                ParseActionRest(action, keyword.Start);
                action.Span = new TextSpan(annotations.Count > 0 ? annotations[0].Span.Start : keyword.Start, Prev.End);
                into.Add(action);
            }
            else
            {
                Error("expected action or function");
                SkipToStatementEnd();
            }

            if (_pos == before)
            {
                Next();
            }
        }

        Leave();
        Expect("}");
    }

    /// <summary>Parameters, <c>returns</c> and annotations after an action name.</summary>
    private void ParseActionRest(ActionDecl action, int keywordStart)
    {
        ParseAnnotations(action.Annotations);
        if (Cur.IsPunct("("))
        {
            ParseParameterList(action.Parameters);
        }

        ParseAnnotations(action.Annotations);
        if (AcceptKeyword("returns"))
        {
            ParseAnnotations(action.Annotations);
            action.Returns = ParseTypeExpression(action.Annotations, out _);
            ParseTypeTail(action.Annotations, _ => { }, out _, out _);
        }

        action.SignatureSpan = new TextSpan(keywordStart, Prev.End);
        ParseAnnotations(action.Annotations);
    }
}
