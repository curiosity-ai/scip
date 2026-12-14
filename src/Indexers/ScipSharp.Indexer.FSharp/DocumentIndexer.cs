using global::FSharp.Compiler.CodeAnalysis;
using global::FSharp.Compiler.EditorServices;
using global::FSharp.Compiler.Symbols;
using Microsoft.FSharp.Collections;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using FsRange = global::FSharp.Compiler.Text.Range;

namespace ScipSharp.Indexer.FSharp;

/// <summary>State shared by every document of one index run.</summary>
internal sealed class IndexState(SymbolNamer namer)
{
    public SymbolNamer Namer { get; } = namer;

    /// <summary>Global symbols that have their SymbolInformation in some document.</summary>
    public HashSet<string> Defined { get; } = new(StringComparer.Ordinal);

    /// <summary>Symbols of other packages that occurrences or relationships use, with their hover text.</summary>
    public Dictionary<string, SymbolInformation> External { get; } = new(StringComparer.Ordinal);

    /// <summary>The SymbolInformation of every defined global symbol (a signature file adds its documentation to it).</summary>
    public Dictionary<string, SymbolInformation> Infos { get; } = new(StringComparer.Ordinal);

    /// <summary>Global symbols of the index's own projects that are used (to stub the ones nothing defines).</summary>
    public HashSet<string> Referenced { get; } = new(StringComparer.Ordinal);
}

/// <summary>Turns the symbol uses FCS reports for one file into a SCIP document.</summary>
internal sealed class DocumentIndexer
{
    private static readonly string[] IgnoredRelationshipSuffixes = [" System/Object#", " System/Enum#", " System/ValueType#"];

    private readonly IndexState _state;
    private readonly FSharpCheckFileResults _check;
    private readonly string[] _lines;
    private readonly Document _document;
    private readonly bool _isSignatureFile;
    private readonly string _filePath;
    private readonly Dictionary<FSharpSymbol, string> _locals = [];
    private readonly Dictionary<(int Line, int Column), string> _parameters = [];
    private readonly Dictionary<string, List<NavigationItem>> _navigation = new(StringComparer.Ordinal);
    private readonly Dictionary<(int, int, int, int), List<string>> _dispatchSlots = [];
    private readonly Dictionary<(string Symbol, int, int, int, int), Occurrence> _occurrences = [];
    private readonly Dictionary<string, SymbolInformation> _symbols = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _activePatterns = new(StringComparer.Ordinal);
    private readonly SyntaxRoles? _syntax;

    /// <summary>The names of the objects raised by FSharp.Core's <c>raise</c> (see <see cref="SyntaxRoles.Raised"/>).</summary>
    private readonly HashSet<(int Line, int Column)> _raised = [];

    public DocumentIndexer(IndexState state, string filePath, string relativePath, string text, FSharpParseFileResults parse, FSharpCheckFileResults check)
    {
        _state = state;
        _check = check;
        _filePath = filePath;
        _lines = text.Split('\n');
        _isSignatureFile = filePath.EndsWith(".fsi", StringComparison.OrdinalIgnoreCase) || filePath.EndsWith(".mli", StringComparison.OrdinalIgnoreCase);
        _document = new Document
        {
            RelativePath = relativePath,
            Language = "FSharp",
            PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart,
        };

        try
        {
            _syntax = SyntaxRoles.Of(parse.ParseTree);
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            // No occurrence roles for this file.
        }

        try
        {
            foreach (var declaration in parse.GetNavigationItems().Declarations)
            {
                AddNavigation(declaration.Declaration);
                foreach (var nested in declaration.Nested) AddNavigation(nested);
            }
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            // No enclosing ranges for this file.
        }
    }

    private void AddNavigation(NavigationItem item)
    {
        var name = item.LogicalName;
        var dot = name.LastIndexOf('.');
        if (dot >= 0 && dot < name.Length - 1) name = name[(dot + 1)..];
        if (!_navigation.TryGetValue(name, out var list)) _navigation[name] = list = [];
        list.Add(item);
    }

    public Document Index()
    {
        var uses = _check.GetAllUsesOfAllSymbolsInFile(null)
            .Where(u => string.Equals(u.FileName, _filePath, StringComparison.Ordinal) || u.FileName.Length == 0 || PathsEqual(u.FileName, _filePath))
            .ToList();

        // First pass: parameters of the functions and members defined here, and the abstract slots that definitions
        // implement (FCS reports the slot as a use at the implementing member's name).
        var definitionRanges = uses.Where(u => u.IsFromDefinition).Select(u => Key(u.Range)).ToHashSet();
        foreach (var use in uses)
        {
            if (use.Symbol is not FSharpMemberOrFunctionOrValue m) continue;

            try
            {
                if (use.IsFromDefinition && m.IsModuleValueOrMember && _state.Namer.Global(m) is { } owner && SymbolNamer.CompiledShape(m).Suffix == SymbolDescriptor.Types.Suffix.Method)
                {
                    // At its definition FCS does not tie an active pattern's cases to the module: remember the function.
                    if (m.IsActivePattern) _activePatterns.TryAdd(m.LogicalName, owner);

                    foreach (var parameter in m.CurriedParameterGroups.SelectMany(g => g))
                    {
                        if (parameter.Name is { Value: { Length: > 0 } name } && name != "_" && !parameter.DeclarationLocation.Equals(global::FSharp.Compiler.Text.RangeModule.range0))
                        {
                            _parameters.TryAdd((parameter.DeclarationLocation.StartLine, parameter.DeclarationLocation.StartColumn), SymbolNamer.Parameter(owner, name));
                        }
                    }
                }
                else if (!use.IsFromDefinition && (use.IsFromDispatchSlotImplementation || m.IsDispatchSlot) && definitionRanges.Contains(Key(use.Range)) && _state.Namer.Global(m) is { } slot)
                {
                    var key = Key(use.Range);
                    if (!_dispatchSlots.TryGetValue(key, out var slots)) _dispatchSlots[key] = slots = [];
                    slots.Add(slot);
                }
            }
            catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
            {
                // Skip this symbol's parameters.
            }
        }

        if (_syntax is { Raised.Count: > 0 })
        {
            var raises = uses.Where(u => u.Symbol is FSharpMemberOrFunctionOrValue { FullName: "Microsoft.FSharp.Core.Operators.raise" })
                .Select(u => (u.Range.EndLine, u.Range.EndColumn)).ToHashSet();
            foreach (var (raise, raised) in _syntax.Raised)
            {
                if (raises.Contains(raise)) _raised.Add(raised);
            }
        }

        foreach (var use in uses)
        {
            try
            {
                Visit(use);
            }
            catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
            {
                // A symbol FCS cannot describe (unresolved assembly, broken code): skip the use.
            }
        }

        // Locals FCS reports no definition for (inferred generic parameters, values bound by generated code).
        foreach (var (symbol, local) in _locals)
        {
            if (_symbols.ContainsKey(local)) continue;
            var info = new SymbolInformation { Symbol = local, Kind = KindOf(symbol, local), DisplayName = DisplayName(symbol) };
            _symbols[local] = info;
            _document.Symbols.Add(info);
        }

        return _document;
    }

    private static bool PathsEqual(string a, string b) =>
        string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

    private static (int, int, int, int) Key(FsRange r) => (r.StartLine, r.StartColumn, r.EndLine, r.EndColumn);

    private void Visit(FSharpSymbolUse use)
    {
        var symbol = use.Symbol;

        // The slot an implementation fills is a relationship of the implementation, not a reference here.
        if (!use.IsFromDefinition && _dispatchSlots.ContainsKey(Key(use.Range)) && symbol is FSharpMemberOrFunctionOrValue { IsDispatchSlot: true }) return;
        if (!use.IsFromDefinition && use.IsFromDispatchSlotImplementation) return;

        var range = NameRange(use.Range);
        if (range is null) return;

        string scip;
        var isLocal = false;
        switch (SymbolNamer.Classify(symbol))
        {
            case SymbolClass.Global:
                if (_state.Namer.Global(symbol) is not { } global) return;
                scip = global;
                break;
            case SymbolClass.Local when symbol is FSharpActivePatternCase patternCase
                                        && _activePatterns.TryGetValue(SymbolNamer.ActivePatternName(patternCase.Group), out var function):
                scip = SymbolNamer.ActivePatternCase(function, patternCase.Name);
                break;
            case SymbolClass.Local:
                if (symbol is FSharpMemberOrFunctionOrValue value && _parameters.TryGetValue((value.DeclarationLocation.StartLine, value.DeclarationLocation.StartColumn), out var parameter))
                {
                    scip = parameter;
                }
                else
                {
                    if (!_locals.TryGetValue(symbol, out var local))
                    {
                        local = "local " + _locals.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        _locals[symbol] = local;
                    }

                    scip = local;
                    isLocal = true;
                }

                break;
            default:
                return;
        }

        var isDefinition = use.IsFromDefinition && !IsExtensionHeader(symbol, use.Range);
        var roles = 0;
        var occurrenceRoles = OccurrenceRole.UnspecifiedOccurrenceRole;
        if (isDefinition) roles |= (int)SymbolRole.Definition;
        else if (IsAssignmentTarget(range.Value)) roles |= (int)SymbolRole.WriteAccess;
        else if (IsRead(use, range.Value)) roles |= (int)SymbolRole.ReadAccess;
        if (!isDefinition) occurrenceRoles = RolesOf(use);

        var (startLine, startColumn, endLine, endColumn) = range.Value;
        var occurrenceKey = (scip, startLine, startColumn, endLine, endColumn);
        if (startLine == endLine && startColumn == endColumn)
        {
            // No name in the source (the implicit module of a script or of a file without a module declaration):
            // nothing to point at, but the symbol is still described.
        }
        else if (_occurrences.TryGetValue(occurrenceKey, out var existing))
        {
            // A property and its accessors, or an event and its add/remove methods, are reported at the same name.
            existing.SymbolRoles |= roles;
            existing.Add(occurrenceRoles);
        }
        else
        {
            var occurrence = new Occurrence { Symbol = scip, SymbolRoles = roles, OccurrenceRoles = (int)occurrenceRoles };
            if (startLine == endLine) occurrence.SingleLineRange = new SingleLineRange { Line = startLine, StartCharacter = startColumn, EndCharacter = endColumn };
            else occurrence.MultiLineRange = new MultiLineRange { StartLine = startLine, StartCharacter = startColumn, EndLine = endLine, EndCharacter = endColumn };
            if (isDefinition && !isLocal && EnclosingRange(symbol, use.Range) is { } enclosing)
            {
                if (enclosing.StartLine == enclosing.EndLine) occurrence.SingleLineEnclosingRange = new SingleLineRange { Line = enclosing.StartLine, StartCharacter = enclosing.StartColumn, EndCharacter = enclosing.EndColumn };
                else occurrence.MultiLineEnclosingRange = new MultiLineRange { StartLine = enclosing.StartLine, StartCharacter = enclosing.StartColumn, EndLine = enclosing.EndLine, EndCharacter = enclosing.EndColumn };
            }
            _occurrences[occurrenceKey] = occurrence;
            _document.Occurrences.Add(occurrence);
        }

        if (isDefinition)
        {
            Define(use, symbol, scip, isLocal || scip.StartsWith("local ", StringComparison.Ordinal));
        }
        else if (!isLocal)
        {
            Reference(use, symbol, scip);
        }
    }

    private void Define(FSharpSymbolUse use, FSharpSymbol symbol, string scip, bool isLocal)
    {
        if (isLocal)
        {
            if (_symbols.ContainsKey(scip)) return;
            var local = Information(use, symbol, scip, isLocal: true);
            _symbols[scip] = local;
            _document.Symbols.Add(local);
            return;
        }

        if (!_state.Defined.Add(scip))
        {
            // A signature file declares what its implementation file (indexed first) defined: the information stays
            // with the implementation, which gets the signature's `///` documentation if it has none of its own.
            if (_isSignatureFile && _state.Infos.TryGetValue(scip, out var implementation) && implementation.Documentation.Count < 2
                && Description(symbol, use.Range).Xml is { Length: > 0 } documentation)
            {
                implementation.Documentation.Add(documentation);
            }

            // Defined again (a property and its accessors, an implicit constructor): merge the relationships.
            if (_symbols.TryGetValue(scip, out var existing)) AddDispatchRelationships(existing, use.Range);
            return;
        }

        _state.External.Remove(scip);
        var info = Information(use, symbol, scip, isLocal: false);
        AddRelationships(info, symbol, use.Range);
        _symbols[scip] = info;
        _state.Infos[scip] = info;
        _document.Symbols.Add(info);
    }

    /// <summary>
    /// <c>type Existing with</c>: FCS reports the extended type as defined there, but it is declared elsewhere (often in
    /// another assembly), so the header is a reference.
    /// </summary>
    private static bool IsExtensionHeader(FSharpSymbol symbol, FsRange range)
    {
        if (symbol is not FSharpEntity entity || entity.IsNamespace) return false;
        return !SameStart(entity.DeclarationLocation, range)
               && !(entity.SignatureLocation is { Value: var signature } && SameStart(signature, range))
               && !(entity.ImplementationLocation is { Value: var implementation } && SameStart(implementation, range));
    }

    private static bool SameStart(FsRange a, FsRange b) =>
        a.StartLine == b.StartLine && a.StartColumn == b.StartColumn && PathsEqual(a.FileName, b.FileName);

    private void Reference(FSharpSymbolUse use, FSharpSymbol symbol, string scip)
    {
        if (!scip.StartsWith(SymbolNamer.LocalPackage, StringComparison.Ordinal) && !_state.Defined.Contains(scip) && !IsSourceSymbol(symbol))
        {
            if (!_state.External.ContainsKey(scip)) _state.External[scip] = Information(use, symbol, scip, isLocal: false, external: true);
        }
        else
        {
            _state.Referenced.Add(scip);
        }
    }

    private static bool IsSourceSymbol(FSharpSymbol symbol)
    {
        try
        {
            return symbol.Assembly.FileName is null;
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            return false;
        }
    }

    // ── ranges ────────────────────────────────────────────────────────────

    /// <summary>
    /// The range of the name itself: FCS reports a qualified use (<c>Console.WriteLine</c>, <c>List.map</c>) with the
    /// range of the whole long identifier; SCIP wants the last part. Returned as 0-based (line, column, line, column).
    /// </summary>
    private (int, int, int, int)? NameRange(FsRange r)
    {
        var startLine = r.StartLine - 1;
        var endLine = r.EndLine - 1;
        if (startLine < 0 || endLine < startLine || r.StartColumn < 0) return null;

        if (startLine == endLine && startLine < _lines.Length)
        {
            var line = _lines[startLine];
            var start = Math.Min(r.StartColumn, line.Length);
            var end = Math.Min(r.EndColumn, line.Length);
            if (end <= start) return (startLine, start, startLine, Math.Max(end, start));

            var text = line.AsSpan(start, end - start);
            var lastDot = LastDotOutsideBackticks(text);
            if (lastDot >= 0 && text[0] != '(')
            {
                start += lastDot + 1;
                while (start < end && char.IsWhiteSpace(line[start])) start++;
            }

            return (startLine, start, startLine, end);
        }

        return (startLine, r.StartColumn, endLine, r.EndColumn);
    }

    private static int LastDotOutsideBackticks(ReadOnlySpan<char> text)
    {
        var last = -1;
        var inBackticks = false;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '`' && i + 1 < text.Length && text[i + 1] == '`')
            {
                inBackticks = !inBackticks;
                i++;
            }
            else if (!inBackticks && text[i] == '.')
            {
                last = i;
            }
        }

        return last;
    }

    /// <summary>Whether the name is assigned with <c>&lt;-</c> (<c>x &lt;- 1</c>, <c>r.Field &lt;- v</c>, <c>o.Prop &lt;- v</c>).</summary>
    /// <summary>
    /// What the use does, from the parse tree (<see cref="SyntaxRoles"/>) and the symbol FCS resolved there:
    /// <see cref="OccurrenceRole.Call"/> on the function or method an application applies, <see cref="OccurrenceRole.Instantiation"/>
    /// on the constructor (or class, struct or exception) of <c>X(…)</c> / <c>new X(…)</c>, <see cref="OccurrenceRole.Raise"/> on what
    /// <c>raise</c> is given, <see cref="OccurrenceRole.Catch"/> on the class of <c>:? X</c> or the exception of <c>| E …</c> in a
    /// <c>try … with</c>.
    /// </summary>
    private OccurrenceRole RolesOf(FSharpSymbolUse use)
    {
        if (_syntax is null || use.IsFromAttribute || use.IsFromComputationExpression) return OccurrenceRole.UnspecifiedOccurrenceRole;
        var end = (use.Range.EndLine, use.Range.EndColumn);
        var roles = OccurrenceRole.UnspecifiedOccurrenceRole;
        try
        {
            var constructs = use.Symbol is FSharpMemberOrFunctionOrValue { IsConstructor: true } || use.Symbol is FSharpEntity entity && IsInstantiable(entity);
            if (constructs && (_syntax.Applied.Contains(end) || _syntax.Created.Contains(end))) roles |= OccurrenceRole.Instantiation;
            else if (_syntax.Applied.Contains(end) && IsCallable(use.Symbol)) roles |= OccurrenceRole.Call;
            if (_raised.Contains(end) && (constructs || use.Symbol is FSharpEntity { IsFSharpExceptionDeclaration: true })) roles |= OccurrenceRole.Raise;
            if (_syntax.Caught.Contains(end) && use.Symbol is FSharpEntity { IsClass: true } or FSharpEntity { IsFSharpExceptionDeclaration: true }) roles |= OccurrenceRole.Catch;
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            // A symbol FCS cannot describe: no roles.
        }

        return roles;
    }

    private static bool IsInstantiable(FSharpEntity entity) =>
        entity.IsClass || entity.IsFSharpExceptionDeclaration || (entity.IsValueType && !entity.IsEnum && !entity.IsFSharpRecord && !entity.IsFSharpUnion);

    /// <summary>A function or method: not a constructor, property, event or plain value.</summary>
    private static bool IsCallable(FSharpSymbol symbol) => symbol is FSharpMemberOrFunctionOrValue m && !m.IsConstructor
        && (m.IsMember
            ? !(m.IsProperty || m.IsPropertyGetterMethod || m.IsPropertySetterMethod || m.IsEvent || m.IsEventAddMethod || m.IsEventRemoveMethod)
            : m.FullType.IsFunctionType);

    /// <summary>
    /// A value use of a <c>let</c>-bound value or parameter (not a function, member, field or property: a property named in a
    /// constructor call <c>X(Prop = v)</c> sets it, and a record field in <c>{ X = v }</c> initializes it). Not under
    /// <c>&amp;</c>, not a named argument, not in a pattern, and not a mutable struct whose member follows (<c>s.X &lt;- v</c> changes it).
    /// </summary>
    private bool IsRead(FSharpSymbolUse use, (int Line, int StartColumn, int EndLine, int EndColumn) range)
    {
        if (_syntax is null || use.IsFromPattern || use.IsFromAttribute || use.IsFromComputationExpression || use.IsFromType) return false;
        if (_syntax.NoAccess.Contains((use.Range.EndLine, use.Range.EndColumn))) return false;
        try
        {
            if (use.Symbol is not FSharpMemberOrFunctionOrValue { IsMember: false, IsConstructor: false, IsActivePattern: false } value || value.FullType.IsFunctionType) return false;
            if (value.IsMutable && value.FullType is { HasTypeDefinition: true, TypeDefinition.IsValueType: true } && IsFollowedByDot(range)) return false;
            return true;
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            return false;
        }
    }

    private bool IsFollowedByDot((int Line, int StartColumn, int EndLine, int EndColumn) range)
    {
        if (range.EndLine >= _lines.Length) return false;
        var line = _lines[range.EndLine];
        return range.EndColumn < line.Length && line[range.EndColumn] == '.';
    }

    private bool IsAssignmentTarget((int Line, int StartColumn, int EndLine, int EndColumn) range)
    {
        if (range.EndLine >= _lines.Length) return false;
        var line = _lines[range.EndLine];
        var i = range.EndColumn;
        while (i < line.Length && line[i] is ' ' or '\t') i++;
        return i + 1 < line.Length && line[i] == '<' && line[i + 1] == '-';
    }

    /// <summary>The whole declaration of a definition, from the file's navigation items (types, members, let bindings).</summary>
    private (int StartLine, int StartColumn, int EndLine, int EndColumn)? EnclosingRange(FSharpSymbol symbol, FsRange name)
    {
        var key = symbol switch
        {
            FSharpMemberOrFunctionOrValue m => m.IsConstructor ? m.DeclaringEntity?.Value.DisplayName ?? m.DisplayName : StripAccessor(m.LogicalName),
            FSharpEntity e => e.IsNamespace ? null : e.DisplayName,
            _ => symbol.DisplayName,
        };
        if (key is null) return null;
        key = key.Trim('`');
        var dot = key.LastIndexOf('.');
        if (dot >= 0 && dot < key.Length - 1 && !key.StartsWith('(')) key = key[(dot + 1)..];
        if (!_navigation.TryGetValue(key, out var candidates)) return null;

        FsRange? best = null;
        foreach (var item in candidates)
        {
            var r = item.Range;
            if (Contains(r, name) && (best is null || Contains(best.Value, r))) best = r;
        }

        if (best is not { } found) return null;
        return (found.StartLine - 1, found.StartColumn, found.EndLine - 1, found.EndColumn);
    }

    private static string StripAccessor(string name) =>
        name.StartsWith("get_", StringComparison.Ordinal) || name.StartsWith("set_", StringComparison.Ordinal) ? name[4..] : name;

    private static bool Contains(FsRange outer, FsRange inner) =>
        (outer.StartLine < inner.StartLine || (outer.StartLine == inner.StartLine && outer.StartColumn <= inner.StartColumn))
        && (outer.EndLine > inner.EndLine || (outer.EndLine == inner.EndLine && outer.EndColumn >= inner.EndColumn));

    // ── symbol information ─────────────────────────────────────────────────

    private SymbolInformation Information(FSharpSymbolUse use, FSharpSymbol symbol, string scip, bool isLocal, bool external = false)
    {
        var info = new SymbolInformation { Symbol = scip, Kind = KindOf(symbol, scip), DisplayName = DisplayName(symbol) };
        var (signature, xml) = Description(symbol, use.Range);
        if (signature.Length > 0)
        {
            info.SignatureDocumentation = new Signature { Language = "fsharp", Text = signature };
            info.Documentation.Add($"```fsharp\n{signature}\n```");
        }

        if (!external && xml.Length > 0) info.Documentation.Add(xml);
        return info;
    }

    private static string DisplayName(FSharpSymbol symbol)
    {
        try
        {
            return symbol switch
            {
                FSharpMemberOrFunctionOrValue { IsConstructor: true } m => m.DeclaringEntity?.Value.DisplayName ?? "new",
                FSharpMemberOrFunctionOrValue m => SymbolNamer.StripAccessorPrefix(m.DisplayName),
                _ => symbol.DisplayName,
            };
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            return "";
        }
    }

    /// <summary>The tooltip signature of a symbol (as the F# editor shows it) and its <c>///</c> XML documentation.</summary>
    private (string Signature, string Xml) Description(FSharpSymbol symbol, FsRange range)
    {
        try
        {
            var tooltip = _check.GetDescription(symbol, FSharpList<Tuple<FSharpGenericParameter, FSharpType>>.Empty, false, range);
            var signature = new System.Text.StringBuilder();
            var xml = "";
            foreach (var element in tooltip.Item)
            {
                if (element is not ToolTipElement.Group group) continue;
                foreach (var data in group.elements)
                {
                    if (signature.Length > 0) signature.Append('\n');
                    signature.Append(data.MainDescription.Text);
                    if (xml.Length == 0 && data.XmlDoc is FSharpXmlDoc.FromXmlText text && !text.Item.IsEmpty) xml = text.Item.GetXmlText();
                }
            }

            var result = signature.ToString().Trim();
            return (result.Length > 4000 ? result[..4000] + "\n..." : result, xml);
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            return ("", "");
        }
    }

    private static Kind KindOf(FSharpSymbol symbol, string scip)
    {
        if (scip.EndsWith(')') && scip.Contains("().(", StringComparison.Ordinal)) return Kind.Parameter;
        try
        {
            return symbol switch
            {
                FSharpEntity { IsNamespace: true } => Kind.Namespace,
                FSharpEntity { IsFSharpModule: true } => Kind.Module,
                FSharpEntity { IsFSharpAbbreviation: true } => Kind.TypeAlias,
                FSharpEntity { IsInterface: true } => Kind.Interface,
                FSharpEntity { IsEnum: true } => Kind.Enum,
                FSharpEntity { IsDelegate: true } => Kind.Delegate,
                FSharpEntity { IsFSharpUnion: true } => Kind.Union,
                FSharpEntity { IsMeasure: true } => Kind.Type,
                FSharpEntity { IsValueType: true } => Kind.Struct,
                FSharpEntity => Kind.Class,
                FSharpMemberOrFunctionOrValue { IsModuleValueOrMember: false } => Kind.Variable,
                FSharpMemberOrFunctionOrValue { IsConstructor: true } => Kind.Constructor,
                FSharpMemberOrFunctionOrValue m when SymbolNamer.CompiledShape(m).Suffix == SymbolDescriptor.Types.Suffix.Type => Kind.Event,
                FSharpMemberOrFunctionOrValue { IsActivePattern: true } => Kind.Pattern,
                FSharpMemberOrFunctionOrValue m when SymbolNamer.CompiledShape(m).Suffix == SymbolDescriptor.Types.Suffix.Term =>
                    m.IsMember ? (m.IsInstanceMember ? Kind.Property : Kind.StaticProperty) : m.LiteralValue is not null ? Kind.Constant : Kind.Value,
                FSharpMemberOrFunctionOrValue { IsDispatchSlot: true } => Kind.AbstractMethod,
                FSharpMemberOrFunctionOrValue { IsMember: false } => Kind.Function,
                FSharpMemberOrFunctionOrValue { IsInstanceMember: true } => Kind.Method,
                FSharpMemberOrFunctionOrValue => Kind.StaticMethod,
                FSharpUnionCase => Kind.EnumMember,
                FSharpField { IsLiteral: true } => Kind.Constant,
                FSharpField { IsStatic: true } => Kind.StaticField,
                FSharpField { DeclaringEntity.Value.IsFSharp: true } => Kind.Property,
                FSharpField => Kind.Field,
                FSharpActivePatternCase => Kind.Pattern,
                FSharpGenericParameter => Kind.TypeParameter,
                _ => Kind.UnspecifiedKind,
            };
        }
        catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
        {
            return Kind.UnspecifiedKind;
        }
    }

    private void AddRelationships(SymbolInformation info, FSharpSymbol symbol, FsRange range)
    {
        if (symbol is FSharpEntity entity)
        {
            try
            {
                if (!entity.IsFSharpModule && !entity.IsNamespace && !entity.IsFSharpAbbreviation)
                {
                    var baseType = entity.BaseType?.Value;
                    for (var depth = 0; baseType is not null && depth < 64; depth++)
                    {
                        if (!baseType.HasTypeDefinition || _state.Namer.Global(baseType.TypeDefinition) is not { } baseSymbol || IsIgnored(baseSymbol)) break;
                        AddRelationship(info, baseSymbol, baseType.TypeDefinition, isReference: false);
                        baseType = baseType.TypeDefinition.BaseType?.Value;
                    }

                    foreach (var iface in entity.AllInterfaces)
                    {
                        if (iface.HasTypeDefinition && _state.Namer.Global(iface.TypeDefinition) is { } ifaceSymbol && !IsIgnored(ifaceSymbol) && ifaceSymbol != info.Symbol)
                        {
                            AddRelationship(info, ifaceSymbol, iface.TypeDefinition, isReference: false);
                        }
                    }
                }
            }
            catch (Exception e) when (SymbolNamer.IsFcsFailure(e))
            {
                // Unresolved base types: keep what was found.
            }
        }

        AddDispatchRelationships(info, range);
    }

    private void AddDispatchRelationships(SymbolInformation info, FsRange range)
    {
        if (!_dispatchSlots.TryGetValue(Key(range), out var slots)) return;
        foreach (var slot in slots.Where(s => s != info.Symbol)) AddRelationship(info, slot, null, isReference: true);
    }

    private void AddRelationship(SymbolInformation info, string target, FSharpSymbol? targetSymbol, bool isReference)
    {
        if (info.Relationships.Any(r => r.Symbol == target)) return;
        info.Relationships.Add(new Relationship { Symbol = target, IsImplementation = true, IsReference = isReference });
        if (!target.StartsWith(SymbolNamer.LocalPackage, StringComparison.Ordinal) && !_state.Defined.Contains(target) && !_state.External.ContainsKey(target))
        {
            var external = new SymbolInformation { Symbol = target };
            if (targetSymbol is not null)
            {
                external.DisplayName = DisplayName(targetSymbol);
                external.Kind = KindOf(targetSymbol, target);
            }

            _state.External[target] = external;
        }
        else
        {
            _state.Referenced.Add(target);
        }
    }

    private static bool IsIgnored(string symbol) => IgnoredRelationshipSuffixes.Any(symbol.EndsWith);
}
