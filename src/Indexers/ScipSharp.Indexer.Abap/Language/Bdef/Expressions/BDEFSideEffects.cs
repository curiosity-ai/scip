// Ported from abaplint packages/core/src/bdef/expressions/bdef_side_effects.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** eg. "side effects { field Price affects field TotalPrice, messages; }" */
public class BDEFSideEffects : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fieldList = Seq("(", Expr<BDEFName>(), StarPrio(Seq(",", Expr<BDEFName>())), ")");
        // eg. "field *", "field ( A, B )", "field _Item.*" or "field _Root.( A, B )"
        var field = Seq("FIELD", AltPrio(
          "*",
          fieldList,
          Seq(Expr<BDEFName>(), StarPrio(Seq(".", AltPrio("*", fieldList, Expr<BDEFName>()))))));

        var permission = AltPrio(
          Seq("ACTION", Expr<BDEFReference>()),
          field,
          Seq(AltPrio("CREATE", "UPDATE", "DELETE"), OptPrio(Expr<BDEFName>())));
        var permissions = Seq("PERMISSIONS", "(", permission, StarPrio(Seq(",", permission)), ")");

        var target = AltPrio(
          field,
          Seq("ENTITY", Expr<BDEFFieldPath>()),
          "MESSAGES",
          permissions,
          "$SELF");
        var targets = Seq(target, StarPrio(Seq(",", target)));

        var trigger = AltPrio(field, Seq("ENTITY", Expr<BDEFFieldPath>()), "$SELF");
        var triggers = Seq(trigger, StarPrio(Seq(",", trigger)));

        var source = AltPrio(
          field,
          Seq("ACTION", Expr<BDEFReference>()),
          Seq("DETERMINE ACTION", Expr<BDEFReference>(), "EXECUTED ON", triggers),
          Seq("ENTITY", Expr<BDEFFieldPath>()),
          Seq("EVENT", Expr<BDEFName>()),
          "$SELF");

        var recommendation = Seq("RECOMMENDATION FUNCTION", Expr<BDEFName>(), "EXECUTED ON", triggers, ";");

        var item = AltPrio(Seq(source, "AFFECTS", targets, ";"), recommendation, ";");

        return Seq("SIDE EFFECTS", "{", StarPrio(item), "}");
    }
}
