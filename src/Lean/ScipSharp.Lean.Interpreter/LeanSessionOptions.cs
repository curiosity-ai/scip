using ScipSharp.Lean.Runtime;

namespace ScipSharp.Lean.Interpreter;

/// <summary>
/// How a <see cref="LeanSession"/> (or a bare <see cref="IrInterpreter"/>) runs Lean code: the IR-to-IL compiler and
/// diagnostics. Nothing here is read from environment variables; pass it to <see cref="LeanSession.Start"/> or the
/// interpreter's constructor.
/// </summary>
public sealed record LeanSessionOptions
{
    public static LeanSessionOptions Default { get; } = new();

    /// <summary>Compile hot functions from IR to IL (tier 1). Off keeps everything interpreted (slower; for debugging).</summary>
    public bool Compile { get; init; } = true;

    /// <summary>Calls after which a function is compiled to IL.</summary>
    public int CompileThreshold { get; init; } = 500;

    /// <summary>
    /// Count calls and time per Lean function in <see cref="IrInterpreter.Profile"/>. Needs every call to go through the
    /// interpreter, so it turns the compiler off.
    /// </summary>
    public bool Profile { get; init; }

    /// <summary>
    /// Track the Lean call stack of each thread (<see cref="IrInterpreter.CurrentFrames"/>, used in diagnostic messages).
    /// Turns the compiler off.
    /// </summary>
    public bool TraceFrames { get; init; }

    /// <summary>Diagnostic output of the runtime's primitives.</summary>
    public RuntimeDiagnostics Runtime { get; init; } = RuntimeDiagnostics.None;
}
