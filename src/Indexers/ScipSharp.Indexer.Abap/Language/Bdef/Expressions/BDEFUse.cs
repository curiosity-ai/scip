// Ported from abaplint packages/core/src/bdef/expressions/bdef_use.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** reuse in projections and interfaces, eg. "use action acceptTravel as accept;" */
public class BDEFUse : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var end = AltPrio(";", Expr<BDEFDefaultFunction>());

        var operation = Seq(AltPrio("CREATE", "UPDATE", "DELETE"), OptPrio(Expr<BDEFOptions>()), end);

        var actionTail = AltPrio(
          Seq("AS", Expr<BDEFName>()),
          Seq("EXTERNAL", Expr<BDEFString>()),
          Expr<BDEFParameter>(),
          Expr<BDEFResult>());
        var action = Seq(AltPrio("ACTION", "FUNCTION"), OptPrio(Expr<BDEFOptions>()), Expr<BDEFName>(), StarPrio(actionTail), end);

        var association = Seq(
          "ASSOCIATION",
          OptPrio(Expr<BDEFOptions>()),
          Expr<BDEFName>(),
          OptPrio(Seq("ABBREVIATION", Expr<BDEFName>())),
          AltPrio(";", Expr<BDEFAssociationBody>()));

        return Seq("USE", AltPrio(
          operation,
          action,
          association,
          Seq("ETAG", ";"),
          Seq("SIDE EFFECTS", ";"),
          Seq("KEY", Expr<BDEFName>(), ";"),
          Seq("EVENT", Expr<BDEFName>(), OptPrio(Expr<BDEFParameter>()), ";")));
    }
}
