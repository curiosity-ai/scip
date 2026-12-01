using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Types;

/// <summary>Statements, local declarations and labels (port of <c>stmt.go</c>, <c>labels.go</c>, <c>assignments.go</c>, simplified).</summary>
internal sealed partial class Checker
{
    private void FuncBody(Signature sig, BlockStmt body, Scope scope)
    {
        var ctx = new Context { Scope = scope, Sig = sig };
        Labels(body);
        StmtList(ctx, body.List);
    }

    private void Labels(BlockStmt body)
    {
        var labels = new Dictionary<string, Label>(StringComparer.Ordinal);
        var branches = new List<BranchStmt>();
        AstWalk.Inspect(body, n =>
        {
            switch (n)
            {
                case FuncLit:
                    return false;
                case LabeledStmt ls:
                    if (ls.Label.Name != "_" && !labels.ContainsKey(ls.Label.Name))
                    {
                        var lbl = new Label(ls.Label.Pos, _pkg, ls.Label.Name);
                        labels[ls.Label.Name] = lbl;
                        RecordDef(ls.Label, lbl);
                    }

                    break;
                case BranchStmt { Label: not null } bs:
                    branches.Add(bs);
                    break;
            }

            return true;
        });
        foreach (var bs in branches)
        {
            if (labels.TryGetValue(bs.Label!.Name, out var lbl))
            {
                lbl.Used = true;
                RecordUse(bs.Label, lbl);
            }
        }
    }

    private void StmtList(Context ctx, List<Stmt> list)
    {
        foreach (var s in list)
        {
            Stmt(ctx, s);
        }
    }

    private void Stmt(Context ctx, Stmt s)
    {
        if (!StackOk())
        {
            return;
        }

        switch (s)
        {
            case EmptyStmt or BadStmt or BranchStmt:
                break;
            case DeclStmt ds:
                LocalDecl(ctx, ds.Decl);
                break;
            case LabeledStmt ls:
                Stmt(ctx, ls.Stmt);
                break;
            case ExprStmt es:
                Expr(ctx, es.X, null);
                break;
            case SendStmt ss:
                {
                    var ch = Expr(ctx, ss.Chan, null);
                    var elem = ch.Type is not null && TypeUtil.CoreType(ch.Type) is ChanT c ? c.Elem : null;
                    Expr(ctx, ss.Value, elem);
                    break;
                }

            case IncDecStmt ids:
                Expr(ctx, ids.X, null);
                break;
            case AssignStmt a:
                AssignStmtOf(ctx, a);
                break;
            case GoStmt gs:
                Expr(ctx, gs.Call, null);
                break;
            case DeferStmt dfs:
                Expr(ctx, dfs.Call, null);
                break;
            case ReturnStmt rs:
                {
                    var results = ctx.Sig?.Results;
                    if (rs.Results.Count == 1 && results is { Len: > 1 })
                    {
                        Expr(ctx, rs.Results[0], null, allowTuple: true);
                        break;
                    }

                    for (var i = 0; i < rs.Results.Count; i++)
                    {
                        Expr(ctx, rs.Results[i], results is not null && i < results.Len ? results[i].Type : null);
                    }

                    break;
                }

            case BlockStmt b:
                StmtList(ctx.With(new Scope(ctx.Scope, b.Pos, b.End, false)), b.List);
                break;
            case IfStmt ifs:
                {
                    var ictx = ctx.With(new Scope(ctx.Scope, ifs.Pos, ifs.End, false));
                    if (ifs.Init is not null)
                    {
                        Stmt(ictx, ifs.Init);
                    }

                    Expr(ictx, ifs.Cond, null);
                    Stmt(ictx, ifs.Body);
                    if (ifs.Else is not null)
                    {
                        Stmt(ictx, ifs.Else);
                    }

                    break;
                }

            case SwitchStmt sw:
                {
                    var sctx = ctx.With(new Scope(ctx.Scope, sw.Pos, sw.End, false));
                    if (sw.Init is not null)
                    {
                        Stmt(sctx, sw.Init);
                    }

                    GoType? tagType = null;
                    if (sw.Tag is not null)
                    {
                        tagType = ValueType(sctx, sw.Tag, null);
                    }

                    foreach (var cc in sw.Body.List.OfType<CaseClause>())
                    {
                        if (cc.List is not null)
                        {
                            foreach (var e in cc.List)
                            {
                                Expr(sctx, e, tagType);
                            }
                        }

                        StmtList(sctx.With(new Scope(sctx.Scope, cc.Pos, cc.End, false)), cc.Body);
                    }

                    break;
                }

            case TypeSwitchStmt ts:
                TypeSwitch(ctx, ts);
                break;
            case SelectStmt sel:
                foreach (var cc in sel.Body.List.OfType<CommClause>())
                {
                    var cctx = ctx.With(new Scope(ctx.Scope, cc.Pos, cc.End, false));
                    if (cc.Comm is not null)
                    {
                        Stmt(cctx, cc.Comm);
                    }

                    StmtList(cctx, cc.Body);
                }

                break;
            case ForStmt fs:
                {
                    var fctx = ctx.With(new Scope(ctx.Scope, fs.Pos, fs.End, false));
                    if (fs.Init is not null)
                    {
                        Stmt(fctx, fs.Init);
                    }

                    if (fs.Cond is not null)
                    {
                        Expr(fctx, fs.Cond, null);
                    }

                    if (fs.Post is not null)
                    {
                        Stmt(fctx, fs.Post);
                    }

                    Stmt(fctx, fs.Body);
                    break;
                }

            case RangeStmt rs:
                RangeStmtOf(ctx, rs);
                break;
            case CaseClause or CommClause:
                break;
        }
    }

    private void AssignStmtOf(Context ctx, AssignStmt a)
    {
        if (a.Tok == Tok.Define)
        {
            var types = RhsTypes(ctx, a.Rhs, a.Lhs.Count, null);
            var newVars = new List<(Ident Id, Var V)>();
            for (var i = 0; i < a.Lhs.Count; i++)
            {
                if (a.Lhs[i] is not Ident id)
                {
                    Expr(ctx, a.Lhs[i], null);
                    continue;
                }

                if (id.Name != "_" && ctx.Scope.Lookup(id.Name) is { } alt)
                {
                    RecordUse(id, alt);
                    continue;
                }

                var t = i < types.Count ? types[i] : Universe.Invalid;
                var v = new Var(id.Pos, _pkg, id.Name, TypeUtil.Default(t));
                RecordDef(id, v);
                newVars.Add((id, v));
            }

            foreach (var (id, v) in newVars)
            {
                if (id.Name != "_")
                {
                    v.ScopePos = a.End;
                    ctx.Scope.Insert(v);
                }
            }

            return;
        }

        if (a.Tok == Tok.Assign)
        {
            var lhsTypes = new List<GoType?>();
            foreach (var l in a.Lhs)
            {
                if (l is Ident { Name: "_" })
                {
                    lhsTypes.Add(null);
                    continue;
                }

                var x = Expr(ctx, l, null);
                lhsTypes.Add(x.IsInvalid ? null : x.Type);
            }

            if (a.Lhs.Count == a.Rhs.Count)
            {
                for (var i = 0; i < a.Rhs.Count; i++)
                {
                    Expr(ctx, a.Rhs[i], lhsTypes[i]);
                }
            }
            else
            {
                foreach (var r in a.Rhs)
                {
                    Expr(ctx, r, null, allowTuple: true, commaOk: a.Lhs.Count == 2);
                }
            }

            return;
        }

        // op=
        var lx = Expr(ctx, a.Lhs[0], null);
        foreach (var r in a.Rhs)
        {
            Expr(ctx, r, lx.IsInvalid ? null : lx.Type);
        }
    }

    /// <summary>Evaluates right-hand sides and returns the (undefaulted) types for <paramref name="n"/> left-hand sides.</summary>
    private List<GoType> RhsTypes(Context ctx, List<Expr> rhs, int n, GoType? hint)
    {
        if (rhs.Count == n)
        {
            var result = new List<GoType>();
            foreach (var r in rhs)
            {
                var x = Expr(ctx, r, hint);
                result.Add(x.Mode is Mode.NoValue or Mode.TypeExpr or Mode.Builtin || x.Type is Tuple ? Universe.Invalid : x.Type ?? Universe.Invalid);
            }

            return result;
        }

        if (rhs.Count == 1)
        {
            var x = Expr(ctx, rhs[0], hint, allowTuple: true, commaOk: n == 2);
            return TupleTypes(x, n);
        }

        foreach (var r in rhs)
        {
            Expr(ctx, r, null);
        }

        return [];
    }

    private void TypeSwitch(Context ctx, TypeSwitchStmt ts)
    {
        var sctx = ctx.With(new Scope(ctx.Scope, ts.Pos, ts.End, false));
        if (ts.Init is not null)
        {
            Stmt(sctx, ts.Init);
        }

        Ident? lhs = null;
        Expr? guard = null;
        switch (ts.Assign)
        {
            case AssignStmt { Lhs.Count: 1, Rhs.Count: 1 } a:
                lhs = a.Lhs[0] as Ident;
                guard = (a.Rhs[0] as TypeAssertExpr)?.X;
                break;
            case ExprStmt es:
                guard = (es.X as TypeAssertExpr)?.X;
                break;
        }

        GoType xt = Universe.Invalid;
        if (guard is not null)
        {
            var x = Expr(sctx, guard, null);
            xt = x.Type ?? Universe.Invalid;
        }

        if (lhs is not null)
        {
            RecordDef(lhs, null);
        }

        foreach (var cc in ts.Body.List.OfType<CaseClause>())
        {
            GoType? single = null;
            var count = 0;
            if (cc.List is not null)
            {
                foreach (var e in cc.List)
                {
                    count++;
                    if (e is Ident { Name: "nil" } nid && sctx.Scope.LookupParent("nil", nid.Pos).Obj is Nil nilObj)
                    {
                        RecordUse(nid, nilObj);
                        single = null;
                        continue;
                    }

                    single = TypExpr(sctx, e);
                }
            }

            var cctx = sctx.With(new Scope(sctx.Scope, cc.Pos, cc.End, false));
            if (lhs is not null)
            {
                var t = count == 1 && single is not null ? single : xt;
                var v = new Var(lhs.Pos, _pkg, lhs.Name, t);
                if (lhs.Name != "_")
                {
                    cctx.Scope.Insert(v);
                }

                RecordImplicit(cc, v);
            }

            StmtList(cctx, cc.Body);
        }
    }

    private void RangeStmtOf(Context ctx, RangeStmt rs)
    {
        var rctx = ctx.With(new Scope(ctx.Scope, rs.Pos, rs.End, false));
        var x = Expr(rctx, rs.X, null);
        var (kt, vt) = RangeTypes(x);
        if (rs.Tok == Tok.Define)
        {
            var vars = new List<Var>();
            var lhs = new[] { rs.Key, rs.Value };
            var types = new[] { kt, vt };
            for (var i = 0; i < 2; i++)
            {
                if (lhs[i] is Ident id)
                {
                    var v = new Var(id.Pos, _pkg, id.Name, types[i] ?? Universe.Invalid);
                    RecordDef(id, v);
                    vars.Add(v);
                }
                else if (lhs[i] is { } other)
                {
                    Expr(rctx, other, null);
                }
            }

            foreach (var v in vars)
            {
                if (v.Name != "_")
                {
                    rctx.Scope.Insert(v);
                }
            }
        }
        else
        {
            if (rs.Key is not null && rs.Key is not Ident { Name: "_" })
            {
                Expr(rctx, rs.Key, null);
            }

            if (rs.Value is not null && rs.Value is not Ident { Name: "_" })
            {
                Expr(rctx, rs.Value, null);
            }
        }

        Stmt(rctx, rs.Body);
    }

    private static (GoType? Key, GoType? Value) RangeTypes(Operand x)
    {
        if (x.IsInvalid || x.Type is null)
        {
            return (null, null);
        }

        var intT = Universe.Typ(BasicKind.Int);
        var t = x.Type;
        var core = TypeUtil.CoreType(t);
        switch (core)
        {
            case Basic b when b.Is(BasicInfo.IsString):
                return (intT, Universe.Rune);
            case Basic b when b.Is(BasicInfo.IsInteger):
                return (TypeUtil.IsUntyped(t) ? intT : t, null);
            case ArrayT a:
                return (intT, a.Elem);
            case Pointer p when TypeUtil.Under(p.Elem) is ArrayT pa:
                return (intT, pa.Elem);
            case Slice s:
                return (intT, s.Elem);
            case MapT m:
                return (m.Key, m.Elem);
            case ChanT c:
                return (c.Elem, null);
            case Signature sig when sig.Params.Len == 1 && TypeUtil.CoreType(sig.Params[0].Type) is Signature yield:
                return (yield.Params.Len > 0 ? yield.Params[0].Type : null, yield.Params.Len > 1 ? yield.Params[1].Type : null);
        }

        return (null, null);
    }

    // ---- local declarations ----

    private void LocalDecl(Context ctx, GenDecl gd)
    {
        switch (gd.Tok)
        {
            case Tok.Const:
                {
                    ValueSpec? last = null;
                    foreach (var spec in gd.Specs.OfType<ValueSpec>())
                    {
                        if (spec.Type is not null || spec.Values.Count > 0)
                        {
                            last = spec;
                        }

                        var cctx = ctx.With(ctx.Scope);
                        cctx.Iota = ConstValue.MakeInt(spec.Iota);
                        GoType? typ = last?.Type is { } te ? TypExpr(cctx, te) : null;
                        var objs = new List<Const>();
                        for (var i = 0; i < spec.Names.Count; i++)
                        {
                            var name = spec.Names[i];
                            var c = new Const(name.Pos, _pkg, name.Name, null, null);
                            var init = last is not null && i < last.Values.Count ? last.Values[i] : null;
                            if (init is not null)
                            {
                                var x = Expr(cctx, init, typ);
                                var ct = typ is not null && TypeUtil.IsValid(typ) ? typ : x.Type ?? Universe.Invalid;
                                c.SetType(ct);
                                c.Val = x.Mode == Mode.Constant ? x.Val : ConstValue.Unknown;
                                if (typ is not null && TypeUtil.Under(typ) is Basic b && c.Val is not null)
                                {
                                    c.Val = c.Val.Represent(b);
                                }
                            }
                            else
                            {
                                c.SetType(typ ?? Universe.Invalid);
                                c.Val = ConstValue.Unknown;
                            }

                            RecordDef(name, c);
                            objs.Add(c);
                        }

                        foreach (var c in objs)
                        {
                            if (c.Name != "_")
                            {
                                ctx.Scope.Insert(c);
                            }
                        }
                    }

                    break;
                }

            case Tok.Var:
                foreach (var spec in gd.Specs.OfType<ValueSpec>())
                {
                    GoType? typ = spec.Type is not null ? TypExpr(ctx, spec.Type) : null;
                    var vars = new List<Var>();
                    List<GoType> types = [];
                    if (spec.Values.Count > 0)
                    {
                        types = RhsTypes(ctx, spec.Values, spec.Names.Count, typ);
                    }

                    for (var i = 0; i < spec.Names.Count; i++)
                    {
                        var name = spec.Names[i];
                        var t = typ ?? (i < types.Count ? TypeUtil.Default(types[i]) : Universe.Invalid);
                        var v = new Var(name.Pos, _pkg, name.Name, t);
                        RecordDef(name, v);
                        vars.Add(v);
                    }

                    foreach (var v in vars)
                    {
                        if (v.Name != "_")
                        {
                            ctx.Scope.Insert(v);
                        }
                    }
                }

                break;
            case Tok.Type:
                foreach (var spec in gd.Specs.OfType<TypeSpec>())
                {
                    var tn = new TypeName(spec.Name.Pos, _pkg, spec.Name.Name, null) { DeclaredAsAlias = spec.Assign != 0 };
                    RecordDef(spec.Name, tn);
                    if (spec.Name.Name != "_")
                    {
                        ctx.Scope.Insert(tn);
                    }

                    var tctx = ctx;
                    if (spec.Assign != 0)
                    {
                        var alias = new Alias(tn, Universe.Invalid);
                        if (spec.TypeParams is { } atp)
                        {
                            tctx = ctx.With(new Scope(ctx.Scope, spec.Pos, spec.End, false));
                            alias.TypeParams = CollectTypeParams(tctx, atp);
                        }

                        alias.Rhs = TypExpr(tctx, spec.Type);
                    }
                    else
                    {
                        var named = new Named(tn, null);
                        if (spec.TypeParams is { } ntp)
                        {
                            tctx = ctx.With(new Scope(ctx.Scope, spec.Pos, spec.End, false));
                            named.TypeParams = CollectTypeParams(tctx, ntp);
                        }

                        named.SetUnderlying(DefinedType(tctx, spec.Type, named));
                        _ = named.Underlying;
                    }
                }

                break;
        }
    }
}
