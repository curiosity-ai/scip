namespace ScipSharp.Indexer.Lean.Tests;

public class ArgumentTests
{
    [Test]
    public async Task ParsesOptions()
    {
        var o = LeanIndexer.ParseArguments(["--package-name=x", "--package-version", "2", "--auto-implicit=false", "--exclude", "test"], TextWriter.Null, out var help);
        await Assert.That(help).IsFalse();
        await Assert.That(o!.PackageName).IsEqualTo("x");
        await Assert.That(o.PackageVersion).IsEqualTo("2");
        await Assert.That(o.AutoImplicit == false).IsTrue();
        await Assert.That(o.Exclude).IsEquivalentTo(["test"]);
    }

    [Test]
    public async Task RejectsUnknownOptions()
    {
        await Assert.That(LeanIndexer.ParseArguments(["--bogus"], TextWriter.Null, out _)).IsNull();
        await Assert.That(LeanIndexer.ParseArguments(["--auto-implicit=maybe"], TextWriter.Null, out _)).IsNull();
        LeanIndexer.ParseArguments(["-h"], TextWriter.Null, out var help);
        await Assert.That(help).IsTrue();
    }

    [Test]
    public async Task LakefileGivesPackageCoordinates()
    {
        var p = TestSupport.Build(new()
        {
            ["lakefile.toml"] = "name = \"demo\"\nversion = \"0.2.0\"\nsrcDir = \"src\"\n",
            ["src/Demo/A.lean"] = "def a : Nat := 1\n",
            [".lake/packages/mathlib/Mathlib.lean"] = "def ignored : Nat := 1\n",
        });
        await Assert.That(p.Index.Documents.Select(static d => d.RelativePath)).IsEquivalentTo(["src/Demo/A.lean"]);
        await Assert.That(p.Sym("src/Demo/A.lean", "def a", "a")).IsEqualTo("scip-lean lake demo 0.2.0 a.");
        await Assert.That(p.Doc("src/Demo/A.lean").Occurrences.First().Symbol).IsEqualTo("scip-lean lake demo 0.2.0 `Demo/A.lean`/");
        await Assert.That(p.Index.Metadata.ToolInfo.Name).IsEqualTo("scip-lean");
    }
}
