namespace ScipSharp.Indexer.DotNet.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/>s (<see cref="Occurrence.OccurrenceRoles"/>) and the upstream access roles the indexer sets on C# references: each test looks at the
/// occurrences spanning exactly one name of the <c>occurrence-roles</c> fixture and checks which bits they carry, and which
/// occurrences must not carry them.
/// </summary>
[NotInParallel]
public class OccurrenceRoleTests
{
    private const string File = "Roles.cs";
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private sealed record Indexed(Index Index, string[] Lines);

    private static readonly Lazy<Task<Indexed>> Built = new(async () =>
    {
        var directory = FixtureIndexer.CopyFixture("occurrence-roles");
        try
        {
            var index = await FixtureIndexer.IndexAsync(directory);
            return new Indexed(index, System.IO.File.ReadAllText(Path.Combine(directory, File)).Split('\n'));
        }
        finally
        {
            FixtureIndexer.Cleanup(directory);
        }
    });

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static async Task<List<Occurrence>> At(string line, string text, int nth = 0)
    {
        var built = await Built.Value;
        var document = built.Index.Documents.Single(d => d.RelativePath == File);
        var row = Array.FindIndex(built.Lines, r => r.TrimStart().StartsWith(line, StringComparison.Ordinal));
        if (row < 0)
        {
            throw new InvalidOperationException($"no line with '{line}'");
        }

        var column = -1;
        for (var i = 0; i <= nth; i++)
        {
            column = built.Lines[row].IndexOf(text, column + 1, StringComparison.Ordinal);
        }

        if (column < 0)
        {
            throw new InvalidOperationException($"no '{text}' on '{line}'");
        }

        return [.. document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                                  && r.End.Line == row && r.End.Character == column + text.Length)];
    }

    /// <summary>The single occurrence of a symbol ending with <paramref name="suffix"/> at the name.</summary>
    private static async Task<Occurrence> One(string line, string text, string suffix, int nth = 0)
    {
        var found = (await At(line, text, nth)).Where(o => o.Symbol.EndsWith(suffix, StringComparison.Ordinal)).ToList();
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertRoles(string line, string text, string suffix, OccurrenceRole expected, int nth = 0) =>
        await Assert.That((OccurrenceRole)(await One(line, text, suffix, nth)).OccurrenceRoles).IsEqualTo(expected);

    private static async Task AssertAccess(string line, string text, string suffix, int expected, int nth = 0) =>
        await Assert.That((await One(line, text, suffix, nth)).SymbolRoles & Access).IsEqualTo(expected);

    [Test]
    public async Task InvokedMethodsAreCalls()
    {
        await AssertRoles("var created = Service.Create();", "Create", "Service#Create().", OccurrenceRole.Call);
        await AssertRoles("service.Work();", "Work", "Service#Work().", OccurrenceRole.Call);
        await AssertRoles("created?.Work();", "Work", "Service#Work().", OccurrenceRole.Call);
        await AssertRoles("service.Fail();", "Fail", "Service#Fail().", OccurrenceRole.Call);
        await AssertRoles("Service.Fill(out a, ref b, in c);", "Fill", "Service#Fill().", OccurrenceRole.Call);
        // an extension method called on an instance
        await AssertRoles("var twice = service.Twice();", "Twice", "Extensions#Twice().", OccurrenceRole.Call);
    }

    [Test]
    public async Task MethodsUsedAsValuesOrDeclaredAreNotCalls()
    {
        await AssertRoles("public void Work()", "Work", "Service#Work().", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("Action handler = service.Work;", "Work", "Service#Work().", OccurrenceRole.UnspecifiedOccurrenceRole);
        await Assert.That((await At("[Obsolete(nameof(Old))]", "Old")).Where(o => o.SymbolRoles != 0 || o.OccurrenceRoles != 0)).IsEmpty();
        // a delegate invoked is a local read, not a method called
        await AssertRoles("handler();", "handler", "", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertAccess("handler();", "handler", "", Read);
        // the type a static method is called on is used, not called or instantiated
        await AssertRoles("var created = Service.Create();", "Service", "Service#", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task ConstructedTypesAreInstantiated()
    {
        await AssertRoles("public static Service Create() => new Service();", "Service", "Service#", OccurrenceRole.UnspecifiedOccurrenceRole);
        var created = await At("public static Service Create() => new Service();", "Service", 1);
        await Assert.That(created).IsNotEmpty();
        await Assert.That(created.All(o => (OccurrenceRole)o.OccurrenceRoles == OccurrenceRole.Instantiation)).IsTrue();
        var initialized = await At("var initialized = new Service { Name = \"x\" };", "Service");
        await Assert.That(initialized).IsNotEmpty();
        await Assert.That(initialized.All(o => (OccurrenceRole)o.OccurrenceRoles == OccurrenceRole.Instantiation)).IsTrue();
    }

    [Test]
    public async Task ThrownObjectsAreRaisedAndInstantiated()
    {
        var thrown = await At("public void Fail() => throw new Failure();", "Failure");
        await Assert.That(thrown).IsNotEmpty();
        await Assert.That(thrown.All(o => (OccurrenceRole)o.OccurrenceRoles == (OccurrenceRole.Raise | OccurrenceRole.Instantiation))).IsTrue();
        var thrownExpression = await At("public string Get() => Name ?? throw new Other();", "Other");
        await Assert.That(thrownExpression).IsNotEmpty();
        await Assert.That(thrownExpression.All(o => (OccurrenceRole)o.OccurrenceRoles == (OccurrenceRole.Raise | OccurrenceRole.Instantiation))).IsTrue();
    }

    [Test]
    public async Task RethrowsAndBaseTypesAreNotRaises()
    {
        // an exception object thrown again is a parameter read
        await AssertRoles("throw error;", "error", "", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("public class Failure : Exception", "Exception", "Exception#", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task CaughtTypesAreCaught()
    {
        await AssertRoles("catch (Failure failure)", "Failure", "Failure#", OccurrenceRole.Catch);
        await AssertRoles("catch (Other)", "Other", "Other#", OccurrenceRole.Catch);
        // the variable caught into is a definition
        await AssertRoles("catch (Failure failure)", "failure", "", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task AssignedDataIsWrittenAndValuesAreRead()
    {
        await AssertAccess("service.Count = 1;", "Count", "Service#Count.", Write);
        await AssertAccess("service.Count = 1;", "service", "", Read);
        await AssertAccess("service.Count += 2;", "Count", "Service#Count.", Read | Write);
        await AssertAccess("service.Count++;", "Count", "Service#Count.", Read | Write);
        await AssertAccess("var copy = service.Count;", "Count", "Service#Count.", Read);
        await AssertAccess("service.Name = service.Name + \"!\";", "Name", "Service#Name.", Write);
        await AssertAccess("service.Name = service.Name + \"!\";", "Name", "Service#Name.", Read, nth: 1);
        await AssertAccess("var initialized = new Service { Name = \"x\" };", "Name", "Service#Name.", Write);
        await AssertAccess("public string Get() => Name ?? throw new Other();", "Name", "Service#Name.", Read);
    }

    [Test]
    public async Task ArgumentsFollowTheirParameter()
    {
        await AssertAccess("Service.Fill(out a, ref b, in c);", "a", "", Write);
        await AssertAccess("Service.Fill(out a, ref b, in c);", "b", "", Read | Write);
        await AssertAccess("Service.Fill(out a, ref b, in c);", "c", "", Read, nth: 1);
        await AssertAccess("public static void Fill(out int value, ref int both, in int read) => value = both + read;", "value", "", Write, nth: 1);
        // the parameter named by a named argument is not accessed, the variable passed is
        await Assert.That((await At("Service.Fill(value: out a, both: ref b, read: in c);", "value")).Where(o => o.SymbolRoles != 0 || o.OccurrenceRoles != 0)).IsEmpty();
        await AssertAccess("Service.Fill(value: out a, both: ref b, read: in c);", "a", "", Write, nth: 1);
    }

    [Test]
    public async Task DeconstructionWritesEveryTarget()
    {
        await AssertAccess("(a, b) = (b, a);", "a", "", Write);
        await AssertAccess("(a, b) = (b, a);", "b", "", Write);
        await AssertAccess("(a, b) = (b, a);", "b", "", Read, nth: 1);
        await AssertAccess("(a, b) = (b, a);", "a", "", Read, nth: 1);
    }

    [Test]
    public async Task StructReceiversAreReadOnlyWhenNothingMayChangeThem()
    {
        await AssertAccess("service.Origin.X = 3;", "X", "Point#X.", Write);
        await AssertAccess("service.Origin.X = 3;", "Origin", "Service#Origin.", 0);
        await AssertAccess("var length = service.Origin.Length();", "Origin", "Service#Origin.", Read);
        await AssertAccess("service.Origin.Move();", "Origin", "Service#Origin.", 0);
        await AssertAccess("public void Move() => X++;", "X", "Point#X.", Read | Write);
    }

    [Test]
    public async Task NamesAliasesAndEventsAreNoAccess()
    {
        await AssertAccess("var label = nameof(service.Count);", "Count", "Service#Count.", 0);
        await AssertAccess("int* pointer = &c;", "c", "", 0);
        await AssertAccess("ref int alias = ref service.Count;", "Count", "Service#Count.", 0);
        await AssertAccess("service.Done += handler;", "Done", "Service#Done#", 0);
        await AssertRoles("service.Done += handler;", "Done", "Service#Done#", OccurrenceRole.UnspecifiedOccurrenceRole);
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
