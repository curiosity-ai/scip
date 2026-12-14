using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using ScipSharp;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.DotNet;

using Document = ScipSharp.Document;

/// <summary>
/// Creates SCIP <code>Document</code> based on provided symbols.
/// </summary>
internal sealed class ScipDocumentIndexer
{
    private readonly Document _doc;
    private readonly DotNetIndexOptions _options;
    private int _localCounter;
    private readonly Dictionary<ISymbol, ScipSymbol> _globals;
    private readonly Dictionary<ISymbol, ScipSymbol> _locals = new(SymbolEqualityComparer.Default);

    // Index-wide accounting shared across every document, used to populate
    // Index.external_symbols. `_externalSymbols` maps a SCIP symbol string to the
    // SymbolInformation we will emit for a referenced external-package symbol.
    // `_definedSymbols` is the set of symbols that already have an in-source definition;
    // it lets us avoid duplicating a symbol in external_symbols (relevant when
    // --allow-global-symbol-definitions assigns a real package name to a source symbol).
    private readonly Dictionary<string, SymbolInformation> _externalSymbols;
    private readonly HashSet<string> _definedSymbols;

    // A partial type is defined in several documents; each (symbol, related) pair is reported by one document only.
    private readonly Dictionary<(string Symbol, string Related), Document> _emittedRelationships;
    private readonly string _markdownCodeFenceLanguage;

    // Custom formatting options to render symbol documentation. Feel free to tweak these parameters.
    // The options were derived by multiple rounds of experimentation with the goal of striking a
    // balance between showing detailed/accurate information without using too verbose syntax.
    private readonly SymbolDisplayFormat _format = new(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.OmittedAsContaining,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameOnly,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters |
                         SymbolDisplayGenericsOptions.IncludeVariance |
                         SymbolDisplayGenericsOptions.IncludeTypeConstraints,
        memberOptions: SymbolDisplayMemberOptions.IncludeAccessibility |
                       SymbolDisplayMemberOptions.IncludeModifiers |
                       SymbolDisplayMemberOptions.IncludeParameters |
                       SymbolDisplayMemberOptions.IncludeRef |
                       SymbolDisplayMemberOptions.IncludeType |
                       SymbolDisplayMemberOptions.IncludeConstantValue |
                       SymbolDisplayMemberOptions.IncludeContainingType |
                       SymbolDisplayMemberOptions.IncludeExplicitInterface,
        delegateStyle: SymbolDisplayDelegateStyle.NameAndSignature,
        extensionMethodStyle: SymbolDisplayExtensionMethodStyle.InstanceMethod,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType |
                          SymbolDisplayParameterOptions.IncludeName |
                          SymbolDisplayParameterOptions.IncludeDefaultValue |
                          SymbolDisplayParameterOptions.IncludeExtensionThis |
                          SymbolDisplayParameterOptions.IncludeOptionalBrackets |
                          SymbolDisplayParameterOptions.IncludeParamsRefOut,
        propertyStyle: SymbolDisplayPropertyStyle.ShowReadWriteDescriptor,
        localOptions: SymbolDisplayLocalOptions.IncludeType |
                      SymbolDisplayLocalOptions.IncludeRef |
                      SymbolDisplayLocalOptions.IncludeConstantValue,
        kindOptions: SymbolDisplayKindOptions.IncludeTypeKeyword |
                     SymbolDisplayKindOptions.IncludeMemberKeyword |
                     SymbolDisplayKindOptions.IncludeNamespaceKeyword,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.AllowDefaultLiteral |
                              SymbolDisplayMiscellaneousOptions.UseSpecialTypes |
                              SymbolDisplayMiscellaneousOptions.UseAsterisksInMultiDimensionalArrays |
                              SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier |
                              SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers
    );

    public ScipDocumentIndexer(
        Document doc,
        DotNetIndexOptions options,
        Dictionary<ISymbol, ScipSymbol> globals,
        Dictionary<string, SymbolInformation> externalSymbols,
        HashSet<string> definedSymbols,
        Dictionary<(string Symbol, string Related), Document>? emittedRelationships = null,
        string? codeLanguage = null)
    {
        _emittedRelationships = emittedRelationships ?? [];
        _doc = doc;
        _options = options;
        _globals = globals;
        _externalSymbols = externalSymbols;
        _definedSymbols = definedSymbols;
        _markdownCodeFenceLanguage = (codeLanguage ?? _doc.Language) == "C#" ? "cs" : "vb";
    }

    private ScipSymbol CreateScipSymbol(ISymbol? sym)
    {
        if (sym == null)
        {
            return ScipSymbol.Empty;
        }

        var fromCache = _globals.GetValueOrDefault(sym, ScipSymbol.Empty);
        if (fromCache != ScipSymbol.Empty)
        {
            return fromCache;
        }

        if (IsLocalSymbol(sym))
        {
            return CreateLocalScipSymbol(sym);
        }

        var owner = sym.Kind == SymbolKind.Namespace
            ? CreateScipPackageSymbol(sym)
            : CreateScipSymbol(sym.ContainingSymbol);
        if (owner == ScipSymbol.Empty)
        {
            return ScipSymbol.Empty;
        }

        if (owner.IsLocal())
        {
            return CreateLocalScipSymbol(sym);
        }

        if (sym is INamespaceSymbol { IsGlobalNamespace: true })
        {
            // The global namespace has an empty name, which is not a valid descriptor: members of the global
            // namespace hang directly off the package.
            _globals.TryAdd(sym, owner);
            return owner;
        }

        var result = ScipSymbol.Global(owner, new SymbolDescriptor
        {
            Name = sym.Name,
            Suffix = SymbolSuffix(sym),
            Disambiguator = MethodDisambiguator(sym)
        });
        _globals.TryAdd(sym, result);
        return result;
    }

    private ScipSymbol CreateLocalScipSymbol(ISymbol sym)
    {
        var local = _locals.GetValueOrDefault(sym, ScipSymbol.Empty);
        if (local != ScipSymbol.Empty)
        {
            return local;
        }

        var localResult = ScipSymbol.Local(_localCounter++);
        _locals.TryAdd(sym, localResult);
        return localResult;
    }

    private ScipSymbol CreateScipPackageSymbol(ISymbol sym)
    {
        if (sym.ContainingAssembly == null)
        {
            return ScipSymbol.IndexLocalPackage;
        }

        if (!_options.AllowGlobalSymbolDefinitions && sym.Locations.Any(location => location.IsInSource))
        {
            // Emit index-local symbols to avoid exporting public symbols into the global scope (all repos in the world).
            // We have no guarantee that a random csproj file from any random repository is publishing to NuGet.
            // Use the command-line flag --allow-global-symbol-definitions to disable this behavior.
            return ScipSymbol.IndexLocalPackage;
        }

        return ScipSymbol.Package(
            sym.ContainingAssembly.Identity.Name,
            sym.ContainingAssembly.Identity.Version.ToString());
    }

    private SymbolDescriptor.Types.Suffix SymbolSuffix(ISymbol sym)
    {
        switch (sym.Kind)
        {
            case SymbolKind.Namespace:
                return SymbolDescriptor.Types.Suffix.Namespace;
            case SymbolKind.NamedType:
            case SymbolKind.FunctionPointerType:
            case SymbolKind.ErrorType:
            case SymbolKind.PointerType:
            case SymbolKind.ArrayType:
            case SymbolKind.DynamicType:
            case SymbolKind.Alias:
            case SymbolKind.Event:
                return SymbolDescriptor.Types.Suffix.Type;
            case SymbolKind.Property:
            case SymbolKind.Field:
            case SymbolKind.Assembly:
            case SymbolKind.Label:
            case SymbolKind.NetModule:
            case SymbolKind.RangeVariable:
            case SymbolKind.Preprocessing:
            case SymbolKind.Discard:
                return SymbolDescriptor.Types.Suffix.Term;
            case SymbolKind.Method:
                return SymbolDescriptor.Types.Suffix.Method;
            case SymbolKind.Parameter:
                return SymbolDescriptor.Types.Suffix.Parameter;
            case SymbolKind.TypeParameter:
                return SymbolDescriptor.Types.Suffix.TypeParameter;
            case SymbolKind.Local:
                return SymbolDescriptor.Types.Suffix.Local;
            default:
                _options.Progress.Message($"warning: unknown symbol kind {sym.Kind}");
                return SymbolDescriptor.Types.Suffix.Meta;
        }
    }

    // SymbolInformation.Kind from the Roslyn symbol; anything not listed stays UnspecifiedKind.
    private static Kind ScipKind(ISymbol sym) => sym switch
    {
        INamedTypeSymbol { TypeKind: TypeKind.Class } => Kind.Class,
        INamedTypeSymbol { TypeKind: TypeKind.Interface } => Kind.Interface,
        INamedTypeSymbol { TypeKind: TypeKind.Struct } => Kind.Struct,
        INamedTypeSymbol { TypeKind: TypeKind.Enum } => Kind.Enum,
        INamedTypeSymbol { TypeKind: TypeKind.Delegate } => Kind.Delegate,
        INamedTypeSymbol { TypeKind: TypeKind.Module } => Kind.Module,
        IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor } => Kind.Constructor,
        IMethodSymbol { MethodKind: MethodKind.Ordinary, IsStatic: true } => Kind.StaticMethod,
        IMethodSymbol { MethodKind: MethodKind.Ordinary } => Kind.Method,
        IPropertySymbol { IsIndexer: false, IsStatic: true } => Kind.StaticProperty,
        IPropertySymbol { IsIndexer: false } => Kind.Property,
        IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => Kind.EnumMember,
        IFieldSymbol { IsConst: true } => Kind.Constant,
        IFieldSymbol { IsStatic: true } => Kind.StaticField,
        IFieldSymbol => Kind.Field,
        IEventSymbol { IsStatic: true } => Kind.StaticEvent,
        IEventSymbol => Kind.Event,
        _ => Kind.UnspecifiedKind,
    };

    private static string MethodDisambiguator(ISymbol sym)
    {
        if (sym is not IMethodSymbol method)
        {
            return "";
        }

        // Type members are declarations, not constructed or reduced call-site symbols.
        // Compare declarations so different extension overloads keep distinct identities.
        method = (method.ReducedFrom ?? method).OriginalDefinition;
        var overloadCount = 0;
        foreach (var member in method.ContainingType.GetMembers())
        {
            if (member.Equals(method, SymbolEqualityComparer.Default))
            {
                return overloadCount == 0 ? "" : $"+{overloadCount}";
            }

            if (member.Name.Equals(method.Name))
            {
                overloadCount++;
            }
        }

        return "";
    }

    private readonly string[] _isIgnoredRelationshipSymbol =
    {
        " System/Object#",
        " System/Enum#",
        " System/ValueType#",
    };

    // Returns true if this symbol should not be emitted as a SymbolInformation relationship symbol.
    // The reason we ignore these symbols is because they appear automatically for a large number of
    // symbols putting pressure on our backend to index the inverted index. It's not particularly useful anyways
    // to query all the implementations of something like System/Object#.
    private bool IsIgnoredRelationshipSymbol(string symbol) =>
        _isIgnoredRelationshipSymbol.Any(symbol.EndsWith);

    /// <summary>The SCIP symbol of a Roslyn symbol (empty when it has none), as the occurrences of this document name it.</summary>
    public ScipSymbol SymbolFor(ISymbol symbol) => CreateScipSymbol(symbol);

    /// <summary>A fresh document-local symbol (for XAML names that generate no field).</summary>
    public ScipSymbol NewLocal() => ScipSymbol.Local(_localCounter++);

    /// <summary>Adds an occurrence of a symbol that has no Roslyn counterpart (XAML resource keys, unresolved framework types).</summary>
    public void AddOccurrence(string symbol, LinePosition start, LinePosition end, bool isDefinition)
    {
        var occurrence = new Occurrence { Symbol = symbol, SymbolRoles = isDefinition ? (int)SymbolRole.Definition : 0 };
        SetRange(occurrence, start, end);
        _doc.Occurrences.Add(occurrence);
    }

    /// <summary>Adds symbol information for a symbol defined by <see cref="AddOccurrence"/>.</summary>
    public void AddSymbolInformation(SymbolInformation info)
    {
        _definedSymbols.Add(info.Symbol);
        _doc.Symbols.Add(info);
    }

    /// <summary>
    /// Records an occurrence of <paramref name="symbol"/> at <paramref name="location"/>, with the upstream access bits
    /// <paramref name="access"/> and the <see cref="OccurrenceRole"/>s <paramref name="roles"/> of a reference.
    /// </summary>
    public void VisitOccurrence(ISymbol? symbol, Location location, bool isDefinition, int access = 0, OccurrenceRole roles = OccurrenceRole.UnspecifiedOccurrenceRole)
    {
        var span = location.GetMappedLineSpan();
        VisitOccurrence(symbol, span.StartLinePosition, span.EndLinePosition, isDefinition, access, roles);
    }

    /// <summary>Records an occurrence of <paramref name="symbol"/> at a range of this document; returns its SCIP symbol, or null.</summary>
    public string? VisitOccurrence(ISymbol? symbol, LinePosition start, LinePosition end, bool isDefinition, int access = 0, OccurrenceRole roles = OccurrenceRole.UnspecifiedOccurrenceRole)
    {
        if (symbol == null)
        {
            return null;
        }

        var symbolRole = access;
        if (isDefinition)
        {
            symbolRole = (int)SymbolRole.Definition;
            roles = OccurrenceRole.UnspecifiedOccurrenceRole;
        }

        var scip = CreateScipSymbol(symbol);
        var scipSymbol = scip.Value;
        if (!scip.HasDescriptors())
        {
            // `dynamic`, the global namespace, ...: nothing a SCIP symbol can name.
            return null;
        }

        var occurrence = new Occurrence
        {
            Symbol = scipSymbol,
            SymbolRoles = symbolRole,
            OccurrenceRoles = (int)roles,
        };
        _doc.Occurrences.Add(occurrence);
        SetRange(occurrence, start, end);

        if (!isDefinition)
        {
            // Supply dependency hover documentation even when the package is not indexed.
            if (scip.IsExternalPackageSymbol() && !_externalSymbols.ContainsKey(scipSymbol))
            {
                _externalSymbols[scipSymbol] = CreateExternalSymbolInformation(symbol, scipSymbol);
            }

            return scipSymbol;
        }

        // Emit SymbolInformation for this definition occurrence.
        _definedSymbols.Add(scipSymbol);
        var info = new SymbolInformation { Symbol = scipSymbol, Kind = ScipKind(symbol) };
        _doc.Symbols.Add(info);

        var symbolSignature = symbol.ToDisplayString(_format);
        if (symbolSignature.Length > 0)
        {
            info.Documentation.Add($"```{_markdownCodeFenceLanguage}\n{symbolSignature}\n```");
        }

        var symbolDocumentation = symbol.GetDocumentationCommentXml();
        if (symbolDocumentation?.Length > 0)
        {
            info.Documentation.Add(symbolDocumentation);
        }

        switch (symbol)
        {
            case INamedTypeSymbol namedTypeSymbol:
                {
                    var baseType = namedTypeSymbol.BaseType;
                    while (baseType != null)
                    {
                        var baseTypeScip = CreateScipSymbol(baseType);
                        if (IsIgnoredRelationshipSymbol(baseTypeScip.Value))
                        {
                            break;
                        }

                        info.Relationships.Add(new Relationship
                        {
                            Symbol = baseTypeScip.Value,
                            IsImplementation = true
                        });
                        CollectExternalRelationship(baseType, baseTypeScip);
                        baseType = baseType.BaseType;
                    }

                    foreach (var interfaceSymbol in namedTypeSymbol.AllInterfaces)
                    {
                        var interfaceScip = CreateScipSymbol(interfaceSymbol);
                        if (IsIgnoredRelationshipSymbol(interfaceScip.Value))
                        {
                            continue;
                        }

                        info.Relationships.Add(new Relationship
                        {
                            Symbol = interfaceScip.Value,
                            IsImplementation = true
                        });
                        CollectExternalRelationship(interfaceSymbol, interfaceScip);
                    }

                    break;
                }
            case IMethodSymbol methodSymbol:
                {
                    var overriddenMethod = methodSymbol.OverriddenMethod;
                    while (overriddenMethod != null)
                    {
                        var overriddenScip = CreateScipSymbol(overriddenMethod);
                        info.Relationships.Add(new Relationship
                        {
                            Symbol = overriddenScip.Value,
                            IsImplementation = true,
                            IsReference = true
                        });
                        CollectExternalRelationship(overriddenMethod, overriddenScip);
                        overriddenMethod = overriddenMethod.OverriddenMethod;
                    }

                    foreach (var interfaceMethod in ScipDocumentIndexer.InterfaceImplementations(methodSymbol))
                    {
                        var interfaceMethodScip = CreateScipSymbol(interfaceMethod);
                        info.Relationships.Add(new Relationship
                        {
                            Symbol = interfaceMethodScip.Value,
                            IsImplementation = true,
                            IsReference = true
                        });
                        CollectExternalRelationship(interfaceMethod, interfaceMethodScip);
                    }

                    break;
                }
        }

        MergeDuplicateRelationships(info);
        return scipSymbol;
    }

    // A partial type is defined in several documents and would repeat the same relationships in each one,
    // which `scip lint` flags; keep them on the first document that reports them. Repeats within one
    // SymbolInformation (a record implementing IEquatable<T> for two T) are kept as upstream emits them.
    private void MergeDuplicateRelationships(SymbolInformation info)
    {
        for (var i = info.Relationships.Count - 1; i >= 0; i--)
        {
            var relationship = info.Relationships[i];
            if (relationship.Symbol.Length == 0
                || (!_emittedRelationships.TryAdd((info.Symbol, relationship.Symbol), _doc)
                    && !ReferenceEquals(_emittedRelationships[(info.Symbol, relationship.Symbol)], _doc)))
            {
                info.Relationships.RemoveAt(i);
            }
        }
    }

    // Include documentation for relationship targets that have no source occurrence,
    // such as the implicitly implemented IEquatable<T> on a record.
    private void CollectExternalRelationship(ISymbol related, ScipSymbol scip)
    {
        if (scip.IsExternalPackageSymbol() && !_externalSymbols.ContainsKey(scip.Value))
        {
            _externalSymbols[scip.Value] = CreateExternalSymbolInformation(related, scip.Value);
        }
    }

    // Builds the SymbolInformation emitted into Index.external_symbols for a referenced
    // external-package symbol. We intentionally emit only the symbol and its hover
    // documentation: unlike in-source definitions we do NOT walk base types / interfaces,
    // because doing so would recurse across the entire BCL type graph and generate an
    // unbounded number of additional external symbols.
    private SymbolInformation CreateExternalSymbolInformation(ISymbol symbol, string scipSymbol)
    {
        // All constructions share a SCIP identity. Describe the declaration, not the
        // first use's type arguments or reduced extension-method receiver.
        if (symbol is IMethodSymbol { ReducedFrom: { } reducedMethod })
        {
            symbol = reducedMethod;
        }
        symbol = symbol.OriginalDefinition;

        var info = new SymbolInformation { Symbol = scipSymbol };

        var symbolSignature = symbol.ToDisplayString(_format);
        if (symbolSignature.Length > 0)
        {
            info.Documentation.Add($"```{_markdownCodeFenceLanguage}\n{symbolSignature}\n```");
        }

        var symbolDocumentation = symbol.GetDocumentationCommentXml();
        if (symbolDocumentation?.Length > 0)
        {
            info.Documentation.Add(symbolDocumentation);
        }

        return info;
    }

    // Returns explicitly and implicitly implemented interface methods by the given symbol method.
    // The Roslyn API has a `ExplicitInterfaceImplementations` that does not return implicitly implemented
    // methods.
    private static IEnumerable<ISymbol> InterfaceImplementations(IMethodSymbol symbol)
    {
        foreach (var interfaceSymbol in symbol.ContainingType.AllInterfaces)
        {
            foreach (var interfaceMember in interfaceSymbol.GetMembers())
            {
                var implementation = symbol.ContainingType.FindImplementationForInterfaceMember(interfaceMember);
                if (implementation != null && symbol.Equals(implementation, SymbolEqualityComparer.Default))
                {
                    yield return interfaceMember;
                }
            }
        }
    }

    // Converts a Roslyn location into a SCIP typed range (single-line when possible).
    private static void SetRange(Occurrence occurrence, LinePosition start, LinePosition end)
    {
        if (start.Line == end.Line)
        {
            occurrence.SingleLineRange = new SingleLineRange
            {
                Line = start.Line,
                StartCharacter = start.Character,
                EndCharacter = end.Character,
            };
        }
        else
        {
            occurrence.MultiLineRange = new MultiLineRange
            {
                StartLine = start.Line,
                StartCharacter = start.Character,
                EndLine = end.Line,
                EndCharacter = end.Character,
            };
        }
    }

    private static bool IsLocalSymbol(ISymbol sym)
    {
        return sym.Kind == SymbolKind.Local ||
               sym.Kind == SymbolKind.RangeVariable ||
               sym.Kind == SymbolKind.TypeParameter ||
               sym is IMethodSymbol { MethodKind: MethodKind.LocalFunction } ||
               // Anonymous classes/methods have empty names and can not be accessed outside their file.
               // The "global namespace" (parent of all namespaces) also has an empty name and should not
               // be treated as a local variable.
               (sym.Name.Equals("") && sym.Kind != SymbolKind.Namespace);
    }
}
