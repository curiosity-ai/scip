using ScipSharp.Indexer.Java.Project;

namespace ScipSharp.Indexer.Java.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and the upstream access roles the indexer sets: each
/// test looks at the occurrences spanning exactly one name of a small generated project and checks which roles they carry, and which
/// occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private const string Failure = """
        package p;
        public class Failure extends RuntimeException {
          public Failure() {}
          public Failure(String message) { super(message); }
        }
        """;

    private const string Other = """
        package p;
        public class Other extends Exception {}
        """;

    private const string Service = """
        package p;
        import java.util.function.Supplier;
        public class Service {
          public int count;
          public static Service shared;
          public int[] values = new int[2];
          public Service() { this(1); }
          public Service(int start) { count = start; }
          public void work() throws Other {}
          public static Service create() { return new Service(); }
          public void fail() { throw new Failure("x"); }
          public int next() { return count++; }
        }
        """;

    private const string Main = """
        package p;
        import java.util.function.Supplier;
        public class Main {
          public void run(Service service, Exception error) throws Exception {
            Service created = Service.create();
            service.work();
            Supplier<Service> factory = Service::new;
            Runnable task = service::next;
            Object anon = new Object() { };
            service.count = 1;
            service.count += 2;
            service.count++;
            --service.count;
            int copy = service.count;
            Service.shared = created;
            this.local = copy;
            local = local + 1;
            service.values[0] = 3;
            int[] clone = service.values.clone();
            try {
              service.fail();
            } catch (Failure | IllegalStateException failure) {
              throw failure;
            } catch (java.io.UncheckedIOException other) {
              throw error;
            }
            throw (new Failure());
          }
          private int local;
        }
        """;

    private sealed record Indexed(Index Index, Dictionary<string, string> Sources);

    private static readonly Lazy<Task<Indexed>> Built = new(async () =>
    {
        (string Path, string Text)[] files = [("p/Failure.java", Failure), ("p/Other.java", Other), ("p/Service.java", Service), ("p/Main.java", Main)];
        var dir = Directory.CreateTempSubdirectory("scipjava-roles").FullName;
        try
        {
            foreach (var (path, text) in files)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(dir, path))!);
                await File.WriteAllTextAsync(Path.Combine(dir, path), text);
            }

            var output = Path.Combine(dir, "index.scip");
            var project = new ProjectDiscovery(new ArtifactLocator()).Discover(dir);
            var rc = await NativeProjectIndexer.RunAsync(project, output, null, [], new AggregatorReporter(), CancellationToken.None);
            if (rc != 0)
            {
                throw new InvalidOperationException($"indexer exited with {rc}");
            }

            return new Indexed(Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output)), files.ToDictionary(f => f.Path, f => f.Text, StringComparer.Ordinal));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    });

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static async Task<List<Occurrence>> At(string file, string line, string text, int nth = 0)
    {
        var built = await Built.Value;
        var document = built.Index.Documents.Single(d => d.RelativePath == file);
        var rows = built.Sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line, StringComparison.Ordinal));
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
                                                  && r.End.Line == row && r.End.Character == column + text.Length)];
    }

    /// <summary>The single occurrence of a symbol ending with <paramref name="suffix"/> at the name.</summary>
    private static async Task<Occurrence> One(string file, string line, string text, string suffix, int nth = 0)
    {
        var at = await At(file, line, text, nth);
        var found = at.Where(o => o.Symbol.EndsWith(suffix, StringComparison.Ordinal)).ToList();
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertRoles(string line, string text, string suffix, OccurrenceRole expected, int nth = 0, string file = "p/Main.java") =>
        await Assert.That((OccurrenceRole)(await One(file, line, text, suffix, nth)).OccurrenceRoles).IsEqualTo(expected);

    private static async Task AssertAccess(string line, string text, string suffix, int expected, int nth = 0, string file = "p/Main.java") =>
        await Assert.That((await One(file, line, text, suffix, nth)).SymbolRoles & Access).IsEqualTo(expected);

    [Test]
    public async Task InvokedMethodsAreCalls()
    {
        await AssertRoles("Service created = Service.create();", "create", "Service#create().", OccurrenceRole.Call, nth: 1);
        await AssertRoles("service.work();", "work", "Service#work().", OccurrenceRole.Call);
        await AssertRoles("service.fail();", "fail", "Service#fail().", OccurrenceRole.Call);
        await AssertRoles("int[] clone = service.values.clone();", "clone", "clone().", OccurrenceRole.Call, nth: 1);
        // explicit constructor invocations call the constructor, they create nothing
        await AssertRoles("public Service() { this(1); }", "this", "Service#`<init>`(+1).", OccurrenceRole.Call, file: "p/Service.java");
        await AssertRoles("public Failure(String message) { super(message); }", "super", "RuntimeException#`<init>`(+1).", OccurrenceRole.Call, file: "p/Failure.java");
    }

    [Test]
    public async Task DeclarationsAndMethodReferencesAreNotCalls()
    {
        await AssertRoles("public void work() throws Other {}", "work", "Service#work().", OccurrenceRole.UnspecifiedOccurrenceRole, file: "p/Service.java");
        var reference = await At("p/Main.java", "Runnable task = service::next;", "next");
        await Assert.That(reference).IsNotEmpty();
        await Assert.That(reference.All(o => o.OccurrenceRoles == 0)).IsTrue();
        var constructorReference = await At("p/Main.java", "Supplier<Service> factory = Service::new;", "Service::new");
        await Assert.That(constructorReference).IsNotEmpty();
        await Assert.That(constructorReference.All(o => o.OccurrenceRoles == 0)).IsTrue();
        // the class a static method is called on is used, not called or instantiated
        await AssertRoles("Service created = Service.create();", "Service", "p/Service#", OccurrenceRole.UnspecifiedOccurrenceRole, nth: 1);
    }

    [Test]
    public async Task ConstructorsAtNewCarryTheInstantiation()
    {
        await AssertRoles("public static Service create() { return new Service(); }", "Service", "Service#`<init>`().", OccurrenceRole.Instantiation, nth: 1, file: "p/Service.java");
        // an anonymous class is a new class, not an instance of the one it extends
        var anonymous = await At("p/Main.java", "Object anon = new Object() { };", "Object", 1);
        await Assert.That(anonymous).IsNotEmpty();
        await Assert.That(anonymous.All(o => o.OccurrenceRoles == 0)).IsTrue();
    }

    [Test]
    public async Task ThrownObjectsAreRaisedAndInstantiated()
    {
        await AssertRoles("public void fail() { throw new Failure(\"x\"); }", "Failure", "Failure#`<init>`(+1).", OccurrenceRole.Raise | OccurrenceRole.Instantiation, file: "p/Service.java");
        await AssertRoles("throw (new Failure());", "Failure", "Failure#`<init>`().", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
    }

    [Test]
    public async Task ThrowsClausesAndRethrowsAreNotRaises()
    {
        await AssertRoles("public void work() throws Other {}", "Other", "p/Other#", OccurrenceRole.UnspecifiedOccurrenceRole, file: "p/Service.java");
        await AssertRoles("throw failure;", "failure", "", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("throw error;", "error", "", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertAccess("throw error;", "error", "", Read);
        // the constructor a constructor delegates to is called, not raised
        await AssertRoles("public Failure(String message) { super(message); }", "super", "RuntimeException#`<init>`(+1).", OccurrenceRole.Call, file: "p/Failure.java");
    }

    [Test]
    public async Task CaughtTypesAreCaught()
    {
        await AssertRoles("} catch (Failure | IllegalStateException failure) {", "Failure", "p/Failure#", OccurrenceRole.Catch);
        await AssertRoles("} catch (Failure | IllegalStateException failure) {", "IllegalStateException", "IllegalStateException#", OccurrenceRole.Catch);
        await AssertRoles("} catch (java.io.UncheckedIOException other) {", "UncheckedIOException", "UncheckedIOException#", OccurrenceRole.Catch);
        // the packages of a qualified name and the variable caught into are not
        await AssertRoles("} catch (java.io.UncheckedIOException other) {", "io", "java/io/", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("} catch (Failure | IllegalStateException failure) {", "failure", "", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task AssignedFieldsAndVariablesAreWritten()
    {
        await AssertAccess("service.count = 1;", "count", "Service#count.", Write);
        await AssertAccess("service.count = 1;", "service", "", Read);
        await AssertAccess("service.count += 2;", "count", "Service#count.", Read | Write);
        await AssertAccess("service.count++;", "count", "Service#count.", Read | Write);
        await AssertAccess("--service.count;", "count", "Service#count.", Read | Write);
        await AssertAccess("int copy = service.count;", "count", "Service#count.", Read);
        await AssertAccess("Service.shared = created;", "shared", "Service#shared.", Write);
        await AssertAccess("Service.shared = created;", "created", "", Read);
        await AssertAccess("this.local = copy;", "local", "Main#local.", Write);
        await AssertAccess("local = local + 1;", "local", "Main#local.", Write);
        await AssertAccess("local = local + 1;", "local", "Main#local.", Read, nth: 1);
        await AssertAccess("public Service(int start) { count = start; }", "count", "Service#count.", Write, file: "p/Service.java");
        await AssertAccess("public int next() { return count++; }", "count", "Service#count.", Read | Write, file: "p/Service.java");
        // an array element assigned: the array reference is read
        await AssertAccess("service.values[0] = 3;", "values", "Service#values.", Read);
    }

    [Test]
    public async Task TypesAndDeclarationsHaveNoAccess()
    {
        await AssertAccess("Service.shared = created;", "Service", "p/Service#", 0);
        await AssertAccess("public int count;", "count", "Service#count.", 0, file: "p/Service.java");
        await AssertAccess("int copy = service.count;", "copy", "", 0);
    }

    [Test]
    public async Task NoDefinitionCarriesARoleOrAnAccess()
    {
        var built = await Built.Value;
        var definitions = built.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
