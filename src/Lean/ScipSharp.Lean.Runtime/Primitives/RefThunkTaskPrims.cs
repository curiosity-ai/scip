namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>ST.Ref</c>/<c>IO.Ref</c>, <c>Thunk</c>, and tasks/promises on the deterministic scheduler of <see cref="TaskObject"/>.
/// <c>BaseIO</c> primitives take the world token (dropped as erased by the interpreter when typed <c>Void</c>? no: it is
/// passed as <c>lean_box(0)</c>) and return their value directly.
/// </summary>
internal static class RefThunkTaskPrims
{
    // ---- refs

    [LeanExtern("lean_st_mk_ref")]
    private static Value MkRef(ReadOnlySpan<Value> a) => Value.Of(new RefObject(a[0]));

    [LeanExtern("lean_st_ref_get")]
    private static Value RefGet(ReadOnlySpan<Value> a)
    {
        Value v = a[0].As<RefObject>().Value;
        Rc.Inc(v);
        return v;
    }

    [LeanExtern("lean_st_ref_put")]
    private static Value RefPut(ReadOnlySpan<Value> a)
    {
        RefObject r = a[0].As<RefObject>();
        Rc.Dec(r.Value);
        r.Value = a[1];
        return Value.Unit;
    }

    [LeanExtern("lean_st_ref_swap")]
    private static Value RefSwap(ReadOnlySpan<Value> a)
    {
        RefObject r = a[0].As<RefObject>();
        Value old = r.Value;
        r.Value = a[1];
        return old;
    }

    /// <summary><c>ST.Ref.take</c>: the value, leaving a placeholder so the caller holds the only reference (for in-place updates).</summary>
    [LeanExtern("lean_st_ref_take")]
    private static Value RefTake(ReadOnlySpan<Value> a)
    {
        RefObject r = a[0].As<RefObject>();
        Value old = r.Value;
        r.Value = Value.Box(0);
        return old;
    }

    [LeanExtern("lean_st_ref_ptr_eq")]
    private static Value RefPtrEq(ReadOnlySpan<Value> a) => Value.Bool(ReferenceEquals(a[0].As<RefObject>().Value.Obj, a[1].As<RefObject>().Value.Obj) && a[0].As<RefObject>().Value.Bits == a[1].As<RefObject>().Value.Bits);

    // ---- thunks

    [LeanExtern("lean_mk_thunk")]
    private static Value MkThunk(ReadOnlySpan<Value> a) => Value.Of(new ThunkObject(a[0]));

    [LeanExtern("lean_thunk_pure")]
    private static Value ThunkPure(ReadOnlySpan<Value> a) => Value.Of(new ThunkObject(Value.Box(0)) { Result = a[0] });

    /// <summary><c>Thunk.get</c>: evaluate once (the closure is applied to <c>Unit</c>), then the cached value.</summary>
    [LeanExtern("lean_thunk_get_own")]
    [LeanExtern("lean_thunk_get")]
    private static Value ThunkGet(ReadOnlySpan<Value> a)
    {
        ThunkObject t = a[0].As<ThunkObject>();
        if (t.Result is not { } r)
        {
            Value c = t.Closure;
            t.Closure = Value.Box(0);
            r = Host.ApplyClosure(c, Value.Unit);
            if (t.Rc == 0)
            {
                Rc.MarkPersistent(r);
            }
            t.Result = r;
        }
        Rc.Inc(r);
        return r;
    }

    // ---- tasks (deterministic: run when spawned)

    private static Value Resolved(Value v)
    {
        var t = new TaskObject();
        t.Resolve(v);
        return Value.Of(t);
    }

    // ---- tasks: a cooperative scheduler (see TaskScheduler)

    [LeanExtern("lean_task_pure")]
    private static Value TaskPure(ReadOnlySpan<Value> a) => Resolved(a[0]);

    /// <summary><c>Task.spawn fn prio</c>: queued; runs when waited for or when the scheduler drains.</summary>
    [LeanExtern("lean_task_spawn")]
    private static Value TaskSpawn(ReadOnlySpan<Value> a)
    {
        Value fn = a[0];
        var t = new TaskObject { Kind = "spawn" };
        TaskScheduler.Enqueue(t, () => Host.ApplyClosure(fn, Value.Unit));
        return Value.Of(t);
    }

    [LeanExtern("lean_task_get_own")]
    [LeanExtern("lean_task_get")]
    private static Value TaskGet(ReadOnlySpan<Value> a)
    {
        Value r = TaskScheduler.Wait(a[0].As<TaskObject>());
        Rc.Inc(r);
        return r;
    }

    /// <summary><c>Task.map f t prio sync</c>: <c>f</c> applied to the result, queued once there is one.</summary>
    [LeanExtern("lean_task_map")]
    private static Value TaskMap(ReadOnlySpan<Value> a)
    {
        Value f = a[0];
        TaskObject src = a[1].As<TaskObject>();
        var result = new TaskObject { Upstream = [src], Kind = "map" };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            TaskScheduler.Enqueue(result, () => Host.ApplyClosure(f, v));
        });
        return Value.Of(result);
    }

    /// <summary><c>Task.bind t f prio sync</c>: the task <c>f</c> returns for the result.</summary>
    [LeanExtern("lean_task_bind")]
    private static Value TaskBind(ReadOnlySpan<Value> a) => Bind(a[0].As<TaskObject>(), a[1], io: false);

    private static Value Bind(TaskObject src, Value f, bool io)
    {
        var result = new TaskObject { Upstream = [src], Kind = io ? "io-bind" : "bind" };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            // the job only starts the inner task; the result follows it without anything waiting
            TaskScheduler.EnqueueAction(result, () =>
            {
                TaskObject inner = (io ? Host.ApplyClosure(f, v, Value.Box(0)) : Host.ApplyClosure(f, v)).As<TaskObject>();
                result.Upstream!.Add(inner);
                inner.OnResolved(result.Resolve);
            });
        });
        return Value.Of(result);
    }

    /// <summary><c>BaseIO.asTask act prio</c>: queued; the task's value is the action's result (an <c>Except</c> for <c>EIO</c>).</summary>
    [LeanExtern("lean_io_as_task")]
    private static Value AsTask(ReadOnlySpan<Value> a)
    {
        Value act = a[0];
        var t = new TaskObject { Kind = "asTask" };
        TaskScheduler.Enqueue(t, () => Host.ApplyClosure(act, Value.Box(0)));
        return Value.Of(t);
    }

    [LeanExtern("lean_io_map_task")]
    private static Value IoMapTask(ReadOnlySpan<Value> a)
    {
        Value f = a[0];
        TaskObject src = a[1].As<TaskObject>();
        var result = new TaskObject { Upstream = [src], Kind = "io-map" };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            TaskScheduler.Enqueue(result, () => Host.ApplyClosure(f, v, Value.Box(0)));
        });
        return Value.Of(result);
    }

    [LeanExtern("lean_io_bind_task")]
    private static Value IoBindTask(ReadOnlySpan<Value> a) => Bind(a[0].As<TaskObject>(), a[1], io: true);

    [LeanExtern("lean_io_wait")]
    private static Value Wait(ReadOnlySpan<Value> a) => TaskGet(a);

    /// <summary><c>IO.waitAny</c>: the first of the tasks to finish; work is run until one has.</summary>
    [LeanExtern("lean_io_wait_any")]
    private static Value WaitAny(ReadOnlySpan<Value> a)
    {
        var tasks = Primitives.Lists.Items(a[0]).Select(t => t.As<TaskObject>()).ToList();
        Value r = TaskScheduler.WaitAny(tasks);
        Rc.Inc(r);
        return r;
    }

    [LeanExtern("lean_io_promise_new")]
    private static Value PromiseNew(ReadOnlySpan<Value> a) => Value.Of(new PromiseObject { Kind = s_debugTasks ? "promise@" + Host.DescribeStack() : "promise" });

    private static readonly bool s_debugTasks = System.Environment.GetEnvironmentVariable("SCIP_DEBUG_TASKS") is not null;

    [LeanExtern("lean_io_promise_resolve")]
    private static Value PromiseResolve(ReadOnlySpan<Value> a)
    {
        a[1].As<TaskObject>().Resolve(a[0]);
        return Value.Unit;
    }

    /// <summary><c>IO.Promise.result?</c>: a task holding <c>some v</c> once resolved (<c>none</c> if dropped unresolved).</summary>
    [LeanExtern("lean_io_promise_result_opt")]
    private static Value PromiseResultOpt(ReadOnlySpan<Value> a)
    {
        TaskObject p = a[0].As<TaskObject>();
        var result = new TaskObject { Promise = new WeakReference<TaskObject>(p), Kind = "result?" };
        p.OnResolved(v =>
        {
            Rc.Inc(v);
            result.Resolve(Value.Of(new CtorObject(1, [v])));
        });
        p.OnDropped(() => result.Resolve(Value.Box(0))); // none
        return Value.Of(result);
    }

    [LeanExtern("lean_io_cancel")]
    private static Value Cancel(ReadOnlySpan<Value> a)
    {
        a[0].As<TaskObject>().Canceled = true;
        return Value.Unit;
    }

    [LeanExtern("lean_io_check_canceled")]
    private static Value CheckCanceled(ReadOnlySpan<Value> a) => Value.Bool(false);

    /// <summary><c>IO.getTaskState</c>: waiting (0), running (1) or finished (2).</summary>
    [LeanExtern("lean_io_get_task_state")]
    private static Value TaskState(ReadOnlySpan<Value> a) => Value.Box(a[0].As<TaskObject>() switch
    {
        { Result: not null } => 2UL,
        { Running: true } => 1UL,
        _ => 0UL,
    });

    [LeanExtern("lean_io_get_tid")]
    private static Value Tid(ReadOnlySpan<Value> a) => Value.Box((ulong)Environment.CurrentManagedThreadId);
}

/// <summary>
/// The deterministic task manager: green threads. Spawned work (<c>Task.spawn</c>, <c>BaseIO.asTask</c>, continuations of
/// <c>map</c>/<c>bind</c> once their input is there) is queued. Each job runs on a thread of its own, but only one thread
/// runs at a time: control passes only when the running thread waits for an unfinished task or finishes, so the
/// interleaving is deterministic and the interpreter needs no locks. A wait first runs the waited-for task's own job in
/// place when it has not started; otherwise the waiting thread blocks and control goes to a thread whose task has finished,
/// else to the next queued job. Only when every thread is blocked and nothing is queued are the promises they wait for
/// dropped (as Lean does when a promise is freed unresolved, see <see cref="TaskObject.Drop"/>); if that unblocks
/// nothing, the earliest waiter gets a deadlock error. <see cref="Drain"/> runs everything queued.
/// </summary>
public static class TaskScheduler
{
    private sealed class Waiter(TaskObject task) : IDisposable
    {
        public readonly TaskObject Task = task;
        public readonly SemaphoreSlim Resume = new(0);
        public Exception? Error;
        public bool Abandoned;

        public void Dispose() => Resume.Dispose();
    }

    private static readonly object s_lock = new();
    private static readonly Queue<TaskObject> s_queue = new();
    private static readonly List<Waiter> s_blocked = [];
    private static System.Runtime.ExceptionServices.ExceptionDispatchInfo? s_fault;

    /// <summary>Unwinds a thread whose run was abandoned by <see cref="Reset"/>; never recorded as a fault.</summary>
    private sealed class AbandonedException() : Exception("the run this task belonged to was abandoned");

    private static int s_generation;

    /// <summary>
    /// Forget a run that ended in an error (as a crashed process would take its threads with it): queued jobs are
    /// dropped, threads still blocked are woken to unwind without running anything more, and a pending fault is cleared,
    /// so the next run starts clean.
    /// </summary>
    public static void Reset()
    {
        List<Waiter> abandoned;
        lock (s_lock)
        {
            s_generation++;
            s_queue.Clear();
            abandoned = [.. s_blocked];
            s_blocked.Clear();
            s_fault = null;
        }
        foreach (Waiter w in abandoned)
        {
            w.Abandoned = true;
            w.Resume.Release();
        }
    }

    /// <summary>Rethrow (once) the first runtime error a task raised.</summary>
    private static void ThrowFault()
    {
        if (s_fault is { } f)
        {
            s_fault = null;
            f.Throw();
        }
    }

    /// <summary>Stack size of a job's thread (interpreted Lean recurses deeply).</summary>
    public static int ThreadStackSize { get; set; } = 256 << 20;

    internal static void Enqueue(TaskObject t, Func<Value> job) => EnqueueAction(t, () => t.Resolve(job()));

    /// <summary>Queue work that resolves <paramref name="t"/> itself (now or later).</summary>
    internal static void EnqueueAction(TaskObject t, Action job)
    {
        lock (s_lock)
        {
            t.Job = job;
            s_queue.Enqueue(t);
        }
    }

    /// <summary>Run a task's job on the current thread (it has the baton).</summary>
    private static void RunInline(TaskObject t)
    {
        Action job;
        lock (s_lock)
        {
            if (t.Job is null || t.Running)
            {
                return;
            }
            job = t.Job;
            t.Job = null;
            t.Running = true;
        }
        try
        {
            job();
        }
        catch (AbandonedException)
        {
        }
        catch (Exception e)
        {
            // a runtime error inside a task (not a Lean exception, which a task returns as a value): it ends the run, and is
            // rethrown, with its Lean stack, to whoever waits next
            t.Fault = e;
            s_fault ??= System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e);
        }
        finally
        {
            t.Running = false;
        }
    }

    /// <summary>The value of <paramref name="t"/>; the current thread yields until it has one.</summary>
    public static Value Wait(TaskObject t)
    {
        if (t.Result is null)
        {
            RunInline(t);
        }
        if (t.Result is null)
        {
            using var w = new Waiter(t);
            lock (s_lock)
            {
                s_blocked.Add(w);
            }
            HandOff(exclude: w);
            w.Resume.Wait();
            if (w.Abandoned)
            {
                throw new AbandonedException();
            }
            ThrowFault();
            if (w.Error is { } e)
            {
                throw e;
            }
        }
        ThrowFault();
        return t.Result!.Value;
    }

    internal static Value WaitAny(List<TaskObject> tasks)
    {
        while (true)
        {
            if (tasks.FirstOrDefault(t => t.Result is not null) is { } done)
            {
                return Wait(done);
            }
            // run one of them (or what it waits for) and look again
            Wait(tasks.FirstOrDefault(t => t.Job is not null && !t.Running) ?? tasks[0]);
        }
    }

    /// <summary>
    /// Give the baton away (the caller is about to block or exit): to a blocked thread whose task has finished, else to a
    /// new thread for the next queued job; failing both, drop the promises blocked threads wait for and look again; when
    /// even that frees nothing, wake the earliest waiter with a deadlock error.
    /// </summary>
    private static void HandOff(Waiter? exclude)
    {
        while (true)
        {
            Waiter? ready;
            TaskObject? next = null;
            lock (s_lock)
            {
                ready = s_blocked.FirstOrDefault(w => w != exclude && (w.Task.Result is not null || s_fault is not null))
                    ?? (exclude is not null && (exclude.Task.Result is not null || s_fault is not null) ? exclude : null);
                if (ready is not null)
                {
                    s_blocked.Remove(ready);
                }
                else
                {
                    while (s_queue.Count > 0)
                    {
                        TaskObject q = s_queue.Dequeue();
                        if (q.Job is not null && !q.Running)
                        {
                            next = q;
                            break;
                        }
                    }
                }
            }
            if (ready is not null)
            {
                ready.Resume.Release();
                return;
            }
            if (next is not null)
            {
                TaskObject job = next;
                int generation = s_generation;
                var thread = new Thread(() =>
                {
                    RunInline(job);
                    if (generation == s_generation)
                    {
                        HandOff(exclude: null);
                    }
                }, ThreadStackSize) { IsBackground = true, Name = "lean task" };
                thread.Start();
                return;
            }
            // every thread is blocked and nothing is queued: promises nothing references any more are dropped (as Lean
            // frees them), which may resolve tasks and queue continuations
            if (DropUnreachablePromises())
            {
                continue;
            }
            List<Waiter> blocked;
            lock (s_lock)
            {
                blocked = [.. s_blocked];
            }
            if (System.Environment.GetEnvironmentVariable("SCIP_DEBUG_TASKS") is not null)
            {
                Console.Error.WriteLine($"[tasks] all {blocked.Count} threads blocked, nothing queued:");
                foreach (Waiter w in blocked)
                {
                    Console.Error.WriteLine("[tasks]   waits for " + Describe(w.Task));
                }
            }
            bool dropped = false;
            foreach (Waiter w in blocked)
            {
                dropped |= w.Task.DropBlockingPromises();
            }
            if (dropped)
            {
                continue; // dropping resolves tasks and may queue continuations
            }
            Waiter? first;
            lock (s_lock)
            {
                first = s_blocked.FirstOrDefault();
                if (first is not null)
                {
                    s_blocked.Remove(first);
                }
            }
            if (first is not null)
            {
                first.Error = new InvalidOperationException("deadlock: waiting for a task that nothing can finish (deterministic scheduler): " + Describe(first.Task));
                first.Resume.Release();
            }
            return;
        }
    }

    /// <summary>Collect garbage and drop the promises found unreachable; whether there were any.</summary>
    public static int Collections;
    public static System.Diagnostics.Stopwatch CollectionTime = new();

    private static bool DropUnreachablePromises()
    {
        Collections++;
        CollectionTime.Start();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        bool any = false;
        while (PromiseObject.Unreachable.TryDequeue(out PromiseObject? p))
        {
            if (p.Result is null && !p.Dropped)
            {
                p.Dropped = true;
                p.Drop();
                any = true;
            }
        }
        CollectionTime.Stop();
        return any;
    }

    /// <summary>Run every queued job (and what they queue) to the end, as a process would before exiting.</summary>
    public static void Drain()
    {
        ThrowFault();
        while (true)
        {
            TaskObject? next = null;
            lock (s_lock)
            {
                while (s_queue.Count > 0 && next is null)
                {
                    TaskObject q = s_queue.Dequeue();
                    if (q.Job is not null && !q.Running)
                    {
                        next = q;
                    }
                }
                if (next is null && s_blocked.Count > 0)
                {
                    next = s_blocked[0].Task; // wait alongside a blocked thread until it can finish
                }
            }
            if (next is null)
            {
                return;
            }
            try
            {
                Wait(next);
            }
            catch (InvalidOperationException) when (s_fault is null)
            {
                // a job that cannot finish: nothing waits for it
            }
        }
    }

    /// <summary>What a stuck task waits for (for the deadlock message).</summary>
    private static string Describe(TaskObject t)
    {
        var seen = new HashSet<TaskObject>(ReferenceEqualityComparer.Instance);
        var todo = new Stack<TaskObject>();
        todo.Push(t);
        var kinds = new List<string>();
        while (todo.Count > 0)
        {
            TaskObject u = todo.Pop();
            if (u.Result is not null || !seen.Add(u))
            {
                continue;
            }
            kinds.Add($"{u.Kind}#{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(u) % 10000}{(u.Job is null ? "" : "+job")}{(u.Running ? "+running" : "")}{(u.Fault is null ? "" : "+fault")}");
            foreach (TaskObject v in u.Upstream ?? [])
            {
                todo.Push(v);
            }
        }
        return string.Join(", ", kinds);
    }
}

/// <summary>Reading Lean lists from C#.</summary>
internal static class Lists
{
    public static IEnumerable<Value> Items(Value l)
    {
        for (; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            yield return cons.Objs[0];
        }
    }
}
