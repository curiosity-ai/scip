// Ported from abaplint packages/core/src/bdef/expressions/bdef_event.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "event TravelCreated parameter ZD_TRAVEL_EVENT;" or "event StatusUpdated for side effects;" */
public class BDEFEvent : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var tail = AltPrio(
          Seq("ON", Expr<BDEFName>()),
          Expr<BDEFParameter>(),
          "FOR SIDE EFFECTS",
          Seq("DESCRIPTION", Expr<BDEFString>()),
          Seq("CATEGORY", Expr<BDEFName>()));

        return Seq(OptPrio("MANAGED"), "EVENT", Expr<BDEFName>(), StarPrio(tail), ";");
    }
}
