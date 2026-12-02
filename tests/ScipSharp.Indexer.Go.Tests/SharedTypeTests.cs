using System.Text;
using ScipSharp.Cli.Linting;
using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// Types built from shared parts (<c>S1 = struct{ a, b S0 }</c>: a chain of k such types names 2^k leaves) and types that
/// contain themselves. Every walk over them must visit each part once and terminate; each test fails on a time limit
/// rather than hanging.
/// </summary>
public class SharedTypeTests
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(20);

    /// <summary><c>type {name}0 = …; type {name}k = struct{ a, b {name}k-1 }</c> for k up to <paramref name="depth"/>.</summary>
    private static string Chain(string name, int depth, string leaf, bool alias, string fields = "a, b")
    {
        var eq = alias ? " = " : " ";
        var sb = new StringBuilder();
        sb.Append($"type {name}0{eq}{leaf}\n");
        for (var k = 1; k <= depth; k++) sb.Append($"type {name}{k}{eq}struct{{ {fields} {name}{k - 1} }}\n");
        return sb.ToString();
    }

    private static Task<T> WithinLimit<T>(Func<T> work) => Task.Run(work).WaitAsync(Limit);

    private static async Task IndexesWithinLimit(string source)
    {
        using var p = new TestProject(source);
        var index = await WithinLimit(() => p.Index());
        var errors = IndexLinter.Lint(index).Where(d => d.Message.StartsWith("error", StringComparison.Ordinal)).Select(d => d.Message).ToList();
        await Assert.That(errors).IsEmpty();
    }

    private static Task<Checked> CheckWithinLimit(string source) => WithinLimit(() => new Checked(source));

    [Test]
    public async Task SizesOfSharedStructChains()
    {
        // L_k is two L_{k-1}: Sizeof used to compute each field's size twice per level (and the last field's again).
        using var c = await CheckWithinLimit("package p\nimport \"unsafe\"\n" + Chain("L", 40, "struct{ x int8 }", alias: false)
            + "const Size = unsafe.Sizeof(L40{})\nconst Align = unsafe.Alignof(L40{})\nconst Off = unsafe.Offsetof(L40{}.b)\n"
            + "type W0 struct{ x int8; y int64 }\n" + Chain("W", 30, "", alias: false, fields: "x").Split('\n', 2)[1]
            + "const WSize = unsafe.Sizeof(W30{})\n");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Size")!)).IsEqualTo("const Size uintptr = " + (1L << 40));
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Align")!)).IsEqualTo("const Align uintptr = 1");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Off")!)).IsEqualTo("const Off uintptr = " + (1L << 39));
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("WSize")!)).IsEqualTo("const WSize uintptr = 16");
    }

    [Test]
    public async Task SizeOfARecursiveStructTerminates()
    {
        using var c = await CheckWithinLimit("package p\nimport \"unsafe\"\ntype T struct{ x T; y [2]T }\ntype U struct{ a, b V }\ntype V struct{ a, b U }\nconst S = unsafe.Sizeof(T{})\nconst S2 = unsafe.Sizeof(U{})\n");
        await Assert.That(c.ObjectOf("S")).IsNotNull();
        await Assert.That(c.ObjectOf("S2")).IsNotNull();
    }

    [Test]
    public async Task ComparableOnSharedAndRecursiveStructs()
    {
        var source = "package p\n" + Chain("S", 40, "struct{ x int }", alias: false)
            + "type N struct{ a, b N }\n"
            + "type C interface{ comparable; M() }\n"
            + "func (S40) M() {}\nfunc (N) M() {}\n"
            + "func f[T C]() {}\nfunc g() { f[S40](); f[N]() }\n";
        using var c = await CheckWithinLimit(source);
        var iface = (Interface)c.ObjectOf("C")!.Type.Underlying;
        var s40 = c.ObjectOf("S40")!.Type;
        var n = c.ObjectOf("N")!.Type;
        await Assert.That(await WithinLimit(() => Predicates.Comparable(s40))).IsTrue();
        await Assert.That(await WithinLimit(() => Lookup.Implements(s40, iface))).IsTrue();
        await Assert.That(await WithinLimit(() => Lookup.Implements(n, iface))).IsTrue();
        await IndexesWithinLimit(source);
    }

    [Test]
    public async Task InstantiatingThroughSharedAliasesVisitsEachAliasOnce()
    {
        var source = "package p\n" + Chain("S", 40, "struct{}", alias: true)
            + "type G[T any] struct{ x S40; y T }\nvar v G[int]\nvar y = v.y\nvar x = v.x.a.b.a\n";
        using var c = await CheckWithinLimit(source);
        await Assert.That(c.TypeOf("y", 1)).IsEqualTo("int");
        await Assert.That(c.TypeOf("x", 1)).IsEqualTo("p.S37");
        await IndexesWithinLimit(source);
    }

    [Test]
    public async Task IdentityOfSeparateSharedAliasChains()
    {
        var source = "package p\n" + Chain("A", 40, "struct{ x int }", alias: true) + Chain("B", 40, "struct{ x int }", alias: true)
            + Chain("D", 40, "struct{ x int8 }", alias: true)
            + "var x A40\nvar y B40 = x\n";
        using var c = await CheckWithinLimit(source);
        var a = c.ObjectOf("A40")!.Type;
        var b = c.ObjectOf("B40")!.Type;
        var d = c.ObjectOf("D40")!.Type;
        await Assert.That(await WithinLimit(() => Predicates.Identical(a, b))).IsTrue();
        await Assert.That(await WithinLimit(() => Predicates.Identical(a, d))).IsFalse();
        await IndexesWithinLimit(source);
    }

    [Test]
    public async Task InferenceOverSharedTypes()
    {
        // Unify walks a struct argument against a struct parameter; ContainsUnbound walks a constraint's core type;
        // ContainsTypeParam walks the operand of unsafe.Sizeof. Three shared fields per level: each walk is capped at
        // depth 20, which still names 3^20 paths.
        var source = "package p\nimport \"unsafe\"\n" + Chain("S", 30, "struct{ x int }", alias: true, fields: "a, b, c")
            + "type F0 = func()\n" + string.Concat(Enumerable.Range(1, 30).Select(k => $"type F{k} = func(F{k - 1}, F{k - 1}, F{k - 1})\n"))
            + "func u[T any](s struct{ a, b, c S29 }, t T) T { return t }\n"
            + "func w[E any, F interface{ F30 }](e E) F { var f F; return f }\n"
            + "func z[T any](t T) uintptr { return unsafe.Sizeof(struct{ s S30; t T }{}) }\n"
            + "var s S30\nvar r = u(s, 1)\nvar q = w(1)\nconst k = unsafe.Sizeof(s)\n";
        using var c = await CheckWithinLimit(source);
        await Assert.That(c.TypeOf("r")).IsEqualTo("int");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("k")!)).IsEqualTo("const k uintptr = " + (8L * (long)Math.Pow(3, 30)));
        await IndexesWithinLimit(source);
    }
}
