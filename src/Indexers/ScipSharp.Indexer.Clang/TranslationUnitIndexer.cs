namespace ScipSharp.Indexer.Clang;

/// <summary>Occurrences and symbols collected for one file (document).</summary>
public sealed class DocumentAccumulator
{
    /// <summary>The occurrences: <c>Roles</c> are the <see cref="SymbolRole"/> bits, <c>OccurrenceRoles</c> the <see cref="OccurrenceRole"/> bits.</summary>
    public HashSet<(int Line, int StartCol, int EndCol, string Symbol, int Roles, int OccurrenceRoles)> Occurrences { get; } = [];

    public Dictionary<string, SymbolInformation> Symbols { get; } = [];
}

/// <summary>Everything one translation unit contributed.</summary>
public sealed class TranslationUnitResult
{
    /// <summary>Documents keyed by project-relative, '/'-separated path.</summary>
    public Dictionary<string, DocumentAccumulator> Documents { get; } = [];

    /// <summary>Symbols referenced but defined outside the project root.</summary>
    public Dictionary<string, SymbolInformation> ExternalSymbols { get; } = [];
}

/// <summary>Runs preprocessor and parser for one compile command and converts the findings to SCIP occurrences.</summary>
public sealed class TranslationUnitIndexer : IOccurrenceSink
{
    private readonly FileTable _files;
    private readonly TranslationUnitResult _result = new();
    private readonly Dictionary<int, CommentIndex?> _comments = [];

    private readonly Action<string>? _warn;

    private TranslationUnitIndexer(string root, Action<string>? warn)
    {
        _files = new FileTable(root);
        _warn = warn;
    }

    public static string FileSymbol(string relativePath)
    {
        var s = new Symbol { Scheme = "cxx", Package = new Package { Manager = ".", Name = "", Version = "$" } };
        s.Descriptors.Add(new SymbolDescriptor { Name = "<file>/" + relativePath, Suffix = SymbolDescriptor.Types.Suffix.Namespace });
        return SymbolFormatter.Verbose.Format(s);
    }

    public static TranslationUnitResult Index(string root, CompileCommand cmd, Action<string>? warn = null)
    {
        var indexer = new TranslationUnitIndexer(Path.GetFullPath(root), warn);
        TranslationUnitResult? result = null;
        Exception? error = null;
        // The parser recurses over nested statements; give it room.
        var thread = new Thread(() =>
        {
            try
            {
                result = indexer.Run(cmd);
            }
            catch (Exception e)
            {
                error = e;
            }
        }, 256 * 1024 * 1024);
        thread.Start();
        thread.Join();
        return error is null ? result! : throw error;
    }

    private TranslationUnitResult Run(CompileCommand cmd)
    {
        var args = CommandLineCleaner.Clean(cmd.Arguments, cmd.File, cmd.Directory);
        var defines = new Dictionary<string, string?>
        {
            ["__STDC__"] = "1",
            ["__cplusplus"] = IsC(cmd.File) ? null : CppVersion(args),
            ["__GNUC__"] = "4",
        };
        if (defines["__cplusplus"] is null)
        {
            defines.Remove("__cplusplus");
        }

        var forced = new List<string>();
        for (var i = 0; i < args.Count; i++)
        {
            var a = args[i];
            if (a.StartsWith("-D", StringComparison.Ordinal))
            {
                var d = a.Length > 2 ? a[2..] : i + 1 < args.Count ? args[++i] : "";
                var eq = d.IndexOf('=');
                defines[eq < 0 ? d : d[..eq]] = eq < 0 ? "1" : d[(eq + 1)..];
            }
            else if (a.StartsWith("-U", StringComparison.Ordinal))
            {
                defines.Remove(a.Length > 2 ? a[2..] : i + 1 < args.Count ? args[++i] : "");
            }
            else if (a == "-include" && i + 1 < args.Count)
            {
                forced.Add(Path.GetFullPath(args[++i], cmd.Directory));
            }
        }

        var includeDirs = CommandLineCleaner.IncludeDirs(args, cmd.Directory);
        var pp = new Preprocessor(_files, includeDirs, defines);
        pp.Run(cmd.FullPath, forced);
        if (pp.IncludeBudgetExceeded)
        {
            _warn?.Invoke($"scip-clang: {cmd.File}: more than {Preprocessor.MaxFileEntries} file entries (recursive includes without guards?); further includes skipped.");
        }

        var parser = new CppParser(pp.Output, _files, this);
        parser.Run();
        parser.ComputeRelationships();
        foreach (var ent in parser.Entities.Where(static e => e.Relationships.Count > 0 && e.Defined))
        {
            AddRelationships(ent);
        }

        for (var f = 0; f < _files.Count; f++)
        {
            if (_files.Relative(f) is { } rel)
            {
                Doc(rel);
            }
        }

        foreach (var inc in pp.Includes)
        {
            if (_files.Relative(inc.File) is { } from && _files.Relative(inc.TargetFile) is { } to)
            {
                Doc(from).Occurrences.Add((inc.Line, inc.Col, inc.Col + inc.Len, FileSymbol(to), 0, (int)OccurrenceRole.Include));
            }
        }

        foreach (var ev in pp.MacroEvents)
        {
            if (ev.Macro.File < 0 || _files.Relative(ev.At.File) is not { } rel)
            {
                continue;
            }

            var defRel = _files.Relative(ev.Macro.File) ?? _files.Path(ev.Macro.File);
            var s = new Symbol { Scheme = "cxx", Package = new Package { Manager = ".", Name = "", Version = "$" } };
            s.Descriptors.Add(new SymbolDescriptor { Name = $"{defRel}:{ev.Macro.Line + 1}:{ev.Macro.Col + 1}", Suffix = SymbolDescriptor.Types.Suffix.Macro });
            var sym = SymbolFormatter.Verbose.Format(s);
            var doc = Doc(rel);
            // an expanded function-like macro is invoked: a call (a use in #ifdef / defined() is not)
            var call = !ev.Def && ev.Expanded && ev.Macro.Params is not null ? OccurrenceRole.Call : OccurrenceRole.UnspecifiedOccurrenceRole;
            doc.Occurrences.Add((ev.At.Line, ev.At.Col, ev.At.Col + ev.At.Len, sym, ev.Def ? (int)SymbolRole.Definition : 0, (int)call));
            if (ev.Def)
            {
                doc.Symbols.TryAdd(sym, new SymbolInformation { Symbol = sym, Kind = SymbolInformation.Types.Kind.Macro, DisplayName = ev.Macro.Name });
            }
        }

        return _result;
    }

    private void AddRelationships(Entity ent)
    {
        foreach (var doc in _result.Documents.Values)
        {
            if (doc.Symbols.TryGetValue(ent.Symbol, out var info))
            {
                foreach (var (sym, isRef) in ent.Relationships)
                {
                    if (!info.Relationships.Any(r => r.Symbol == sym))
                    {
                        info.Relationships.Add(new Relationship { Symbol = sym, IsImplementation = true, IsReference = isRef });
                    }
                }
            }
        }
    }

    private static bool IsC(string file) => file.EndsWith(".c", StringComparison.OrdinalIgnoreCase);

    private static string CppVersion(List<string> args)
    {
        foreach (var a in args)
        {
            if (a.StartsWith("-std=", StringComparison.Ordinal) || a.StartsWith("--std=", StringComparison.Ordinal))
            {
                var v = a[(a.IndexOf('=') + 1)..];
                return v switch
                {
                    _ when v.EndsWith("98", StringComparison.Ordinal) || v.EndsWith("03", StringComparison.Ordinal) => "199711L",
                    _ when v.EndsWith("11", StringComparison.Ordinal) || v.EndsWith("0x", StringComparison.Ordinal) => "201103L",
                    _ when v.EndsWith("14", StringComparison.Ordinal) || v.EndsWith("1y", StringComparison.Ordinal) => "201402L",
                    _ when v.EndsWith("20", StringComparison.Ordinal) || v.EndsWith("2a", StringComparison.Ordinal) => "202002L",
                    _ when v.EndsWith("23", StringComparison.Ordinal) || v.EndsWith("2b", StringComparison.Ordinal) => "202302L",
                    _ => "201703L",
                };
            }
        }

        return "201703L";
    }

    private DocumentAccumulator Doc(string rel)
    {
        if (!_result.Documents.TryGetValue(rel, out var doc))
        {
            _result.Documents[rel] = doc = new DocumentAccumulator();
        }

        return doc;
    }

    public void Emit(Tok at, Entity entity, bool definition, SymbolRole access, OccurrenceRole roles)
    {
        if (at.Macro || at.Len <= 0 || at.File < 0)
        {
            return;
        }

        var isLocal = entity.Symbol.StartsWith("local ", StringComparison.Ordinal);
        if (!definition && !entity.InProject && !isLocal)
        {
            _result.ExternalSymbols.TryAdd(entity.Symbol, new SymbolInformation { Symbol = entity.Symbol, Kind = entity.SymbolKind, DisplayName = entity.Name });
        }

        if (_files.Relative(at.File) is not { } rel)
        {
            return;
        }

        var doc = Doc(rel);
        doc.Occurrences.Add((at.Line, at.Col, at.Col + at.Len, entity.Symbol, (definition ? (int)SymbolRole.Definition : 0) | (int)access, (int)roles));
        if (definition && !doc.Symbols.ContainsKey(entity.Symbol))
        {
            var info = new SymbolInformation { Symbol = entity.Symbol, Kind = entity.SymbolKind, DisplayName = entity.Name };
            if (!_comments.TryGetValue(at.File, out var comments))
            {
                _comments[at.File] = comments = CommentIndex.TryLoad(_files.Path(at.File));
            }

            if (comments?.DocFor(at.Line, at.Col, at.Line) is { } text)
            {
                info.Documentation.Add(text);
            }

            doc.Symbols[entity.Symbol] = info;
        }
    }
}
