using global::FSharp.Compiler.Syntax;
using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;
using FsRange = global::FSharp.Compiler.Text.Range;

namespace ScipSharp.Indexer.FSharp;

/// <summary>
/// The places in a file's parse tree where a name is applied, constructed, raised or caught, by the end of the name (FCS's line and
/// column: a symbol use of <c>A.B.c</c> ends where its last name does). What the name resolves to is checked against FCS's symbol
/// use at the same place (<see cref="DocumentIndexer"/>): the tree says what the syntax does, the symbol use what it names.
/// </summary>
internal sealed class SyntaxRoles
{
    /// <summary>The name of the function or method an application applies (<c>f x</c>, <c>x.M(a)</c>, <c>T.M()</c>, <c>X(a)</c>).</summary>
    public HashSet<(int Line, int Column)> Applied { get; } = [];

    /// <summary>The type name of <c>new X(…)</c>.</summary>
    public HashSet<(int Line, int Column)> Created { get; } = [];

    /// <summary>The name of the object given to a <c>raise</c> (<c>raise (X(…))</c>, <c>raise &lt;| X()</c>, <c>X() |&gt; raise</c>), by the end of <c>raise</c>.</summary>
    public List<((int Line, int Column) Raise, (int Line, int Column) Raised)> Raised { get; } = [];

    /// <summary>The type of <c>:? X</c> and the exception of <c>| MyError e</c> in the <c>with</c> clauses of a <c>try</c>.</summary>
    public HashSet<(int Line, int Column)> Caught { get; } = [];

    /// <summary>Names that are not a value use: <c>&amp;x</c>, <c>&amp;&amp;x</c>, the name of a named argument <c>M(name = v)</c>.</summary>
    public HashSet<(int Line, int Column)> NoAccess { get; } = [];

    public static SyntaxRoles Of(ParsedInput input)
    {
        var roles = new SyntaxRoles();
        var folder = FuncConvert.FromFunc<int, FSharpList<SyntaxNode>, SyntaxNode, int>((state, _, node) =>
        {
            if (node is SyntaxNode.SynExpr { Item: var expression }) roles.Visit(expression);

            return state;
        });
        ParsedInputModule.fold(folder, 0, input);
        return roles;
    }

    private static (int Line, int Column) End(FsRange range) => (range.EndLine, range.EndColumn);

    private void Visit(SynExpr expression)
    {
        switch (expression)
        {
            case SynExpr.App { isInfix: false, funcExpr: SynExpr.App { isInfix: true } inner } outer:
            {
                // a |> f is App(App(|>, a) marked infix, f): an operator, not counted as a call
                var op = Operator(inner.funcExpr);
                if (op == "op_PipeRight" && IsRaise(outer.argExpr) is { } raise && ThrownName(inner.argExpr) is { } raised) Raised.Add((raise, raised));
                if (op == "op_PipeLeft" && IsRaise(inner.argExpr) is { } raise2 && ThrownName(outer.argExpr) is { } raised2) Raised.Add((raise2, raised2));
                break;
            }
            case SynExpr.App { isInfix: false } app:
            {
                if (NameOf(app.funcExpr) is { } applied) Applied.Add(applied);
                NamedArguments(app.argExpr);
                if (IsRaise(app.funcExpr) is { } raise && ThrownName(app.argExpr) is { } raised) Raised.Add((raise, raised));
                break;
            }
            case SynExpr.New created:
                if (TypeName(created.targetType) is { } type) Created.Add(type);
                NamedArguments(created.expr);
                break;
            case SynExpr.TryWith tryWith:
                foreach (var clause in tryWith.withCases) CaughtIn(clause.pat);
                break;
            case SynExpr.AddressOf address:
                if (NameOf(address.expr) is { } addressed) NoAccess.Add(addressed);
                break;
        }
    }

    private static string? Operator(SynExpr expression) => Unparen(expression) is SynExpr.LongIdent { longDotId.LongIdent: [var op] } ? op.idText
        : Unparen(expression) is SynExpr.Ident ident ? ident.ident.idText
        : null;

    /// <summary>The end of the name <paramref name="expression"/> ends in: <c>f</c>, <c>A.b</c>, <c>x.M</c>, <c>f&lt;int&gt;</c>.</summary>
    private static (int Line, int Column)? NameOf(SynExpr expression) => Unparen(expression) switch
    {
        SynExpr.Ident ident => End(ident.ident.idRange),
        SynExpr.LongIdent { longDotId.LongIdent: [.., var last] } => End(last.idRange),
        SynExpr.DotGet { longDotId.LongIdent: [.., var last] } => End(last.idRange),
        SynExpr.TypeApp typeApp => NameOf(typeApp.expr),
        _ => null,
    };

    private static (int Line, int Column)? TypeName(SynType type) => type switch
    {
        SynType.LongIdent { longDotId.LongIdent: [.., var last] } => End(last.idRange),
        SynType.App app => TypeName(app.typeName),
        _ => null,
    };

    private static SynExpr Unparen(SynExpr expression)
    {
        while (expression is SynExpr.Paren paren) expression = paren.expr;
        return expression;
    }

    /// <summary>The end of <c>raise</c> when <paramref name="expression"/> is that name (checked to be FSharp.Core's by the caller).</summary>
    private static (int Line, int Column)? IsRaise(SynExpr expression) =>
        Unparen(expression) is SynExpr.Ident { ident.idText: "raise" } ident ? End(ident.ident.idRange) : null;

    /// <summary>The name of the object raised: <c>X(…)</c>, <c>X</c> (an F# exception without fields), <c>new X(…)</c>.</summary>
    private static (int Line, int Column)? ThrownName(SynExpr expression) => Unparen(expression) switch
    {
        SynExpr.App { isInfix: false } app => NameOf(app.funcExpr),
        SynExpr.New created => TypeName(created.targetType),
        var name => NameOf(name),
    };

    private void CaughtIn(SynPat pattern)
    {
        switch (pattern)
        {
            case SynPat.Paren paren:
                CaughtIn(paren.pat);
                break;
            case SynPat.As alias:
                CaughtIn(alias.lhsPat);
                break;
            case SynPat.Or either:
                CaughtIn(either.lhsPat);
                CaughtIn(either.rhsPat);
                break;
            case SynPat.IsInst isInst:
                if (TypeName(isInst.pat) is { } type) Caught.Add(type);
                break;
            case SynPat.LongIdent { longDotId.LongIdent: [.., var last] }:
                // checked to be an exception by the caller: a union case or an active pattern is not caught
                Caught.Add(End(last.idRange));
                break;
        }
    }

    /// <summary>Records the names of the named arguments of a method application: <c>M(a, name = v)</c>, <c>X(Prop = v)</c>.</summary>
    private void NamedArguments(SynExpr arguments)
    {
        if (arguments is not SynExpr.Paren paren) return;
        var inner = paren.expr;
        IEnumerable<SynExpr> items = inner is SynExpr.Tuple tuple ? tuple.exprs : [inner];
        foreach (var item in items)
        {
            if (item is SynExpr.App { isInfix: false, funcExpr: SynExpr.App { isInfix: true } equals } && Operator(equals.funcExpr) == "op_Equality"
                && equals.argExpr is SynExpr.Ident name)
            {
                NoAccess.Add(End(name.ident.idRange));
            }
        }
    }
}
