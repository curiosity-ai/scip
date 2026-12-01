using ScipSharp.Indexer.Cap.Lexing;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>
/// Index-wide bookkeeping: which symbols already have <see cref="SymbolInformation"/> in some document (each symbol
/// gets it exactly once) and which symbols are referenced (occurrences and relationships), with the model object
/// behind each, so that the rest can be emitted as external symbols.
/// </summary>
internal sealed class SymbolRegistry
{
    public HashSet<string> Claimed { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, object?> Referenced { get; } = new(StringComparer.Ordinal);

    /// <summary>Names that could not be resolved (<c>path:line: name</c>), for diagnostics and tests.</summary>
    public List<string> Unresolved { get; } = [];

    public void Reference(string symbol, object? target)
    {
        if (!Referenced.TryGetValue(symbol, out var existing) || existing is null)
        {
            Referenced[symbol] = target;
        }
    }
}

/// <summary>Accumulates the occurrences and symbol information of one SCIP document.</summary>
internal sealed class DocumentBuilder(string relativePath, string language, SourceText source, SymbolRegistry registry)
{
    private readonly List<SymbolInformation> _infos = [];
    private readonly HashSet<(int Start, int End, string Symbol, int Roles)> _seen = [];
    private readonly List<Occurrence> _occurrences = [];

    public SourceText Source { get; } = source;

    /// <summary>Drop everything (a walk that only collects facts, see <see cref="Emitter.CollectAnnotations"/>).</summary>
    public bool Discard { get; init; }

    /// <summary>Adds symbol information unless some document already has it.</summary>
    public void AddInfo(string symbol, Func<SymbolInformation> create)
    {
        if (!Discard && registry.Claimed.Add(symbol))
        {
            _infos.Add(create());
        }
    }

    public void Add(TextSpan span, string symbol, SymbolRole role, object? target, TextSpan? enclosing = null)
    {
        if (Discard || span.IsNone || span.End < span.Start || span.End > Source.Text.Length || symbol.Length == 0 || !_seen.Add((span.Start, span.End, symbol, (int)role)))
        {
            return;
        }

        registry.Reference(symbol, target);
        var occ = new Occurrence { Symbol = symbol, SymbolRoles = (int)role };
        var (sl, sc) = Source.Position(span.Start);
        var (el, ec) = Source.Position(span.End);
        if (sl == el)
        {
            occ.SingleLineRange = new SingleLineRange { Line = sl, StartCharacter = sc, EndCharacter = ec };
        }
        else
        {
            occ.MultiLineRange = new MultiLineRange { StartLine = sl, StartCharacter = sc, EndLine = el, EndCharacter = ec };
        }

        if (enclosing is { IsNone: false } enc && enc.End >= enc.Start && enc.End <= Source.Text.Length && (enc.Start != span.Start || enc.End != span.End))
        {
            var (esl, esc) = Source.Position(enc.Start);
            var (eel, eec) = Source.Position(enc.End);
            if (esl == eel)
            {
                occ.SingleLineEnclosingRange = new SingleLineRange { Line = esl, StartCharacter = esc, EndCharacter = eec };
            }
            else
            {
                occ.MultiLineEnclosingRange = new MultiLineRange { StartLine = esl, StartCharacter = esc, EndLine = eel, EndCharacter = eec };
            }
        }

        _occurrences.Add(occ);
    }

    public Document Build()
    {
        var doc = new Document
        {
            RelativePath = relativePath,
            Language = language,
            PositionEncoding = PositionEncoding.Utf16CodeUnitOffsetFromLineStart,
            Text = "",
        };
        doc.Occurrences.AddRange(_occurrences);
        doc.Symbols.AddRange(_infos);
        return doc;
    }
}
