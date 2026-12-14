using System.Diagnostics;
using ScipSharp.Lean.Kernel.Export;
using ScipSharp.Lean.Kernel;
using ScipSharp.Lean.Kernel.Olean;
using Xunit;

namespace ScipSharp.Lean.Kernel.Tests;

/// <summary>
/// <see cref="LeanExporter"/>, the C# port of lean4export (Lean's <c>leanexport</c>), added in ScipSharp: an export
/// written from <c>.olean</c> files without a Lean toolchain.
/// </summary>
public class LeanExporterTests
{
    private static string Fixture(params string[] parts) => Path.Combine([AppContext.BaseDirectory, "fixtures", .. parts]);

    /// <summary>Values printed by Lean 4.36.0 (<c>#eval s.hash</c>, <c>n.hash</c>).</summary>
    [Theory]
    [InlineData("", 9877294847684254529UL)]
    [InlineData("a", 15917291556903334389UL)]
    [InlineData("Nat", 7337748955408223552UL)]
    [InlineData("succ", 7673626451263391098UL)]
    [InlineData("Nat.succ", 1246867507421354653UL)]
    [InlineData("abcdefgh", 4343876127666658534UL)]
    [InlineData("abcdefghi", 4853633868021991863UL)]
    [InlineData("Lean.Syntax.rec_1", 13411704672573458558UL)]
    [InlineData("α→β", 5544508535541551890UL)]
    [InlineData("rec", 12833492150628684930UL)]
    public void StringHashIsLeans(string s, ulong expected) => Assert.Equal(expected, LeanHash.String(s));

    [Fact]
    public void NameHashIsLeans()
    {
        Assert.Equal(11442535297760353691UL, LeanHash.Name(Name.Parse("Nat")));
        Assert.Equal(16112798088292836701UL, LeanHash.Name(Name.Parse("Nat.succ")));
        Assert.Equal(11116300275290099468UL, LeanHash.Name(Name.Parse("Lean.Syntax.rec")));
        Assert.Equal(12200210879734311106UL, LeanHash.Name(Name.Parse("Lean.Syntax.rec_1")));
        Assert.Equal(2055386091250044759UL, LeanHash.Name(Name.Parse("Lean.Syntax.rec_2")));
        Assert.Equal(12450764620596992100UL, LeanHash.Name(Name.Parse("foo").Num(3)));
        Assert.Equal(1723UL, LeanHash.Name(Name.Anonymous));
    }

    [Fact]
    public void NameSetOrderFollowsTheHash()
    {
        // Lean.Syntax.rec_2 hashes lowest, so a NameSet holding the three recursors lists it first
        var set = new SortedSet<Name>(Comparer<Name>.Create(LeanHash.QuickCompare))
        {
            Name.Parse("Lean.Syntax.rec"), Name.Parse("Lean.Syntax.rec_1"), Name.Parse("Lean.Syntax.rec_2"),
        };
        Assert.Equal(["Lean.Syntax.rec_2", "Lean.Syntax.rec", "Lean.Syntax.rec_1"], set.Select(n => n.ToString()));
    }

    private static string ExportCollide()
    {
        var search = new LeanSearchPath { Sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT") };
        search.Add(Fixture("olean", "collide"));
        var w = new StringWriter { NewLine = "\n" };
        LeanExporter.ExportModules(search, [Name.Parse("A")], w);
        return w.ToString();
    }

    [Fact]
    public void AnExportOfCompiledModulesReadsBackAndChecks()
    {
        string text = ExportCollide();
        Assert.StartsWith("{\"meta\":{\"exporter\":{\"name\":\"lean4export\",\"version\":\"3.1.0\"},\"format\":{\"version\":\"3.1.0\"}", text);
        ExportFile file = NdjsonReader.Read(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text)));
        Assert.Contains(file.Decls, d => d.DisplayName.ToString() == "Config");
        CheckResult r = ExportChecker.Check(file);
        Assert.True(r.Success, string.Join("; ", r.Failures.Select(f => f.Name + ": " + f.Message)));
        Assert.Equal(text, ExportCollide());
    }

    [Fact]
    public void InternalNamesAreThoseWithAnUnderscoreComponent()
    {
        Assert.True(LeanExporter.IsInternal(Name.Parse("_private.A.0.x")));
        Assert.True(LeanExporter.IsInternal(Name.Parse("Foo._proof_1")));
        Assert.False(LeanExporter.IsInternal(Name.Parse("Nat.add_succ")));
    }

    /// <summary>
    /// With a toolchain that ships <c>leanexport</c> (Lean 4.35 and later): the same constants give the same bytes.
    /// <c>LEAN_KERNEL_LEAN_LIB</c> points at the toolchain's <c>lib/lean</c>.
    /// </summary>
    [Fact]
    public void TheExportIsByteForByteLeansOwn()
    {
        string? lib = System.Environment.GetEnvironmentVariable("LEAN_KERNEL_LEAN_LIB");
        string? sysroot = lib is null ? null : Path.GetFullPath(Path.Combine(lib, "..", ".."));
        string? leanexport = sysroot is null ? null : Path.Combine(sysroot, "bin", OperatingSystem.IsWindows() ? "leanexport.exe" : "leanexport");
        if (lib is null || leanexport is null || !File.Exists(leanexport))
        {
            Assert.Skip("no toolchain with leanexport (set LEAN_KERNEL_LEAN_LIB to a Lean ≥ 4.35 lib/lean)");
        }

        string[] constants = ["Nat.add_succ", "Lean.Syntax", "Quot.sound", "String.length", "Nat.gcd", "Array.qsort"];
        var psi = new ProcessStartInfo(leanexport) { RedirectStandardOutput = true, UseShellExecute = false };
        foreach (string a in (string[])["Init", "--", .. constants])
        {
            psi.ArgumentList.Add(a);
        }
        psi.Environment["PATH"] = Path.Combine(sysroot!, "bin") + Path.PathSeparator + System.Environment.GetEnvironmentVariable("PATH");
        using Process p = Process.Start(psi)!;
        string expected = p.StandardOutput.ReadToEnd();
        p.WaitForExit();
        Assert.Equal(0, p.ExitCode);

        var search = new LeanSearchPath { Sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT") };
        search.Add(lib);
        var w = new StringWriter { NewLine = "\n" };
        LeanExporter.ExportModules(search, [Name.Parse("Init")], w, constants.Select(Name.Parse).ToList());
        string actual = w.ToString();
        Assert.True(expected.Length > 1000);
        Assert.True(expected == actual, "differs from leanexport at offset " + Enumerable.Range(0, Math.Min(expected.Length, actual.Length)).FirstOrDefault(i => expected[i] != actual[i]));
    }
}
