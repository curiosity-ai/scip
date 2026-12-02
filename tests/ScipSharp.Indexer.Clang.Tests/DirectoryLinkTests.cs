using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Clang.Tests;

/// <summary>
/// A directory link back to an ancestor (<c>lib/up -&gt; ..</c>) is not followed: with two of them a walk that followed
/// links would list 2^40 directories, so the run must end and report each source file once.
/// </summary>
public class DirectoryLinkTests
{
    [Test]
    public async Task LinksBackToAnAncestorAreNotFollowed()
    {
        var root = Directory.CreateTempSubdirectory("scip-links-").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "lib"));
            File.WriteAllText(Path.Combine(root, "lib/a.c"), "int f(void) { return 0; }\n");
            if (!TryLinkLoops(root))
            {
                Skip.Test("directory symbolic links cannot be created here");
            }

            var paths = await Task.Run(async () =>
                {
                    var output = Path.Combine(root, "index.scip");
                    await new ClangIndexer().IndexAsync(new IndexerOptions(root, output, ["--jobs", "1"]), CancellationToken.None);
                    return ScipSharp.Index.Parser.ParseFrom(File.ReadAllBytes(output)).Documents.Select(d => d.RelativePath).ToList();
                }).WaitAsync(TimeSpan.FromSeconds(60));
            await Assert.That(paths.Order(StringComparer.Ordinal).ToArray()).IsEquivalentTo(["lib/a.c"]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static bool TryLinkLoops(string root)
    {
        try
        {
            Directory.CreateSymbolicLink(Path.Combine(root, "lib", "up"), "..");
            Directory.CreateSymbolicLink(Path.Combine(root, "lib", "up2"), "..");
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
        {
            return false;
        }
    }
}
