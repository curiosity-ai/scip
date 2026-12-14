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

    /// <summary>Diagnostic output of the primitives, as the active interpreter's session asked for.</summary>
    public static RuntimeDiagnostics Diagnostics { get; set; } = RuntimeDiagnostics.None;

    /// <summary>The Lean call stack of the current thread, for diagnostics (empty unless the interpreter tracks frames).</summary>
    public static Func<string> DescribeStack { get; set; } = () => "";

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
/// An <c>IO.Promise</c>. Lean resolves a promise that is freed unresolved: its <c>result?</c> becomes <c>none</c> (and
/// <c>resultD</c> its default). Here a promise is "freed" when the .NET GC finds it unreachable: the finalizer hands it
/// to the scheduler, which drops it on the running thread when it next finds every thread blocked.
/// </summary>
public sealed class PromiseObject : TaskObject
{
    internal static readonly System.Collections.Concurrent.ConcurrentQueue<PromiseObject> Unreachable = new();

    public PromiseObject() => IsPromise = true;

    ~PromiseObject()
    {
        if (Result is null && !Dropped)
        {
            Unreachable.Enqueue(this);
        }
    }
}

/// <summary>
/// <c>Task α</c> and <c>IO.Promise α</c>. Tasks are run by a deterministic, single-threaded scheduler: a spawned task runs
/// at once on the spawning thread; a task waiting on an unresolved promise records its continuation, which runs when the
/// promise is resolved. Waiting for a promise nothing will resolve is reported, not hung.
/// </summary>
public class TaskObject : LeanObject
{
    public Value? Result;
    internal List<Action<Value>>? Continuations;
    public bool Canceled;

    /// <summary>Queued work that computes this task's value (see <see cref="Primitives.TaskScheduler"/>).</summary>
    internal Action? Job;

    /// <summary>How the task was made (diagnostics).</summary>
    internal string Kind = "task";

    /// <summary>The job is running (a wait inside it on itself would be a cycle).</summary>
    public bool Running;

    /// <summary>The job threw (a runtime error, not a Lean exception): waiting for the task rethrows it.</summary>
    public Exception? Fault;

    /// <summary>A promise (<c>IO.Promise.new</c>): resolved by <c>IO.Promise.resolve</c>, or dropped (see <see cref="Drop"/>).</summary>
    public bool IsPromise;

    /// <summary>The tasks this one waits for (what it was mapped or bound from), to find the promises a wait depends on.</summary>
    internal List<TaskObject>? Upstream;

    /// <summary>
    /// The promise this task (<c>result?</c>) reports on, held weakly: as in Lean, where a promise's result task does not
    /// keep the promise alive, so a promise nothing else references can be found to be dropped (<see cref="PromiseObject"/>).
    /// </summary>
    internal WeakReference<TaskObject>? Promise;

    private List<Action>? _onDrop;

    internal void OnDropped(Action k) => (_onDrop ??= []).Add(k);

    /// <summary>
    /// The promise will never be resolved: as when a Lean promise is freed unresolved, <c>result?</c> becomes <c>none</c>.
    /// On the sequential scheduler a promise is found to be dropped when something waits for it unresolved: every spawned
    /// task has already run, so nothing else could resolve it (where Lean would not hang, the promise had been freed).
    /// </summary>
    internal void Drop()
    {
        List<Action>? ks = _onDrop;
        _onDrop = null;
        if (ks is not null && Result is null)
        {
            foreach (Action k in ks)
            {
                k();
            }
        }
    }

    /// <summary>Drop every unresolved promise this task (transitively) waits for; whether there was any.</summary>
    internal bool DropBlockingPromises()
    {
        var seen = new HashSet<TaskObject>(ReferenceEqualityComparer.Instance);
        var todo = new Stack<TaskObject>();
        todo.Push(this);
        var promises = new List<TaskObject>();
        while (todo.Count > 0)
        {
            TaskObject t = todo.Pop();
            if (t.Result is not null || !seen.Add(t))
            {
                continue;
            }
            if (t.IsPromise && !t.Dropped)
            {
                promises.Add(t);
            }
            foreach (TaskObject u in t.Upstream ?? [])
            {
                todo.Push(u);
            }
            if (t.Promise is not null && t.Promise.TryGetTarget(out TaskObject? pr))
            {
                todo.Push(pr);
            }
        }
        foreach (TaskObject p in promises)
        {
            p.Drop();
            p.Dropped = true;
        }
        return promises.Count > 0;
    }

    /// <summary>The promise was found to be dropped (it will not be dropped twice).</summary>
    internal bool Dropped;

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
