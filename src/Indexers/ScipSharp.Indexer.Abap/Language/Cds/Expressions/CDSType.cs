// Ported from abaplint packages/core/src/cds/expressions/cds_type.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSType : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var decimals = Seq(",", Regex(@"\d+"));
        return Seq(Expr<CDSName>(), OptPrio(Seq(".", Expr<CDSName>())), OptPrio(Seq("(", Regex(@"\d+"), OptPrio(decimals), ")")));
    }
}
