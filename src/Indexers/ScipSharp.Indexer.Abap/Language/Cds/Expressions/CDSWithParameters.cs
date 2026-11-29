// Ported from abaplint packages/core/src/cds/expressions/cds_with_parameters.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSWithParameters : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var extNameValue = AltPrio(Expr<CDSName>(), Regex(@"^""(?:[^""]|"""")*""$"));
        var externalName = Seq("EXTERNAL", "NAME", extNameValue);
        var param = Seq(Star(Expr<CDSAnnotation>()), Expr<CDSName>(), ":", Expr<CDSType>(), Opt(externalName), Star(Expr<CDSAnnotation>()));
        return Seq("WITH PARAMETERS", param, Star(Seq(",", param)));
    }
}
