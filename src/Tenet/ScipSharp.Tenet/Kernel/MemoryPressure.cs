namespace ScipSharp.Tenet.Kernel;

/// <summary>
/// A process-wide request to give memory back. <see cref="Shed"/> bumps an epoch; every <see cref="TypeChecker"/> compares
/// it with the epoch it last saw at its entry points (one volatile read) and, when it moved, drops its inference, whnf,
/// unfolding and definitional-equality caches. Those caches only memoize, so dropping them can cost time but never
/// change an answer. Used by the memory budget of <c>OleanChecker</c>; any host may call it.
/// </summary>
public static class MemoryPressure
{
    private static int s_epoch;

    /// <summary>The current epoch; it changes each time <see cref="Shed"/> is called.</summary>
    public static int Epoch => Volatile.Read(ref s_epoch);

    /// <summary>Ask every live type checker to drop its caches at its next entry point.</summary>
    public static void Shed() => Interlocked.Increment(ref s_epoch);
}
