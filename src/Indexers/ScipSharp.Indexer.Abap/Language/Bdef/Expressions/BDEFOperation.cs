// Ported from abaplint packages/core/src/bdef/expressions/bdef_operation.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** standard operations, eg. "internal create ( features : global );" */
public class BDEFOperation : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(
          StarPrio(AltPrio("INTERNAL", "STATIC")),
          AltPrio("CREATE", "UPDATE", "DELETE"),
          OptPrio(Expr<BDEFOptions>()),
          AltPrio(";", Expr<BDEFDefaultFunction>()));
    }
}
