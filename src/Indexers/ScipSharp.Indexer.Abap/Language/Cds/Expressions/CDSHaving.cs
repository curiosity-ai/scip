// Ported from abaplint packages/core/src/cds/expressions/cds_having.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSHaving : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("HAVING", Expr<CDSCondition>());
    }
}
