using ScipSharp.Lean.Kernel;
using ScipSharp.Lean.Kernel.Olean;
using Xunit;

namespace ScipSharp.Lean.Kernel.Tests;

/// <summary>
/// An opt-in check of a real, built Lean project under a memory budget: <c>LEAN_KERNEL_PROJECT_OLEANS</c> lists its
/// <c>.olean</c> files (separated by the path separator), <c>LEAN_KERNEL_PROJECT_BUDGET_MB</c> sets the budget (default 2048),
/// <c>LEAN_KERNEL_PROJECT_ALL=1</c> re-checks every import too. <c>tools/lean-kernel/grh/build-subset.sh</c> builds a subset of the
/// Riemann hypothesis proof for it; Mathlib works as well. <c>LEAN_KERNEL_PROJECT_REPORT</c> names a file the summary is
/// appended to. Skipped when <c>LEAN_KERNEL_PROJECT_OLEANS</c> is not set.
/// </summary>
public class OleanProjectTests(ITestOutputHelper output)
{
    [Fact]
    public void ABuiltProjectChecksWithinItsMemoryBudget()
    {
        string? list = System.Environment.GetEnvironmentVariable("LEAN_KERNEL_PROJECT_OLEANS");
        if (string.IsNullOrWhiteSpace(list))
        {
            Assert.Skip("set LEAN_KERNEL_PROJECT_OLEANS (see tools/lean-kernel/grh/README.md)");
        }
        string[] files = list.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        long budget = long.TryParse(System.Environment.GetEnvironmentVariable("LEAN_KERNEL_PROJECT_BUDGET_MB"), out long mb) ? mb << 20 : 2048L << 20;
        bool all = System.Environment.GetEnvironmentVariable("LEAN_KERNEL_PROJECT_ALL") == "1";

        var search = new LeanSearchPath { Sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT") };
        search.AddFromEnvironment();
        foreach (string f in files)
        {
            search.AddAroundOleanFile(f);
        }
        using var checker = new OleanChecker(search);
        var targets = new List<Name>();
        foreach (string f in files)
        {
            Name m = search.ModuleNameOf(f);
            targets.Add(m);
            checker.Load([(m, f)]);
        }

        OleanCheckResult r = checker.Check(targets, new OleanCheckOptions
        {
            CheckImports = all,
            MemoryBudget = budget,
            Jobs = System.Environment.ProcessorCount,
        });

        string report =
            $"{r.Checked} declarations in {r.ModulesChecked} modules ({checker.Modules.Count} mapped), {r.Failures.Count} failed, {r.Elapsed.TotalSeconds:F0}s\n" +
            $"budget {budget >> 20} MB: peak committed {r.PeakCommittedBytes >> 20} MB, peak live {r.PeakLiveBytes >> 20} MB, " +
            $"{r.MemoryCollections} compactions, {r.MemorySheds} sheds, {r.MemoryThrottles} throttles (min {r.MinConcurrency} jobs), over budget {r.OverBudget}\n";
        output.WriteLine(report);
        if (System.Environment.GetEnvironmentVariable("LEAN_KERNEL_PROJECT_REPORT") is { Length: > 0 } reportFile)
        {
            File.AppendAllText(reportFile, report);
        }
        Assert.True(r.Success, string.Join("\n", r.Failures.Take(20).Select(f => $"{f.Module} {f.Name}: {f.Message}")));
        Assert.True(r.Checked > 0);
    }
}
