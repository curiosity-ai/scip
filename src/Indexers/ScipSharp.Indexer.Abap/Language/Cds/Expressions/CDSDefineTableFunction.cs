// Ported from abaplint packages/core/src/cds/expressions/cds_define_table_function.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineTableFunction : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var methodName = Seq(Expr<CDSName>(), "=", ">", Expr<CDSName>());

        return Seq(Star(Expr<CDSAnnotation>()),
                   Str("DEFINE TABLE FUNCTION"),
                   Expr<CDSName>(),
                   OptPrio(Expr<CDSWithParameters>()),
                   Str("RETURNS {"),
                   Plus(Seq(Star(Expr<CDSAnnotation>()), OptPrio("KEY"), Expr<CDSName>(), ":", Expr<CDSType>(), Star(Expr<CDSAnnotation>()), ";")),
                   Str("} IMPLEMENTED BY METHOD"), methodName, Opt(";"));
    }
}
