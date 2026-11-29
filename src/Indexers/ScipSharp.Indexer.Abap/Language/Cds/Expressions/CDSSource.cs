// Ported from abaplint packages/core/src/cds/expressions/cds_source.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSSource : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var staticFilter = Seq("[", Expr<CDSCondition>(), "]");
        var singleSource = Seq(Expr<CDSPrefixedName>(), OptPrio(Expr<CDSParametersSelect>()), OptPrio(staticFilter), Opt(AltPrio(Expr<CDSAs>(), Expr<CDSName>())));
        var funcSingleSource = Seq(Expr<CDSFunction>(), Opt(AltPrio(Expr<CDSAs>(), Expr<CDSName>())));
        var parenSource = Seq("(", AltPrio(Expr<CDSSource>(), singleSource), Star(Expr<CDSJoin>()), ")");
        // an entity, also with parameters or as a path expression, else a call whose arguments are not parameter passing,
        // eg. "=>" with "interval 1 day": both are tried and the first one parsing the whole definition is taken
        return AltPrio(parenSource, Alt(singleSource, funcSingleSource));
    }
}
