using ScipSharp.Indexer.Python.Semantics;
using ScipSharp.Indexer.Python.Syntax;

namespace ScipSharp.Indexer.Python.Emit;

/// <summary>
/// What a reference does, as roles on the occurrence of a resolved name (this adds no occurrence): upstream access roles in
/// <see cref="Occurrence.SymbolRoles"/>, the others in <see cref="Occurrence.OccurrenceRoles"/>.
/// <list type="bullet">
/// <item><see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/> on a variable, attribute or parameter: written as
/// the target of <c>=</c>, an annotated assignment, <c>for</c>, <c>with … as</c> and <c>:=</c>, read and written as the target of
/// <c>+=</c> and the other augmented assignments, read anywhere else it is evaluated.</item>
/// <item><see cref="OccurrenceRole.Call"/> on a function or method called (also a builtin function).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/> on a class called, resolved to a class of the sources or a builtin class.</item>
/// <item><see cref="OccurrenceRole.Raise"/> / <see cref="OccurrenceRole.Catch"/> on such a class after <c>raise</c> / <c>except</c>.</item>
/// </list>
/// </summary>
public sealed partial class TreeVisitor
{
    /// <summary>What a resolved name refers to, as far as the declaration says for certain.</summary>
    private enum Referent { Other, Data, Function, Class, BuiltinFunction }

    /// <summary>The name <see cref="VisitName"/> is resolving, with the roles <see cref="Push"/> gives its occurrence.</summary>
    private (NameNode? Node, int Access, OccurrenceRole Roles) _reference;

    private Referent ReferentOf(Declaration decl)
    {
        switch (decl.Kind)
        {
            case DeclKind.Variable or DeclKind.Parameter:
                return Referent.Data;
            case DeclKind.Function:
                return Referent.Function;
            case DeclKind.Class:
                return Referent.Class;
            case DeclKind.Builtin:
                // super() and type(x) hand back an existing object rather than create one
                return decl.Name is "super" or "type" ? Referent.Other : Hardcoded.IsBuiltinClass(decl.Name) ? Referent.Class : Referent.BuiltinFunction;
            case DeclKind.Alias:
                // an import of a declaration of the sources; a module or an external name says nothing certain
                return _eval.ResolveAlias(decl) switch
                {
                    (ClassEntity, _) => Referent.Class,
                    (FunctionEntity, _) => Referent.Function,
                    (_, { Kind: DeclKind.Variable }) => Referent.Data,
                    _ => Referent.Other,
                };
            default:
                return Referent.Other;
        }
    }

    /// <summary>The expression a name stands for: the attribute access when it is the attribute of one (<c>a.b</c> for <c>b</c>).</summary>
    private static Node ExpressionOf(NameNode node) => node.Parent is MemberAccessNode ma && ma.Member == node ? ma : node;

    /// <summary>Whether the name only names something without evaluating it: a keyword argument, <c>global</c>, <c>del</c>, a type annotation, a base class, a <c>case</c> pattern.</summary>
    private static bool IsNotEvaluated(NameNode node)
    {
        if (node.Parent is ArgumentNode { Parent: CallNode } arg && arg.Name == node || node.Parent is GlobalNode)
        {
            return true;
        }

        Node? previous = null;
        for (Node? cur = node; cur is not null; previous = cur, cur = cur.Parent)
        {
            switch (cur)
            {
                case DelNode:
                case TypeAnnotationNode ta when ta.Annotation == previous:
                case ParameterNode p when p.Annotation == previous:
                case FunctionNode f when f.ReturnAnnotation == previous:
                case ClassNode c when previous is ArgumentNode a && c.Arguments.Contains(a):
                case CaseNode cs when cs.Pattern == previous || cs.AsName == previous:
                    return true;
                case SuiteNode:
                    return false;
            }
        }

        return false;
    }

    /// <summary>Whether the expression is read, written (assigned), both (augmented-assigned) or neither (only annotated).</summary>
    private static (bool Read, bool Write) AssignmentOf(Node expression)
    {
        if (expression.Parent is AugAssignmentNode aug && aug.Target == expression)
        {
            return (true, true);
        }

        if (expression.Parent is TypeAnnotationNode { Parent: not AssignmentNode } bare && bare.ValueExpression == expression)
        {
            return (false, false); // x: int declares, it neither reads nor writes
        }

        var cur = expression;
        while (cur.Parent is SequenceNode { Kind: NodeKind.Tuple or NodeKind.List } or WrapperNode { Kind: NodeKind.Unpack })
        {
            cur = cur.Parent;
        }

        var written = cur.Parent switch
        {
            AssignmentNode a => a.Targets.Contains(cur),
            TypeAnnotationNode ta => ta.ValueExpression == cur && ta.Parent is AssignmentNode a && a.Targets.Contains(ta),
            ForNode f => f.Target == cur,
            ComprehensionForNode cf => cf.Target == cur,
            WithItemNode w => w.Target == cur,
            AssignmentExpressionNode ae => ae.Name == cur,
            _ => false,
        };
        return written ? (false, true) : (true, false);
    }

    /// <summary>The upstream access roles of a reference to <paramref name="decl"/> at <paramref name="node"/>: only on data.</summary>
    private int ReferenceAccess(NameNode node, Declaration decl)
    {
        if (ReferentOf(decl) != Referent.Data || IsNotEvaluated(node) || node.Parent is ExceptNode e && e.Name == node)
        {
            return 0;
        }

        var (read, write) = AssignmentOf(ExpressionOf(node));
        return (read ? (int)SymbolRole.ReadAccess : 0) | (write ? (int)SymbolRole.WriteAccess : 0);
    }

    /// <summary>The <see cref="OccurrenceRole"/>s of a reference to <paramref name="decl"/> at <paramref name="node"/>.</summary>
    private OccurrenceRole ReferenceOccurrenceRoles(NameNode node, Declaration decl)
    {
        var referent = ReferentOf(decl);
        if (referent is Referent.Other or Referent.Data || IsNotEvaluated(node))
        {
            return OccurrenceRole.UnspecifiedOccurrenceRole;
        }

        var expression = ExpressionOf(node);
        var called = expression.Parent is CallNode call && call.Left == expression;
        if (referent != Referent.Class)
        {
            return called ? OccurrenceRole.Call : OccurrenceRole.UnspecifiedOccurrenceRole;
        }

        var roles = called ? OccurrenceRole.Instantiation : OccurrenceRole.UnspecifiedOccurrenceRole;
        var raised = called ? expression.Parent! : expression;
        if (raised.Parent is RaiseNode raise && raise.Exception == raised)
        {
            roles |= OccurrenceRole.Raise;
        }

        // except X / except (A, B): the class itself, not a call of it
        var caught = expression.Parent is SequenceNode { Kind: NodeKind.Tuple } tuple ? tuple : expression;
        if (!called && caught.Parent is ExceptNode handler && handler.TypeExpression == caught)
        {
            roles |= OccurrenceRole.Catch;
        }

        return roles;
    }
}
