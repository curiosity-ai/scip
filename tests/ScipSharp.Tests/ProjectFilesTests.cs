using ScipSharp.Indexing;

namespace ScipSharp.Tests;

/// <summary>The shared file walk of the indexers: it does not descend into linked directories.</summary>
public class ProjectFilesTests
{
    [Test]
    public async Task DoesNotFollowLinksBackToAnAncestor()
    {
        var root = Directory.CreateTempSubdirectory("scip-projectfiles-").FullName;
        try
        {
            Write(root, "a.txt");
            Write(root, "src/b.cs");
            Write(root, "src/skipped/c.cs");
            if (!TryLink(() => Directory.CreateSymbolicLink(Path.Combine(root, "src", "up"), "..")) ||
                !TryLink(() => Directory.CreateSymbolicLink(Path.Combine(root, "src", "up2"), "..")))
            {
                Skip.Test("directory symbolic links cannot be created here");
            }

            var all = await Task.Run(() => ProjectFiles.EnumerateFiles(root).ToList()).WaitAsync(TimeSpan.FromSeconds(60));
            await Assert.That(Relative(root, all)).IsEquivalentTo(["a.txt", "src/b.cs", "src/skipped/c.cs"]);

            var cs = ProjectFiles.EnumerateFiles(root, "*.cs", skipDirectory: d => Path.GetFileName(d) == "skipped").ToList();
            await Assert.That(Relative(root, cs)).IsEquivalentTo(["src/b.cs"]);

            await Assert.That(ProjectFiles.IsLinkedDirectory(Path.Combine(root, "src", "up"))).IsTrue();
            await Assert.That(ProjectFiles.IsLinkedDirectory(Path.Combine(root, "src"))).IsFalse();

            // The same tree read as snapshot sources.
            var sources = SourceFile.FromDirectory(root).Select(f => f.RelativePath.Replace('\\', '/')).Order(StringComparer.Ordinal).ToArray();
            await Assert.That(sources).IsEquivalentTo(["a.txt", "src/b.cs", "src/skipped/c.cs"]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task ListsALinkedFileAndWalksALinkedRoot()
    {
        var root = Directory.CreateTempSubdirectory("scip-projectfiles-").FullName;
        try
        {
            Write(root, "real/a.cs");
            if (!TryLink(() => File.CreateSymbolicLink(Path.Combine(root, "real", "b.cs"), "a.cs")) ||
                !TryLink(() => Directory.CreateSymbolicLink(Path.Combine(root, "linked"), "real")))
            {
                Skip.Test("symbolic links cannot be created here");
            }

            var files = ProjectFiles.EnumerateFiles(Path.Combine(root, "linked")).ToList();
            await Assert.That(Relative(Path.Combine(root, "linked"), files)).IsEquivalentTo(["a.cs", "b.cs"]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task ReportsADirectoryThatCannotBeListed()
    {
        var errors = new List<string>();
        var files = ProjectFiles.EnumerateFiles(Path.Combine(Path.GetTempPath(), "scip-missing-" + Guid.NewGuid().ToString("N")), onError: (d, _) => errors.Add(d)).ToList();
        await Assert.That(files).IsEmpty();
        await Assert.That(errors.Count).IsEqualTo(1);
    }

    private static bool TryLink(Action link)
    {
        try
        {
            link();
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            return false;
        }
    }

    private static void Write(string root, string path)
    {
        var full = Path.Combine(root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, path);
    }

    private static string[] Relative(string root, IEnumerable<string> files) =>
        [.. files.Select(f => Path.GetRelativePath(root, f).Replace('\\', '/')).Order(StringComparer.Ordinal)];
}
