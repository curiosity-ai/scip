using FSharp.Compiler.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.FSharp.Control;
using ScipSharp.Indexer.FSharp.Projects;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>
/// The symbols of F# definitions must be the ones scip-dotnet gives the compiled assembly's members (what a C# project
/// referencing the F# library sees): the fixture library is compiled with FSharp.Compiler.Service, read back with
/// Roslyn, and every symbol the F# indexer defines must name a member Roslyn sees, by scip-dotnet's rules.
/// </summary>
public class CompiledNameTests
{
    /// <summary>F# definitions with no counterpart in the compiled assembly, by design (see the README).</summary>
    private static readonly string[] NotInMetadata =
    [
        "Types#Alias#", // a type abbreviation is erased
    ];

    private static string Descriptors(string symbol) => symbol.Split(' ', 5)[^1];

    [Test]
    public async Task DefinitionsNameCompiledMembers()
    {
        var root = TestSupport.Input("solution");
        var workspace = Projects.Workspace.Load(root, [Path.Combine(root, "src", "Lib", "Lib.fsproj")], _ => { });
        var lib = workspace.Compilations.Single(c => c.Name == "Lib");

        var output = Path.Combine(Path.GetTempPath(), "scip-fsharp-compiled-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var dll = Path.Combine(output, lib.AssemblyName + ".dll");
            string[] arguments =
            [
                "fsc.exe", "-o:" + dll, "--target:library", "--noframework", "--nologo", "--targetprofile:netcore",
                .. lib.References.Select(r => "-r:" + r), .. lib.SourceFiles,
            ];
            var checker = FSharpChecker.Create(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
            var (diagnostics, error) = FSharpAsync.RunSynchronously(checker.Compile(arguments, null), null, null);
            await Assert.That(error is null ? "" : error.Value.ToString()).IsEmpty();
            await Assert.That(string.Join("\n", diagnostics.Where(d => d.Severity == global::FSharp.Compiler.Diagnostics.FSharpDiagnosticSeverity.Error))).IsEmpty();

            var compilation = CSharpCompilation.Create(
                "Consumer",
                references: [MetadataReference.CreateFromFile(dll), .. lib.References.Select(r => MetadataReference.CreateFromFile(r))]);
            var assembly = (IAssemblySymbol)compilation.GetAssemblyOrModuleSymbol(compilation.References.First())!;
            var compiled = new HashSet<string>(StringComparer.Ordinal);
            Collect(assembly.GlobalNamespace, "", compiled);

            var index = TestSupport.IndexCase(root).Index;
            var defined = index.Documents.Where(d => d.RelativePath.StartsWith("src/Lib/", StringComparison.Ordinal))
                .SelectMany(d => d.Symbols)
                .Select(s => s.Symbol)
                .Where(s => s.StartsWith("scip-dotnet nuget . . ", StringComparison.Ordinal))
                .Select(Descriptors)
                .Where(d => !d.EndsWith('/') && !d.EndsWith(')') && !IsActivePatternCase(d))
                .Distinct()
                .Order(StringComparer.Ordinal)
                .ToList();

            var missing = defined.Where(d => !compiled.Contains(d) && !NotInMetadata.Any(d.EndsWith)).ToList();
            await Assert.That(string.Join("\n", missing)).IsEmpty();
            await Assert.That(defined.Count).IsGreaterThan(40);
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    /// <summary><c>Module#`|A|B|`().A.</c>: a case of an active pattern, below the pattern's method.</summary>
    private static bool IsActivePatternCase(string descriptors) => descriptors.Contains("|`().", StringComparison.Ordinal) && !descriptors.EndsWith("|`().", StringComparison.Ordinal);

    /// <summary>scip-dotnet's descriptors for every type and member (innermost namespace segment only, as it does).</summary>
    private static void Collect(INamespaceOrTypeSymbol container, string prefix, HashSet<string> result)
    {
        foreach (var member in container.GetMembers())
        {
            switch (member)
            {
                case INamespaceSymbol ns:
                    Collect(ns, ns.Name + "/", result);
                    break;
                case INamedTypeSymbol type:
                    var typePrefix = prefix + Escape(type.Name) + "#";
                    result.Add(typePrefix);
                    Collect(type, typePrefix, result);
                    break;
                case IMethodSymbol method:
                    result.Add(prefix + Escape(method.Name) + "(" + Disambiguator(method) + ").");
                    break;
                case IEventSymbol e:
                    result.Add(prefix + Escape(e.Name) + "#");
                    break;
                default:
                    result.Add(prefix + Escape(member.Name) + ".");
                    break;
            }
        }
    }

    private static string Escape(string name) =>
        name.All(c => char.IsLetterOrDigit(c) || c is '_' or '+' or '-' or '$') ? name : "`" + name.Replace("`", "``", StringComparison.Ordinal) + "`";

    private static string Disambiguator(IMethodSymbol method)
    {
        var count = 0;
        foreach (var member in method.ContainingType.GetMembers())
        {
            if (SymbolEqualityComparer.Default.Equals(member, method)) return count == 0 ? "" : "+" + count;
            if (member.Name == method.Name) count++;
        }

        return "";
    }
}
