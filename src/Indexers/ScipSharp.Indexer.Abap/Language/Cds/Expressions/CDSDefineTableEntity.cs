// Ported from abaplint packages/core/src/cds/expressions/cds_define_table_entity.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineTableEntity : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        // Inline `{ ... }` body: one or more table-field entries. Each entry is
        // wrapped in a CDSTableField node so downstream tooling can pair each
        // field name with its own annotations.
        var inlineBody = Plus(Expr<CDSTableField>());

        var elementList = Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(","));
        var elements = Seq(Str("{"), AltPrio("*", elementList), Str("}"));

        var selectBody = Seq(
          "AS", "SELECT", "FROM",
          Expr<CDSSource>(),
          Star(Expr<CDSJoin>()),
          Star(AltPrio(Expr<CDSComposition>(), Expr<CDSAssociation>())),
          Opt(elements),
          OptPrio(Expr<CDSWhere>())
        );

        return Seq(
          Star(Expr<CDSAnnotation>()),
          Opt("DEFINE"),
          Opt("ROOT"),
          "TABLE", "ENTITY", Expr<CDSName>(),
          Opt(Expr<CDSWithParameters>()),
          AltPrio(
            Seq(Str("{"), inlineBody, Str("}")),
            selectBody
          ),
          Opt(";")
        );
    }
}
