using ScipSharp.Indexer.Ui5.Text;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Ui5;

/// <summary>Project-wide bookkeeping: which symbols got a definition, and what is known about referenced ones (for external symbol information).</summary>
internal sealed class SymbolTable
{
    public HashSet<string> Defined { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, (Kind Kind, string Documentation)> Referenced { get; } = new(StringComparer.Ordinal);

    public void Reference(string symbol, Kind kind, string documentation)
    {
        if (!Referenced.ContainsKey(symbol))
        {
            Referenced[symbol] = (kind, documentation);
        }
    }

    /// <summary>Symbol information for every referenced symbol that no document defines.</summary>
    public List<SymbolInformation> Externals()
    {
        var result = new List<SymbolInformation>();
        foreach (var (symbol, (kind, documentation)) in Referenced.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            if (Defined.Contains(symbol))
            {
                continue;
            }

            var info = new SymbolInformation { Symbol = symbol, Kind = kind, DisplayName = Symbols.DisplayName(symbol) };
            if (documentation.Length > 0)
            {
                info.Documentation.Add(documentation);
            }

            result.Add(info);
        }

        return result;
    }
}

/// <summary>Accumulates the occurrences and symbol information of one SCIP document (deduplicated).</summary>
internal sealed class DocumentBuilder(string relativePath, string language, SourceText source, SymbolTable table)
{
    private readonly Dictionary<string, SymbolInformation> _infos = new(StringComparer.Ordinal);
    private readonly HashSet<(int Start, int End, string Symbol, int Roles)> _seen = [];
    private readonly List<Occurrence> _occurrences = [];

    public SourceText Source { get; } = source;

    public string RelativePath { get; } = relativePath;

    public int OccurrenceCount => _occurrences.Count;

    /// <summary>A definition of <paramref name="symbol"/> at [start, end), with symbol information on first definition in this document.</summary>
    public void Define(int start, int end, string symbol, Kind kind, string? documentation = null, string? displayName = null)
    {
        if (!_infos.ContainsKey(symbol))
        {
            var info = new SymbolInformation { Symbol = symbol, Kind = kind, DisplayName = displayName ?? Symbols.DisplayName(symbol) };
            if (!string.IsNullOrEmpty(documentation))
            {
                info.Documentation.Add(documentation);
            }

            _infos[symbol] = info;
        }

        table.Defined.Add(symbol);
        Add(start, end, symbol, SymbolRole.Definition);
    }

    /// <summary>A reference; <paramref name="kind"/> and <paramref name="documentation"/> describe the symbol should it stay external.</summary>
    public void Reference(int start, int end, string symbol, Kind kind, string documentation = "", SymbolRole extraRoles = SymbolRole.UnspecifiedSymbolRole, Diagnostic? diagnostic = null)
    {
        table.Reference(symbol, kind, documentation);
        Add(start, end, symbol, extraRoles, diagnostic);
    }

    /// <summary>A relationship of <paramref name="symbol"/> (defined in this document) to <paramref name="target"/>.</summary>
    public void Relate(string symbol, string target, bool isReference = false, bool isDefinition = false, bool isImplementation = false)
    {
        if (!_infos.TryGetValue(symbol, out var info) || info.Relationships.Any(r => r.Symbol == target))
        {
            return;
        }

        info.Relationships.Add(new Relationship { Symbol = target, IsReference = isReference, IsDefinition = isDefinition, IsImplementation = isImplementation });
    }

    private void Add(int start, int end, string symbol, SymbolRole role, Diagnostic? diagnostic = null)
    {
        if (end < start || start < 0 || end > Source.Length || !_seen.Add((start, end, symbol, (int)role)))
        {
            return;
        }

        var occ = new Occurrence { Symbol = symbol, SymbolRoles = (int)role };
        if (diagnostic is not null)
        {
            occ.Diagnostics.Add(diagnostic);
        }

        var (sl, sc) = Source.Position(start);
        var (el, ec) = Source.Position(end);
        if (sl == el)
        {
            occ.SingleLineRange = new SingleLineRange { Line = sl, StartCharacter = sc, EndCharacter = ec };
        }
        else
        {
            occ.MultiLineRange = new MultiLineRange { StartLine = sl, StartCharacter = sc, EndLine = el, EndCharacter = ec };
        }

        _occurrences.Add(occ);
    }

    public Document Build()
    {
        var doc = new Document
        {
            RelativePath = RelativePath,
            Language = language,
            PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart,
        };
        doc.Occurrences.AddRange(_occurrences);
        doc.Symbols.AddRange(_infos.Values);
        return doc;
    }
}
