// Ported from abaplint packages/core/src/cds/expressions/cds_condition.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSCondition : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // CDSArithmetics before CDSCast/CDSFunction so cast(A)-cast(B) is handled as arithmetic, not two separate casts
        // CDSCase allows nested case expressions on either side of a comparison
        var left = AltPrio(Expr<CDSString>(), Expr<CDSArithmetics>(), Expr<CDSCast>(), Expr<CDSFunction>(), Expr<CDSAggregate>(), Expr<CDSCase>(),
                 Expr<CDSArithParen>(), Expr<CDSInteger>(), Expr<CDSPrefixedName>());
        var nonLikeOperators = AltPrio("=", Seq("!", "="), Seq("<", ">"), Seq(">", "="), Seq("<", "="), "<", ">");
        var likeOperators = AltPrio("LIKE", "NOT LIKE");
        // Right side of comparison: simple values first, then parenthesized, then full arithmetic last.
        // CDSArithmetics is last to avoid triggering CDSPrefixedName→CDSCondition→CDSArithmetics cycle.
        var right = AltPrio(Expr<CDSArithParen>(), left, Expr<CDSInteger>(), Expr<CDSArithmetics>());
        // ESCAPE is only valid with LIKE/NOT LIKE, not with other comparison operators.
        var compare = AltPrio(Seq(likeOperators, right, OptPrio(Seq("ESCAPE", Expr<CDSString>()))), Seq(nonLikeOperators, right));
        var @is = Seq("IS", OptPrio("NOT"), AltPrio("INITIAL", "NULL"));
        var between = Seq(AltPrio("NOT BETWEEN", "BETWEEN"), left, "AND", left);
        var condition = Seq(OptPrio("NOT"), left, AltPrio(compare, @is, between));
        var paren = Seq("(", Expr<CDSCondition>(), ")");
        var notParen = Seq("NOT", paren);
        return Seq(AltPrio(condition, notParen, paren), Star(Seq(AltPrio("AND", "OR"), AltPrio(condition, notParen, paren))));
    }
}
