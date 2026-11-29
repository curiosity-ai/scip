// Ported from abaplint packages/core/src/bdef/expressions/bdef_key.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** alternative key, eg. "define pure key AlternativeKey { id; }" */
public class BDEFKey : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fields = Seq(Expr<BDEFName>(), StarPrio(Seq(",", Expr<BDEFName>())), ";");
        return Seq("DEFINE", OptPrio("PURE"), "KEY", Expr<BDEFName>(), "{", StarPrio(fields), "}");
    }
}
