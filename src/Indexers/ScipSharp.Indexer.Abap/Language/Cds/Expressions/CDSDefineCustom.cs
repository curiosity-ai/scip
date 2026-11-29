// Ported from abaplint packages/core/src/cds/expressions/cds_define_custom.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineCustom : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var field = Seq(OptPrio(Str("KEY")), Expr<CDSName>(), ":", Expr<CDSType>(), ";");
        var compsiOrAssoci = Seq(Expr<CDSName>(), ":", Alt(Expr<CDSComposition>(), Expr<CDSAssociation>()), ";");

        return Seq(Star(Expr<CDSAnnotation>()), Opt(Str("DEFINE")), Opt(Str("ROOT")), Str("CUSTOM ENTITY"), Expr<CDSName>(), Opt(Expr<CDSWithParameters>()), Str("{"),
                   Plus(Seq(Star(Expr<CDSAnnotation>()), Alt(field, compsiOrAssoci))),
                   Str("}"), Opt(";"));
    }
}
