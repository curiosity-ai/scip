using ScipSharp.Cli;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>What the fixture solution's index says about the F# constructs it uses.</summary>
public class IndexerTests
{
    private const string Lib = "scip-dotnet nuget . . Lib/";

    private static Index Solution() => TestSupport.IndexCase(TestSupport.Input("solution")).Index;

    private static Document Doc(Index index, string path) => index.Documents.Single(d => d.RelativePath == path);

    private static IEnumerable<Occurrence> Occurrences(Index index, string symbol) =>
        index.Documents.SelectMany(d => d.Occurrences).Where(o => o.Symbol == symbol);

    private static SymbolInformation Info(Index index, string symbol) => TestSupport.AllInfos(index).Single(s => s.Symbol == symbol);

    [Test]
    public async Task HasCliName()
    {
        var indexer = new FSharpIndexer();
        await Assert.That(indexer.Name).IsEqualTo("fsharp");
        await Assert.That(indexer.Languages).IsEqualTo("F#");
    }

    [Test]
    public async Task IndexesEveryProjectFileAndScript()
    {
        var paths = Solution().Documents.Select(d => d.RelativePath).ToList();
        await Assert.That(paths).IsEquivalentTo(new[]
        {
            "scripts/build.fsx", "scripts/helpers.fsx", "src/App/Program.fs",
            "src/Lib/Geometry.fs", "src/Lib/Geometry.fsi", "src/Lib/Patterns.fs", "src/Lib/Types.fs",
        });
        var metadata = Solution().Metadata;
        await Assert.That(metadata.ToolInfo.Name).IsEqualTo("scip-fsharp");
        await Assert.That(metadata.ProjectRoot).StartsWith("file://");
    }

    [Test]
    public async Task SignatureAndImplementationAreBothDefinitions()
    {
        var index = Solution();
        var area = Lib + "Geometry#area().";
        var definitions = Occurrences(index, area).Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0).ToList();
        await Assert.That(definitions.Count).IsEqualTo(2);

        // The information (with the signature file's /// doc) lives in the implementation file only.
        await Assert.That(Doc(index, "src/Lib/Geometry.fs").Symbols.Any(s => s.Symbol == area)).IsTrue();
        await Assert.That(Doc(index, "src/Lib/Geometry.fsi").Symbols.Any(s => s.Symbol == area)).IsFalse();
        var info = Info(index, area);
        await Assert.That(info.Documentation.Any(d => d.Contains("The area of a shape", StringComparison.Ordinal))).IsTrue();
        await Assert.That(info.SignatureDocumentation.Text).Contains("shape: Shape");
    }

    [Test]
    public async Task ReferencesAcrossProjectsUseTheSameSymbols()
    {
        var program = Doc(Solution(), "src/App/Program.fs");
        var symbols = program.Occurrences.Select(o => o.Symbol).ToHashSet();
        string[] expected =
        [
            Lib + "Shape#Circle#", Lib + "cm#", Lib + "Geometry#area().", Lib + "Types#Dog#`.ctor`().",
            Lib + "Types#IGreeter#", Lib + "Types#MakePerson().", Lib + "Types#Person#Age.", Lib + "Types#Store#Create().",
            Lib + "Types#Store#`this[]`.", Lib + "Types#Store#Label.", Lib + "Types#Store#Changed#",
            Lib + "Types#Extensions#`String.Shout`().", Lib + "Types#Extensions#`Person.get_IsAdult`().",
            Lib + "Patterns#describe().", Lib + "Patterns#`|Even|Odd|`().Even.",
        ];
        foreach (var symbol in expected) await Assert.That(symbols).Contains(symbol);
    }

    [Test]
    public async Task MutationIsWriteAccess()
    {
        var index = Solution();

        async Task AssertWritten(string symbol, string path, int line)
        {
            var occurrence = Doc(index, path).Occurrences.Single(o => o.Symbol == symbol && o.SingleLineRange?.Line == line && (o.SymbolRoles & (int)SymbolRole.WriteAccess) != 0);
            await Assert.That((occurrence.SymbolRoles & (int)SymbolRole.Definition) == 0).IsTrue();
        }

        await AssertWritten(Lib + "Types#Person#Age.", "src/App/Program.fs", 19);
        await AssertWritten(Lib + "Types#Store#Label.", "src/App/Program.fs", 22);
        await AssertWritten(Lib + "Patterns#counter.", "src/Lib/Patterns.fs", 17);

        // Reading the same value is not a write.
        var reads = Doc(index, "src/Lib/Patterns.fs").Occurrences.Where(o => o.Symbol == Lib + "Patterns#counter." && o.SingleLineRange?.Line == 17 && (o.SymbolRoles & (int)SymbolRole.WriteAccess) == 0);
        await Assert.That(reads.Count()).IsEqualTo(1);
    }

    [Test]
    public async Task RelationshipsLinkOverridesInterfacesAndBaseTypes()
    {
        var index = Solution();
        var dog = Info(index, Lib + "Types#Dog#");
        var targets = dog.Relationships.Select(r => r.Symbol).ToList();
        await Assert.That(targets).Contains(Lib + "Types#Animal#");
        await Assert.That(targets).Contains(Lib + "Types#IGreeter#");
        await Assert.That(targets).Contains("scip-dotnet nuget System.Runtime 11.0.0.0 System/IDisposable#");
        await Assert.That(targets).DoesNotContain("scip-dotnet nuget System.Runtime 11.0.0.0 System/Object#");

        var sound = Info(index, Lib + "Types#Dog#Sound().");
        await Assert.That(sound.Relationships.Single().Symbol).IsEqualTo(Lib + "Types#Animal#Sound().");
        await Assert.That(sound.Relationships.Single().IsImplementation).IsTrue();

        var greet = Info(index, Lib + "Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().");
        await Assert.That(greet.Relationships.Single().Symbol).IsEqualTo(Lib + "Types#IGreeter#Greet().");

        // An interface does not implement itself.
        await Assert.That(Info(index, Lib + "Types#IGreeter#").Relationships).IsEmpty();
    }

    [Test]
    public async Task DefinitionsHaveKindsDocsAndEnclosingRanges()
    {
        var index = Solution();
        var person = Info(index, Lib + "Types#Person#");
        await Assert.That(person.Kind).IsEqualTo(SymbolInformation.Types.Kind.Class);
        await Assert.That(person.DisplayName).IsEqualTo("Person");
        await Assert.That(person.Documentation.Any(d => d.Contains("A person.", StringComparison.Ordinal))).IsTrue();
        await Assert.That(person.SignatureDocumentation.Language).IsEqualTo("fsharp");

        await Assert.That(Info(index, Lib + "Types#Extensions#").Kind).IsEqualTo(SymbolInformation.Types.Kind.Module);
        await Assert.That(Info(index, Lib + "Shape#").Kind).IsEqualTo(SymbolInformation.Types.Kind.Union);
        await Assert.That(Info(index, Lib + "Types#IGreeter#").Kind).IsEqualTo(SymbolInformation.Types.Kind.Interface);
        await Assert.That(Info(index, Lib + "Types#Point2D#").Kind).IsEqualTo(SymbolInformation.Types.Kind.Struct);
        await Assert.That(Info(index, Lib + "Types#Store#Changed#").Kind).IsEqualTo(SymbolInformation.Types.Kind.Event);
        await Assert.That(Info(index, Lib + "Types#DefaultAge.").Kind).IsEqualTo(SymbolInformation.Types.Kind.Constant);
        await Assert.That(Info(index, Lib + "Types#rename().").Kind).IsEqualTo(SymbolInformation.Types.Kind.Function);
        await Assert.That(Info(index, Lib + "Types#rename().(person)").Kind).IsEqualTo(SymbolInformation.Types.Kind.Parameter);

        // The definition of a let-bound function encloses its whole binding.
        var rename = Doc(index, "src/Lib/Types.fs").Occurrences.Single(o => o.Symbol == Lib + "Types#rename()." && (o.SymbolRoles & (int)SymbolRole.Definition) != 0);
        await Assert.That(rename.MultiLineEnclosingRange).IsNotNull();
        await Assert.That(rename.MultiLineEnclosingRange.EndLine).IsGreaterThan(rename.SingleLineRange.Line);
    }

    [Test]
    public async Task LocalsAreDocumentLocal()
    {
        var program = Doc(Solution(), "src/App/Program.fs");
        var locals = program.Occurrences.Where(o => o.Symbol.StartsWith("local ", StringComparison.Ordinal)).Select(o => o.Symbol).Distinct().ToList();
        await Assert.That(locals.Count).IsGreaterThan(5);
        foreach (var local in locals) await Assert.That(program.Symbols.Any(s => s.Symbol == local)).IsTrue();
    }

    [Test]
    public async Task ScriptsResolveLoadedFilesAndReportNuGetGaps()
    {
        var result = TestSupport.IndexCase(TestSupport.Input("solution"));
        var build = Doc(result.Index, "scripts/build.fsx");
        await Assert.That(build.Occurrences.Select(o => o.Symbol)).Contains("scip-dotnet nuget . . Helpers#greet().");
        await Assert.That(result.Warnings.Any(w => w.Contains("Not.A.Real.Package", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task CliIndexesAndLintsClean()
    {
        var output = Path.Combine(Path.GetTempPath(), "scip-fsharp-cli-" + Guid.NewGuid().ToString("N") + ".scip");
        try
        {
            var error = new StringWriter();
            var exit = await CliApp.RunAsync(["index", "fsharp", "--project-root", TestSupport.Input("loose"), "--output", output], TextWriter.Null, error);
            await Assert.That(exit).IsEqualTo(0);

            var lintOutput = new StringWriter();
            var lintError = new StringWriter();
            var lintExit = await CliApp.RunAsync(["lint", output], lintOutput, lintError);
            await Assert.That(lintExit).IsEqualTo(0);
            await Assert.That((lintOutput + lintError.ToString()).Trim()).IsEmpty();
        }
        finally
        {
            File.Delete(output);
        }
    }
}
