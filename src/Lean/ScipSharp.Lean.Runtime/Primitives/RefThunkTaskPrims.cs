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

    [LeanExtern("lean_task_pure")]
    private static Value TaskPure(ReadOnlySpan<Value> a) => Resolved(a[0]);

    /// <summary><c>Task.spawn fn prio</c>: runs <c>fn ()</c> now.</summary>
    [LeanExtern("lean_task_spawn")]
    private static Value TaskSpawn(ReadOnlySpan<Value> a) => Resolved(Host.ApplyClosure(a[0], Value.Unit));

    [LeanExtern("lean_task_get_own")]
    [LeanExtern("lean_task_get")]
    private static Value TaskGet(ReadOnlySpan<Value> a)
    {
        TaskObject t = a[0].As<TaskObject>();
        if (t.Result is null)
        {
            t.DropBlockingPromises();
        }
        Value r = t.Result ?? throw new InvalidOperationException("Task.get on a task that can never finish: it waits for a promise nothing has resolved (deterministic scheduler)");
        Rc.Inc(r);
        return r;
    }

    /// <summary><c>Task.map f t prio sync</c>: <c>f</c> applied to the result, when there is one.</summary>
    [LeanExtern("lean_task_map")]
    private static Value TaskMap(ReadOnlySpan<Value> a)
    {
        Value f = a[0];
        TaskObject src = a[1].As<TaskObject>();
        var result = new TaskObject { Upstream = [src] };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            result.Resolve(Host.ApplyClosure(f, v));
        });
        return Value.Of(result);
    }

    /// <summary><c>Task.bind t f prio sync</c>: the task <c>f</c> returns for the result.</summary>
    [LeanExtern("lean_task_bind")]
    private static Value TaskBind(ReadOnlySpan<Value> a)
    {
        TaskObject src = a[0].As<TaskObject>();
        Value f = a[1];
        var result = new TaskObject { Upstream = [src] };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            TaskObject inner = Host.ApplyClosure(f, v).As<TaskObject>();
            result.Upstream.Add(inner);
            inner.OnResolved(result.Resolve);
        });
        return Value.Of(result);
    }

    /// <summary><c>BaseIO.asTask act prio</c>: runs the action now; the task's value is its result (an <c>Except</c> for <c>EIO</c>).</summary>
    [LeanExtern("lean_io_as_task")]
    private static Value AsTask(ReadOnlySpan<Value> a) => Resolved(Host.ApplyClosure(a[0], Value.Box(0)));

    [LeanExtern("lean_io_map_task")]
    private static Value IoMapTask(ReadOnlySpan<Value> a)
    {
        Value f = a[0];
        TaskObject src = a[1].As<TaskObject>();
        var result = new TaskObject { Upstream = [src] };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            result.Resolve(Host.ApplyClosure(f, v, Value.Box(0)));
        });
        return Value.Of(result);
    }

    [LeanExtern("lean_io_bind_task")]
    private static Value IoBindTask(ReadOnlySpan<Value> a)
    {
        TaskObject src = a[0].As<TaskObject>();
        Value f = a[1];
        var result = new TaskObject { Upstream = [src] };
        src.OnResolved(v =>
        {
            Rc.Inc(v);
            TaskObject inner = Host.ApplyClosure(f, v, Value.Box(0)).As<TaskObject>();
            result.Upstream.Add(inner);
            inner.OnResolved(result.Resolve);
        });
        return Value.Of(result);
    }

    [LeanExtern("lean_io_wait")]
    private static Value Wait(ReadOnlySpan<Value> a) => TaskGet(a);

    [LeanExtern("lean_io_wait_any")]
    private static Value WaitAny(ReadOnlySpan<Value> a)
    {
        var tasks = Primitives.Lists.Items(a[0]).Select(t => t.As<TaskObject>()).ToList();
        if (tasks.All(t => t.Result is null))
        {
            tasks.ForEach(t => t.DropBlockingPromises());
        }
        foreach (Value t in Primitives.Lists.Items(a[0]))
        {
            if (t.As<TaskObject>().Result is { } r)
            {
                Rc.Inc(r);
                return r;
            }
        }
        throw new InvalidOperationException("IO.waitAny: no task can finish (deterministic scheduler)");
    }

    [LeanExtern("lean_io_promise_new")]
    private static Value PromiseNew(ReadOnlySpan<Value> a) => Value.Of(new TaskObject { IsPromise = true });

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
        var result = new TaskObject { Upstream = [p] };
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
    private static Value TaskState(ReadOnlySpan<Value> a) => Value.Box(a[0].As<TaskObject>().Result is null ? 0UL : 2UL);

    [LeanExtern("lean_io_get_tid")]
    private static Value Tid(ReadOnlySpan<Value> a) => Value.Box((ulong)Environment.CurrentManagedThreadId);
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
