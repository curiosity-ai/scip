// Ported from abaplint packages/core/src/cds/expressions/cds_function_input.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSFunctionInput : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var positional = AltPrio(Expr<CDSArithmetics>(), Expr<CDSArithParen>(), Expr<CDSAggregate>(), Expr<CDSCast>(),
                                   Expr<CDSFunction>(), Expr<CDSCase>(), Expr<CDSString>(), Expr<CDSPrefixedName>(), Expr<CDSInteger>());
        var named = Seq(Expr<CDSName>(), "=", ">", positional);
        return AltPrio(named, positional);
    }
}
