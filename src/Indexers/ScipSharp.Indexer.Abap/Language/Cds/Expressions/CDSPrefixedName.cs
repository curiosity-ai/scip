// Ported from abaplint packages/core/src/cds/expressions/cds_prefixed_name.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSPrefixedName : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var joinType = AltPrio("LEFT OUTER", "INNER", "CROSS");
        var joinRedirect = Seq("[", joinType, "]");
        var cardSpec = AltPrio(Expr<CDSInteger>(), "*");
        var cardinalityJoin = Seq("[", cardSpec, ":", joinType, "]");
        var cardinalityJoinWhere = Seq("[", cardSpec, ":", joinType, "WHERE", Expr<CDSCondition>(), "]");
        var joinWhere = Seq("[", joinType, "WHERE", Expr<CDSCondition>(), "]");
        var textCard = AltPrio("EXACT ONE TO EXACT ONE", "EXACT ONE TO MANY", "EXACT ONE TO ONE",
                                 "MANY TO EXACT ONE", "MANY TO MANY", "MANY TO ONE",
                                 "ONE TO EXACT ONE", "ONE TO MANY", "ONE TO ONE",
                                 "TO EXACT ONE", "TO ONE", "TO MANY");
        var textCardFilter = Seq("[", textCard, OptPrio(Seq(":", AltPrio(
          Seq(joinType, "WHERE", Expr<CDSCondition>()),
          joinType,
          Expr<CDSCondition>()
        ))), "]");
        var cardNum = AltPrio(Expr<CDSInteger>(), "*");
        var rangeCard = Seq(Expr<CDSInteger>(), ".", ".", cardNum);
        var rangeCardFilter = Seq("[", rangeCard, ":", Expr<CDSCondition>(), "]");
        var rangeOnly = Seq("[", rangeCard, "]");
        var numToText = Seq(Expr<CDSInteger>(), AltPrio("TO EXACT ONE", "TO ONE", "TO MANY"));
        var numTextCardFilter = Seq("[", numToText, OptPrio(Seq(":", Expr<CDSCondition>())), "]");
        var numToNum = Seq("[", Expr<CDSInteger>(), "TO", Expr<CDSInteger>(), OptPrio(Seq(":", Expr<CDSCondition>())), "]");
        var pathFilter = AltPrio(
          cardinalityJoinWhere, joinWhere, cardinalityJoin, joinRedirect,
          numToNum, numTextCardFilter, textCardFilter, rangeCardFilter, rangeOnly,
          Seq("[", cardSpec, ":", Expr<CDSCondition>(), "]"),
          Seq("[", cardSpec, "]"),
          Seq("[", Expr<CDSCondition>(), "]")
        );
        var segment = Seq(".", AltPrio(Expr<CDSString>(), Expr<CDSInteger>(), Expr<CDSName>(), "*"), OptPrio(AltPrio(Expr<CDSParametersSelect>(), Expr<CDSParameters>())), OptPrio(pathFilter));
        return Seq(Expr<CDSName>(), OptPrio(AltPrio(Expr<CDSParameters>(), Expr<CDSParametersSelect>())), OptPrio(pathFilter), Star(segment));
    }
}
