// Ported from abaplint packages/core/src/bdef/expressions/bdef_implementation_in.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

public class BDEFImplementationIn : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("IMPLEMENTATION IN CLASS", Expr<BDEFName>(), OptPrio("UNIQUE"));
    }
}
