// Ported from abaplint packages/core/src/bdef/expressions/bdef_determination.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** determinations and validations, eg. "validation validateDates on save { create; field BeginDate, EndDate; }" */
public class BDEFDetermination : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fields = Seq(Expr<BDEFFieldPath>(), StarPrio(Seq(",", Expr<BDEFFieldPath>())));
        var trigger = AltPrio(
          Seq(AltPrio("CREATE", "UPDATE", "DELETE"), ";"),
          Seq("FIELD", fields, ";"),
          Seq("ENTITY", fields, ";"),
          ";");

        return Seq(
          AltPrio("DETERMINATION", "VALIDATION"),
          OptPrio(Expr<BDEFOptions>()),
          Expr<BDEFName>(),
          "ON",
          AltPrio("MODIFY", "SAVE"),
          "{", StarPrio(trigger), "}");
    }
}
