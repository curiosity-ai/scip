namespace ScipSharp.Lean.Runtime;

/// <summary>Reference counting as the IR's <c>inc</c>/<c>dec</c>/<c>isShared</c> and the primitives need it.</summary>
public static class Rc
{
    public static void Inc(Value v, int n = 1)
    {
        if (v.Obj is { } o && o.Rc > 0)
        {
            o.Rc += n;
        }
    }

    /// <summary>
    /// Drops one reference. Reaching zero frees nothing (the GC does) except an external object's resource (a file
    /// handle is closed then, as <c>lean_dec_ref</c> runs its finalizer); counts never under-approximate, so the object is dead.
    /// </summary>
    public static void Dec(Value v)
    {
        if (v.Obj is { } o && o.Rc > 0)
        {
            o.Rc--;
            if (o.Rc == 0 && o is ExternalObject { Payload: IDisposable d })
            {
                d.Dispose();
            }
        }
    }

    /// <summary><c>lean_is_exclusive</c>: one owner, so it may be updated in place.</summary>
    public static bool IsExclusive(Value v) => v.Obj is { Rc: 1 };

    /// <summary><c>lean_is_shared</c> as the IR's <c>isShared</c> uses it; scalars and persistent objects count as shared.</summary>
    public static bool IsShared(Value v) => v.Obj is not { Rc: 1 };

    /// <summary><c>lean_mark_persistent</c>: the object and everything reachable from it become persistent (never exclusive).</summary>
    public static void MarkPersistent(Value v)
    {
        var stack = new Stack<LeanObject>();
        if (v.Obj is { } root)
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
                        if (f.Obj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ClosureObject cl:
                    foreach (Value f in cl.Fixed)
                    {
                        if (f.Obj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ArrayObject a:
                    foreach (Value f in a.Items)
                    {
                        if (f.Obj is { } x)
                        {
                            stack.Push(x);
                        }
                    }
                    break;
                case ThunkObject t:
                    if (t.Closure.Obj is { } tc)
                    {
                        stack.Push(tc);
                    }
                    if (t.Result is { Obj: { } tr })
                    {
                        stack.Push(tr);
                    }
                    break;
                case RefObject r when r.Value.Obj is { } rv:
                    stack.Push(rv);
                    break;
            }
        }
    }
}
