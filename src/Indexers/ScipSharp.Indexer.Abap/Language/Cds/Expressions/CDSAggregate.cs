// Ported from abaplint packages/core/src/cds/expressions/cds_aggregate.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAggregate : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fieldAsType = Seq(Expr<CDSPrefixedName>(), "AS", Expr<CDSType>());
        var funcAsType = Seq(Expr<CDSFunction>(), "AS", Expr<CDSType>());
        var value = AltPrio(Expr<CDSArithmetics>(), Expr<CDSArithParen>(), Expr<CDSCast>(), Expr<CDSCase>(), funcAsType, Expr<CDSFunction>(), fieldAsType, Expr<CDSPrefixedName>(), Expr<CDSString>(), "*");
        return Seq(AltPrio("MAX", "MIN", "SUM", "AVG", "COUNT"), "(", OptPrio(AltPrio("DISTINCT", "ALL")), value, Opt(Seq("AS", Expr<CDSType>())), ")");
    }
}
