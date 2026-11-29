// Ported from abaplint packages/core/src/cds/expressions/cds_arith_paren.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

/**
 * Parenthesized arithmetic sub-expression.
 *
 * Matches either:
 *   "(" CDSArithmetics ")"  — parenthesized expression with operators, e.g. (A + B), (A - B * C)
 *   "(" CDSArithParen ")"   — nested grouping parens, e.g. ((A + B)), (((A + B)))
 *   "(" val ")"             — parenthesized single value used for grouping, e.g. (field), (func(...))
 *
 * Mutual recursion with CDSArithmetics enables n-level deep nesting with no fixed limit:
 *   CDSArithmetics  →  operand (op operand)+
 *   CDSArithParen   →  "(" CDSArithmetics ")" | "(" CDSArithParen ")" | "(" val ")"
 */
public class CDSArithParen : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var val = AltPrio(Expr<CDSInteger>(), Expr<CDSFunction>(), Expr<CDSCase>(), Expr<CDSCast>(), Expr<CDSString>(), Expr<CDSAggregate>(), Expr<CDSPrefixedName>());
        return Seq("(", AltPrio(Expr<CDSArithmetics>(), Expr<CDSArithParen>(), val), ")");
    }
}
