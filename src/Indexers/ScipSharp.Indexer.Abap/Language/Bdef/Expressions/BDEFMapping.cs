// Ported from abaplint packages/core/src/bdef/expressions/bdef_mapping.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "mapping for ztravel corresponding { TravelID = travel_id; }" */
public class BDEFMapping : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var names = Seq(Expr<BDEFName>(), StarPrio(Seq(",", Expr<BDEFName>())));
        var line = Seq(Expr<BDEFName>(), "=", Expr<BDEFName>(), OptPrio(Seq("CONTROL", Expr<BDEFName>())), ";");
        // deep mapping of a sub node, eg. "sub _Items = items;"
        var sub = Seq("SUB", Expr<BDEFName>(), "=", Expr<BDEFName>(), ";");
        var body = Seq("{", StarPrio(AltPrio(sub, line, ";")), "}");

        var option = AltPrio(
          "CORRESPONDING",
          "EXTENSIBLE",
          Seq("EXCEPT", names),
          Seq("CONTROL", Expr<BDEFName>()));

        return Seq(
          OptPrio("DEEP"),
          "MAPPING FOR",
          Expr<BDEFName>(),
          StarPrio(option),
          AltPrio(";", body));
    }
}
