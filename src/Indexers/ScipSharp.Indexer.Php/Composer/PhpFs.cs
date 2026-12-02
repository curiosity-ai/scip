using System.Text;
using ScipSharp.Indexer.Php.Syntax;

namespace ScipSharp.Indexer.Php.Composer;

/// <summary>File helpers: <c>realpath</c> and cached parsing of PHP files.</summary>
internal sealed class PhpFs
{
    private readonly Dictionary<string, string?> _real = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ParsedFile?> _parsed = new(StringComparer.Ordinal);

    public static string ReadLatin1(string path) => Encoding.Latin1.GetString(File.ReadAllBytes(path));

    /// <summary>Resolves symlinks and relative segments; returns null when the path does not exist.</summary>
    public string? Realpath(string path)
    {
        if (_real.TryGetValue(path, out var cached))
        {
            return cached;
        }

        var result = Resolve(path, 0, out _);
        _real[path] = result;
        return result;
    }

    private const int MaxLinkDepth = 32;

    /// <summary>Resolutions of link targets (and of the paths given to <see cref="Realpath"/>) by full path.</summary>
    private readonly Dictionary<string, string?> _resolved = new(StringComparer.Ordinal);

    /// <summary>Full paths whose resolution ran into the link depth cap, by the shallowest depth it did so from.</summary>
    private readonly Dictionary<string, int> _truncatedFrom = new(StringComparer.Ordinal);

    /// <summary>Full paths being resolved: meeting one again is a symlink loop.</summary>
    private readonly HashSet<string> _resolving = new(StringComparer.Ordinal);

    /// <summary>
    /// Every link target is resolved once: a target that names other links (twice, say) was resolved again for each
    /// mention, exponential in the depth of a crafted link tree. A loop is final (the path never resolves), but a
    /// result cut short by the depth cap depends on the depth it was reached from, so it is only reused from as deep
    /// or deeper.
    /// </summary>
    /// <param name="truncated">True when the depth cap, not the file system, decided the (null) result.</param>
    private string? Resolve(string path, int depth, out bool truncated)
    {
        truncated = false;
        var full = Path.GetFullPath(path);
        if (_resolved.TryGetValue(full, out var done))
        {
            return done;
        }

        if (depth > MaxLinkDepth || (_truncatedFrom.TryGetValue(full, out var from) && depth >= from))
        {
            truncated = true;
            return null;
        }

        if (!_resolving.Add(full))
        {
            return null;
        }

        string? result;
        try
        {
            result = ResolveSegments(full, depth, out truncated);
        }
        finally
        {
            _resolving.Remove(full);
        }

        if (truncated)
        {
            _truncatedFrom[full] = _truncatedFrom.TryGetValue(full, out var earlier) ? Math.Min(earlier, depth) : depth;
        }
        else
        {
            _resolved[full] = result;
        }

        return result;
    }

    private string? ResolveSegments(string full, int depth, out bool truncated)
    {
        truncated = false;
        var root = Path.GetPathRoot(full) ?? "/";
        var current = root;
        var rest = full[root.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
        foreach (var seg in rest)
        {
            var next = Path.Combine(current, seg);
            FileSystemInfo info = Directory.Exists(next) ? new DirectoryInfo(next) : new FileInfo(next);
            if (!info.Exists && info.LinkTarget == null)
            {
                return null;
            }

            if (info.LinkTarget != null)
            {
                var target = info.LinkTarget;
                if (!Path.IsPathRooted(target))
                {
                    target = Path.Combine(current, target);
                }

                var resolved = Resolve(target, depth + 1, out truncated);
                if (resolved == null)
                {
                    return null;
                }

                next = resolved;
            }

            current = next;
        }

        return current.Length > 1 ? current.TrimEnd(Path.DirectorySeparatorChar) : current;
    }

    /// <summary>Parses a file once; returns null (and remembers) if it cannot be read or parsed.</summary>
    public ParsedFile? Parse(string path, Action<string>? onError = null)
    {
        if (_parsed.TryGetValue(path, out var cached))
        {
            return cached;
        }

        ParsedFile? file = null;
        try
        {
            var text = ReadLatin1(path);
            if (text.Length == 0)
            {
                // Upstream refuses empty files as well ("Cannot parse file").
                throw new ParseException("empty file", 0);
            }

            file = PhpParser.Parse(text);
        }
        catch (Exception e) when (e is ParseException or IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or IndexOutOfRangeException or NullReferenceException)
        {
            onError?.Invoke($"{path}: {e.Message}");
        }

        _parsed[path] = file;
        return file;
    }

    /// <summary>Drops the cached AST of a file (used for project files once they are indexed).</summary>
    public void Forget(string path) => _parsed.Remove(path);
}
