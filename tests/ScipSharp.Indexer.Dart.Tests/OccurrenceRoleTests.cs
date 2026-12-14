namespace ScipSharp.Indexer.Dart.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and the access roles the indexer sets: each test looks at
/// the occurrences spanning exactly one name of a small generated package and checks which roles they carry, and which must carry none.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private const string Source = """
        class AppError implements Exception {
          AppError(this.message);
          AppError.named() : message = 'n';
          final String message;
        }

        class Counter {
          int count = 0;
          void bump() { count++; }
        }

        int helper(int x) => x + 1;

        int total = 0;

        void main() {
          final c = Counter();
          final n = AppError.named();
          total = helper(total);
          total += 2;
          ++total;
          c.count = c.count + 1;
          c.bump();
          final cb = helper;
          print(cb);
          try {
            throw AppError('x');
          } on AppError catch (e) {
            throw e;
          } on FormatException {
            rethrow;
          }
          (total, total) = (1, 2);
          for (total in [1, 2]) {}
          helperNamed(value: total);
        }

        void helperNamed({int value = 0}) {}
        """;

    private static readonly Lazy<Document> Built = new(() =>
    {
        var root = Fixtures.TempPackage("demo", new() { ["lib/a.dart"] = Source });
        try
        {
            return DartIndexer.Build(root).Documents.Single(d => d.RelativePath == "lib/a.dart");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    });

    private static int Access(Occurrence o) => o.SymbolRoles & (Read | Write);

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var rows = Source.Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
        if (row < 0) { throw new InvalidOperationException($"no line with '{line}'"); }
        var column = -1;
        for (var i = 0; i <= nth; i++) { column = rows[row].IndexOf(text, column + 1, StringComparison.Ordinal); }
        if (column < 0) { throw new InvalidOperationException($"no '{text}' on '{line}'"); }
        return [.. Built.Value.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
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

    private static async Task AssertNothing(string line, string text, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Where(o => o.OccurrenceRoles != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task FunctionAndMethodCallsAreCalls()
    {
        await AssertRoles("total = helper(total);", "helper", "/helper().", OccurrenceRole.Call);
        await AssertRoles("c.bump();", "bump", "Counter#bump().", OccurrenceRole.Call);
        await AssertRoles("helperNamed(value: total);", "helperNamed", "/helperNamed().", OccurrenceRole.Call);
        await Assert.That(At("print(cb);", "print").Any(o => o.Has(OccurrenceRole.Call))).IsTrue();
    }

    [Test]
    public async Task DeclarationsAndTearOffsAreNotCalls()
    {
        await AssertNothing("int helper(int x)", "helper");
        await AssertNothing("void bump()", "bump");
        await AssertNothing("final cb = helper;", "helper");
    }

    [Test]
    public async Task ConstructorCallsInstantiateTheClass()
    {
        // X(): the only occurrence there names the constructor
        await AssertRoles("final c = Counter();", "Counter", "Counter#`<constructor>`().", OccurrenceRole.Instantiation);
        // X.named(): the class is marked, not the named constructor
        await AssertRoles("final n = AppError.named();", "AppError", "/AppError#", OccurrenceRole.Instantiation);
        await AssertRoles("final n = AppError.named();", "named", "AppError#named().", 0);
    }

    [Test]
    public async Task ImplementsAndTypesAreNotInstantiated()
    {
        await AssertNothing("class AppError implements Exception", "Exception");
        await AssertNothing("final String message;", "String");
    }

    [Test]
    public async Task ThrownCreationIsRaisedAndARethrowIsNot()
    {
        await AssertRoles("throw AppError('x');", "AppError", "AppError#`<constructor>`().", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        await Assert.That(At("throw e;", "e").All(o => o.OccurrenceRoles == 0)).IsTrue();
    }

    [Test]
    public async Task OnClausesAreCatches()
    {
        await AssertRoles("} on AppError catch (e) {", "AppError", "/AppError#", OccurrenceRole.Catch);
        await Assert.That(At("} on FormatException {", "FormatException").Any(o => o.Has(OccurrenceRole.Catch))).IsTrue();
    }

    [Test]
    public async Task AssignmentsWriteAndCompoundsReadAndWrite()
    {
        await AssertAccess("total = helper(total);", "total", "/total.", Write);
        await AssertAccess("total = helper(total);", "total", "/total.", Read, nth: 1);
        await AssertAccess("total += 2;", "total", "/total.", Read | Write);
        await AssertAccess("++total;", "total", "/total.", Read | Write);
        await AssertAccess("void bump() { count++; }", "count", "Counter#count.", Read | Write);
        await AssertAccess("c.count = c.count + 1;", "count", "Counter#count.", Write);
        await AssertAccess("c.count = c.count + 1;", "count", "Counter#count.", Read, nth: 1);
        await AssertAccess("for (total in [1, 2]) {}", "total", "/total.", Write);
        await AssertAccess("AppError.named() : message = 'n';", "message", "AppError#message.", Write);
    }

    [Test]
    public async Task ValuesAreRead()
    {
        await AssertAccess("c.count = c.count + 1;", "c", "", Read);
        await AssertAccess("print(cb);", "cb", "", Read);
        await AssertAccess("helperNamed(value: total);", "total", "/total.", Read);
    }

    [Test]
    public async Task DeclarationsLabelsInitializingFormalsAndPatternsHaveNoAccess()
    {
        await AssertNothing("int total = 0;", "total");
        await AssertNothing("helperNamed(value: total);", "value");
        await AssertNothing("AppError(this.message);", "message");
        await AssertNothing("(total, total) = (1, 2);", "total");
        await AssertNothing("(total, total) = (1, 2);", "total", nth: 1);
    }

    [Test]
    public async Task NoDefinitionCarriesARole()
    {
        var definitions = Built.Value.Occurrences.Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || Access(o) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
