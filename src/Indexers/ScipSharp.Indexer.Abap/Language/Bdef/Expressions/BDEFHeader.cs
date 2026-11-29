// Ported from abaplint packages/core/src/bdef/expressions/bdef_header.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** header statements following the implementation type, eg. "strict ( 2 );" or "with draft;" */
public class BDEFHeader : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var extensibleItem = Seq("WITH", PlusPrio(Regex(@"^\w+$")), ";");
        var extensible = Seq("EXTENSIBLE", OptPrio(Seq("{", StarPrio(extensibleItem), "}")), OptPrio(";"));

        return AltPrio(
          Seq("STRICT", OptPrio(Seq("(", Regex(@"^\d+$"), ")")), ";"),
          Seq("WITH DRAFT", ";"),
          Seq("USE DRAFT", OptPrio("AS DEPENDENT"), ";"),
          Seq(AltPrio("WITH", "USE"), "COLLABORATIVE DRAFT", ";"),
          Seq("WITH PRIVILEGED MODE", OptPrio(Seq("DISABLING", Expr<BDEFName>())), ";"),
          Seq("WITH MANAGED INSTANCE FILTER", ";"),
          Seq("WITH HIERARCHY", ";"),
          Seq("WITH CROSS ASSOCIATIONS", ";"),
          Seq("USE SIDE EFFECTS", ";"),
          Seq("USE RECOMMENDATIONS", ";"),
          Seq("FOREIGN ENTITY", Expr<BDEFName>(), OptPrio(Expr<BDEFAlias>()), ";"),
          Seq("SCALAR ENTITY", Expr<BDEFName>(), "FIELD", Expr<BDEFName>(), ";"),
          Seq("AUXILIARY CLASS", Expr<BDEFName>(), ";"),
          extensible);
    }
}
