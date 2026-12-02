namespace ScipSharp.Indexer.DotNet.Tests;

/// <summary>
/// Project files read without MSBuild must not loop: a directory link back to an ancestor is not followed by the default
/// globs, and a <c>.projitems</c> import is evaluated once, as MSBuild does (a cycle and a repeat are skipped).
/// </summary>
public class ProjectDiscoveryLoopTests
{
    [Test]
    public async Task DefaultGlobsDoNotFollowLinksBackToAnAncestor()
    {
        var root = Directory.CreateTempSubdirectory("scip-dotnet-links-").FullName;
        try
        {
            Write(root, "App.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>");
            Write(root, "Program.cs", "class Program { }");
            Write(root, "lib/B.cs", "class B { }");
            try
            {
                Directory.CreateSymbolicLink(Path.Combine(root, "lib", "up"), "..");
                Directory.CreateSymbolicLink(Path.Combine(root, "lib", "up2"), "..");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
            {
                Skip.Test("directory symbolic links cannot be created here");
            }

            var files = await Task.Run(() => ProjectFileWorkspace.ProjectModel.Read(Path.Combine(root, "App.csproj")).SourceFiles())
                .WaitAsync(TimeSpan.FromSeconds(60));
            await Assert.That(Relative(root, files)).IsEquivalentTo(["Program.cs", "lib/B.cs"]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    [Arguments("self")]
    [Arguments("pair")]
    [Arguments("diamond")]
    public async Task SharedProjectImportsAreEvaluatedOnce(string shape)
    {
        var root = Directory.CreateTempSubdirectory("scip-dotnet-projitems-").FullName;
        try
        {
            const string Head = "<Project><ItemGroup><Compile Include=\"$(MSBuildThisFileDirectory)";
            switch (shape)
            {
                case "self":
                    Write(root, "App.csproj", Project("Shared/A.projitems"));
                    Write(root, "Shared/A.projitems", Head + "A.cs\" /></ItemGroup><Import Project=\"A.projitems\" /></Project>");
                    Write(root, "Shared/A.cs", "class A { }");
                    break;
                case "pair":
                    Write(root, "App.csproj", Project("Shared/A.projitems"));
                    Write(root, "Shared/A.projitems", Head + "A.cs\" /></ItemGroup><Import Project=\"B.projitems\" /></Project>");
                    Write(root, "Shared/B.projitems", Head + "B.cs\" /></ItemGroup><Import Project=\"A.projitems\" /></Project>");
                    Write(root, "Shared/A.cs", "class A { }");
                    Write(root, "Shared/B.cs", "class B { }");
                    break;
                default:
                    Write(root, "App.csproj", Project("Shared/L.projitems", "Shared/R.projitems"));
                    Write(root, "Shared/L.projitems", "<Project><Import Project=\"D.projitems\" /></Project>");
                    Write(root, "Shared/R.projitems", "<Project><Import Project=\"D.projitems\" /></Project>");
                    Write(root, "Shared/D.projitems", Head + "D.cs\" /></ItemGroup></Project>");
                    Write(root, "Shared/D.cs", "class D { }");
                    break;
            }

            Write(root, "Program.cs", "class Program { }");
            var warnings = new List<string>();
            // Before imports were tracked, a cycle recursed until the stack overflowed, which ends the test process itself.
            var files = await Task.Run(() => ProjectFileWorkspace.ProjectModel.Read(Path.Combine(root, "App.csproj"), warnings.Add).SourceFiles())
                .WaitAsync(TimeSpan.FromSeconds(60));

            string[] expected = shape switch
            {
                "self" => ["Program.cs", "Shared/A.cs"],
                "pair" => ["Program.cs", "Shared/A.cs", "Shared/B.cs"],
                _ => ["Program.cs", "Shared/D.cs"],
            };
            await Assert.That(Relative(root, files)).IsEquivalentTo(expected);
            await Assert.That(files.Count).IsEqualTo(expected.Length);
            await Assert.That(warnings.Count(w => w.Contains(shape == "diamond" ? "already imported" : "circular import", StringComparison.Ordinal))).IsEqualTo(1);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string Project(params string[] imports) =>
        "<Project Sdk=\"Microsoft.NET.Sdk\">" + string.Concat(imports.Select(i => $"<Import Project=\"{i}\" />")) + "</Project>";

    private static void Write(string root, string path, string text)
    {
        var full = Path.Combine(root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, text);
    }

    private static string[] Relative(string root, IEnumerable<string> files) =>
        [.. files.Select(f => Path.GetRelativePath(root, f).Replace('\\', '/')).Order(StringComparer.Ordinal)];
}
