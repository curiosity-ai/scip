// Ported from abaplint packages/core/src/bdef/bdef_parser.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Statements;
using Expressions = ScipSharp.Indexer.Abap.Bdef.Expressions;

namespace ScipSharp.Indexer.Abap.Bdef;

public class BDEFParser
{
    public ExpressionNode? Parse(IFile? file)
    {
        if (file == null)
        {
            return null;
        }

        // BDEF has the same comments, strings and delimiters as CDS
        var tokens = this.RemovePragmas(CDSLexer.Run(file).Where(t => t is not Comment).ToList());
        // Not in abaplint: very large inputs are not parsed, see CDSParser.MaxTokens
        if (tokens.Count > CDSParser.MaxTokens)
        {
            return null;
        }

        var res = Combi.Run(Combi.Expr<Expressions.BDEFDefinition>(), tokens, Versions.DefaultRelease);
        if (res == null || res.Count == 0 || res[0] is not ExpressionNode node)
        {
            return null;
        }
        return node;
    }

    /** pragmas can occur in many places, eg. "##NOT_ASSIGNED_TO_DETACT" or "##UNMAPPED_FIELD[SingletonID]" */
    private List<AbstractToken> RemovePragmas(List<AbstractToken> tokens)
    {
        var ret = new List<AbstractToken>();
        for (var i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].GetStr().StartsWith("##", StringComparison.Ordinal) == false)
            {
                ret.Add(tokens[i]);
                continue;
            }
            if (i + 1 < tokens.Count && tokens[i + 1].GetStr() == "[")
            {
                while (i < tokens.Count - 1 && tokens[i].GetStr() != "]")
                {
                    i++;
                }
            }
        }
        return ret;
    }
}
