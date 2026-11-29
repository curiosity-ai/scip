// Ported from abaplint packages/core/src/cds/expressions/cds_where.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSWhere : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("WHERE", Expr<CDSCondition>());
    }
}
