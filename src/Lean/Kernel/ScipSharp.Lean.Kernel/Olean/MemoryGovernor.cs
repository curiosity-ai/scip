using ScipSharp.Lean.Kernel;

namespace ScipSharp.Lean.Kernel.Olean;

/// <summary>
/// Keeps a check under <see cref="OleanCheckOptions.MemoryBudget"/>. A monitor thread samples the managed heap
/// (<see cref="GC.GetTotalMemory(bool)"/>, which counts what was allocated since the last collection too) every 10 ms,
/// and once it passes <see cref="OleanCheckOptions.MemoryBudgetTrimAt"/> of the budget acts in steps, cheapest first,
/// each only while the heap is still over that line:
/// <list type="number">
/// <item><b>Collect young garbage</b> (a gen-1 collection): this workload allocates hundreds of megabytes a second, and
/// that is usually all it takes.</item>
/// <item><b>Compact</b>: a full, compacting collection that returns freed memory to the system.</item>
/// <item><b>Shed</b>: drop what can be recomputed (the caller's callback evicts resolved constants and decoded-object
/// caches; <see cref="MemoryPressure"/> makes every type checker drop its memo tables), then compact.</item>
/// <item><b>Throttle</b> when the heap is still over the budget after shedding: fewer declarations run at once, since each
/// holds its own caches and intermediate terms, down to one. Workers above the limit wait between declarations; the
/// limit rises again, one worker at a time, once the heap is back under half the budget.</item>
/// </list>
/// A single declaration that needs more than the budget is still checked (the alternative is no answer); the result
/// counts how often the check ran over.
/// </summary>
internal sealed class MemoryGovernor : IDisposable
{
    private readonly long _budget;
    private readonly long _trimAt;
    private readonly int _jobs;
    private readonly Action _shed;
    private readonly Thread _monitor;
    private readonly object _gate = new();
    private volatile bool _stop;
    private volatile int _allowed;
    private long _lastYoungTicks;
    private long _lastFullTicks;
    private long _lastShedTicks;
    private long _lastRaiseTicks;

    public long PeakCommitted;
    public long PeakLive;
    public int Collections;
    public int Sheds;
    public int Throttles;
    public int MinAllowed;
    public int OverBudgetSamples;

    public MemoryGovernor(long budget, double trimAt, int jobs, Action shed)
    {
        _budget = budget;
        _trimAt = (long)(budget * Math.Clamp(trimAt, 0.1, 1.0));
        _jobs = Math.Max(1, jobs);
        _allowed = _jobs;
        MinAllowed = _jobs;
        _shed = shed;
        _monitor = new Thread(Run) { IsBackground = true, Name = "lean-kernel-memory-governor" };
        _monitor.Start();
    }

    /// <summary>
    /// Called by worker <paramref name="worker"/> before each declaration: waits while it is above the allowed count.
    /// Returns as soon as <paramref name="finished"/> says no work is left, so a throttled worker never holds up the end
    /// of a module (with a budget below the live heap the limit may never rise again).
    /// </summary>
    public void Enter(int worker, Func<bool> finished)
    {
        if (worker < _allowed)
        {
            return;
        }
        lock (_gate)
        {
            while (worker >= _allowed && !_stop && !finished())
            {
                Monitor.Wait(_gate, 20);
            }
        }
    }

    private void Run()
    {
        while (!_stop)
        {
            Sample();
            long now = System.Environment.TickCount64;
            long used = GC.GetTotalMemory(false);
            // A cascade, cheapest first, each step only when the one before did not get under the line. The heap measure
            // counts garbage allocated since the last collection, and this workload allocates hundreds of megabytes a
            // second, so most of the time a young collection is all it takes.
            if (used > _trimAt && now - _lastYoungTicks >= 20)
            {
                GC.Collect(1, GCCollectionMode.Forced, blocking: true);
                _lastYoungTicks = now;
                used = GC.GetTotalMemory(false);
            }
            if (used > _trimAt && now - _lastFullTicks >= 250)
            {
                // compacting, and returning the freed memory to the system
                GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                _lastFullTicks = now;
                Collections++;
                used = GC.GetTotalMemory(false);
            }
            if (used > _trimAt && now - _lastShedTicks >= 500)
            {
                // what is live is too much: drop everything that can be recomputed
                _shed();
                MemoryPressure.Shed();
                GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                _lastShedTicks = System.Environment.TickCount64;
                Sheds++;
                used = GC.GetTotalMemory(false);
                if (used > _budget)
                {
                    OverBudgetSamples++;
                    if (_allowed > 1)
                    {
                        _allowed = Math.Max(1, _allowed / 2);
                        MinAllowed = Math.Min(MinAllowed, _allowed);
                        Throttles++;
                    }
                }
            }
            else if (_allowed < _jobs && used < _budget / 2 && now - _lastRaiseTicks > 500 && now - _lastShedTicks > 1000)
            {
                _allowed++;
                _lastRaiseTicks = now;
                lock (_gate)
                {
                    Monitor.PulseAll(_gate);
                }
            }
            Sample();
            Thread.Sleep(10);
        }
    }

    /// <summary>Record the managed memory the process holds (committed by the GC) and what survived the last collection.</summary>
    private void Sample()
    {
        GCMemoryInfo info = GC.GetGCMemoryInfo();
        if (info.TotalCommittedBytes > PeakCommitted)
        {
            PeakCommitted = info.TotalCommittedBytes;
        }
        long live = info.HeapSizeBytes - info.FragmentedBytes;
        if (live > PeakLive)
        {
            PeakLive = live;
        }
    }

    public void Dispose()
    {
        _stop = true;
        lock (_gate)
        {
            Monitor.PulseAll(_gate);
        }
        _monitor.Join();
    }
}
