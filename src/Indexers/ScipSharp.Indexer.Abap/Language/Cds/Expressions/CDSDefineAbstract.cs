// Ported from abaplint packages/core/src/cds/expressions/cds_define_abstract.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineAbstract : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var field = Seq(Star(Expr<CDSAnnotation>()), OptPrio(Str("KEY")), Expr<CDSName>(), ":", Expr<CDSType>(), ";");
        var compsiOrAssoci = Seq(Star(Expr<CDSAnnotation>()), Expr<CDSName>(), ":", Alt(Expr<CDSComposition>(), Expr<CDSAssociation>()), ";");

        return Seq(Star(Expr<CDSAnnotation>()), Opt("DEFINE"), Opt("ROOT"), "ABSTRACT", "ENTITY", Expr<CDSName>(),
                   Opt(Expr<CDSWithParameters>()),
                   Str("{"),
                   Plus(Alt(field, compsiOrAssoci)),
                   Str("}"), Opt(";"));
    }
}
