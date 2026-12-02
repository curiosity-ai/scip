using System.IO.Enumeration;

namespace ScipSharp.Indexing;

/// <summary>
/// Lists the files of a project tree without following directory links.
/// </summary>
/// <remarks>
/// <see cref="Directory.EnumerateFiles(string, string, SearchOption)"/> with <see cref="SearchOption.AllDirectories"/>,
/// and a hand-written walk over <see cref="Directory.EnumerateDirectories(string)"/>, both descend into a directory
/// symbolic link (a junction or other reparse point on Windows). One link back to an ancestor (<c>src/self -&gt; ..</c>)
/// then lists the tree again on every level until the operating system gives up (about 40 levels on Linux, with an
/// <see cref="IOException"/>), and two such links make the walk exponential. This walk never descends into a linked
/// directory; a file that is itself a link to a regular file is still listed. A directory that cannot be listed is
/// reported to <c>onError</c> and skipped, so one unreadable folder does not end the walk.
/// </remarks>
public static class ProjectFiles
{
    /// <summary>
    /// The files under <paramref name="root"/> whose name matches <paramref name="searchPattern"/> (the
    /// <see cref="Directory.EnumerateFiles(string, string)"/> wildcards <c>*</c> and <c>?</c>), in every directory that
    /// is not a link and that <paramref name="skipDirectory"/> does not reject. <paramref name="root"/> itself is listed
    /// even when it is a link: it is what the caller asked for.
    /// </summary>
    /// <param name="root">The directory to walk.</param>
    /// <param name="searchPattern">The file name pattern; <c>*</c> lists every file.</param>
    /// <param name="skipDirectory">Called with the full path of each subdirectory; <see langword="true"/> leaves it out with everything below it.</param>
    /// <param name="onError">Called with a directory that could not be listed and the reason; the walk goes on without it.</param>
    /// <returns>
    /// The paths, built from <paramref name="root"/> like <see cref="Directory.EnumerateFiles(string)"/> builds them. Within a
    /// directory the order is the file system's; directories are visited depth first. Sort the result when order matters.
    /// </returns>
    public static IEnumerable<string> EnumerateFiles(
        string root,
        string searchPattern = "*",
        Func<string, bool>? skipDirectory = null,
        Action<string, Exception>? onError = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(searchPattern);
        var ignoreCase = OperatingSystem.IsWindows();
        var pending = new Stack<string>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var dir = pending.Pop();
            List<string> files = [];
            List<string> dirs = [];
            try
            {
                foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos())
                {
                    var path = Path.Combine(dir, entry.Name);
                    if (entry is DirectoryInfo)
                    {
                        if (!IsLink(entry))
                        {
                            dirs.Add(path);
                        }
                    }
                    else if (searchPattern == "*" || FileSystemName.MatchesSimpleExpression(searchPattern, entry.Name, ignoreCase))
                    {
                        files.Add(path);
                    }
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                onError?.Invoke(dir, e);
                continue;
            }

            foreach (var f in files)
            {
                yield return f;
            }

            // Pushed in reverse so the directories are visited in the order they were listed.
            for (var i = dirs.Count - 1; i >= 0; i--)
            {
                if (skipDirectory?.Invoke(dirs[i]) != true)
                {
                    pending.Push(dirs[i]);
                }
            }
        }
    }

    /// <summary>
    /// Whether <paramref name="directory"/> is a symbolic link, a junction or another reparse point: a directory a walk
    /// of a project tree must not descend into. <see langword="false"/> for a path that does not exist or cannot be read.
    /// </summary>
    public static bool IsLinkedDirectory(string directory)
    {
        ArgumentNullException.ThrowIfNull(directory);
        try
        {
            return IsLink(new DirectoryInfo(directory));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return false;
        }
    }

    private static bool IsLink(FileSystemInfo info) =>
        (info.Attributes & FileAttributes.ReparsePoint) != 0 || info.LinkTarget is not null;
}
