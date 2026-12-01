using System.Text;
using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>Constant printing and the gofmt-compatible type formatting used in hover signatures.</summary>
public class FormatTests
{
    [Test]
    [Arguments(3.0, "3")]
    [Arguments(2.5, "2.5")]
    [Arguments(0.1, "0.1")]
    [Arguments(100000.0, "100000")]
    [Arguments(1e6, "1e+06")]
    [Arguments(123456789.0, "1.23457e+08")]
    [Arguments(0.000012345, "1.2345e-05")]
    [Arguments(1e21, "1e+21")]
    [Arguments(0.0, "0")]
    [Arguments(-1.5, "-1.5")]
    public async Task FormatsFloatsLikeGo(double value, string expected) =>
        await Assert.That(ConstValue.MakeFloat(value).ToString()).IsEqualTo(expected);

    [Test]
    public async Task QuotesAndTruncatesStrings()
    {
        await Assert.That(ConstValue.MakeString("a\"b\n\tc\u0001é😹").ToString()).IsEqualTo("\"a\\\"b\\n\\tc\\x01é😹\"");
        var longString = ConstValue.MakeString(new string('x', 100)).ToString();
        await Assert.That(longString).IsEqualTo("\"" + new string('x', 68) + "...");
        await Assert.That(ConstValue.Unquote("`a\\n`")).IsEqualTo("a\\n");
        await Assert.That(ConstValue.Unquote("\"\\u00e9\\x41\\101\"")).IsEqualTo("éAA");
    }

    [Test]
    public async Task ExpandsStructsAndInterfacesLikeGofmt()
    {
        using var c = new Checked("""
            package p
            import "io"
            type A struct{}
            type B struct{ x int }
            type C struct {
                Short int
                LongerName string `json:"n"`
                *A
                io.Reader
                Nested struct{ a, b int }
            }
            type I interface{ M() string }
            type J interface {
                io.Reader
                N(x int) (y int, err error)
            }
            type U interface{ ~int | ~string }
            """);
        string Expand(string name) => GoFormat.ExpandType(c.ObjectOf(name)!.Type.Underlying, p => ReferenceEquals(p, c.Package.Types) ? "" : p.Name);
        await Assert.That(Expand("A")).IsEqualTo("struct{}");
        await Assert.That(Expand("B")).IsEqualTo("struct{ x int }");
        await Assert.That(Expand("C")).IsEqualTo(
            "struct {\n    Short      int\n    LongerName string \"json:\\\"n\\\"\"\n    *A\n    io.Reader\n    Nested struct {\n        a int\n        b int\n    }\n}");
        await Assert.That(Expand("I")).IsEqualTo("interface{ M() string }");
        await Assert.That(Expand("J")).IsEqualTo("interface {\n    N(x int) (y int, err error)\n    io.Reader\n}");
        await Assert.That(Expand("U")).IsEqualTo("interface{ ~int | ~string }");
    }

    [Test]
    public async Task AgreesWithGofmtOnStandardLibraryTypes()
    {
        var go = GoTypesCrossCheckTests.FindGo();
        var goRoot = Loader.FindGoRoot(null);
        if (go is null || goRoot is null)
        {
            Skip.Test("the go toolchain is not available");
            return;
        }

        var gofmt = Path.Combine(Path.GetDirectoryName(go)!, "gofmt");
        if (!File.Exists(gofmt))
        {
            Skip.Test("gofmt is not available");
            return;
        }

        // Every package-level struct and interface type of a few standard library packages.
        var loader = new Loader(new LoadOptions { ModuleRoot = Path.Combine(goRoot, "src"), SkipTests = true });
        loader.LoadProject();
        var wanted = new HashSet<string>(StringComparer.Ordinal) { "net/http", "go/ast", "go/types", "encoding/json", "os", "reflect", "runtime", "text/template/parse", "crypto/tls" };
        var types = new List<(GoType Type, Func<Types.Package, string> Qf)>();
        foreach (var pkg in loader.ProjectPackages.Where(p => wanted.Contains(p.ImportPath)))
        {
            foreach (var name in pkg.Types.Scope.Names())
            {
                if (pkg.Types.Scope.Lookup(name) is TypeName { Type: Named n } && n.Underlying is Struct or Interface)
                {
                    var self = pkg.Types;
                    types.Add((n.Underlying, p => ReferenceEquals(p, self) ? "" : p.Name));
                }
            }
        }

        var src = new StringBuilder("package p\n\n");
        for (var i = 0; i < types.Count; i++)
        {
            src.Append("// x\ntype T").Append(i).Append(' ').Append(TypeString.Of(types[i].Type, types[i].Qf)).Append("\n\n");
        }

        var work = Directory.CreateTempSubdirectory("scip-go-gofmt");
        try
        {
            File.WriteAllText(Path.Combine(work.FullName, "x.go"), src.ToString());
            var (code, output, error) = GoTypesCrossCheckTests.Run(gofmt, work.FullName, ["x.go"]);
            if (code != 0)
            {
                Skip.Test("gofmt failed: " + error);
                return;
            }

            var formatted = SplitDecls(output.Replace("\t", "    ", StringComparison.Ordinal));
            var mismatches = 0;
            for (var i = 0; i < types.Count; i++)
            {
                var mine = GoFormat.ExpandType(types[i].Type, types[i].Qf);
                if (formatted.GetValueOrDefault(i) != mine)
                {
                    if (mismatches++ < 5)
                    {
                        Console.WriteLine($"gofmt:\n{formatted.GetValueOrDefault(i)}\nmine:\n{mine}\n");
                    }
                }
            }

            Console.WriteLine($"{types.Count} struct/interface types, {mismatches} formatted differently from gofmt");
            await Assert.That(types.Count).IsGreaterThan(300);
            await Assert.That(mismatches).IsEqualTo(0);
        }
        finally
        {
            work.Delete(recursive: true);
        }
    }

    private static Dictionary<int, string> SplitDecls(string output)
    {
        var result = new Dictionary<int, string>();
        int? current = null;
        var sb = new StringBuilder();
        foreach (var line in output.Split('\n'))
        {
            if (line.StartsWith("type T", StringComparison.Ordinal))
            {
                Flush();
                var space = line.IndexOf(' ', 6);
                current = int.Parse(line.AsSpan(6, space - 6), System.Globalization.CultureInfo.InvariantCulture);
                sb.Append(line[(space + 1)..]);
                continue;
            }

            if (line.StartsWith("// x", StringComparison.Ordinal) || line.Length == 0)
            {
                Flush();
                continue;
            }

            if (current is not null)
            {
                sb.Append('\n').Append(line);
            }
        }

        Flush();
        return result;

        void Flush()
        {
            if (current is { } c)
            {
                result[c] = sb.ToString();
            }

            current = null;
            sb.Clear();
        }
    }
}
