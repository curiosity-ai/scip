// Ported from abaplint packages/core/src/bdef/expressions/bdef_field_path.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** field or association, possibly via associations, eg. "_Root.TotalPieces" */
public class BDEFFieldPath : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(Expr<BDEFName>(), StarPrio(Seq(".", Expr<BDEFName>())));
    }
}
