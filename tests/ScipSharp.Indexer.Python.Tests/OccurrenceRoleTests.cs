#pragma warning disable CS0618 // Occurrence.Range is deprecated in scip.proto but is what scip-python emits.
using ScipSharp.Indexer.Python.Project;

namespace ScipSharp.Indexer.Python.Tests;

/// <summary>
/// The roles the indexer gives a reference: each test looks at the occurrences spanning exactly one name of a small generated
/// project and checks the <see cref="OccurrenceRole"/>s and the upstream access roles they carry, and which must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Lib = """
        class Error(Exception):
            pass


        class Other(Exception):
            pass


        class Service:
            count = 0

            def __init__(self):
                self.value = 1

            def work(self):
                return self.value


        def helper(x):
            return x


        LIMIT = 10
        """;

    private const string Main = """
        from lib import Error, Other, Service, helper, LIMIT
        import lib

        total = 0
        svc = Service()
        svc2 = lib.Service()
        svc.work()
        helper(LIMIT)
        callback = helper
        total = LIMIT
        total += 1
        svc.value = 2
        svc.value += svc.count
        a, b = 1, 2
        for a in range(3):
            pass
        print(len([total]))
        d = dict()
        d["k"] = total
        total: int
        func_ref = svc.work
        del total


        def run(err: Error, n=total) -> Service:
            try:
                raise Error("x")
            except Error:
                raise
            except (Other, ValueError) as e:
                raise e
            try:
                raise Other
            except Exception:
                pass
            run(err=err)
            return svc
        """;

    private const OccurrenceRole None = OccurrenceRole.UnspecifiedOccurrenceRole;
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private static readonly Lazy<(Index Index, Dictionary<string, string> Sources)> Built = new(() => Run(("lib.py", Lib), ("main.py", Main)));

    private static (Index, Dictionary<string, string>) Run(params (string Name, string Text)[] files)
    {
        var dir = Path.Combine(Path.GetTempPath(), "scip-python-roles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (var (name, text) in files)
            {
                File.WriteAllText(Path.Combine(dir, name), text);
            }

            var output = Path.Combine(dir, "index.scip");
            var code = PythonIndexer.Run(dir, output, new PythonIndexOptions
            {
                ProjectName = "proj",
                ProjectVersion = "1.0",
                PythonVersion = "3.12",
                InferVersionFromCommit = false,
                Quiet = true,
            });
            if (code != 0)
            {
                throw new InvalidOperationException("exit " + code);
            }

            return (Index.Parser.ParseFrom(File.ReadAllBytes(output)), files.ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }


    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string file, string line, string text, int nth = 0)
    {
        var (index, sources) = Built.Value;
        var document = index.Documents.Single(d => d.RelativePath == file);
        var rows = sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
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

        return [.. document.Occurrences.Where(o => o.Range.Count == 3 && o.Range[0] == row && o.Range[1] == column && o.Range[2] == column + text.Length)];
    }

    /// <summary>Asserts the single occurrence at the name has exactly <paramref name="bits"/> and <paramref name="access"/>.</summary>
    private static async Task AssertRoles(string line, string text, OccurrenceRole bits, int access, int nth = 0, string file = "main.py")
    {
        var found = At(file, line, text, nth);
        await Assert.That(found.Count).IsEqualTo(1);
        await Assert.That((OccurrenceRole)found[0].OccurrenceRoles).IsEqualTo(bits);
        await Assert.That(found[0].SymbolRoles & Access).IsEqualTo(access);
    }

    [Test]
    public async Task FunctionAndMethodCallsAreCalls()
    {
        await AssertRoles("svc.work()", "work", OccurrenceRole.Call, 0);
        await AssertRoles("helper(LIMIT)", "helper", OccurrenceRole.Call, 0);
        await AssertRoles("run(err=err)", "run", OccurrenceRole.Call, 0);
        await AssertRoles("print(len([total]))", "print", OccurrenceRole.Call, 0);
        await AssertRoles("print(len([total]))", "len", OccurrenceRole.Call, 0);
    }

    [Test]
    public async Task DefinitionsImportsAndFunctionValuesAreNotCalls()
    {
        await AssertRoles("callback = helper", "helper", None, 0);
        await AssertRoles("func_ref = svc.work", "work", None, 0);
        await AssertRoles("from lib import", "helper", None, 0);
        await AssertRoles("def work(self):", "work", None, 0, file: "lib.py");
        await AssertRoles("def run(", "run", None, 0);
    }

    [Test]
    public async Task CallingAClassInstantiatesIt()
    {
        await AssertRoles("svc = Service()", "Service", OccurrenceRole.Instantiation, 0);
        await AssertRoles("svc2 = lib.Service()", "Service", OccurrenceRole.Instantiation, 0);
        await AssertRoles("d = dict()", "dict", OccurrenceRole.Instantiation, 0);
        // a class named in a signature or as a base is used, not instantiated
        await AssertRoles("def run(", "Error", None, 0);
        await AssertRoles("def run(", "Service", None, 0);
        await AssertRoles("class Error(Exception):", "Exception", None, 0, file: "lib.py");
        await AssertRoles("from lib import", "Service", None, 0);
    }

    [Test]
    public async Task RaisedClassesAreRaisedAndARaisedVariableIsNot()
    {
        await AssertRoles("raise Error(\"x\")", "Error", OccurrenceRole.Raise | OccurrenceRole.Instantiation, 0);
        await AssertRoles("raise Other", "Other", OccurrenceRole.Raise, 0);
        await AssertRoles("raise e", "e", None, Read, nth: 1);
    }

    [Test]
    public async Task CaughtClassesAreCaught()
    {
        await AssertRoles("except Error:", "Error", OccurrenceRole.Catch, 0);
        await AssertRoles("except (Other, ValueError)", "Other", OccurrenceRole.Catch, 0);
        await AssertRoles("except (Other, ValueError)", "ValueError", OccurrenceRole.Catch, 0);
        await AssertRoles("except Exception:", "Exception", OccurrenceRole.Catch, 0);
    }

    [Test]
    public async Task AssignedDataIsWrittenAndEvaluatedDataRead()
    {
        await AssertRoles("total = LIMIT", "total", None, Write);
        await AssertRoles("total = LIMIT", "LIMIT", None, Read);
        await AssertRoles("total += 1", "total", None, Read | Write);
        await AssertRoles("svc.value = 2", "value", None, Write);
        await AssertRoles("svc.value = 2", "svc", None, Read);
        await AssertRoles("svc.value += svc.count", "value", None, Read | Write);
        await AssertRoles("svc.value += svc.count", "count", None, Read);
        await AssertRoles("for a in range(3):", "a", None, Write);
        await AssertRoles("print(len([total]))", "total", None, Read);
        await AssertRoles("d[\"k\"] = total", "d", None, Read);
        await AssertRoles("d[\"k\"] = total", "total", None, Read);
        await AssertRoles("def run(", "total", None, Read);
        await AssertRoles("return self.value", "value", None, Read, file: "lib.py");
    }

    [Test]
    public async Task DeclarationsKeywordsImportsAndDelHaveNoAccess()
    {
        await AssertRoles("total = 0", "total", None, 0);
        await AssertRoles("self.value = 1", "value", None, 0, file: "lib.py");
        await AssertRoles("from lib import", "LIMIT", None, 0);
        await AssertRoles("run(err=err)", "err", None, 0);
        await AssertRoles("run(err=err)", "err", None, Read, nth: 1);
        await AssertRoles("del total", "total", None, 0);
        await AssertRoles("total: int", "total", None, 0);
        await AssertRoles("class Service:", "Service", None, 0, file: "lib.py");
    }
}
