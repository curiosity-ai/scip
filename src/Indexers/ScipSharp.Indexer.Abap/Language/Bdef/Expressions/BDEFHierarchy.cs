// Ported from abaplint packages/core/src/bdef/expressions/bdef_hierarchy.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "instance hierarchy /DMO/I_EmployeeHN { managed reorder action changeNextSibling; ascending association _Manager; }" */
public class BDEFHierarchy : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var action = Seq(OptPrio("MANAGED"), AltPrio("REORDER", "COPY"), "ACTION", Expr<BDEFName>(), ";");
        var association = Seq(AltPrio("ASCENDING", "DESCENDING"), "ASSOCIATION", Expr<BDEFName>(), AltPrio(";", Expr<BDEFAssociationBody>()));
        var item = AltPrio(action, association, Expr<BDEFField>(), ";");

        return Seq("INSTANCE HIERARCHY", Expr<BDEFName>(), "{", StarPrio(item), "}");
    }
}
