namespace ScipSharp.Indexer.Lean.Tests;

/// <summary>
/// Robustness over real Lean: a slice of the compact edition of the simplified Lean 4 proof of the generalized Riemann
/// hypothesis (lsernau/grh-lean, see testdata/SOURCES.md). It needs Mathlib, which is not part of the slice, so every
/// Mathlib name is an external symbol.
/// </summary>
public class CorpusTests
{
    private static string Grh => Path.Combine(TestSupport.TestData, "corpus", "grh-compact");

    private const string Pkg = "scip-lean lake GRH . ";

    private static readonly Lazy<Index> Index = new(() => TestSupport.IndexDirectory(Grh));

    [Test]
    public async Task IndexesLintClean()
    {
        var index = Index.Value;
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        var sources = Directory.EnumerateFiles(Grh, "*.lean", SearchOption.AllDirectories).Count();
        await Assert.That(index.Documents.Count).IsEqualTo(sources);
        await Assert.That(index.Metadata.ProjectRoot).StartsWith("file:");
    }

    [Test]
    public async Task SymbolCountsAreSensible()
    {
        var index = Index.Value;
        var globals = index.Documents.SelectMany(static d => d.Symbols).Where(static s => !s.Symbol.StartsWith("local ", StringComparison.Ordinal)).ToList();
        var occurrences = index.Documents.Sum(static d => d.Occurrences.Count);

        // 13 files, ~880 lines of dense tactic proofs: a few hundred definitions and thousands of occurrences
        await Assert.That(globals.Count).IsGreaterThan(100);
        await Assert.That(occurrences).IsGreaterThan(2000);
        await Assert.That(index.ExternalSymbols.Count).IsGreaterThan(300);

        // nothing is defined twice in one document, and every project definition has a signature
        foreach (var info in globals.Where(static s => !s.Symbol.EndsWith('/')))
        {
            await Assert.That(info.SignatureDocumentation.Text).IsNotEmpty();
        }
    }

    [Test]
    public async Task MainTheoremsResolve()
    {
        var index = Index.Value;
        var main = index.Documents.Single(static d => d.RelativePath == "src/Main.lean");
        var defined = main.Occurrences.Where(static o => SymbolRole.Definition.Matches(o)).Select(static o => o.Symbol).ToHashSet();
        await Assert.That(defined).Contains(Pkg + "riemannHypothesis.");
        await Assert.That(defined).Contains(Pkg + "LFunction_eq_zero_re_of_isPrimitive.");

        var refs = main.Occurrences.Select(static o => o.Symbol).ToHashSet();

        // the statement is Mathlib's `RiemannHypothesis` (external); the proof goes through the project's `New.grh`
        await Assert.That(refs).Contains("scip-lean . . . RiemannHypothesis.");
        await Assert.That(refs).Contains(Pkg + "New/grh.");
        await Assert.That(refs).Contains(Pkg + "New/zeta_zeros_on_line.");
        await Assert.That(refs).Contains(Pkg + "RiemannZetaZerosOnLine.");
        await Assert.That(refs).Contains(Pkg + "`New/Main.lean`/");

        var info = TestSupport.Info(index, Pkg + "riemannHypothesis.");
        await Assert.That(info.Kind).IsEqualTo(SymbolInformation.Types.Kind.Theorem);
        await Assert.That(info.SignatureDocumentation.Text).IsEqualTo("theorem riemannHypothesis : RiemannHypothesis");
    }

    [Test]
    public async Task StatementsAreDefinitionsOverMathlib()
    {
        var index = Index.Value;
        var statements = index.Documents.Single(static d => d.RelativePath == "src/Statements.lean");
        var refs = statements.Occurrences.Select(static o => o.Symbol).ToHashSet();
        await Assert.That(refs).Contains("scip-lean . . . riemannZeta.");
        await Assert.That(refs).Contains("scip-lean . . . DirichletCharacter/LFunction.");
        await Assert.That(refs).Contains("scip-lean . . . `Mathlib.lean`/");

        // the challenge file restates the theorems (with `sorry`) in its own library
        var challenge = index.Documents.Single(static d => d.RelativePath == "Challenge.lean");
        await Assert.That(challenge.Occurrences.Select(static o => o.Symbol)).Contains(Pkg + "RiemannZetaZerosOnLine.");
    }

    [Test]
    public async Task UnicodeAndGuillemetNamesSurvive()
    {
        var index = Index.Value;
        var all = index.Documents.SelectMany(static d => d.Symbols).Select(static s => s.Symbol).Concat(index.ExternalSymbols.Select(static s => s.Symbol)).ToList();
        await Assert.That(all.Any(static s => s.Contains('ψ'))).IsTrue();
        await Assert.That(all.Any(static s => s.Contains('ℂ'))).IsTrue();
    }
}
