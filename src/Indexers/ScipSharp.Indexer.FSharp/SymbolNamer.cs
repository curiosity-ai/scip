using System.Globalization;
using System.Text.RegularExpressions;
using global::FSharp.Compiler.Symbols;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.FSharp;

/// <summary>How an F# symbol is named in SCIP.</summary>
internal enum SymbolClass
{
    /// <summary>Nothing SCIP can name (a parameter use, a tuple type, an unresolved symbol): no occurrence.</summary>
    Skip,

    /// <summary>A <c>local N</c> symbol of its document.</summary>
    Local,

    /// <summary>A global <c>scip-dotnet</c> symbol.</summary>
    Global,
}

/// <summary>
/// Names F# symbols the way scip-dotnet names the members of the compiled assembly, so that F# and C# indexes agree
/// on every symbol both can see. See the README for the mapping of each F# construct.
/// </summary>
/// <remarks>
/// scip-dotnet's scheme (kept here as it is, quirks included): <c>scip-dotnet nuget &lt;assembly&gt; &lt;version&gt;</c>, then
/// the innermost namespace segment only (<c>System.Collections.Generic.List</c> is <c>Generic/List#</c>), then the
/// type and member names as Roslyn reports them for metadata: generic arity stripped, constructors <c>.ctor</c>,
/// indexers <c>this[]</c>, events with a type suffix, and <c>(+N)</c> for the N-th earlier member of the same name. Symbols
/// of the projects being indexed use the package <c>. .</c> (unless global definitions are allowed); namespaces always do,
/// as Roslyn's merged namespaces have no assembly.
/// </remarks>
internal sealed partial class SymbolNamer(Func<FSharpAssembly, bool> isSourceAssembly, Func<string, (string Name, string Version)?> sourcePackage)
{
    private const string Prefix = "scip-dotnet nuget ";
    public const string LocalPackage = Prefix + ". . ";

    private static readonly SymbolFormatter Formatter = SymbolFormatter.Verbose;

    private readonly Dictionary<FSharpSymbol, string?> _cache = [];
    private readonly Dictionary<FSharpEntity, Dictionary<string, List<FSharpMemberOrFunctionOrValue>>> _overloads = [];

    public static SymbolClass Classify(FSharpSymbol symbol)
    {
        try
        {
            return symbol switch
            {
                FSharpMemberOrFunctionOrValue m => m.IsModuleValueOrMember ? SymbolClass.Global : SymbolClass.Local,
                FSharpGenericParameter => SymbolClass.Local,
                FSharpField { IsAnonRecordField: true } => SymbolClass.Local,
                FSharpActivePatternCase c => c.Group.DeclaringEntity is null ? SymbolClass.Local : SymbolClass.Global,
                FSharpEntity or FSharpUnionCase or FSharpField => SymbolClass.Global,
                _ => SymbolClass.Skip,
            };
        }
        catch (Exception e) when (IsFcsFailure(e))
        {
            return SymbolClass.Skip;
        }
    }

    /// <summary>FCS throws on symbols of assemblies that are not referenced (and a few other broken states).</summary>
    internal static bool IsFcsFailure(Exception e) => e is InvalidOperationException or ArgumentException or KeyNotFoundException or NullReferenceException or IndexOutOfRangeException or NotSupportedException
                                                       || e.GetType().FullName?.StartsWith("FSharp.Compiler", StringComparison.Ordinal) == true
                                                       || e.GetType().FullName?.StartsWith("Microsoft.FSharp", StringComparison.Ordinal) == true;

    /// <summary>The global symbol of an F# symbol, or null when it has none (locals, unresolved or unnameable symbols).</summary>
    public string? Global(FSharpSymbol symbol)
    {
        if (_cache.TryGetValue(symbol, out var cached)) return cached;

        string? result;
        try
        {
            result = symbol switch
            {
                FSharpEntity e => Entity(e),
                FSharpMemberOrFunctionOrValue m => m.IsModuleValueOrMember ? Member(m) : null,
                FSharpUnionCase c => UnionCase(c),
                FSharpField f => Field(f),
                FSharpActivePatternCase c => ActivePatternCase(c),
                _ => null,
            };
        }
        catch (Exception e) when (IsFcsFailure(e))
        {
            if (FSharpProjectIndexer.Debug) Console.Error.WriteLine($"debug: cannot name {symbol}: {e}");
            result = null;
        }

        _cache[symbol] = result;
        return result;
    }

    /// <summary>The symbol of a case of an active pattern, below the pattern's function.</summary>
    public static string ActivePatternCase(string function, string caseName) => function + Descriptor(caseName, Suffix.Term);

    /// <summary>The symbol of a parameter of a method or function.</summary>
    public static string Parameter(string owner, string name) => owner + Formatter.FormatDescriptors([new SymbolDescriptor { Name = name, Suffix = Suffix.Parameter }]);

    private static string Descriptor(string name, Suffix suffix, string disambiguator = "") =>
        Formatter.FormatDescriptors([new SymbolDescriptor { Name = name, Suffix = suffix, Disambiguator = disambiguator }]);

    private static string PackageOf(string name, string version) =>
        Formatter.Format(new Symbol { Scheme = "scip-dotnet", Package = new Package { Manager = "nuget", Name = name, Version = version } });

    private string Package(FSharpAssembly assembly)
    {
        if (isSourceAssembly(assembly))
        {
            return sourcePackage(assembly.SimpleName) is { } package ? PackageOf(package.Name, package.Version) : LocalPackage;
        }

        return PackageOf(assembly.SimpleName, AssemblyVersion(assembly.QualifiedName));
    }

    [GeneratedRegex(@"Version=([0-9.]+)")]
    private static partial Regex VersionRegex();

    private static string AssemblyVersion(string qualifiedName) =>
        VersionRegex().Match(qualifiedName) is { Success: true } match ? match.Groups[1].Value : "0.0.0.0";

    [GeneratedRegex(@"`\d+$")]
    private static partial Regex ArityRegex();

    /// <summary>The metadata name without the generic arity suffix, as Roslyn's <c>ISymbol.Name</c>.</summary>
    private static string TypeName(string compiledName) => ArityRegex().Replace(compiledName, "");

    private static string LastSegment(string dotted) => dotted[(dotted.LastIndexOf('.') + 1)..];

    // ── types ──────────────────────────────────────────────────────────────

    private string? Entity(FSharpEntity entity)
    {
        if (entity.IsNamespace) return LocalPackage + Descriptor(entity.CompiledName, Suffix.Namespace);

        if (!isSourceAssembly(entity.Assembly))
        {
            // `string`, `int`, `list<'T>`: erased; the compiled code (and C#) sees the abbreviated type.
            if (entity.IsFSharpAbbreviation) return AbbreviatedEntity(entity) is { } target ? Global(target) : null;

            // `float<'u>`, `int<'u>`: measure-annotated abbreviations erase to the underlying .NET type.
            if (IsMeasureAnnotated(entity))
            {
                var erased = entity.AsType().ErasedType;
                return erased.HasTypeDefinition && !erased.TypeDefinition.Equals(entity) ? Global(erased.TypeDefinition) : null;
            }
        }

        if (entity.IsArrayType || entity.IsByRef || entity.IsProvidedAndErased) return null;

        return EntityOwner(entity) + Descriptor(TypeName(entity.CompiledName), Suffix.Type);
    }

    private static bool IsMeasureAnnotated(FSharpEntity entity) =>
        entity.Attributes.Any(a => a.AttributeType.CompiledName == "MeasureAnnotatedAbbreviationAttribute");

    private static FSharpEntity? AbbreviatedEntity(FSharpEntity entity)
    {
        var type = entity.AbbreviatedType;
        for (var i = 0; i < 32; i++)
        {
            if (type.IsAbbreviation)
            {
                type = type.AbbreviatedType;
                continue;
            }

            if (!type.HasTypeDefinition) return null;

            var definition = type.TypeDefinition;
            if (!definition.IsFSharpAbbreviation) return definition;

            type = definition.AbbreviatedType;
        }

        return null;
    }

    /// <summary>The enclosing type (nested types, module members) or the namespace of a type.</summary>
    private string EntityOwner(FSharpEntity entity)
    {
        if (entity.DeclaringEntity is { Value: { IsNamespace: false } declaring } && Global(declaring) is { } owner) return owner;

        var package = Package(entity.Assembly);
        var ns = entity.Namespace?.Value;
        return ns is { Length: > 0 } ? package + Descriptor(LastSegment(ns), Suffix.Namespace) : package;
    }

    // ── members ────────────────────────────────────────────────────────────

    /// <summary>The name and descriptor kind a member has in the compiled assembly.</summary>
    internal static (string Name, Suffix Suffix) CompiledShape(FSharpMemberOrFunctionOrValue m)
    {
        if (m.IsConstructor) return (m.CompiledName == ".cctor" ? ".cctor" : ".ctor", Suffix.Method);

        // An optional extension member is a static method of its module, named Type.Member (Type.get_Prop for a property).
        if (m.IsExtensionMember)
        {
            if (m.IsProperty)
            {
                if (m.HasGetterMethod) return (m.GetterMethod.CompiledName, Suffix.Method);
                if (m.HasSetterMethod) return (m.SetterMethod.CompiledName, Suffix.Method);
            }

            return (m.CompiledName, Suffix.Method);
        }

        if (m.IsEventAddMethod || m.IsEventRemoveMethod || IsCliEventAccessor(m)) return (StripAccessorPrefix(m.LogicalName), Suffix.Type);

        if (m.IsEvent || IsCliEvent(m)) return (StripAccessorPrefix(m.LogicalName), Suffix.Type);

        if (m.IsProperty || m.IsPropertyGetterMethod || m.IsPropertySetterMethod)
        {
            var name = StripAccessorPrefix(m.LogicalName);
            return (name == "Item" && HasIndexParameters(m) ? "this[]" : name, Suffix.Term);
        }

        if (m.IsMember || m.IsValCompiledAsMethod || m.IsMethod || m.IsActivePattern) return (m.CompiledName, Suffix.Method);

        // A module-level value: a static property (a field for a literal) in the compiled module.
        return (m.CompiledName, Suffix.Term);
    }

    private static bool IsCliEvent(FSharpMemberOrFunctionOrValue m) =>
        (m.IsProperty || m.IsPropertyGetterMethod) && m.Attributes.Any(a => a.AttributeType.CompiledName == "CLIEventAttribute");

    /// <summary>The add_/remove_ methods FCS reports for a <c>[&lt;CLIEvent&gt;]</c> property: the event itself in the compiled type.</summary>
    private static bool IsCliEventAccessor(FSharpMemberOrFunctionOrValue m)
    {
        var name = m.LogicalName;
        if (!m.IsMember || m.IsProperty || !(name.StartsWith("add_", StringComparison.Ordinal) || name.StartsWith("remove_", StringComparison.Ordinal))) return false;
        if (m.DeclaringEntity is not { Value: var entity }) return false;
        var eventName = StripAccessorPrefix(name);
        return entity.MembersFunctionsAndValues.Any(p => p.IsProperty && p.LogicalName == eventName && IsCliEvent(p));
    }

    /// <summary>
    /// A <c>default</c> member that implements an abstract slot of its own type: F# compiles the slot and its default
    /// body into one virtual method, which is the slot.
    /// </summary>
    internal static FSharpMemberOrFunctionOrValue? OwnSlot(FSharpMemberOrFunctionOrValue m)
    {
        if (!m.IsOverrideOrExplicitInterfaceImplementation || m.IsExplicitInterfaceImplementation || m.DeclaringEntity is not { Value: var entity }) return null;
        foreach (var signature in m.ImplementedAbstractSignatures)
        {
            if (!signature.DeclaringType.HasTypeDefinition || !signature.DeclaringType.TypeDefinition.Equals(entity)) continue;
            return entity.MembersFunctionsAndValues.FirstOrDefault(slot => slot.IsDispatchSlot && slot.CompiledName == m.CompiledName
                                                                            && slot.CurriedParameterGroups.Count == m.CurriedParameterGroups.Count
                                                                            && slot.CurriedParameterGroups.Zip(m.CurriedParameterGroups).All(p => p.First.Count == p.Second.Count));
        }

        return null;
    }

    private static bool HasIndexParameters(FSharpMemberOrFunctionOrValue m)
    {
        var groups = m.CurriedParameterGroups;
        if (groups.Count == 0 || groups[0].Count == 0) return false;

        // A setter's last parameter is the value, not an index.
        return m.IsPropertySetterMethod ? groups[0].Count > 1 : groups[0].Count > 0;
    }

    internal static string StripAccessorPrefix(string name)
    {
        foreach (var prefix in new[] { "get_", "set_", "add_", "remove_" })
        {
            if (name.StartsWith(prefix, StringComparison.Ordinal) && name.Length > prefix.Length) return name[prefix.Length..];
        }

        return name;
    }

    private string? Member(FSharpMemberOrFunctionOrValue m)
    {
        if (m.DeclaringEntity is not { Value: var entity } || Global(entity) is not { } owner) return null;
        if (OwnSlot(m) is { } slot && !slot.Equals(m)) return Global(slot);

        var (name, suffix) = CompiledShape(m);
        return owner + Descriptor(name, suffix, suffix == Suffix.Method ? Disambiguator(entity, name, m) : "");
    }

    /// <summary><c>+N</c> for the N-th earlier method of the same name in the type (declaration/metadata order), as scip-dotnet.</summary>
    private string Disambiguator(FSharpEntity entity, string name, FSharpMemberOrFunctionOrValue m)
    {
        if (!_overloads.TryGetValue(entity, out var byName))
        {
            byName = [];
            try
            {
                foreach (var member in entity.MembersFunctionsAndValues)
                {
                    var (memberName, memberSuffix) = CompiledShape(member);
                    if (memberSuffix != Suffix.Method || (!member.IsDispatchSlot && OwnSlot(member) is not null)) continue;

                    // An extension property is named after its getter, which is listed too.
                    if (member.IsExtensionMember && member.IsProperty) continue;
                    if (!byName.TryGetValue(memberName, out var list)) byName[memberName] = list = [];
                    list.Add(member);
                }
            }
            catch (Exception e) when (IsFcsFailure(e))
            {
                // An unresolvable type: no disambiguator.
            }

            _overloads[entity] = byName;
        }

        if (!byName.TryGetValue(name, out var overloads) || overloads.Count < 2) return "";

        var index = overloads.FindIndex(o => o.Equals(m));
        if (index < 0) index = overloads.FindIndex(o => o.IsEffectivelySameAs(m));
        if (index < 0) index = overloads.FindIndex(o => o.DeclarationLocation.Equals(m.DeclarationLocation) && o.DeclarationLocation.FileName.Length > 0 && !o.DeclarationLocation.Equals(global::FSharp.Compiler.Text.RangeModule.range0));
        return index <= 0 ? "" : "+" + index.ToString(CultureInfo.InvariantCulture);
    }

    // ── union cases, fields, active patterns ───────────────────────────────

    /// <summary>
    /// Whether a union case is compiled to a nested class (C# sees <c>Shape.Circle</c> as a type): a case with fields
    /// of a reference union with more than one case, unless the union uses null as a representation (option).
    /// Other cases are a static property (no fields) or the union type itself (single case).
    /// </summary>
    internal static bool IsNestedTypeCase(FSharpUnionCase c)
    {
        var union = c.DeclaringEntity;
        return c.HasFields && union.UnionCases.Count > 1 && !union.IsValueType && !UsesNullAsTrueValue(union);
    }

    private static bool UsesNullAsTrueValue(FSharpEntity entity) =>
        entity.Attributes.Any(a => a.AttributeType.CompiledName == "CompilationRepresentationAttribute"
                                   && a.ConstructorArguments.Any(arg => arg.Item2 is int flags && (flags & 8) != 0));

    private string? UnionCase(FSharpUnionCase c)
    {
        if (Global(c.DeclaringEntity) is not { } owner) return null;
        return owner + Descriptor(c.CompiledName, IsNestedTypeCase(c) ? Suffix.Type : Suffix.Term);
    }

    private string? Field(FSharpField f)
    {
        string? owner;
        if (f.IsUnionCaseField && f.DeclaringUnionCase is { Value: var unionCase })
        {
            owner = IsNestedTypeCase(unionCase) ? Global(unionCase) : Global(unionCase.DeclaringEntity);
        }
        else
        {
            owner = f.DeclaringEntity is { Value: var entity } ? Global(entity) : null;
        }

        return owner is null ? null : owner + Descriptor(f.Name, Suffix.Term);
    }

    /// <summary>The method compiled for an active pattern: <c>|A|B|</c> (or <c>|A|_|</c> for a partial one).</summary>
    internal static string ActivePatternName(FSharpActivePatternGroup group) =>
        "|" + string.Join("|", group.Names) + (group.IsTotal ? "|" : "|_|");

    private string? ActivePatternCase(FSharpActivePatternCase c)
    {
        var group = c.Group;
        if (group.DeclaringEntity is not { Value: var entity } || Global(entity) is not { } owner) return null;

        // The case lives under the pattern's function, e.g. Utils#`|Even|Odd|`().Even.
        var function = ActivePatternName(group);
        var pattern = entity.MembersFunctionsAndValues.FirstOrDefault(m => m.IsActivePattern && m.LogicalName == function);
        var compiledName = pattern?.CompiledName ?? function;
        return ActivePatternCase(owner + Descriptor(compiledName, Suffix.Method), c.Name);
    }
}
