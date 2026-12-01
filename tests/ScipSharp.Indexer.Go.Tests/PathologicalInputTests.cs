using System.Diagnostics;
using System.Text;
using ScipSharp.Cli.Linting;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// Hostile and degenerate inputs: indexing must terminate quickly, not overflow the stack and still produce a valid
/// index. Runs on a large stack like the CLI (see <see cref="LargeStackThread"/>).
/// </summary>
public class PathologicalInputTests
{
    private static string Repeat(string s, int n) => string.Concat(Enumerable.Repeat(s, n));

    public static IEnumerable<(string Name, string Source)> Inputs()
    {
        yield return ("deep-parens", "package p\nvar x = " + Repeat("(", 50_000) + "1" + Repeat(")", 50_000) + "\n");
        yield return ("long-binary-chain", "package p\nvar x = 1" + Repeat(" + 1", 200_000) + "\n");
        yield return ("long-string-concat", "package p\nconst s = \"a\"" + Repeat(" + \"a\"", 50_000) + "\n");
        yield return ("deep-blocks", "package p\nfunc f() {" + Repeat("{", 20_000) + Repeat("}", 20_000) + "}\n");
        yield return ("deep-closures", "package p\nvar f = " + Repeat("func() {", 5_000) + Repeat("}", 5_000) + "\n");
        yield return ("deep-slices", "package p\nvar x " + Repeat("[]", 20_000) + "int\n");
        yield return ("deep-pointers", "package p\ntype T " + Repeat("*", 20_000) + "int\n");
        yield return ("deep-composite", "package p\nvar x = " + Repeat("[]any{", 10_000) + Repeat("}", 10_000) + "\n");
        yield return ("deep-structs", "package p\ntype T " + Repeat("struct{ f ", 500) + "int" + Repeat(" }", 500) + "\n");
        yield return ("many-decls", "package p\n" + string.Concat(Enumerable.Range(0, 20_000).Select(i => $"var v{i} = {i}\n")));
        yield return ("huge-iota", "package p\nconst (\n" + string.Concat(Enumerable.Range(0, 20_000).Select(i => i == 0 ? "A = 1 << iota\n" : $"A{i}\n")) + ")\n");
        yield return ("huge-shift", "package p\nconst x = 1 << 100000\nconst y = x >> 99990\nvar z = 1 << 1000000000\n");
        yield return ("recursive-types", "package p\ntype A B\ntype B A\ntype C [len(C{})]int\ntype I interface{ I }\ntype J interface{ K }\ntype K interface{ J }\ntype S struct{ S }\ntype Al = Al\n");
        yield return ("recursive-generics", "package p\ntype L[T any] struct{ next *L[L[T]]; v T }\nfunc (l L[T]) M() L[L[T]] { return l.next.M().v }\nvar x L[int]\nvar y = x.M().M().M()\n");
        yield return ("cyclic-consts", "package p\nconst a = b\nconst b = a\nvar c = d\nvar d = c\nfunc f() { var x = x; _ = x }\n");
        yield return ("unterminated", "package p\nfunc f() {\n\tx := \"abc\n\t/* never closed\n");
        yield return ("garbage", "package p\n" + Repeat("}{)(][;:=!<-...~", 5_000) + "\n");
        yield return ("binary", "package p\n" + Encoding.Latin1.GetString(Enumerable.Range(0, 4096).Select(i => (byte)(i * 7919 % 256)).ToArray()));
        yield return ("bom-and-nul", "﻿package p\nvar s = \"a\u0000b\"\nvar ﻿x = 1\n");
        yield return ("no-package", "func f() {}\n");
        yield return ("generic-ambiguity", "package p\ntype T[P any] int\nvar a, b, c, d = 1, 2, 3, 4\nvar x = a < b > (c)\nvar y = T[int](1)\nfunc f[A, B any](a A, b B) {}\nvar z = f[int, string]\n");
        yield return ("long-line", "package p\nvar " + string.Join(", ", Enumerable.Range(0, 20_000).Select(i => "x" + i)) + " int\n");
    }

    public static IEnumerable<string> Names() => Inputs().Select(i => i.Name)
        .Where(n => Environment.GetEnvironmentVariable("GO_PATHOLOGICAL_ONLY") is not { Length: > 0 } only || only == n);

    [Test]
    [MethodDataSource(nameof(Names))]
    public async Task IndexesWithoutCrashing(string name)
    {
        var source = Inputs().Single(i => i.Name == name).Source;
        using var p = new TestProject(source);
        var sw = Stopwatch.StartNew();
        var index = await LargeStackThread.Run(() => Task.FromResult(p.Index()));
        sw.Stop();
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(30));
        var errors = IndexLinter.Lint(index).Where(d => d.Message.StartsWith("error", StringComparison.Ordinal)).Select(d => d.Message).ToList();
        await Assert.That(errors).IsEmpty();
    }

    [Test]
    public async Task DeepNestingOnASmallStackDoesNotOverflow()
    {
        // Without the large stack, the recursion guards must give up gracefully instead of crashing the process.
        using var p = new TestProject("package p\nvar x = " + Repeat("(", 100_000) + "1" + Repeat(")", 100_000) + "\n");
        var index = await Task.Run(() => p.Index());
        await Assert.That(index.Documents.Count).IsLessThanOrEqualTo(1);
    }

    [Test]
    public async Task ImportCyclesBetweenProjectPackages()
    {
        using var p = new TestProject(new Dictionary<string, string>
        {
            ["a/a.go"] = "package a\nimport \"example.com/m/b\"\ntype A struct{ B *b.B }\nfunc (A) M() {}\n",
            ["b/b.go"] = "package b\nimport \"example.com/m/a\"\ntype B struct{ A a.A }\nvar X = B{}.A.B.A\n",
        });
        var index = p.Index();
        await Assert.That(index.Documents.Count).IsEqualTo(2);
        await Assert.That(IndexLinter.Lint(index).Where(d => d.Message.StartsWith("error", StringComparison.Ordinal))).IsEmpty();
    }
}
