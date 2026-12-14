using ScipSharp.Cli.Linting;
using ScipSharp.Indexer.Go.Loading;

namespace ScipSharp.Indexer.Go.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new GoIndexer().Name).IsEqualTo("go");
        await Assert.That(new GoIndexer().UpstreamProject).IsEqualTo("scip-go");
    }

    /// <summary>Port of scip-go's TestIndexTestPackages.</summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task IndexesTestPackagesUnlessSkipped(bool skipTests)
    {
        using var p = new TestProject(new Dictionary<string, string>
        {
            ["go.mod"] = "module example.test\ngo 1.26\n",
            ["main.go"] = "package main\nfunc main() {}\nfunc F() {}\n",
            ["main_test.go"] = "package main\nimport \"testing\"\nfunc TestF(t *testing.T) { F() }\n",
            ["external_test.go"] = "package main_test\nimport \"testing\"\nfunc TestExternal(t *testing.T) {}\n",
        });
        var index = p.Index(skipTests);
        var paths = index.Documents.Select(d => d.RelativePath).Order(StringComparer.Ordinal).ToList();
        var want = skipTests ? new List<string> { "main.go" } : ["external_test.go", "main.go", "main_test.go"];
        await Assert.That(paths).IsEquivalentTo(want);
    }

    /// <summary>
    /// Port of scip-go's TestTestRole, in scip-go's mode (<c>--upstream-compat</c>): every reference is <c>ReadAccess</c>. With
    /// occurrence roles on (the default) only data is read or written, see OccurrenceRoleTests.
    /// </summary>
    [Test]
    public async Task MarksOccurrencesInTestFilesWithTheTestRole()
    {
        using var p = new TestProject(new Dictionary<string, string>
        {
            ["go.mod"] = "module example.test/lib\ngo 1.26\n",
            ["lib.go"] = "package lib\nfunc Add(a, b int) int { return a + b }\nfunc Double(a int) int { return Add(a, a) }\n",
            ["lib_test.go"] = "package lib\nimport \"testing\"\nfunc helper() int { return Add(1, 2) }\nfunc TestAdd(t *testing.T) { helper() }\n",
            ["external_test.go"] = "package lib_test\nimport (\n\t\"testing\"\n\t\"example.test/lib\"\n)\nfunc TestExternal(t *testing.T) { lib.Add(1, 2) }\n",
        });
        var index = p.Index(occurrenceRoles: false);
        foreach (var doc in index.Documents)
        {
            var isTest = doc.RelativePath.EndsWith("_test.go", StringComparison.Ordinal);
            foreach (var occ in doc.Occurrences)
            {
                await Assert.That(((occ.SymbolRoles & (int)SymbolRole.Test) != 0) == isTest).IsTrue();
            }
        }

        (string Path, string Suffix, SymbolRole Roles)[] cases =
        [
            ("lib.go", "/Add().", SymbolRole.Definition),
            ("lib.go", "/Add().", SymbolRole.ReadAccess),
            ("lib_test.go", "/TestAdd().", SymbolRole.Definition | SymbolRole.Test),
            ("lib_test.go", "/helper().", SymbolRole.Definition | SymbolRole.Test),
            ("lib_test.go", "/helper().", SymbolRole.ReadAccess | SymbolRole.Test),
            ("lib_test.go", "/Add().", SymbolRole.ReadAccess | SymbolRole.Test),
            ("external_test.go", "/TestExternal().", SymbolRole.Definition | SymbolRole.Test),
            ("external_test.go", "/Add().", SymbolRole.ReadAccess | SymbolRole.Test),
        ];
        foreach (var (path, suffix, roles) in cases)
        {
            var wantDef = (roles & SymbolRole.Definition) != 0;
            var got = index.Documents.Where(d => d.RelativePath == path)
                .SelectMany(d => d.Occurrences)
                .Where(o => o.Symbol.EndsWith(suffix, StringComparison.Ordinal) && ((o.SymbolRoles & (int)SymbolRole.Definition) != 0) == wantDef)
                .Select(o => (SymbolRole)o.SymbolRoles)
                .ToList();
            await Assert.That(got).IsEquivalentTo(new List<SymbolRole> { roles });
        }
    }

    public static IEnumerable<string> SnapshotCases() => SnapshotHarness.Cases();

    /// <summary>The CLI's default output (with SymbolInformation for referenced dependency symbols) is lint-clean.</summary>
    [Test]
    [MethodDataSource(nameof(SnapshotCases))]
    public async Task SnapshotCasesAreLintClean(string testCase)
    {
        var index = new Indexing.GoProjectIndexer(new Indexing.GoIndexOptions
        {
            ModuleRoot = Path.Combine(SnapshotHarness.InputDir, testCase),
            ModuleVersion = "0.1.test",
            GoStdlibVersion = "go1.22",
        }).Build();
        var diagnostics = IndexLinter.Lint(index).Select(d => d.Message).ToList();
        await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    public async Task CliWritesALintCleanIndexAndPrintsHelp()
    {
        var output = Path.Combine(Path.GetTempPath(), $"scip-go-{Guid.NewGuid():N}.scip");
        try
        {
            var indexer = new GoIndexer();
            var code = await indexer.IndexAsync(
                new ScipSharp.Indexing.IndexerOptions(Path.Combine(SnapshotHarness.InputDir, "embedded"), output, ["--module-version=v1", "--go-version=go1.22", "-q"]),
                CancellationToken.None);
            await Assert.That(code).IsEqualTo(0);
            var index = Index.Parser.ParseFrom(File.ReadAllBytes(output));
            await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-go");
            await Assert.That(index.Metadata.TextDocumentEncoding).IsEqualTo(TextEncoding.Utf8);
            await Assert.That(index.Documents.Count).IsEqualTo(4);
            await Assert.That(index.Documents.All(d => d.PositionEncoding == PositionEncoding.Utf8CodeUnitOffsetFromLineStart)).IsTrue();
            await Assert.That(IndexLinter.Lint(index)).IsEmpty();
            await Assert.That(await indexer.IndexAsync(new ScipSharp.Indexing.IndexerOptions(".", output, ["--help"]), CancellationToken.None)).IsEqualTo(0);
            await Assert.That(await indexer.IndexAsync(new ScipSharp.Indexing.IndexerOptions(".", output, ["--no-such-flag"]), CancellationToken.None)).IsEqualTo(1);
        }
        finally
        {
            File.Delete(output);
        }
    }

    [Test]
    public async Task ResolvesDependenciesFromTheModuleCacheAndReplacements()
    {
        using var p = new TestProject(new Dictionary<string, string>
        {
            ["go.mod"] = "module example.com/app\n\ngo 1.22\n\nrequire (\n\texample.com/dep v1.2.3\n\texample.com/pseudo v0.0.0-20240102030405-abcdefabcdef\n\texample.com/Upper v1.0.0+incompatible\n\texample.com/missing v0.1.0\n)\n\nreplace example.com/local => ./local\n",
            ["main.go"] = """
                package main

                import (
                	"example.com/dep/sub"
                	"example.com/pseudo"
                	"example.com/Upper"
                	"example.com/missing/pkg"
                	"example.com/local"
                )

                func main() {
                	var t sub.Thing
                	t.Run()
                	t.Make().Method()
                	pseudo.F()
                	_ = upper.V
                	pkg.DoSomething()
                	var m pkg.Missing
                	_ = m
                	local.G()
                }
                """,
            ["local/go.mod"] = "module example.com/local\n",
            ["local/local.go"] = "package local\nfunc G() {}\n",
            ["modcache/example.com/dep@v1.2.3/sub/sub.go"] = "package sub\nimport \"example.com/trans\"\ntype Thing struct{}\nfunc (Thing) Run() {}\nfunc (Thing) Make() trans.Value { return trans.Value{} }\n",
            ["modcache/example.com/dep@v1.2.3/go.mod"] = "module example.com/dep\n\nrequire example.com/trans v0.5.0\n",
            ["modcache/example.com/trans@v0.5.0/t.go"] = "package trans\ntype Value struct{}\nfunc (Value) Method() {}\n",
            ["modcache/example.com/pseudo@v0.0.0-20240102030405-abcdefabcdef/p.go"] = "package pseudo\nfunc F() {}\n",
            ["modcache/example.com/!upper@v1.0.0+incompatible/u.go"] = "package upper\nvar V = 1\n",
        });
        var index = new Indexing.GoProjectIndexer(new Indexing.GoIndexOptions
        {
            ModuleRoot = p.Root,
            ModuleVersion = "v0",
            GoModCache = Path.Combine(p.Root, "modcache"),
        }).Build();
        var main = index.Documents.Single(d => d.RelativePath == "main.go");
        var symbols = main.Occurrences.Select(o => o.Symbol).ToHashSet(StringComparer.Ordinal);
        await Assert.That(symbols).Contains("scip-go gomod example.com/dep v1.2.3 `example.com/dep/sub`/Thing#Run().");
        await Assert.That(symbols).Contains("scip-go gomod example.com/pseudo abcdefabcdef `example.com/pseudo`/F().");
        await Assert.That(symbols).Contains("scip-go gomod example.com/Upper v1.0.0 `example.com/Upper`/V.");
        await Assert.That(symbols).Contains("scip-go gomod example.com/local v0 `example.com/local`/G().");
        // Required only by a dependency's go.mod (minimal version selection, simplified).
        await Assert.That(symbols).Contains("scip-go gomod example.com/trans v0.5.0 `example.com/trans`/Value#Method().");
        // Sources of example.com/missing are not on disk: references still get best-effort symbols.
        await Assert.That(symbols).Contains("scip-go gomod example.com/missing v0.1.0 `example.com/missing/pkg`/DoSomething().");
        await Assert.That(symbols).Contains("scip-go gomod example.com/missing v0.1.0 `example.com/missing/pkg`/Missing#");
        await Assert.That(IndexLinter.Lint(index)).IsEmpty();
    }

    [Test]
    public async Task HonoursBuildConstraintsAndVendoring()
    {
        using var p = new TestProject(new Dictionary<string, string>
        {
            ["go.mod"] = "module example.com/app\n\ngo 1.22\n\nrequire example.com/v v1.0.0\n",
            ["a.go"] = "package app\nimport \"example.com/v\"\nvar X = v.Y\n",
            ["a_windows.go"] = "package app\nvar W = 1\n",
            ["a_linux_amd64.go"] = "package app\nvar L = 1\n",
            ["b.go"] = "//go:build ignore\n\npackage app\nvar Ignored = 1\n",
            ["c.go"] = "// +build linux,!cgo\n\npackage app\nvar C = 1\n",
            ["vendor/modules.txt"] = "# example.com/v v1.0.0\n## explicit\nexample.com/v\n",
            ["vendor/example.com/v/v.go"] = "package v\nvar Y = 2\n",
        });
        var index = p.Index();
        var paths = index.Documents.Select(d => d.RelativePath).Order(StringComparer.Ordinal).ToList();
        await Assert.That(paths).IsEquivalentTo(new List<string> { "a.go", "a_linux_amd64.go", "c.go" });
        var a = index.Documents.Single(d => d.RelativePath == "a.go");
        await Assert.That(a.Occurrences.Any(o => o.Symbol == "scip-go gomod example.com/v v1.0.0 `example.com/v`/Y.")).IsTrue();
    }

    [Test]
    [Arguments("v0.0.0-20180920160851-f15b22f93c73", "f15b22f93c73")]
    [Arguments("v0.3.1-0.20230414160720-beea233bdc0b", "beea233bdc0b")]
    [Arguments("v2.0.0-20180818164646-67afb5ed74ec", "67afb5ed74ec")]
    [Arguments("v1.1.1", "v1.1.1")]
    [Arguments("v1.0.0-beta.1", "v1.0.0-beta.1")]
    [Arguments("v0.0.0", "v0.0.0")]
    [Arguments("v2.0.0+incompatible", "v2.0.0")]
    [Arguments("", ".")]
    public async Task NormalizesModuleVersionsLikeUpstream(string raw, string normalized) =>
        await Assert.That(Loader.NormalizeVersion(raw)).IsEqualTo(normalized);

    [Test]
    public async Task ComparesSemanticVersions()
    {
        await Assert.That(Loader.CompareSemver("v1.10.0", "v1.9.9")).IsGreaterThan(0);
        await Assert.That(Loader.CompareSemver("v1.0.0-rc.1", "v1.0.0")).IsLessThan(0);
        await Assert.That(Loader.CompareSemver("v1.0.0-rc.10", "v1.0.0-rc.2")).IsGreaterThan(0);
        await Assert.That(Loader.CompareSemver("v2.0.0+incompatible", "v2.0.0")).IsEqualTo(0);
    }

    [Test]
    public async Task ParsesGoModAndBuildConstraints()
    {
        var mod = GoMod.Parse("""
            module example.com/m // comment

            go 1.23.1
            toolchain go1.24.0

            require (
            	golang.org/x/text v0.14.0 // indirect
            	example.com/a v1.0.0
            )

            replace example.com/a => ../a
            replace example.com/b v1.0.0 => example.com/c v1.1.0
            """);
        await Assert.That(mod.Module).IsEqualTo("example.com/m");
        await Assert.That(mod.GoVersion).IsEqualTo("1.23.1");
        await Assert.That(mod.Require.Count).IsEqualTo(2);
        await Assert.That(mod.Replace[0].IsLocal).IsTrue();
        await Assert.That(mod.Replace[1].New).IsEqualTo(new ModuleVersion("example.com/c", "v1.1.0"));
        await Assert.That(GoMod.Escape("github.com/BurntSushi/toml")).IsEqualTo("github.com/!burnt!sushi/toml");

        var linux = new BuildContext { GOOS = "linux", GOARCH = "amd64", ReleaseMinor = 22 };
        await Assert.That(linux.ShouldBuild("//go:build (linux || darwin) && !386\n\npackage p"u8.ToArray())).IsTrue();
        await Assert.That(linux.ShouldBuild("//go:build go1.23\n\npackage p"u8.ToArray())).IsFalse();
        await Assert.That(linux.ShouldBuild("//go:build unix && go1.21\n\npackage p"u8.ToArray())).IsTrue();
        await Assert.That(linux.ShouldBuild("// +build windows\n\npackage p"u8.ToArray())).IsFalse();
        await Assert.That(linux.GoodOSArchFile("x_windows_amd64.go")).IsFalse();
        await Assert.That(linux.GoodOSArchFile("x_linux_test.go")).IsTrue();
        await Assert.That(linux.GoodOSArchFile("linux.go")).IsTrue();
    }

    [Test]
    public async Task IndexesWithoutAGoInstallation()
    {
        using var p = new TestProject("package main\n\nimport \"fmt\"\n\nfunc main() { fmt.Println(\"hi\") }\n");
        var index = new Indexing.GoProjectIndexer(new Indexing.GoIndexOptions
        {
            ModuleRoot = p.Root,
            ModuleVersion = "v0",
            GoStdlibVersion = "go1.24",
            GoRoot = Path.Combine(p.Root, "no-such-goroot"),
        }).Build();
        var symbols = index.Documents.Single().Occurrences.Select(o => o.Symbol).ToList();
        await Assert.That(symbols).Contains("scip-go gomod github.com/golang/go/src go1.24 fmt/");
        await Assert.That(symbols).Contains("scip-go gomod github.com/golang/go/src go1.24 fmt/Println().");

        await Assert.That(IndexLinter.Lint(index)).IsEmpty();
    }
}
