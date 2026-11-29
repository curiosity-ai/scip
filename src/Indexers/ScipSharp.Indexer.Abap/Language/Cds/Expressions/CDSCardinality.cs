// Ported from abaplint packages/core/src/cds/expressions/cds_cardinality.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSCardinality : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // Numeric cardinality: any non-negative integer or * (e.g. [0..1], [1..2], [0..*])
        var num = AltPrio(Regex(@"^\d+$"), "*");
        var numeric = Seq("[", num, OptPrio(Seq(".", ".", num)), "]");
        var textNum = AltPrio("ONE", "MANY");
        var text = Seq(textNum, "TO", textNum);
        return AltPrio(numeric, text);
    }
}
