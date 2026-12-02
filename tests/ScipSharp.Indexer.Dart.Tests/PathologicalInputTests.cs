using System.Text;

namespace ScipSharp.Indexer.Dart.Tests;

/// <summary>Inputs that used to crash the indexer, overflow the stack or make it quadratic.</summary>
public class PathologicalInputTests
{
    private static Document Index(string source)
    {
        var root = Fixtures.TempPackage("demo", new() { ["lib/a.dart"] = source });
        return DartIndexer.Build(root).Documents.Single(d => d.RelativePath == "lib/a.dart");
    }

    [Test]
    public async Task LeadingMemberAccessDoesNotCrash()
    {
        // `.x` as the first tokens: the missing receiver used to be looked up as a null name.
        var doc = Index(".x;\nclass A {}\n");
        await Assert.That(doc.Symbols.Any(s => s.Symbol.EndsWith("A#", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    [Timeout(20_000)]
    public async Task ClassWithThousandsOfMembersIsLinear(CancellationToken ct)
    {
        // Generated bindings: one class, thousands of members referencing each other (member lookups were linear).
        const int N = 3000;
        var sb = new StringBuilder("class Big {\n");
        for (var i = 0; i < N; i++)
        {
            sb.Append($"  int f{i} = {i};\n  int g{i}(int a) {{ final y = f{i} + a; return g{(i + 1) % N}(y) + f{(i + 3) % N}; }}\n");
        }

        sb.Append("}\n");
        var doc = Index(sb.ToString());
        await Assert.That(doc.Symbols.Count(s => s.Symbol.Contains("Big#g", StringComparison.Ordinal))).IsEqualTo(N);
    }

    [Test]
    [Timeout(20_000)]
    public async Task LongMemberChainsAndClosureListsAreLinear(CancellationToken ct)
    {
        // Every member of `.toString().trim()...` used to re-walk the rest of the chain; every closure of the list
        // re-scanned the block up to itself.
        var source = "void main() {\n  final sb = StringBuffer();\n  final y = sb" + string.Concat(Enumerable.Repeat(".toString().trim()", 3000)) + ";\n"
            + "  final fs = [" + string.Join(", ", Enumerable.Range(0, 10_000).Select(i => $"(a) => a + {i}")) + "];\n}\n";
        var doc = Index(source);
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.Contains("String#trim", StringComparison.Ordinal))).IsEqualTo(3000);
    }

    [Test]
    public async Task DeeplyNestedInterpolationDoesNotOverflowTheStack()
    {
        var source = "void main() {\n  var a = 1;\n  print('" + string.Concat(Enumerable.Repeat("${'", 20_000)) + "a"
            + string.Concat(Enumerable.Repeat("'}", 20_000)) + "');\n}\nclass After {}\n";
        Document? doc = null;
        var thread = new Thread(() => doc = Index(source), 1024 * 1024); // a thread-pool sized stack
        thread.Start();
        thread.Join();
        await Assert.That(doc).IsNotNull();
    }

    [Test]
    [Timeout(60_000)]
    public async Task SuperMemberLookupsInDeepHierarchiesAreNotQuadratic(CancellationToken ct)
    {
        // `super.x` asked every supertype for x, and each of those walked its own supertypes: n^2 per access when no
        // supertype has the member.
        const int n = 500;
        const int accesses = 3_000;
        var sb = new StringBuilder("class C0 {\n  int f = 0;\n}\n");
        for (var i = 1; i <= n; i++)
        {
            sb.Append($"class C{i} extends C{i - 1} {{}}\n");
        }

        sb.Append($"class D extends C{n} {{\n  void m() {{\n");
        for (var i = 0; i < accesses; i++)
        {
            sb.Append("    super.missing;\n    super.f;\n");
        }

        sb.Append("  }\n}\n");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var doc = Index(sb.ToString());
        sw.Stop();
        await Assert.That(doc.Occurrences.Count(o => o.Symbol.EndsWith("C0#f.", StringComparison.Ordinal))).IsEqualTo(accesses + 1);
        await Assert.That(sw.Elapsed.TotalSeconds).IsLessThan(4);
    }

    [Test]
    public async Task EveryLibraryOfAnExportCycleExportsTheWholeCycle()
    {
        // a exports b and d, b exports a. Building a's exports meets a again inside b, which then got only a's own
        // declarations; that partial answer was cached as b's exports, so `D` was not visible through b.
        var dep = Path.Combine(Path.GetTempPath(), "scip-dart-tests", Guid.NewGuid().ToString("N"));
        foreach (var (path, content) in new Dictionary<string, string>
        {
            ["pubspec.yaml"] = "name: dep\nversion: 2.0.0\n",
            ["lib/a.dart"] = "export 'b.dart';\nexport 'd.dart';\nclass A {}\n",
            ["lib/b.dart"] = "export 'a.dart';\nclass B {}\n",
            ["lib/d.dart"] = "class D {}\n",
        })
        {
            var full = Path.Combine(dep, path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, content);
        }

        var root = Fixtures.TempPackage("demo", new()
        {
            [".dart_tool/package_config.json"] = $$"""{"configVersion": 2, "packages": [{"name": "dep", "rootUri": "{{new Uri(dep).AbsoluteUri}}", "packageUri": "lib/"}]}""",
            ["lib/a_user.dart"] = "import 'package:dep/a.dart';\nA a1 = A();\nB b1 = B();\nD d1 = D();\n",
            ["lib/b_user.dart"] = "import 'package:dep/b.dart';\nA a2 = A();\nB b2 = B();\nD d2 = D();\n",
        });
        var index = DartIndexer.Build(root);
        foreach (var file in (string[])["lib/a_user.dart", "lib/b_user.dart"])
        {
            var doc = index.Documents.Single(d => d.RelativePath == file);
            foreach (var type in (string[])["/A#", "/B#", "/D#"])
            {
                await Assert.That(doc.Occurrences.Any(o => o.Symbol.Contains(type, StringComparison.Ordinal) && o.Symbol.Contains("dep", StringComparison.Ordinal))).IsTrue()
                    .Because($"{file} sees {type}");
            }
        }
    }
}
