using System.Diagnostics;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// Optional cross-check against the real <c>go/types</c>: runs <c>crosscheck/main.go</c> with the Go toolchain (test only;
/// skipped when <c>go</c> is unavailable) on a set of standard library packages and compares, identifier by identifier,
/// the objects that definitions and uses resolve to (kind, package, name and declaration position).
/// </summary>
public class GoTypesCrossCheckTests
{
    private static readonly string[] Packages =
    [
        "bufio", "bytes", "context", "encoding/json", "errors", "fmt", "go/ast", "go/parser", "io", "maps", "math/big",
        "net/http", "net/url", "os", "regexp", "slices", "sort", "strconv", "strings", "sync", "text/template", "time",
        "iter", "encoding/binary", "crypto/sha256", "path/filepath", "unicode/utf8", "container/list",
    ];

    internal static string? FindGo()
    {
        var candidates = new List<string>();
        if (Loader.FindGoRoot(null) is { } root)
        {
            candidates.Add(Path.Combine(root, "bin", "go"));
        }

        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            if (dir.Length > 0)
            {
                candidates.Add(Path.Combine(dir, "go"));
            }
        }

        return candidates.FirstOrDefault(File.Exists);
    }

    internal static (int ExitCode, string Output, string Error) Run(string exe, string workDir, IEnumerable<string> args, int timeoutMs = 600_000)
    {
        var psi = new ProcessStartInfo(exe)
        {
            WorkingDirectory = workDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var a in args)
        {
            psi.ArgumentList.Add(a);
        }

        psi.Environment["GOTOOLCHAIN"] = "local";
        psi.Environment["CGO_ENABLED"] = "0";
        psi.Environment["GOOS"] = "linux";
        psi.Environment["GOARCH"] = "amd64";
        psi.Environment["GOFLAGS"] = "-mod=mod";
        using var p = Process.Start(psi)!;
        var stdout = p.StandardOutput.ReadToEndAsync();
        var stderr = p.StandardError.ReadToEndAsync();
        if (!p.WaitForExit(timeoutMs))
        {
            p.Kill(entireProcessTree: true);
            return (-1, "", "timeout");
        }

        return (p.ExitCode, stdout.Result, stderr.Result);
    }

    [Test]
    public async Task AgreesWithGoTypesOnStandardLibraryPackages()
    {
        var go = FindGo();
        var goRoot = Loader.FindGoRoot(null);
        if (go is null || goRoot is null)
        {
            Skip.Test("the go toolchain is not available");
            return;
        }

        var src = Path.Combine(goRoot, "src");
        var program = Path.Combine(AppContext.BaseDirectory, "crosscheck", "main.go");
        var work = Directory.CreateTempSubdirectory("scip-go-crosscheck");
        try
        {
            File.Copy(program, Path.Combine(work.FullName, "main.go"));
            var packages = Packages;
            if (Environment.GetEnvironmentVariable("GO_CROSSCHECK_ALL") is { Length: > 0 })
            {
                // Every standard library package (slow): GO_CROSSCHECK_ALL=1 dotnet test ...
                packages = Directory.EnumerateFiles(src, "*.go", SearchOption.AllDirectories)
                    .Select(f => Path.GetRelativePath(src, Path.GetDirectoryName(f)!).Replace('\\', '/'))
                    .Where(d => !d.StartsWith("cmd", StringComparison.Ordinal) && !d.Contains("testdata", StringComparison.Ordinal)
                        && !d.StartsWith("vendor", StringComparison.Ordinal) && !d.Contains("/_", StringComparison.Ordinal)
                        && d is not ("." or "unsafe" or "builtin"))
                    .Distinct().Order(StringComparer.Ordinal).ToArray();
            }

            var (code, output, error) = Run(go, work.FullName, ["run", "main.go", src, .. packages]);
            if (code != 0)
            {
                Skip.Test("go run failed: " + error);
                return;
            }

            var expected = output.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
            var typeLines = expected.Count(l => l.Contains("\tT\t", StringComparison.Ordinal));
            var actual = Ours(src, packages);
            var missing = expected.Except(actual).Order(StringComparer.Ordinal).ToList();
            var extra = actual.Except(expected).Order(StringComparer.Ordinal).ToList();
            var agreement = 1.0 - ((double)missing.Count / expected.Count);
            Console.WriteLine($"go/types records {expected.Count} facts ({typeLines} variable/constant types); ours agree on {expected.Count - missing.Count} ({agreement:P3}); {extra.Count} extra; type mismatches: {missing.Count(l => l.Contains("\tT\t", StringComparison.Ordinal))}");
            foreach (var m in missing.Take(200))
            {
                Console.WriteLine("missing: " + m);
            }

            foreach (var m in extra.Take(200))
            {
                Console.WriteLine("extra:   " + m);
            }

            await Assert.That(agreement).IsGreaterThan(0.995);
        }
        finally
        {
            work.Delete(recursive: true);
        }
    }

    private static HashSet<string> Ours(string src, string[] packages)
    {
        var loader = new Loader(new LoadOptions
        {
            ModuleRoot = src,
            SkipTests = true,
            Build = new BuildContext { ReleaseMinor = Loader.GoRootReleaseMinor(Path.GetDirectoryName(src)) ?? 24 },
        });
        loader.LoadProject();
        var wanted = packages.ToHashSet(StringComparer.Ordinal);
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (var pkg in loader.ProjectPackages.Where(p => wanted.Contains(p.ImportPath)))
        {
            void Emit(string tag, Ident id, GoObject? obj)
            {
                if (obj is null)
                {
                    return;
                }

                var file = loader.FileSet.File(id.Pos)!;
                var (l, c) = file.LineColumn(id.Pos);
                var objPos = "-";
                if (obj.Pos > 0 && loader.FileSet.File(obj.Pos) is { } of)
                {
                    var (ol, oc) = of.LineColumn(obj.Pos);
                    objPos = $"{Rel(src, of.Name)}:{ol + 1}:{oc + 1}";
                }

                var kind = obj switch
                {
                    Var => "Var",
                    Func => "Func",
                    TypeName => "TypeName",
                    Const => "Const",
                    PkgName => "PkgName",
                    Label => "Label",
                    Builtin => "Builtin",
                    Nil => "Nil",
                    _ => obj.GetType().Name,
                };
                result.Add($"{Rel(src, file.Name)}:{l + 1}:{c + 1}\t{tag}\t{kind}\t{obj.Pkg?.Path ?? "-"}\t{obj.Name}\t{objPos}");
            }

            foreach (var (id, obj) in pkg.Info!.Defs)
            {
                Emit("D", id, obj);
                if (obj is Var or Const)
                {
                    var file = loader.FileSet.File(id.Pos)!;
                    var (l, c) = file.LineColumn(id.Pos);
                    result.Add($"{Rel(src, file.Name)}:{l + 1}:{c + 1}\tT\t{TypeString.Of(obj.Type, p => p.Path)}");
                }
            }

            foreach (var (id, obj) in pkg.Info.Uses)
            {
                Emit("U", id, obj);
            }
        }

        return result;
    }

    private static string Rel(string src, string file) => Path.GetRelativePath(src, file).Replace('\\', '/');
}
