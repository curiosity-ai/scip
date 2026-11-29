// Ported from abaplint packages/core/src/cds/expressions/cds_composition.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSComposition : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var num = AltPrio("ONE", "MANY");
        var exactNum = Seq(Opt("EXACT"), num);
        // Text cardinality after OF: "of exact one to exact one", "of exact one to many", "of one to many", or bare "of many" / "of one"
        var textCardinality = AltPrio(Seq(exactNum, "TO", exactNum), Seq(Opt("EXACT"), num));
        // Numeric cardinality [n..m] before OF: any non-negative integer or *
        var cardNum = AltPrio(Regex(@"^\d+$"), "*");
        var numericCardinality = Seq("[", cardNum, OptPrio(Seq(".", ".", cardNum)), "]");
        return Seq("COMPOSITION", OptPrio(numericCardinality), "OF", Opt(AltPrio(Expr<CDSCardinality>(), textCardinality)), Expr<CDSRelation>());
    }
}
