// Ported from abaplint packages/core/src/bdef/expressions/bdef_implementation_type.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Bdef.Expressions;

/** first statement, eg. "managed with additional save implementation in class zbp_travel unique;" */
public class BDEFImplementationType : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var extension = Seq("EXTENSION", OptPrio(AltPrio(
          Seq("USING INTERFACE", Expr<BDEFName>()),
          Seq("FOR", AltPrio("PROJECTION", "INTERFACE")))));

        var type = AltPrio(
          "MANAGED", "UNMANAGED", "ABSTRACT", "PROJECTION", "INTERFACE", extension,
          // old syntax, eg. "implementation unmanaged;"
          Seq("IMPLEMENTATION", AltPrio("MANAGED", "UNMANAGED", "ABSTRACT", "PROJECTION")));

        var save = Seq(AltPrio("WITH ADDITIONAL SAVE", "WITH UNMANAGED SAVE"), OptPrio("AND CLEANUP"), OptPrio("WITH FULL DATA"));
        var option = AltPrio(Expr<BDEFImplementationIn>(), save);

        return Seq(type, StarPrio(option), ";");
    }
}
