// Ported from abaplint packages/core/src/cds/expressions/cds_name.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSName : Expression
{
    private static readonly string[] KEYWORDS = ["AS", "ON", "WHERE", "WITH", "UNION", "GROUP", "HAVING",
     "AND", "OR", "BETWEEN", "LIKE", "IN", "EXISTS",
     "WHEN", "THEN", "ELSE", "END", "CASE", "CAST"];

    public override IStatementRunnable GetRunnable()
    {
        var word = Regex(@"^\$?#?[\w_]+$");
        var slashName = Seq("/", Regex(@"^[\w]+$"), "/", StopBefore1(KEYWORDS), Regex(@"^[\w_]+$"));
        return AltPrio(
          Regex(@"^""(?:[^""]|"""")*""$"),
          Seq(OptPrio(":"), slashName),
          Seq(OptPrio(":"), word)
        );
    }
}
