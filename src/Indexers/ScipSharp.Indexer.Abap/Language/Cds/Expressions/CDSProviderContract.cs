// Ported from abaplint packages/core/src/cds/expressions/cds_provider_contract.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSProviderContract : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        return Seq("PROVIDER CONTRACT",
                   Alt("TRANSACTIONAL_QUERY", "TRANSACTIONAL_INTERFACE", "ANALYTICAL_QUERY", "SQL_QUERY", "STRUCTURED_QUERY"));
    }
}
