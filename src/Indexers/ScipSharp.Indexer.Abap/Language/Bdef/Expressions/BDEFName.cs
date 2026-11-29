// Ported from abaplint packages/core/src/bdef/expressions/bdef_name.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

public class BDEFName : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var word = Regex(@"^\$?\w+$");
        var slashName = Seq("/", Regex(@"^\w+$"), "/", Regex(@"^\w+$"));
        return AltPrio(slashName, word);
    }
}
