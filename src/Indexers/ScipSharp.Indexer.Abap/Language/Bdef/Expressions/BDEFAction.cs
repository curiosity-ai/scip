// Ported from abaplint packages/core/src/bdef/expressions/bdef_action.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** actions and functions, eg. "static factory action ( features : global ) copy parameter ZPARAM result [1] $self;" */
public class BDEFAction : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var modifier = AltPrio(
          "INTERNAL", "STATIC", "FACTORY", "DEFAULT", "DRAFT", "REPEATABLE", "RECOMMENDATION",
          Seq("SAVE", OptPrio(Expr<BDEFOptions>())),
          Seq("KEY", Expr<BDEFOptions>()));

        var tail = AltPrio(
          Seq("EXTERNAL", Expr<BDEFString>()),
          Seq("AS", Expr<BDEFName>()),
          Expr<BDEFParameter>(),
          Expr<BDEFResult>(),
          Expr<BDEFCardinality>(),
          "OPTIMIZED",
          "EXTENSIBLE",
          "WITH ADDITIONAL IMPLEMENTATION");

        return Seq(
          StarPrio(modifier),
          AltPrio("ACTION", "FUNCTION"),
          OptPrio(Expr<BDEFOptions>()),
          Expr<BDEFName>(),
          StarPrio(tail),
          AltPrio(";", Expr<BDEFDefaultFunction>()));
    }
}
