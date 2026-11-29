using System.Xml;
using ScipSharp.Indexer.Ui5.Xml;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>
/// Cross-checks the position-preserving parser against <see cref="XmlReader"/> on every well-formed XML file of the
/// test data: same elements in the same order, same namespace URIs, same attribute values, and element/attribute
/// positions that agree with <see cref="IXmlLineInfo"/>.
/// </summary>
public class XmlCrossCheckTests
{
    public static IEnumerable<string> XmlFiles() =>
        Directory.EnumerateFiles(TestSupport.TestData, "*.xml", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}output{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Select(f => Path.GetRelativePath(TestSupport.TestData, f))
            .Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(XmlFiles))]
    public async Task AgreesWithXmlReader(string relativePath)
    {
        var text = File.ReadAllText(Path.Combine(TestSupport.TestData, relativePath));
        var expected = new List<(string Name, string Ns, int Line, int Column, List<(string Name, string Value, int Line, int Column)> Attributes)>();
        using (var reader = XmlReader.Create(new StringReader(text), new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore }))
        {
            var info = (IXmlLineInfo)reader;
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                var element = (reader.Name, reader.NamespaceURI, info.LineNumber, info.LinePosition, new List<(string, string, int, int)>());
                if (reader.MoveToFirstAttribute())
                {
                    do
                    {
                        element.Item5.Add((reader.Name, reader.Value, info.LineNumber, info.LinePosition));
                    }
                    while (reader.MoveToNextAttribute());

                    reader.MoveToElement();
                }

                expected.Add(element);
            }
        }

        var doc = XmlParser.Parse(text);
        await Assert.That(doc.Errors).IsEmpty();
        var source = new Text.SourceText(text);
        var actual = doc.Root!.DescendantsAndSelf().ToList();
        await Assert.That(actual.Count).IsEqualTo(expected.Count);
        for (var i = 0; i < actual.Count; i++)
        {
            var (name, ns, line, column, attributes) = expected[i];
            var e = actual[i];
            await Assert.That(e.Name).IsEqualTo(name);
            await Assert.That(e.NamespaceUri).IsEqualTo(ns);
            // IXmlLineInfo is 1-based and points at the name (after '<'); tabs count as one character there too.
            await Assert.That(source.Position(e.NameStart)).IsEqualTo((line - 1, column - 1));
            await Assert.That(e.Attributes.Count).IsEqualTo(attributes.Count);
            for (var k = 0; k < attributes.Count; k++)
            {
                var a = e.Attributes[k];
                await Assert.That(a.Name).IsEqualTo(attributes[k].Name);
                await Assert.That(a.Value).IsEqualTo(attributes[k].Value);
                await Assert.That(source.Position(a.NameStart)).IsEqualTo((attributes[k].Line - 1, attributes[k].Column - 1));
            }
        }
    }
}
