// Ported from abaplint packages/core/src/cds/expressions/cds_integer.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSInteger : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var digits = Regex(@"^\d+$");
        // Decimal numbers like 100.00 are lexed as 3 tokens: "100" "." "00"
        var @decimal = Seq(digits, ".", digits);
        // Scientific notation like 0.0000000000000000E+00 is lexed as:
        // "0" "." "0000000000000000E" "+" "00"  (mantissa ends with E, sign, exponent)
        var mantissa = Regex(@"^\d+E$", "i");
        var sciNotation = Seq(digits, ".", mantissa, AltPrio("+", "-"), digits);
        return Seq(Opt("-"), AltPrio(sciNotation, @decimal, digits));
    }
}
