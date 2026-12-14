using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace ScipSharp.Indexer.DotNet;

/// <summary>
/// What a C# name reference does, from the semantic model: its <see cref="OccurrenceRole"/>s (a call, a construction, a raise, a
/// catch) and the upstream access roles (<see cref="SymbolRole.ReadAccess"/>, <see cref="SymbolRole.WriteAccess"/>) of a
/// data reference. Only for the occurrences the walker records at an <see cref="IdentifierNameSyntax"/>; it adds none.
/// </summary>
internal static class CSharpOccurrenceRoles
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    /// <summary>The roles of the reference <paramref name="name"/> to <paramref name="symbol"/>: (upstream access bits, occurrence roles).</summary>
    public static (int Access, OccurrenceRole Roles) Of(SemanticModel model, IdentifierNameSyntax name, ISymbol symbol)
    {
        // attribute arguments are metadata, not code that runs
        if (name.FirstAncestorOrSelf<AttributeSyntax>() is not null)
        {
            return (0, OccurrenceRole.UnspecifiedOccurrenceRole);
        }

        var expression = OuterName(name);
        return symbol switch
        {
            IMethodSymbol { MethodKind: MethodKind.Constructor } constructor => (0, TypeRoles(expression, constructor.ContainingType)),
            IMethodSymbol method => (0, MethodRoles(model, expression, method)),
            INamedTypeSymbol type => (0, TypeRoles(expression, type)),
            IFieldSymbol or IPropertySymbol or ILocalSymbol or IParameterSymbol => (DataAccess(model, expression, symbol), OccurrenceRole.UnspecifiedOccurrenceRole),
            _ => (0, OccurrenceRole.UnspecifiedOccurrenceRole),
        };
    }

    /// <summary>The expression the name is the last part of: <c>x.Name</c>, <c>?.Name</c>, <c>A.B.Name</c>, <c>global::Name</c>.</summary>
    private static ExpressionSyntax OuterName(IdentifierNameSyntax name) => name.Parent switch
    {
        MemberAccessExpressionSyntax access when access.Name == name => access,
        MemberBindingExpressionSyntax binding when binding.Name == name => binding,
        QualifiedNameSyntax qualified when qualified.Right == name => qualified,
        AliasQualifiedNameSyntax alias when alias.Name == name => alias,
        _ => name,
    };

    /// <summary><see cref="OccurrenceRole.Call"/> on the method invoked: the name is the invoked expression and the invocation binds to it.</summary>
    private static OccurrenceRole MethodRoles(SemanticModel model, ExpressionSyntax expression, IMethodSymbol method)
    {
        if (expression.Parent is not InvocationExpressionSyntax invocation || invocation.Expression != expression)
        {
            return OccurrenceRole.UnspecifiedOccurrenceRole;
        }

        return model.GetOperation(invocation) is IInvocationOperation operation
               && SymbolEqualityComparer.Default.Equals(Unreduced(operation.TargetMethod), Unreduced(method))
            ? OccurrenceRole.Call
            : OccurrenceRole.UnspecifiedOccurrenceRole;
    }

    /// <summary>An extension method called as an instance method is the static method it was reduced from.</summary>
    private static IMethodSymbol Unreduced(IMethodSymbol method) => (method.ReducedFrom ?? method).OriginalDefinition;

    /// <summary>
    /// <see cref="OccurrenceRole.Instantiation"/> on the class or struct of <c>new X(...)</c>, with
    /// <see cref="OccurrenceRole.Raise"/> when that object is thrown (<c>throw new X()</c>, <c>?? throw new X()</c>), and
    /// <see cref="OccurrenceRole.Catch"/> on the class of <c>catch (X e)</c>.
    /// </summary>
    private static OccurrenceRole TypeRoles(ExpressionSyntax expression, INamedTypeSymbol type)
    {
        switch (expression.Parent)
        {
            case ObjectCreationExpressionSyntax creation when creation.Type == expression && type.TypeKind is TypeKind.Class or TypeKind.Struct:
            {
                SyntaxNode outer = creation;
                while (outer.Parent is ParenthesizedExpressionSyntax parenthesized)
                {
                    outer = parenthesized;
                }

                var thrown = outer.Parent is ThrowStatementSyntax or ThrowExpressionSyntax;
                return OccurrenceRole.Instantiation | (thrown ? OccurrenceRole.Raise : OccurrenceRole.UnspecifiedOccurrenceRole);
            }
            case CatchDeclarationSyntax catchDeclaration when catchDeclaration.Type == expression:
                return OccurrenceRole.Catch;
            default:
                return OccurrenceRole.UnspecifiedOccurrenceRole;
        }
    }

    /// <summary>
    /// The access of a reference to a field, property, local or parameter, from the operation it is: written as the target of an
    /// assignment, a deconstruction or an <c>out</c> argument; read and written by a compound assignment, <c>++</c>/<c>--</c> or a
    /// <c>ref</c> argument; read otherwise. None where the reference is not a value use (<c>nameof</c>, a named argument), aliases the
    /// variable (<c>ref x</c> not passed as an argument, <c>&amp;x</c>), or is the receiver of something that may change a struct.
    /// </summary>
    private static int DataAccess(SemanticModel model, ExpressionSyntax expression, ISymbol symbol)
    {
        if (model.GetOperation(expression) is not { } operation || !Refers(operation, symbol))
        {
            return 0;
        }

        for (var ancestor = operation.Parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            if (ancestor is INameOfOperation)
            {
                return 0;
            }
        }

        return AccessOf(operation);
    }

    private static bool Refers(IOperation operation, ISymbol symbol)
    {
        ISymbol? referenced = operation switch
        {
            IFieldReferenceOperation field => field.Field,
            IPropertyReferenceOperation { Arguments.Length: 0 } property => property.Property,
            ILocalReferenceOperation { IsDeclaration: false } local => local.Local,
            IParameterReferenceOperation parameter => parameter.Parameter,
            _ => null,
        };
        return referenced is not null && SymbolEqualityComparer.Default.Equals(referenced.OriginalDefinition, symbol.OriginalDefinition);
    }

    private static int AccessOf(IOperation operation)
    {
        if (operation.Syntax.Parent is RefExpressionSyntax && operation.Parent is not IArgumentOperation)
        {
            return 0;
        }

        switch (operation.Parent)
        {
            case ISimpleAssignmentOperation assignment when assignment.Target == operation:
                return assignment.IsRef ? 0 : Write;
            case ICompoundAssignmentOperation compound when compound.Target == operation:
            case ICoalesceAssignmentOperation coalesce when coalesce.Target == operation:
            case IIncrementOrDecrementOperation:
                return Read | Write;
            case IArgumentOperation argument:
                return argument.Parameter?.RefKind switch
                {
                    RefKind.Out => Write,
                    RefKind.Ref => Read | Write,
                    _ => Read,
                };
            case IAddressOfOperation:
                return 0;
            case ITupleOperation tuple when InDeconstructionTarget(tuple):
                return Write;
            case IMemberReferenceOperation member when member.Instance == operation && operation.Type is { IsValueType: true }:
                // a struct whose member is written is written itself: read only when the member is
                return AccessOf(member) == Read ? Read : 0;
            case IInvocationOperation invocation when invocation.Instance == operation && operation.Type is { IsValueType: true }:
                // a method of a struct may change it, unless it is readonly
                return invocation.TargetMethod.IsReadOnly || operation.Type.IsReadOnly ? Read : 0;
            default:
                return Read;
        }
    }

    /// <summary>Whether the tuple is (nested in) the target of a deconstruction: <c>(a, b) = …</c>.</summary>
    private static bool InDeconstructionTarget(ITupleOperation tuple)
    {
        IOperation current = tuple;
        while (current.Parent is ITupleOperation outer)
        {
            current = outer;
        }

        return current.Parent is IDeconstructionAssignmentOperation deconstruction && deconstruction.Target == current;
    }
}
