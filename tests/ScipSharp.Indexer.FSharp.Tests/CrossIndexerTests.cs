using System.Text.RegularExpressions;
using ScipSharp.Indexer.DotNet;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>
/// F# and C# code that uses the same BCL members must produce the same symbols, so that cross-repository navigation
/// between the two languages works: <c>testdata/crosscheck/{csharp,fsharp}</c>, indexed by the .NET indexer (without
/// MSBuild, against its bundled .NET 11 reference assemblies) and by this one.
/// </summary>
public partial class CrossIndexerTests
{
    [GeneratedRegex(@"\(\+\d+\)\.$|\(\)\.$")]
    private static partial Regex DisambiguatorRegex();

    private static string WithoutDisambiguator(string symbol) => DisambiguatorRegex().Replace(symbol, "().");

    private static async Task<Index> IndexCSharpAsync()
    {
        var output = Path.Combine(Path.GetTempPath(), "scip-fsharp-cross-" + Guid.NewGuid().ToString("N") + ".scip");
        try
        {
            var exit = await new DotNetIndexer().IndexAsync(
                new IndexerOptions(Path.Combine(TestSupport.TestData, "crosscheck", "csharp"), output, ["--without-msbuild"]),
                CancellationToken.None);
            if (exit != 0) throw new InvalidOperationException($"the .NET indexer exited with {exit}");
            return Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output));
        }
        finally
        {
            File.Delete(output);
        }
    }

    private static HashSet<string> BclReferences(Index index) =>
        TestSupport.AllOccurrenceSymbols(index)
            .Where(s => s.StartsWith("scip-dotnet nuget System.", StringComparison.Ordinal) || s.StartsWith("scip-dotnet nuget netstandard ", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);

    [Test]
    public async Task BclSymbolsMatchTheDotNetIndexer()
    {
        var csharp = BclReferences(await IndexCSharpAsync());
        var fsharp = BclReferences(TestSupport.IndexCase(Path.Combine(TestSupport.TestData, "crosscheck", "fsharp")).Index);

        // Every BCL member both programs use, compared overload by overload.
        var csharpByMember = csharp.GroupBy(WithoutDisambiguator).ToDictionary(g => g.Key, g => g.Order(StringComparer.Ordinal).ToList());
        var fsharpByMember = fsharp.GroupBy(WithoutDisambiguator).ToDictionary(g => g.Key, g => g.Order(StringComparer.Ordinal).ToList());
        var shared = csharpByMember.Keys.Intersect(fsharpByMember.Keys).Order(StringComparer.Ordinal).ToList();
        var differences = shared
            .Where(key => !csharpByMember[key].SequenceEqual(fsharpByMember[key]))
            .Select(key => $"{key}\n  C#: {string.Join(", ", csharpByMember[key])}\n  F#: {string.Join(", ", fsharpByMember[key])}")
            .ToList();
        await Assert.That(string.Join("\n", differences)).IsEmpty();

        string[] expected =
        [
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#",
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine().",
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+6).",
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+7).",
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+11).",
            "scip-dotnet nuget System.Console 11.0.0.0 System/Console#Write(+1).",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/String#Join(+5).",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/String#ToUpperInvariant().",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/String#IsNullOrEmpty().",
            "scip-dotnet nuget System.Collections 11.0.0.0 Generic/List#Add().",
            "scip-dotnet nuget System.Collections 11.0.0.0 Generic/Dictionary#Count.",
            "scip-dotnet nuget System.Runtime 11.0.0.0 Text/StringBuilder#Append(+19).",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/Math#PI.",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/Environment#ProcessorCount.",
            "scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTime#Now.",
        ];
        foreach (var symbol in expected)
        {
            await Assert.That(csharp).Contains(symbol);
            await Assert.That(fsharp).Contains(symbol);
        }

        // Console.WriteLine(int), (string), (double), () and Console.Write(char) are distinct overloads, numbered alike.
        var writeLines = shared.Where(k => k.Contains("Console#Write", StringComparison.Ordinal)).SelectMany(k => fsharpByMember[k]).ToList();
        await Assert.That(writeLines.Count).IsGreaterThanOrEqualTo(5);
        await Assert.That(shared.Count).IsGreaterThanOrEqualTo(15);
    }
}
