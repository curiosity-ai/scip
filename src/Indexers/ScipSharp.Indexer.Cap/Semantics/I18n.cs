using System.Text;
using ScipSharp.Indexer.Cap.Lexing;
using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>One <c>key=value</c> entry of a <c>.properties</c> file.</summary>
internal sealed record I18nEntry(string Key, string Value, TextSpan KeySpan, TextSpan LineSpan);

/// <summary>A parsed <c>i18n*.properties</c> file.</summary>
internal sealed class I18nFile(string absolutePath, string relativePath, string text, bool isDocument, PackageInfo package)
{
    public string AbsolutePath { get; } = absolutePath;

    public string RelativePath { get; } = relativePath;

    public SourceText Source { get; } = new(text);

    public bool IsDocument { get; } = isDocument;

    public PackageInfo Package { get; } = package;

    public string Folder => Path.GetDirectoryName(AbsolutePath) ?? "";

    /// <summary>True for the default bundle (<c>i18n.properties</c>, or <c>i18n_en.properties</c>).</summary>
    public bool IsDefault => Path.GetFileName(AbsolutePath) is "i18n.properties" or "messages.properties";

    public List<I18nEntry> Entries { get; } = Parse(text);

    private Dictionary<string, I18nEntry>? _index;

    public I18nEntry? Get(string key)
    {
        if (_index is null)
        {
            _index = new Dictionary<string, I18nEntry>(StringComparer.Ordinal);
            foreach (var e in Entries)
            {
                _index.TryAdd(e.Key, e);
            }
        }

        return _index.GetValueOrDefault(key);
    }

    /// <summary>Parses Java-style properties: <c>key=value</c>, <c>key: value</c>, <c>#</c>/<c>!</c> comments, <c>\</c> continuations.</summary>
    public static List<I18nEntry> Parse(string text)
    {
        var entries = new List<I18nEntry>();
        var i = 0;
        while (i < text.Length)
        {
            var lineStart = i;
            while (i < text.Length && text[i] is ' ' or '\t' or '\f')
            {
                i++;
            }

            if (i >= text.Length)
            {
                break;
            }

            if (text[i] is '#' or '!' or '\r' or '\n')
            {
                SkipLine(text, ref i);
                continue;
            }

            var keyStart = i;
            var key = new StringBuilder();
            while (i < text.Length && text[i] is not ('=' or ':' or ' ' or '\t' or '\r' or '\n'))
            {
                if (text[i] == '\\' && i + 1 < text.Length)
                {
                    key.Append(text[i + 1]);
                    i += 2;
                    continue;
                }

                key.Append(text[i]);
                i++;
            }

            var keyEnd = i;
            while (i < text.Length && text[i] is ' ' or '\t')
            {
                i++;
            }

            if (i < text.Length && text[i] is '=' or ':')
            {
                i++;
            }

            while (i < text.Length && text[i] is ' ' or '\t')
            {
                i++;
            }

            var value = new StringBuilder();
            while (i < text.Length && text[i] is not ('\r' or '\n'))
            {
                if (text[i] == '\\' && i + 1 < text.Length)
                {
                    var c = text[i + 1];
                    if (c is '\r' or '\n')
                    {
                        // Continuation line.
                        i += 2;
                        if (c == '\r' && i < text.Length && text[i] == '\n')
                        {
                            i++;
                        }

                        while (i < text.Length && text[i] is ' ' or '\t')
                        {
                            i++;
                        }

                        continue;
                    }

                    value.Append(c switch { 'n' => '\n', 't' => '\t', _ => c });
                    i += 2;
                    continue;
                }

                value.Append(text[i]);
                i++;
            }

            if (key.Length > 0)
            {
                entries.Add(new I18nEntry(key.ToString(), value.ToString(), new TextSpan(keyStart, keyEnd), new TextSpan(lineStart, i)));
            }

            SkipLine(text, ref i);
        }

        return entries;
    }

    private static void SkipLine(string text, ref int i)
    {
        while (i < text.Length && text[i] != '\n')
        {
            i++;
        }

        if (i < text.Length)
        {
            i++;
        }
    }
}

/// <summary>
/// The i18n bundles of the project: <c>_i18n</c> / <c>i18n</c> folders with <c>i18n*.properties</c> files. A
/// <c>{i18n&gt;key}</c> text in a model file is looked up in the bundle folders next to the file and in its parent
/// directories (as CAP does), then in every bundle.
/// </summary>
internal sealed class I18nCatalog
{
    private readonly Dictionary<string, List<I18nFile>> _byFolder = new(StringComparer.Ordinal);

    public I18nCatalog(IEnumerable<(string AbsolutePath, bool IsDocument)> files, string root, PackageRegistry packages, Action<string>? warn)
    {
        foreach (var (path, isDocument) in files)
        {
            string text;
            try
            {
                text = ModelLoader.DecodeText(File.ReadAllBytes(path));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                warn?.Invoke($"warning: cannot read {path}: {e.Message}");
                continue;
            }

            var relative = Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');
            var file = new I18nFile(path, relative, text, isDocument, packages.PackageOf(path));
            Files.Add(file);
            var folder = file.Folder;
            if (!_byFolder.TryGetValue(folder, out var list))
            {
                _byFolder[folder] = list = [];
            }

            list.Add(file);
        }

        // Default bundles first, so that their texts document the keys.
        foreach (var list in _byFolder.Values)
        {
            list.Sort((a, b) => (b.IsDefault ? 1 : 0).CompareTo(a.IsDefault ? 1 : 0) is var c and not 0 ? c : string.CompareOrdinal(a.AbsolutePath, b.AbsolutePath));
        }

        Files.Sort((a, b) => (b.IsDefault ? 1 : 0).CompareTo(a.IsDefault ? 1 : 0) is var c and not 0 ? c : string.CompareOrdinal(a.AbsolutePath, b.AbsolutePath));
    }

    public List<I18nFile> Files { get; } = [];

    public static string Symbol(PackageInfo package, string key) => CapModel.PackagePrefix(package) + "i18n:" + CapModel.Escape(key) + ".";

    /// <summary>Finds <paramref name="key"/> for a model file in <paramref name="directory"/>.</summary>
    public (I18nFile File, I18nEntry Entry)? Lookup(string directory, string key)
    {
        if (_cache.TryGetValue((directory, key), out var cached))
        {
            return cached;
        }

        var result = LookupUncached(directory, key);
        _cache[(directory, key)] = result;
        return result;
    }

    private readonly Dictionary<(string, string), (I18nFile, I18nEntry)?> _cache = [];

    private (I18nFile File, I18nEntry Entry)? LookupUncached(string directory, string key)
    {
        for (var dir = directory; dir is not null; dir = Path.GetDirectoryName(dir))
        {
            foreach (var name in new[] { "_i18n", "i18n" })
            {
                if (_byFolder.TryGetValue(Path.Combine(dir, name), out var bundle) && Find(bundle, key) is { } hit)
                {
                    return hit;
                }
            }
        }

        foreach (var bundle in _byFolder.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            if (Find(bundle.Value, key) is { } hit)
            {
                return hit;
            }
        }

        return null;
    }

    private static (I18nFile, I18nEntry)? Find(List<I18nFile> bundle, string key)
    {
        foreach (var f in bundle)
        {
            if (f.Get(key) is { } e)
            {
                return (f, e);
            }
        }

        return null;
    }

    /// <summary>The <c>{i18n&gt;key}</c> references in <paramref name="raw"/> (offsets relative to it).</summary>
    public static IEnumerable<(int Start, string Key)> References(string raw)
    {
        var i = 0;
        while ((i = raw.IndexOf("{i18n>", i, StringComparison.Ordinal)) >= 0)
        {
            var start = i + 6;
            var end = raw.IndexOf('}', start);
            if (end < 0)
            {
                yield break;
            }

            if (end > start)
            {
                yield return (start, raw[start..end]);
            }

            i = end + 1;
        }
    }
}
