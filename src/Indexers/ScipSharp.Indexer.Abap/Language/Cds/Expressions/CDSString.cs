// Ported from abaplint packages/core/src/cds/expressions/cds_string.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSString : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var reg = Regex(@"^'(?:[^'\\]|''|\\'|\\\\|\\(?!'))*'$");
        var abapTypeName = Regex(@"^(?:int[1-9]|int8|sstring|sstr|char|numc|dats|datn|tims|timn|utcl|utclong|fltp|decfloat\d+|dec|string|rawstring|rstr|raw|xstring|clnt|lang|unit|cuky|curr|quan|geom_ewkb|d34n|d16n|d34d|d16d|d34s|d16s|d34r|d16r|d|t|p|n|c|x|f)$", "i");
        var abap = Seq("abap", ".", abapTypeName, OptPrio(Seq("(", Regex(@"^\d+$"), ")")), reg);
        return AltPrio(abap, reg);
    }
}
