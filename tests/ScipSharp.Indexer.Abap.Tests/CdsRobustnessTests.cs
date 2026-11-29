using System.Text;
using ScipSharp.Cli.Linting;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Malformed, very large and very deep CDS, BDEF, DCLS and SRVD sources: the indexer must finish quickly on a small stack,
/// index what it can and stay lint-clean.
/// </summary>
public class CdsRobustnessTests
{
    private static string NewProject()
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-cds-robustness-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        return root;
    }

    private static void Add(string root, string name, string text) => File.WriteAllText(Path.Combine(root, "src", name), text);

    /// <summary>Indexes on a 1 MB stack within the limit.</summary>
    private static Index IndexWithin(string root, TimeSpan limit)
    {
        Index? index = null;
        Exception? error = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    index = IndexerTests.Build(root);
                }
#pragma warning disable CA1031
                catch (Exception e)
#pragma warning restore CA1031
                {
                    error = e;
                }
            },
            1024 * 1024)
        { IsBackground = true };
        thread.Start();
        try
        {
            if (!thread.Join(limit))
            {
                throw new TimeoutException($"indexing took longer than {limit}");
            }

            if (error != null)
            {
                throw new InvalidOperationException("indexing failed", error);
            }

            return index!;
        }
        finally
        {
            if (!thread.IsAlive)
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    [Test]
    public async Task MalformedSourcesAreSkipped()
    {
        var root = NewProject();
        Add(root, "zi_broken.ddls.asddls", "define view entity ZI_Broken as select from { key ( , }} ;; @@");
        Add(root, "zi_half.ddls.asddls", "@EndUserText.label: 'Half'\ndefine root view entity ZI_Half as select from ztab { key a,");
        Add(root, "zc_broken.ddlx.asddlxs", "annotate entity with { ;");
        Add(root, "zi_broken.bdef.asbdef", "managed implementation in class ; define behavior for { {");
        Add(root, "zi_broken.dcls.asdcls", "define role { grant select on where ( ( = aspect pfcg_auth( ;");
        Add(root, "zui_broken.srvd.srvdsrv", "define service { expose as ; expose");
        Add(root, "zui_broken.srvb.xml", "<?xml version=\"1.0\"?><abapGit><not closed>");
        Add(root, "zempty.ddls.asddls", "");
        Add(root, "zempty.bdef.asbdef", "");
        Add(root, "zi_ok.ddls.asddls", "define view entity ZI_Ok as select from ZI_Half { key a }");

        var index = IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
        await Assert.That(index.Documents.SelectMany(d => d.Symbols).Any(s => s.Symbol.EndsWith(" ZI_OK#", StringComparison.Ordinal))).IsTrue();
    }

    public static IEnumerable<string> Shapes() => ["parens", "case", "arith", "annotation", "condition", "path"];

    [Test]
    [MethodDataSource(nameof(Shapes))]
    public async Task DeepCdsDoesNotOverflowTheStack(string shape)
    {
        const int n = 5000;
        var element = shape switch
        {
            "parens" => string.Concat(Enumerable.Repeat("( ", n)) + "a" + string.Concat(Enumerable.Repeat(" )", n)) + " as x",
            "case" => string.Concat(Enumerable.Repeat("case when a = 1 then ", n)) + "1" + string.Concat(Enumerable.Repeat(" else 2 end", n)) + " as x",
            "arith" => string.Join(" + ", Enumerable.Range(0, n).Select(i => $"a * {i}")) + " as x",
            "annotation" => "@A: " + string.Concat(Enumerable.Repeat("{ b: ", n)) + "1" + string.Concat(Enumerable.Repeat(" }", n)) + "\n a",
            "condition" => "a",
            _ => "_a" + string.Concat(Enumerable.Repeat("._a", n)) + ".b as x",
        };
        var where = shape == "condition" ? " where " + string.Join(" and ", Enumerable.Range(0, n).Select(i => $"a = {i}")) : "";
        var root = NewProject();
        Add(root, "zi_deep.ddls.asddls", $"define view entity ZI_Deep as select from ztab association to ZI_Deep as _a on _a.a = $projection.a {{ key a, {element} }}{where}");
        Add(root, "zi_other.ddls.asddls", "define view entity ZI_Other as select from ZI_Deep { key a }");

        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
        await Assert.That(index.Documents.Any(d => d.RelativePath == "src/zi_other.ddls.asddls")).IsTrue();
    }

    [Test]
    public async Task ManyElementsAreIndexedQuickly()
    {
        const int n = 3000;
        var root = NewProject();
        var view = new StringBuilder("@EndUserText.label: 'Wide'\ndefine view entity ZI_Wide as select from ztab as t\n  association [0..1] to ZI_Wide as _Self on $projection.f0 = _Self.f0\n{\n");
        for (var i = 0; i < n; i++)
        {
            view.Append("  @EndUserText.label: 'Field ").Append(i).Append("'\n  ").Append(i == 0 ? "key " : "").Append("t.field").Append(i).Append(" as f").Append(i).Append(",\n");
        }

        view.Append("  _Self\n}\n");
        Add(root, "zi_wide.ddls.asddls", view.ToString());
        var bdef = new StringBuilder("managed implementation in class zbp_wide unique;\ndefine behavior for ZI_Wide alias Wide\n{\n  field ( readonly ) ");
        bdef.Append(string.Join(", ", Enumerable.Range(0, n).Select(i => "f" + i))).Append(";\n");
        for (var i = 0; i < 500; i++)
        {
            bdef.Append("  action a").Append(i).Append(" result [1] $self;\n");
        }

        Add(root, "zi_wide.bdef.asbdef", bdef.Append("}\n").ToString());

        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        var symbols = index.Documents.SelectMany(d => d.Symbols).Select(s => s.Symbol).ToHashSet();
        await Assert.That(symbols.Contains($"scip-abap abap {Path.GetFileName(root)} . ZI_WIDE#F{n - 1}.") || symbols.Any(s => s.EndsWith($"ZI_WIDE#F{n - 1}.", StringComparison.Ordinal))).IsTrue();
        await Assert.That(symbols.Any(s => s.EndsWith("ZI_WIDE#A499().", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task ViewsOnViewsAreNotWalkedPerPath()
    {
        // each view joins the two before it and exposes their association: 2^40 paths down to the one that defines it
        const int n = 40;
        var root = NewProject();
        Add(root, "zv0.ddls.asddls", "define view entity ZV0 as select from ztab association to ZTARGET as _x on _x.k = $projection.k { key k, _x }");
        Add(root, "zv1.ddls.asddls", "define view entity ZV1 as select from ZV0 { key k, _x }");
        for (var i = 2; i < n; i++)
        {
            Add(root, $"zv{i}.ddls.asddls", $"define view entity ZV{i} as select from ZV{i - 1} as a inner join ZV{i - 2} as b on a.k = b.k {{ key a.k, a._x, _x.k as xk }}");
        }

        var index = IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
        await Assert.That(index.Documents.Any(d => d.RelativePath == $"src/zv{n - 1}.ddls.asddls" && d.Occurrences.Any(o => o.Symbol.EndsWith("ZTARGET#K.", StringComparison.Ordinal)))).IsTrue();
    }

    [Test]
    public async Task CyclicEntitiesTerminate()
    {
        var root = NewProject();
        Add(root, "zi_a.ddls.asddls", "define view entity ZI_A as select from ZI_B association to ZI_B as _B on _B.x = $projection.x { key x, _B._A._B._A.x as y, _B }");
        Add(root, "zi_b.ddls.asddls", "define view entity ZI_B as select from ZI_A association to ZI_A as _A on _A.x = $projection.x { key x, _A }");
        Add(root, "zc_a.ddls.asddls", "define view entity ZC_A as projection on ZC_B { key x, _A }");
        Add(root, "zc_b.ddls.asddls", "define view entity ZC_B as projection on ZC_A { key x, _A }");
        Add(root, "zcl_use.clas.abap", "CLASS zcl_use DEFINITION PUBLIC.\n  PUBLIC SECTION.\n    DATA a TYPE zi_a.\n    DATA c TYPE zc_a.\nENDCLASS.\nCLASS zcl_use IMPLEMENTATION.\nENDCLASS.\n");

        var index = IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
    }
}
