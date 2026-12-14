using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// What a reference does, as <see cref="OccurrenceRole"/>s in <see cref="Occurrence.OccurrenceRoles"/> of the occurrences the other passes record (this pass adds none):
/// <list type="bullet">
/// <item><see cref="OccurrenceRole.Call"/>: the method references of the syntax check (<c>x-&gt;m( )</c>, <c>zcl=&gt;m( )</c>,
/// <c>CALL METHOD</c>, also linked to an external class) except the handler named in <c>SET HANDLER</c>, its form references
/// (<c>PERFORM</c>), <c>CALL FUNCTION</c>, and the statically known dynamic forms of these (see AbapProjectIndexer.Dynamic.cs).</item>
/// <item><see cref="OccurrenceRole.Instantiation"/>: the class at the constructor references of the syntax check, at
/// <c>NEW zcl( )</c> and <c>CREATE OBJECT … TYPE zcl</c> / <c>TYPE ('ZCL')</c>. <c>CREATE OBJECT x</c> and <c>NEW #( )</c> have
/// no occurrence of the class to mark.</item>
/// <item><see cref="OccurrenceRole.Raise"/>: the class of <c>RAISE [RESUMABLE] EXCEPTION TYPE zcx</c> / <c>NEW zcx( )</c>,
/// <c>RAISE SHORTDUMP TYPE zcx</c> / <c>NEW zcx( )</c>, and <c>THROW zcx( )</c> should the class there ever get an occurrence (the syntax
/// check records none for it today); not the <c>RAISING</c> clause of a signature.</item>
/// <item><see cref="OccurrenceRole.Catch"/>: the classes of <c>CATCH zcx_a zcx_b</c>.</item>
/// <item><see cref="OccurrenceRole.Submit"/> and <see cref="OccurrenceRole.Include"/>: the program of <c>SUBMIT</c> and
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
            MarkClass(f, token, OccurrenceRole.Instantiation, knownClass: true);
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
                MarkClass(f, token, OccurrenceRole.Instantiation, knownClass: !ReferenceEquals(token, raised));
            }
        }

        foreach (var thrown in s.FindAllExpressionsRecursive<Ex.Throw>())
        {
            if (thrown.FindDirectExpression<Ex.ClassName>()?.GetFirstToken() is { } token)
            {
                MarkClass(f, token, OccurrenceRole.Raise, knownClass: false);
            }
        }
    }

    /// <summary>
    /// The access of the <paramref name="index"/>th database table (in source order) of an Open SQL statement: the tables of
    /// <c>SELECT</c>, <c>SELECT … ENDSELECT</c>, <c>OPEN CURSOR</c> and <c>WITH</c> are read; <c>INSERT</c>, <c>UPDATE</c>,
    /// <c>MODIFY</c> and <c>DELETE</c> on a database table write the first one, the table they name, and read the others (those of a
    /// subquery). Any other statement (a <c>TYPE ztable</c>, <c>MODIFY itab</c>) is no access.
    /// </summary>
    private static SymbolRole TableAccess(StatementNode s, int index) => s.Get() switch
    {
        St.Select or St.SelectLoop or St.OpenCursor or St.With or St.WithLoop => SymbolRole.ReadAccess,
        St.InsertDatabase or St.UpdateDatabase or St.ModifyDatabase or St.DeleteDatabase => index == 0 ? SymbolRole.WriteAccess : SymbolRole.ReadAccess,
        _ => SymbolRole.UnspecifiedSymbolRole,
    };

    /// <summary>
    /// Adds the access of each database table an Open SQL statement names (<see cref="TableAccess"/>) to the occurrence of the table,
    /// view or CDS entity (a type, <c>…#</c>) recorded at its name. A dynamic name (<c>FROM ('ZTAB')</c>) gets it where it is linked.
    /// </summary>
    private static void TableAccessOccurrences(FileState f, StatementNode s)
    {
        if (TableAccess(s, 0) == SymbolRole.UnspecifiedSymbolRole)
        {
            return;
        }

        var tables = s.FindAllExpressionsRecursive<Ex.DatabaseTable>();
        for (var i = 0; i < tables.Count; i++)
        {
            if (tables[i].GetChildren() is [ExpressionNode { } d] && d.Get() is Ex.Dynamic)
            {
                continue;
            }

            var token = tables[i].GetFirstToken();
            if (token.GetStart() is not VirtualPosition)
            {
                f.Mark(FileState.RangeOf(token), symbol => symbol.EndsWith('#'), TableAccess(s, i));
            }
        }
    }

    /// <summary>
    /// EML: the entity a <c>MODIFY ENTITIES OF … ENTITY x</c> / <c>MODIFY ENTITY [IN LOCAL MODE] x</c> changes is written, the one a
    /// <c>READ ENTITIES OF … ENTITY x</c> / <c>READ ENTITY x</c> reads is read. Only the name after <c>ENTITY</c> (or an
    /// <c>x\_assoc</c> path there) gets the role: the root after <c>ENTITIES OF</c> names the behavior definition.
    /// </summary>
    private static void EmlAccessOccurrences(FileState f, StatementNode s)
    {
        var role = s.Get() switch
        {
            St.ModifyEntities => SymbolRole.WriteAccess,
            St.ReadEntities => SymbolRole.ReadAccess,
            _ => SymbolRole.UnspecifiedSymbolRole,
        };
        if (role == SymbolRole.UnspecifiedSymbolRole)
        {
            return;
        }

        // the keywords since the last expression: ENTITY, or ENTITY IN LOCAL MODE
        var keywords = new List<string>();
        foreach (var child in s.GetChildren())
        {
            if (child is TokenNode t)
            {
                keywords.Add(t.GetFirstToken().GetStr().ToUpperInvariant());
                continue;
            }

            var named = keywords is [.., "ENTITY"] or [.., "ENTITY", "IN", "LOCAL", "MODE"];
            if (named && child is ExpressionNode e && e.Get() is Ex.NamespaceSimpleName or Ex.EntityAssociation
                && e.GetFirstToken() is { } token && token.GetStart() is not VirtualPosition)
            {
                f.Mark(FileState.RangeOf(token), symbol => symbol.EndsWith('#'), role);
            }

            keywords.Clear();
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
    private void MarkClass(FileState f, AbstractToken token, OccurrenceRole roles, bool knownClass)
    {
        if (token.GetStart() is VirtualPosition)
        {
            return;
        }

        f.Mark(FileState.RangeOf(token), symbol => symbol.EndsWith('#') && (!knownClass || IsObjectOriented(symbol)), SymbolRole.UnspecifiedSymbolRole, roles);
    }

    private bool IsObjectOriented(string symbol)
    {
        _ooBySymbol ??= _ooDefinitions.GroupBy(d => d.Symbol, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Def, StringComparer.Ordinal);
        return _ooBySymbol.ContainsKey(symbol)
               || _externalOo.Contains(symbol)
               || (_external.TryGetValue(symbol, out var info) && info.Kind is Kind.Class or Kind.Interface);
    }
}
