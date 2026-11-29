// Ported from abaplint packages/core/src/cds/expressions/cds_define_projection.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineProjection : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var redefineCard = AltPrio(
          "EXACT ONE TO EXACT ONE", "EXACT ONE TO MANY", "EXACT ONE TO ONE",
          "MANY TO EXACT ONE", "MANY TO MANY", "MANY TO ONE",
          "ONE TO EXACT ONE", "ONE TO MANY", "ONE TO ONE",
          "TO EXACT ONE", "TO ONE", "TO MANY",
          Expr<CDSInteger>(), "*"
        );
        var redefineAssocFilter = Seq("[", OptPrio(Seq(redefineCard, ":")), Expr<CDSCondition>(), "]");
        var redefineAssoc = Seq(
          "REDEFINE", "ASSOCIATION", Expr<CDSPrefixedName>(),
          OptPrio(redefineAssocFilter),
          Opt(Expr<CDSAs>()),
          "REDIRECTED", "TO",
          OptPrio(AltPrio(Seq("COMPOSITION", "CHILD"), "PARENT")),
          Expr<CDSName>()
        );

        var typedLiteralVal = Seq(Expr<CDSType>(), Expr<CDSString>());
        var aspectValue = AltPrio(typedLiteralVal, Expr<CDSString>(), Expr<CDSPrefixedName>());
        var aspectBinding = Seq(Expr<CDSPrefixedName>(), "=", ">", aspectValue);
        var bindAspect = Seq("BIND", "ASPECT", Expr<CDSName>(), "(", aspectBinding, StarPrio(Seq(",", aspectBinding)), ")", OptPrio(Seq("AS", Expr<CDSName>())));

        return Seq(Star(Expr<CDSAnnotation>()),
                   Opt("DEFINE"),
                   Opt("TRANSIENT"),
                   Opt("ROOT"),
                   "VIEW",
                   Ver(Release.v755, Opt("ENTITY")),
                   Expr<CDSName>(),
                   Opt(Expr<CDSProviderContract>()),
                   Opt(Expr<CDSWithParameters>()),
                   "AS PROJECTION ON",
                   Expr<CDSName>(),
                   Opt(Expr<CDSParametersSelect>()),
                   Opt(Expr<CDSAs>()),
                   Star(AltPrio(Expr<CDSAssociation>(), redefineAssoc)),
                   StarPrio(bindAspect),
                   Str("{"),
                   Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(",")),
                   Str("}"),
                   Opt(Expr<CDSWhere>()),
                   Opt(";"));
    }
}
