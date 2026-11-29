// Ported from abaplint packages/core/src/cds/expressions/cds_arithmetics.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

/**
 * Arithmetic expression: one or more values joined by +, -, *, /.
 *
 * Parenthesized sub-expressions of any nesting depth are handled via the
 * separate CDSArithParen singleton (which wraps back to CDSArithmetics).
 * The mutual reference between two distinct singletons enables true n-level
 * nesting with no fixed limit and no infinite recursion.
 *
 * Grammar (simplified):
 *   CDSArithmetics  →  operand (op operand)+          -- with-operator form
 *                    | unary val                       -- unary form
 *                    | unary val (op operand)+         -- unary + continuation
 *                    | unary CDSArithParen             -- unary applied to paren, e.g. -(field)
 *                    | unary CDSArithParen (op op)+    -- unary paren + continuation
 *   operand         →  CDSArithParen | val
 *   CDSArithParen   →  "(" CDSArithmetics ")" | "(" CDSArithParen ")" | "(" val ")"
 */
public class CDSArithmetics : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var val = AltPrio(Expr<CDSInteger>(), Expr<CDSFunction>(), Expr<CDSCase>(), Expr<CDSCast>(), Expr<CDSString>(), Expr<CDSAggregate>(), Expr<CDSPrefixedName>());
        var @operator = AltPrio("+", "-", "*", "/");

        // Unary operator prefix, e.g. -field, +field
        var unary = AltPrio("-", "+");
        var unaryExpression = Seq(unary, val);

        // An operand is a paren, unary-prefixed value, or bare value.
        // Including unaryExpression allows "A + + B" and "A + -B" patterns.
        // CDSArithParen = "(" altPrio(CDSArithmetics, CDSArithParen, val) ")" — separate singleton that
        // can recursively contain itself, enabling deeply nested parentheses without infinite recursion.
        var operand = AltPrio(Expr<CDSArithParen>(), unaryExpression, val);
        var operatorValue = Seq(@operator, operand);

        // Main form: operand op operand op ... (leading term may itself be a paren)
        var withOperators = Seq(operand, PlusPrio(operatorValue));

        // Unary followed by optional continuation operators: -1 * field, -field + 1
        var unaryWithOps = Seq(unaryExpression, PlusPrio(operatorValue));

        // Top-level parenthesized expression as a standalone field value: (A + B) * C
        var parenExpr = AltPrio(withOperators, unaryExpression);
        var paren = Seq("(", parenExpr, ")");

        // Unary applied to a parenthesized group, e.g. -(TaxAmount)
        var unaryParen = Seq(unary, Expr<CDSArithParen>());

        return AltPrio(
          Seq(paren, StarPrio(operatorValue)),        // (expr) op ...
          Seq(unaryParen, StarPrio(operatorValue)),   // -(paren) op ...
          unaryWithOps,                               // -val op ...
          unaryExpression,                            // -val
          unaryParen,                                 // -(paren)
          withOperators                               // operand op operand ...
        );
    }
}
