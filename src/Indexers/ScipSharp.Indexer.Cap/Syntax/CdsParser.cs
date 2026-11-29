using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Cap.Lexing;

namespace ScipSharp.Indexer.Cap.Syntax;

/// <summary>
/// Tolerant recursive-descent parser for CDL with embedded CQL/CXL. It never throws on malformed input: an
/// unexpected token makes it skip to the end of the current statement or element (<c>;</c> / <c>}</c>) and continue.
/// Recursion depth is bounded (<see cref="MaxDepth"/> and the available stack); deeper constructs are skipped as
/// balanced token groups, iteratively.
/// </summary>
public sealed partial class CdsParser
{
    public const int MaxDepth = 300;

    private readonly List<Token> _tokens;
    private readonly CdsFile _file;
    private int _pos;
    private int _depth;

    private CdsParser(CdsFile file)
    {
        _file = file;
        _tokens = CdsLexer.Tokenize(file.Text);
    }

    /// <summary>Parses <paramref name="text"/> (the content of <paramref name="path"/>).</summary>
    public static CdsFile Parse(string text, string path = "<input>")
    {
        var file = new CdsFile(path, text);
        var parser = new CdsParser(file);
        parser.ParseStatements(file.Statements, topLevel: true);
        return file;
    }

    // ---------------------------------------------------------------------------------------------------------
    // Token helpers
    // ---------------------------------------------------------------------------------------------------------

    private Token Cur => _tokens[_pos];

    private Token Peek(int k = 1) => _tokens[Math.Min(_pos + k, _tokens.Count - 1)];

    private Token Prev => _tokens[Math.Max(0, _pos - 1)];

    private Token Next()
    {
        var t = _tokens[_pos];
        if (_pos < _tokens.Count - 1)
        {
            _pos++;
        }

        return t;
    }

    private bool Accept(string punct)
    {
        if (Cur.IsPunct(punct))
        {
            Next();
            return true;
        }

        return false;
    }

    private bool AcceptKeyword(string keyword)
    {
        if (Cur.Is(keyword))
        {
            Next();
            return true;
        }

        return false;
    }

    private void Expect(string punct)
    {
        if (!Accept(punct))
        {
            Error($"expected '{punct}'");
        }
    }

    private void Error(string message)
    {
        if (_file.Diagnostics.Count < 1000)
        {
            _file.Diagnostics.Add($"{message} at offset {Cur.Start} (found '{Cur.Value}')");
        }
    }

    private bool Enter()
    {
        if (_depth >= MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            Error("nesting too deep");
            return false;
        }

        _depth++;
        return true;
    }

    private void Leave() => _depth--;

    private static NamePart Part(Token t) => new(t.Value, new TextSpan(t.Start, t.End));

    private static bool IsOpen(Token t) => t.IsPunct("(") || t.IsPunct("[") || t.IsPunct("{");

    private static bool IsClose(Token t) => t.IsPunct(")") || t.IsPunct("]") || t.IsPunct("}");

    /// <summary>Skips one token, or a whole balanced group when it starts with a bracket (iteratively).</summary>
    private void SkipBalanced()
    {
        if (!IsOpen(Cur))
        {
            Next();
            return;
        }

        var depth = 0;
        do
        {
            if (IsOpen(Cur))
            {
                depth++;
            }
            else if (IsClose(Cur))
            {
                depth--;
            }

            Next();
        }
        while (depth > 0 && !Cur.IsEof);
    }

    /// <summary>Skips to after the next <c>;</c> at this nesting level, or to (not past) a closing bracket of an outer level.</summary>
    private void SkipToStatementEnd()
    {
        var start = _pos;
        while (!Cur.IsEof)
        {
            if (Cur.IsPunct(";"))
            {
                Next();
                return;
            }

            if (IsClose(Cur))
            {
                if (_pos == start)
                {
                    Next();
                }

                return;
            }

            SkipBalanced();
        }
    }

    /// <summary>Skips to (not past) the closing <paramref name="close"/> of the current group, or a statement end.</summary>
    private void SkipToClose(string close)
    {
        while (!Cur.IsEof && !Cur.IsPunct(close))
        {
            if (IsClose(Cur) || Cur.IsPunct(";"))
            {
                return;
            }

            SkipBalanced();
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Names
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>A dotted name; with <paramref name="allowElementPath"/> also <c>X:a.b</c>.</summary>
    private Name? ParseName(bool allowElementPath = false)
    {
        if (!Cur.IsName)
        {
            return null;
        }

        var parts = new List<NamePart> { Part(Next()) };
        while (Cur.IsPunct(".") && Peek().IsName)
        {
            Next();
            parts.Add(Part(Next()));
        }

        List<NamePart>? path = null;
        if (allowElementPath && Cur.IsPunct(":") && Peek().IsName && !Peek().Is("redirected"))
        {
            Next();
            path = [Part(Next())];
            while (Cur.IsPunct(".") && Peek().IsName)
            {
                Next();
                path.Add(Part(Next()));
            }
        }

        return new Name(parts, path);
    }

    /// <summary>The first doc comment attached to the tokens <paramref name="from"/>..<paramref name="to"/> (inclusive).</summary>
    private string? FirstDoc(int from, int to)
    {
        for (var i = from; i <= to && i < _tokens.Count; i++)
        {
            if (_tokens[i].Doc is { } d)
            {
                return d;
            }
        }

        return null;
    }

    // ---------------------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------------------

    private static readonly HashSet<string> DefinitionKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "entity", "aspect", "type", "event", "service", "context", "action", "function", "annotation", "view",
    };

    private bool AtDefinitionKeyword() =>
        Cur.Kind == TokenKind.Identifier
        && ((DefinitionKeywords.Contains(Cur.Value) && Peek().IsName)
            || (Cur.Is("define") && Peek().Kind == TokenKind.Identifier)
            || (Cur.Is("abstract") && Peek().Is("entity")));

    private void ParseStatements(List<Statement> into, bool topLevel)
    {
        while (!Cur.IsEof)
        {
            if (Cur.IsPunct("}"))
            {
                if (!topLevel)
                {
                    return;
                }

                Error("unexpected '}'");
                Next();
                continue;
            }

            if (Accept(";"))
            {
                continue;
            }

            var before = _pos;
            var statement = ParseStatement();
            if (statement is not null)
            {
                into.Add(statement);
            }

            if (_pos == before)
            {
                Next();
            }
        }
    }

    private Statement? ParseStatement()
    {
        var startIndex = _pos;
        var start = Cur.Start;
        var annotations = new List<Annotation>();
        ParseAnnotations(annotations);
        var leadingDoc = FirstDoc(startIndex, _pos);
        Statement? result = null;
        if (Cur.Is("namespace") && Peek().IsName)
        {
            Next();
            var name = ParseName()!;
            result = new NamespaceStatement(name, new TextSpan(start, name.Span.End));
            Accept(";");
        }
        else if (Cur.Is("using") && (Peek().IsName || Peek().IsPunct("{") || Peek().Is("from")))
        {
            result = ParseUsing(start);
        }
        else if (Cur.Is("extend") && (Peek().IsName))
        {
            result = ParseExtend(start);
        }
        else if (Cur.Is("annotate") && Peek().IsName)
        {
            result = ParseAnnotate(start);
        }
        else if (AtDefinitionKeyword())
        {
            result = ParseDefinition(start);
        }
        else
        {
            Error("unexpected token");
            SkipToStatementEnd();
            return null;
        }

        if (result is null)
        {
            return null;
        }

        result.Annotations.InsertRange(0, annotations);
        result.Doc ??= leadingDoc;
        if (result.Span.End < Prev.End)
        {
            result.Span = new TextSpan(start, Prev.End);
        }

        return result;
    }

    private UsingStatement ParseUsing(int start)
    {
        Next();
        var u = new UsingStatement(new TextSpan(start, start));
        if (Accept("{"))
        {
            while (!Cur.IsEof && !Cur.IsPunct("}"))
            {
                var before = _pos;
                ParseUsingItem(u);
                if (!Accept(","))
                {
                    if (_pos == before)
                    {
                        SkipBalanced();
                    }

                    if (!Cur.IsPunct("}"))
                    {
                        SkipToClose("}");
                    }
                }
            }

            Expect("}");
        }
        else if (Cur.IsName && !Cur.Is("from"))
        {
            ParseUsingItem(u);
        }

        if (AcceptKeyword("from"))
        {
            if (Cur.Kind == TokenKind.String)
            {
                u.From = Cur.Value;
                u.FromSpan = new TextSpan(Cur.Start, Cur.End);
                Next();
            }
        }

        u.Span = new TextSpan(start, Prev.End);
        Accept(";");
        return u;
    }

    private void ParseUsingItem(UsingStatement u)
    {
        var name = ParseName();
        if (name is null)
        {
            return;
        }

        var wildcard = false;
        if (Cur.IsPunct(".") && Peek().IsPunct("*"))
        {
            Next();
            Next();
            wildcard = true;
        }

        NamePart? alias = null;
        if (AcceptKeyword("as") && Cur.IsName)
        {
            alias = Part(Next());
        }

        u.Items.Add(new UsingItem(name, alias, wildcard));
    }

    private DefinitionStatement? ParseDefinition(int start)
    {
        AcceptKeyword("define");
        var isAbstract = AcceptKeyword("abstract");
        var keywordToken = Next();
        var keyword = keywordToken.Value.ToLowerInvariant();
        var kind = keyword switch
        {
            "entity" => isAbstract ? DefinitionKind.Aspect : DefinitionKind.Entity,
            "view" => DefinitionKind.Entity,
            "aspect" => DefinitionKind.Aspect,
            "type" => DefinitionKind.Type,
            "event" => DefinitionKind.Event,
            "service" => DefinitionKind.Service,
            "context" => DefinitionKind.Context,
            "action" => DefinitionKind.Action,
            "function" => DefinitionKind.Function,
            _ => DefinitionKind.Annotation,
        };
        var name = ParseName();
        if (name is null)
        {
            Error("expected a name");
            SkipToStatementEnd();
            return null;
        }

        var def = new DefinitionStatement(kind, name, new TextSpan(start, name.Span.End));
        def.Doc = keywordToken.Doc ?? Prev.Doc;
        switch (kind)
        {
            case DefinitionKind.Service or DefinitionKind.Context:
                ParseAnnotations(def.Annotations);
                def.SignatureSpan = new TextSpan(keywordToken.Start, Prev.End);
                if (Accept("{"))
                {
                    def.Body = [];
                    if (Enter())
                    {
                        ParseStatements(def.Body, topLevel: false);
                        Leave();
                    }
                    else
                    {
                        SkipToClose("}");
                    }

                    Expect("}");
                }

                break;
            case DefinitionKind.Action or DefinitionKind.Function:
                var action = new ActionDecl(kind, name.Last, def.Span);
                ParseActionRest(action, keywordToken.Start);
                def.Action = action;
                def.Annotations.AddRange(action.Annotations);
                def.SignatureSpan = action.SignatureSpan;
                break;
            default:
                ParseStructuredDefinition(def, keywordToken.Start);
                break;
        }

        def.Span = new TextSpan(start, Prev.End);
        Accept(";");
        return def;
    }

    /// <summary>entity / aspect / type / event / annotation / view.</summary>
    private void ParseStructuredDefinition(DefinitionStatement def, int keywordStart)
    {
        if (Cur.IsPunct("("))
        {
            ParseParameterList(def.Parameters);
        }
        else if (Cur.Is("with") && Peek().Is("parameters"))
        {
            Next();
            Next();
            ParseParameterList(def.Parameters, parenthesized: false);
        }

        ParseAnnotations(def.Annotations);
        if (Cur.IsPunct(":"))
        {
            Next();
            ParseAnnotations(def.Annotations);
            if (Cur.Is("projection") && Peek().Is("on"))
            {
                def.Query = ParseQuery();
            }
            else
            {
                var type = ParseTypeExpression(def.Annotations, out var localized);
                _ = localized;
                if (type is NamedType nt && (Cur.IsPunct(",") || Cur.IsPunct("{") || def.Kind is DefinitionKind.Entity or DefinitionKind.Aspect))
                {
                    def.Includes.Add(nt.Name);
                    while (Accept(","))
                    {
                        if (ParseName() is { } more)
                        {
                            def.Includes.Add(more);
                        }
                    }
                }
                else
                {
                    def.Type = type;
                    ParseTypeTail(def.Annotations, e => def.Enum = e, out _, out _);
                }
            }
        }

        if (AcceptKeyword("as"))
        {
            if (Cur.IsPunct("(") || Cur.Is("select") || Cur.Is("projection"))
            {
                def.Query = ParseQuery();
            }
            else
            {
                Error("expected a query");
            }
        }

        ParseAnnotations(def.Annotations);
        def.SignatureSpan = new TextSpan(keywordStart, Prev.End);
        if (Cur.IsPunct("{") && def.Query is null)
        {
            def.Elements = ParseElementBlock();
        }
        else if (Cur.IsPunct("{") && def.Query is SelectQuery sq && sq.Columns is null)
        {
            // `as projection on X` already consumed its columns; a remaining block is unexpected.
            SkipBalanced();
        }

        // Annotations after a closing brace belong to the next statement (`… } @readonly entity Y …`).
        if (!Prev.IsPunct("}"))
        {
            ParseAnnotations(def.Annotations);
        }

        if (Cur.Is("actions") && Peek().IsPunct("{"))
        {
            Next();
            ParseActionBlock(def.Actions);
        }
    }

    private ExtendStatement? ParseExtend(int start)
    {
        Next();
        DefinitionKind? kind = null;
        var isProjection = false;
        if (Cur.Kind == TokenKind.Identifier && Peek().IsName)
        {
            switch (Cur.Value.ToLowerInvariant())
            {
                case "entity": kind = DefinitionKind.Entity; Next(); break;
                case "aspect": kind = DefinitionKind.Aspect; Next(); break;
                case "type": kind = DefinitionKind.Type; Next(); break;
                case "service": kind = DefinitionKind.Service; Next(); break;
                case "context": kind = DefinitionKind.Context; Next(); break;
                case "event": kind = DefinitionKind.Event; Next(); break;
                case "projection": isProjection = true; Next(); break;
                case "view": isProjection = true; Next(); break;
                case "element": Next(); break;
            }
        }

        var target = ParseName(allowElementPath: true);
        if (target is null)
        {
            SkipToStatementEnd();
            return null;
        }

        var ext = new ExtendStatement(target, new TextSpan(start, target.Span.End)) { Kind = kind, IsProjection = isProjection };
        AcceptKeyword("with");
        var sawBlock = false;
        while (!Cur.IsEof)
        {
            var before = _pos;
            if (Cur.IsPunct("@"))
            {
                if (sawBlock)
                {
                    break;
                }

                ParseAnnotations(ext.Annotations);
            }
            else if (Cur.IsPunct("{") && isProjection)
            {
                ext.Columns.AddRange(ParseColumnBlock());
                sawBlock = true;
            }
            else if (Cur.IsPunct("{"))
            {
                sawBlock = true;
                if (kind is DefinitionKind.Service or DefinitionKind.Context || LooksLikeDefinitionBlock())
                {
                    Next();
                    if (Enter())
                    {
                        ParseStatements(ext.Definitions, topLevel: false);
                        Leave();
                    }

                    Expect("}");
                }
                else
                {
                    ext.Elements.AddRange(ParseElementBlock());
                }
            }
            else if (Cur.Is("definitions") && Peek().IsPunct("{"))
            {
                Next();
                Next();
                if (Enter())
                {
                    ParseStatements(ext.Definitions, topLevel: false);
                    Leave();
                }

                Expect("}");
            }
            else if (Cur.Is("actions") && Peek().IsPunct("{"))
            {
                Next();
                ParseActionBlock(ext.Actions);
                sawBlock = true;
            }
            else if ((Cur.Is("columns") || Cur.Is("elements")) && Peek().IsPunct("{"))
            {
                var isColumns = Cur.Is("columns");
                Next();
                if (isColumns)
                {
                    ext.Columns.AddRange(ParseColumnBlock());
                }
                else
                {
                    ext.Elements.AddRange(ParseElementBlock());
                }
            }
            else if (Cur.Is("enum") && Peek().IsPunct("{"))
            {
                Next();
                ext.EnumValues.AddRange(ParseEnumBlock());
            }
            else if (Cur.IsName && !sawBlock && !AtStatementStart())
            {
                if (ParseName() is { } include)
                {
                    ext.Includes.Add(include);
                }

                Accept(",");
            }
            else
            {
                break;
            }

            if (_pos == before)
            {
                break;
            }
        }

        if (!Cur.IsPunct(";") && !Cur.IsPunct("}") && !Cur.IsEof && !AtStatementStart())
        {
            Error("unexpected token in extend");
            SkipToStatementEnd();
        }

        ext.Span = new TextSpan(start, Prev.End);
        Accept(";");
        return ext;
    }

    private bool AtStatementStart() =>
        AtDefinitionKeyword()
        || (Cur.Kind == TokenKind.Identifier && (Cur.Is("using") || Cur.Is("extend") || Cur.Is("annotate") || Cur.Is("namespace")) && Peek().IsName)
        || (Cur.Is("using") && Peek().IsPunct("{"))
        || Cur.IsPunct("@");

    /// <summary>After <c>{</c>: does the block contain definitions (<c>entity X …</c>) rather than elements?</summary>
    private bool LooksLikeDefinitionBlock()
    {
        var i = _pos + 1;
        // Skip leading annotations: '@' name ( '.' name )* [ ':' value ] — approximate by skipping to the first keyword-like pair.
        var guard = 0;
        while (i < _tokens.Count - 1 && _tokens[i].IsPunct("@") && guard++ < 50)
        {
            i++;
            if (_tokens[i].IsPunct("("))
            {
                var depth = 0;
                do
                {
                    if (IsOpen(_tokens[i]))
                    {
                        depth++;
                    }
                    else if (IsClose(_tokens[i]))
                    {
                        depth--;
                    }

                    i++;
                }
                while (depth > 0 && i < _tokens.Count - 1);
            }
            else
            {
                while (i < _tokens.Count - 1 && (_tokens[i].IsName || _tokens[i].IsPunct(".")))
                {
                    i++;
                }

                if (_tokens[i].IsPunct(":"))
                {
                    return false;
                }
            }
        }

        var t = _tokens[i];
        var n = _tokens[Math.Min(i + 1, _tokens.Count - 1)];
        return t.Kind == TokenKind.Identifier && (DefinitionKeywords.Contains(t.Value) || t.Is("extend") || t.Is("annotate")) && n.IsName;
    }

    private AnnotateStatement? ParseAnnotate(int start)
    {
        Next();
        if (Cur.Kind == TokenKind.Identifier && Peek().IsName && (DefinitionKeywords.Contains(Cur.Value) || Cur.Is("element")))
        {
            Next();
        }

        var target = ParseName(allowElementPath: true);
        if (target is null)
        {
            SkipToStatementEnd();
            return null;
        }

        var ann = new AnnotateStatement(target, new TextSpan(start, target.Span.End));
        AcceptKeyword("with");
        var sawBlock = false;
        while (!Cur.IsEof)
        {
            var before = _pos;
            if (Cur.IsPunct("@"))
            {
                if (sawBlock)
                {
                    break;
                }

                ParseAnnotations(ann.Annotations);
            }
            else if (Cur.IsPunct("{"))
            {
                sawBlock = true;
                if (LooksLikeDefinitionBlock())
                {
                    Next();
                    if (Enter())
                    {
                        ParseStatements(ann.Definitions, topLevel: false);
                        Leave();
                    }

                    Expect("}");
                }
                else
                {
                    ann.Elements.AddRange(ParseAnnotatedElements());
                }
            }
            else if (Cur.Is("actions") && Peek().IsPunct("{"))
            {
                Next();
                ParseAnnotatedActions(ann.Actions);
                sawBlock = true;
            }
            else if (Cur.IsPunct("("))
            {
                ann.Parameters.AddRange(ParseAnnotatedParameters());
            }
            else
            {
                break;
            }

            if (_pos == before)
            {
                break;
            }
        }

        if (!Cur.IsPunct(";") && !Cur.IsPunct("}") && !Cur.IsEof && !AtStatementStart())
        {
            Error("unexpected token in annotate");
            SkipToStatementEnd();
        }

        ann.Span = new TextSpan(start, Prev.End);
        Accept(";");
        return ann;
    }

    private List<AnnotatedElement> ParseAnnotatedElements()
    {
        var result = new List<AnnotatedElement>();
        Next(); // {
        if (!Enter())
        {
            SkipToClose("}");
            Accept("}");
            return result;
        }

        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            var before = _pos;
            if (Accept(";") || Accept(","))
            {
                continue;
            }

            var annotations = new List<Annotation>();
            ParseAnnotations(annotations);
            if (!Cur.IsName)
            {
                if (_pos == before)
                {
                    Error("expected an element name");
                    SkipToStatementEnd();
                }

                continue;
            }

            var name = Part(Next());
            ParseAnnotations(annotations);
            var nested = new List<AnnotatedElement>();
            if (Cur.IsPunct("{"))
            {
                nested = ParseAnnotatedElements();
            }

            ParseAnnotations(annotations);
            result.Add(new AnnotatedElement(name, annotations, nested));
            if (!Cur.IsPunct("}") && !Accept(";") && !Accept(","))
            {
                Error("expected ';'");
                SkipToStatementEnd();
            }
        }

        Leave();
        Expect("}");
        return result;
    }

    private List<AnnotatedElement> ParseAnnotatedParameters()
    {
        var result = new List<AnnotatedElement>();
        Next(); // (
        while (!Cur.IsEof && !Cur.IsPunct(")"))
        {
            var before = _pos;
            if (Accept(","))
            {
                continue;
            }

            var annotations = new List<Annotation>();
            ParseAnnotations(annotations);
            if (Cur.IsName)
            {
                var name = Part(Next());
                ParseAnnotations(annotations);
                result.Add(new AnnotatedElement(name, annotations, []));
            }

            if (_pos == before)
            {
                SkipToClose(")");
                break;
            }
        }

        Expect(")");
        return result;
    }

    private void ParseAnnotatedActions(List<AnnotatedAction> into)
    {
        Next(); // {
        while (!Cur.IsEof && !Cur.IsPunct("}"))
        {
            var before = _pos;
            if (Accept(";") || Accept(","))
            {
                continue;
            }

            var annotations = new List<Annotation>();
            ParseAnnotations(annotations);
            if (Cur.IsName)
            {
                var name = Part(Next());
                ParseAnnotations(annotations);
                var parameters = Cur.IsPunct("(") ? ParseAnnotatedParameters() : [];
                ParseAnnotations(annotations);
                if (AcceptKeyword("returns"))
                {
                    // Annotations of the returned structure's elements: `A returns { @anno field; }`.
                    ParseAnnotations(annotations);
                    if (Cur.IsPunct("{"))
                    {
                        ParseAnnotatedElements();
                    }
                }

                into.Add(new AnnotatedAction(name, annotations, parameters));
            }

            if (_pos == before)
            {
                Error("unexpected token in actions");
                SkipToStatementEnd();
            }
        }

        Expect("}");
    }
}
