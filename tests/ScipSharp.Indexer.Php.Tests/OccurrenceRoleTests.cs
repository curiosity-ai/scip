namespace ScipSharp.Indexer.Php.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and the access roles the indexer sets: each test looks at
/// the occurrences spanning exactly one name of a small generated project and checks which roles they carry, and which must carry none.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private const string ComposerJson = """{ "name": "acme/app", "autoload": { "psr-4": { "App\\": "src" }, "files": [ "src/functions.php" ] } }""";

    private const string Functions = """
        <?php
        namespace App;

        const LIMIT = 10;

        function helper(int $x): int { return $x + 1; }
        """;

    private const string Service = """
        <?php
        namespace App;

        use function App\helper;
        use const App\LIMIT;

        class Service
        {
            public const MAX = 5;
            public int $count = 0;
            public array $items = [];
            public static int $total = 0;

            public function run(): int { return $this->count; }

            public function work(): void
            {
                $this->count = helper($this->count);
                $this->count += self::MAX;
                $this->count++;
                self::$total = LIMIT;
                $this->items[] = 1;
                [$this->count, $x] = [1, 2];
                $cb = helper(...);
                $m = $this->run(...);
                $this->run();
                Service::create();
                $copy = new self();
                $same = new static();
                $other = new Service();
                try {
                    throw new AppError('x');
                } catch (AppError | OtherError $e) {
                    throw $e;
                }
                echo $this->count;
                preg_match('/a/', 'a', $this->items);
            }

            public static function create(): static { return new static(); }
        }
        """;

    private static readonly Lazy<(Index Index, Dictionary<string, string> Sources)> Built = new(() =>
    {
        var files = new Dictionary<string, string>
        {
            ["src/functions.php"] = Functions,
            ["src/Service.php"] = Service,
            ["src/AppError.php"] = "<?php\nnamespace App;\n\nclass AppError extends \\Exception {}\n",
            ["src/OtherError.php"] = "<?php\nnamespace App;\n\nclass OtherError extends \\Exception {}\n",
        };
        var dir = Path.Combine(Path.GetTempPath(), "scip-php-roles-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var (name, content) in files.Append(new("composer.json", ComposerJson)))
            {
                var path = Path.Combine(dir, name);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, content);
            }

            return (new PhpProjectIndexer(dir, "t", [], "8.4.0").Build(), files);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    });

    private static int Access(Occurrence o) => o.SymbolRoles & (Read | Write);

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0, string file = "src/Service.php")
    {
        var (index, sources) = Built.Value;
        var document = index.Documents.Single(d => d.RelativePath == file);
        var rows = sources[file].Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
        if (row < 0) { throw new InvalidOperationException($"no line with '{line}'"); }
        var column = -1;
        for (var i = 0; i <= nth; i++) { column = rows[row].IndexOf(text, column + 1, StringComparison.Ordinal); }
        if (column < 0) { throw new InvalidOperationException($"no '{text}' on '{line}'"); }
        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                                  && r.End.Line == row && r.End.Character == column + text.Length)];
    }

    /// <summary>The single occurrence at the name, whose symbol ends with <paramref name="symbol"/>.</summary>
    private static Occurrence Single(string line, string text, string symbol, int nth = 0)
    {
        var found = At(line, text, nth).Where(o => o.Symbol.EndsWith(symbol, StringComparison.Ordinal)).ToList();
        return found.Count == 1
            ? found[0]
            : throw new InvalidOperationException($"{found.Count} occurrences of …{symbol} at '{text}' on '{line}' ({string.Join(", ", At(line, text, nth).Select(o => o.Symbol))})");
    }

    private static async Task AssertRoles(string line, string text, string symbol, OccurrenceRole expected, int nth = 0) =>
        await Assert.That(Single(line, text, symbol, nth).OccurrenceRoles).IsEqualTo((int)expected);

    private static async Task AssertAccess(string line, string text, string symbol, int expected, int nth = 0) =>
        await Assert.That(Access(Single(line, text, symbol, nth))).IsEqualTo(expected);

    private static async Task AssertNothing(string line, string text, int nth = 0, string file = "src/Service.php")
    {
        var found = At(line, text, nth, file);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Where(o => o.OccurrenceRoles != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task FunctionAndMethodCallsAreCalls()
    {
        await AssertRoles("$this->count = helper($this->count);", "helper", "App/helper().", OccurrenceRole.Call);
        await AssertRoles("$this->run();", "run", "Service#run().", OccurrenceRole.Call);
        await AssertRoles("Service::create();", "create", "Service#create().", OccurrenceRole.Call);
    }

    [Test]
    public async Task DeclarationsFirstClassCallablesAndStaticClassesAreNotCalls()
    {
        await AssertNothing("function helper(int $x)", "helper", file: "src/functions.php");
        await AssertNothing("public function run()", "run");
        await AssertNothing("$cb = helper(...);", "helper");
        await AssertNothing("$m = $this->run(...);", "run");
        await AssertNothing("Service::create();", "Service");
    }

    [Test]
    public async Task NewInstantiatesTheClass()
    {
        await AssertRoles("$other = new Service();", "Service", "App/Service#", OccurrenceRole.Instantiation);
        await AssertRoles("$copy = new self();", "self", "App/Service#", OccurrenceRole.Instantiation);
        // new static may create a subclass: not marked
        await AssertNothing("$same = new static();", "static");
    }

    [Test]
    public async Task ThrownNewIsRaisedAndARethrowIsNot()
    {
        await AssertRoles("throw new AppError('x');", "AppError", "App/AppError#", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        await AssertNothing("class AppError extends \\Exception", "\\Exception", file: "src/AppError.php");
    }

    [Test]
    public async Task EveryCaughtClassIsCaught()
    {
        await AssertRoles("} catch (AppError | OtherError $e) {", "AppError", "App/AppError#", OccurrenceRole.Catch);
        await AssertRoles("} catch (AppError | OtherError $e) {", "OtherError", "App/OtherError#", OccurrenceRole.Catch);
    }

    [Test]
    public async Task PropertyAssignmentsWriteAndCompoundsReadAndWrite()
    {
        await AssertAccess("$this->count = helper($this->count);", "count", "Service#$count.", Write);
        await AssertAccess("$this->count += self::MAX;", "count", "Service#$count.", Read | Write);
        await AssertAccess("$this->count++;", "count", "Service#$count.", Read | Write);
        await AssertAccess("self::$total = LIMIT;", "$total", "Service#$total.", Write);
    }

    [Test]
    public async Task ValuesAndConstantsAreRead()
    {
        await AssertAccess("public function run()", "count", "Service#$count.", Read);
        await AssertAccess("echo $this->count;", "count", "Service#$count.", Read);
        await AssertAccess("$this->count += self::MAX;", "MAX", "Service#MAX.", Read);
        await AssertAccess("self::$total = LIMIT;", "LIMIT", "App/LIMIT.", Read);
    }

    [Test]
    public async Task UncertainAccessIsNotMarked()
    {
        // an argument may be passed by reference, an element assignment may be an offsetSet call, a destructuring target is written
        await AssertNothing("$this->count = helper($this->count);", "count", nth: 1);
        await AssertNothing("preg_match('/a/', 'a', $this->items);", "items");
        await AssertNothing("$this->items[] = 1;", "items");
        await AssertNothing("[$this->count, $x] = [1, 2];", "count");
    }

    [Test]
    public async Task NoDefinitionCarriesARole()
    {
        var definitions = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
