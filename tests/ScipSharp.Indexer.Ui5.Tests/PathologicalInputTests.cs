using System.Diagnostics;
using System.Text;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>
/// Inputs that would overflow the stack or take quadratic/exponential time with a naive implementation. Indexing runs
/// on a thread with a small stack so that any recursion proportional to the input shows up deterministically.
/// </summary>
public class PathologicalInputTests
{
    private const string Manifest = """{ "sap.app": { "id": "p.app", "dataSources": { "main": { "uri": "/x/", "settings": { "localUri": "localService/metadata.xml" } } } }, "sap.ui5": { "models": { "": { "dataSource": "main" } } } }""";

    private const string Metadata = """
        <edmx:Edmx Version="4.0" xmlns:edmx="http://docs.oasis-open.org/odata/ns/edmx"><edmx:DataServices>
        <Schema Namespace="P" xmlns="http://docs.oasis-open.org/odata/ns/edm">
          <EntityType Name="A" BaseType="P.B"><Property Name="x" Type="Edm.String"/><NavigationProperty Name="self" Type="P.A"/></EntityType>
          <EntityType Name="B" BaseType="P.A"/>
          <EntityContainer Name="C"><EntitySet Name="As" EntityType="P.A"/></EntityContainer>
        </Schema></edmx:DataServices></edmx:Edmx>
        """;

    private static (Index Index, List<string> Warnings, TimeSpan Elapsed) Run(params (string Path, string Content)[] files)
    {
        var all = new Dictionary<string, string> { ["webapp/manifest.json"] = Manifest, ["webapp/localService/metadata.xml"] = Metadata };
        foreach (var (p, c) in files)
        {
            all[p] = c;
        }

        Index? index = null;
        Exception? error = null;
        var warnings = new List<string>();
        var sw = Stopwatch.StartNew();
        var thread = new Thread(
            () =>
            {
                try
                {
                    index = TestSupport.IndexFiles(all, warnings);
                }
                catch (Exception e)
                {
                    error = e;
                }
            },
            maxStackSize: 1024 * 1024);
        thread.Start();
        thread.Join();
        sw.Stop();
        return error is null ? (index!, warnings, sw.Elapsed) : throw new InvalidOperationException("indexing failed", error);
    }

    private static string Repeat(string s, int n) => string.Concat(Enumerable.Repeat(s, n));

    private static string ViewOf(string body) =>
        $"<mvc:View xmlns=\"sap.m\" xmlns:mvc=\"sap.ui.core.mvc\" controllerName=\"p.app.controller.C\">{body}</mvc:View>";

    [Test]
    public async Task DeeplyNestedXmlIsIterative()
    {
        const int n = 100_000;
        var (index, _, elapsed) = Run(
            ("webapp/view/Deep.view.xml", ViewOf(Repeat("<VBox><items>", n) + "<Text text=\"{x}\"/>" + Repeat("</items></VBox>", n))),
            ("webapp/view/Unclosed.view.xml", ViewOf(Repeat("<VBox>", n))),
            ("webapp/annotations/deep.xml", "<edmx:Edmx xmlns:edmx=\"e\"><Schema Namespace=\"Q\">" + Repeat("<Record>", n) + "</Schema></edmx:Edmx>"));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        var deep = index.Documents.Single(d => d.RelativePath == "webapp/view/Deep.view.xml");
        await Assert.That(deep.Occurrences.Count(o => o.Symbol.EndsWith("sap/m/VBox#", StringComparison.Ordinal))).IsEqualTo(n);
        await Assert.That(elapsed).IsLessThan(TimeSpan.FromSeconds(60));
    }

    [Test]
    public async Task HugeAndHostileAttributeValuesAreLinear()
    {
        var (index, _, elapsed) = Run(
            ("webapp/view/Braces.view.xml", ViewOf($"<Text text=\"{new string('{', 500_000)}\"/><Text text=\"{Repeat("{x}", 100_000)}\"/>")),
            ("webapp/view/Nested.view.xml", ViewOf($"<Text text=\"{Repeat("{a:", 50_000)}1{new string('}', 50_000)}\"/>")),
            ("webapp/view/Quotes.view.xml", ViewOf($"<Text text=\"{{path: {Repeat("'", 200_000)}}}\"/><Text text=\"{{= {Repeat("${a} + ", 50_000)}1}}\"/>")),
            ("webapp/view/Handlers.view.xml", ViewOf($"<Button press=\"{Repeat(".on;", 100_000)}\"/><Button press=\"{Repeat(".on(", 100_000)}\"/>")),
            ("webapp/view/Paths.view.xml", ViewOf($"<Text text=\"{{/As{Repeat("/self", 50_000)}/x}}\"/><Text text=\"{{/As{Repeat("(", 50_000)}}}\"/><Text text=\"{{/As{Repeat("(1)/self", 30_000)}}}\"/>")),
            ("webapp/view/Require.view.xml", ViewOf($"<Text xmlns:core=\"sap.ui.core\" core:require=\"{{{Repeat("A: 'a/b', ", 50_000)}}}\"/>")));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        var paths = index.Documents.Single(d => d.RelativePath == "webapp/view/Paths.view.xml");
        await Assert.That(paths.Occurrences.Count(o => o.Symbol.EndsWith("A#self.", StringComparison.Ordinal))).IsGreaterThanOrEqualTo(50_000);
        await Assert.That(elapsed).IsLessThan(TimeSpan.FromSeconds(60));
    }

    [Test]
    public async Task HostileAnnotationsAndCyclicInheritanceTerminate()
    {
        var annotations = new StringBuilder("<edmx:Edmx xmlns:edmx=\"e\"><edmx:Reference><edmx:Include Namespace=\"P\" Alias=\"S\"/></edmx:Reference><Schema Namespace=\"Z\">");
        annotations.Append("<Annotations Target=\"S.A").Append(Repeat("/self", 20_000)).Append("/x\"><Annotation Term=\"UI.Hidden\"/></Annotations>");
        annotations.Append("<Annotations Target=\"S.A\"><Annotation Term=\"UI.LineItem\" Path=\"").Append(Repeat("self/", 50_000)).Append("missing\"/>");
        annotations.Append("<Annotation Term=\"UI.X\" EnumMember=\"").Append(Repeat("UI.E/M ", 50_000)).Append("\"/></Annotations>");
        annotations.Append("<Annotations Target=\"S.As(").Append('(', 50_000).Append("\"/>");
        annotations.Append("</Schema></edmx:Edmx>");
        var (index, _, elapsed) = Run(("webapp/annotations/a.xml", annotations.ToString()), ("webapp/view/V.view.xml", ViewOf("<Text text=\"{/As/missing}\"/>")));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(elapsed).IsLessThan(TimeSpan.FromSeconds(60));
    }

    [Test]
    public async Task MalformedFilesAreIndexedOrSkippedWithoutFailing()
    {
        var (index, _, _) = Run(
            ("webapp/view/Broken.view.xml", "<mvc:View xmlns:mvc=\"sap.ui.core.mvc\" xmlns=\"sap.m\"><Button text=\"{i18n>x\" press=\".on\"><Unclosed attr='"),
            ("webapp/view/Garbage.view.xml", "\u0000\u0001<<>>&&&;;;</></>"),
            ("webapp/view/Empty.view.xml", ""),
            ("other/manifest.json", "{ \"sap.app\": { \"id\": [ }, \"sap.ui5\": "),
            ("webapp/i18n/i18n.properties", "a\\\n" + Repeat("\\\n", 100_000) + "=b\n=noKey\nkey\n"),
            ("webapp/controller/C.controller.js", new string('"', 300_000) + "\n" + new string('x', 100_000) + "(){\n" + Repeat("onX: function () {\n", 10_000)),
            ("webapp/localService/broken.xml", "<edmx:Edmx xmlns:edmx=\"e\"><Schema Namespace=\"B\"><EntityType Name=\"T\"><Property Name=\"p\" Type=\"Collection(\"/>"));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(index.Documents.Any(d => d.RelativePath == "webapp/view/Broken.view.xml")).IsTrue();
    }

    [Test]
    public async Task DeepJsonManifestIsIterative()
    {
        const int n = 200_000;
        var manifest = "{ \"sap.app\": { \"id\": \"p.app\", \"title\": \"{{t}}\" }, \"x\": " + new string('[', n) + "\"{{deep}}\"" + new string(']', n) + "}";
        var (index, _, _) = Run(("webapp/manifest.json", manifest));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        var doc = index.Documents.Single(d => d.RelativePath == "webapp/manifest.json");
        await Assert.That(doc.Occurrences.Any(o => o.Symbol.EndsWith("i18n#t.", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task ManyNamespacePrefixesAndStrayEndTagsStayCheap()
    {
        const int n = 20_000;
        var sb = new StringBuilder("<mvc:View xmlns:mvc=\"sap.ui.core.mvc\" xmlns=\"sap.m\">");
        for (var i = 0; i < n; i++)
        {
            sb.Append($"<VBox xmlns:p{i}=\"ns{i}\">");
        }

        sb.Append(Repeat("</nope>", n)).Append(Repeat("</VBox>", n)).Append("</mvc:View>");
        var (index, _, elapsed) = Run(("webapp/view/Ns.view.xml", sb.ToString()));
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(elapsed).IsLessThan(TimeSpan.FromSeconds(60));
    }
}
