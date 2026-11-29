// Ported from abaplint packages/core/src/cds/expressions/cds_join.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSJoin : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var cardSide = AltPrio("EXACT ONE", "ONE", "MANY");
        // LEFT OUTER [card TO card] — structured to cover all combinations
        var leftOuterCard = Seq("LEFT OUTER", cardSide, "TO", cardSide);
        var leftOuterToCard = Seq("LEFT OUTER TO", AltPrio("EXACT ONE", "ONE", "MANY"));
        // INNER [card TO card]
        var innerCard = Seq("INNER", cardSide, "TO", cardSide);
        var innerToCard = Seq("INNER TO", AltPrio("EXACT ONE", "ONE", "MANY"));
        var joinTypes = OptPrio(AltPrio(
          leftOuterCard, leftOuterToCard, "LEFT OUTER",
          innerCard, innerToCard, "INNER",
          "CROSS", "RIGHT OUTER"
        ));
        var cond = Seq(Expr<CDSSource>(), "ON", Expr<CDSCondition>());
        var foo = AltPrio(Seq("(", cond, ")"), cond);
        // Parenthesized join sub-expression: JOIN (src innerJOIN src ON cond) ON outerCond
        var innerJoin = Seq(joinTypes, "JOIN", AltPrio(Seq("(", cond, ")"), cond));
        var parenJoinChain = Seq("(", Expr<CDSSource>(), Star(innerJoin), ")", "ON", Expr<CDSCondition>());
        // Inline nested join: JOIN src [JOIN src ON cond]* ON outerCond
        var inlineChain = Seq(Expr<CDSSource>(), Star(Seq(joinTypes, "JOIN", Expr<CDSSource>(), "ON", Expr<CDSCondition>())), "ON", Expr<CDSCondition>());
        return Seq(joinTypes, "JOIN", AltPrio(parenJoinChain, inlineChain, foo, Expr<CDSSource>()));
    }
}
