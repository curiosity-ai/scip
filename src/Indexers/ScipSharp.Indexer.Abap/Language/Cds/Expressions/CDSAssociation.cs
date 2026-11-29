// Ported from abaplint packages/core/src/cds/expressions/cds_association.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAssociation : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // Text cardinality: "to exact one", "to one", "to many" — no brackets
        var textCardinality = Seq(Opt("EXACT"), AltPrio("ONE", "MANY"));
        // Numeric cardinality: any non-negative integer or * (e.g. [0..1], [1..2], [0..*])
        var cardNum = AltPrio(Regex(@"^\d+$"), "*");
        var numericCardinality = Seq("[", cardNum, OptPrio(Seq(".", ".", cardNum)), "]");
        // Text-based OF form: "association of one to many Target on ..." — text cardinality includes "TO"
        var ofTextSide = AltPrio(Seq("EXACT", "ONE"), "ONE", "MANY");
        var ofTextForm = Seq("ASSOCIATION", "OF", ofTextSide, "TO", ofTextSide, Expr<CDSRelation>(), "ON", Expr<CDSCondition>(),
                               Opt(Seq("WITH", "DEFAULT", "FILTER", Expr<CDSCondition>())));
        // Numeric OF form: "association of [0..1] to Target on ..."
        var ofNumericForm = Seq("ASSOCIATION", "OF", numericCardinality, "TO", Expr<CDSRelation>(), "ON", Expr<CDSCondition>(),
                                  Opt(Seq("WITH", "DEFAULT", "FILTER", Expr<CDSCondition>())));
        // "association [0..1] to Target as _Alias on condition" — standard form
        var parentForm = Seq("ASSOCIATION", "TO", "PARENT", Expr<CDSRelation>());
        var standardForm = Seq("ASSOCIATION", OptPrio(Expr<CDSCardinality>()), "TO", Opt(AltPrio(textCardinality, "PARENT")), Expr<CDSRelation>(), "ON", Expr<CDSCondition>(),
                                 Opt(Seq("WITH", "DEFAULT", "FILTER", Expr<CDSCondition>())));
        return AltPrio(ofTextForm, ofNumericForm, standardForm, parentForm);
    }
}
