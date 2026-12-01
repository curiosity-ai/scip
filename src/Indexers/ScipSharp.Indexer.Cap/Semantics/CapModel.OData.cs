using ScipSharp.Indexer.Cap.Syntax;
using ScipSharp.Indexer.Cap.Vocabularies;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>An OData-side symbol (target object for its external <see cref="SymbolInformation"/>).</summary>
internal sealed record ODataTarget(Kind Kind, string Documentation);

/// <summary>The <c>scip-odata</c> symbol a CAP service definition is served as (and, for entities, the entity set).</summary>
internal sealed record ODataSymbolInfo(string Symbol, Kind Kind, string Documentation, string? EntitySet = null);

internal sealed partial class CapModel
{
    /// <summary>
    /// The symbol of the OData element that CAP serves for a service definition, in the UI5 indexer's scheme (schema
    /// namespace = service name, see README "OData mapping"): entity <c>CatalogService.Books</c> → entity type
    /// <c>scip-odata odata CatalogService . Books#</c> and set <c>… EntityContainer#Books.</c>; nested names are joined
    /// with <c>_</c> (<c>Books.texts</c> → <c>Books_texts</c>); types → complex types; unbound and bound actions →
    /// <c>… submitOrder().</c>; direct elements and bound actions of service entities → <c>… Books#title.</c>.
    /// Elements inherited unchanged from a projected entity keep the CAP symbol of their declaration and have no
    /// OData symbol of their own.
    /// </summary>
    public ODataSymbolInfo? ODataSymbol(object target)
    {
        switch (target)
        {
            case Def d when ServiceFor(d) is { } service && d != service && d.FullName.Length > service.FullName.Length + 1:
            {
                var name = ODataName(d, service);
                return d.Kind switch
                {
                    DefinitionKind.Entity => new ODataSymbolInfo(
                        ODataSymbols.Type(service.FullName, name), Kind.Class, $"Entity type `{service.FullName}.{name}` of the OData service",
                        ODataSymbols.Member(service.FullName, "EntityContainer", name)),
                    DefinitionKind.Type or DefinitionKind.Aspect => new ODataSymbolInfo(ODataSymbols.Type(service.FullName, name), Kind.Struct, $"Type `{service.FullName}.{name}` of the OData service"),
                    DefinitionKind.Action or DefinitionKind.Function => new ODataSymbolInfo(ODataSymbols.Operation(service.FullName, name), Kind.Method, $"Operation `{service.FullName}.{name}` of the OData service"),
                    _ => null,
                };
            }

            case Member { Parent: null, IsPhantom: false } m when m.Owner.Kind == DefinitionKind.Entity && ServiceFor(m.Owner) is { } service && m.Owner != service:
            {
                var owner = ODataName(m.Owner, service);
                return m.Kind switch
                {
                    MemberKind.Element => new ODataSymbolInfo(ODataSymbols.Member(service.FullName, owner, m.Name), Kind.Property, $"Property `{m.Name}` of `{service.FullName}.{owner}` in the OData service"),
                    MemberKind.Action or MemberKind.Function => new ODataSymbolInfo(ODataSymbols.Operation(service.FullName, m.Name), Kind.Method, $"Operation `{service.FullName}.{m.Name}` of the OData service"),
                    _ => null,
                };
            }

            default:
                return null;
        }
    }

    private static string ODataName(Def d, Def service) => d.FullName[(service.FullName.Length + 1)..].Replace('.', '_');

    /// <summary>The service a definition belongs to: its lexical parent chain, else (CSN, flat names) the longest service name prefix.</summary>
    private Def? ServiceFor(Def d)
    {
        if (ServiceOf(d) is { } service)
        {
            return service;
        }

        for (var dot = d.FullName.LastIndexOf('.'); dot > 0; dot = d.FullName.LastIndexOf('.', dot - 1))
        {
            if (Defs.TryGetValue(d.FullName[..dot], out var prefix) && prefix.Kind == DefinitionKind.Service)
            {
                return prefix;
            }
        }

        return null;
    }
}
