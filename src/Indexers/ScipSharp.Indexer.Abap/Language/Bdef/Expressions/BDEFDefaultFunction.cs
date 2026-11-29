// Ported from abaplint packages/core/src/bdef/expressions/bdef_default_function.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "{ default function GetDefaultsForCreate; }" */
public class BDEFDefaultFunction : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var func = Seq("DEFAULT FUNCTION", OptPrio(Seq(Expr<BDEFName>(), OptPrio(Seq("EXTERNAL", Expr<BDEFString>())))), ";");
        return Seq("{", PlusPrio(func), "}");
    }
}
