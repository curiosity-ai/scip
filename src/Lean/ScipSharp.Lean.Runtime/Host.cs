namespace ScipSharp.Lean.Runtime;

/// <summary>
/// What primitives need from the program running them: applying a closure (thunks, tasks, promises' continuations call
/// back into Lean code). The interpreter installs itself here; the runtime has no dependency on it.
/// </summary>
public static class Host
{
    /// <summary>Apply a closure (owned) to arguments (owned), as <c>lean_apply_n</c>.</summary>
    public static Func<Value, Value[], Value>? Apply { get; set; }

    internal static Value ApplyClosure(Value closure, params Value[] args) =>
        (Apply ?? throw new InvalidOperationException("no interpreter is installed to apply closures (Host.Apply)"))(closure, args);

    /// <summary>Call a Lean function by declaration name with owned arguments (e.g. <c>IO.FS.Stream.ofHandle</c>).</summary>
    public static Func<string, Value[], Value>? Call { get; set; }

    internal static Value CallLean(string fn, params Value[] args) =>
        (Call ?? throw new InvalidOperationException("no interpreter is installed to call Lean code (Host.Call)"))(fn, args);

    /// <summary>
    /// Per-program runtime state (the current stdout/stderr/stdin streams of <c>IO.setStdout</c>, ...). Replaced when an
    /// interpreter installs itself, since the values in it can hold that interpreter's closures.
    /// </summary>
    public static Dictionary<string, object> State { get; set; } = new();

    /// <summary>Where <c>IO.getStdout</c> and friends write and read; tests replace them.</summary>
    public static TextWriter Stdout { get; set; } = Console.Out;

    public static TextWriter Stderr { get; set; } = Console.Error;

    public static TextReader Stdin { get; set; } = Console.In;

    /// <summary>
    /// What <c>IO.appPath</c> answers: the Lean executable. The frontend derives its <c>lib/lean</c> from it
    /// (<c>appDir/../lib/lean</c>), so a host running a toolchain's IR sets it to that toolchain's <c>bin/lean</c>.
    /// </summary>
    public static string AppPath { get; set; } = Environment.ProcessPath ?? "lean";

    /// <summary>The Lean version reported by <c>Lean.version.*</c> (the interpreter sets it from the IR it loads).</summary>
    public static Version LeanVersion { get; set; } = new(4, 0, 0);

    /// <summary>
    /// <c>IO.getNumHeartbeats</c>: the C runtime counts small allocations; here the interpreter's allocation count, which
    /// the elaborator's <c>maxHeartbeats</c> limits compare against.
    /// </summary>
    public static long Heartbeats { get; set; }

    /// <summary>What <c>IO.initializing</c> answers: true while module initializers run.</summary>
    public static bool Initializing { get; set; }
}

/// <summary>An object wrapping a .NET value (<c>lean_external_object</c>): file handles and such.</summary>
public sealed class ExternalObject(object payload) : LeanObject
{
    public object Payload { get; } = payload;

    public override int ObjTag => 254; // LeanExternal
}

/// <summary>
/// <c>Task α</c> and <c>IO.Promise α</c>. Tasks are run by a deterministic, single-threaded scheduler: a spawned task runs
/// at once on the spawning thread; a task waiting on an unresolved promise records its continuation, which runs when the
/// promise is resolved. Waiting for a promise nothing will resolve is reported, not hung.
/// </summary>
public sealed class TaskObject : LeanObject
{
    public Value? Result;
    internal List<Action<Value>>? Continuations;
    public bool Canceled;

    public override int ObjTag => 252; // LeanTask

    internal void Resolve(Value v)
    {
        if (Result is not null)
        {
            return;
        }
        Result = v;
        List<Action<Value>>? ks = Continuations;
        Continuations = null;
        if (ks is not null)
        {
            foreach (Action<Value> k in ks)
            {
                k(v);
            }
        }
    }

    internal void OnResolved(Action<Value> k)
    {
        if (Result is { } r)
        {
            k(r);
        }
        else
        {
            (Continuations ??= []).Add(k);
        }
    }
}
