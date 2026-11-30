using ScipSharp.Indexing;
using Index = ScipSharp.Index;

namespace ScipSharp.Indexer.DotNet.Tests;

/// <summary>
/// Projects read without MSBuild (<c>--without-msbuild</c>, or no .NET SDK installed): what is compiled, against what, and
/// with which symbols, for the project shapes the snapshot fixtures do not cover.
/// </summary>
[NotInParallel]
public class ProjectFileWorkspaceTests
{
    private static readonly string[] LegacyDocuments = ["Legacy/Program.cs", "Shared/Helper.cs"];

    private static readonly string[] SolutionDocuments = ["App/Program.cs", "Basic/Module1.vb", "Lib/Greeter.cs", "Shared/SharedCode.cs"];

    [Test]
    [Arguments("'Debug|AnyCPU' == 'Debug|AnyCPU'", true)]
    [Arguments(" 'Release' == 'Debug' ", false)]
    [Arguments("'net8.0' != 'net48' and !('a' == 'b')", true)]
    [Arguments("'a' == 'b' or 'c' == 'c'", true)]
    [Arguments("Exists('present.txt')", true)]
    [Arguments("Exists('absent.txt')", false)]
    [Arguments("$([MSBuild]::IsOSPlatform('Windows'))", false)]
    [Arguments("'unterminated == 'x'", false)]
    public async Task Conditions(string condition, bool expected)
    {
        await Assert.That(ConditionEvaluator.Evaluate(condition, path => path == "present.txt")).IsEqualTo(expected);
    }

    [Test]
    [Arguments("net8.0", "NET8_0_OR_GREATER", true)]
    [Arguments("net8.0", "NET9_0_OR_GREATER", false)]
    [Arguments("net48", "NET472_OR_GREATER", true)]
    [Arguments("net472", "NET48_OR_GREATER", false)]
    [Arguments("netstandard2.0", "NETSTANDARD1_6_OR_GREATER", true)]
    [Arguments("netstandard2.0", "NETSTANDARD2_1_OR_GREATER", false)]
    public async Task FrameworkSymbols(string framework, string symbol, bool defined)
    {
        await Assert.That(ReferenceSets.FrameworkSymbols(framework).Contains(symbol)).IsEqualTo(defined);
    }

    /// <summary>
    /// A project file from before SDK-style projects: the target framework from TargetFrameworkVersion, DefineConstants
    /// from the Debug configuration's conditional group, and only the files its Compile items name, one of them linked
    /// from outside the project folder.
    /// </summary>
    [Test]
    public async Task LegacyProjectFile()
    {
        var root = Folder();

        try
        {
            Write(root, "Legacy/Legacy.csproj", """
                <?xml version="1.0" encoding="utf-8"?>
                <Project ToolsVersion="15.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
                  <PropertyGroup>
                    <TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion>
                    <AssemblyName>Legacy</AssemblyName>
                  </PropertyGroup>
                  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
                    <DefineConstants>DEBUG;TRACE;LEGACY</DefineConstants>
                  </PropertyGroup>
                  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
                    <DefineConstants>TRACE;RELEASE_ONLY</DefineConstants>
                  </PropertyGroup>
                  <ItemGroup>
                    <Compile Include="Program.cs" />
                    <Compile Include="..\Shared\Helper.cs">
                      <Link>Helper.cs</Link>
                    </Compile>
                  </ItemGroup>
                </Project>
                """);
            Write(root, "Legacy/Program.cs", """
                using System.Linq;
                namespace Legacy
                {
                #if LEGACY
                    public class OnlyInDebug { }
                #endif
                #if RELEASE_ONLY
                    public class OnlyInRelease { }
                #endif
                    public static class Program
                    {
                        public static int Run() => new[] { 1, 2 }.Sum() + Helper.Value();
                    }
                }
                """);
            Write(root, "Legacy/NotCompiled.cs", "namespace Legacy { public class NotCompiled { } }");
            Write(root, "Shared/Helper.cs", "namespace Legacy { public static class Helper { public static int Value() => 1; } }");

            var index = await IndexAsync(root, Path.Combine(root, "Legacy", "Legacy.csproj"));
            var paths = index.Documents.Select(d => d.RelativePath).Order().ToList();

            await Assert.That(paths).IsEquivalentTo(LegacyDocuments);
            await Assert.That(Defines(index, "Legacy/Program.cs", "OnlyInDebug#")).IsTrue();
            await Assert.That(Defines(index, "Legacy/Program.cs", "OnlyInRelease#")).IsFalse();
            await Assert.That(References(index, "Legacy/Program.cs", "Legacy/Helper#Value().")).IsTrue();

            // Enumerable.Sum comes from .NET Framework's System.Core, as MSBuild would resolve it for net472.
            await Assert.That(References(index, "Legacy/Program.cs", "System.Core 4.0.0.0 Linq/Enumerable#Sum(")).IsTrue();
        }
        finally
        {
            FixtureIndexer.Cleanup(root);
        }
    }

    /// <summary>
    /// A solution of SDK-style projects: a project reference resolves to the other project's source, implicit usings
    /// apply, a shared project's items are compiled, and a project nested in another's folder keeps its own files.
    /// </summary>
    [Test]
    public async Task SdkSolution()
    {
        var root = Folder();

        try
        {
            Write(root, "All.sln", """
                Microsoft Visual Studio Solution File, Format Version 12.00
                Project("{9A19103F-16F7-4668-BE54-9A1E7A4F7556}") = "App", "App\App.csproj", "{11111111-1111-1111-1111-111111111111}"
                EndProject
                Project("{9A19103F-16F7-4668-BE54-9A1E7A4F7556}") = "Lib", "Lib\Lib.csproj", "{22222222-2222-2222-2222-222222222222}"
                EndProject
                Project("{778DAE3C-4631-46EA-AA77-85C1314464D9}") = "Basic", "Basic\Basic.vbproj", "{33333333-3333-3333-3333-333333333333}"
                EndProject
                """);
            Write(root, "App/App.csproj", """
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net8.0</TargetFramework>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <Nullable>enable</Nullable>
                  </PropertyGroup>
                  <ItemGroup>
                    <ProjectReference Include="..\Lib\Lib.csproj" />
                    <Using Include="Lib.Text" Alias="T" />
                  </ItemGroup>
                  <Import Project="..\Shared\Shared.projitems" Label="Shared" />
                </Project>
                """);
            Write(root, "App/Program.cs", """
                namespace App;
                public static class Program
                {
                    public static List<string> Run() => [new Lib.Greeter().Hello(), T.Shout("x"), SharedCode.Name];
                    public static void Print() => Console.WriteLine("app");
                #if NET8_0_OR_GREATER
                    public static int Modern() => 8;
                #endif
                }
                """);
            Write(root, "App/Tools/Tools.csproj", """<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>""");
            Write(root, "App/Tools/Tool.cs", "namespace Tools; public class Tool { }");
            Write(root, "App/obj/Debug/Generated.cs", "namespace App; public class Generated { }");
            Write(root, "Lib/Lib.csproj", """<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>netstandard2.0</TargetFramework></PropertyGroup></Project>""");
            Write(root, "Lib/Greeter.cs", "namespace Lib { public class Greeter { public string Hello() => \"hi\"; } public static class Text { public static string Shout(string s) => s.ToUpperInvariant(); } }");
            Write(root, "Shared/Shared.projitems", """
                <?xml version="1.0" encoding="utf-8"?>
                <Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
                  <ItemGroup>
                    <Compile Include="$(MSBuildThisFileDirectory)SharedCode.cs" />
                  </ItemGroup>
                </Project>
                """);
            Write(root, "Shared/SharedCode.cs", "namespace App; public static class SharedCode { public const string Name = \"shared\"; }");
            Write(root, "Basic/Basic.vbproj", """
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net8.0</TargetFramework>
                    <RootNamespace>Basic</RootNamespace>
                  </PropertyGroup>
                </Project>
                """);
            Write(root, "Basic/Module1.vb", """
                Public Module Module1
                    Public Function Numbers() As List(Of Integer)
                        Console.WriteLine("basic")
                        Return New List(Of Integer) From {1, 2}
                    End Function
                End Module
                """);

            var index = await IndexAsync(root);
            var paths = index.Documents.Select(d => d.RelativePath).Order().ToList();

            // Tools/ belongs to Tools.csproj, which the solution does not list; obj/ is build output.
            await Assert.That(paths).IsEquivalentTo(SolutionDocuments);

            // Resolved against the referenced project's source, an alias from a Using item, and the shared project's file.
            await Assert.That(References(index, "App/Program.cs", ". . Lib/Greeter#Hello().")).IsTrue();
            await Assert.That(References(index, "App/Program.cs", ". . Lib/Text#Shout().")).IsTrue();
            await Assert.That(References(index, "App/Program.cs", ". . App/SharedCode#Name.")).IsTrue();

            // Console needs no using: the SDK's implicit usings; net8.0 compiles against .NET 8's reference assemblies.
            await Assert.That(References(index, "App/Program.cs", "System.Console 8.0.0.0 System/Console#WriteLine(")).IsTrue();
            await Assert.That(Defines(index, "App/Program.cs", "Program#Modern().")).IsTrue();

            // A Visual Basic SDK project imports System everywhere and gets its root namespace.
            await Assert.That(References(index, "Basic/Module1.vb", "System.Console 8.0.0.0 System/Console#WriteLine(")).IsTrue();
            await Assert.That(Defines(index, "Basic/Module1.vb", "Basic/Module1#")).IsTrue();
        }
        finally
        {
            FixtureIndexer.Cleanup(root);
        }
    }

    private static string Folder()
    {
        var path = Path.Combine(Path.GetTempPath(), "scip-dotnet-tests", Path.GetRandomFileName());
        Directory.CreateDirectory(path);
        return path;
    }

    private static void Write(string root, string relativePath, string text)
    {
        var path = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private static async Task<Index> IndexAsync(string root, params string[] projects)
    {
        var exit = await new DotNetIndexer().IndexAsync(new IndexerOptions(root, "index.scip", [.. projects, "--without-msbuild"]), CancellationToken.None);

        if (exit != 0) throw new InvalidOperationException($"indexer exited with {exit}");

        return Index.Parser.ParseFrom(File.ReadAllBytes(Path.Combine(root, "index.scip")));
    }

    private static Document Doc(Index index, string path) => index.Documents.Single(d => d.RelativePath == path);

    private static bool Defines(Index index, string path, string symbolEnd) =>
        Doc(index, path).Occurrences.Any(o => (o.SymbolRoles & (int)SymbolRole.Definition) != 0 && o.Symbol.EndsWith(symbolEnd, StringComparison.Ordinal));

    private static bool References(Index index, string path, string symbolPart) =>
        Doc(index, path).Occurrences.Any(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0 && o.Symbol.Contains(symbolPart, StringComparison.Ordinal));
}
