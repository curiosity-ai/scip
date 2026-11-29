// Ported from abaplint packages/core/src/bdef/expressions/bdef_options.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "( features : instance, precheck )", "( read only )" or "( hierarchy-index )" */
public class BDEFOptions : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var name = Seq(Expr<BDEFName>(), StarPrio(AltPrio(Seq("-", Expr<BDEFName>()), Expr<BDEFName>())));
        var option = Seq(name, OptPrio(Seq(":", Expr<BDEFName>())));
        return Seq("(", option, StarPrio(Seq(",", option)), ")");
    }
}
