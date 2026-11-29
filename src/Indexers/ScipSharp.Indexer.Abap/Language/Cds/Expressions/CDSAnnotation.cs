// Ported from abaplint packages/core/src/cds/expressions/cds_annotation.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAnnotation : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var nameWithSlash = Seq(Regex(@"^\w+$"), Star(Seq("/", Regex(@"^\w+$"))));

        // Support both "@Name" (single token), "@ Name" (two tokens), and "@< Name" (inline backward annotation)
        var annotationStart = Alt(Regex(@"^@\w+$"), Seq("@", Regex(@"^\w+$")), Seq("@", "<", Regex(@"^\w+$")));

        return Seq(annotationStart, Star(Seq(".", nameWithSlash)),
                   OptPrio(Seq(":", Alt(Expr<CDSAnnotationArray>(), Expr<CDSAnnotationObject>(), Expr<CDSAnnotationSimple>()))));
    }
}
