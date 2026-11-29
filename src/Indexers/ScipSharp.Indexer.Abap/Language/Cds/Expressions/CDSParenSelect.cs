// Ported from abaplint packages/core/src/cds/expressions/cds_paren_select.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSParenSelect : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var unionBranch = AltPrio(Expr<CDSParenSelect>(), Expr<CDSSelect>());
        var unionOps = Star(AltPrio(Seq("UNION", Opt("ALL"), unionBranch), Seq("EXCEPT", unionBranch), Seq("INTERSECT", unionBranch)));
        return Seq("(", AltPrio(Seq(Expr<CDSParenSelect>(), unionOps), Seq(Expr<CDSSelect>(), unionOps)), ")");
    }
}
