// Ported from abaplint packages/core/src/cds/expressions/cds_group_by.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSGroupBy : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("GROUP BY", Expr<CDSPrefixedName>(), Star(Seq(",", Expr<CDSPrefixedName>())));
    }
}
