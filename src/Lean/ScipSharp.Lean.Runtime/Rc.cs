namespace ScipSharp.Lean.Runtime;

/// <summary>Reference counting as the IR's <c>inc</c>/<c>dec</c>/<c>isShared</c> and the primitives need it.</summary>
public static class Rc
{
    public static void Inc(Value v, int n = 1)
    {
        if (v.RawObj is { } o && o.Rc > 0)
        {
            o.Rc += n;
        }
    }

    /// <summary>
    /// Drops one reference. An object reaching zero is dead: as <c>lean_dec_ref</c> → <c>lean_del_core</c> does, each
    /// object it owns (constructor fields, closure arguments, array elements, a ref's or thunk's value) loses a reference
    /// in turn, so a field taken out of a dying structure becomes exclusive again and can be updated in place. Memory is
    /// left to the GC; an external object's resource (a file handle) is released at zero, as its finalizer would be.
    /// Counts never under-approximate, so a zero object is unreachable from Lean code.
    /// </summary>
    public static void Dec(Value v)
    {
        if (v.RawObj is { } o && o.Rc > 0 && --o.Rc == 0)
        {
            Free(o);
        }
    }

    /// <summary>A stack slot: a struct, so pushing is a plain store (an object array checks covariance on every store).</summary>
    private readonly record struct Dead(LeanObject Obj);

    [ThreadStatic] private static Stack<Dead>? t_dead;

    [ThreadStatic] private static Stack<LeanObject>? t_mark;

    private static void Free(LeanObject first)
    {
        Stack<Dead> dead = t_dead ??= new Stack<Dead>();
        int bottom = dead.Count; // Free can be re-entered from an external object's Dispose
        dead.Push(new Dead(first));
        while (dead.Count > bottom)
        {
            switch (dead.Pop().Obj)
            {
                case CtorObject c:
                    DecAll(c.Objs, c.Objs.Length, dead);
                    break;
                case ClosureObject cl:
                    DecAll(cl.Fixed, cl.Fixed.Length, dead);
                    break;
                case ArrayObject a:
                    DecAll(a.Data, a.Size, dead);
                    break;
                case RefObject r:
                    DecOne(r.Value, dead);
                    break;
                case ThunkObject t:
                    DecOne(t.Result ?? t.Closure, dead);
                    break;
                case ExternalObject { Payload: IDisposable d }:
                    d.Dispose();
                    break;
                case PromiseObject p when p.Result is null && !p.Dropped:
                    // freed unresolved: as Lean's promise finalizer does, its `result?` tasks resolve to `none` (without
                    // this, the scheduler only finds such promises by collecting garbage when every thread is blocked)
                    p.Dropped = true;
                    p.Drop();
                    break;
            }
        }
    }

    private static void DecAll(ReadOnlySpan<Value> items, int count, Stack<Dead> dead)
    {
        for (int i = 0; i < count; i++)
        {
            DecOne(items[i], dead);
        }
    }

    private static void DecOne(Value v, Stack<Dead> dead)
    {
        if (v.RawObj is { } o && o.Rc > 0 && --o.Rc == 0)
        {
            dead.Push(new Dead(o));
        }
    }

    /// <summary><c>lean_is_exclusive</c>: one owner, so it may be updated in place.</summary>
    public static bool IsExclusive(Value v) => v.RawObj is { Rc: 1 };

    /// <summary><c>lean_is_shared</c> as the IR's <c>isShared</c> uses it; scalars and persistent objects count as shared.</summary>
    public static bool IsShared(Value v) => v.RawObj is not { Rc: 1 };

    /// <summary><c>lean_mark_persistent</c>: the object and everything reachable from it become persistent (never exclusive).</summary>
    public static void MarkPersistent(Value v)
    {
        if (v.RawObj is not { Rc: not 0 })
        {
            return; // a scalar, or already persistent (so is everything it reaches)
        }
        Stack<LeanObject> stack = t_mark ??= new Stack<LeanObject>();
        stack.Clear();
        if (v.RawObj is { } root)
        {
            stack.Push(root);
        }
        while (stack.Count > 0)
        {
            LeanObject o = stack.Pop();
            if (o.Rc == 0)
            {
                continue;
            }
            o.Rc = 0;
            switch (o)
            {
                case CtorObject c:
                    foreach (Value f in c.Objs)
                    {
                        if (f.RawObj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ClosureObject cl:
                    foreach (Value f in cl.Fixed)
                    {
                        if (f.RawObj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ArrayObject a:
                    foreach (Value f in a.Items)
                    {
                        if (f.RawObj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ThunkObject t:
                    if (t.Closure.RawObj is { } tc)
                    {
                        stack.Push(tc);
                    }
                    if (t.Result is { RawObj: { } tr })
                    {
                        stack.Push(tr);
                    }
                    break;
                case RefObject r when r.Value.RawObj is { } rv:
                    stack.Push(rv);
                    break;
            }
        }
    }
}
