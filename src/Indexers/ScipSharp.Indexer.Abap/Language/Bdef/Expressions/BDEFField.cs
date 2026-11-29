// Ported from abaplint packages/core/src/bdef/expressions/bdef_field.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** field characteristics, eg. "field ( readonly, numbering : managed ) ID, CreatedBy;" */
public class BDEFField : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("FIELD", Expr<BDEFOptions>(), Expr<BDEFFieldPath>(), StarPrio(Seq(",", Expr<BDEFFieldPath>())), OptPrio(","), ";");
    }
}
