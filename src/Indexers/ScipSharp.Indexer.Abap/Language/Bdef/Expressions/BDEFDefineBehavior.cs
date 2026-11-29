// Ported from abaplint packages/core/src/bdef/expressions/bdef_define_behavior.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** behavior of one entity, "define behavior for ZI_Travel alias Travel ... { ... }" */
public class BDEFDefineBehavior : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var fieldMapping = Seq(Expr<BDEFName>(), "=", Expr<BDEFName>());
        var lockMapping = Seq("(", fieldMapping, StarPrio(Seq(",", fieldMapping)), ")");

        var dependentBy = Seq("DEPENDENT", OptPrio(Seq("BY", Expr<BDEFName>())));
        var save = Seq(AltPrio("WITH ADDITIONAL SAVE", "WITH UNMANAGED SAVE"), OptPrio("AND CLEANUP"), OptPrio("WITH FULL DATA"));

        var option = AltPrio(
          Expr<BDEFAlias>(),
          Expr<BDEFImplementationIn>(),
          Seq("EXTERNAL", Expr<BDEFString>()),
          Seq("PERSISTENT TABLE", Expr<BDEFName>()),
          Seq("DRAFT TABLE", Expr<BDEFName>()),
          Seq("QUERY", Expr<BDEFName>()),
          Seq("LOCK", AltPrio(Seq("MASTER", OptPrio("UNMANAGED")), Seq(dependentBy, OptPrio(lockMapping)))),
          Seq("AUTHORIZATION", AltPrio(Seq("MASTER", Expr<BDEFOptions>()), dependentBy)),
          Seq(OptPrio("TOTAL"), "ETAG", AltPrio(Seq("MASTER", Expr<BDEFName>()), dependentBy, Expr<BDEFName>())),
          // eg. "( lock, authorization, etag ) dependent by _Travel"
          Seq(Expr<BDEFOptions>(), dependentBy),
          Seq(AltPrio("LATE", "EARLY"), "NUMBERING", OptPrio("IN PLACE")),
          save,
          "WITH CONTROL",
          "USE ETAG",
          Seq("USING", Expr<BDEFName>()),
          Seq("CHANGEDOCUMENTS", AltPrio(Seq("MASTER", OptPrio("UTC"), OptPrio(Expr<BDEFOptions>())), dependentBy)),
          "EXTENSIBLE");

        var item = AltPrio(
          Expr<BDEFUse>(),
          Expr<BDEFDetermineAction>(),
          Expr<BDEFOperation>(),
          Expr<BDEFAction>(),
          Expr<BDEFDetermination>(),
          Expr<BDEFField>(),
          Expr<BDEFAssociation>(),
          Expr<BDEFMapping>(),
          Expr<BDEFSideEffects>(),
          Expr<BDEFEvent>(),
          Expr<BDEFHierarchy>(),
          Expr<BDEFKey>(),
          Seq("CHANGEDOCUMENTS", Expr<BDEFOptions>(), ";"),
          ";");

        return Seq(
          AltPrio(Seq("DEFINE", OptPrio("ROOT"), "BEHAVIOR FOR"), "EXTEND BEHAVIOR FOR"),
          Expr<BDEFName>(),
          StarPrio(option),
          "{", StarPrio(item), "}",
          OptPrio(";"));
    }
}
