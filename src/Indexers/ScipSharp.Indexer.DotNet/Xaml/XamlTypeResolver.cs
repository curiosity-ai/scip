using Microsoft.CodeAnalysis;

namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>
/// A type named in XAML: the Roslyn type when the compilation has it, otherwise a best-effort external SCIP symbol
/// (a framework type whose assembly is not referenced). <see cref="FullName"/> is the CLR name, for generated fields.
/// </summary>
internal sealed record XamlType(INamedTypeSymbol? Symbol, string? FallbackSymbol, string FullName)
{
    public static XamlType Of(INamedTypeSymbol symbol) =>
        new(symbol, null, symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", "", StringComparison.Ordinal));

    /// <summary>
    /// A best-effort symbol named the way <see cref="ScipDocumentIndexer"/> names a type of a referenced assembly: the
    /// assembly is the package (its version unknown, so <c>.</c>) and only the innermost namespace is a descriptor, as
    /// scip-dotnet does (<c>scip-dotnet nuget PresentationFramework . Controls/Button#</c>).
    /// </summary>
    public static XamlType Fallback(string assembly, string clrNamespace, string name)
    {
        var owner = ScipSymbol.Package(assembly, ".");
        var innermost = clrNamespace[(clrNamespace.LastIndexOf('.') + 1)..];
        if (innermost.Length > 0)
        {
            owner = ScipSymbol.Global(owner, new SymbolDescriptor { Name = innermost, Suffix = SymbolDescriptor.Types.Suffix.Namespace });
        }

        var symbol = ScipSymbol.Global(owner, new SymbolDescriptor { Name = name, Suffix = SymbolDescriptor.Types.Suffix.Type });
        return new XamlType(null, symbol.Value, clrNamespace.Length == 0 ? name : $"{clrNamespace}.{name}");
    }

    /// <summary>The best-effort symbol of a member of a fallback type (<c>Button#Content.</c>, or <c>Button#Click#</c> for an event).</summary>
    public string? FallbackMember(string name, bool isEvent) =>
        FallbackSymbol is null
            ? null
            : ScipSymbol.Global(FallbackSymbolOwner, new SymbolDescriptor
            {
                Name = name,
                // scip-dotnet gives events the type suffix.
                Suffix = isEvent ? SymbolDescriptor.Types.Suffix.Type : SymbolDescriptor.Types.Suffix.Term,
            }).Value;

    private ScipSymbol FallbackSymbolOwner => ScipSymbol.FromValue(FallbackSymbol!);
}

/// <summary>
/// Resolves XAML type names (<c>prefix:Name</c> against the in-scope <c>xmlns</c> declarations) to types of the project's
/// compilation: <c>clr-namespace:Ns;assembly=Asm</c> and <c>using:Ns</c> directly; any other URI through the
/// <c>XmlnsDefinitionAttribute</c>s of the compilation and its references (how WPF, MAUI, Avalonia and third-party control
/// libraries map URIs to namespaces); the framework URIs also through <see cref="XamlFrameworks"/>, which yields a
/// best-effort external symbol when the framework is not referenced.
/// </summary>
internal sealed class XamlTypeResolver(Compilation compilation)
{
    private readonly Dictionary<(string Uri, string Name, XamlDialect Dialect), XamlType?> _cache = [];
    private readonly Dictionary<(INamedTypeSymbol, string), ISymbol?> _members = [];
    private Dictionary<string, List<(string Namespace, string? Assembly)>>? _xmlnsDefinitions;

    public Compilation Compilation => compilation;

    /// <summary>The URI → CLR namespace mappings declared by <c>[assembly: XmlnsDefinition(uri, ns)]</c> in the compilation and its references.</summary>
    public IReadOnlyDictionary<string, List<(string Namespace, string? Assembly)>> XmlnsDefinitions => _xmlnsDefinitions ??= ReadXmlnsDefinitions();

    private Dictionary<string, List<(string Namespace, string? Assembly)>> ReadXmlnsDefinitions()
    {
        var result = new Dictionary<string, List<(string, string?)>>(StringComparer.Ordinal);
        IEnumerable<IAssemblySymbol> assemblies = [compilation.Assembly, .. compilation.SourceModule.ReferencedAssemblySymbols];
        foreach (var assembly in assemblies)
        {
            foreach (var attribute in assembly.GetAttributes())
            {
                if (attribute.AttributeClass?.Name != "XmlnsDefinitionAttribute"
                    || attribute.ConstructorArguments.Length < 2
                    || attribute.ConstructorArguments[0].Value is not string uri
                    || attribute.ConstructorArguments[1].Value is not string clrNamespace)
                {
                    continue;
                }

                string? assemblyName = assembly.Identity.Name;
                foreach (var named in attribute.NamedArguments)
                {
                    if (named.Key == "AssemblyName" && named.Value.Value is string name)
                    {
                        assemblyName = name;
                    }
                }

                if (!result.TryGetValue(uri, out var list))
                {
                    result[uri] = list = [];
                }

                if (!list.Contains((clrNamespace, assemblyName)))
                {
                    list.Add((clrNamespace, assemblyName));
                }
            }
        }

        return result;
    }

    /// <summary>The framework flavour the compilation itself references, if any.</summary>
    public XamlDialect? ReferencedDialect()
    {
        if (FindType("Microsoft.UI.Xaml.Controls.Button", null) is not null) return XamlDialect.WinUI;
        if (FindType("Windows.UI.Xaml.Controls.Button", null) is not null) return XamlDialect.Uwp;
        if (FindType("System.Windows.Controls.Button", null) is not null) return XamlDialect.Wpf;
        if (FindType("Microsoft.Maui.Controls.Button", null) is not null) return XamlDialect.Maui;
        if (FindType("Avalonia.Controls.Button", null) is not null) return XamlDialect.Avalonia;
        return null;
    }

    /// <summary>A type by CLR full name, preferring the given assembly, then source, then the first reference that has it.</summary>
    public INamedTypeSymbol? FindType(string fullName, string? assembly)
    {
        var candidates = compilation.GetTypesByMetadataName(fullName);
        if (candidates.Length == 0)
        {
            return null;
        }

        if (assembly is not null)
        {
            foreach (var candidate in candidates)
            {
                if (string.Equals(candidate.ContainingAssembly?.Identity.Name, assembly, StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }
        }

        foreach (var candidate in candidates)
        {
            if (SymbolEqualityComparer.Default.Equals(candidate.ContainingAssembly, compilation.Assembly))
            {
                return candidate;
            }
        }

        return candidates[0];
    }

    /// <summary>Resolves the XAML type <paramref name="name"/> in the XAML namespace <paramref name="uri"/>.</summary>
    public XamlType? Resolve(string uri, string name, XamlDialect dialect, bool fallback = true)
    {
        if (name.Length == 0 || !XamlDocument.IsNameStart(name[0]))
        {
            return null;
        }

        var key = (uri, name, dialect);
        if (_cache.TryGetValue(key, out var cached))
        {
            return fallback || cached?.Symbol is not null ? cached : null;
        }

        var result = ResolveUncached(uri, name, dialect);
        _cache[key] = result;
        return fallback || result?.Symbol is not null ? result : null;
    }

    private XamlType? ResolveUncached(string uri, string name, XamlDialect dialect)
    {
        if (uri.StartsWith("clr-namespace:", StringComparison.Ordinal))
        {
            string? assembly = null;
            var parts = uri["clr-namespace:".Length..].Split(';');
            var clrNamespace = parts[0].Trim();
            foreach (var part in parts.Skip(1))
            {
                var eq = part.IndexOf('=');
                if (eq > 0 && part[..eq].Trim().Equals("assembly", StringComparison.OrdinalIgnoreCase))
                {
                    assembly = part[(eq + 1)..].Trim();
                }
            }

            if (FindType(Qualify(clrNamespace, name), assembly) is { } found)
            {
                return XamlType.Of(found);
            }

            // A type of an assembly that is not referenced (not restored): name it in that package.
            return assembly is { Length: > 0 } && !string.Equals(assembly, compilation.AssemblyName, StringComparison.OrdinalIgnoreCase)
                ? XamlType.Fallback(assembly, clrNamespace, name)
                : null;
        }

        if (uri.StartsWith("using:", StringComparison.Ordinal))
        {
            return FindType(Qualify(uri["using:".Length..].Trim(), name), null) is { } found ? XamlType.Of(found) : null;
        }

        if (XmlnsDefinitions.TryGetValue(uri, out var definitions))
        {
            foreach (var (clrNamespace, assembly) in definitions)
            {
                if (FindType(Qualify(clrNamespace, name), assembly) is { } found)
                {
                    return XamlType.Of(found);
                }
            }
        }

        var table = XamlFrameworks.Table(uri, dialect);
        foreach (var entry in table)
        {
            if (FindType(Qualify(entry.Namespace, name), entry.Assembly) is { } found)
            {
                return XamlType.Of(found);
            }
        }

        // The framework is referenced but has no such type: do not invent one.
        if (definitions is { Count: > 0 })
        {
            return null;
        }

        return XamlFrameworks.Guess(uri, dialect, name) is { } guess ? XamlType.Fallback(guess.Assembly, guess.Namespace, name) : null;
    }

    private static string Qualify(string clrNamespace, string name) => clrNamespace.Length == 0 ? name : $"{clrNamespace}.{name}";

    /// <summary>A property, event or field named <paramref name="name"/> on the type or its bases (interfaces for an interface).</summary>
    public ISymbol? FindMember(INamedTypeSymbol type, string name)
    {
        if (_members.TryGetValue((type, name), out var cached))
        {
            return cached;
        }

        ISymbol? result = null;
        foreach (var candidate in TypeAndBases(type))
        {
            foreach (var member in candidate.GetMembers(name))
            {
                if (member is IPropertySymbol { IsIndexer: false } or IEventSymbol or IFieldSymbol)
                {
                    result = member;
                    break;
                }
            }

            if (result is not null)
            {
                break;
            }
        }

        _members[(type, name)] = result;
        return result;
    }

    /// <summary>A method named <paramref name="name"/> on the type or its bases (event handlers, x:Bind functions).</summary>
    public static IMethodSymbol? FindMethod(INamedTypeSymbol type, string name)
    {
        foreach (var candidate in TypeAndBases(type))
        {
            foreach (var member in candidate.GetMembers(name))
            {
                if (member is IMethodSymbol { MethodKind: MethodKind.Ordinary } method)
                {
                    return method;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// An attached property or event <c>Owner.Name</c>: a CLR property/event of that name, else the static
    /// <c>NameProperty</c>/<c>NameEvent</c> field (WPF, MAUI and Avalonia all declare one), else the <c>SetName</c> accessor.
    /// </summary>
    public ISymbol? FindAttachedMember(INamedTypeSymbol owner, string name)
    {
        if (FindMember(owner, name) is { } member and not IFieldSymbol)
        {
            return member;
        }

        if (FindMember(owner, name + "Property") is IFieldSymbol { IsStatic: true } property)
        {
            return property;
        }

        if (FindMember(owner, name + "Event") is IFieldSymbol { IsStatic: true } routedEvent)
        {
            return routedEvent;
        }

        return FindMethod(owner, "Set" + name) ?? FindMember(owner, name);
    }

    private static IEnumerable<INamedTypeSymbol> TypeAndBases(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            yield return current;
        }

        if (type.TypeKind == TypeKind.Interface)
        {
            foreach (var @interface in type.AllInterfaces)
            {
                yield return @interface;
            }
        }
    }

    /// <summary>The type a member evaluates to, for walking a binding path.</summary>
    public static INamedTypeSymbol? MemberType(ISymbol member) => member switch
    {
        IPropertySymbol property => property.Type as INamedTypeSymbol,
        IFieldSymbol field => field.Type as INamedTypeSymbol,
        IMethodSymbol method => method.ReturnType as INamedTypeSymbol,
        _ => null,
    } is { TypeKind: not TypeKind.Error } type ? type : null;
}
