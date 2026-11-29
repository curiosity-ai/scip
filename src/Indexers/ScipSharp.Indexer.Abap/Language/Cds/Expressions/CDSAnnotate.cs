// Ported from abaplint packages/core/src/cds/expressions/cds_annotate.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAnnotate : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(Star(Expr<CDSAnnotation>()),
                   "ANNOTATE",
                   Alt("ENTITY", "VIEW"),
                   Expr<CDSName>(),
                   "WITH",
                   Str("{"),
                   Plus(Seq(Expr<CDSElement>(), ";")),
                   Str("}"),
                   Opt(";"));
    }
}
