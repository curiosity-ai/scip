using ScipSharp.Indexer.TypeScript;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>
/// Indexes the same projects with the UI5 indexer and the (native) TypeScript indexer and checks that the controller and
/// module members the UI5 index links to are exactly the symbols the TypeScript index defines — same symbol, same
/// document, same range.
/// </summary>
public class CrossIndexerTests
{
    private const string TsConfig = """{ "compilerOptions": { "allowJs": true, "target": "es2022", "module": "es2022", "moduleResolution": "node" } }""";

    /// <summary>Copies <paramref name="source"/> to a temporary directory (adding a tsconfig allowing JS) and indexes it twice.</summary>
    private static async Task<(Index Ui5, Index TypeScript)> IndexBoth(string source)
    {
        var dir = Directory.CreateTempSubdirectory("scip-ui5-ts").FullName;
        try
        {
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
            {
                var target = Path.Combine(dir, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(file, target);
            }

            if (!File.Exists(Path.Combine(dir, "tsconfig.json")))
            {
                await File.WriteAllTextAsync(Path.Combine(dir, "tsconfig.json"), TsConfig);
            }

            var ui5 = TestSupport.IndexDirectory(dir);
            var output = Path.Combine(dir, "ts.scip");
            var stderr = new StringWriter();
            var exit = await new TypeScriptIndexer().IndexAsync(new TypeScriptOptions { Cwd = dir, Output = output }, new StringWriter(), stderr, CancellationToken.None);
            await Assert.That(exit).IsEqualTo(0).Because(stderr.ToString());
            var ts = Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output));
            return (ui5, ts);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static HashSet<(string Path, string Symbol, string Range)> Definitions(Index index) =>
        [.. index.Documents.SelectMany(d => d.Occurrences
            .Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0)
            .Select(o => (d.RelativePath, o.Symbol, Range(o))))];

    private static string Range(Occurrence o) => o.SingleLineRange is { } r ? $"{r.Line}:{r.StartCharacter}-{r.EndCharacter}" : o.MultiLineRange?.ToString() ?? "";

    /// <summary>Every <c>scip-typescript</c> symbol of the UI5 index; mismatches against the TypeScript index.</summary>
    private static (HashSet<string> Linked, List<string> Problems) Compare(Index ui5, Index ts)
    {
        var tsDefinitions = Definitions(ts);
        var tsSymbols = tsDefinitions.Select(d => d.Symbol).ToHashSet(StringComparer.Ordinal);
        var linked = new HashSet<string>(StringComparer.Ordinal);
        var problems = new List<string>();
        foreach (var doc in ui5.Documents)
        {
            foreach (var o in doc.Occurrences.Where(o => o.Symbol.StartsWith(TypeScriptSymbolsPrefix, StringComparison.Ordinal)))
            {
                linked.Add(o.Symbol);
                if (!tsSymbols.Contains(o.Symbol))
                {
                    problems.Add($"not defined by the TypeScript index: {o.Symbol} ({doc.RelativePath})");
                }
                else if ((o.SymbolRoles & (int)SymbolRole.Definition) != 0 && !tsDefinitions.Contains((doc.RelativePath, o.Symbol, Range(o))))
                {
                    problems.Add($"defined elsewhere by the TypeScript index: {o.Symbol} at {doc.RelativePath}:{Range(o)}");
                }
            }
        }

        return (linked, problems);
    }

    private const string TypeScriptSymbolsPrefix = "scip-typescript npm ";

    /// <summary>The (full) symbols referenced at <paramref name="text"/> in a document of the UI5 index.</summary>
    private static List<string> HandlerAt(Index ui5, string root, string path, string text) =>
        TestSupport.SymbolsAt(ui5, path, File.ReadAllText(Path.Combine(root, path)), text, shorten: false);

    [Test]
    public async Task TrickyControllersLinkToTheTypeScriptIndexersSymbols()
    {
        var root = Path.Combine(TestSupport.TestData, "linking", "tricky");
        var (ui5, ts) = await IndexBoth(root);
        var (linked, problems) = Compare(ui5, ts);
        await Assert.That(problems).IsEmpty();

        const string pkg = "scip-typescript npm @my/app 2.0.0 ";
        const string tricky = "webapp/view/Tricky.view.xml";
        const string js = pkg + "webapp/controller/`Tricky.controller.js`/";
        // Object-literal properties are numbered over the whole file: two earlier `onSave:` (one inside a template
        // substitution) and one in a nested object literal; the destructuring patterns and the regular expression do not count.
        await Assert.That(HandlerAt(ui5, root, tricky, "onSave")).IsEquivalentTo(new[] { js + "onSave3:" });
        await Assert.That(HandlerAt(ui5, root, tricky, "onCancel")).IsEquivalentTo(new[] { js + "onCancel0:" });
        await Assert.That(HandlerAt(ui5, root, tricky, "onDelete")).IsEquivalentTo(new[] { js + "onDelete0:" });
        await Assert.That(HandlerAt(ui5, root, tricky, "onQuoted")).IsEquivalentTo(new[] { js + "`\"onQuoted\"0`:" });
        await Assert.That(HandlerAt(ui5, root, tricky, "formatter")).IsEquivalentTo(new[] { js + "formatter0:" });
        // Object-literal methods get local symbols in the TypeScript index: this indexer's own symbol stays.
        await Assert.That(HandlerAt(ui5, root, tricky, "onShorthand")).IsEquivalentTo(new[] { "scip-ui5 ui5 my.app 1.0.0 my/app/controller/Tricky#onShorthand()." });

        const string main = "webapp/view/Main.view.xml";
        const string cls = pkg + "webapp/controller/`Main.controller.ts`/Main#";
        await Assert.That(HandlerAt(ui5, root, main, "onPress")).IsEquivalentTo(new[] { cls + "onPress." });
        await Assert.That(HandlerAt(ui5, root, main, "onLoad")).IsEquivalentTo(new[] { cls + "onLoad()." });
        await Assert.That(HandlerAt(ui5, root, main, "onOverload")).IsEquivalentTo(new[] { cls + "onOverload()." });
        await Assert.That(HandlerAt(ui5, root, main, "onTyped")).IsEquivalentTo(new[] { cls + "onTyped." });
        await Assert.That(HandlerAt(ui5, root, main, "onInit")).IsEquivalentTo(new[] { cls + "onInit()." });
        await Assert.That(linked).Contains(pkg + "webapp/controller/`Main.controller.ts`/Main#");
    }

    [Test]
    public async Task ShopSnapshotLinksToTheTypeScriptIndexersSymbols()
    {
        var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "shop");
        var (ui5, ts) = await IndexBoth(root);
        var (linked, problems) = Compare(ui5, ts);
        await Assert.That(problems).IsEmpty();
        await Assert.That(linked).Contains("scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onPress0:");
        await Assert.That(linked).Contains("scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductDetail.controller.ts`/ProductDetail#onNavBack().");
        await Assert.That(linked).Contains("scip-typescript npm demo-shop 1.0.0 webapp/model/`formatter.js`/statusText0:");
    }

    public static IEnumerable<string> Corpora() =>
        Directory.EnumerateDirectories(Path.Combine(TestSupport.TestData, "corpus")).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Corpora))]
    public async Task CorpusLinksToTheTypeScriptIndexersSymbols(string name)
    {
        var (ui5, ts) = await IndexBoth(Path.Combine(TestSupport.TestData, "corpus", name));
        var (linked, problems) = Compare(ui5, ts);
        await Assert.That(problems).IsEmpty();
        await Assert.That(linked.Count).IsGreaterThan(0);
    }

    [Test]
    public async Task LinkingCanBeTurnedOff()
    {
        var root = Path.Combine(TestSupport.TestData, "linking", "tricky");
        var index = TestSupport.IndexDirectory(root, options: new Ui5IndexerOptions { PackageName = "tricky", LinkTypeScript = false });
        await Assert.That(index.Documents.SelectMany(d => d.Occurrences).Any(o => o.Symbol.StartsWith(TypeScriptSymbolsPrefix, StringComparison.Ordinal))).IsFalse();
        await Assert.That(HandlerAt(index, root, "webapp/view/Tricky.view.xml", "onSave")).IsEquivalentTo(new[] { "scip-ui5 ui5 my.app 1.0.0 my/app/controller/Tricky#onSave()." });
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }
}
