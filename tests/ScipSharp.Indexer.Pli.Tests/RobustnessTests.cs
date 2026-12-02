using static ScipSharp.Indexer.Pli.Tests.TestHelpers;

namespace ScipSharp.Indexer.Pli.Tests;

/// <summary>Pathological inputs: must finish quickly and must not overflow the stack.</summary>
public class RobustnessTests
{
    [Test]
    public async Task DiamondOfIncludesIsNotExpandedExponentially()
    {
        // Each member includes the two members of the next level: 2^24 expansions without a cap.
        const int levels = 24;
        var files = new Dictionary<string, string>();
        for (var k = 0; k < levels; k++)
        {
            var body = k + 1 < levels ? $"%INCLUDE A{k + 1}; %INCLUDE B{k + 1};\n" : "DCL LEAF FIXED;\n";
            files[$"A{k}.inc"] = $"DCL X{k} FIXED;\n" + body;
            files[$"B{k}.inc"] = $"DCL Y{k} FIXED;\n" + body;
        }

        files["main.pli"] = "M: PROC;\n%INCLUDE A0;\nLEAF = 1;\nEND M;\n";
        var index = IndexFiles(files, "--margins=none", "--package-name=t");
        var main = index.Documents.Single(d => d.RelativePath == "main.pli");
        await Assert.That(main.Occurrences.Any(o => o.Symbol == "scip-pli pli t . M().LEAF.")).IsTrue();
    }

    [Test]
    public async Task DeeplyNestedParenthesesDoNotOverflowTheStack()
    {
        const int depth = 10000;
        var nested = new string('(', depth) + "A" + new string(')', depth);
        var src = $"P: PROC; DCL {nested} FIXED; DCL B FIXED; B = {nested}; CALL F({nested}); B = 1; END;";
        var index = IndexSource(src, "--package-name=t");
        await Assert.That(SymbolsAt(index, src, "B").Count).IsEqualTo(3);
    }

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(20);

    /// <summary>Indexes on a worker within <see cref="Limit"/>, so a regression fails instead of hanging the run.</summary>
    private static Task<Index> Within(Func<Index> index) => Task.Run(index).WaitAsync(Limit);

    [Test]
    public async Task NestedLikeStructuresAreNotEnumeratedPathByPath()
    {
        // t(k) has three members LIKE t(k-1): t12 expands to 3^12 paths, and every qualified reference walked all of them
        const int levels = 12;
        var src = new System.Text.StringBuilder("P: PROC;\nDCL 1 T0, 2 F1 FIXED, 2 F2 FIXED;\n");
        for (var k = 1; k <= levels; k++)
        {
            src.Append($"DCL 1 T{k}, 2 A LIKE T{k - 1}, 2 B LIKE T{k - 1}, 2 C LIKE T{k - 1};\n");
        }

        for (var r = 0; r < 200; r++)
        {
            // partially qualified, and qualified completely (T12.C.C. ... .C.F2: one C per level, no level skipped)
            src.Append($"T{levels}.F1 = {r}; T{levels}{string.Concat(Enumerable.Repeat(".C", levels))}.F2 = {r};\n");
        }

        src.Append($"T{levels}.Z = 1; T1.B.F1 = 2;\nEND P;\n");
        var text = src.ToString();
        var index = await Within(() => IndexSource(text, "--package-name=t"));
        await Assert.That(SymbolsAt(index, text, "F1").Where(s => !s.EndsWith("T0.F1.", StringComparison.Ordinal)).ToList()).IsEmpty();
        await Assert.That(SymbolsAt(index, text, "F1").Count).IsEqualTo(202); // the definition, 200 references, T1.B.F1
        await Assert.That(SymbolsAt(index, text, "F2").Count(s => s.EndsWith("T0.F2.", StringComparison.Ordinal))).IsEqualTo(201);
        for (var k = 1; k <= levels; k++)
        {
            await Assert.That(SymbolsAt(index, text, "C").Count(s => s.EndsWith($".T{k}.C.", StringComparison.Ordinal))).IsEqualTo(201);
        }

        await Assert.That(SymbolsAt(index, text, "B").Count(s => s.EndsWith(".T1.B.", StringComparison.Ordinal))).IsEqualTo(2);
    }

    [Test]
    public async Task StructureLikeItsOwnAncestorIsACycleNotATemplate()
    {
        // `2 l like n` inside n: the member shared n's own member list, so a qualified n.l.l. ... reference walked an
        // exponential tree (one such reference ran for minutes); the LIKE is now refused, as PL/I refuses it
        var src = new System.Text.StringBuilder("P: PROC;\nDCL 1 N, 2 L LIKE N, 2 R LIKE N, 2 V FIXED;\n");
        for (var r = 0; r < 20; r++)
        {
            src.Append($"N.V = {r}; V = {r}; N{string.Concat(Enumerable.Repeat(".L", 13))}.V = {r};\n");
        }

        src.Append("END P;\n");
        var text = src.ToString();
        var index = await Within(() => IndexSource(text, "--package-name=t"));
        await Assert.That(SymbolsAt(index, text, "V").Count(s => s.EndsWith("N.V.", StringComparison.Ordinal))).IsEqualTo(41);
        await Assert.That(SymbolsAt(index, text, "N").Count).IsEqualTo(43); // the definition, LIKE N twice, two per line
    }

    [Test]
    public async Task IncludesDoublingAcrossProceduresStopAtTheExpansionBudget()
    {
        // each member opens a procedure and includes the next member twice: a new block per copy escapes the per-block cap
        const int levels = 32;
        var files = new Dictionary<string, string>();
        for (var k = 0; k < levels; k++)
        {
            files[$"A{k}.inc"] = k + 1 < levels ? $"P{k}: PROC; DCL X{k} FIXED; %INCLUDE A{k + 1}; %INCLUDE A{k + 1}; END;\n" : "DCL LEAF FIXED;\n";
        }

        files["main.pli"] = "M: PROC;\n%INCLUDE A0;\nDCL Z FIXED;\nZ = 1;\nEND M;\n";
        var index = await Within(() => IndexFiles(files, "--margins=none", "--package-name=t"));
        var main = index.Documents.Single(d => d.RelativePath == "main.pli");
        await Assert.That(main.Occurrences.Count(o => o.Symbol == "scip-pli pli t . M().Z.")).IsEqualTo(2);
    }
}
