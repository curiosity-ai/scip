// Ported from abaplint packages/core/src/cds/expressions/cds_parameters.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSParameters : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var name = Seq(Expr<CDSName>(), Opt(Seq(".", Expr<CDSName>())));
        var value = Alt(name, Expr<CDSString>());
        return Seq("[", Regex(@"\d+"), ":", name, "=", value, Star(Seq("AND", name, "=", value)), "]");
    }
}
