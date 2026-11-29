// Ported from abaplint packages/core/src/cds/expressions/cds_annotation_simple.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSAnnotationSimple : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var ident = Regex(@"^[\w_]+$");
        // #(expr) where expr can be: identifier, dotted path, string, or concatenation with +
        var funcCall = Seq(ident, "(", AltPrio(Expr<CDSString>(), Expr<CDSPrefixedName>(), ident), ")");
        var hashArg = AltPrio(Expr<CDSString>(), funcCall, Expr<CDSPrefixedName>(), ident);
        var hashExpr = Seq(hashArg, StarPrio(Seq("+", hashArg)));

        var value = AltPrio(Expr<CDSString>(),
                              "true",
                              "false",
                              "null",
                              Seq("-", Regex(@"^\d+$"), ".", Regex(@"^\d+[eE]$"), AltPrio("+", "-"), Regex(@"^\d+$")),
                              Seq(Regex(@"^\d+$"), ".", Regex(@"^\d+[eE]$"), AltPrio("+", "-"), Regex(@"^\d+$")),
                              Seq("-", Regex(@"^\d+$"), ".", Regex(@"^\d+$")),
                              Seq("-", Regex(@"^\d+$")),
                              Seq(Regex(@"^\d+$"), ".", Regex(@"^\d+$")),
                              Regex(@"^\d+$"),
                              Seq("#", "(", hashExpr, ")"),
                              Regex(@"^#[\w_]+$"));

        return value;
    }
}
