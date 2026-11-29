// Ported from abaplint packages/core/src/cds/expressions/cds_table_field.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSTableField : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var nullability = OptPrio(Alt("NOT NULL", "NULL"));
        var excludingNames = Seq(Expr<CDSName>(), Star(Seq(",", Expr<CDSName>())));
        var excluding = Seq("EXCLUDING", "{", excludingNames, "}");
        var includeField = Seq("INCLUDE", Expr<CDSPrefixedName>(),
                                 OptPrio(AltPrio(
                                   Seq(Str("SIGNATURE ONLY"), OptPrio(excluding)),
                                   Seq(excluding, OptPrio(Str("SIGNATURE ONLY")))
                                 )));
        var field = Seq(OptPrio(Str("KEY")), Expr<CDSName>(), ":", Expr<CDSType>(), nullability);
        var assocOrComp = Seq(Expr<CDSName>(), ":", Alt(Expr<CDSComposition>(), Expr<CDSAssociation>()));
        return Seq(Star(Expr<CDSAnnotation>()), AltPrio(includeField, assocOrComp, field), ";");
    }
}
