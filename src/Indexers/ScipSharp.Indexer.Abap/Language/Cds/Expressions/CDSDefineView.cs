// Ported from abaplint packages/core/src/cds/expressions/cds_define_view.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineView : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var columnAlias = Seq("(", Expr<CDSName>(), Star(Seq(",", Expr<CDSName>())), ")");
        var unionBranch = AltPrio(Expr<CDSParenSelect>(), Expr<CDSSelect>());
        var unionOps = Star(AltPrio(Seq("UNION", Opt("ALL"), unionBranch), Seq("EXCEPT", unionBranch), Seq("INTERSECT", unionBranch)));
        var topLevelSelect = AltPrio(
          Seq(Expr<CDSParenSelect>(), unionOps),
          Seq(Expr<CDSSelect>(), unionOps)
        );
        return Seq(Star(Expr<CDSAnnotation>()),
                   Opt("DEFINE"),
                   Opt("ROOT"),
                   Opt("WRITABLE"),
                   "VIEW",
                   Ver(Release.v755, Opt("ENTITY")),
                   Expr<CDSName>(),
                   Opt(columnAlias),
                   Opt(Expr<CDSWithParameters>()),
                   "AS",
                   topLevelSelect,
                   Opt(Seq("WITH", "HIERARCHY", Expr<CDSName>())),
                   Opt(";"));
    }
}
