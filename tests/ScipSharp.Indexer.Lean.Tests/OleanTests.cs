using static ScipSharp.Indexer.Lean.Tests.TestSupport;

namespace ScipSharp.Indexer.Lean.Tests;

/// <summary>
/// External names resolved against the dependencies' compiled <c>.olean</c> files, read with the ScipSharp.Lean.Kernel reader
/// (testdata/oleans; the fixture package was compiled by Lean 4.36.0).
/// </summary>
public class OleanTests
{
    private const string Dep = "scip-lean lake dep 0.3.0 ";
    private const string Proj = "scip-lean lake proj 1.0 ";

    private static string Fixture(string name) => Path.Combine(TestData, "oleans", name);

    /// <summary>Indexes a fixture project with its sources as <see cref="Indexed"/> (the toolchain is never looked up).</summary>
    private static Indexed IndexFixture(string name, LeanOptions? options = null)
    {
        var dir = Fixture(name);
        var index = IndexDirectory(dir, options ?? new LeanOptions { Toolchain = false });
        var files = index.Documents.ToDictionary(d => d.RelativePath, d => File.ReadAllText(Path.Combine(dir, d.RelativePath)));
        return new Indexed(index, files);
    }

    [Test]
    public async Task OpenedDependencyNamesResolveToTheirFullNames()
    {
        var p = IndexFixture("proj");
        await Assert.That(p.Sym("Proj/Main.lean", "open Dep", "Dep")).IsEqualTo(Dep + "Dep/");
        await Assert.That(p.Sym("Proj/Main.lean", "def p", "Point")).IsEqualTo(Dep + "Dep/Point#");
        await Assert.That(p.Sym("Proj/Main.lean", "def q", "double")).IsEqualTo(Dep + "Dep/double.");
        await Assert.That(p.Sym("Proj/Main.lean", "def q", "Point.origin")).IsEqualTo(Dep + "Dep/Point#origin.");

        // constructors and fields are members of their type, as when the dependency itself is indexed
        await Assert.That(p.Sym("Proj/Main.lean", "def c", "Color.red")).IsEqualTo(Dep + "Dep/Color#red.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task ProtectedNamesNeedTheirNamespace()
    {
        var p = IndexFixture("proj");
        await Assert.That(p.Sym("Proj/Main.lean", "def q", "Dep.hidden")).IsEqualTo(Dep + "Dep/hidden.");

        // `protected def Dep.hidden`: `open Dep` does not bring `hidden` into scope
        await Assert.That(p.Sym("Proj/Main.lean", "def h", "hidden")).IsEqualTo(Ext + "hidden.");
    }

    [Test]
    public async Task ExportAliasesAndExplicitOpens()
    {
        var p = IndexFixture("proj");
        await Assert.That(p.Sym("Proj/Root.lean", "def d", "double")).IsEqualTo(Dep + "Dep/double.");
        await Assert.That(p.Sym("Proj/Root.lean", "def e", "Dep.Point.origin")).IsEqualTo(Dep + "Dep/Point#origin.");
        await Assert.That(p.Sym("Proj/Root.lean", "open Dep (Color)", "Color")).IsEqualTo(Dep + "Dep/Color#");
        await Assert.That(p.Sym("Proj/Root.lean", "def f", "Color.green")).IsEqualTo(Dep + "Dep/Color#green.");
    }

    [Test]
    public async Task ImportsAndExternalInformation()
    {
        var p = IndexFixture("proj");
        await Assert.That(p.Sym("Proj/Main.lean", "import Dep.Basic", "Dep.Basic")).IsEqualTo(Dep + "`Dep/Basic.lean`/");
        var point = p.Info(Dep + "Dep/Point#");
        await Assert.That(point.Kind).IsEqualTo(SymbolInformation.Types.Kind.Type);
        await Assert.That(point.Documentation).Contains("A point in the plane.");
        await Assert.That(p.Info(Dep + "Dep/double.").Documentation).Contains("Twice a number.");

        // the project's own declarations are unaffected
        await Assert.That(p.Sym("Proj/Main.lean", "def p", "p")).IsEqualTo(Proj + "p.");

        // Init is not in the fixture: core names stay as written
        await Assert.That(p.Sym("Proj/Main.lean", "def q", "Nat")).IsEqualTo(Ext + "Nat.");
    }

    [Test]
    public async Task WithoutOleansNamesStayAsWritten()
    {
        var p = IndexFixture("proj", new LeanOptions { Oleans = false });
        await Assert.That(p.Sym("Proj/Main.lean", "def p", "Point")).IsEqualTo(Ext + "Point.");
        await Assert.That(p.Sym("Proj/Main.lean", "def q", "Point.origin")).IsEqualTo(Ext + "Point/origin/y.");
        await Assert.That(p.Sym("Proj/Main.lean", "import Dep.Basic", "Dep.Basic")).IsEqualTo(Ext + "`Dep/Basic.lean`/");
    }

    [Test]
    public async Task PathDependenciesComeFromTheManifest()
    {
        var p = IndexFixture("pathdep");
        await Assert.That(p.Sym("Main.lean", "def twice", "Dep.double")).IsEqualTo(Dep + "Dep/double.");
    }

    [Test]
    public async Task ExplicitOleanPathsAreSearchedFirst()
    {
        var lib = Path.Combine(Fixture("proj"), ".lake", "packages", "dep", ".lake", "build", "lib", "lean");
        var p = IndexFixture("pathdep", new LeanOptions { Toolchain = false, OleanPaths = [lib] });
        await Assert.That(p.Sym("Main.lean", "def twice", "Dep.double")).IsEqualTo(Dep + "Dep/double.");
    }

    [Test]
    public async Task ParsesTheOleanOptions()
    {
        var o = LeanIndexer.ParseArguments(["--olean-path=a", "--olean-path", "b", "--no-toolchain"], TextWriter.Null, out _)!;
        await Assert.That(o.OleanPaths).IsEquivalentTo(["a", "b"]);
        await Assert.That(o.Toolchain).IsFalse();
        await Assert.That(o.Oleans).IsTrue();
        await Assert.That(LeanIndexer.ParseArguments(["--no-oleans"], TextWriter.Null, out _)!.Oleans).IsFalse();
    }

    /// <summary>
    /// With a real Lean toolchain (<c>LEAN_SYSROOT</c>, or the one in <c>lean-toolchain</c> under elan): core names resolve
    /// into package <c>lean4</c>. Skipped where no toolchain is installed.
    /// </summary>
    [Test]
    public async Task CoreNamesResolveAgainstAnInstalledToolchain()
    {
        var sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT");
        var lib = !string.IsNullOrEmpty(sysroot) ? Path.Combine(sysroot, "lib", "lean") : LeanProjectIndexer.ToolchainLib(Fixture("toolchain"));
        if (lib is null || !File.Exists(Path.Combine(lib, "Init", "Prelude.olean")))
        {
            Skip.Test("no Lean toolchain installed (set LEAN_SYSROOT or install the lean-toolchain version with elan)");
            return;
        }

        var p = Build(new()
        {
            ["A.lean"] = """
                open Nat in
                def s : Nat := succ 0
                def t : Bool := true
                def l : Nat := List.length [1]
                """,
        }, Opts with { Toolchain = false, OleanPaths = [lib] });
        var core = p.Sym("A.lean", "def s", "succ")!;
        await Assert.That(core).StartsWith("scip-lean . lean4 ");
        await Assert.That(core).EndsWith(" Nat#succ.");
        await Assert.That(p.Sym("A.lean", "def t", "true")).EndsWith(" Bool#true.");
        await Assert.That(p.Sym("A.lean", "def l", "List.length")).EndsWith(" List#length.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }
}
