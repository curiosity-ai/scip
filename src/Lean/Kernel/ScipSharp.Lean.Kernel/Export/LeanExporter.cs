using System.Text;
using ScipSharp.Lean.Kernel;
using ScipSharp.Lean.Kernel.Olean;

namespace ScipSharp.Lean.Kernel.Export;

/// <summary>Options of <see cref="LeanExporter"/>, matching the switches of lean4export / <c>leanexport</c>.</summary>
public sealed class LeanExportOptions
{
    /// <summary>Include unsafe declarations (<c>--export-unsafe</c>).</summary>
    public bool ExportUnsafe { get; init; }

    /// <summary>Skip constants that are not in the environment instead of failing (<c>--ignore-missing</c>).</summary>
    public bool IgnoreMissing { get; init; }

    /// <summary>Stack size of the exporting thread; deep dependency chains (Mathlib) need a large one.</summary>
    public int StackMb { get; init; } = 512;
}

/// <summary>
/// Writes the Lean 4 NDJSON export format (format 3.1.0, as lean4export and Lean's own <c>leanexport</c> write it) from
/// compiled <c>.olean</c> files, read with <see cref="OleanModule"/>. A C# port of <c>LeanExport/Basic.lean</c> of Lean
/// 4.36.0 (formerly <c>leanprover/lean4export</c>), so an export can be produced without a Lean toolchain.
///
/// <para>The output follows the reference line for line: names, levels and expressions get their indices in the same
/// order, objects print their keys sorted as <c>Json.compress</c> does, recursors of a block come in <c>NameSet</c> order
/// (<see cref="LeanHash.QuickCompare"/>), and dependencies are emitted in <c>Expr.getUsedConstants</c> order. Given the
/// same list of constants, the file is byte for byte what <c>leanexport</c> writes. Without a list, every non-internal
/// constant is exported module by module in import order; Lean iterates its constant hash map instead, so the
/// declarations are the same but their order may differ.</para>
///
/// <para>Not supported: <c>--export-mdata</c>. The <c>.olean</c> reader drops metadata nodes, which do not affect type
/// checking; that is also the reference's default.</para>
/// </summary>
public sealed class LeanExporter
{
    private readonly Func<Name, ConstantInfo?> _find;
    private readonly Func<Name, IEnumerable<Name>> _recursorCandidates;
    private readonly LeanExportOptions _options;
    private readonly TextWriter _out;
    private readonly StringBuilder _line = new(256);

    private readonly Dictionary<Name, int> _names = new() { [Name.Anonymous] = 0 };
    private readonly Dictionary<Level, int> _levels = new() { [Level.Zero] = 0 };
    private readonly Dictionary<Expr, int> _exprs = new();
    private readonly HashSet<Name> _visitedConstants = new();

    private static readonly Name NatName = Name.Of("Nat");
    private static readonly Name CharOfNat = Name.Of("Char", "ofNat");
    private static readonly Name StringOfList = Name.Of("String", "ofList");
    private static readonly Name EqName = Name.Of("Eq");
    private static readonly Name[] QuotNames = [Name.Of("Quot"), Name.Of("Quot", "mk"), Name.Of("Quot", "lift"), Name.Of("Quot", "ind")];

    /// <param name="find">Looks a constant up in the environment being exported.</param>
    /// <param name="recursorCandidates">For an inductive type <c>I</c>, the recursors that may list it in their <c>all</c>
    /// (its <c>I.rec</c>, and the <c>I.rec_N</c> of nested types). Lean scans every recursor of the environment for this;
    /// asking by name avoids decoding them all.</param>
    public LeanExporter(Func<Name, ConstantInfo?> find, Func<Name, IEnumerable<Name>> recursorCandidates, TextWriter output, LeanExportOptions? options = null)
    {
        _find = find;
        _recursorCandidates = recursorCandidates;
        _out = output;
        _options = options ?? new LeanExportOptions();
    }

    // ------------------------------------------------------------------ entry points

    /// <summary>
    /// Export <paramref name="modules"/> and their import closure, found on <paramref name="search"/>, to
    /// <paramref name="output"/>: every non-internal constant, or only <paramref name="constants"/> (each with its
    /// dependencies, so the file is closed under them either way). The equivalent of <c>leanexport Mod… [-- c…]</c>.
    /// </summary>
    public static void ExportModules(LeanSearchPath search, IReadOnlyList<Name> modules, TextWriter output, IReadOnlyList<Name>? constants = null, LeanExportOptions? options = null)
    {
        using var checker = new OleanChecker(search);
        foreach (Name m in modules)
        {
            string path = search.Find(m) ?? throw new FileNotFoundException($"cannot find module '{m}' in the search path", m.ToString());
            checker.Load([(m, path)]);
        }
        Export(checker, modules, output, constants, options);
    }

    /// <summary>Export from modules already loaded into <paramref name="checker"/> (see <see cref="ExportModules"/>).</summary>
    public static void Export(OleanChecker checker, IReadOnlyList<Name> modules, TextWriter output, IReadOnlyList<Name>? constants = null, LeanExportOptions? options = null)
    {
        options ??= new LeanExportOptions();
        List<Name> order = checker.DependencyOrder(modules);
        if (order.Count == 0)
        {
            throw new ArgumentException("no modules to export", nameof(modules));
        }

        // I.rec and I.rec_N of every type, by I: what Lean's recursorMap can hold, found from names alone
        var recs = new Dictionary<Name, List<Name>>();
        foreach (Name m in order)
        {
            foreach (Name c in checker.Modules[m].ConstantNames)
            {
                if (c.TryGetStr(out Name? pre, out string? last) && (last == "rec" || (last.StartsWith("rec_", StringComparison.Ordinal) && last.Length > 4 && last.AsSpan(4).IndexOfAnyExceptInRange('0', '9') < 0)))
                {
                    if (!recs.TryGetValue(pre, out List<Name>? list))
                    {
                        recs[pre] = list = new List<Name>();
                    }
                    list.Add(c);
                }
            }
        }

        IReadOnlyList<Name> todo = constants ?? order
            .SelectMany(m => checker.Modules[m].ConstantNames)
            .Where(n => !IsInternal(n))
            .Distinct()
            .ToList();
        OleanModule first = checker.Modules[order[^1]];
        var exporter = new LeanExporter(checker.Resolve, ind => recs.TryGetValue(ind, out List<Name>? l) ? l : [], output, options);
        exporter.Run(first.LeanVersion, first.GitHash, todo);
    }

    /// <summary>Write the metadata line, then each constant with its dependencies.</summary>
    public void Run(string leanVersion, string gitHash, IReadOnlyList<Name> constants)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                WriteMetadata(leanVersion, gitHash);
                foreach (Name c in constants)
                {
                    DumpConstant(c);
                }
                _out.Flush();
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, Math.Max(1, _options.StackMb) * 1024 * 1024)
        { Name = "lean-kernel-export", IsBackground = true };
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }

    /// <summary>Lean's <c>Name.isInternal</c>: some string component starts with <c>_</c>.</summary>
    public static bool IsInternal(Name n)
    {
        for (Name x = n; !x.IsAnonymous; x = x.Prefix)
        {
            if (x.TryGetStr(out _, out string? s) && s.Length > 0 && s[0] == '_')
            {
                return true;
            }
        }
        return false;
    }

    // ------------------------------------------------------------------ names, levels, expressions

    private int DumpName(Name n)
    {
        if (_names.TryGetValue(n, out int idx))
        {
            return idx;
        }
        if (n.TryGetStr(out Name? pre, out string? s))
        {
            int p = DumpName(pre);
            idx = _names.Count;
            Begin().Append("{\"in\":").Append(idx).Append(",\"str\":{\"pre\":").Append(p).Append(",\"str\":");
            JsonString(s).Append("}}");
        }
        else
        {
            n.TryGetNum(out Name? npre, out ulong v);
            int p = DumpName(npre!);
            idx = _names.Count;
            Begin().Append("{\"in\":").Append(idx).Append(",\"num\":{\"i\":").Append(v).Append(",\"pre\":").Append(p).Append("}}");
        }
        EndLine();
        _names[n] = idx;
        return idx;
    }

    private int DumpLevel(Level l)
    {
        if (_levels.TryGetValue(l, out int idx))
        {
            return idx;
        }
        switch (l)
        {
            case SuccLevel s:
                {
                    int a = DumpLevel(s.Of);
                    idx = _levels.Count;
                    Begin().Append("{\"il\":").Append(idx).Append(",\"succ\":").Append(a).Append('}');
                    break;
                }
            case MaxLevel m:
                {
                    int a = DumpLevel(m.Lhs);
                    int b = DumpLevel(m.Rhs);
                    idx = _levels.Count;
                    Begin().Append("{\"il\":").Append(idx).Append(",\"max\":[").Append(a).Append(',').Append(b).Append("]}");
                    break;
                }
            case IMaxLevel m:
                {
                    int a = DumpLevel(m.Lhs);
                    int b = DumpLevel(m.Rhs);
                    idx = _levels.Count;
                    Begin().Append("{\"il\":").Append(idx).Append(",\"imax\":[").Append(a).Append(',').Append(b).Append("]}");
                    break;
                }
            case ParamLevel p:
                {
                    int a = DumpName(p.Name);
                    idx = _levels.Count;
                    Begin().Append("{\"il\":").Append(idx).Append(",\"param\":").Append(a).Append('}');
                    break;
                }
            default:
                throw new InvalidOperationException($"cannot export level {l}");
        }
        EndLine();
        _levels[l] = idx;
        return idx;
    }

    /// <summary><c>dumpUparams</c>: the names, then (for their indices only) each as a level parameter.</summary>
    private int[] DumpUparams(Name[] ps)
    {
        var idxs = new int[ps.Length];
        for (int i = 0; i < ps.Length; i++)
        {
            idxs[i] = DumpName(ps[i]);
        }
        foreach (Name p in ps)
        {
            DumpLevel(Level.Param(p));
        }
        return idxs;
    }

    private int[] DumpNames(Name[] ns)
    {
        var idxs = new int[ns.Length];
        for (int i = 0; i < ns.Length; i++)
        {
            idxs[i] = DumpName(ns[i]);
        }
        return idxs;
    }

    /// <summary>
    /// <c>dumpExpr</c>: <c>removeMData</c>, which also sets every <c>let</c>'s <c>nonDep</c> to false (the reader has already
    /// dropped metadata), then the expression.
    /// </summary>
    private int DumpExpr(Expr e) => DumpExprAux(NormalizeLets(e));

    private readonly struct NonDepFalse : ExprOps.IReplacer
    {
        public Expr? Visit(Expr t, int offset) =>
            t is LetExpr { NonDep: true } l ? Expr.Let(l.Name, NormalizeLets(l.Type), NormalizeLets(l.Value), NormalizeLets(l.Body), nonDep: false) : null;
    }

    private static Expr NormalizeLets(Expr e)
    {
        var r = new NonDepFalse();
        return ExprOps.Replace(e, ref r);
    }

    private int DumpExprAux(Expr e)
    {
        if (_exprs.TryGetValue(e, out int idx))
        {
            return idx;
        }
        StackGuard.Check();
        switch (e)
        {
            case BVarExpr b:
                idx = _exprs.Count;
                Begin().Append("{\"bvar\":").Append(b.Idx).Append(",\"ie\":").Append(idx).Append('}');
                break;
            case LitExpr { Value: NatLiteral n }:
                DumpNatDeps();
                idx = _exprs.Count;
                Begin().Append("{\"ie\":").Append(idx).Append(",\"natVal\":\"").Append(n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append("\"}");
                break;
            case LitExpr { Value: StrLiteral s }:
                DumpStrDeps();
                idx = _exprs.Count;
                Begin().Append("{\"ie\":").Append(idx).Append(",\"strVal\":");
                JsonString(s.Value).Append('}');
                break;
            case SortExpr s:
                {
                    int l = DumpLevel(s.Level);
                    idx = _exprs.Count;
                    Begin().Append("{\"ie\":").Append(idx).Append(",\"sort\":").Append(l).Append('}');
                    break;
                }
            case ConstExpr c:
                {
                    int n = DumpName(c.Name);
                    var us = new int[c.Levels.Length];
                    for (int i = 0; i < us.Length; i++)
                    {
                        us[i] = DumpLevel(c.Levels[i]);
                    }
                    idx = _exprs.Count;
                    Begin().Append("{\"const\":{\"name\":").Append(n).Append(",\"us\":");
                    IntArray(us).Append("},\"ie\":").Append(idx).Append('}');
                    break;
                }
            case AppExpr a:
                {
                    int f = DumpExprAux(a.Fn);
                    int x = DumpExprAux(a.Arg);
                    idx = _exprs.Count;
                    Begin().Append("{\"app\":{\"arg\":").Append(x).Append(",\"fn\":").Append(f).Append("},\"ie\":").Append(idx).Append('}');
                    break;
                }
            case LamExpr l:
                {
                    int n = DumpName(l.BinderName);
                    int t = DumpExprAux(l.Domain);
                    int b = DumpExprAux(l.Body);
                    idx = _exprs.Count;
                    Begin().Append("{\"ie\":").Append(idx).Append(",\"lam\":{\"binderInfo\":\"").Append(BinderInfoName(l.Info))
                        .Append("\",\"body\":").Append(b).Append(",\"name\":").Append(n).Append(",\"type\":").Append(t).Append("}}");
                    break;
                }
            case PiExpr p:
                {
                    int n = DumpName(p.BinderName);
                    int t = DumpExprAux(p.Domain);
                    int b = DumpExprAux(p.Body);
                    idx = _exprs.Count;
                    Begin().Append("{\"forallE\":{\"binderInfo\":\"").Append(BinderInfoName(p.Info))
                        .Append("\",\"body\":").Append(b).Append(",\"name\":").Append(n).Append(",\"type\":").Append(t).Append("},\"ie\":").Append(idx).Append('}');
                    break;
                }
            case LetExpr l:
                {
                    int n = DumpName(l.Name);
                    int t = DumpExprAux(l.Type);
                    int v = DumpExprAux(l.Value);
                    int b = DumpExprAux(l.Body);
                    idx = _exprs.Count;
                    Begin().Append("{\"ie\":").Append(idx).Append(",\"letE\":{\"body\":").Append(b).Append(",\"name\":").Append(n)
                        .Append(",\"nondep\":").Append(l.NonDep ? "true" : "false").Append(",\"type\":").Append(t).Append(",\"value\":").Append(v).Append("}}");
                    break;
                }
            case ProjExpr p:
                {
                    int n = DumpName(p.StructName);
                    int s = DumpExprAux(p.Struct);
                    idx = _exprs.Count;
                    Begin().Append("{\"ie\":").Append(idx).Append(",\"proj\":{\"idx\":").Append(p.Idx).Append(",\"struct\":").Append(s).Append(",\"typeName\":").Append(n).Append("}}");
                    break;
                }
            default:
                throw new InvalidOperationException("cannot export free variables or metavariables");
        }
        EndLine();
        _exprs[e] = idx;
        return idx;
    }

    private void DumpNatDeps()
    {
        if (!_visitedConstants.Contains(NatName) && _find(NatName) is not null)
        {
            DumpConstant(NatName);
        }
    }

    private void DumpStrDeps()
    {
        if (!_visitedConstants.Contains(CharOfNat) && _find(CharOfNat) is not null)
        {
            DumpConstant(CharOfNat);
        }
        if (!_visitedConstants.Contains(StringOfList) && _find(StringOfList) is not null)
        {
            DumpConstant(StringOfList);
        }
    }

    // ------------------------------------------------------------------ constants

    private void DumpConstant(Name c)
    {
        ConstantInfo? declar = _find(c);
        if (declar is null)
        {
            if (_options.IgnoreMissing)
            {
                return;
            }
            throw new KernelException($"Constant {c} not found in environment.");
        }
        if ((declar.IsUnsafe && !_options.ExportUnsafe) || _visitedConstants.Contains(c))
        {
            return;
        }
        _visitedConstants.Add(c);
        switch (declar)
        {
            case AxiomInfo a:
                {
                    DumpDeps(a.Type);
                    int name = DumpName(a.Name);
                    int[] lps = DumpUparams(a.LevelParams);
                    int type = DumpExpr(a.Type);
                    Begin().Append("{\"axiom\":{\"isUnsafe\":").Append(Bool(a.IsUnsafe)).Append(",\"levelParams\":");
                    IntArray(lps).Append(",\"name\":").Append(name).Append(",\"type\":").Append(type).Append("}}");
                    EndLine();
                    break;
                }
            case DefinitionInfo d:
                {
                    DumpDeps(d.Type);
                    DumpDeps(d.Value);
                    int name = DumpName(d.Name);
                    int[] lps = DumpUparams(d.LevelParams);
                    int type = DumpExpr(d.Type);
                    int value = DumpExpr(d.Value);
                    int[] all = DumpNames(d.All);
                    Begin().Append("{\"def\":{\"all\":");
                    IntArray(all).Append(",\"hints\":");
                    Hints(d.Hints).Append(",\"levelParams\":");
                    IntArray(lps).Append(",\"name\":").Append(name).Append(",\"safety\":\"").Append(SafetyName(d.Safety))
                        .Append("\",\"type\":").Append(type).Append(",\"value\":").Append(value).Append("}}");
                    EndLine();
                    break;
                }
            case OpaqueInfo o:
                {
                    DumpDeps(o.Type);
                    DumpDeps(o.OpaqueValue);
                    int name = DumpName(o.Name);
                    int[] lps = DumpUparams(o.LevelParams);
                    int type = DumpExpr(o.Type);
                    int value = DumpExpr(o.OpaqueValue);
                    int[] all = DumpNames(o.All);
                    Begin().Append("{\"opaque\":{\"all\":");
                    IntArray(all).Append(",\"isUnsafe\":").Append(Bool(o.IsUnsafe)).Append(",\"levelParams\":");
                    IntArray(lps).Append(",\"name\":").Append(name).Append(",\"type\":").Append(type).Append(",\"value\":").Append(value).Append("}}");
                    EndLine();
                    break;
                }
            case TheoremInfo t:
                {
                    DumpDeps(t.Type);
                    DumpDeps(t.Value);
                    int name = DumpName(t.Name);
                    int[] lps = DumpUparams(t.LevelParams);
                    int type = DumpExpr(t.Type);
                    int value = DumpExpr(t.Value);
                    int[] all = DumpNames(t.All);
                    Begin().Append("{\"thm\":{\"all\":");
                    IntArray(all).Append(",\"levelParams\":");
                    IntArray(lps).Append(",\"name\":").Append(name).Append(",\"type\":").Append(type).Append(",\"value\":").Append(value).Append("}}");
                    EndLine();
                    break;
                }
            case QuotInfo:
                // always the full Quot package, in this order
                DumpConstant(EqName);
                foreach (Name q in QuotNames)
                {
                    if (_find(q) is not QuotInfo val)
                    {
                        if (_options.IgnoreMissing)
                        {
                            return;
                        }
                        throw new KernelException($"Constant {q} not found in environment.");
                    }
                    _visitedConstants.Add(q);
                    int name = DumpName(val.Name);
                    int[] lps = DumpUparams(val.LevelParams);
                    int type = DumpExpr(val.Type);
                    Begin().Append("{\"quot\":{\"kind\":\"").Append(QuotKindName(val.Kind)).Append("\",\"levelParams\":");
                    IntArray(lps).Append(",\"name\":").Append(name).Append(",\"type\":").Append(type).Append("}}");
                    EndLine();
                }
                break;
            case InductiveInfo baseInd:
                DumpInductive(baseInd);
                break;
            case ConstructorInfo ctor:
                DumpConstant(ctor.Induct);
                break;
            case RecursorInfo rec:
                foreach (Name ind in rec.All)
                {
                    DumpConstant(ind);
                }
                break;
            default:
                throw new InvalidOperationException($"cannot export {declar}");
        }
    }

    private void DumpInductive(InductiveInfo baseInd)
    {
        var indVals = new List<InductiveInfo>();
        var ctorVals = new List<ConstructorInfo>();
        var recursorNames = new SortedSet<Name>(Comparer<Name>.Create(LeanHash.QuickCompare));
        foreach (Name indName in baseInd.All)
        {
            var val = (InductiveInfo)(_find(indName) ?? throw new KernelException($"Constant {indName} not found in environment."));
            indVals.Add(val);
            foreach (Name ctor in val.Ctors)
            {
                ctorVals.Add(_find(ctor) as ConstructorInfo ?? throw new KernelException("Expected a `ConstantInfo.ctorInfo`."));
            }
            _visitedConstants.Add(indName);
            DumpDeps(val.Type);
            recursorNames.UnionWith(RecursorsOf(baseInd.Name));
        }

        // constructor dependencies before anything of the block is written (e.g. the `LT` in `Fin.mk`)
        foreach (ConstructorInfo ctor in ctorVals)
        {
            _visitedConstants.Add(ctor.Name);
            DumpDeps(ctor.Type);
        }

        var recursorVals = new List<RecursorInfo>();
        foreach (Name r in recursorNames)
        {
            recursorVals.Add(_find(r) as RecursorInfo ?? throw new KernelException("expected a `constantinfo.recinfo`."));
        }
        foreach (RecursorInfo rec in recursorVals)
        {
            _visitedConstants.Add(rec.Name);
            DumpDeps(rec.Type);
        }
        foreach (RecursorInfo rec in recursorVals)
        {
            foreach (RecursorRule rule in rec.Rules)
            {
                DumpDeps(rule.Rhs);
            }
        }

        // the values are computed in the reference's order (which decides the indices), and written with sorted keys
        var types = new List<string>();
        foreach (InductiveInfo v in indVals)
        {
            int name = DumpName(v.Name);
            int[] lps = DumpUparams(v.LevelParams);
            int type = DumpExpr(v.Type);
            int[] all = DumpNames(v.All);
            int[] ctors = DumpNames(v.Ctors);
            var sb = new StringBuilder("{\"all\":");
            IntArray(sb, all).Append(",\"ctors\":");
            IntArray(sb, ctors).Append(",\"isRec\":").Append(Bool(v.IsRec)).Append(",\"isReflexive\":").Append(Bool(v.IsReflexive))
                .Append(",\"isUnsafe\":").Append(Bool(v.IsUnsafe)).Append(",\"levelParams\":");
            IntArray(sb, lps).Append(",\"name\":").Append(name).Append(",\"numIndices\":").Append(v.NumIndices).Append(",\"numNested\":").Append(v.NumNested)
                .Append(",\"numParams\":").Append(v.NumParams).Append(",\"type\":").Append(type).Append('}');
            types.Add(sb.ToString());
        }
        var ctorJson = new List<string>();
        foreach (ConstructorInfo c in ctorVals)
        {
            int name = DumpName(c.Name);
            int[] lps = DumpUparams(c.LevelParams);
            int type = DumpExpr(c.Type);
            int induct = DumpName(c.Induct);
            var sb = new StringBuilder("{\"cidx\":");
            sb.Append(c.Cidx).Append(",\"induct\":").Append(induct).Append(",\"isUnsafe\":").Append(Bool(c.IsUnsafe)).Append(",\"levelParams\":");
            IntArray(sb, lps).Append(",\"name\":").Append(name).Append(",\"numFields\":").Append(c.NumFields).Append(",\"numParams\":").Append(c.NumParams)
                .Append(",\"type\":").Append(type).Append('}');
            ctorJson.Add(sb.ToString());
        }
        var recJson = new List<string>();
        foreach (RecursorInfo r in recursorVals)
        {
            int name = DumpName(r.Name);
            int[] lps = DumpUparams(r.LevelParams);
            int type = DumpExpr(r.Type);
            int[] all = DumpNames(r.All);
            var rules = new List<string>();
            foreach (RecursorRule rule in r.Rules)
            {
                int ctor = DumpName(rule.Ctor);
                int rhs = DumpExpr(rule.Rhs);
                rules.Add($"{{\"ctor\":{ctor},\"nfields\":{rule.NumFields},\"rhs\":{rhs}}}");
            }
            var sb = new StringBuilder("{\"all\":");
            IntArray(sb, all).Append(",\"isUnsafe\":").Append(Bool(r.IsUnsafe)).Append(",\"k\":").Append(Bool(r.K)).Append(",\"levelParams\":");
            IntArray(sb, lps).Append(",\"name\":").Append(name).Append(",\"numIndices\":").Append(r.NumIndices).Append(",\"numMinors\":").Append(r.NumMinors)
                .Append(",\"numMotives\":").Append(r.NumMotives).Append(",\"numParams\":").Append(r.NumParams).Append(",\"rules\":[")
                .AppendJoin(',', rules).Append("],\"type\":").Append(type).Append('}');
            recJson.Add(sb.ToString());
        }
        Begin().Append("{\"inductive\":{\"ctors\":[").AppendJoin(',', ctorJson).Append("],\"recs\":[").AppendJoin(',', recJson)
            .Append("],\"types\":[").AppendJoin(',', types).Append("]}}");
        EndLine();
    }

    /// <summary>What the reference's <c>recursorMap</c> holds for <paramref name="ind"/>: the recursors whose <c>all</c> lists it.</summary>
    private IEnumerable<Name> RecursorsOf(Name ind)
    {
        // candidates are named after any type of the block, so ask for each type the base type's block holds
        var block = _find(ind) as InductiveInfo;
        foreach (Name t in block?.All ?? [ind])
        {
            foreach (Name r in _recursorCandidates(t))
            {
                if (_find(r) is RecursorInfo rec && Array.IndexOf(rec.All, ind) >= 0)
                {
                    yield return r;
                }
            }
        }
    }

    /// <summary><c>dumpDeps</c>: every constant <paramref name="e"/> uses, in <c>Expr.getUsedConstants</c> order.</summary>
    private void DumpDeps(Expr e)
    {
        foreach (Name c in UsedConstants(e))
        {
            DumpConstant(c);
        }
    }

    /// <summary>
    /// <c>Expr.getUsedConstants</c>: each constant once, in the order <c>foldConsts</c> meets it (a binder's type before its
    /// body, a function before its argument, a projection's structure name before the projected term).
    /// </summary>
    public static List<Name> UsedConstants(Expr e)
    {
        var found = new List<Name>();
        var seenConsts = new HashSet<Name>();
        var visited = new HashSet<Expr>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<Expr>();
        stack.Push(e);
        while (stack.Count > 0)
        {
            Expr t = stack.Pop();
            if (!visited.Add(t))
            {
                continue;
            }
            switch (t)
            {
                case BindingExpr b:
                    stack.Push(b.Body);
                    stack.Push(b.Domain);
                    break;
                case LetExpr l:
                    stack.Push(l.Body);
                    stack.Push(l.Value);
                    stack.Push(l.Type);
                    break;
                case AppExpr a:
                    stack.Push(a.Arg);
                    stack.Push(a.Fn);
                    break;
                case ProjExpr p:
                    if (seenConsts.Add(p.StructName))
                    {
                        found.Add(p.StructName);
                    }
                    stack.Push(p.Struct);
                    break;
                case ConstExpr c:
                    if (seenConsts.Add(c.Name))
                    {
                        found.Add(c.Name);
                    }
                    break;
            }
        }
        return found;
    }

    // ------------------------------------------------------------------ JSON

    private void WriteMetadata(string leanVersion, string gitHash)
    {
        Begin().Append("{\"meta\":{\"exporter\":{\"name\":\"lean4export\",\"version\":\"3.1.0\"},\"format\":{\"version\":\"3.1.0\"},\"lean\":{\"githash\":");
        JsonString(gitHash).Append(",\"version\":");
        JsonString(leanVersion).Append("}}}");
        EndLine();
    }

    private StringBuilder Begin()
    {
        _line.Clear();
        return _line;
    }

    private void EndLine()
    {
        _line.Append('\n');
        _out.Write(_line);
    }

    private StringBuilder JsonString(string s) => JsonString(_line, s);

    /// <summary><c>Json.renderString</c>: escapes <c>"</c>, <c>\</c>, <c>\n</c>, <c>\r</c>, and other characters below U+0020 as <c>\u00xx</c>.</summary>
    internal static StringBuilder JsonString(StringBuilder sb, string s)
    {
        sb.Append('"');
        foreach (char c in s)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                default:
                    if (c < 0x20)
                    {
                        sb.Append("\\u").Append(((int)c).ToString("x4", System.Globalization.CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        sb.Append(c);
                    }
                    break;
            }
        }
        return sb.Append('"');
    }

    private StringBuilder IntArray(int[] xs) => IntArray(_line, xs);

    private static StringBuilder IntArray(StringBuilder sb, int[] xs)
    {
        sb.Append('[');
        for (int i = 0; i < xs.Length; i++)
        {
            if (i > 0)
            {
                sb.Append(',');
            }
            sb.Append(xs[i]);
        }
        return sb.Append(']');
    }

    private StringBuilder Hints(ReducibilityHints h) => h switch
    {
        ReducibilityHints.OpaqueHints => _line.Append("\"opaque\""),
        ReducibilityHints.AbbrevHints => _line.Append("\"abbrev\""),
        ReducibilityHints.RegularHints r => _line.Append("{\"regular\":").Append(r.Height).Append('}'),
        _ => throw new InvalidOperationException("unknown reducibility hints"),
    };

    private static string Bool(bool b) => b ? "true" : "false";

    private static string BinderInfoName(BinderInfo bi) => bi switch
    {
        BinderInfo.Implicit => "implicit",
        BinderInfo.StrictImplicit => "strictImplicit",
        BinderInfo.InstImplicit => "instImplicit",
        _ => "default",
    };

    private static string SafetyName(DefinitionSafety s) => s switch
    {
        DefinitionSafety.Unsafe => "unsafe",
        DefinitionSafety.Partial => "partial",
        _ => "safe",
    };

    private static string QuotKindName(QuotKind k) => k switch
    {
        QuotKind.Type => "type",
        QuotKind.Ctor => "ctor",
        QuotKind.Lift => "lift",
        _ => "ind",
    };
}
