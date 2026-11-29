// Ported from abaplint packages/core/src/bdef/expressions/bdef_association.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "association _Booking { create; with draft; }" */
public class BDEFAssociation : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // cross BO association, eg. "using /DMO/R_TRAVELTP_XBO \_Agency"
        var @using = Seq("USING", Expr<BDEFName>(), OptPrio(Regex(@"^\\\w+$")));

        return Seq(
          StarPrio(AltPrio("INTERNAL", "UNMANAGED", "ANCESTOR")),
          "ASSOCIATION",
          OptPrio(Expr<BDEFOptions>()),
          Expr<BDEFName>(),
          OptPrio(@using),
          OptPrio(Seq("ABBREVIATION", Expr<BDEFName>())),
          OptPrio("WITH HIERARCHY"),
          AltPrio(";", Expr<BDEFAssociationBody>()));
    }
}
