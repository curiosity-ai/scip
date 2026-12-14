using ScipSharp.Indexer.TypeScript.Syntax;

namespace ScipSharp.Indexer.TypeScript.Semantics;

/// <summary>
/// What a reference does, as <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and upstream's <see cref="SymbolRole.ReadAccess"/> /
/// <see cref="SymbolRole.WriteAccess"/> on the references the visitor records (this adds no occurrence):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: the callee name of <c>f()</c>, <c>x.m()</c>, <c>x?.m()</c>, <c>f&lt;T&gt;()</c> and
/// <c>tag`…`</c>, when it names a function or a method.</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: the class of <c>new X()</c> / <c>new ns.X()</c>; with <c>throw</c> directly
/// around it also <see cref="OccurrenceRole.Raise"/>.</item>
/// <item><see cref="SymbolRole.WriteAccess"/> / <see cref="SymbolRole.ReadAccess"/>: a variable, parameter, property or enum
/// member assigned (<c>=</c>: write; <c>+=</c>, <c>++</c>: both) or used as a value.</item>
/// </list>
/// </summary>
public sealed partial class FileIndexer
{
    private static readonly HashSet<string> AssignmentOperators =
        ["=", "+=", "-=", "*=", "/=", "%=", "**=", "<<=", ">>=", ">>>=", "&=", "|=", "^=", "&&=", "||=", "??="];

    /// <summary>The roles of a reference at <paramref name="node"/> to <paramref name="declaration"/>, one of <paramref name="declarations"/>.</summary>
    private static (int SymbolRoles, OccurrenceRole OccurrenceRoles) ReferenceRoles(Node node, Node declaration, List<Node> declarations)
    {
        if (node.Kind is not (SK.Identifier or SK.PrivateIdentifier) || node.Parent is null) { return (0, 0); }
        var expression = node.Parent is { Kind: SK.PropertyAccessExpression } access && ReferenceEquals(access.Name, node) ? access : node;
        var parent = expression.Parent;
        if (parent is null) { return (0, 0); }

        if (parent.Kind is SK.CallExpression or SK.TaggedTemplate && ReferenceEquals(parent.Expression, expression))
        {
            return (0, IsFunction(declaration) ? OccurrenceRole.Call : 0);
        }

        if (parent.Kind == SK.NewExpression && ReferenceEquals(parent.Expression, expression))
        {
            if (!IsConstructed(declaration, declarations)) { return (0, 0); }
            var created = parent;
            while (created.Parent is { Kind: SK.ParenthesizedExpression } p && ReferenceEquals(p.Expression, created)) { created = p; }
            var thrown = created.Parent is { Kind: SK.ThrowStatement } t && ReferenceEquals(t.Expression, created);
            return (0, OccurrenceRole.Instantiation | (thrown ? OccurrenceRole.Raise : 0));
        }

        return (IsData(declaration) ? DataAccess(expression) : 0, 0);
    }

    /// <summary>The role of the value at <paramref name="shorthand"/> (<c>{ a }</c> reads <c>a</c>, unless it is destructured into).</summary>
    private static int ShorthandValueAccess(Node shorthand, Node declaration) =>
        IsData(declaration) && shorthand.Parent?.Kind == SK.ObjectLiteralExpression && !IsDestructuringTarget(shorthand) ? (int)SymbolRole.ReadAccess : 0;

    private static bool IsFunctionValue(Node? initializer) => initializer?.Kind is SK.FunctionExpression or SK.ArrowFunction;

    private static bool IsFunction(Node declaration) => declaration.Kind switch
    {
        SK.FunctionDeclaration or SK.MethodDeclaration or SK.MethodSignature => true,
        SK.VariableDeclaration or SK.PropertyDeclaration or SK.PropertyAssignment => IsFunctionValue(declaration.Initializer),
        _ => false,
    };

    /// <summary>
    /// Whether <c>new</c> of <paramref name="declaration"/> creates an object of it: a class, a variable holding a class expression, or
    /// the interface of a declared class (<c>interface Error</c> + <c>declare var Error: ErrorConstructor</c>, as the lib files write them).
    /// </summary>
    private static bool IsConstructed(Node declaration, List<Node> declarations) => declaration.Kind switch
    {
        SK.ClassDeclaration => true,
        SK.VariableDeclaration => declaration.Initializer?.Kind == SK.ClassExpression,
        SK.InterfaceDeclaration => declarations.Any(d => d.Kind == SK.VariableDeclaration),
        _ => false,
    };

    private static bool IsData(Node declaration) => declaration.Kind switch
    {
        SK.VariableDeclaration or SK.PropertyDeclaration or SK.PropertyAssignment =>
            !IsFunctionValue(declaration.Initializer) && declaration.Initializer?.Kind != SK.ClassExpression,
        SK.Parameter or SK.BindingElement or SK.PropertySignature or SK.ShorthandPropertyAssignment or SK.EnumMember
            or SK.GetAccessor or SK.SetAccessor => true,
        _ => false,
    };

    /// <summary>Write for an assignment target, read and write for a compound assignment or <c>++</c>/<c>--</c>, read in value position.</summary>
    private static int DataAccess(Node expression)
    {
        var target = expression;
        while (target.Parent is { Kind: SK.ParenthesizedExpression or SK.NonNullExpression or SK.AsExpression or SK.SatisfiesExpression or SK.TypeAssertion } w
               && ReferenceEquals(w.Expression, target))
        {
            target = w;
        }

        const int read = (int)SymbolRole.ReadAccess;
        const int write = (int)SymbolRole.WriteAccess;
        var parent = target.Parent!;
        if (parent.Kind == SK.BinaryExpression && ReferenceEquals(parent.Left, target) && AssignmentOperators.Contains(parent.Text))
        {
            return parent.Text == "=" ? write : read | write;
        }

        if (parent.Kind is SK.PrefixUnaryExpression or SK.PostfixUnaryExpression && parent.Text is "++" or "--") { return read | write; }
        return IsValuePosition(expression, expression.Parent!) ? read : 0;
    }

    /// <summary>Whether <paramref name="n"/> is evaluated for its value where it stands in <paramref name="p"/>.</summary>
    private static bool IsValuePosition(Node n, Node p) => p.Kind switch
    {
        SK.BinaryExpression => ReferenceEquals(p.Right, n) || (ReferenceEquals(p.Left, n) && !AssignmentOperators.Contains(p.Text)),
        SK.PrefixUnaryExpression or SK.PostfixUnaryExpression or SK.TypeOfExpression or SK.VoidExpression or SK.AwaitExpression
            or SK.YieldExpression or SK.ParenthesizedExpression or SK.AsExpression or SK.SatisfiesExpression or SK.NonNullExpression
            or SK.TypeAssertion or SK.ReturnStatement or SK.ThrowStatement or SK.ExpressionStatement or SK.SwitchStatement or SK.CaseClause
            or SK.ForOfStatement or SK.ForInStatement or SK.PropertyAccessExpression or SK.ComputedPropertyName or SK.JsxExpression
            => ReferenceEquals(p.Expression, n),
        SK.SpreadElement or SK.SpreadAssignment => ReferenceEquals(p.Expression, n) && !IsDestructuringTarget(p),
        SK.ElementAccessExpression => ReferenceEquals(p.Expression, n) || ReferenceEquals(p.Right, n),
        SK.ConditionalExpression => ReferenceEquals(p.Condition, n) || ReferenceEquals(p.Then, n) || ReferenceEquals(p.Else, n),
        SK.CallExpression or SK.NewExpression => p.Arguments.Contains(n),
        SK.TemplateExpression => p.Elements.Contains(n),
        SK.ArrayLiteralExpression => p.Elements.Contains(n) && !IsDestructuringTarget(p),
        SK.PropertyAssignment => ReferenceEquals(p.Initializer, n) && p.Parent?.Kind == SK.ObjectLiteralExpression && !IsDestructuringTarget(p),
        SK.VariableDeclaration or SK.Parameter or SK.PropertyDeclaration or SK.BindingElement or SK.EnumMember => ReferenceEquals(p.Initializer, n),
        SK.IfStatement or SK.WhileStatement or SK.DoStatement => ReferenceEquals(p.Condition, n),
        SK.ForStatement => ReferenceEquals(p.Condition, n) || ReferenceEquals(p.Right, n) || ReferenceEquals(p.Initializer, n),
        SK.ArrowFunction => ReferenceEquals(p.Body, n),
        _ => false,
    };

    /// <summary>Whether the array or object literal around <paramref name="n"/> is the target of a destructuring assignment.</summary>
    private static bool IsDestructuringTarget(Node n)
    {
        var current = n;
        while (current.Parent is { Kind: SK.ArrayLiteralExpression or SK.ObjectLiteralExpression or SK.PropertyAssignment or SK.ShorthandPropertyAssignment
                   or SK.SpreadElement or SK.SpreadAssignment or SK.ParenthesizedExpression } outer)
        {
            current = outer;
        }

        return current.Parent switch
        {
            { Kind: SK.BinaryExpression, Text: "=" } b => ReferenceEquals(b.Left, current),
            { Kind: SK.ForOfStatement or SK.ForInStatement } f => ReferenceEquals(f.Initializer, current),
            _ => false,
        };
    }
}
