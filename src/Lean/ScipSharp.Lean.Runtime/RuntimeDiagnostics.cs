namespace ScipSharp.Lean.Runtime;

/// <summary>
/// Diagnostic output of the runtime's primitives, written to standard error. The active interpreter installs its
/// session's settings in <see cref="Host.Diagnostics"/>; nothing here is read from environment variables.
/// </summary>
public sealed record RuntimeDiagnostics
{
    public static RuntimeDiagnostics None { get; } = new();

    /// <summary>Report each copy of an array of 64 or more elements that was not uniquely owned, with the Lean stack.</summary>
    public bool TraceArrayCopies { get; init; }

    /// <summary>Report each <c>.olean</c> region read (<c>CompactedRegion.read</c>).</summary>
    public bool TraceRegionReads { get; init; }

    /// <summary>Label promises with the Lean stack that created them, and list blocked tasks when every thread is waiting.</summary>
    public bool DebugTasks { get; init; }
}
