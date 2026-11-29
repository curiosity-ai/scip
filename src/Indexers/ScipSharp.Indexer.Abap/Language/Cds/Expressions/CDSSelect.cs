// Ported from abaplint packages/core/src/cds/expressions/cds_select.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSSelect : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fields = Seq(StopBefore1("FROM"), Star(Seq(Expr<CDSElement>(), ",")), Expr<CDSElement>());
        var distinct = Str("DISTINCT");
        var elementList = Seq(Expr<CDSElement>(), Star(Seq(",", Expr<CDSElement>())), Opt(","));
        var elements = Seq(Str("{"), AltPrio("*", elementList), Str("}"));

        var typedLiteralVal = Seq(Expr<CDSType>(), Expr<CDSString>());
        var aspectValue = AltPrio(typedLiteralVal, Expr<CDSString>(), Expr<CDSPrefixedName>());
        var aspectBinding = Seq(Expr<CDSPrefixedName>(), "=", ">", aspectValue);
        var bindAspect = Seq(
          "BIND", "ASPECT", Expr<CDSName>(),
          "(", aspectBinding, StarPrio(Seq(",", aspectBinding)), ")",
          OptPrio(Seq("AS", Expr<CDSName>()))
        );

        var parenSelect = Seq("(", Expr<CDSSelect>(), ")");
        var unionBranch = AltPrio(parenSelect, Expr<CDSSelect>());

        return Seq("SELECT",
                   OptPrio(distinct),
                   Opt(AltPrio("*", fields)),
                   "FROM",
                   Expr<CDSSource>(),
                   Star(Expr<CDSJoin>()),
                   Star(AltPrio(Expr<CDSComposition>(), Expr<CDSAssociation>())),
                   StarPrio(bindAspect),
                   Opt(elements),
                   OptPrio(Expr<CDSWhere>()),
                   OptPrio(Expr<CDSGroupBy>()),
                   OptPrio(Expr<CDSHaving>()),
                   OptPrio(AltPrio(
                     Seq("UNION", OptPrio("ALL"), unionBranch),
                     Seq("EXCEPT", unionBranch),
                     Seq("INTERSECT", unionBranch)
                   )));
    }
}
