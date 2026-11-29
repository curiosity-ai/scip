// Ported from abaplint packages/core/src/bdef/expressions/bdef_result.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "result [1] $self", "deep result ZD_RESULT" or "result selective [0..*] entity ZI_Travel" */
public class BDEFResult : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(
          OptPrio("DEEP"),
          "RESULT",
          OptPrio("SELECTIVE"),
          OptPrio(Expr<BDEFCardinality>()),
          OptPrio("ENTITY"),
          Expr<BDEFName>());
    }
}
