// Ported from abaplint packages/core/src/bdef/expressions/bdef_parameter.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "deep parameter ZD_PARAMETER" */
public class BDEFParameter : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(OptPrio("DEEP"), "PARAMETER", Expr<BDEFName>());
    }
}
