namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>Helpers to index small UI5 projects written to a temporary directory.</summary>
internal static class TestSupport
{
    public static string TestData => Path.Combine(AppContext.BaseDirectory, "testdata");

    /// <summary>The checked-in testdata directory (so that snapshot updates land in the source tree), or the copy next to the tests.</summary>
    public static string SourceTestData()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "tests", "ScipSharp.Indexer.Ui5.Tests", "testdata");
            if (Directory.Exists(Path.Combine(candidate, "snapshots", "input")))
            {
                return candidate;
            }
        }

        return TestData;
    }

    public static Index IndexDirectory(string dir, List<string>? warnings = null, Ui5IndexerOptions? options = null) =>
        new Ui5ProjectIndexer(dir, options ?? new Ui5IndexerOptions { PackageName = Path.GetFileName(dir) }, warnings is null ? null : warnings.Add).Build();

    /// <summary>Indexes the given files (relative path → text) in a temporary directory.</summary>
    public static Index IndexFiles(IReadOnlyDictionary<string, string> files, List<string>? warnings = null)
    {
        var dir = Directory.CreateTempSubdirectory("scip-ui5-test").FullName;
        try
        {
            foreach (var (path, text) in files)
            {
                var full = Path.Combine(dir, path);
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                File.WriteAllText(full, text);
            }

            return IndexDirectory(dir, warnings, new Ui5IndexerOptions { PackageName = "test" });
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>The symbols referenced (or defined) at each occurrence of <paramref name="text"/> in a document's source, in order.</summary>
    public static List<string> SymbolsAt(Index index, string path, string source, string text, bool definitions = false, bool shorten = true)
    {
        var doc = index.Documents.Single(d => d.RelativePath == path);
        var lines = source.Split('\n');
        var lineStarts = new List<int> { 0 };
        foreach (var l in lines)
        {
            lineStarts.Add(lineStarts[^1] + l.Length + 1);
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
                    result.Add(shorten ? Short(occ.Symbol) : occ.Symbol);
                }
            }

            from += text.Length;
        }

        return result;
    }

    /// <summary>Strips the scheme, manager and version: <c>sap.m sap/m/Button#</c>.</summary>
    public static string Short(string symbol)
    {
        var parts = symbol.Split(' ', 5);
        return parts.Length == 5 ? parts[2] + " " + parts[4] : symbol;
    }

    public static List<string> AllSymbols(Index index, bool definitions) =>
        [.. index.Documents.SelectMany(d => d.Occurrences)
            .Where(o => ((o.SymbolRoles & (int)SymbolRole.Definition) != 0) == definitions)
            .Select(o => Short(o.Symbol))];

    /// <summary>A lint check equivalent to <c>scip lint</c> for the properties indexers must guarantee.</summary>
    public static List<string> Lint(Index index)
    {
        var problems = new List<string>();
        var external = index.ExternalSymbols.Select(s => s.Symbol).ToHashSet();
        if (external.Count != index.ExternalSymbols.Count)
        {
            problems.Add("duplicate external symbols");
        }

        problems.AddRange(index.ExternalSymbols.Where(s => !SymbolParser.TryParse(s.Symbol, out _, out _)).Select(s => "invalid external symbol: " + s.Symbol));
        var global = new HashSet<string>();
        foreach (var doc in index.Documents)
        {
            foreach (var s in doc.Symbols)
            {
                global.Add(s.Symbol);
            }
        }

        foreach (var s in global.Where(external.Contains))
        {
            problems.Add("both local and external: " + s);
        }

        var paths = new HashSet<string>();
        foreach (var doc in index.Documents)
        {
            if (!paths.Add(doc.RelativePath))
            {
                problems.Add("duplicate document: " + doc.RelativePath);
            }

            if (doc.PositionEncoding == PositionEncoding.UnspecifiedPositionEncoding)
            {
                problems.Add("no position encoding: " + doc.RelativePath);
            }

            var infos = new HashSet<string>();
            foreach (var s in doc.Symbols)
            {
                if (!infos.Add(s.Symbol))
                {
                    problems.Add($"duplicate symbol info {s.Symbol} in {doc.RelativePath}");
                }

                if (!SymbolParser.TryParse(s.Symbol, out _, out _))
                {
                    problems.Add("invalid symbol information: " + s.Symbol);
                }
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
