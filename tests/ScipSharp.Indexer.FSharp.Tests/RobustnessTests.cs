using System.Text;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>Broken code, odd projects and deep nesting: indexing continues and the output stays lint clean.</summary>
public class RobustnessTests
{
    private static string TempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "scip-fsharp-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    private const string Project = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
          <ItemGroup>{0}</ItemGroup>
        </Project>
        """;

    private static void WriteProject(string directory, string name, params string[] files) =>
        File.WriteAllText(Path.Combine(directory, name + ".fsproj"), string.Format(Project, string.Concat(files.Select(f => $"<Compile Include=\"{f}\" />"))));

    [Test]
    public async Task TypeErrorsDoNotStopIndexing()
    {
        var directory = TempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "Broken.fs"), """
                module Broken

                let good x = x + 1
                let bad = good "not a number" + undefinedThing
                type T() =
                    member _.M() = good 2
                let unfinished = (
                """);
            WriteProject(directory, "Broken", "Broken.fs");

            var result = FSharpProjectIndexer.Build(new FSharpIndexOptions(directory, []));
            await Assert.That(result.ErrorCount).IsGreaterThan(0);
            var symbols = result.Index.Documents.Single().Occurrences.Select(o => o.Symbol).ToList();
            await Assert.That(symbols).Contains("scip-dotnet nuget . . Broken#good().");
            await Assert.That(symbols).Contains("scip-dotnet nuget . . Broken#T#M().");
            await Assert.That(TestSupport.Lint(result.Index)).IsEmpty();
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task MissingAndUnreadableProjectsAreReported()
    {
        var directory = TempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "A.fs"), "module A\nlet a = 1\n");
            File.WriteAllText(Path.Combine(directory, "App.fsproj"), string.Format(Project, "<Compile Include=\"A.fs\" /><Compile Include=\"Missing.fs\" /></ItemGroup><ItemGroup><ProjectReference Include=\"../Nowhere/Nowhere.fsproj\" />"));
            File.WriteAllText(Path.Combine(directory, "Bad.fsproj"), "<Project><not closed");

            var result = FSharpProjectIndexer.Build(new FSharpIndexOptions(directory, []));
            await Assert.That(result.Index.Documents.Select(d => d.RelativePath)).IsEquivalentTo(new[] { "A.fs" });
            await Assert.That(result.FailedProjects.Count).IsEqualTo(2);
            await Assert.That(TestSupport.Lint(result.Index)).IsEmpty();
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task DeeplyNestedCodeIsIndexedOnALargeStack()
    {
        var directory = TempDirectory();
        try
        {
            const int depth = 3000;
            var source = new StringBuilder("module Deep\n\nlet value =\n    ");
            source.Append(string.Join(" + ", Enumerable.Range(0, depth).Select(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture))));
            source.Append("\n\nlet nested =\n    ");
            source.Append(new string('(', 500)).Append('1').Append(new string(')', 500)).Append('\n');
            File.WriteAllText(Path.Combine(directory, "Deep.fs"), source.ToString());
            WriteProject(directory, "Deep", "Deep.fs");

            var output = Path.Combine(directory, "index.scip");
            var exit = await new FSharpIndexer().IndexAsync(new IndexerOptions(directory, output, []), CancellationToken.None);
            await Assert.That(exit).IsEqualTo(0);
            var index = Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output));
            await Assert.That(index.Documents.Single().Occurrences.Count(o => o.Symbol.EndsWith("op_Addition().", StringComparison.Ordinal))).IsEqualTo(depth - 1);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task UnknownOptionsFail()
    {
        var exit = await new FSharpIndexer().IndexAsync(new IndexerOptions(TestSupport.Input("loose"), Path.Combine(Path.GetTempPath(), "unused.scip"), ["--bogus"]), CancellationToken.None);
        await Assert.That(exit).IsEqualTo(1);
    }

    [Test]
    public async Task AllowGlobalSymbolDefinitionsUsesTheAssemblyNameAndVersion()
    {
        var root = TestSupport.Input("solution");
        var result = FSharpProjectIndexer.Build(new FSharpIndexOptions(root, [Path.Combine(root, "Fixture.slnx")], AllowGlobalSymbolDefinitions: true));
        var symbols = result.Index.Documents.SelectMany(d => d.Symbols).Select(s => s.Symbol).ToList();
        await Assert.That(symbols).Contains("scip-dotnet nuget Fixture.Lib 1.2.3.0 Lib/Types#Person#");
        await Assert.That(symbols).Contains("scip-dotnet nuget App 1.0.0.0 App/Program#main().");
        await Assert.That(TestSupport.Lint(result.Index)).IsEmpty();
    }
}
