using System.Collections.Immutable;
using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using ScipSharp.Indexer.DotNet.Xaml;

namespace ScipSharp.Indexer.DotNet.Tests;

/// <summary>The XAML tokenizer, the markup-extension parser, selectors and XAML namespace resolution.</summary>
public class XamlSyntaxTests
{
    [Test]
    public async Task TokenizerKeepsNameAndValuePositions()
    {
        const string text = "<Window x:Class=\"A.B\"\r\n  xmlns:x='u'>\n  <local:Foo  Grid.Row = \"1\" />\n</Window>";
        var document = XamlDocument.Parse(text);
        var root = document.Root!;
        await Assert.That(root.Name.LocalName).IsEqualTo("Window");
        await Assert.That(root.Attributes.Count).IsEqualTo(2);

        var classAttribute = root.Attributes[0];
        await Assert.That(classAttribute.Name.Prefix).IsEqualTo("x");
        await Assert.That(classAttribute.Name.LocalName).IsEqualTo("Class");
        await Assert.That(text.Substring(classAttribute.ValueStart, classAttribute.Value.Length)).IsEqualTo("A.B");
        await Assert.That(root.Attributes[1].Value).IsEqualTo("u");

        var child = root.Children.Single();
        await Assert.That(child.Name.Prefix).IsEqualTo("local");
        await Assert.That(document.Position(child.Name.LocalStart)).IsEqualTo(new Microsoft.CodeAnalysis.Text.LinePosition(2, 9));
        var row = child.Attributes.Single();
        await Assert.That(row.Name.LocalName).IsEqualTo("Grid.Row");
        await Assert.That(document.Position(row.ValueStart)).IsEqualTo(new Microsoft.CodeAnalysis.Text.LinePosition(2, 26));
        await Assert.That(document.Position(root.EndTagNameStart)).IsEqualTo(new Microsoft.CodeAnalysis.Text.LinePosition(3, 2));
    }

    [Test]
    public async Task TokenizerSkipsCommentsCDataDeclarationsAndProcessingInstructions()
    {
        const string text = "<?xml version='1.0'?><!DOCTYPE x [<!ENTITY a 'b'>]><!-- <Fake/> --><Root><![CDATA[<NotAnElement/>]]><Real/></Root>";
        var root = XamlDocument.Parse(text).Root!;
        await Assert.That(root.Name.LocalName).IsEqualTo("Root");
        await Assert.That(root.Children.Select(c => c.Name.LocalName).ToList()).IsEquivalentTo(["Real"]);
    }

    [Test]
    [Arguments("")]
    [Arguments("<")]
    [Arguments("<Root")]
    [Arguments("<Root a=\"unterminated")]
    [Arguments("<Root a=unquoted b><Child></Root>")]
    [Arguments("</Stray><Root></Other></Root></Root>")]
    [Arguments("<!-- unterminated comment <Root>")]
    [Arguments("<![CDATA[ unterminated")]
    [Arguments("<Root><Child <Next/></Root>")]
    [Arguments("<Root a=\"{Binding\" b='}}}{{{'/>")]
    [Arguments("<<<>>>&&&;;;=\"\"''")]
    public async Task TokenizerToleratesMalformedMarkup(string text)
    {
        var document = XamlDocument.Parse(text);
        foreach (var root in document.Roots)
        {
            await Assert.That(root.Name.LocalName.Length).IsGreaterThan(0);
        }
    }

    [Test]
    public async Task TokenizerDropsMismatchedEndTagsAndRecoversNesting()
    {
        var root = XamlDocument.Parse("<A><B><C></B><D/></A>").Root!;
        var b = root.Children[0];
        await Assert.That(b.Name.LocalName).IsEqualTo("B");
        await Assert.That(b.Children.Single().Name.LocalName).IsEqualTo("C");
        // </B> closed C and B; D is a child of A.
        await Assert.That(root.Children.Count).IsEqualTo(2);
    }

    [Test]
    public async Task TokenizerIsLinearOnDeepNestingAndStrayEndTags()
    {
        const int depth = 200_000;
        var text = string.Concat(Enumerable.Repeat("<StackPanel>", depth)) + string.Concat(Enumerable.Repeat("</Nope>", depth))
                   + string.Concat(Enumerable.Repeat("</StackPanel>", depth));
        var stopwatch = Stopwatch.StartNew();
        var document = XamlDocument.Parse(text);
        stopwatch.Stop();
        var count = 0;
        for (var element = document.Root; element is not null; element = element.Children.FirstOrDefault())
        {
            count++;
        }

        await Assert.That(count).IsEqualTo(depth);
        await Assert.That(stopwatch.Elapsed).IsLessThan(TimeSpan.FromSeconds(10));
    }

    [Test]
    public async Task MarkupExtensionArgumentsAndOffsets()
    {
        const string value = "{Binding Path=Customer.Name, Mode=TwoWay, Converter={StaticResource Conv}, StringFormat='{0}, {1}'}";
        var extension = MarkupExtension.Parse(value, 100)!;
        await Assert.That(extension.TypeName.LocalName).IsEqualTo("Binding");
        await Assert.That(extension.TypeName.Start).IsEqualTo(101);
        var path = extension.Argument("Path")!;
        await Assert.That(path.Text).IsEqualTo("Customer.Name");
        await Assert.That(value.Substring(path.Start - 100, path.Text.Length)).IsEqualTo("Customer.Name");
        await Assert.That(extension.Argument("Mode")!.Text).IsEqualTo("TwoWay");
        var converter = extension.Argument("Converter")!.Extension!;
        await Assert.That(converter.TypeName.LocalName).IsEqualTo("StaticResource");
        await Assert.That(converter.Positional.Single().Text).IsEqualTo("Conv");
        await Assert.That(value.Substring(converter.Positional[0].Start - 100, 4)).IsEqualTo("Conv");
        await Assert.That(extension.Argument("StringFormat")!.Text).IsEqualTo("{0}, {1}");
    }

    [Test]
    public async Task MarkupExtensionPositionalAndPrefixedNames()
    {
        var extension = MarkupExtension.Parse("{x:Static local:Constants.Title}", 0)!;
        await Assert.That(extension.TypeName.Prefix).IsEqualTo("x");
        await Assert.That(extension.TypeName.LocalName).IsEqualTo("Static");
        await Assert.That(extension.TypeName.LocalStart).IsEqualTo(3);
        await Assert.That(extension.ArgumentOrFirst("Member")!.Text).IsEqualTo("local:Constants.Title");

        var indexer = MarkupExtension.Parse("{Binding Items[0].Name, ElementName=list}", 0)!;
        await Assert.That(indexer.Positional.Single().Text).IsEqualTo("Items[0].Name");
        await Assert.That(indexer.Argument("ElementName")!.Text).IsEqualTo("list");
    }

    [Test]
    [Arguments("{}{Binding}")]
    [Arguments("plain text")]
    [Arguments("{")]
    [Arguments("{ }")]
    public async Task NotAMarkupExtension(string value)
    {
        await Assert.That(MarkupExtension.Parse(value, 0)).IsNull();
    }

    [Test]
    [Arguments("{Binding Name")]
    [Arguments("{Binding Path=")]
    [Arguments("{Binding ,,,=,=}")]
    [Arguments("{Binding Converter={StaticResource")]
    [Arguments("{Binding 'unterminated}")]
    public async Task MarkupExtensionToleratesMalformedValues(string value)
    {
        await Assert.That(MarkupExtension.Parse(value, 0)?.TypeName.LocalName).IsEqualTo("Binding");
    }

    [Test]
    public async Task DeeplyNestedMarkupExtensionsDoNotOverflow()
    {
        const int depth = 100_000;
        var value = string.Concat(Enumerable.Repeat("{A B=", depth)) + "x" + new string('}', depth);
        var extension = MarkupExtension.Parse(value, 0);
        var levels = 0;
        for (var current = extension; current is not null; current = current.Argument("B")?.Extension)
        {
            levels++;
        }

        await Assert.That(levels).IsLessThanOrEqualTo(MarkupExtension.MaxDepth);
        await Assert.That(levels).IsGreaterThan(1);
    }

    [Test]
    public async Task AvaloniaSelectorTypes()
    {
        var types = XamlAnalysis.SelectorTypes("Button.primary:pointerover /template/ local|Badge#PART_Text, TextBlock[IsVisible=True] > :is(Control)", 10).ToList();
        await Assert.That(types.Select(t => t.Qualified).ToList()).IsEquivalentTo(["Button", "local|Badge", "TextBlock", "Control"]);
        await Assert.That(types[1].Offset).IsEqualTo(10 + "Button.primary:pointerover /template/ ".Length);
    }

    private static CSharpCompilation Compile(string assemblyName, string source, params MetadataReference[] references) =>
        CSharpCompilation.Create(
            assemblyName,
            [CSharpSyntaxTree.ParseText(source)],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location), .. references],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    /// <summary>A stand-in for a UI framework assembly: it maps its XAML namespace URI with <c>XmlnsDefinitionAttribute</c>.</summary>
    private static PortableExecutableReference FrameworkStub()
    {
        var stub = Compile("Avalonia.Controls", """
            [assembly: Avalonia.Metadata.XmlnsDefinition("https://github.com/avaloniaui", "Avalonia.Controls")]
            [assembly: Avalonia.Metadata.XmlnsDefinition("https://github.com/avaloniaui", "Avalonia.Controls.Shapes")]
            namespace Avalonia.Metadata
            {
                [System.AttributeUsage(System.AttributeTargets.Assembly, AllowMultiple = true)]
                public sealed class XmlnsDefinitionAttribute(string xmlNamespace, string clrNamespace) : System.Attribute { }
            }
            namespace Avalonia.Controls { public class Button { public string? Content { get; set; } public event System.EventHandler? Click; } }
            namespace Avalonia.Controls.Shapes { public class Ellipse { } }
            """);
        using var stream = new MemoryStream();
        var result = stub.Emit(stream);
        if (!result.Success)
        {
            throw new InvalidOperationException(string.Join('\n', result.Diagnostics));
        }

        return MetadataReference.CreateFromImage(stream.ToArray());
    }

    [Test]
    public async Task ResolvesFrameworkUrisThroughXmlnsDefinitionAttributes()
    {
        var compilation = Compile("App", "namespace App.Views { public class MainView { } }", FrameworkStub());
        var resolver = new XamlTypeResolver(compilation);

        var button = resolver.Resolve(XamlFrameworks.Avalonia, "Button", XamlDialect.Avalonia)!;
        await Assert.That(button.Symbol?.ToDisplayString()).IsEqualTo("Avalonia.Controls.Button");
        await Assert.That(button.Symbol!.ContainingAssembly.Name).IsEqualTo("Avalonia.Controls");
        await Assert.That(resolver.Resolve(XamlFrameworks.Avalonia, "Ellipse", XamlDialect.Avalonia)?.Symbol?.ToDisplayString()).IsEqualTo("Avalonia.Controls.Shapes.Ellipse");
        // The framework is referenced and has no such type: nothing is invented.
        await Assert.That(resolver.Resolve(XamlFrameworks.Avalonia, "NoSuchControl", XamlDialect.Avalonia)).IsNull();
        await Assert.That(resolver.FindMember(button.Symbol!, "Click")).IsTypeOf<IEventSymbol>();
    }

    [Test]
    public async Task ResolvesClrNamespaceAndUsingUris()
    {
        var compilation = Compile("App", "namespace App.Views { public class MainView { } }", FrameworkStub());
        var resolver = new XamlTypeResolver(compilation);

        await Assert.That(resolver.Resolve("clr-namespace:App.Views", "MainView", XamlDialect.Wpf)?.Symbol?.ToDisplayString()).IsEqualTo("App.Views.MainView");
        await Assert.That(resolver.Resolve("using:App.Views", "MainView", XamlDialect.WinUI)?.Symbol?.ToDisplayString()).IsEqualTo("App.Views.MainView");
        await Assert.That(resolver.Resolve("clr-namespace:Avalonia.Controls;assembly=Avalonia.Controls", "Button", XamlDialect.Wpf)?.Symbol?.ContainingAssembly.Name).IsEqualTo("Avalonia.Controls");
        await Assert.That(resolver.Resolve("clr-namespace:App.Views", "Missing", XamlDialect.Wpf)).IsNull();
        await Assert.That(resolver.Resolve("http://example.com/unknown", "MainView", XamlDialect.Wpf)).IsNull();

        // An assembly that is not referenced: a best-effort symbol in that package.
        var external = resolver.Resolve("clr-namespace:Vendor.Charts;assembly=Vendor.Charts", "LineChart", XamlDialect.Wpf)!;
        await Assert.That(external.Symbol).IsNull();
        await Assert.That(external.FallbackSymbol).IsEqualTo("scip-dotnet nuget Vendor.Charts . Charts/LineChart#");
    }

    [Test]
    [Arguments(XamlFrameworks.Presentation, "Wpf", "Button", "scip-dotnet nuget PresentationFramework . Controls/Button#")]
    [Arguments(XamlFrameworks.Presentation, "Wpf", "Window", "scip-dotnet nuget PresentationFramework . Windows/Window#")]
    [Arguments(XamlFrameworks.Presentation, "Wpf", "SolidColorBrush", "scip-dotnet nuget PresentationCore . Media/SolidColorBrush#")]
    [Arguments(XamlFrameworks.Presentation, "WinUI", "Button", "scip-dotnet nuget Microsoft.WinUI . Controls/Button#")]
    [Arguments(XamlFrameworks.Presentation, "Uwp", "Style", "scip-dotnet nuget Windows . Xaml/Style#")]
    [Arguments(XamlFrameworks.Maui, "Maui", "ContentPage", "scip-dotnet nuget Microsoft.Maui.Controls . Controls/ContentPage#")]
    [Arguments(XamlFrameworks.Avalonia, "Avalonia", "Style", "scip-dotnet nuget Avalonia.Base . Styling/Style#")]
    public async Task UnreferencedFrameworkTypesAreBestEffortExternalSymbols(string uri, string dialect, string name, string expected)
    {
        var resolver = new XamlTypeResolver(Compile("App", "class C { }"));
        var type = resolver.Resolve(uri, name, Enum.Parse<XamlDialect>(dialect))!;
        await Assert.That(type.Symbol).IsNull();
        await Assert.That(type.FallbackSymbol).IsEqualTo(expected);
        await Assert.That(SymbolParser.TryParse(type.FallbackSymbol!, out _, out _)).IsTrue();
    }

    [Test]
    public async Task ScopesTrackXmlnsDeclarationsPerElement()
    {
        const string text = """
            <Window xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:v="using:App.Views">
              <v:MainView xmlns:v="clr-namespace:Elsewhere" xmlns:y="http://schemas.microsoft.com/winfx/2006/xaml"/>
            </Window>
            """;
        var compilation = Compile("App", "namespace App.Views { public class MainView { } }", FrameworkStub());
        var file = XamlFile.Parse("/p/MainWindow.axaml", text);
        file.Dialect = XamlDialect.Avalonia;
        var analysis = XamlAnalysis.Run(file, new XamlTypeResolver(compilation));
        var root = file.Document.Root!;
        var child = root.Children.Single();
        await Assert.That(analysis.Infos[root].Scope.XPrefix).IsEqualTo("x");
        await Assert.That(analysis.Infos[root].Scope.Namespaces["v"]).IsEqualTo("using:App.Views");
        // The child rebinds v: (to a namespace without MainView) and adds y: for the XAML language namespace.
        await Assert.That(analysis.Infos[child].Scope.Namespaces["v"]).IsEqualTo("clr-namespace:Elsewhere");
        await Assert.That(analysis.Infos[child].Type).IsNull();
        await Assert.That(analysis.Infos[child].Scope.XPrefix).IsEqualTo("y");
        await Assert.That(analysis.Infos[root].Scope.Namespaces).IsNotEqualTo(ImmutableDictionary<string, string>.Empty);
    }
}
