// Ported from abaplint packages/core/src/cds/expressions/cds_define_hierarchy.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSDefineHierarchy : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var field = Seq(Star(Expr<CDSAnnotation>()), OptPrio("KEY"), Expr<CDSPrefixedName>(), OptPrio(Expr<CDSAs>()));
        var sortDirection = AltPrio("ASCENDING", "DESCENDING");
        var siblingsOrderField = Seq(Expr<CDSPrefixedName>(), OptPrio(sortDirection));
        var siblingsOrder = Seq("SIBLINGS", "ORDER", "BY", siblingsOrderField, Star(Seq(",", siblingsOrderField)));

        var directory = Seq("DIRECTORY", Expr<CDSName>(), "FILTER", "BY", Expr<CDSCondition>());

        // DATE PERIOD: period from <field> to <field> [valid from :p to :p]
        var datePeriod = Seq(
          "PERIOD", "FROM", Expr<CDSName>(), "TO", Expr<CDSName>(),
          Opt(Seq("VALID", "FROM", AltPrio(Expr<CDSString>(), Expr<CDSPrefixedName>()), "TO", AltPrio(Expr<CDSString>(), Expr<CDSPrefixedName>())))
        );

        var depthValue = AltPrio(Expr<CDSString>(), Expr<CDSInteger>(), Expr<CDSPrefixedName>());
        var loadMode = AltPrio("BULK", "INCREMENTAL", Expr<CDSPrefixedName>());

        var hierarchyBody = Seq(
          "SOURCE", Expr<CDSName>(), Opt(Expr<CDSParametersSelect>()),
          "CHILD", "TO", "PARENT", "ASSOCIATION", Expr<CDSName>(),
          Opt(AltPrio(
            Seq(Opt(directory), datePeriod, Opt(directory)),
            Seq(datePeriod, Opt(directory)),
            directory
          )),
          Opt(Seq("START", "WHERE", Expr<CDSCondition>())),
          Opt(siblingsOrder),
          Opt(Seq("DEPTH", depthValue)),
          Opt(Seq("NODETYPE", Expr<CDSName>())),
          Opt(Seq("LOAD", loadMode)),
          Opt(Seq("MULTIPLE", "PARENTS", AltPrio("NOT ALLOWED", "ALLOWED", Seq("LEAVES", OptPrio("ONLY"))))),
          Opt(Seq("ORPHANS", AltPrio("IGNORE", "ROOT", "ERROR"))),
          Opt(Seq("CYCLES", AltPrio("BREAKUP", "ERROR"))),
          Opt(Seq("GENERATE", "SPANTREE")),
          Opt(Seq("CACHE", AltPrio("ON", "OFF", "FORCE")))
        );

        return Seq(
          Star(Expr<CDSAnnotation>()),
          Opt("DEFINE"), "HIERARCHY", Expr<CDSName>(),
          Opt(Expr<CDSWithParameters>()),
          "AS", "PARENT", "CHILD", "HIERARCHY", "(", hierarchyBody, ")",
          "{", Seq(field, Star(Seq(",", field))), "}",
          Opt(";")
        );
    }
}
