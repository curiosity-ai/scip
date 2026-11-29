// Ported from abaplint packages/core/src/cds/expressions/cds_extend_view.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSExtendView : Expression
{
    public override IStatementRunnable GetRunnable()
    {

        var namedot = Seq(Expr<CDSName>(), OptPrio(Seq(".", Expr<CDSName>())), OptPrio(Expr<CDSAs>()));
        var valueNested = Seq("{", namedot, Star(Seq(",", namedot)), "}");

        var redefineCard = AltPrio(
          "EXACT ONE TO EXACT ONE", "EXACT ONE TO MANY", "EXACT ONE TO ONE",
          "MANY TO EXACT ONE", "MANY TO MANY", "MANY TO ONE",
          "ONE TO EXACT ONE", "ONE TO MANY", "ONE TO ONE",
          "TO EXACT ONE", "TO ONE", "TO MANY",
          Expr<CDSInteger>(), "*"
        );
        var redefineAssocFilter = Seq("[", OptPrio(Seq(redefineCard, ":")), Expr<CDSCondition>(), "]");
        var redefineAssoc = Seq(
          "REDEFINE", "ASSOCIATION", Expr<CDSPrefixedName>(), OptPrio(redefineAssocFilter),
          Opt(Expr<CDSAs>()),
          "REDIRECTED", "TO",
          OptPrio(AltPrio(Seq("COMPOSITION", "CHILD"), "PARENT")),
          Expr<CDSName>()
        );

        var elementList = Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(","));
        var elementNested = Seq("{", AltPrio("*", elementList), "}");

        var unionElemList = Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(","));
        var unionBranchBody = Seq(Star(AltPrio(Expr<CDSAssociation>(), Expr<CDSComposition>())), "{", AltPrio("*", unionElemList), "}", OptPrio(Expr<CDSGroupBy>()));
        var parenUnionBody = Seq("(",
                                   Star(AltPrio(Expr<CDSAssociation>(), Expr<CDSComposition>())),
                                   "{", Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(",")), "}",
                                   Star(Seq("UNION", Opt("ALL"), Star(AltPrio(Expr<CDSAssociation>(), Expr<CDSComposition>())), "{", Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(",")), "}")),
                                   ")");
        var unionSuffix = Seq(
          OptPrio(Expr<CDSGroupBy>()),
          Star(Seq("UNION", Opt("ALL"), AltPrio(parenUnionBody, unionBranchBody)))
        );

        var typedLiteralVal = Seq(Expr<CDSType>(), Expr<CDSString>());
        var aspectValue = AltPrio(typedLiteralVal, Expr<CDSString>(), Expr<CDSPrefixedName>());
        var aspectBinding = Seq(Expr<CDSPrefixedName>(), "=", ">", aspectValue);
        var bindAspect = Seq("BIND", "ASPECT", Expr<CDSName>(), "(", aspectBinding, StarPrio(Seq(",", aspectBinding)), ")", OptPrio(Seq("AS", Expr<CDSName>())));

        var extendView = Seq(
          Star(Expr<CDSAnnotation>()),
          Str("EXTEND VIEW"), Opt(Str("ENTITY")), Expr<CDSName>(), Str("WITH"), Opt(Expr<CDSName>()),
          Star(redefineAssoc),
          Star(AltPrio(Expr<CDSAssociation>(), Expr<CDSComposition>())),
          StarPrio(bindAspect),
          AltPrio(parenUnionBody, elementNested, valueNested),
          unionSuffix,
          Opt(";")
        );

        var field = Seq(Star(Expr<CDSAnnotation>()), OptPrio(Str("KEY")), Expr<CDSName>(), ":", Expr<CDSType>(), ";");
        var assocOrComp = Seq(Star(Expr<CDSAnnotation>()), Expr<CDSName>(), ":", Alt(Expr<CDSComposition>(), Expr<CDSAssociation>()), ";");
        var entityBody = Seq("{", Plus(Alt(field, assocOrComp)), "}");
        var extendAbstractOrCustom = Seq(
          Star(Expr<CDSAnnotation>()),
          "EXTEND",
          Alt("ABSTRACT", "CUSTOM"),
          "ENTITY",
          Expr<CDSName>(),
          Opt(Expr<CDSWithParameters>()),
          "WITH",
          entityBody,
          Opt(";")
        );

        return Alt(extendAbstractOrCustom, extendView);
    }
}
