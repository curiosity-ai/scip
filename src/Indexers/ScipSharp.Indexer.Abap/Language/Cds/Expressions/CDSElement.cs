// Ported from abaplint packages/core/src/cds/expressions/cds_element.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSElement : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var redirected = Seq(": REDIRECTED TO", OptPrio(AltPrio("PARENT", "COMPOSITION CHILD")), Expr<CDSName>(), OptPrio(Expr<CDSParametersSelect>()));
        var colonThing = Seq(":", AltPrio(Expr<CDSType>(), Expr<CDSName>(), "LOCALIZED"));

        var extensionWildcard = Seq("$extension", ".", "*");
        var excludingNames = Seq(Expr<CDSName>(), StarPrio(Seq(",", Expr<CDSName>())));
        var excluding = Seq("EXCLUDING", "{", excludingNames, "}");
        var includeElement = Seq("INCLUDE", StopBefore1("AS", "KEY", "VIRTUAL", "}"), Expr<CDSPrefixedName>(),
                                   OptPrio(AltPrio(
                                     Seq("SIGNATURE ONLY", OptPrio(excluding)),
                                     Seq(excluding, OptPrio("SIGNATURE ONLY"))
                                   )));
        var typedVirtual = Seq("VIRTUAL", Expr<CDSName>(), ":", Expr<CDSType>());

        var pathSegment = Seq(".", AltPrio(Expr<CDSString>(), Expr<CDSName>(), "*"), OptPrio(AltPrio(Expr<CDSParametersSelect>(), Expr<CDSParameters>())));
        var funcWithPath = Seq(Expr<CDSFunction>(), PlusPrio(pathSegment));

        var body = AltPrio(extensionWildcard,
                             includeElement,
                             Expr<CDSArithmetics>(),
                             Expr<CDSAggregate>(),
                             Expr<CDSString>(),
                             Expr<CDSArithParen>(),
                             funcWithPath,
                             Expr<CDSFunction>(),
                             Expr<CDSCast>(),
                             Expr<CDSCase>(),
                             Seq("(", Expr<CDSCase>(), ")"),
                             Expr<CDSInteger>(),
                             Seq(Expr<CDSPrefixedName>(), OptPrio(Expr<CDSAs>()), OptPrio(AltPrio(redirected, colonThing))));

        var elementBody = AltPrio(typedVirtual, Seq(AltPrio("KEY", "VIRTUAL"), body), body);

        return Seq(StarPrio(Expr<CDSAnnotation>()), elementBody, OptPrio(Expr<CDSAs>()), StarPrio(Expr<CDSAnnotation>()));
    }
}
