using System.Diagnostics;
using ScipSharp.Indexer.TypeScript.Syntax;

namespace ScipSharp.Indexer.TypeScript.Tests;

/// <summary>Pathological inputs that used to hang the indexer, take exponential time or overflow the stack.</summary>
public class RobustnessTests
{
    private static string Repeat(string s, int n) => string.Concat(Enumerable.Repeat(s, n));

    private static async Task<(int Exit, Index Index, string Log)> IndexAsync(string dir)
    {
        var output = Path.Combine(dir, "index.scip");
        var options = new TypeScriptOptions { Cwd = dir, Output = output, InferTsconfig = true };
        var log = new StringWriter();
        var exit = await new TypeScriptIndexer().IndexAsync(options, log, log, CancellationToken.None);
        var index = exit == 0 ? Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output)) : new Index();
        return (exit, index, log.ToString());
    }

    private static async Task<(int Exit, Index Index, string Log)> IndexSourceAsync(string source)
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-ts-robust-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            await File.WriteAllTextAsync(Path.Combine(dir, "main.ts"), source + "\nexport const after = 1;\n");
            return await IndexAsync(dir);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static async Task AssertAfterIsDefined((int Exit, Index Index, string Log) result)
    {
        await Assert.That(result.Exit).IsEqualTo(0).Because(result.Log);
        await Assert.That(result.Log).DoesNotContain("unexpected error").Because(result.Log);
        var doc = result.Index.Documents.Single();
        await Assert.That(doc.Occurrences.Any(o => o.Symbol.EndsWith("/after.", StringComparison.Ordinal) && (o.SymbolRoles & 1) != 0)).IsTrue();
    }

    [Test]
    [Arguments("plus")]
    [Arguments("calls")]
    [Arguments("promise")]
    public async Task LongLeftAssociativeChainsAreIndexed(string kind)
    {
        // The parser builds these with loops, but the tree is as deep as the chain: tree walks must not recurse.
        var source = kind switch
        {
            "plus" => "export const x = " + string.Join(" + ", Enumerable.Range(0, 20000).Select(i => "a" + i)) + ";",
            "calls" => "declare const b: any;\nexport const x = b" + Repeat(".m()", 10000) + ";",
            _ => "declare const p: Promise<number>;\nexport const x = p" + Repeat(".then(v => v)", 5000) + ";",
        };
        await AssertAfterIsDefined(await IndexSourceAsync(source));
    }

    [Test]
    [Arguments("parens")]
    [Arguments("arrays")]
    [Arguments("callbacks")]
    [Arguments("ternary")]
    [Arguments("templates")]
    [Arguments("types")]
    public async Task DeepNestingSkipsTheStatementInsteadOfOverflowing(string kind)
    {
        const int n = 100_000;
        var source = kind switch
        {
            "parens" => "export const x = " + Repeat("(", n) + "1" + Repeat(")", n) + ";",
            "arrays" => "export const x = " + Repeat("[", n) + "1" + Repeat("]", n) + ";",
            "callbacks" => "export const x = " + Repeat("f(() => ", n) + "1" + Repeat(")", n) + ";",
            "ternary" => "export const x = " + Repeat("c ? 1 : ", n) + "0;",
            "templates" => "export const x = " + Repeat("`${", n) + "1" + Repeat("}`", n) + ";",
            _ => "export type X = " + Repeat("Array<", n) + "string" + Repeat(">", n) + ";",
        };
        await AssertAfterIsDefined(await IndexSourceAsync(source));
    }

    [Test]
    public async Task UnterminatedNestedTemplatesAreSkipped()
    {
        // Error recovery skips the raw template text; the skipper used to recurse once per nesting level.
        var (exit, index, log) = await IndexSourceAsync("export const x = " + Repeat("`${", 100_000) + ";");
        await Assert.That(exit).IsEqualTo(0).Because(log);
        await Assert.That(log).DoesNotContain("unexpected error");
        await Assert.That(index.Documents).HasSingleItem();
    }

    [Test]
    [Arguments("export const x = {0};", "(a = ", "1", ")")]
    [Arguments("export type X = {0};", "(a: ", "string", ") => void")]
    [Arguments("export const x = {0};", "a < ", "b", "")]
    public async Task SpeculativeParsingIsNotExponential(string template, string open, string inner, string close)
    {
        // Each level used to re-parse everything inside it (2^depth for the first two, quadratic for `<`).
        var depth = open.StartsWith('a') ? 3000 : 40;
        var source = string.Format(template, Repeat(open, depth) + inner + Repeat(close, depth));
        var sw = Stopwatch.StartNew();
        var file = Parser.Parse("a.ts", source);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(5));
        if (depth < 100) { await Assert.That(file.Diagnostics).IsEmpty(); }
    }

    [Test]
    [Arguments("diamond")]
    [Arguments("aliases")]
    public async Task TypeResolutionIsNotExponential(string kind)
    {
        // Generic interface diamonds create a fresh environment per path (a failed member lookup walked 2^depth
        // containers); aliases repeating an operand were re-expanded once per path (3^depth).
        var source = kind == "diamond"
            ? "export interface I0<T> { z(): T; }\n" + string.Concat(Enumerable.Range(1, 40).Select(i => $"export interface J{i - 1}<T> extends I{i - 1}<T> {{}}\nexport interface I{i}<T> extends I{i - 1}<T>, J{i - 1}<T> {{}}\n"))
              + "declare const x: I40<string>;\nexport const r = x.z().length + x.nope;"
            : "export type T0 = { v: number };\n" + string.Concat(Enumerable.Range(1, 13).Select(i => $"export type T{i} = T{i - 1} & T{i - 1} | T{i - 1};\n"))
              + "declare const x: T13;\nexport const r = x.v;";
        var sw = Stopwatch.StartNew();
        await AssertAfterIsDefined(await IndexSourceAsync(source));
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(5));
    }

    private static async Task<(int Exit, Index Index, string Log)> IndexFilesWithinAsync(Dictionary<string, string> files, TimeSpan limit)
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-ts-robust-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (var (name, text) in files)
            {
                var path = Path.Combine(dir, name);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllTextAsync(path, text);
            }

            // A regression must fail the test rather than hang the run: the work is abandoned once the limit passes.
            return await Task.Run(() => IndexAsync(dir)).WaitAsync(limit);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch (IOException) { }
        }
    }

    private static Task<(int Exit, Index Index, string Log)> IndexSourceWithinAsync(string source, TimeSpan limit) =>
        IndexFilesWithinAsync(new() { ["main.ts"] = source + "\nexport const after = 1;\n" }, limit);

    private static IEnumerable<Occurrence> ReferencesTo(Index index, string suffix) =>
        index.Documents.SelectMany(d => d.Occurrences).Where(o => o.Symbol.EndsWith(suffix, StringComparison.Ordinal) && (o.SymbolRoles & 1) == 0);

    [Test]
    [Arguments("cycle")]
    [Arguments("generic-cycle")]
    [Arguments("diamond")]
    public async Task CyclicOrSharedHeritageEndsInIndexCallAndConstruct(string kind)
    {
        // Element, call and construct results walk the heritage clauses: a cycle overflowed the stack (the process died)
        // and a diamond was walked once per path.
        var heritage = kind switch
        {
            "cycle" => "interface A extends B {}\ninterface B extends A {}\n",
            "generic-cycle" => "interface A<T = string> extends B<T> {}\ninterface B<T> extends A<T[]> {}\n",
            _ => "interface I0 {}\n" + string.Concat(Enumerable.Range(1, 40).Select(i => $"interface J{i - 1} extends I{i - 1} {{}}\ninterface I{i} extends I{i - 1}, J{i - 1} {{}}\n"))
                + "interface A extends I40 {}\n",
        };
        var source = heritage + "declare const a: A;\nexport const r1 = a[0];\nexport const r2 = a();\nexport const r3 = new a();\n"
            + "for (const x of a) { x; }\nexport const [y] = a;\n";
        await AssertAfterIsDefined(await IndexSourceWithinAsync(source, TimeSpan.FromSeconds(20)));
    }

    [Test]
    public async Task InheritedIndexCallAndConstructSignaturesStillResolve()
    {
        var source = "interface Item { name: string }\ninterface Base { [i: number]: Item; (): Item; new (): Item; }\n"
            + "interface A extends Base {}\ndeclare const a: A;\nexport const r1 = a[0].name;\nexport const r2 = a().name;\nexport const r3 = new a().name;";
        var result = await IndexSourceWithinAsync(source, TimeSpan.FromSeconds(20));
        await AssertAfterIsDefined(result);
        await Assert.That(ReferencesTo(result.Index, "Item#name.").Count()).IsEqualTo(3);
    }

    [Test]
    [Arguments(12)]
    [Arguments(20)]
    [Arguments(60)]
    public async Task GenericAliasesRepeatingAnOperandAreNotExponential(int levels)
    {
        // Each instantiation bound a fresh environment, so neither the cache nor Distinct() saw the three operands as
        // one: 3^levels expansions. Past the depth limit the member is not resolved, but the walk must still be cheap.
        var source = "type A0<T> = { v: T };\n" + string.Concat(Enumerable.Range(1, levels).Select(i => $"type A{i}<T> = A{i - 1}<T> | A{i - 1}<T> | A{i - 1}<T>;\n"))
            + $"declare const x: A{levels}<{{ w: number }}>;\nexport const r = x.v.w;";
        var result = await IndexSourceWithinAsync(source, TimeSpan.FromSeconds(20));
        await AssertAfterIsDefined(result);
        if (levels <= 12)
        {
            await Assert.That(ReferencesTo(result.Index, "v.")).HasSingleItem();
            await Assert.That(ReferencesTo(result.Index, "w.")).HasSingleItem();
        }
    }

    [Test]
    public async Task CircularReExportsAreCheap()
    {
        // `import { x } from "./b"; export { x };` in both files (TS2303): every reference used to bounce between the two
        // until the stack check stopped it, thousands of frames each, and nothing was cached.
        var files = new Dictionary<string, string>
        {
            ["a.ts"] = "import { x } from \"./b\";\nexport { x };\n",
            ["b.ts"] = "import { x } from \"./a\";\nexport { x };\n",
            ["main.ts"] = "import { x } from \"./a\";\n" + string.Concat(Enumerable.Range(0, 3000).Select(i => $"export const v{i} = x;\n")) + "export const after = 1;\n",
        };
        var sw = Stopwatch.StartNew();
        var (exit, index, log) = await IndexFilesWithinAsync(files, TimeSpan.FromSeconds(30));
        await Assert.That(exit).IsEqualTo(0).Because(log);
        await Assert.That(log).DoesNotContain("unexpected error");
        await Assert.That(index.Documents.Count).IsEqualTo(3);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(10));
    }

    [Test]
    [Arguments("diamond")]
    [Arguments("cycle")]
    public async Task TsconfigExtendsIsReadOncePerConfig(string kind)
    {
        // Each level extends three configs that all extend the next level: 3^16 merges before the depth limit.
        var files = new Dictionary<string, string>
        {
            ["src/main.ts"] = "export const a = 1;\n",
            ["src/lib.js"] = "export const b = 2;\n",
        };
        const int levels = 15; // the deepest base stays within the 16-level extends limit
        for (var i = 0; i < levels; i++)
        {
            var next = i + 1 < levels ? $"\"extends\": [\"./c{i + 1}.json\", \"./d{i + 1}.json\", \"./e{i + 1}.json\"], " : "";
            var options = i + 1 < levels ? "" : "\"compilerOptions\": { \"allowJs\": true }";
            foreach (var p in new[] { "c", "d", "e" }) { files[$"cfg/{p}{i}.json"] = "{ " + next + options + " }"; }
        }

        files["tsconfig.json"] = kind == "cycle"
            ? "{ \"extends\": \"./cfg/x.json\", \"include\": [\"src\"] }"
            : "{ \"extends\": \"./cfg/c0.json\", \"include\": [\"src\"] }";
        if (kind == "cycle")
        {
            files["cfg/x.json"] = "{ \"extends\": [\"./y.json\", \"./c0.json\"] }";
            files["cfg/y.json"] = "{ \"extends\": [\"./x.json\", \"../tsconfig.json\"] }";
        }

        var (exit, index, log) = await IndexFilesWithinAsync(files, TimeSpan.FromSeconds(20));
        await Assert.That(exit).IsEqualTo(0).Because(log);
        // The deepest base turns allowJs on, so the JavaScript file is part of the project.
        await Assert.That(index.Documents.Select(d => d.RelativePath).Order()).IsEquivalentTo(["src/lib.js", "src/main.ts"]);
    }

    [Test]
    public async Task LoneSurrogateCodePointEscapeDoesNotThrow()
    {
        var file = Parser.Parse("a.ts", "export const a = \"\\u{D800}\";");
        await Assert.That(file.Diagnostics).IsEmpty();
    }

    [Test]
    public async Task SymlinkCyclesDoNotHangFileDiscovery()
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-ts-symlink-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(dir, "src"));
        try
        {
            await File.WriteAllTextAsync(Path.Combine(dir, "src", "main.ts"), "export const a = 1;\n");
            try
            {
                Directory.CreateSymbolicLink(Path.Combine(dir, "src", "up"), "..");
                Directory.CreateSymbolicLink(Path.Combine(dir, "src", "self"), ".");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return; // symbolic links not available here
            }

            var (exit, index, log) = await IndexAsync(dir);
            await Assert.That(exit).IsEqualTo(0).Because(log);
            await Assert.That(index.Documents.Select(d => d.RelativePath)).IsEquivalentTo(["src/main.ts"]);
        }
        finally
        {
            foreach (var link in new[] { "up", "self" })
            {
                var path = Path.Combine(dir, "src", link);
                if (Directory.Exists(path)) { Directory.Delete(path); }
            }

            Directory.Delete(dir, recursive: true);
        }
    }
}
