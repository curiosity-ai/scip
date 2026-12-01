using System.Diagnostics;
using ScipSharp.Cli;
using ScipSharp.Cli.Linting;
using Index = ScipSharp.Index;

namespace ScipSharp.Indexer.DotNet.Tests;

/// <summary>XAML files indexed with the C# of their projects: shared symbols, lint, robustness, project items.</summary>
[NotInParallel]
public class XamlIndexingTests
{
    private static bool IsDefinition(Occurrence occurrence) => (occurrence.SymbolRoles & (int)SymbolRole.Definition) != 0;

    private static Document Doc(Index index, string path) => index.Documents.Single(d => d.RelativePath.Replace('\\', '/') == path);

    /// <summary>The x:Name field is defined in the XAML document and referenced, with the same symbol, from the code-behind.</summary>
    [Test]
    [Arguments("xaml-wpf", "MainWindow.xaml", "MainWindow.xaml.cs", "scip-dotnet nuget . . WpfApp/MainWindow#okButton.", "")]
    [Arguments("xaml-wpf", "MainWindow.xaml", "MainWindow.xaml.cs", "scip-dotnet nuget . . WpfApp/MainWindow#okButton.", "--without-msbuild")]
    [Arguments("xaml-wpf", "Controls/SearchBox.xaml", "Controls/SearchBox.xaml.cs", "scip-dotnet nuget . . Controls/SearchBox#queryBox.", "--without-msbuild")]
    [Arguments("xaml-maui", "MainPage.xaml", "MainPage.xaml.cs", "scip-dotnet nuget . . MauiApp/MainPage#CounterBtn.", "")]
    [Arguments("xaml-avalonia", "Views/MainWindow.axaml", "Views/MainWindow.axaml.cs", "scip-dotnet nuget . . Views/MainWindow#SaveButton.", "--without-msbuild")]
    [Arguments("xaml-winui", "MainPage.xaml", "MainPage.xaml.cs", "scip-dotnet nuget . . WinUIApp/MainPage#addButton.", "")]
    public async Task NamedElementFieldIsSharedWithCodeBehind(string fixture, string xaml, string codeBehind, string symbol, string mode)
    {
        var directory = FixtureIndexer.CopyFixture(fixture);
        try
        {
            var index = await FixtureIndexer.IndexAsync(directory, mode.Length == 0 ? [] : [mode]);
            var xamlDocument = Doc(index, xaml);
            await Assert.That(xamlDocument.Language).IsEqualTo("XAML");
            await Assert.That(xamlDocument.PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
            await Assert.That(xamlDocument.Occurrences.Any(o => o.Symbol == symbol && IsDefinition(o))).IsTrue();
            await Assert.That(xamlDocument.Symbols.Any(s => s.Symbol == symbol)).IsTrue();
            await Assert.That(Doc(index, codeBehind).Occurrences.Any(o => o.Symbol == symbol && !IsDefinition(o))).IsTrue();

            // The handler and InitializeComponent cross over too; the synthesised document is never emitted.
            var initialize = symbol[..(symbol.LastIndexOf('#') + 1)] + "InitializeComponent().";
            await Assert.That(index.Documents.SelectMany(d => d.Occurrences).Any(o => o.Symbol == initialize && IsDefinition(o))).IsTrue();
            await Assert.That(index.Documents.Any(d => d.RelativePath.Length == 0 || d.RelativePath.Contains(Xaml.XamlProject.GeneratedDocumentName, StringComparison.Ordinal))).IsFalse();
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }

    /// <summary>Every XAML fixture indexes and lints clean through the <c>scip</c> CLI, with and without MSBuild.</summary>
    [Test]
    [Arguments("xaml-wpf", false)]
    [Arguments("xaml-wpf", true)]
    [Arguments("xaml-maui", true)]
    [Arguments("xaml-avalonia", false)]
    [Arguments("xaml-winui", true)]
    public async Task FixtureIndexIsLintCleanViaTheCli(string fixture, bool withoutMSBuild)
    {
        var directory = FixtureIndexer.CopyFixture(fixture);
        try
        {
            var output = Path.Combine(directory, "cli.scip");
            List<string> arguments = ["index", "dotnet", "--project-root", directory, "--output", output];
            if (withoutMSBuild)
            {
                arguments.Add("--without-msbuild");
            }

            using var stdout = new StringWriter();
            using var stderr = new StringWriter();
            await Assert.That(await CliApp.RunAsync(arguments, stdout, stderr)).IsEqualTo(0);

            using var lintOut = new StringWriter();
            using var lintErr = new StringWriter();
            var exit = await CliApp.RunAsync(["lint", output], lintOut, lintErr);
            await Assert.That(lintErr.ToString()).IsEmpty();
            await Assert.That(exit).IsEqualTo(0);

            var index = Index.Parser.ParseFrom(File.ReadAllBytes(output));
            await Assert.That(index.Documents.Count(d => d.Language == "XAML")).IsGreaterThan(0);
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }

    private static string CreateProject(string csproj, params (string Path, string Text)[] files)
    {
        var directory = Path.Combine(Path.GetTempPath(), "scip-dotnet-tests", Path.GetRandomFileName());
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, csproj.Contains("VisualBasic", StringComparison.Ordinal) || csproj.Contains("<!-- vb -->", StringComparison.Ordinal) ? "App.vbproj" : "App.csproj"), csproj);
        foreach (var (path, text) in files)
        {
            var full = Path.Combine(directory, path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, text);
        }

        return directory;
    }

    private static string SdkProject(string extra = "") => $"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>{FixtureIndexer.Framework}</TargetFramework>
          </PropertyGroup>
          {extra}
        </Project>
        """;

    private const string Page = """
        <Page x:Class="App.MainPage" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <Button x:Name="go" Click="OnGo"/>
        </Page>
        """;

    private const string CodeBehind = """
        namespace App;
        public partial class MainPage
        {
            public MainPage() { InitializeComponent(); go.ToString(); }
            void OnGo(object sender, System.EventArgs e) { }
        }
        """;

    private static List<string> Lint(Index index) => IndexLinter.Lint(index).Select(d => d.Message).ToList();

    [Test]
    public async Task MalformedAndPathologicalXamlIsIndexedWithoutFailing()
    {
        const int depth = 50_000;
        var deep = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
                   + string.Concat(Enumerable.Repeat("<StackPanel Margin=\"1\" Grid.Row=\"{Binding A.B.C}\">", depth))
                   + "<Button x:Name=\"deepButton\"/>"
                   + string.Concat(Enumerable.Repeat("</StackPanel>", depth)) + "</Grid>";
        var nestedExtensions = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" Tag=\""
                               + string.Concat(Enumerable.Repeat("{Binding Converter=", 20_000)) + "x" + new string('}', 20_000) + "\"/>";
        var directory = CreateProject(
            SdkProject(),
            ("MainPage.xaml", Page),
            ("MainPage.xaml.cs", CodeBehind),
            ("Broken.xaml", "<Page x:Class=\"App.Broken\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"><Button x:Name=\"a\" Click=<<< </Wrong> <!-- "),
            ("Empty.xaml", ""),
            ("Binary.xaml", "\0\u0001\u0002<￿>é中"),
            ("NoClass.xaml", "<Page x:Class=\"App.Missing\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"><Button x:Name=\"b\" x:Name=\"b\"/></Page>"),
            ("Deep.xaml", deep),
            ("Extensions.xaml", nestedExtensions));
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var index = await FixtureIndexer.IndexAsync(directory, "--without-msbuild");
            stopwatch.Stop();
            await Assert.That(stopwatch.Elapsed).IsLessThan(TimeSpan.FromMinutes(1));
            await Assert.That(Lint(index)).IsEmpty();

            var paths = index.Documents.Select(d => d.RelativePath).ToList();
            await Assert.That(paths).Contains("Deep.xaml");
            await Assert.That(paths).Contains("Broken.xaml");
            await Assert.That(Doc(index, "MainPage.xaml.cs").Occurrences.Any(o => o.Symbol == "scip-dotnet nuget . . App/MainPage#go.")).IsTrue();
            // A class with no code-behind is defined by its XAML alone; names in it are document-local.
            var noClass = Doc(index, "NoClass.xaml");
            await Assert.That(noClass.Occurrences.Any(o => o.Symbol == "scip-dotnet nuget . . App/Missing#" && IsDefinition(o))).IsTrue();
            await Assert.That(noClass.Occurrences.Any(o => o.Symbol.StartsWith("local ", StringComparison.Ordinal))).IsTrue();
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }

    [Test]
    public async Task ProjectItemsDecideWhichXamlFilesAreIndexed()
    {
        var directory = CreateProject(
            SdkProject("""
                <ItemGroup>
                  <Page Remove="Excluded.xaml" />
                  <None Remove="Excluded.xaml" />
                  <Page Include="../Linked/Shared.xaml" />
                </ItemGroup>
                """),
            ("MainPage.xaml", Page),
            ("MainPage.xaml.cs", CodeBehind),
            ("Excluded.xaml", "<Page/>"),
            ("Views/View.axaml", "<UserControl xmlns=\"https://github.com/avaloniaui\"/>"),
            ("obj/Generated.xaml", "<Page/>"),
            ("bin/Copied.xaml", "<Page/>"));
        var linked = Path.Combine(Path.GetDirectoryName(directory)!, "Linked");
        Directory.CreateDirectory(linked);
        File.WriteAllText(Path.Combine(linked, "Shared.xaml"), "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"/>");
        try
        {
            var model = ProjectFileWorkspace.ProjectModel.Read(Path.Combine(directory, "App.csproj"));
            var files = model.XamlFiles().Select(f => Path.GetRelativePath(directory, f).Replace('\\', '/')).ToList();
            await Assert.That(files).IsEquivalentTo(["../Linked/Shared.xaml", "MainPage.xaml", "Views/View.axaml"]);

            var disabled = CreateProject(SdkProject("<PropertyGroup><EnableDefaultItems>false</EnableDefaultItems></PropertyGroup><ItemGroup><Page Include=\"A.xaml\" /></ItemGroup>"),
                ("A.xaml", "<Page/>"), ("B.xaml", "<Page/>"));
            try
            {
                var only = ProjectFileWorkspace.ProjectModel.Read(Path.Combine(disabled, "App.csproj")).XamlFiles();
                await Assert.That(only.Select(f => Path.GetFileName(f)).ToList()).IsEquivalentTo(["A.xaml"]);
            }
            finally
            {
                FixtureIndexer.Cleanup(disabled);
            }
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
            FixtureIndexer.Cleanup(linked);
        }
    }

    [Test]
    public async Task ExcludedXamlIsNotIndexed()
    {
        var directory = CreateProject(SdkProject(), ("MainPage.xaml", Page), ("MainPage.xaml.cs", CodeBehind), ("Other/Skip.xaml", "<Page/>"));
        try
        {
            var index = await FixtureIndexer.IndexAsync(directory, "--without-msbuild", "--exclude", "Other/**");
            await Assert.That(index.Documents.Select(d => d.RelativePath).ToList()).DoesNotContain("Other/Skip.xaml");
            await Assert.That(index.Documents.Select(d => d.RelativePath).ToList()).Contains("MainPage.xaml");
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }

    [Test]
    public async Task VisualBasicCodeBehindBindsToGeneratedMembers()
    {
        var directory = CreateProject(
            $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>{FixtureIndexer.Framework}</TargetFramework>
                <RootNamespace>App</RootNamespace>
              </PropertyGroup>
            </Project>
            """.Replace("<Project ", "<!-- vb --><Project ", StringComparison.Ordinal),
            ("MainPage.xaml", Page),
            ("MainPage.xaml.vb", """
                Partial Class MainPage
                    Public Sub New()
                        InitializeComponent()
                        Dim text = go.ToString()
                    End Sub
                    Private Sub OnGo(sender As Object, e As System.EventArgs)
                    End Sub
                End Class
                """));
        try
        {
            var index = await FixtureIndexer.IndexAsync(directory, "--without-msbuild");
            const string field = "scip-dotnet nuget . . App/MainPage#go.";
            await Assert.That(Doc(index, "MainPage.xaml").Occurrences.Any(o => o.Symbol == field && IsDefinition(o))).IsTrue();
            await Assert.That(Doc(index, "MainPage.xaml.vb").Occurrences.Any(o => o.Symbol == field)).IsTrue();
            await Assert.That(Doc(index, "MainPage.xaml").Occurrences.Any(o => o.Symbol == "scip-dotnet nuget . . App/MainPage#OnGo().")).IsTrue();
            await Assert.That(Lint(index)).IsEmpty();
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }

    [Test]
    public async Task NonPartialCodeBehindGetsNoSynthesisedMembers()
    {
        var directory = CreateProject(
            SdkProject(),
            ("MainPage.xaml", Page),
            ("MainPage.xaml.cs", "namespace App; public class MainPage { void OnGo(object s, System.EventArgs e) { } }"));
        try
        {
            var index = await FixtureIndexer.IndexAsync(directory, "--without-msbuild");
            var xaml = Doc(index, "MainPage.xaml");
            // Not partial: the XAML compiler could not extend it either, so the name stays local; the handler still resolves.
            await Assert.That(xaml.Occurrences.Any(o => o.Symbol == "scip-dotnet nuget . . App/MainPage#go.")).IsFalse();
            await Assert.That(xaml.Occurrences.Any(o => o.Symbol == "scip-dotnet nuget . . App/MainPage#OnGo().")).IsTrue();
            await Assert.That(Lint(index)).IsEmpty();
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    }
}
