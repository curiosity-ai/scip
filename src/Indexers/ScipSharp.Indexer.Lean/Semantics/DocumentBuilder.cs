namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>Accumulates the occurrences and symbol information of one document; duplicates are dropped.</summary>
internal sealed class DocumentBuilder(LeanFile file)
{
    private readonly Document _doc = new()
    {
        RelativePath = file.RelativePath,
        Language = "Lean",
        PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart,
    };

    private readonly HashSet<(string, int, int, int)> _seen = [];
    private readonly Dictionary<string, SymbolInformation> _infos = new(StringComparer.Ordinal);
    private int _nextLocal;

    public LeanFile File { get; } = file;

    public string NewLocal() => "local " + _nextLocal++.ToString(System.Globalization.CultureInfo.InvariantCulture);

    public bool HasInfo(string symbol) => _infos.ContainsKey(symbol);

    public SymbolInformation Info(string symbol, Func<SymbolInformation> create)
    {
        if (!_infos.TryGetValue(symbol, out var info))
        {
            info = create();
            info.Symbol = symbol;
            _infos[symbol] = info;
            _doc.Symbols.Add(info);
        }

        return info;
    }

    public Range RangeOf(int start, int end)
    {
        var (sl, sc) = File.Position(start);
        var (el, ec) = File.Position(end);
        return new Range(sl, sc, el, ec);
    }

    public Occurrence? Add(int start, int end, string symbol, SymbolRole roles = 0, (int Start, int End)? enclosing = null)
    {
        if (!_seen.Add((symbol, start, end, (int)roles)))
        {
            return null;
        }

        var occ = new Occurrence { Symbol = symbol, SymbolRoles = (int)roles };
        occ.SetSourceRange(RangeOf(start, end));
        if (enclosing is { } e && e.End > e.Start)
        {
            occ.SetEnclosingSourceRange(RangeOf(e.Start, e.End));
        }

        _doc.Occurrences.Add(occ);
        return occ;
    }

    public Document Build()
    {
        var sorted = _doc.Occurrences.OrderBy(static o => o, Comparer<Occurrence>.Create(static (a, b) => a.CompareOccurrence(b))).ToList();
        _doc.Occurrences.Clear();
        _doc.Occurrences.AddRange(sorted);
        return _doc;
    }
}
