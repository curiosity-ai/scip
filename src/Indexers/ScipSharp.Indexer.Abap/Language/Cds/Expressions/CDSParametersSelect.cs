// Ported from abaplint packages/core/src/cds/expressions/cds_parameters_select.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSParametersSelect : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var name = Seq(Expr<CDSName>(), Opt(Seq(".", Expr<CDSName>())));
        var typedLiteral = Seq(Expr<CDSType>(), Expr<CDSString>());
        var value = AltPrio(typedLiteral, Expr<CDSInteger>(), name, Expr<CDSString>());
        var colonPair = Seq(name, ":", value, OptPrio("DEFAULT"));
        var arrowPair = Seq(name, "=", ">", value);
        var nameValue = AltPrio(colonPair, arrowPair);
        return Seq("(", nameValue, Star(Seq(",", nameValue)), ")");
    }
}
