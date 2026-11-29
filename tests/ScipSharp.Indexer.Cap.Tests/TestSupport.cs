namespace ScipSharp.Indexer.Cap.Tests;

/// <summary>Helpers to index CDS snippets in memory.</summary>
internal static class TestSupport
{
    public static string TestData => Path.Combine(AppContext.BaseDirectory, "testdata");

    /// <summary>Indexes the given files (relative path → text) in a temporary directory.</summary>
    public static Index IndexFiles(IReadOnlyDictionary<string, string> files, CapIndexerOptions? options = null, List<string>? warnings = null, List<string>? unresolved = null)
    {
        var dir = Directory.CreateTempSubdirectory("scip-cap-test").FullName;
        try
        {
            foreach (var (path, text) in files)
            {
                var full = Path.Combine(dir, path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, text);
            }

            var indexer = new CapProjectIndexer(dir, options ?? new CapIndexerOptions { PackageName = "test", PackageVersion = "1.0.0" }, warnings is null ? null : warnings.Add);
            var index = indexer.Build();
            unresolved?.AddRange(indexer.LastUnresolved);
            return index;
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    public static Index IndexCds(string cds, List<string>? unresolved = null) =>
        IndexFiles(new Dictionary<string, string> { ["model.cds"] = cds }, unresolved: unresolved);

    /// <summary>
    /// The symbols (shortened, see <see cref="Short"/>) of the occurrences that exactly cover each occurrence of
    /// <paramref name="text"/> in document <paramref name="path"/>, in source order.
    /// </summary>
    public static List<string> SymbolsAt(Index index, string source, string text, bool definitions = false, string path = "model.cds")
    {
        var doc = index.Documents.Single(d => d.RelativePath == path);
        var lineStarts = new List<int> { 0 };
        for (var i = 0; i < source.Length; i++)
        {
            if (source[i] == '\n')
            {
                lineStarts.Add(i + 1);
            }
        }

        var result = new List<string>();
        var from = 0;
        while ((from = source.IndexOf(text, from, StringComparison.Ordinal)) >= 0)
        {
            var line = lineStarts.FindLastIndex(s => s <= from);
            var col = from - lineStarts[line];
            foreach (var occ in doc.Occurrences)
            {
                var isDef = (occ.SymbolRoles & (int)SymbolRole.Definition) != 0;
                if (isDef == definitions && occ.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col && r.EndCharacter == col + text.Length)
                {
                    result.Add(Short(occ.Symbol));
                }
            }

            from += text.Length;
        }

        return result;
    }

    /// <summary>Strips the scheme and manager: <c>pkg version descriptors</c>.</summary>
    public static string Short(string symbol) => symbol.Split(' ', 3)[^1];

    /// <summary>Only the descriptors of a symbol.</summary>
    public static string Descriptors(string symbol) => symbol.Split(' ', 5)[^1];

    public static SymbolInformation? Info(Index index, string descriptors) =>
        index.Documents.SelectMany(d => d.Symbols).Concat(index.ExternalSymbols).FirstOrDefault(s => Descriptors(s.Symbol) == descriptors);

    /// <summary>A lint check equivalent to <c>scip lint</c> for the properties indexers must guarantee.</summary>
    public static List<string> Lint(Index index)
    {
        var problems = new List<string>();
        var external = index.ExternalSymbols.Select(s => s.Symbol).ToHashSet();
        problems.AddRange(index.ExternalSymbols.Where(s => !SymbolParser.TryParse(s.Symbol, out _, out _)).Select(s => "invalid external symbol: " + s.Symbol));
        var global = new HashSet<string>();
        foreach (var doc in index.Documents)
        {
            foreach (var s in doc.Symbols)
            {
                if (!SymbolParser.TryParse(s.Symbol, out var parsed, out var error))
                {
                    problems.Add($"invalid symbol information {s.Symbol}: {error}");
                }
                else if (SymbolFormatter.Verbose.Format(parsed) != s.Symbol)
                {
                    problems.Add($"non-canonical symbol information {s.Symbol}");
                }

                if (!global.Add(s.Symbol))
                {
                    problems.Add($"symbol information in two documents: {s.Symbol}");
                }
            }
        }

        foreach (var s in global.Where(external.Contains))
        {
            problems.Add("both local and external: " + s);
        }

        var relationships = new HashSet<(string, string)>();
        foreach (var info in index.Documents.SelectMany(d => d.Symbols).Concat(index.ExternalSymbols))
        {
            foreach (var r in info.Relationships)
            {
                if (!relationships.Add((info.Symbol, r.Symbol)))
                {
                    problems.Add($"duplicate relationship {info.Symbol} -> {r.Symbol}");
                }

                if (!global.Contains(r.Symbol) && !external.Contains(r.Symbol))
                {
                    problems.Add($"relationship target without info: {r.Symbol}");
                }

                if (!(r.IsReference || r.IsImplementation || r.IsTypeDefinition || r.IsDefinition))
                {
                    problems.Add($"relationship without flag: {info.Symbol} -> {r.Symbol}");
                }
            }
        }

        foreach (var doc in index.Documents)
        {
            if (doc.PositionEncoding == PositionEncoding.UnspecifiedPositionEncoding)
            {
                problems.Add("no position encoding: " + doc.RelativePath);
            }

            var seen = new HashSet<string>();
            foreach (var occ in doc.Occurrences)
            {
                var key = $"{occ.SingleLineRange}{occ.MultiLineRange}{occ.Symbol}{occ.SymbolRoles}";
                if (!seen.Add(key))
                {
                    problems.Add($"duplicate occurrence {occ.Symbol} in {doc.RelativePath}");
                }

                if (!SymbolParser.TryParse(occ.Symbol, out var parsed, out var error))
                {
                    problems.Add($"invalid symbol {occ.Symbol}: {error}");
                    continue;
                }

                if (SymbolFormatter.Verbose.Format(parsed) != occ.Symbol)
                {
                    problems.Add($"non-canonical symbol {occ.Symbol}");
                }

                if (!global.Contains(occ.Symbol) && !external.Contains(occ.Symbol))
                {
                    problems.Add($"occurrence without symbol information: {occ.Symbol} in {doc.RelativePath}");
                }
            }
        }

        return problems;
    }
}
