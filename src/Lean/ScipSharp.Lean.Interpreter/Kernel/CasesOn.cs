using T = ScipSharp.Tenet.Kernel;

namespace ScipSharp.Lean.Interpreter.Kernel;

/// <summary>
/// <c>mkCasesOn</c> (library/constructions/cases_on.cpp): for an inductive type <c>I</c>, the definition
/// <c>I.casesOn : (params) → {motive} → (indices) → (t : I params indices) → (minors) → motive indices t</c>, an
/// abbreviation for <c>I.rec</c> whose minor premises omit the induction hypotheses. The other motives of a mutual (or
/// nested) block become <c>fun _ => PUnit</c> and their minor premises <c>PUnit.unit</c>.
/// </summary>
internal static class CasesOn
{
    private static readonly T.Name PUnit = T.Name.Of("PUnit");
    private static readonly T.Name PUnitUnit = T.Name.Of("PUnit", "unit");

    public static T.DefinitionDecl Make(T.Environment env, T.Name n)
    {
        var ind = env.Get(n) as T.InductiveInfo ?? throw new T.KernelException($"'{n}' is not an inductive type");
        var rec = env.Get(n.Str("rec")) as T.RecursorInfo ?? throw new T.KernelException($"'{n}.rec' is not a recursor");
        var lctx = new T.LocalContext();
        var fvars = new List<T.Expr>();
        T.Expr t = rec.Type;
        while (t is T.PiExpr p)
        {
            T.Expr fv = lctx.MkLocalDecl(p.BinderName, p.Domain, p.Info);
            fvars.Add(fv);
            t = T.ExprOps.Instantiate1(p.Body, fv);
        }
        int nParams = rec.NumParams, nMotives = rec.NumMotives, nMinors = rec.NumMinors, nIndices = rec.NumIndices;
        bool elimToProp = rec.LevelParams.Length == ind.LevelParams.Length;
        T.Level elimUniv = elimToProp ? T.Level.Zero : T.Level.Param(rec.LevelParams[0]);
        T.Expr[] motives = fvars.Skip(nParams).Take(nMotives).ToArray();

        // the motive whose last argument has type `n params indices`
        int main = -1;
        for (int i = 0; i < nMotives && main < 0; i++)
        {
            T.Expr mt = lctx.Get(motives[i]).Type;
            T.Expr? lastDomain = null;
            while (mt is T.PiExpr mp)
            {
                lastDomain = mp.Domain;
                mt = mp.Body;
            }
            if (lastDomain is not null && lastDomain.GetAppFn() is T.ConstExpr c && c.Name.Equals(n))
            {
                main = i;
            }
        }
        if (main < 0)
        {
            throw new T.KernelException($"no motive of '{rec.Name}' is for '{n}'");
        }

        var casesParams = new List<T.Expr>(fvars.Take(nParams)) { motives[main] };
        casesParams.AddRange(fvars.Skip(nParams + nMotives + nMinors).Take(nIndices + 1));
        var recArgs = new List<T.Expr>(fvars.Take(nParams));
        for (int i = 0; i < nMotives; i++)
        {
            recArgs.Add(i == main ? motives[i] : ConstantFamily(lctx, lctx.Get(motives[i]).Type, T.Expr.Const(PUnit, [elimUniv])));
        }
        // the motives as the recursor receives them, substituted into the minor premises' types
        T.Expr[] motiveArgs = recArgs.Skip(nParams).Take(nMotives).ToArray();
        for (int j = 0; j < nMinors; j++)
        {
            T.Expr minor = fvars[nParams + nMotives + j];
            T.LocalDecl md = lctx.Get(minor);
            // which arguments are induction hypotheses, from the original type (their conclusions are headed by a motive)
            var isIh = new List<bool>();
            for (T.Expr ot = md.Type; ot is T.PiExpr op; ot = op.Body)
            {
                isIh.Add(IsInductionHypothesis(op.Domain, motives));
            }
            var bs = new List<T.Expr>();
            T.Expr mt = T.ExprOps.InstantiateRev(T.ExprOps.Abstract(md.Type, motives), motiveArgs);
            bool isMain;
            {
                T.Expr head = md.Type;
                while (head is T.PiExpr hp)
                {
                    head = hp.Body;
                }
                isMain = head.GetAppFn() is T.FVarExpr hf && hf.Id.Equals(((T.FVarExpr)motives[main]).Id);
            }
            while (mt is T.PiExpr mp)
            {
                T.Expr fv = lctx.MkLocalDecl(mp.BinderName, mp.Domain, mp.Info);
                bs.Add(fv);
                mt = T.ExprOps.Instantiate1(mp.Body, fv);
            }
            if (isMain)
            {
                var fields = bs.Where((_, i) => !isIh[i]).ToList();
                T.Expr newMinor = lctx.MkLocalDecl(md.UserName, lctx.MkPi(fields, mt), md.Info);
                casesParams.Add(newMinor);
                recArgs.Add(lctx.MkLambda(bs, T.Expr.MkApp(newMinor, fields)));
            }
            else
            {
                recArgs.Add(lctx.MkLambda(bs, T.Expr.Const(PUnitUnit, [elimUniv])));
            }
        }
        recArgs.AddRange(fvars.Skip(nParams + nMotives + nMinors).Take(nIndices + 1));
        T.Level[] levels = rec.LevelParams.Select(T.Level.Param).ToArray();
        T.Expr value = lctx.MkLambda(casesParams, T.Expr.MkApp(T.Expr.Const(rec.Name, levels), recArgs));
        T.Expr type = lctx.MkPi(casesParams, t);
        T.Name name = n.Str("casesOn");
        return new T.DefinitionDecl(name, rec.LevelParams, type, value, T.ReducibilityHints.Abbrev,
            ind.IsUnsafe ? T.DefinitionSafety.Unsafe : T.DefinitionSafety.Safe, [name]);
    }

    /// <summary><c>fun (x₁ : A₁) … (xₙ : Aₙ) => body</c> over the binders of <paramref name="pi"/>.</summary>
    private static T.Expr ConstantFamily(T.LocalContext lctx, T.Expr pi, T.Expr body)
    {
        var xs = new List<T.Expr>();
        while (pi is T.PiExpr p)
        {
            T.Expr fv = lctx.MkLocalDecl(p.BinderName, p.Domain, p.Info);
            xs.Add(fv);
            pi = T.ExprOps.Instantiate1(p.Body, fv);
        }
        return lctx.MkLambda(xs, body);
    }

    /// <summary>A minor premise argument is an induction hypothesis when its type's conclusion is headed by a motive.</summary>
    private static bool IsInductionHypothesis(T.Expr type, T.Expr[] motives)
    {
        while (type is T.PiExpr p)
        {
            type = p.Body; // loose bound variables do not matter for finding the head
        }
        return type.GetAppFn() is T.FVarExpr f && motives.Any(m => ((T.FVarExpr)m).Id.Equals(f.Id));
    }
}
