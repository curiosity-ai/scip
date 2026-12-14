namespace ScipSharp.Lean.Kernel;

/// <summary>
/// How the kernel checks: limits, the caching mode and the deliberate divergences from Lean's kernel. An
/// <see cref="Environment"/> carries one (<see cref="Environment.Options"/>), child environments inherit it, and every
/// <see cref="TypeChecker"/> over the environment reads it when it is created. <see cref="Olean.OleanCheckOptions.Kernel"/>
/// and the export checker's <c>options</c> parameter set it on the environments they build. Nothing here is read from
/// process environment variables.
/// </summary>
public sealed record KernelOptions
{
    /// <summary>The defaults: Lean's verdicts, with the failure cache on and primitives validated.</summary>
    public static KernelOptions Default { get; } = new();

    /// <summary>
    /// Definition unfoldings allowed while checking one declaration before it fails with a
    /// <see cref="DeterministicTimeoutException"/>. A count of work rather than a time, so the verdict is the same on any
    /// machine and under any load (Lean bounds the same work with <c>maxHeartbeats</c>). It bounds CPU time, not memory:
    /// memory is bounded by <see cref="Olean.OleanCheckOptions.MemoryBudget"/>.
    /// </summary>
    public long MaxUnfolds { get; init; } = 100_000_000;

    /// <summary>
    /// Also cache pairs found not definitionally equal. The reference kernel caches only successes; a cached failure can
    /// only reject more, and a rejection is re-checked without the cache before it is reported, so verdicts are Lean's.
    /// Off runs the reference algorithm alone (slower on some Mathlib declarations).
    /// </summary>
    public bool CacheFailures { get; init; } = true;

    /// <summary>
    /// Check that a primitive (<c>Nat.add</c>, <c>String.mk</c>, …) is the definition Lean's prelude gives it before
    /// short-circuiting it (see <see cref="Primitives"/>). Off takes every shortcut on the name alone, as Lean's kernel
    /// does: right for a kernel standing in for Lean's over Lean's own library, unsafe for files from elsewhere.
    /// </summary>
    public bool ValidatePrimitives { get; init; } = true;

    /// <summary>
    /// Decide universe-level equality completely, by case analysis on which parameters can be zero, where Lean's kernel
    /// is incomplete. Can only accept more than Lean; off by default because verdicts are meant to be Lean's.
    /// </summary>
    public bool CompleteLevelEquality { get; init; }

    /// <summary>Record the managed stack in every kernel error raised while adding a declaration (for debugging the checker).</summary>
    public bool CaptureErrorStacks { get; init; }
}
