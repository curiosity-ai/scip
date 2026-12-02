using System.Diagnostics;
using System.Text;
using ScipSharp.Indexer.Cap.Csn;
using ScipSharp.Indexer.Cap.Syntax;
using static ScipSharp.Indexer.Cap.Tests.TestSupport;

namespace ScipSharp.Indexer.Cap.Tests;

/// <summary>Malformed and pathological inputs: no exceptions, no stack overflows, linear-ish time, lint-clean output.</summary>
public class RobustnessTests
{
    private static async Task IndexesQuickly(string cds, int seconds = 20)
    {
        var sw = Stopwatch.StartNew();
        var index = IndexCds(cds);
        sw.Stop();
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(seconds));
    }

    [Test]
    public async Task DeeplyNestedParentheses()
    {
        const int depth = 50_000;
        var cds = "entity A { x : Integer = " + new string('(', depth) + "1" + new string(')', depth) + "; y : Integer; }";
        await IndexesQuickly(cds);
    }

    [Test]
    public async Task DeeplyNestedStructures()
    {
        var b = new StringBuilder("entity A { ");
        for (var i = 0; i < 20_000; i++)
        {
            b.Append('s').Append(i).Append(" { ");
        }

        b.Append("leaf : Integer;").Append('}', 20_000).Append(" }");
        await IndexesQuickly(b.ToString());
    }

    [Test]
    public async Task DeeplyNestedAnnotationValues()
    {
        const int depth = 30_000;
        var cds = "@x: " + new string('[', depth) + "1" + new string(']', depth) + "\nentity A { key ID : Integer; }\n@y: " + string.Concat(Enumerable.Repeat("{a: ", depth)) + "1" + new string('}', depth) + " entity B {}";
        await IndexesQuickly(cds);
    }

    [Test]
    public async Task LongFlatExpressions()
    {
        var cds = "entity A { a : Integer; b : Integer = " + string.Join(" + ", Enumerable.Repeat("a", 100_000)) + "; }";
        await IndexesQuickly(cds);
    }

    [Test]
    public async Task LongProjectionChains()
    {
        var b = new StringBuilder("entity E0 { key ID : Integer; name : String; }\n");
        for (var i = 1; i < 3_000; i++)
        {
            b.Append("entity E").Append(i).Append(" as projection on E").Append(i - 1).Append(";\n");
        }

        b.Append("annotate E2999 with { name @title: 'n'; };\n");
        await IndexesQuickly(b.ToString());
    }

    [Test]
    public async Task LongIncludeAndTypeChains()
    {
        var b = new StringBuilder("aspect A0 { x : Integer; }\ntype T0 : Integer;\n");
        for (var i = 1; i < 3_000; i++)
        {
            b.Append("aspect A").Append(i).Append(" : A").Append(i - 1).Append(" {}\n");
            b.Append("type T").Append(i).Append(" : T").Append(i - 1).Append(";\n");
        }

        b.Append("entity E : A2999 { t : T2999; }\nentity V as projection on E { x, t };\n");
        await IndexesQuickly(b.ToString());
    }

    [Test]
    public async Task CyclicDefinitions()
    {
        const string cds = """
            aspect A : B { a : Integer; }
            aspect B : A { b : Integer; }
            entity E : E { e : Integer; }
            entity P as projection on Q;
            entity Q as projection on P { x };
            type T : U;
            type U : T;
            entity S { t : T; s : Association to S on s.t.x = $self; }
            service Svc { entity P as projection on Svc.P; }
            annotate P with { x @title: 'x'; };
            annotate S with @UI.LineItem: [{ Value: s.s.s.s.t }];
            """;
        await IndexesQuickly(cds);
    }

    [Test]
    public async Task CyclicUsingFrom()
    {
        var files = new Dictionary<string, string>
        {
            ["a.cds"] = "using { B } from './b';\nusing from './a';\nentity A { b : Association to B; }\n",
            ["b.cds"] = "using { A } from './a';\nentity B { a : Association to A; }\n",
            ["c/index.cds"] = "using from '../a';\nusing from '..';\nusing from './';\n",
        };
        var warnings = new List<string>();
        var index = IndexFiles(files, warnings: warnings);
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Count).IsEqualTo(3);
    }

    [Test]
    public async Task GarbageInput()
    {
        var random = new Random(42);
        const string alphabet = "entity aspect type service using from extend annotate with { } ( ) [ ] ; : , . @ # $self ' \" ` ![ ] = > < * / -- /* */ projection on select as key many Association to Composition of ";
        var words = alphabet.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (var round = 0; round < 30; round++)
        {
            var b = new StringBuilder();
            for (var i = 0; i < 2_000; i++)
            {
                b.Append(random.Next(4) == 0 ? "X" + random.Next(20) : words[random.Next(words.Length)]).Append(' ');
            }

            var text = b.ToString();
            var parsed = CdsParser.Parse(text);
            await Assert.That(parsed.Statements.Count).IsGreaterThanOrEqualTo(0);
            await Assert.That(Lint(IndexCds(text))).IsEmpty();
        }
    }

    [Test]
    public async Task TruncatedInputs()
    {
        const string source = """
            using { cuid } from '@sap/cds/common';
            namespace n;
            entity Books : cuid { title : String @title: '{i18n>T}'; author : Association to many Authors on author.book = $self; }
            service S { entity B as projection on Books { *, author.name as a } excluding { title } actions { action go(x : Integer) returns B; }; }
            annotate S.B with @(UI.LineItem: [{ Value: a }]) { a @title: 'A'; };
            """;
        for (var len = 0; len <= source.Length; len += 3)
        {
            var index = IndexCds(source[..len]);
            await Assert.That(Lint(index)).IsEmpty();
        }
    }

    [Test]
    public async Task MalformedCsn()
    {
        foreach (var text in new[]
                 {
                     "", "{", "[1,2", "{\"definitions\": 5}", "{\"definitions\": {\"A\": {\"kind\": \"entity\", \"elements\": {\"x\": 3}}}}",
                     "{\"definitions\": {\"A\": {\"kind\": \"entity\", \"query\": {\"SELECT\": {\"from\": {\"ref\": []}}}}}}",
                     new string('[', 100_000), "{\"definitions\":" + string.Concat(Enumerable.Repeat("{\"a\":", 50_000)),
                 })
        {
            var file = CsnReader.Read(text, "x.csn");
            await Assert.That(file.Statements.Count).IsGreaterThanOrEqualTo(0);
            await Assert.That(Lint(IndexFiles(new Dictionary<string, string> { ["model.csn"] = text }))).IsEmpty();
        }
    }

    [Test]
    public async Task ManyFilesAndDefinitionsScaleLinearly()
    {
        var files = new Dictionary<string, string>();
        for (var i = 0; i < 400; i++)
        {
            var b = new StringBuilder($"namespace n{i};\nusing {{ n{(i + 1) % 400}.E0 as Next }} from './f{(i + 1) % 400}';\n");
            for (var j = 0; j < 20; j++)
            {
                b.Append($"entity E{j} {{ key ID : Integer; next : Association to Next; v : Integer = next.ID; }}\n");
            }

            files[$"f{i}.cds"] = b.ToString();
        }

        var sw = Stopwatch.StartNew();
        var index = IndexFiles(files);
        sw.Stop();
        await Assert.That(Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Count).IsEqualTo(400);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(30));
    }

    /// <summary>Indexes on a worker within a time limit, so a regression fails instead of hanging the run.</summary>
    private static Task<Index> Within(Func<Index> index, int seconds = 20) => Task.Run(index).WaitAsync(TimeSpan.FromSeconds(seconds));

    [Test]
    public async Task CyclicAspectIncludesAreWalkedOnceWhenLookingForLocalizedElements()
    {
        // every path through X, Y, Z was followed to depth 20 for every entity: about 2^20 steps an entity
        var b = new StringBuilder("aspect X : Y, Z { x : Integer; }\naspect Y : X, Z { y : Integer; }\naspect Z : X, Y { z : Integer; }\n");
        b.Append("aspect L : X { t : localized String; }\nentity Loc : X, L { key ID : Integer; }\n");
        for (var i = 0; i < 100; i++)
        {
            b.Append($"entity E{i} : X {{ key ID : Integer; }}\n");
        }

        b.Append("annotate Loc.texts with { t @title: 'T'; };\nannotate E7 with { z @title: 'Z'; };\n");
        var cds = b.ToString();
        var index = await Within(() => IndexCds(cds));
        await Assert.That(SymbolsAt(index, cds, "texts").Single()).EndsWith("Loc#texts#");
        await Assert.That(SymbolsAt(index, cds, "z").Single()).EndsWith("Z#z.");
    }

    [Test]
    public async Task MembersCutByAnIncludeCycleAreNotKeptForTheRun()
    {
        // MembersOf(E) reaches B, then A, then B again: A's list without b must not stay cached for the run
        const string cds = """
            aspect A : B { a : Integer; }
            aspect B : A { b : Integer; }
            entity E : B { key ID : Integer; }
            entity V as projection on E { a, b };
            annotate A with { b @title: 'B'; a @title: 'A'; };
            annotate B with { a @title: 'A'; b @title: 'B'; };
            """;
        var index = await Within(() => IndexCds(cds));
        await Assert.That(SymbolsAt(index, cds, "b").Count(s => s.EndsWith("B#b.", StringComparison.Ordinal))).IsEqualTo(3);
        await Assert.That(SymbolsAt(index, cds, "a").Count(s => s.EndsWith("A#a.", StringComparison.Ordinal))).IsEqualTo(3);
    }

    [Test]
    public async Task IncludeChainsPastTheDepthBoundRecoverAfterwards()
    {
        // MembersOf(A260) stops at the depth bound: the definition the bound refused stayed "in progress" for the
        // rest of the run, and every list above it was cached without a0
        var b = new StringBuilder("aspect A0 { a0 : Integer; }\n");
        for (var i = 1; i <= 260; i++)
        {
            b.Append($"aspect A{i} : A{i - 1} {{ }}\n");
        }

        b.Append("entity Top : A260 { key ID : Integer; }\nentity V as projection on Top { ID };\n");
        b.Append("annotate A100 with { a0 @title: 'x'; };\nannotate A70 with { a0 @title: 'y'; };\n");
        var cds = b.ToString();
        var index = await Within(() => IndexCds(cds));
        await Assert.That(SymbolsAt(index, cds, "a0").Count(s => s.EndsWith("A0#a0.", StringComparison.Ordinal))).IsEqualTo(2);
    }

    [Test]
    public async Task CyclicDerivedTypesStopAtOnce()
    {
        // `type A : B; type B : A;`: every navigation through x walked the cycle to the depth bound
        var b = new StringBuilder("type A : B;\ntype B : A;\ntype D { y : Integer; }\ntype C : D;\n");
        b.Append("entity E { key ID : Integer; x : A; c : C; }\n");
        for (var i = 0; i < 2000; i++)
        {
            b.Append($"entity V{i} as select from E {{ x.y as p, c.y as q }};\n");
        }

        var cds = b.ToString();
        var index = await Within(() => IndexCds(cds));
        var ys = index.Documents.Single().Occurrences.Count(o => o.Symbol.EndsWith("D#y.", StringComparison.Ordinal));
        await Assert.That(ys).IsEqualTo(2001); // the definition and every c.y
    }
}
