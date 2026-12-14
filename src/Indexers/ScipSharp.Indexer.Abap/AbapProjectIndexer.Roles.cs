using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// What a reference does, as <see cref="OccurrenceRoles"/> bits on the occurrences the other passes record (this pass adds none):
/// <list type="bullet">
/// <item><see cref="OccurrenceRoles.Call"/>: the method references of the syntax check (<c>x-&gt;m( )</c>, <c>zcl=&gt;m( )</c>,
/// <c>CALL METHOD</c>, also linked to an external class) except the handler named in <c>SET HANDLER</c>, its form references
/// (<c>PERFORM</c>), <c>CALL FUNCTION</c>, and the statically known dynamic forms of these (see AbapProjectIndexer.Dynamic.cs).</item>
/// <item><see cref="OccurrenceRoles.Instantiation"/>: the class at the constructor references of the syntax check, at
/// <c>NEW zcl( )</c> and <c>CREATE OBJECT … TYPE zcl</c> / <c>TYPE ('ZCL')</c>. <c>CREATE OBJECT x</c> and <c>NEW #( )</c> have
/// no occurrence of the class to mark.</item>
/// <item><see cref="OccurrenceRoles.Raise"/>: the class of <c>RAISE [RESUMABLE] EXCEPTION TYPE zcx</c> / <c>NEW zcx( )</c>,
/// <c>RAISE SHORTDUMP TYPE zcx</c> / <c>NEW zcx( )</c>, and <c>THROW zcx( )</c> should the class there ever get an occurrence (the syntax
/// check records none for it today); not the <c>RAISING</c> clause of a signature.</item>
/// <item><see cref="OccurrenceRoles.Catch"/>: the classes of <c>CATCH zcx_a zcx_b</c>.</item>
/// <item><see cref="OccurrenceRoles.Submit"/> and <see cref="OccurrenceRoles.Include"/>: the program of <c>SUBMIT</c> and
/// <c>INCLUDE</c>, set where they are added.</item>
/// </list>
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    private readonly List<(FileState File, AbstractToken Token)> _constructorReferences = [];

    /// <summary>External symbols the syntax check named as a class or interface (an object-oriented void reference).</summary>
    private readonly HashSet<string> _externalOo = new(StringComparer.Ordinal);

    /// <summary>Whether the method reference at <paramref name="token"/> calls it: the handler in <c>SET HANDLER</c> is only registered.</summary>
    private static bool IsCall(FileState f, AbstractToken token) => f.StatementAt(token)?.Get() is not St.SetHandler;

    /// <summary>Marks the class at each constructor reference of the syntax check as instantiated.</summary>
    private void MarkConstructorReferences()
    {
        foreach (var (f, token) in _constructorReferences)
        {
            MarkClass(f, token, OccurrenceRoles.Instantiation, knownClass: true);
        }
    }

    /// <summary>The instantiations and raises inside any statement: <c>NEW zcl( )</c>, <c>THROW zcx( )</c>.</summary>
    private void RoleOccurrences(FileState f, StatementNode s)
    {
        var raised = s.Get() is St.Raise ? RaisedNew(s) : null;
        foreach (var created in s.FindAllExpressionsRecursive<Ex.NewObject>())
        {
            if (created.FindDirectExpression<Ex.TypeNameOrInfer>()?.GetFirstToken() is { } token && token.GetStr() != "#")
            {
                // NEW can also create data (NEW ty_row( )): a class only when it is one, or when it is raised
                MarkClass(f, token, OccurrenceRoles.Instantiation, knownClass: !ReferenceEquals(token, raised));
            }
        }

        foreach (var thrown in s.FindAllExpressionsRecursive<Ex.Throw>())
        {
            if (thrown.FindDirectExpression<Ex.ClassName>()?.GetFirstToken() is { } token)
            {
                MarkClass(f, token, OccurrenceRoles.Raise, knownClass: false);
            }
        }
    }

    /// <summary>The class token of <c>RAISE [RESUMABLE] EXCEPTION NEW zcx( )</c> or <c>RAISE SHORTDUMP NEW zcx( )</c>.</summary>
    private static AbstractToken? RaisedNew(StatementNode s)
    {
        // Source > MethodCallChain > NewObject; NEW zcx( )->get( ) raises what get returns
        var node = s.FindExpressionAfterToken("EXCEPTION") ?? s.FindExpressionAfterToken("SHORTDUMP");
        while (node != null && node.Get() is Ex.Source or Ex.SimpleSource2 or Ex.MethodCallChain && node.GetChildren() is [ExpressionNode only])
        {
            node = only;
        }

        return node?.Get() is Ex.NewObject && node.FindDirectExpression<Ex.TypeNameOrInfer>()?.GetFirstToken() is { } token && token.GetStr() != "#"
            ? token
            : null;
    }

    /// <summary>
    /// Adds <paramref name="roles"/> to the occurrence of a class (a type, <c>…#</c>) recorded at <paramref name="token"/>; with
    /// <paramref name="knownClass"/> only to one known to be a class or interface (not a data type created with <c>NEW</c>).
    /// </summary>
    private void MarkClass(FileState f, AbstractToken token, int roles, bool knownClass)
    {
        if (token.GetStart() is VirtualPosition)
        {
            return;
        }

        f.Mark(FileState.RangeOf(token), symbol => symbol.EndsWith('#') && (!knownClass || IsObjectOriented(symbol)), roles);
    }

    private bool IsObjectOriented(string symbol)
    {
        _ooBySymbol ??= _ooDefinitions.GroupBy(d => d.Symbol, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Def, StringComparer.Ordinal);
        return _ooBySymbol.ContainsKey(symbol)
               || _externalOo.Contains(symbol)
               || (_external.TryGetValue(symbol, out var info) && info.Kind is Kind.Class or Kind.Interface);
    }
}
