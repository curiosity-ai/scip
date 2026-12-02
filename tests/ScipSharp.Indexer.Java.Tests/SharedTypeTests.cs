using System.Diagnostics;
using ScipSharp.Indexer.Java.Project;

namespace ScipSharp.Indexer.Java.Tests;

/// <summary>
/// Types that share or cycle through their parts: walks over them must visit each part once, and type variables whose
/// bounds name each other must not be followed forever.
/// </summary>
public class SharedTypeTests
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(20);

    private static async Task<(int Exit, Index Index)> IndexAsync(string source)
    {
        var dir = Directory.CreateTempSubdirectory("scipjava-shared").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(dir, "p"));
            await File.WriteAllTextAsync(Path.Combine(dir, "p", "Main.java"), source);
            var output = Path.Combine(dir, "index.scip");
            var project = new ProjectDiscovery(new ArtifactLocator()).Discover(dir);
            var rc = await NativeProjectIndexer.RunAsync(project, output, null, [], new AggregatorReporter(), CancellationToken.None);
            var index = rc == 0 ? Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output)) : new Index();
            return (rc, index);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>Indexes on a worker thread so a hang fails the test after <see cref="Limit"/> instead of stalling the run.</summary>
    private static async Task<(int Exit, Index Index, TimeSpan Elapsed)> IndexWithinLimitAsync(string source)
    {
        var sw = Stopwatch.StartNew();
        var (exit, index) = await Task.Run(() => IndexAsync(source)).WaitAsync(Limit);
        return (exit, index, sw.Elapsed);
    }

    [Test]
    [Arguments("<T extends U, U extends T> void f(T t) {}")]
    [Arguments("<T extends T> void f(T t) {}")]
    public async Task CyclicMethodTypeVariableBoundsResolveToObject(string generic)
    {
        // Choosing between the two overloads erases T's bound, which names the other variable (or T itself).
        var source = "package p;\npublic class Main {\n  " + generic + "\n  void f(String s) {}\n  void g() { f(\"x\"); }\n}\n";
        var (exit, index, _) = await IndexWithinLimitAsync(source);
        await Assert.That(exit).IsEqualTo(0);
        var doc = index.Documents.Single();
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.Contains("Main#f(", StringComparison.Ordinal))).IsGreaterThanOrEqualTo(3);
    }

    [Test]
    public async Task NestedInferredTypesShareTheirArguments()
    {
        // Each call's inferred type is Pair<X, X> with both arguments one object: 40 levels name 2^40 leaves.
        const int depth = 40;
        var expr = string.Concat(Enumerable.Repeat("p(", depth)) + "1" + new string(')', depth);
        var source = "package p;\nclass Pair<A, B> {}\npublic class Main {\n  static <T> Pair<T, T> p(T t) { return null; }\n  void g() {\n    var x = " + expr + ";\n    var y = p(x);\n    String s = y.toString();\n    boolean same = x.equals(p(1));\n  }\n}\n";
        var (exit, index, _) = await IndexWithinLimitAsync(source);
        await Assert.That(exit).IsEqualTo(0);
        var info = index.Documents.Single().Symbols.Single(s => s.DisplayName == "x");
        var text = info.SignatureDocumentation.Text;
        await Assert.That(text.Length).IsLessThan(10_000);
        await Assert.That(text).StartsWith("Pair<Pair<Pair<");
        await Assert.That(text).Contains("…");
    }
}
