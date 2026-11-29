// Ported from abaplint packages/core/src/cds/expressions/cds_annotation_object.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAnnotationObject : Expression
{
    public override IStatementRunnable GetRunnable()
    {

        var value = Seq(":", Alt(Expr<CDSAnnotationObject>(), Expr<CDSAnnotationArray>(), Expr<CDSAnnotationSimple>()));
        var namedot = Seq(Expr<CDSName>(), Star(Seq(".", Expr<CDSName>())));
        var valueNested = Seq("{", namedot, OptPrio(value), Star(Seq(",", namedot, OptPrio(value))), "}");

        return valueNested;
    }
}
