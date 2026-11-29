// Ported from abaplint packages/core/src/cds/expressions/cds_as.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAs : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var redirected = Seq(": REDIRECTED TO", OptPrio(AltPrio("PARENT", "COMPOSITION CHILD")), Expr<CDSName>());
        var colonType = Seq(":", AltPrio(Expr<CDSType>(), Expr<CDSName>(), "LOCALIZED"));
        var ident = Regex(@"^\w+$");
        var namespacedAlias = Seq(ident, "/", ident, "/", ident);
        return Seq("AS", AltPrio(namespacedAlias, Expr<CDSName>()), OptPrio(AltPrio(redirected, colonType)));
    }
}
