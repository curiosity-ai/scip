using ScipSharp.Indexer.Ui5.Xml;

namespace ScipSharp.Indexer.Ui5.Tests;

public class XmlParserTests
{
    [Test]
    public async Task ElementAndAttributePositionsAreExact()
    {
        const string text = "<mvc:View xmlns:mvc=\"sap.ui.core.mvc\" xmlns=\"sap.m\">\n  <Button text = 'Save' press=\".onSave\"/>\n</mvc:View>";
        var doc = XmlParser.Parse(text);
        await Assert.That(doc.Errors).IsEmpty();
        var root = doc.Root!;
        await Assert.That(root.LocalName).IsEqualTo("View");
        await Assert.That(root.NamespaceUri).IsEqualTo("sap.ui.core.mvc");
        await Assert.That(text.Substring(root.LocalNameStart, root.LocalName.Length)).IsEqualTo("View");
        var button = root.Elements.Single();
        await Assert.That(button.NamespaceUri).IsEqualTo("sap.m");
        await Assert.That(text.Substring(button.NameStart, 6)).IsEqualTo("Button");
        var textAttr = button.Attribute("text")!;
        await Assert.That(text.Substring(textAttr.NameStart, 4)).IsEqualTo("text");
        await Assert.That(text.Substring(textAttr.ValueStart, textAttr.Value.Length)).IsEqualTo("Save");
        var press = button.Attribute("press")!;
        var (s, e) = press.SourceRange(1, press.Value.Length);
        await Assert.That(text[s..e]).IsEqualTo("onSave");
    }

    [Test]
    public async Task EntityReferencesMapBackToTheirSource()
    {
        const string text = "<a v=\"x &gt; 1 &amp;&amp; y&#x41;&#66;z\"/>";
        var a = XmlParser.Parse(text).Root!.Attribute("v")!;
        await Assert.That(a.Value).IsEqualTo("x > 1 && yABz");
        // 'y' and 'z' keep their positions; the '>' spans the whole '&gt;'.
        var y = a.Value.IndexOf('y', StringComparison.Ordinal);
        await Assert.That(text[a.SourceOffset(y)]).IsEqualTo('y');
        var z = a.Value.IndexOf('z', StringComparison.Ordinal);
        await Assert.That(text[a.SourceOffset(z)]).IsEqualTo('z');
        var (gs, ge) = a.SourceRange(2, 3);
        await Assert.That(text[gs..ge]).IsEqualTo("&gt;");
        var (ys, ye) = a.SourceRange(y, z + 1);
        await Assert.That(text[ys..ye]).IsEqualTo("y&#x41;&#66;z");
    }

    [Test]
    public async Task NewlinesInAttributesAreNormalizedButKeepPositions()
    {
        const string text = "<a v=\"{\n  path: 'x'\n}\"/>";
        var a = XmlParser.Parse(text).Root!.Attribute("v")!;
        await Assert.That(a.Value).IsEqualTo("{   path: 'x' }");
        var x = a.Value.IndexOf('x', StringComparison.Ordinal);
        await Assert.That(text[a.SourceOffset(x)]).IsEqualTo('x');
    }

    [Test]
    public async Task CommentsCdataProcessingInstructionsAndDoctypeAreSkipped()
    {
        const string text = "<?xml version=\"1.0\"?>\n<!DOCTYPE x [ <!ENTITY e \"v\"> ]>\n<!-- <b/> -->\n<a><![CDATA[<not-an-element/>]]><!-- c --><b/></a>";
        var doc = XmlParser.Parse(text);
        await Assert.That(doc.Errors).IsEmpty();
        await Assert.That(doc.Root!.Name).IsEqualTo("a");
        await Assert.That(doc.Root.Elements.Select(e => e.Name).ToArray()).IsEquivalentTo(new[] { "b" });
        await Assert.That(doc.Root.Children.OfType<XmlText>().Single().Value).IsEqualTo("<not-an-element/>");
    }

    [Test]
    public async Task TextNodesDecodeAndMap()
    {
        const string text = "<p>a &lt;b&gt; c</p>";
        var t = XmlParser.Parse(text).Root!.SingleText()!;
        await Assert.That(t.Value).IsEqualTo("a <b> c");
        await Assert.That(text[t.SourceOffset(t.Value.Length - 1)]).IsEqualTo('c');
    }

    [Test]
    public async Task MalformedInputIsRecovered()
    {
        const string text = "<a x=\"1\" y=2 z><b><c></b><d k=\"v\"></a></stray><e/>";
        var doc = XmlParser.Parse(text);
        await Assert.That(doc.Root!.Name).IsEqualTo("a");
        await Assert.That(doc.Errors).IsNotEmpty();
        var names = doc.Root.DescendantsAndSelf().Select(e => e.Name).ToArray();
        await Assert.That(names).Contains("b");
    }

    [Test]
    public async Task UnterminatedConstructsDoNotThrow()
    {
        foreach (var text in new[] { "<a", "<a b=\"", "<a><!--", "<a><![CDATA[x", "<", "<<<<", "</a>", "<a b", "<a>&", "<a>&#xFFFFFFFF;</a>", "" })
        {
            var doc = XmlParser.Parse(text);
            await Assert.That(doc).IsNotNull();
        }
    }

    [Test]
    public async Task UndeclaredPrefixIsReported()
    {
        var doc = XmlParser.Parse("<x:a/>");
        await Assert.That(doc.Errors.Any(e => e.Contains("undeclared", StringComparison.Ordinal))).IsTrue();
        await Assert.That(doc.Root!.NamespaceUri).IsEqualTo("");
    }

    [Test]
    public async Task DefaultNamespaceIsInheritedAndOverridden()
    {
        var doc = XmlParser.Parse("<a xmlns=\"sap.m\"><b><c xmlns=\"sap.f\"><d/></c></b></a>");
        var all = doc.Root!.DescendantsAndSelf().ToDictionary(e => e.Name, e => e.NamespaceUri);
        await Assert.That(all["b"]).IsEqualTo("sap.m");
        await Assert.That(all["d"]).IsEqualTo("sap.f");
    }
}
