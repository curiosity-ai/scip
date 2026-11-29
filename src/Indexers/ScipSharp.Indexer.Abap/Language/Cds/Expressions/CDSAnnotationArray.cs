// Ported from abaplint packages/core/src/cds/expressions/cds_annotation_array.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAnnotationArray : Expression
{
    public override IStatementRunnable GetRunnable()
    {

        var value = Alt(Expr<CDSAnnotationSimple>(), Expr<CDSAnnotationObject>(), Expr<CDSAnnotationArray>());
        var valueList = Seq("[", value, Star(Seq(",", value)), "]");

        return valueList;
    }
}
