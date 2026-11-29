// Ported from abaplint packages/core/src/bdef/expressions/bdef_reference.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** reference to a determination, validation or action, optionally prefixed with an entity, eg. "Child ~ validatePercentage" */
public class BDEFReference : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var @namespace = Seq("/", Regex(@"^\w+$"), "/");
        var tildeEnd = Regex(@"^\w+~$");

        return AltPrio(
          Seq(Expr<BDEFName>(), "~", Expr<BDEFName>()),
          Seq(Expr<BDEFName>(), Regex(@"^~\w+$")),
          Seq(OptPrio(@namespace), tildeEnd, Expr<BDEFName>()),
          Seq(OptPrio(@namespace), Regex(@"^\w+~\w+$")),
          Expr<BDEFName>());
    }
}
