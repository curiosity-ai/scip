using ScipSharp.Indexer.Ui5.Binding;

namespace ScipSharp.Indexer.Ui5.Tests;

public class BindingParserTests
{
    private static List<string> Paths(string value) =>
        [.. BindingParser.Parse(value).Paths.Select(p => $"{p.Model ?? "-"}>{p.Path}@{p.Start}:{p.Role}{(p.Main ? "*" : "")}")];

    private static List<string> Functions(string value) =>
        [.. BindingParser.Parse(value).Functions.Select(f => $"{f.Role}:{f.Name}@{f.Start}")];

    [Test]
    public async Task PlainValuesAreNotBindings()
    {
        await Assert.That(BindingParser.Parse("Save").BindingCount).IsEqualTo(0);
        await Assert.That(Paths("\\{escaped\\}")).IsEmpty();
    }

    [Test]
    public async Task SimpleBindings()
    {
        await Assert.That(Paths("{/Products}")).IsEquivalentTo(new[] { "->/Products@1:Value*" });
        await Assert.That(Paths("{i18n>title}")).IsEquivalentTo(new[] { "i18n>title@6:Value*" });
        await Assert.That(Paths("{ invoice>Quantity }")).IsEquivalentTo(new[] { "invoice>Quantity@10:Value*" });
    }

    [Test]
    public async Task CompositeStringsHaveSeveralBindings()
    {
        var r = BindingParser.Parse("Hello {/name}, you have {count} {i18n>items}");
        await Assert.That(r.BindingCount).IsEqualTo(3);
        await Assert.That(Paths("Hello {/name}!")).IsEquivalentTo(new[] { "->/name@7:Value*" });
    }

    [Test]
    public async Task BindingInfoWithPartsFormatterAndType()
    {
        const string v = "{ parts: ['invoice>ExtendedPrice', { path: 'view>/currency' }], type: 'sap.ui.model.type.Currency', formatter: '.format' }";
        await Assert.That(Paths(v)).IsEquivalentTo(new[]
        {
            $"invoice>ExtendedPrice@{v.IndexOf("ExtendedPrice", StringComparison.Ordinal)}:Value",
            $"view>/currency@{v.IndexOf("/currency", StringComparison.Ordinal)}:Value",
        });
        await Assert.That(Functions(v)).IsEquivalentTo(new[]
        {
            $"Type:sap.ui.model.type.Currency@{v.IndexOf("sap.ui", StringComparison.Ordinal)}",
            $"Formatter:.format@{v.IndexOf(".format", StringComparison.Ordinal)}",
        });
    }

    [Test]
    public async Task ModelKeyAppliesToPath()
    {
        var p = BindingParser.Parse("{path: '/Items', model: 'data'}").Paths.Single();
        await Assert.That(p.Model).IsEqualTo("data");
        await Assert.That(p.Path).IsEqualTo("/Items");
    }

    [Test]
    public async Task SortersFiltersAndParametersAreRelativeToTheMainPath()
    {
        const string v = "{path: '/Products', sorter: [{path: 'name'}, {path: 'price', descending: true}], filters: {path: 'stock', operator: 'GT', value1: 0, filters: [{path: 'x'}]}, parameters: {$expand: 'category($select=name),reviews', select: 'a, b'}, events: {change: '.onChange'}}";
        var paths = BindingParser.Parse(v).Paths;
        var main = paths.Single(p => p.Role == PathRole.Value);
        await Assert.That(main.Main).IsTrue();
        await Assert.That(paths.Where(p => p.Role == PathRole.Sorter).Select(p => p.Path).ToArray()).IsEquivalentTo(new[] { "name", "price" });
        await Assert.That(paths.Where(p => p.Role == PathRole.Filter).Select(p => p.Path).ToArray()).IsEquivalentTo(new[] { "stock", "x" });
        await Assert.That(paths.Where(p => p.Role == PathRole.Expand).Select(p => p.Path).ToArray()).IsEquivalentTo(new[] { "category", "reviews" });
        await Assert.That(paths.Where(p => p.Role == PathRole.Select).Select(p => p.Path).ToArray()).IsEquivalentTo(new[] { "a", "b" });
        await Assert.That(paths.All(p => p.Group == main.Group)).IsTrue();
        foreach (var p in paths)
        {
            await Assert.That(v.Substring(p.Start, p.Path.Length)).IsEqualTo(p.Path);
        }

        await Assert.That(Functions(v)).IsEquivalentTo(new[] { $"EventHandler:.onChange@{v.IndexOf(".onChange", StringComparison.Ordinal)}" });
    }

    [Test]
    public async Task ExpressionBindings()
    {
        const string v = "{= ${invoice>ExtendedPrice} > 50 ? 'Error' : ${path: 'status', type: 'X'} === '}' && Helper.isOk(%{flag}) && odata.concat('a') }";
        var paths = BindingParser.Parse(v).Paths;
        await Assert.That(paths.Select(p => (p.Model, p.Path)).ToArray()).IsEquivalentTo(new (string?, string)[] { ("invoice", "ExtendedPrice"), (null, "status"), (null, "flag") });
        await Assert.That(paths.All(p => v.Substring(p.Start, p.Path.Length) == p.Path)).IsTrue();
        var calls = BindingParser.Parse(v).Functions.Where(f => f.Role == FunctionRole.ExpressionCall).Select(f => f.Name).ToArray();
        await Assert.That(calls).IsEquivalentTo(new[] { "Helper.isOk" });
        await Assert.That(BindingParser.Parse("{:= ${/a} }").Paths.Single().Path).IsEqualTo("/a");
    }

    [Test]
    public async Task QuotesInSimpleBindingsAreNotStringDelimiters()
    {
        await Assert.That(Paths("{i18n>it's}")).IsEquivalentTo(new[] { "i18n>it's@6:Value*" });
    }

    [Test]
    public async Task UnbalancedBracesStopTheScan()
    {
        await Assert.That(Paths("{/a} {unclosed")).IsEquivalentTo(new[] { "->/a@1:Value*" });
        await Assert.That(BindingParser.Parse("{path: 'x'").Paths).IsEmpty();
    }

    [Test]
    public async Task JsLiteralParsesRequireObjects()
    {
        var o = (JsObject)JsLiteral.ParseAll("{ Formatter: 'my/app/model/formatter', \"Currency\": \"sap/ui/model/type/Currency\" }")!;
        await Assert.That(o.Members.Select(m => m.Key).ToArray()).IsEquivalentTo(new[] { "Formatter", "Currency" });
        await Assert.That(JsLiteral.ParseAll("{ a: ")).IsNull();
        await Assert.That(JsLiteral.ParseAll(new string('[', 10_000) + new string(']', 10_000))).IsNull();
    }
}
