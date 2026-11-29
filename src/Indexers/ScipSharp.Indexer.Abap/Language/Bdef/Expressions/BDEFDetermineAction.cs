// Ported from abaplint packages/core/src/bdef/expressions/bdef_determine_action.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "draft determine action Prepare { validation validateDate; determination ( always ) Child ~ setStatus; }" */
public class BDEFDetermineAction : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var item = Seq(AltPrio("VALIDATION", "DETERMINATION"), OptPrio(Expr<BDEFOptions>()), Expr<BDEFReference>(), ";");
        var body = Seq("{", StarPrio(item), "}");

        return Seq(
          OptPrio("EXTEND"),
          OptPrio("DRAFT"),
          "DETERMINE ACTION",
          OptPrio(Expr<BDEFOptions>()),
          Expr<BDEFName>(),
          OptPrio("EXTENSIBLE"),
          AltPrio(";", body));
    }
}
