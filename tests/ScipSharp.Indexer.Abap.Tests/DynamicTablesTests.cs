using System.Text;
using ScipSharp.Cli.Linting;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Dynamic ABAP whose operand comes from a database column: the provenance link to the column and the possible targets read
/// from the table contents in the repository (abapGit's <c>data/*.tabu.json</c>, BC Sets). testdata/dynamic-tables is the fixture
/// with golden snapshots; the other tests index generated projects.
/// </summary>
public class DynamicTablesTests
{
    private const string Package = "scip-abap abap dynamic-tables . ";
    private const string External = "scip-abap abap . . ";

    private static string Fixture => Path.Combine(AppContext.BaseDirectory, "testdata", "dynamic-tables");

    private static string SourceGoldens([System.Runtime.CompilerServices.CallerFilePath] string path = "") =>
        Path.Combine(Path.GetDirectoryName(path)!, "testdata", "dynamic-tables-snapshots");

    private static readonly Lazy<Index> Built = new(() => IndexerTests.Build(Fixture));

    public static IEnumerable<string> Documents() =>
        Directory.EnumerateFiles(Fixture, "*", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(Fixture, p).Replace(Path.DirectorySeparatorChar, '/')).Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Documents))]
    public async Task MatchesGoldenSnapshot(string relativePath)
    {
        var golden = Path.Combine(SourceGoldens(), relativePath);
        var doc = Built.Value.Documents.SingleOrDefault(d => d.RelativePath == relativePath)?.Clone();
        var update = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";
        if (doc == null)
        {
            if (update && File.Exists(golden))
            {
                File.Delete(golden);
            }

            await Assert.That(File.Exists(Path.Combine(Fixture + "-snapshots", relativePath))).IsFalse();
            return;
        }

        var actual = SnapshotFormatter.FormatSnapshot(doc, "*", SymbolFormatter.Verbose, Path.Combine(Fixture, relativePath));
        await Assert.That(actual.Errors).IsEmpty();
        if (update)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(golden)!);
            await File.WriteAllTextAsync(golden, actual.Text);
        }

        var expected = await File.ReadAllTextAsync(update ? golden : Path.Combine(Fixture + "-snapshots", relativePath));
        await Assert.That(actual.Text).IsEqualTo(expected);
    }

    [Test]
    public async Task FixtureIsLintClean() =>
        await Assert.That(IndexLinter.Lint(Built.Value).Select(d => d.ToString()).ToList()).IsEmpty();

    // ------------------------------------------------------------------ helpers
    /// <summary>The symbols of the occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the line containing <paramref name="line"/>.</summary>
    private static List<string> At(Index index, string root, string file, string line, string text, int nth = 0) =>
        AtIn(index, File.ReadAllText(Path.Combine(root, file)), file, line, text, nth);

    private static List<string> AtIn(Index index, string source, string file, string line, string text, int nth = 0)
    {
        var document = index.Documents.Single(d => d.RelativePath == file);
        var rows = source.Split('\n');
        var row = Array.FindIndex(rows, r => r.Contains(line, StringComparison.Ordinal));
        if (row < 0)
        {
            throw new InvalidOperationException($"no line with '{line}'");
        }

        var column = -1;
        for (var i = 0; i <= nth; i++)
        {
            column = rows[row].IndexOf(text, column + 1, StringComparison.Ordinal);
        }

        if (column < 0)
        {
            throw new InvalidOperationException($"no '{text}' on '{line}'");
        }

        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                                  && r.End.Line == row && r.End.Character == column + text.Length).Select(o => o.Symbol)];
    }

    private static List<string> Dispatcher(string line, string text, int nth = 0) =>
        At(Built.Value, Fixture, "src/zcl_dt_dispatcher.clas.abap", line, text, nth);

    /// <summary>The symbols at the spelling, without the locals (the read of the variable).</summary>
    private static List<string> Linked(List<string> symbols) => [.. symbols.Where(s => !s.StartsWith("local ", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];

    private static string P(string descriptors) => Package + descriptors;

    // ------------------------------------------------------------------ the fixture: flows
    [Test]
    public async Task SelectSingleFieldIntoAVariableLinksTheColumnAndTheRowsValue()
    {
        await Assert.That(Linked(Dispatcher("CREATE OBJECT lo TYPE (lv_class).", "lv_class")))
            .IsEquivalentTo([P("ZCL_DT_HANDLER_A#"), P("ZDISPATCH#HANDLER_CLASS.")]);
    }

    [Test]
    public async Task IntoAListIsPositional()
    {
        await Assert.That(Linked(Dispatcher("CALL METHOD (lv_class)=>(lv_method)", "lv_class")))
            .IsEquivalentTo([P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS.")]);
        await Assert.That(Linked(Dispatcher("CALL METHOD (lv_class)=>(lv_method)", "lv_method")))
            .IsEquivalentTo([P("ZCL_DT_HANDLER_B#RUN()."), P("ZDISPATCH#METHOD_NAME.")]);
    }

    [Test]
    public async Task ComponentsOfASelectedRowAreColumns()
    {
        await Assert.That(Linked(Dispatcher("SUBMIT (ls_row-program)", "program")))
            .IsEquivalentTo([P("ZDISPATCH#PROGRAM."), P("ZDT_TARGET/")]);
        await Assert.That(Linked(Dispatcher("PERFORM (ls_row-form_name)", "form_name")))
            .IsEquivalentTo([P("ZDISPATCH#FORM_NAME."), P("ZDT_TARGET/DO_IT().")]);
        await Assert.That(Linked(Dispatcher("PERFORM (ls_row-form_name)", "program")))
            .IsEquivalentTo([P("ZDISPATCH#PROGRAM."), P("ZDT_TARGET/")]);
        await Assert.That(Linked(Dispatcher("FROM (ls_row-table_name)", "table_name")))
            .IsEquivalentTo([P("ZDISPATCH#TABLE_NAME."), P("ZDT_LOG#")]);
        await Assert.That(Linked(Dispatcher("CALL FUNCTION ls_fm-fm.", "fm", nth: 1)))
            .IsEquivalentTo([P("ZCL_DT_DISPATCHER#TY_FM#FM."), P("ZDISPATCH#FUNCTION_NAME."), P("Z_DT_HANDLE().")]);
    }

    [Test]
    public async Task RowsOfATableAreFollowedThroughLoopsReadsAndTableExpressions()
    {
        string[] both = [P("ZCL_DT_HANDLER_A#"), P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS.")];
        await Assert.That(Linked(Dispatcher("(ls_loop-handler_class)", "handler_class"))).IsEquivalentTo(both);
        await Assert.That(Linked(Dispatcher("(ls_read-handler_class)", "handler_class"))).IsEquivalentTo(both);
        await Assert.That(Linked(Dispatcher("(lt_rows[ 1 ]-handler_class)", "handler_class"))).IsEquivalentTo(both);
        await Assert.That(Linked(Dispatcher("TYPE (lv_optional)", "lv_optional"))).IsEquivalentTo(both);
        await Assert.That(Linked(Dispatcher("CALL FUNCTION <ls_row>-function_name", "function_name")))
            .IsEquivalentTo([P("ZDISPATCH#FUNCTION_NAME."), P("Z_DT_HANDLE().")]);
        await Assert.That(Linked(Dispatcher("SUBMIT (lr_row->program)", "program"))).IsEquivalentTo([P("ZDISPATCH#PROGRAM."), P("ZDT_TARGET/")]);
    }

    [Test]
    public async Task CopiesJoinsCdsAndSeveralSourcesAreFollowed()
    {
        var copied = File.ReadAllText(Path.Combine(Fixture, "src/zcl_dt_dispatcher.clas.abap"));
        await Assert.That(copied).Contains("lv_class = ls_row-handler_class.");
        await Assert.That(Linked(Dispatcher("    lv_class = ls_row-handler_class.", "handler_class")))
            .IsEquivalentTo([P("ZDISPATCH#HANDLER_CLASS.")]);
        await Assert.That(Linked(Dispatcher("(ls_joined-handler)", "handler")))
            .IsEquivalentTo([P("ZCL_DT_HANDLER_A#"), P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS.")]);
        await Assert.That(Linked(Dispatcher("(ls_joined-fallback)", "fallback"))).IsEquivalentTo([P("ZDISPATCH_CFG#CLASS_NAME.")]);
    }

    [Test]
    public async Task TheMethodsOfTheFixtureLinkWhatTheyShould()
    {
        // each method's CREATE OBJECT / SUBMIT line, by the method it is in
        var expected = new Dictionary<string, string[]>
        {
            ["copied"] = [P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS.")],
            ["from_cds"] = [P("ZI_DT_DISPATCH#HANDLERCLASS.")],
            ["two_sources"] = [P("ZCL_DT_HANDLER_A#"), P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS."), P("ZDT_ROUTE#TARGET_CLASS.")],
            ["without_contents"] = [P("ZDISPATCH_CFG#CLASS_NAME.")],
            ["external_table"] = [External + "T000#MTEXT."],
            ["from_bc_set"] = [P("ZCL_DT_HANDLER_B#"), P("ZDT_ROUTE#TARGET_CLASS.")],
            ["any_event"] = [P("ZCL_DT_HANDLER_A#"), P("ZCL_DT_HANDLER_B#"), P("ZDISPATCH#HANDLER_CLASS.")],
            ["old_syntax"] = [P("ZDISPATCH#PROGRAM."), P("ZDT_TARGET/")],

            // nothing comes certainly from the database
            ["parameter"] = [P("ZCL_DT_DISPATCHER#PARAMETER().(IV_CLASS)")],
            ["concatenated"] = [],
            ["reassigned"] = [],
            ["attribute"] = [P("ZCL_DT_DISPATCHER#MV_CLASS.")],
        };
        var document = Built.Value.Documents.Single(d => d.RelativePath == "src/zcl_dt_dispatcher.clas.abap");
        var rows = File.ReadAllText(Path.Combine(Fixture, "src/zcl_dt_dispatcher.clas.abap")).Split('\n');
        foreach (var (method, symbols) in expected)
        {
            var start = Array.FindIndex(rows, r => r.Trim() == $"METHOD {method}.");
            var row = Array.FindIndex(rows, start, r => r.Contains("CREATE OBJECT lo TYPE (", StringComparison.Ordinal) || r.Contains("SUBMIT (", StringComparison.Ordinal));
            var open = rows[row].IndexOf('(', StringComparison.Ordinal) + 1;
            var close = rows[row].IndexOf(')', open);
            var found = document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == open && r.End.Character == close)
                .Select(o => o.Symbol).Where(s => !s.StartsWith("local ", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToList();
            await Assert.That(found).IsEquivalentTo(symbols).Because(method);
        }
    }

    [Test]
    public async Task AFieldSymbolThatWritesTheRowsStopsTheFlow()
    {
        var rows = File.ReadAllText(Path.Combine(Fixture, "src/zcl_dt_dispatcher.clas.abap")).Split('\n');
        var start = Array.FindIndex(rows, r => r.Trim() == "METHOD written_through_alias.");
        var row = Array.FindIndex(rows, start, r => r.Contains("(ls_row-handler_class)", StringComparison.Ordinal));
        var column = rows[row].IndexOf("handler_class", StringComparison.Ordinal);
        var document = Built.Value.Documents.Single(d => d.RelativePath == "src/zcl_dt_dispatcher.clas.abap");
        var found = document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column).Select(o => o.Symbol).ToList();

        // the component is still the column (a static link), but no value is a possible target
        await Assert.That(found).IsEquivalentTo([P("ZDISPATCH#HANDLER_CLASS.")]);
    }

    // ------------------------------------------------------------------ the fixture: table contents
    [Test]
    public async Task TheContentsAreIndexedWhereTheyResolve()
    {
        const string data = "data/zdispatch.tabu.json";
        await Assert.That(At(Built.Value, Fixture, data, "\"handler_class\": \"ZCL_DT_HANDLER_A\"", "handler_class")).IsEquivalentTo([P("ZDISPATCH#HANDLER_CLASS.")]);
        await Assert.That(At(Built.Value, Fixture, data, "\"handler_class\": \"ZCL_DT_HANDLER_A\"", "ZCL_DT_HANDLER_A")).IsEquivalentTo([P("ZCL_DT_HANDLER_A#")]);
        await Assert.That(At(Built.Value, Fixture, data, "\"program\": \"ZDT_TARGET\"", "ZDT_TARGET")).IsEquivalentTo([P("ZDT_TARGET/")]);
        await Assert.That(At(Built.Value, Fixture, data, "\"table_name\": \"ZDT_LOG\"", "ZDT_LOG")).IsEquivalentTo([P("ZDT_LOG#")]);

        // values that name nothing in the sources are not linked
        await Assert.That(At(Built.Value, Fixture, data, "ZCL_DOES_NOT_EXIST", "ZCL_DOES_NOT_EXIST")).IsEmpty();
        await Assert.That(At(Built.Value, Fixture, data, "ZNOT_THERE", "ZNOT_THERE")).IsEmpty();
        await Assert.That(Built.Value.ExternalSymbols.Any(s => s.Symbol.Contains("ZCL_DOES_NOT_EXIST", StringComparison.Ordinal))).IsFalse();

        const string bcSet = "src/zdt_routes.scp1.xml";
        await Assert.That(At(Built.Value, Fixture, bcSet, "<VALUE>ZCL_DT_HANDLER_B</VALUE>", "ZCL_DT_HANDLER_B")).IsEquivalentTo([P("ZCL_DT_HANDLER_B#")]);
        await Assert.That(At(Built.Value, Fixture, bcSet, "<FIELDNAME>TARGET_CLASS</FIELDNAME>", "TARGET_CLASS")).IsEquivalentTo([P("ZDT_ROUTE#TARGET_CLASS.")]);
        await Assert.That(Built.Value.Documents.Single(d => d.RelativePath == data).Language).IsEqualTo("json");
    }

    // ------------------------------------------------------------------ generated projects
    private const string HandlerTemplate = """
        CLASS $NAME DEFINITION PUBLIC CREATE PUBLIC.
          PUBLIC SECTION.
            CLASS-METHODS run.
        ENDCLASS.
        CLASS $NAME IMPLEMENTATION.
          METHOD run.
          ENDMETHOD.
        ENDCLASS.
        """;

    /// <summary>A project with the fixture's ZDISPATCH, the handler classes zcl_h0 … and a program zp.</summary>
    private static string NewProject(string program, int handlers = 2)
    {
        var root = RobustnessTests.NewProject();
        File.Copy(Path.Combine(Fixture, "src", "zdispatch.tabl.xml"), Path.Combine(root, "src", "zdispatch.tabl.xml"));
        for (var i = 0; i < handlers; i++)
        {
            File.WriteAllText(Path.Combine(root, "src", $"zcl_h{i}.clas.abap"), HandlerTemplate.Replace("$NAME", $"zcl_h{i}", StringComparison.Ordinal));
        }

        RobustnessTests.AddProgram(root, "zp", program);
        Directory.CreateDirectory(Path.Combine(root, "data"));
        return root;
    }

    private static string Rows(IEnumerable<(string Event, string Handler)> rows) =>
        "[\n" + string.Join(",\n", rows.Select(r => $"  {{\n    \"mandt\": \"000\",\n    \"event\": \"{r.Event}\",\n    \"handler_class\": \"{r.Handler}\"\n  }}")) + "\n]\n";

    private const string Program = """
        REPORT zp.
        START-OF-SELECTION.
          PERFORM run.
        FORM run.
          DATA lo TYPE REF TO object.
          SELECT SINGLE handler_class FROM zdispatch WHERE event = 'E1' AND handler_class <> 'X' INTO @DATA(lv_one).
          CREATE OBJECT lo TYPE (lv_one).
          SELECT handler_class FROM zdispatch WHERE event = 'E1' OR event = 'E2' INTO @DATA(lv_loop).
            CREATE OBJECT lo TYPE (lv_loop).
          ENDSELECT.
          SELECT SINGLE handler_class FROM zdispatch WHERE handler_class = 'ZCL_H0' INTO @DATA(lv_nonkey).
          CREATE OBJECT lo TYPE (lv_nonkey).
        ENDFORM.
        """;

    private static List<string> Targets(Index index, string root, string source, string line, string text)
    {
        var package = "scip-abap abap " + Path.GetFileName(root) + " . ";
        return [.. AtIn(index, source, "src/zp.prog.abap", line, text).Where(s => s.StartsWith(package + "ZCL_H", StringComparison.Ordinal)).Select(s => s[package.Length..]).Order(StringComparer.Ordinal)];
    }

    [Test]
    public async Task KeyConditionsJoinedByAndFilterTheRowsOthersDoNot()
    {
        var root = NewProject(Program, handlers: 3);
        File.WriteAllText(Path.Combine(root, "data", "zdispatch.tabu.json"), Rows([("E1", "ZCL_H0"), ("E2", "ZCL_H1"), ("e3", "zcl_h2")]));
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(Targets(index, root, Program, "TYPE (lv_one)", "lv_one")).IsEquivalentTo(["ZCL_H0#"]);
        await Assert.That(Targets(index, root, Program, "TYPE (lv_loop)", "lv_loop")).IsEquivalentTo(["ZCL_H0#", "ZCL_H1#", "ZCL_H2#"]);
        await Assert.That(Targets(index, root, Program, "TYPE (lv_nonkey)", "lv_nonkey")).IsEquivalentTo(["ZCL_H0#", "ZCL_H1#", "ZCL_H2#"]);
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
    }

    [Test]
    public async Task CopiesInACycleAndLongChainsEnd()
    {
        var source = new StringBuilder("""
            REPORT zp.
            START-OF-SELECTION.
              PERFORM run.
            FORM run.
              DATA lo TYPE REF TO object.
              DATA lv_a TYPE string.
              DATA lv_b TYPE string.
              lv_a = lv_b.
              lv_b = lv_a.
              CREATE OBJECT lo TYPE (lv_a).
              SELECT SINGLE handler_class FROM zdispatch INTO @DATA(lv0).

            """);
        for (var i = 1; i <= 40; i++)
        {
            source.Append($"  DATA(lv{i}) = lv{i - 1}.\n");
        }

        source.Append("  CREATE OBJECT lo TYPE (lv3).\n  CREATE OBJECT lo TYPE (lv40).\nENDFORM.\n");
        var root = NewProject(source.ToString());
        File.WriteAllText(Path.Combine(root, "data", "zdispatch.tabu.json"), Rows([("E1", "ZCL_H0")]));
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(Targets(index, root, source.ToString(), "TYPE (lv_a)", "lv_a")).IsEmpty();
        await Assert.That(Targets(index, root, source.ToString(), "TYPE (lv3)", "lv3")).IsEquivalentTo(["ZCL_H0#"]);

        // beyond the depth of copies followed: nothing, and quickly
        await Assert.That(Targets(index, root, source.ToString(), "TYPE (lv40)", "lv40")).IsEmpty();
    }

    [Test]
    public async Task ManyRowsAndManyDistinctValuesAreCapped()
    {
        const int handlers = 60;
        var root = NewProject(Program, handlers);
        File.WriteAllText(Path.Combine(root, "data", "zdispatch.tabu.json"),
            Rows(Enumerable.Range(0, 100_000).Select(i => ($"E{i}", $"ZCL_H{i % handlers}"))));
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(60));

        // E1 is a key: one row; OR: every row, at most 50 values
        await Assert.That(Targets(index, root, Program, "TYPE (lv_one)", "lv_one")).IsEquivalentTo(["ZCL_H1#"]);
        await Assert.That(Targets(index, root, Program, "TYPE (lv_loop)", "lv_loop").Count).IsEqualTo(50);
        var data = index.Documents.Single(d => d.RelativePath == "data/zdispatch.tabu.json");
        await Assert.That(data.Occurrences.Count).IsLessThan(50 * 20 + 100);
    }

    [Test]
    public async Task HugeMalformedAndUnexpectedContentsAreSkipped()
    {
        var root = NewProject(Program);
        Directory.CreateDirectory(Path.Combine(root, "data", "more"));

        // larger than the limit: not read
        using (var huge = new StreamWriter(Path.Combine(root, "data", "zdispatch.tabu.json")))
        {
            huge.Write("[\n");
            for (var i = 0; i < 400_000; i++)
            {
                huge.Write($"  {{ \"mandt\": \"000\", \"event\": \"E{i}\", \"handler_class\": \"ZCL_H0\" }},\n");
            }

            huge.Write("  { \"event\": \"LAST\", \"handler_class\": \"ZCL_H1\" }\n]\n");
        }

        // malformed, an object, nested values, deep nesting: no rows, nothing throws
        File.WriteAllText(Path.Combine(root, "data", "more", "zbroken1.tabu.json"), "[ { \"handler_class\": \"ZCL_H0\", ");
        File.WriteAllText(Path.Combine(root, "data", "more", "zbroken2.tabu.json"), "{ \"handler_class\": \"ZCL_H0\" }");
        File.WriteAllText(Path.Combine(root, "data", "more", "zbroken3.tabu.json"), new string('[', 5000) + new string(']', 5000));
        File.WriteAllText(Path.Combine(root, "data", "more", "zbroken4.tabu.json"), "[ { \"x\": { \"y\": [1, 2] }, \"handler_class\": \"ZCL_H1\" }, 3 ]");
        File.WriteAllText(Path.Combine(root, "src", "zbroken.scp1.xml"), "<?xml version=\"1.0\"?><!DOCTYPE x [<!ENTITY e \"x\">]><SCP1><SCPRVALS><SCPRVALS>&e;</SCPRVALS>");
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(60));

        // the column is still linked: the provenance does not need the contents
        var package = "scip-abap abap " + Path.GetFileName(root) + " . ";
        await Assert.That(AtIn(index, Program, "src/zp.prog.abap", "TYPE (lv_one)", "lv_one")).Contains(package + "ZDISPATCH#HANDLER_CLASS.");
        await Assert.That(Targets(index, root, Program, "TYPE (lv_loop)", "lv_loop")).IsEmpty();
        await Assert.That(index.Documents.Any(d => d.RelativePath.EndsWith(".tabu.json", StringComparison.Ordinal))).IsFalse();
        await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
    }

    [Test]
    public async Task ThousandsOfFlowsAreFollowedInLinearTime()
    {
        const int n = 2000;
        var source = new StringBuilder("REPORT zp.\nSTART-OF-SELECTION.\n  PERFORM run.\nFORM run.\n  DATA lo TYPE REF TO object.\n  SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"  LOOP AT lt_rows INTO DATA(ls_{i}).\n    DATA(lv_{i}) = ls_{i}-handler_class.\n    CREATE OBJECT lo TYPE (lv_{i}).\n  ENDLOOP.\n");
        }

        source.Append("ENDFORM.\n");
        var root = NewProject(source.ToString());
        File.WriteAllText(Path.Combine(root, "data", "zdispatch.tabu.json"), Rows([("E1", "ZCL_H0"), ("E2", "ZCL_H1")]));
        var index = RobustnessTests.IndexWithin(root, TimeSpan.FromSeconds(90), stackSize: 16 * 1024 * 1024);
        var package = "scip-abap abap " + Path.GetFileName(root) + " . ";
        var occurrences = index.Documents.Single(d => d.RelativePath == "src/zp.prog.abap").Occurrences;
        await Assert.That(occurrences.Count(o => o.Symbol == package + "ZCL_H1#")).IsEqualTo(n);
    }
}
