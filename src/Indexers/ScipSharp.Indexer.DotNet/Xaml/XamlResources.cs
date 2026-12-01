namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>
/// Resource keys of a project's XAML files. A key (<c>x:Key="PrimaryBrush"</c>) is not a CLR symbol; it is named, per
/// defining file, <c>scip-dotnet nuget . . &lt;Assembly&gt;/`&lt;file in project&gt;`:&lt;key&gt;.</c>, so a key defined in two
/// files is two symbols. A <c>StaticResource</c>/<c>DynamicResource</c>/<c>ThemeResource</c> reference resolves as the
/// runtime lookup would, approximately: the file itself, then the dictionaries it merges (<c>Source=</c>, transitively),
/// then the application's resources (<c>App.xaml</c> and what it merges), then any other file of the project.
/// </summary>
internal sealed class XamlResources
{
    private readonly string _assemblyName;
    private readonly string _projectDirectory;
    private readonly Dictionary<string, XamlAnalysis> _byPath;
    private readonly List<XamlAnalysis> _ordered;
    private readonly Dictionary<(string File, string Key), string?> _cache = [];
    private readonly Dictionary<string, List<XamlAnalysis>> _merged = [];

    public XamlResources(string assemblyName, string projectDirectory, IReadOnlyList<XamlAnalysis> files, StringComparer pathComparer)
    {
        _assemblyName = assemblyName;
        _projectDirectory = projectDirectory;
        _byPath = new Dictionary<string, XamlAnalysis>(pathComparer);
        foreach (var file in files)
        {
            _byPath.TryAdd(file.File.Path, file);
        }

        _ordered = [.. files.OrderBy(f => f.File.Path, StringComparer.Ordinal)];
    }

    /// <summary>The symbol of <paramref name="key"/> as seen from <paramref name="from"/>, or null when no file defines it.</summary>
    public string? Symbol(XamlFile from, string key)
    {
        if (_cache.TryGetValue((from.Path, key), out var cached))
        {
            return cached;
        }

        var definingFile = Lookup(from, key);
        var symbol = definingFile is null ? null : KeySymbol(definingFile, key);
        _cache[(from.Path, key)] = symbol;
        return symbol;
    }

    private XamlFile? Lookup(XamlFile from, string key)
    {
        if (!_byPath.TryGetValue(from.Path, out var start))
        {
            return null;
        }

        // The file, then what it merges (breadth-first, each file once), then the application's resources, then anything.
        var seen = new HashSet<XamlAnalysis>(ReferenceEqualityComparer.Instance);
        return Search([start], key, seen)
               ?? Search(_ordered.Where(f => f.File.IsApplication), key, seen)
               ?? _ordered.FirstOrDefault(f => f.Keys.Contains(key))?.File;
    }

    private XamlFile? Search(IEnumerable<XamlAnalysis> roots, string key, HashSet<XamlAnalysis> seen)
    {
        var queue = new Queue<XamlAnalysis>(roots);
        while (queue.Count > 0)
        {
            var file = queue.Dequeue();
            if (!seen.Add(file))
            {
                continue;
            }

            if (file.Keys.Contains(key))
            {
                return file.File;
            }

            foreach (var merged in Merged(file))
            {
                queue.Enqueue(merged);
            }
        }

        return null;
    }

    private List<XamlAnalysis> Merged(XamlAnalysis file)
    {
        if (_merged.TryGetValue(file.File.Path, out var list))
        {
            return list;
        }

        list = [];
        foreach (var source in file.Sources)
        {
            if (ResolveSource(file.File.Path, source) is { } path && _byPath.TryGetValue(path, out var target))
            {
                list.Add(target);
            }
        }

        _merged[file.File.Path] = list;
        return list;
    }

    /// <summary>
    /// The file a <c>Source</c> names: relative to the referencing file, or to the project for an absolute form
    /// (<c>/Themes/Generic.xaml</c>, <c>pack://application:,,,/Asm;component/X.xaml</c>, <c>avares://Asm/X.axaml</c>,
    /// <c>ms-appx:///X.xaml</c>).
    /// </summary>
    internal string? ResolveSource(string fromPath, string source)
    {
        var path = source.Trim();
        var rooted = false;
        foreach (var scheme in (string[])["pack://application:,,,", "ms-appx://", "ms-appx-web://"])
        {
            if (path.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
            {
                path = path[scheme.Length..];
                rooted = true;
            }
        }

        if (path.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
        {
            var slash = path.IndexOf('/', "avares://".Length);
            path = slash < 0 ? "" : path[slash..];
            rooted = true;
        }

        var component = path.IndexOf(";component/", StringComparison.OrdinalIgnoreCase);
        if (component >= 0)
        {
            path = path[(component + ";component".Length)..];
            rooted = true;
        }

        if (path.StartsWith('/'))
        {
            rooted = true;
        }

        if (path.Length == 0 || path.Contains("://", StringComparison.Ordinal))
        {
            return null;
        }

        var relative = path.TrimStart('/').Replace('\\', '/');
        try
        {
            return Path.GetFullPath(Path.Combine(rooted ? _projectDirectory : Path.GetDirectoryName(fromPath)!, relative));
        }
        catch (Exception e) when (e is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    private string KeySymbol(XamlFile file, string key)
    {
        var owner = ScipSymbol.Global(ScipSymbol.IndexLocalPackage, new SymbolDescriptor { Name = _assemblyName, Suffix = SymbolDescriptor.Types.Suffix.Namespace });
        var inProject = Path.GetRelativePath(_projectDirectory, file.Path).Replace('\\', '/');
        owner = ScipSymbol.Global(owner, new SymbolDescriptor { Name = inProject, Suffix = SymbolDescriptor.Types.Suffix.Meta });
        return ScipSymbol.Global(owner, new SymbolDescriptor { Name = key, Suffix = SymbolDescriptor.Types.Suffix.Term }).Value;
    }
}
