// Ported from abaplint packages/core/src/cds/expressions/cds_cast.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSCast : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // CDSArithmetics before CDSFunction/CDSAggregate: handles function()*n, cast()*n, sum()*n patterns
        var first = AltPrio(Expr<CDSArithmetics>(), Expr<CDSFunction>(), Expr<CDSArithParen>(), Expr<CDSCase>(),
                              Expr<CDSAggregate>(), Expr<CDSCast>(), Expr<CDSInteger>(), Expr<CDSString>(), Expr<CDSPrefixedName>());
        return Seq("CAST", "(", first, "AS", Expr<CDSType>(), OptPrio(Seq("PRESERVING", "TYPE")), ")");
    }
}
