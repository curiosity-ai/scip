using ScipSharp.Lean.Kernel.Export;
using ScipSharp.Lean.Kernel;
using ScipSharp.Lean.Kernel.Olean;
using Xunit;

namespace ScipSharp.Lean.Kernel.Tests;

/// <summary>
/// The memory budget (<see cref="OleanCheckOptions.MemoryBudget"/>) and the cache shedding behind it
/// (<see cref="MemoryPressure"/>), added in ScipSharp. A budget may only cost time: every verdict must be the one the
/// unbounded check gives, however small the budget and however often caches are dropped mid-declaration.
/// </summary>
public class MemoryBudgetTests
{
    private static string Fixture(params string[] parts) => Path.Combine([AppContext.BaseDirectory, "fixtures", .. parts]);

    private static OleanCheckResult CheckCollide(OleanCheckOptions options)
    {
        string dir = Fixture("olean", "collide");
        var search = new LeanSearchPath { Sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT") };
        search.Add(dir);
        using var checker = new OleanChecker(search);
        checker.Load([(Name.Parse("A"), Path.Combine(dir, "A.olean")), (Name.Parse("B"), Path.Combine(dir, "B.olean"))]);
        return checker.Check([Name.Parse("A"), Name.Parse("B")], options);
    }

    [Fact]
    public void ABudgetFarBelowWhatTheCheckNeedsChangesNoVerdict()
    {
        OleanCheckResult free = CheckCollide(new OleanCheckOptions { Jobs = 4 });
        // one megabyte: below the live heap of the test host itself, so every sample is over the line
        OleanCheckResult tight = CheckCollide(new OleanCheckOptions { Jobs = 4, MemoryBudget = 1 << 20 });

        Assert.True(free.Checked > 0);
        Assert.Equal(free.Checked, tight.Checked);
        Assert.Equal(free.Failures.Select(f => f.Name), tight.Failures.Select(f => f.Name));
        Assert.True(tight.PeakCommittedBytes > 0, "the budget's monitor never sampled");
        Assert.InRange(tight.MinConcurrency, 1, 4);
    }

    [Fact]
    public void WithoutABudgetNothingIsMeasured()
    {
        OleanCheckResult r = CheckCollide(new OleanCheckOptions { Jobs = 2 });
        Assert.Equal(0, r.PeakCommittedBytes);
        Assert.Equal(0, r.MemorySheds);
        Assert.Equal(2, r.MinConcurrency);
    }

    /// <summary>Runs <paramref name="body"/> while another thread asks every type checker to drop its caches, nonstop.</summary>
    private static T WhileShedding<T>(Func<T> body)
    {
        using var stop = new CancellationTokenSource();
        int sheds = 0;
        var shedder = new Thread(() =>
        {
            while (!stop.IsCancellationRequested)
            {
                MemoryPressure.Shed();
                sheds++;
                Thread.Yield();
            }
        }) { IsBackground = true };
        shedder.Start();
        try
        {
            return body();
        }
        finally
        {
            stop.Cancel();
            shedder.Join();
            Assert.True(sheds > 0);
        }
    }

    [Fact]
    public void SheddingCachesMidCheckStillAcceptsWhatIsValid()
    {
        CheckResult r = WhileShedding(() => ExportChecker.Check(NdjsonReader.ReadFile(Fixture("Nat.add_succ.ndjson"))));
        Assert.True(r.Success, string.Join("; ", r.Failures.Select(f => f.Name + ": " + f.Message)));
    }

    [Fact]
    public void SheddingCachesMidCheckStillRejectsTheNegativeCorpus()
    {
        foreach (string file in Directory.EnumerateFiles(Fixture("invalid"), "*.ndjson"))
        {
            CheckResult r = WhileShedding(() => ExportChecker.Check(NdjsonReader.ReadFile(file)));
            Assert.False(r.Success, $"{Path.GetFileName(file)} was accepted while caches were being shed");
        }
    }

    /// <summary>Init.Prelude from an installed toolchain under a 64 MB budget: same verdicts as without one.</summary>
    [Fact]
    public void ThePreludeChecksTheSameUnderATightBudget()
    {
        string? lib = OleanTests.ToolchainLib();
        if (lib is null)
        {
            Assert.Skip("no Lean toolchain with the core library (set LEAN_KERNEL_LEAN_LIB)");
        }

        OleanCheckResult Run(long? budget)
        {
            var search = new LeanSearchPath { Sysroot = System.Environment.GetEnvironmentVariable("LEAN_SYSROOT") };
            search.Add(lib);
            using var checker = new OleanChecker(search);
            Name prelude = Name.Parse("Init.Prelude");
            checker.Load([(prelude, search.Find(prelude)!)]);
            return checker.Check([prelude], new OleanCheckOptions { Jobs = 4, MemoryBudget = budget });
        }

        OleanCheckResult free = Run(null);
        OleanCheckResult tight = Run(64L << 20);
        Assert.True(free.Success);
        Assert.True(tight.Success, string.Join("; ", tight.Failures.Select(f => f.Name + ": " + f.Message)));
        Assert.Equal(free.Checked, tight.Checked);
    }
}
