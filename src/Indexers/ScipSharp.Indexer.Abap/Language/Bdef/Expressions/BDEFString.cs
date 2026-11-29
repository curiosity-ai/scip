// Ported from abaplint packages/core/src/bdef/expressions/bdef_string.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

public class BDEFString : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Regex(@"^'(?:[^']|'')*'$");
    }
}
