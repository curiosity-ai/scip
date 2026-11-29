// Ported from abaplint packages/core/src/bdef/expressions/bdef_association_body.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "{ create ( features : instance ); with draft; link action linkManager; }" */
public class BDEFAssociationBody : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var create = Seq(OptPrio("INTERNAL"), "CREATE", OptPrio(Expr<BDEFOptions>()), AltPrio(";", Expr<BDEFDefaultFunction>()));
        var withh = Seq("WITH", AltPrio("DRAFT", "DEPENDENT DRAFT", "CASCADING DELETE"), ";");
        var link = Seq(AltPrio("LINK", "UNLINK"), "ACTION", Expr<BDEFName>(), ";");
        var inverse = Seq("INVERSE FUNCTION", Expr<BDEFName>(), ";");
        var item = AltPrio(create, withh, link, inverse, ";");
        return Seq("{", StarPrio(item), "}");
    }
}
