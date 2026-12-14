namespace ScipSharp.Indexer.TypeScript.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and the access roles the indexer sets: each test looks at the occurrences spanning exactly one
/// name of a small generated project and checks which bits they carry, and which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Package = "scip-typescript npm demo 1.0.0 ";
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private const string Lib = """
        export class Service {
          count = 0;
          constructor(public name: string) {}
          run(): number { return this.count; }
        }
        export class Plain {}
        export class AppError extends Error {}
        export function helper(x: number): number { return x + 1; }
        export const arrow = (y: number) => y * 2;
        export interface Options { level: number; }
        """;

    private const string Main = """
        import { Service, Plain, AppError, helper, arrow, Options } from './lib';
        let total = 0;
        const svc = new Service('a');
        const plain: Plain = new Plain();
        total = helper(total);
        total += arrow(2);
        total++;
        svc.count = svc.run();
        svc.count -= 1;
        const cb = helper;
        [total] = [1];
        const err = new Error('x');
        function fail(): never {
          throw new AppError('boom');
        }
        function rethrow(e: unknown): never {
          throw e;
        }
        try { fail(); } catch (e) { rethrow(e); }
        const opts = { total };
        console.log(opts, `${total}`);
        const level: Options = { level: total };
        """;

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    private static readonly Lazy<Task<Indexed>> Built = new(() => RunAsync(("lib.ts", Lib), ("main.ts", Main)));

    private static async Task<Indexed> RunAsync(params (string Name, string Text)[] files)
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-ts-roles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            await File.WriteAllTextAsync(Path.Combine(dir, "package.json"), """{"name":"demo","version":"1.0.0"}""");
            foreach (var (name, text) in files) { await File.WriteAllTextAsync(Path.Combine(dir, name), text); }
            var output = Path.Combine(dir, "index.scip");
            var log = new StringWriter();
            var exit = await new TypeScriptIndexer().IndexAsync(new TypeScriptOptions { Cwd = dir, Output = output, InferTsconfig = true }, log, log, CancellationToken.None);
            if (exit != 0) { throw new InvalidOperationException(log.ToString()); }
            return new Indexed(Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output)), files.ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static int Bits(Occurrence o) => o.OccurrenceRoles;

    private static int Access(Occurrence o) => o.SymbolRoles & (Read | Write);

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static async Task<List<Occurrence>> At(string file, string line, string text, int nth = 0)
    {
        var index = await Built.Value;
        var document = index.Index.Documents.Single(d => d.RelativePath == file);
        var rows = index.Sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
        if (row < 0) { throw new InvalidOperationException($"no line with '{line}'"); }
        var column = -1;
        for (var i = 0; i <= nth; i++) { column = rows[row].IndexOf(text, column + 1, StringComparison.Ordinal); }
        if (column < 0) { throw new InvalidOperationException($"no '{text}' on '{line}'"); }
        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                                  && r.End.Line == row && r.End.Character == column + text.Length)];
    }

    /// <summary>The single occurrence of <paramref name="symbol"/> (a suffix after the package) at the name.</summary>
    private static async Task<Occurrence> Single(string file, string line, string text, string symbol, int nth = 0)
    {
        var full = symbol.StartsWith("local ", StringComparison.Ordinal) || symbol.StartsWith("scip-typescript ", StringComparison.Ordinal) ? symbol : Package + symbol;
        var found = (await At(file, line, text, nth)).Where(o => o.Symbol == full).ToList();
        if (found.Count != 1)
        {
            var all = string.Join(", ", (await At(file, line, text, nth)).Select(o => o.Symbol));
            throw new InvalidOperationException($"{found.Count} occurrences of {full} at '{text}' on '{line}' ({all})");
        }

        return found[0];
    }

    private static async Task AssertRoles(string file, string line, string text, string symbol, OccurrenceRole expected, int nth = 0) =>
        await Assert.That(Bits(await Single(file, line, text, symbol, nth))).IsEqualTo((int)expected);

    private static async Task AssertAccess(string line, string text, string symbol, int expected, int nth = 0) =>
        await Assert.That(Access(await Single("main.ts", line, text, symbol, nth))).IsEqualTo(expected);

    private static async Task AssertNothing(string line, string text, int nth = 0, string file = "main.ts")
    {
        var found = await At(file, line, text, nth);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Where(o => Bits(o) != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task FunctionAndMethodCallsAreCalls()
    {
        await AssertRoles("main.ts", "total = helper(total);", "helper", "`lib.ts`/helper().", OccurrenceRole.Call);
        await AssertRoles("main.ts", "total += arrow(2);", "arrow", "`lib.ts`/arrow.", OccurrenceRole.Call);
        await AssertRoles("main.ts", "svc.count = svc.run();", "run", "`lib.ts`/Service#run().", OccurrenceRole.Call);
        await AssertRoles("main.ts", "try { fail(); }", "fail", "`main.ts`/fail().", OccurrenceRole.Call);
        await Assert.That((await At("main.ts", "console.log(", "log")).Any(o => o.Has(OccurrenceRole.Call))).IsTrue();
    }

    [Test]
    public async Task DeclarationsImportsAndFunctionValuesAreNotCalls()
    {
        await AssertNothing("export function helper", "helper", file: "lib.ts");
        await AssertNothing("run(): number", "run", file: "lib.ts");
        await AssertNothing("function fail()", "fail");
        await AssertNothing("import {", "helper");
        // a function used as a value is neither called nor read as data
        await AssertNothing("const cb = helper;", "helper");
    }

    [Test]
    public async Task CreatedClassesAreInstantiated()
    {
        // a class with a constructor: the occurrence at `new` names the constructor
        await AssertRoles("main.ts", "const svc = new Service('a');", "Service", "`lib.ts`/Service#`<constructor>`().", OccurrenceRole.Instantiation);
        await AssertRoles("main.ts", "const plain: Plain = new Plain();", "Plain", "`lib.ts`/Plain#", OccurrenceRole.Instantiation, nth: 1);
        await Assert.That((await At("main.ts", "const err = new Error('x');", "Error")).Any(o => o.Has(OccurrenceRole.Instantiation))).IsTrue();
    }

    [Test]
    public async Task TypeUsesAndHeritageAreNotInstantiated()
    {
        await AssertNothing("const plain: Plain = new Plain();", "Plain");
        await AssertNothing("export class AppError extends Error", "Error", nth: 1, file: "lib.ts");
        await AssertNothing("const level: Options", "Options");
    }

    [Test]
    public async Task ThrownNewIsRaisedAndInstantiated()
    {
        await AssertRoles("main.ts", "throw new AppError('boom');", "AppError", "`lib.ts`/AppError#", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        // rethrowing a value raises no class
        await Assert.That((await At("main.ts", "throw e;", "e")).All(o => Bits(o) == 0)).IsTrue();
        await Assert.That((await At("main.ts", "const err = new Error('x');", "Error")).All(o => !o.Has(OccurrenceRole.Raise))).IsTrue();
    }

    [Test]
    public async Task AssignmentsWriteAndCompoundsReadAndWrite()
    {
        await AssertAccess("total = helper(total);", "total", "`main.ts`/total.", Write);
        await AssertAccess("total = helper(total);", "total", "`main.ts`/total.", Read, nth: 1);
        await AssertAccess("total += arrow(2);", "total", "`main.ts`/total.", Read | Write);
        await AssertAccess("total++;", "total", "`main.ts`/total.", Read | Write);
        await AssertAccess("svc.count = svc.run();", "count", "`lib.ts`/Service#count.", Write);
        await AssertAccess("svc.count = svc.run();", "svc", "`main.ts`/svc.", Read);
        await AssertAccess("svc.count -= 1;", "count", "`lib.ts`/Service#count.", Read | Write);
        await Assert.That(Access(await Single("lib.ts", "run(): number", "count", "`lib.ts`/Service#count."))).IsEqualTo(Read);
    }

    [Test]
    public async Task ValuesAreRead()
    {
        await AssertAccess("const opts = { total };", "total", "`main.ts`/total.", Read);
        await AssertAccess("console.log(opts, `${total}`);", "opts", "`main.ts`/opts.", Read);
        await AssertAccess("console.log(opts, `${total}`);", "total", "`main.ts`/total.", Read);
        await AssertAccess("const level: Options = { level: total };", "total", "`main.ts`/total.", Read);
    }

    [Test]
    public async Task DeclarationsTypesAndDestructuringHaveNoAccess()
    {
        await AssertNothing("let total = 0;", "total");
        await AssertNothing("[total] = [1];", "total");
        await AssertNothing("const level: Options = { level: total };", "level", nth: 1);
        await AssertNothing("export interface Options", "level", file: "lib.ts");
    }

    [Test]
    public async Task NoDefinitionCarriesARole()
    {
        var definitions = (await Built.Value).Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => Bits(o) != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
