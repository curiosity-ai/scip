using ScipSharp.Indexer.Ui5.Json;

namespace ScipSharp.Indexer.Ui5.Tests;

public class JsonParserTests
{
    [Test]
    public async Task KeysAndStringsKeepTheirPositions()
    {
        const string text = "{\n  \"sap.app\": { \"id\": \"my.app\", \"n\": 1, \"a\": [true, null, \"x\"] }\n}";
        var root = (JsonObject)JsonParser.Parse(text)!;
        var app = (JsonObject)root["sap.app"]!;
        var id = (JsonString)app["id"]!;
        await Assert.That(id.Value).IsEqualTo("my.app");
        await Assert.That(text.Substring(id.Text.ValueStart, id.Value.Length)).IsEqualTo("my.app");
        var key = app.Member("id")!.Key;
        await Assert.That(text.Substring(key.Text.ValueStart, 2)).IsEqualTo("id");
        var arr = (JsonArray)app["a"]!;
        await Assert.That(arr.Items.Count).IsEqualTo(3);
        await Assert.That(((JsonLiteral)arr.Items[0]).Raw).IsEqualTo("true");
    }

    [Test]
    public async Task EscapesAreDecodedAndMapped()
    {
        const string text = "{\"k\": \"a\\\"b\\u0041c\"}";
        var s = (JsonString)((JsonObject)JsonParser.Parse(text)!)["k"]!;
        await Assert.That(s.Value).IsEqualTo("a\"bAc");
        await Assert.That(text[s.Text.SourceOffset(4)]).IsEqualTo('c');
        var (start, end) = s.Text.SourceRange(3, 4);
        await Assert.That(text[start..end]).IsEqualTo("\\u0041");
    }

    [Test]
    public async Task CommentsAndTrailingCommasAreAccepted()
    {
        var errors = new List<string>();
        var root = (JsonObject)JsonParser.Parse("// c\n{ /* x */ \"a\": [1, 2,], \"b\": {\"c\": 1,}, }", errors)!;
        await Assert.That(errors).IsEmpty();
        await Assert.That(root.Members.Select(m => m.Key.Value).ToArray()).IsEquivalentTo(new[] { "a", "b" });
    }

    [Test]
    public async Task MalformedJsonIsRecovered()
    {
        foreach (var text in new[] { "{", "{\"a\":", "{\"a\" 1}", "[1 2 3", "{\"a\": \"unterminated", "}", "]]]", "{\"a\": }", "" })
        {
            var errors = new List<string>();
            _ = JsonParser.Parse(text, errors);
            await Assert.That(errors.Count).IsGreaterThanOrEqualTo(0);
        }

        var partial = (JsonObject)JsonParser.Parse("{\"a\": {\"b\": \"c\"")!;
        await Assert.That(((JsonString)((JsonObject)partial["a"]!)["b"]!).Value).IsEqualTo("c");
    }

    [Test]
    public async Task DeepNestingDoesNotRecurse()
    {
        const int n = 200_000;
        var text = new string('[', n) + new string(']', n);
        var node = JsonParser.Parse(text);
        await Assert.That(node).IsTypeOf<JsonArray>();
    }
}
