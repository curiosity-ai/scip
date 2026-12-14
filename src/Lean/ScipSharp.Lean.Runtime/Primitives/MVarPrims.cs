using System.Runtime.CompilerServices;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>instantiateLevelMVars</c>/<c>instantiateExprMVars</c> (library/instantiate_mvars.cpp): substitute assigned
/// metavariables in a level or expression, recursively, compressing assignment chains as it goes (an assignment whose
/// value had assigned metavariables is replaced by the instantiated value), and beta-reducing a metavariable applied to
/// arguments once it is assigned a function. Delayed assignments (<c>?m #[x, y] := ?pending</c>) are applied when the
/// pending metavariable's value has no metavariables left and enough arguments are present. The metavariable context
/// is read and updated through Lean's own exported functions (<c>lean_get_mvar_assignment</c>, <c>lean_assign_mvar</c>, …).
/// Both return <c>(mctx, result)</c>.
/// </summary>
internal static class MVarPrims
{
    [LeanExtern("lean_instantiate_level_mvars")]
    private static Value InstantiateLevel(ReadOnlySpan<Value> a)
    {
        var fn = new Instantiator(a[0]);
        Value r = fn.Level(a[1]);
        Rc.Inc(r);
        Rc.Dec(a[1]);
        return Value.Of(new CtorObject(0, [fn.MCtx, r]));
    }

    [LeanExtern("lean_instantiate_expr_mvars")]
    private static Value InstantiateExpr(ReadOnlySpan<Value> a)
    {
        var fn = new Instantiator(a[0]);
        Value r = fn.Expr(a[1]);
        Rc.Inc(r);
        Rc.Dec(a[1]);
        return Value.Of(new CtorObject(0, [fn.MCtx, r]));
    }

    private sealed class Instantiator(Value mctx)
    {
        private readonly Dictionary<object, Value> _levels = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<object, Value> _exprs = new(ReferenceEqualityComparer.Instance);

        public Value MCtx { get; private set; } = mctx;

        private static Value? Some(Value opt) => opt.Obj is CtorObject { Tag: 1 } s ? s.Objs[0] : null;

        private Value Get(string fn, Value id)
        {
            Rc.Inc(MCtx);
            Rc.Inc(id);
            return Host.CallLean(fn, MCtx, id);
        }

        private void Assign(string fn, Value id, Value val)
        {
            Rc.Inc(id);
            Rc.Inc(val);
            MCtx = Host.CallLean(fn, MCtx, id, val);
        }

        // ------------------------------------------------------------------ levels

        public Value Level(Value l)
        {
            if (!Exprs.LevelHasMVar(l))
            {
                return l;
            }
            var c = l.As<CtorObject>();
            if (_levels.TryGetValue(c, out Value done))
            {
                return done;
            }
            Value r;
            switch (c.Tag)
            {
                case Exprs.LSucc:
                    {
                        Value u = Level(c.Objs[0]);
                        r = Same(u, c.Objs[0]) ? l : Exprs.LevelSucc(u);
                        break;
                    }
                case Exprs.LMax or Exprs.LIMax:
                    {
                        Value u = Level(c.Objs[0]), v = Level(c.Objs[1]);
                        // C++ update_max: rebuilt through mk_max / mk_imax, which simplify (imax u (succ v) is max u (succ v)).
                        r = Same(u, c.Objs[0]) && Same(v, c.Objs[1]) ? l : c.Tag == Exprs.LMax ? Exprs.LevelMkMax(u, v) : Exprs.LevelMkIMax(u, v);
                        break;
                    }
                case Exprs.LMVar:
                    {
                        Value id = c.Objs[0];
                        if (Some(Get("Lean.getLevelMVarAssignmentExp", id)) is not { } val)
                        {
                            r = l;
                            break;
                        }
                        if (!Exprs.LevelHasMVar(val))
                        {
                            r = val;
                            break;
                        }
                        r = Level(val);
                        if (!Same(r, val))
                        {
                            Assign("Lean.assignLevelMVarExp", id, r);
                        }
                        break;
                    }
                default:
                    r = l;
                    break;
            }
            _levels[c] = r;
            return r;
        }

        // ------------------------------------------------------------------ expressions

        public Value Expr(Value e)
        {
            if (!Exprs.HasMVar(e))
            {
                return e;
            }
            var c = e.As<CtorObject>();
            if (_exprs.TryGetValue(c, out Value done))
            {
                return done;
            }
            RuntimeHelpers.EnsureSufficientExecutionStack();
            Value r;
            switch (c.Tag)
            {
                case ExprPrims.Sort:
                    {
                        Value u = Level(c.Objs[0]);
                        r = Same(u, c.Objs[0]) ? e : Exprs.Sort(u);
                        break;
                    }
                case ExprPrims.Const:
                    {
                        Value ls = Levels(c.Objs[1]);
                        r = Same(ls, c.Objs[1]) ? e : Exprs.Const(c.Objs[0], ls);
                        break;
                    }
                case ExprPrims.MVar:
                    r = MVar(e);
                    break;
                case ExprPrims.App:
                    r = App(e);
                    break;
                default:
                    {
                        Value[] kids = Exprs.Children(e);
                        for (int i = 0; i < kids.Length; i++)
                        {
                            kids[i] = Expr(kids[i]);
                        }
                        r = Exprs.Update(e, kids);
                        break;
                    }
            }
            _exprs[c] = r;
            return r;
        }

        private Value Levels(Value list)
        {
            if (list.Obj is not CtorObject cons)
            {
                return list;
            }
            Value head = Level(cons.Objs[0]), tail = Levels(cons.Objs[1]);
            return Same(head, cons.Objs[0]) && Same(tail, cons.Objs[1]) ? list : Value.Of(new CtorObject(1, [head, tail]));
        }

        /// <summary>An assigned metavariable becomes its instantiated value (and the assignment is updated if that changed it).</summary>
        private Value MVar(Value e)
        {
            Value id = Exprs.Field(e, 0);
            if (Some(Get("Lean.MetavarContext.getExprAssignmentExp", id)) is not { } val)
            {
                return e;
            }
            if (!Exprs.HasMVar(val))
            {
                return val;
            }
            Value r = Expr(val);
            if (!Same(r, val))
            {
                Assign("Lean.assignExp", id, r);
            }
            return r;
        }

        private Value App(Value e)
        {
            // the spine: e = f a₁ … aₙ, nodes[i] = f a₁ … aᵢ
            var nodes = new List<Value>();
            Value f = e;
            while (Exprs.Kind(f) == ExprPrims.App)
            {
                nodes.Add(f);
                f = Exprs.Field(f, 0);
            }
            nodes.Reverse();
            Value[] args = nodes.Select(n => Exprs.Field(n, 1)).ToArray();
            if (Exprs.Kind(f) == ExprPrims.MVar)
            {
                Value id = Exprs.Field(f, 0);
                // a regular assignment takes precedence over a delayed one
                if (Some(Get("Lean.MetavarContext.getExprAssignmentExp", id)) is not null)
                {
                    Value fNew = MVar(f);
                    var rev = new Value[args.Length];
                    for (int i = 0; i < args.Length; i++)
                    {
                        rev[i] = args[args.Length - 1 - i];
                        Rc.Inc(rev[i]);
                    }
                    Rc.Inc(fNew);
                    Value beta = Host.CallLean("Lean.Expr.betaRev", fNew, Value.Of(new ArrayObject(rev, rev.Length)), Value.Bool(true), Value.Bool(false));
                    return Expr(beta);
                }
                if (Some(Get("Lean.MetavarContext.getDelayedMVarAssignmentExp", id)) is { } delayed)
                {
                    var d = delayed.As<CtorObject>(); // DelayedMetavarAssignment: [fvars, mvarIdPending]
                    ArrayObject fvars = d.Objs[0].As<ArrayObject>();
                    if (fvars.Size <= args.Length)
                    {
                        Value pending = Expr(Exprs.MVar(d.Objs[1]));
                        if (!Exprs.HasExprMVar(pending))
                        {
                            var newArgs = args.Select(Expr).ToArray();
                            Value body = ExprHelpers.Abstract(pending, fvars.Size, fvars.Items);
                            Value result = ExprHelpers.Instantiate(body, fvars.Size, i => newArgs[fvars.Size - 1 - i]);
                            int extra = newArgs.Length - fvars.Size;
                            if (extra == 0)
                            {
                                return result;
                            }
                            // apply_beta, not mk_app: the pending value may be a lambda that takes the extra arguments
                            var revExtra = new Value[extra];
                            for (int i = 0; i < extra; i++)
                            {
                                revExtra[i] = newArgs[newArgs.Length - 1 - i];
                                Rc.Inc(revExtra[i]);
                            }
                            Rc.Inc(result);
                            return Host.CallLean("Lean.Expr.betaRev", result, Value.Of(new ArrayObject(revExtra, extra)), Value.Bool(true), Value.Bool(false));
                        }
                    }
                }
                return InstArgs(e, f, nodes, args);
            }
            return InstArgs(e, Expr(f), nodes, args);
        }

        /// <summary>Instantiate the arguments and rebuild the spine on <paramref name="head"/>, keeping unchanged prefixes.</summary>
        private Value InstArgs(Value e, Value head, List<Value> nodes, Value[] args)
        {
            Value origHead = Exprs.Field(nodes[0], 0);
            Value cur = head;
            bool changed = !Same(head, origHead);
            for (int i = 0; i < args.Length; i++)
            {
                Value a = Expr(args[i]);
                if (!changed && Same(a, args[i]))
                {
                    cur = nodes[i];
                    continue;
                }
                changed = true;
                cur = Exprs.App(cur, a);
            }
            return changed ? cur : e;
        }

        private static bool Same(Value a, Value b) => ReferenceEquals(a.Obj, b.Obj) && a.Bits == b.Bits;
    }
}

/// <summary>The term traversals for C# callers (the kernel bridge, metavariable instantiation).</summary>
public static class ExprHelpers
{
    public static Value Abstract(Value e, int n, ReadOnlySpan<Value> xs) => ExprHelperPrims.AbstractCore(e, n, xs);

    public static Value Instantiate(Value e, int n, Func<int, Value> subst) => ExprHelperPrims.InstantiateCore(e, n, subst);

    public static Value Lift(Value e, int s, int d) => ExprHelperPrims.Lift(e, s, d);
}
