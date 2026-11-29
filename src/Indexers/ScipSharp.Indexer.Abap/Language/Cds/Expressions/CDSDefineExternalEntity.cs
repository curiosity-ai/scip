// Ported from abaplint packages/core/src/cds/expressions/cds_define_external_entity.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineExternalEntity : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var extNameValue = Alt(Expr<CDSName>(), Regex(@"^""(?:[^""]|"""")*""$"));
        var externalName = Seq("EXTERNAL", "NAME", extNameValue);
        var nullability = OptPrio(Alt("NOT NULL", "NULL"));
        var field = Seq(Star(Expr<CDSAnnotation>()), OptPrio(Str("KEY")), Expr<CDSName>(), ":", Expr<CDSType>(), nullability, OptPrio(externalName), ";");
        var assocOrComp = Seq(Star(Expr<CDSAnnotation>()), Expr<CDSName>(), ":", Alt(Expr<CDSComposition>(), Expr<CDSAssociation>()), ";");
        var body = Plus(Alt(field, assocOrComp));

        var externalEntity = Seq(
          Opt("WRITABLE"),
          "EXTERNAL", "ENTITY", Expr<CDSName>(),
          Opt(externalName),
          Opt(Expr<CDSWithParameters>())
        );

        var staticEntity = Seq(
          "STATIC", "ENTITY", Expr<CDSName>(),
          Opt(externalName)
        );

        return Seq(
          Star(Expr<CDSAnnotation>()),
          Opt("DEFINE"),
          Opt("ROOT"),
          Alt(externalEntity, staticEntity),
          Str("{"), body, Str("}"),
          Opt(Seq("WITH", "FEDERATED", "DATA", OptPrio(Alt(
            Seq("PROVIDED", "AT", "RUNTIME"),
            Seq("PROVIDED", "BY", Expr<CDSName>())
          )), OptPrio(Seq("ON", "UNLINKED", AltPrio("FAIL", "IGNORE"))))),
          Opt(";")
        );
    }
}
