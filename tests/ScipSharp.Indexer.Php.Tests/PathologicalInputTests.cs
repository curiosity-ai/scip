using System.Text;

namespace ScipSharp.Indexer.Php.Tests;

/// <summary>Inputs that used to overflow the stack, hang, or take exponential/quadratic time.</summary>
public class PathologicalInputTests
{
    private static (Index Index, List<string> Warnings) Build(params (string Path, string Content)[] files)
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-php-patho-" + Guid.NewGuid().ToString("N"));
        foreach (var (name, content) in files)
        {
            var p = Path.Combine(dir, name);
            Directory.CreateDirectory(Path.GetDirectoryName(p)!);
            File.WriteAllText(p, content);
        }

        var warnings = new List<string>();
        var index = new PhpProjectIndexer(dir, "t", [], "8.4.0", warnings.Add).Build();
        return (index, warnings);
    }

    private static string Repeat(string s, int n) => string.Concat(Enumerable.Repeat(s, n));

    private const string Ok = "<?php\nclass Ok { public function f(): void { $this->f(); } }\n";

    [Test]
    public async Task DeeplyNestedFilesAreSkippedNotCrashing()
    {
        var (index, warnings) = Build(
            ("parens.php", "<?php\n$x = " + Repeat("(", 50_000) + "1" + Repeat(")", 50_000) + ";\n"),
            ("arrays.php", "<?php\n$x = " + Repeat("[", 50_000) + Repeat("]", 50_000) + ";\n"),
            ("ifs.php", "<?php\n" + Repeat("if ($a) {", 50_000) + Repeat("}", 50_000) + "\n"),
            ("unary.php", "<?php\n$x = " + Repeat("!", 50_000) + "$a;\n"),
            ("interp.php", "<?php\n" + Repeat("$a = \"{$b;\n", 20_000)),
            ("ok.php", Ok));
        await Assert.That(warnings.Count(w => w.Contains("too deep", StringComparison.Ordinal))).IsEqualTo(5);
        await Assert.That(index.Documents.Any(d => d.RelativePath == "ok.php")).IsTrue();
    }

    [Test]
    public async Task LongChainsAreLinear()
    {
        const int n = 10_000;
        var (index, _) = Build(
            ("chain.php", "<?php\nclass A {\n    public A $p;\n    public function m(): A { return $this; }\n    public function f() {\n"
                + "        $this" + Repeat("->m()", n) + ";\n        $this" + Repeat("->p", n) + ";\n        $s = 'x'" + Repeat(" . 'x'", n) + ";\n    }\n}\n"));
        var doc = index.Documents.Single();
        // every link of the chains resolves to the method / property
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.EndsWith("A#m().", StringComparison.Ordinal))).IsEqualTo(n + 1);
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.EndsWith("A#$p.", StringComparison.Ordinal))).IsEqualTo(n + 1);
    }

    /// <summary>
    /// <c>(new C0)->m0()->m1()->...</c> where every <c>m{i}</c> returns a class of its own dependency file: each link
    /// loads a file while its chain prefix is being typed.
    /// </summary>
    private static (string Path, string Content)[] DependencyChain(int n, bool inParent = false)
    {
        var files = new List<(string, string)>
        {
            ("composer.json", "{ \"name\": \"t/t\", \"autoload\": { \"files\": [\"src/main.php\"] } }"),
            ("vendor/composer/installed.php", "<?php return array('root' => array('name' => 't/t', 'reference' => 'r', 'install_path' => __DIR__ . '/../../'),"
                + " 'versions' => array('dep/dep' => array('reference' => 'abc', 'install_path' => __DIR__ . '/../dep')));\n"),
            ("vendor/composer/autoload_classmap.php", "<?php\n$vendorDir = dirname(__DIR__);\n$baseDir = dirname($vendorDir);\nreturn array(\n"
                + "    'C0' => $baseDir . '/src/main.php',\n"
                + string.Concat(Enumerable.Range(1, n).Select(i => $"    'C{i}' => $vendorDir . '/dep/C{i}.php',\n    'P{i}' => $vendorDir . '/dep/P{i}.php',\n")) + ");\n"),
            ("src/main.php", "<?php\nclass C0 { public function m0(): C1 { return new C1(); } }\nfunction f() {\n    $x = (new C0)"
                + string.Concat(Enumerable.Range(0, n).Select(i => $"->m{i}()")) + ";\n}\n"),
        };
        for (var i = 1; i <= n; i++)
        {
            var method = $"public function m{i}(): C{i + 1} {{ return new C{i + 1}(); }}";
            files.Add(($"vendor/dep/C{i}.php", inParent ? $"<?php\nclass C{i} extends P{i} {{}}\n" : $"<?php\nclass C{i} {{ {method} }}\n"));
            files.Add(($"vendor/dep/P{i}.php", inParent ? $"<?php\nclass P{i} {{ {method} }}\n" : $"<?php\nclass P{i} {{}}\n"));
        }

        return [.. files];
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ChainThroughDependencyFilesResolvesEveryLink(bool inParent)
    {
        // Every link loads a dependency file (the class or, with inParent, its parent) while the prefix is being typed:
        // a guard that the results computed across those loads are complete.
        const int n = 60;
        var (index, _) = Build(DependencyChain(n, inParent));
        var doc = index.Documents.Single(d => d.RelativePath == "src/main.php");
        for (var i = 1; i < n; i++)
        {
            var suffix = $"{(inParent ? 'P' : 'C')}{i}#m{i}().";
            await Assert.That(doc.Occurrences.Count(o => o.Symbol.EndsWith(suffix, StringComparison.Ordinal))).IsEqualTo(1);
        }
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ChainThroughManyDependencyFilesIsNotQuadratic(bool inParent)
    {
        const int n = 1_500;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var (index, _) = Build(DependencyChain(n, inParent));
        sw.Stop();
        var doc = index.Documents.Single(d => d.RelativePath == "src/main.php");
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.Contains("#m", StringComparison.Ordinal))).IsEqualTo(n + 1); // and the definition of m0
        await Assert.That(sw.Elapsed.TotalSeconds).IsLessThan(10);
    }

    [Test]
    public async Task SymlinkTreeResolvesEachLinkOnce()
    {
        // l{k} -> <dir>/l{k+1}/l{k+1}, l{n} -> <dir>: every link names the next one twice, so resolving l0 without a
        // memo was 2^n resolutions.
        const int n = 24;
        var dir = Path.Combine(Path.GetTempPath(), "scip-php-links-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            Directory.CreateSymbolicLink(Path.Combine(dir, $"l{n}"), dir);
            for (var k = n - 1; k >= 0; k--)
            {
                Directory.CreateSymbolicLink(Path.Combine(dir, $"l{k}"), Path.Combine(dir, $"l{k + 1}", $"l{k + 1}"));
            }

            File.WriteAllText(Path.Combine(dir, "f.txt"), "x");
            Directory.CreateSymbolicLink(Path.Combine(dir, "loop"), Path.Combine(dir, "loop", "loop"));
            var fs = new ScipSharp.Indexer.Php.Composer.PhpFs();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var real = fs.Realpath(Path.Combine(dir, "l0", "f.txt"));
            var loop = fs.Realpath(Path.Combine(dir, "loop", "f.txt"));
            sw.Stop();
            await Assert.That(real).IsEqualTo(Path.Combine(new ScipSharp.Indexer.Php.Composer.PhpFs().Realpath(dir)!, "f.txt"));
            await Assert.That(loop).IsNull();
            await Assert.That(sw.Elapsed.TotalSeconds).IsLessThan(2);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Test]
    public async Task DiamondAndCyclicHierarchiesAreNotExponential()
    {
        var src = new StringBuilder("<?php\ninterface I0 {}\ntrait T0 {}\n");
        for (var i = 1; i < 200; i++)
        {
            src.Append($"interface I{i} extends I{i - 1}, I{Math.Max(i - 2, 0)} {{}}\n");
            src.Append($"trait T{i} {{ use T{i - 1}, T{Math.Max(i - 2, 0)}; }}\n");
        }

        src.Append("class X implements I199 { use T199; public function f() { $this->g(); X::h(); } }\n");
        src.Append("class P extends Q {} class Q extends P { public function f() { $this->g(); } }\n");
        var (index, _) = Build(("h.php", src.ToString()));
        await Assert.That(index.Documents.Count).IsEqualTo(1);
    }

    [Test]
    public async Task LongWhitespaceInDocCommentDoesNotBacktrack()
    {
        // `(\s+)?\*/$` used to be retried at every offset of the run: ~30 s for 200k spaces.
        var (index, _) = Build(("d.php", "<?php\nclass A {\n    /** doc" + new string(' ', 200_000) + "x\n     */\n    public function f() {}\n}\n"));
        var info = index.Documents.Single().Symbols.Single(s => s.Symbol.EndsWith("A#f().", StringComparison.Ordinal));
        await Assert.That(info.Documentation.Any(d => d.Contains("doc", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task UnterminatedHeredocsDoNotRescanTheFile()
    {
        var (index, _) = Build(("h.php", "<?php\n" + Repeat("$a = <<<EOT\nabc\n", 30_000)), ("ok.php", Ok));
        await Assert.That(index.Documents.Any(d => d.RelativePath == "ok.php")).IsTrue();
    }
}
