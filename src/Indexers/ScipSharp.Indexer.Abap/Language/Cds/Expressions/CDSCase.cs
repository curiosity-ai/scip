// Ported from abaplint packages/core/src/cds/expressions/cds_case.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSCase : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // caseParen: explicit "( case ... end )" alternative placed BEFORE CDSArithmetics.
        // This avoids CDSArithmetics trying ( case ... end ) as an operand (partial match + fail),
        // which causes 2^N backtracking for N levels of nested parenthesized CASE expressions.
        // CDSArithmetics is still tried after for arithmetic like (-1)*Amount or (2*A)-B.
        var caseParen = Seq("(", Expr<CDSCase>(), ")");
        var value = AltPrio(Expr<CDSString>(), Expr<CDSCase>(), caseParen, Expr<CDSArithmetics>(), Expr<CDSCast>(),
                              Expr<CDSAggregate>(), Expr<CDSArithParen>(), Expr<CDSFunction>(), Expr<CDSInteger>(), Expr<CDSPrefixedName>());
        var simple = Seq(AltPrio(Expr<CDSString>(), Expr<CDSCast>(), Expr<CDSArithmetics>(), Expr<CDSArithParen>(), Expr<CDSAggregate>(), Expr<CDSFunction>(), Expr<CDSPrefixedName>()), PlusPrio(Seq("WHEN", value, "THEN", value)));
        var complex = PlusPrio(Seq("WHEN", Expr<CDSCondition>(), "THEN", value));
        return Seq("CASE", AltPrio(complex, simple), OptPrio(Seq("ELSE", value)), "END");
    }
}
