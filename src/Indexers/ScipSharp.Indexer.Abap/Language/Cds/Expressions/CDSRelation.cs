// Ported from abaplint packages/core/src/cds/expressions/cds_relation.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSRelation : Expression
{
    private static readonly string[] KEYWORDS = ["AS", "ON", "WHERE", "WITH", "UNION", "GROUP", "HAVING",
     "AND", "OR", "BETWEEN", "LIKE", "IN", "EXISTS",
     "WHEN", "THEN", "ELSE", "END", "CASE", "CAST"];

    public override IStatementRunnable GetRunnable()
    {
        var word = Regex(@"^[\w_]+$");
        var slashName = Seq("/", Regex(@"^[\w]+$"), "/", StopBefore1(KEYWORDS), Regex(@"^[\w_]+$"));
        var name = AltPrio(slashName, word);
        return Seq(name, Opt(Expr<CDSParametersSelect>()), Opt(Expr<CDSAs>()));
    }
}
