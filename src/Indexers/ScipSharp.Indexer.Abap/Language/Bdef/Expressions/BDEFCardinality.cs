// Ported from abaplint packages/core/src/bdef/expressions/bdef_cardinality.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "[1]" or "[0..*]" */
public class BDEFCardinality : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var integer = Regex(@"^\d+$");
        return Seq("[", integer, OptPrio(Seq(".", ".", AltPrio(integer, "*"))), "]");
    }
}
