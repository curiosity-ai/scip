// Ported from abaplint packages/core/src/bdef/expressions/bdef_authorization_context.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "define own authorization context { 'S_TABU_NAM'; }" or "define own authorization context by privileged mode;" */
public class BDEFAuthorizationContext : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var item = Seq(AltPrio(Expr<BDEFString>(), Expr<BDEFName>()), ";");
        var body = Seq("{", StarPrio(item), "}", OptPrio(";"));
        var privileged = Seq("BY PRIVILEGED MODE", OptPrio("AND"));

        return Seq(
          "DEFINE",
          OptPrio("OWN"),
          "AUTHORIZATION CONTEXT",
          OptPrio(AltPrio(privileged, Expr<BDEFName>())),
          OptPrio(Seq("FOR DISABLE", Expr<BDEFOptions>())),
          AltPrio(";", body));
    }
}
