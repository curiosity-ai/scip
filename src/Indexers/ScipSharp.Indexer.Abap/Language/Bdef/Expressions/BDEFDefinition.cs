// Ported from abaplint packages/core/src/bdef/expressions/bdef_definition.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

public class BDEFDefinition : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq(Expr<BDEFImplementationType>(), StarPrio(AltPrio(Expr<BDEFHeader>(), Expr<BDEFDefineBehavior>(), Expr<BDEFAuthorizationContext>())));
    }
}
