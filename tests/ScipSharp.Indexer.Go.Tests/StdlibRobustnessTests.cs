using System.Diagnostics;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// Parses and type-checks the Go standard library found in GOROOT (skipped when absent) and reports coverage:
/// the share of identifiers the checker resolves to an object (a definition or a use).
/// </summary>
public class StdlibRobustnessTests
{
    private static string? GoRootSrc => Loader.FindGoRoot(null) is { } root ? Path.Combine(root, "src") : null;

    [Test]
    public async Task ParsesEveryStdlibFileWithoutErrors()
    {
        if (GoRootSrc is not { } src)
        {
            Skip.Test("no GOROOT with sources found");
            return;
        }

        var fset = new FileSet();
        var files = 0;
        var failures = new List<string>();
        foreach (var path in Directory.EnumerateFiles(src, "*.go", SearchOption.AllDirectories))
        {
            if (path.Contains($"{Path.DirectorySeparatorChar}testdata{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            {
                continue; // contains intentionally invalid Go
            }

            var f = Parser.Parse(fset.AddFile(path, File.ReadAllBytes(path)));
            files++;
            if (f.ParseErrors > 0)
            {
                failures.Add(Path.GetRelativePath(src, path));
            }
        }

        Console.WriteLine($"parsed {files} files, {failures.Count} with errors");
        await Assert.That(files).IsGreaterThan(1000);
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    public async Task TypeChecksTheStandardLibrary()
    {
        if (GoRootSrc is not { } src)
        {
            Skip.Test("no GOROOT with sources found");
            return;
        }

        var sw = Stopwatch.StartNew();
        var loader = new Loader(new LoadOptions
        {
            ModuleRoot = src,
            GoStdlibVersion = "go1.24",
            SkipTests = false,
            Build = new BuildContext { ReleaseMinor = Loader.GoRootReleaseMinor(Loader.FindGoRoot(null)) ?? 24 },
        });
        loader.LoadProject();
        var unresolved = new List<string>();
        var (idents, resolved) = Coverage(loader, unresolved);
        foreach (var u in unresolved.Take(80))
        {
            Console.WriteLine("unresolved: " + u);
        }

        var ratio = (double)resolved / idents;
        Console.WriteLine($"stdlib: {loader.ProjectPackages.Count} packages, {idents} identifiers, {resolved} resolved ({ratio:P2}), {sw.Elapsed.TotalSeconds:F1}s");
        await Assert.That(loader.ProjectPackages.Count).IsGreaterThan(200);
        await Assert.That(ratio).IsGreaterThan(0.99);
    }

    /// <summary>Counts identifiers in project files and how many have a definition or use recorded.</summary>
    internal static (int Idents, int Resolved) Coverage(Loader loader, List<string>? unresolved = null)
    {
        var idents = 0;
        var resolved = 0;
        foreach (var pkg in loader.ProjectPackages)
        {
            var info = pkg.Info!;
            foreach (var f in pkg.Files)
            {
                foreach (var decl in f.Decls)
                {
                    AstWalk.Inspect(decl, n =>
                    {
                        switch (n)
                        {
                            case ImportSpec:
                                return false;
                            case Ident { Name: "_" }:
                                return true;
                            case Ident id:
                                idents++;
                                if (info.Defs.ContainsKey(id) || info.Uses.ContainsKey(id))
                                {
                                    resolved++;
                                }
                                else if (unresolved is not null && unresolved.Count < 200)
                                {
                                    var (l, c) = f.Source.LineColumn(id.Pos);
                                    unresolved.Add($"{f.Source.Name}:{l + 1}:{c + 1}: {id.Name}");
                                }

                                break;
                        }

                        return true;
                    });
                }
            }
        }

        return (idents, resolved);
    }
}
