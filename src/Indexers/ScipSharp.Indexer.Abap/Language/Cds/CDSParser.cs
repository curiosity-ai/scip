// Ported from abaplint packages/core/src/cds/cds_parser.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Statements;
using Expressions = ScipSharp.Indexer.Abap.Cds.Expressions;

namespace ScipSharp.Indexer.Abap.Cds;

// todo: the names of the ABAP + CDS + DDL expressions might overlap, if overlapping the singleton will fail

public class CDSParser
{
    /// <summary>
    /// Not in abaplint: the combinators keep every partial match alive, a definition with very many tokens can take long
    /// and lots of memory. Larger definitions are reported as not parsable (null), as for any other parser error.
    /// </summary>
    public const int MaxTokens = 50_000;

    public ExpressionNode? Parse(IFile? file)
    {
        if (file == null)
        {
            return null;
        }

        var tokens = CDSLexer.Run(file).Where(t => t is not Comment).ToList();
        return Parse(tokens);
    }

    public ExpressionNode? Parse(IReadOnlyList<AbstractToken> tokens)
    {
        if (tokens.Count > MaxTokens)
        {
            return null;
        }

        IStatementRunnable[] definitions =
        [
            Combi.Expr<Expressions.CDSDefineView>(),
            Combi.Expr<Expressions.CDSDefineAbstract>(),
            Combi.Expr<Expressions.CDSDefineProjection>(),
            Combi.Expr<Expressions.CDSAnnotate>(),
            Combi.Expr<Expressions.CDSDefineCustom>(),
            Combi.Expr<Expressions.CDSDefineTableFunction>(),
            Combi.Expr<Expressions.CDSExtendView>(),
            Combi.Expr<Expressions.CDSDefineHierarchy>(),
            Combi.Expr<Expressions.CDSDefineExternalEntity>(),
            Combi.Expr<Expressions.CDSDefineTableEntity>(),
        ];

        foreach (var definition in definitions)
        {
            var res = Combi.Run(definition, tokens, Versions.DefaultRelease);
            if (res != null && res.Count > 0 && res[0] is ExpressionNode node)
            {
                return node;
            }
        }
        return null;
    }
}
