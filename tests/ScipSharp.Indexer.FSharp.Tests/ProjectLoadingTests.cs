using ScipSharp.Indexer.FSharp.Projects;

namespace ScipSharp.Indexer.FSharp.Tests;

/// <summary>Reading .fsproj files, solutions, scripts and the NuGet cache without MSBuild.</summary>
public class ProjectLoadingTests
{
    private static string TempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "scip-fsharp-load-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    [Test]
    public async Task CompileOrderPropertiesAndConditions()
    {
        var directory = TempDirectory();
        try
        {
            foreach (var file in new[] { "First.fs", "B.fsi", "B.fs", "A.fs", "Debug.fs", "Release.fs", "Last.fs", "Removed.fs" })
            {
                File.WriteAllText(Path.Combine(directory, file), "");
            }

            File.WriteAllText(Path.Combine(directory, "Directory.Build.props"), """
                <Project><PropertyGroup><Shared>from-props</Shared><LangVersion>preview</LangVersion></PropertyGroup></Project>
                """);
            File.WriteAllText(Path.Combine(directory, "P.fsproj"), """
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFrameworks>netstandard2.0;net8.0;net11.0</TargetFrameworks>
                    <AssemblyName>$(Shared).Asm</AssemblyName>
                    <DefineConstants>$(DefineConstants);EXTRA</DefineConstants>
                  </PropertyGroup>
                  <ItemGroup>
                    <Compile Include="B.fsi" />
                    <Compile Include="B.fs" />
                    <Compile Include="A.fs" />
                    <Compile Include="Debug.fs" Condition="'$(Configuration)' == 'Debug'" />
                    <Compile Include="Release.fs" Condition="'$(Configuration)' == 'Release'" />
                    <Compile Include="Removed.fs" />
                    <Compile Remove="Removed.fs" />
                    <CompileBefore Include="First.fs" />
                    <CompileAfter Include="Last.fs" />
                    <PackageReference Include="Some.Package" Version="1.2.3" />
                    <ProjectReference Include="..\Other\Other.fsproj" />
                  </ItemGroup>
                </Project>
                """);

            var project = FsProjectFile.Read(Path.Combine(directory, "P.fsproj"));
            await Assert.That(project.SourceFiles().Select(p => Path.GetFileName(p)!)).IsEquivalentTo(new[] { "First.fs", "B.fsi", "B.fs", "A.fs", "Debug.fs", "Last.fs" }, TUnit.Assertions.Enums.CollectionOrdering.Matching);
            await Assert.That(project.AssemblyName).IsEqualTo("from-props.Asm");
            await Assert.That(project.TargetFramework).IsEqualTo("net11.0");
            await Assert.That(project.Property("LangVersion")).IsEqualTo("preview");
            await Assert.That(project.Defines()).Contains("EXTRA");
            await Assert.That(project.Defines()).Contains("NET11_0_OR_GREATER");
            await Assert.That(project.Packages.Single()).IsEqualTo(new PackageRef("Some.Package", "1.2.3"));
            await Assert.That(project.ProjectReferences.Single()).EndsWith(Path.Combine("Other", "Other.fsproj"));
            await Assert.That(project.AssemblyVersion).IsEqualTo("1.0.0.0");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task CentralPackageVersions()
    {
        var directory = TempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "Directory.Packages.props"), """
                <Project>
                  <PropertyGroup><ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally></PropertyGroup>
                  <ItemGroup><PackageVersion Include="Central.Package" Version="4.5.6" /></ItemGroup>
                </Project>
                """);
            File.WriteAllText(Path.Combine(directory, "Directory.Build.props"), """
                <Project><PropertyGroup><ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally></PropertyGroup></Project>
                """);
            File.WriteAllText(Path.Combine(directory, "P.fsproj"), """
                <Project Sdk="Microsoft.NET.Sdk">
                  <ItemGroup><PackageReference Include="Central.Package" /></ItemGroup>
                </Project>
                """);
            var project = FsProjectFile.Read(Path.Combine(directory, "P.fsproj"));
            await Assert.That(project.Packages.Single()).IsEqualTo(new PackageRef("Central.Package", "4.5.6"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task SolutionsListTheirFSharpProjects()
    {
        var root = TestSupport.Input("solution");
        var projects = Workspace.SolutionProjects(Path.Combine(root, "Fixture.slnx")).Select(p => Path.GetFileName(p)!).ToList();
        await Assert.That(projects).IsEquivalentTo(new[] { "Lib.fsproj", "App.fsproj" });

        var directory = TempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "S.sln"), """
                Project("{F2A71F9B-5D33-465A-A702-920D77279786}") = "Lib", "src\Lib\Lib.fsproj", "{11111111-1111-1111-1111-111111111111}"
                EndProject
                Project("{9A19103F-16F7-4668-BE54-9A1E7A4F7556}") = "Cs", "src\Cs\Cs.csproj", "{22222222-2222-2222-2222-222222222222}"
                EndProject
                """);
            var fromSln = Workspace.SolutionProjects(Path.Combine(directory, "S.sln")).ToList();
            await Assert.That(fromSln.Count).IsEqualTo(1);
            await Assert.That(fromSln[0]).EndsWith(Path.Combine("src", "Lib", "Lib.fsproj"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task ScriptDirectivesAreResolvedAndBlankedOut()
    {
        var directory = TempDirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory, "lib.fsx"), "let x = 1\n");
            File.WriteAllBytes(Path.Combine(directory, "local.dll"), []);
            var text = "#r \"nuget: Pkg, 1.0\"\n#load \"lib.fsx\" \"missing.fsx\"\n#r \"local.dll\"\n#r \"System.Xml\"\nlet y = 2\n";
            var script = ScriptFile.Read(Path.Combine(directory, "main.fsx"), text);

            await Assert.That(script.Packages.Single()).IsEqualTo(new PackageRef("Pkg", "1.0"));
            await Assert.That(script.Loads.Select(p => Path.GetFileName(p)!)).IsEquivalentTo(new[] { "lib.fsx" });
            await Assert.That(script.Assemblies.Select(p => Path.GetFileName(p)!)).IsEquivalentTo(new[] { "local.dll" });
            await Assert.That(script.Unresolved.Single()).Contains("missing.fsx");

            // Every position is unchanged: the directives are replaced by spaces.
            await Assert.That(script.Text.Length).IsEqualTo(text.Length);
            await Assert.That(script.Text.Split('\n')[4]).IsEqualTo("let y = 2");
            await Assert.That(script.Text.Split('\n')[0].Trim()).IsEmpty();
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task PackagesComeFromTheBestFolderOfTheCache()
    {
        var root = TempDirectory();
        try
        {
            void Package(string id, string version, string folder, string dll, string? nuspecDependencies = null)
            {
                var dir = Path.Combine(root, id.ToLowerInvariant(), version, "lib", folder);
                Directory.CreateDirectory(dir);
                File.WriteAllBytes(Path.Combine(dir, dll), []);
                File.WriteAllText(Path.Combine(root, id.ToLowerInvariant(), version, id.ToLowerInvariant() + ".nuspec"),
                    $"<package><metadata><id>{id}</id><dependencies>{nuspecDependencies}</dependencies></metadata></package>");
            }

            Package("Alpha", "1.0.0", "netstandard2.0", "Alpha.dll", "<group targetFramework=\".NETStandard2.0\"><dependency id=\"Beta\" version=\"2.0.0\" /></group>");
            Package("Alpha", "1.0.0", "net8.0", "Alpha.dll", "<group targetFramework=\"net8.0\"><dependency id=\"Beta\" version=\"2.0.0\" /></group>");
            Package("Beta", "2.1.0", "netstandard2.0", "Beta.dll");

            var alpha = ReferenceResolver.PackageDirectory(root, new PackageRef("Alpha", "1.0.0"))!;
            await Assert.That(ReferenceResolver.CompileAssemblies(alpha, "net11.0").Single()).Contains(Path.Combine("lib", "net8.0"));
            await Assert.That(ReferenceResolver.CompileAssemblies(alpha, "netstandard2.1").Single()).Contains(Path.Combine("lib", "netstandard2.0"));

            // Beta 2.0.0 is not there: the lowest version above it is used.
            await Assert.That(ReferenceResolver.PackageDirectory(root, new PackageRef("Beta", "[2.0.0, )"))).EndsWith("2.1.0");
            await Assert.That(ReferenceResolver.PackageDirectory(root, new PackageRef("Gamma", "1.0"))).IsNull();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task RestoredProjectsUseTheirAssetsFile()
    {
        var root = TempDirectory();
        try
        {
            var dll = Path.Combine(root, "packages", "delta", "3.0.0", "lib", "net8.0", "Delta.dll");
            Directory.CreateDirectory(Path.GetDirectoryName(dll)!);
            File.WriteAllBytes(dll, []);
            var assets = Path.Combine(root, "project.assets.json");
            File.WriteAllText(assets, $$"""
                {
                  "version": 3,
                  "targets": {
                    "net8.0": {
                      "Delta/3.0.0": { "type": "package", "compile": { "lib/net8.0/Delta.dll": {}, "lib/net8.0/_._": {} } },
                      "Other/1.0.0": { "type": "project" }
                    }
                  },
                  "packageFolders": { {{System.Text.Json.JsonSerializer.Serialize(Path.Combine(root, "packages") + Path.DirectorySeparatorChar)}}: {} }
                }
                """);
            var resolved = new ReferenceResolver(_ => { }).FromAssetsFile(assets, "net8.0");
            await Assert.That(resolved).IsNotNull();
            await Assert.That(resolved!.Single()).IsEqualTo(dll);
            await Assert.That(new ReferenceResolver(_ => { }).FromAssetsFile(assets, "net6.0")).IsNull();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task FrameworkSymbolsAndCompatibility()
    {
        await Assert.That(Frameworks.Symbols("net8.0")).Contains("NET8_0_OR_GREATER");
        await Assert.That(Frameworks.Symbols("netstandard2.0")).Contains("NETSTANDARD2_0");
        await Assert.That(Frameworks.Symbols("net472")).Contains("NETFRAMEWORK");
        await Assert.That(Frameworks.Compatibility("net8.0", "net9.0")).IsLessThan(0);
        await Assert.That(Frameworks.Compatibility("net8.0", "net6.0")).IsGreaterThan(Frameworks.Compatibility("net8.0", "netstandard2.1"));
        await Assert.That(Frameworks.Compatibility("net472", "netstandard2.0")).IsGreaterThan(0);
        await Assert.That(Frameworks.Compatibility("net472", "net48")).IsLessThan(0);
    }

    [Test]
    public async Task FrameworkReferencesAreFoundOrBundled()
    {
        var warnings = new List<string>();
        var resolver = new ReferenceResolver(warnings.Add);

        // An unknown framework falls back to the bundled .NET 11 reference assemblies, with a warning.
        var bundled = resolver.Framework("net1.0-unknown", aspNetCore: false);
        await Assert.That(bundled.Select(p => Path.GetFileName(p)!)).Contains("System.Runtime.dll");
        await Assert.That(warnings.Count).IsEqualTo(1);
        await Assert.That(resolver.EffectiveFramework("net1.0-unknown")).IsEqualTo("net11.0");
        await Assert.That(ReferenceResolver.BundledFSharpCore).IsNotNull();
    }
}
