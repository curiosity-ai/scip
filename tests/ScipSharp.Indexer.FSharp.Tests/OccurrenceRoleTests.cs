namespace ScipSharp.Indexer.FSharp.Tests;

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

    private const string Source = """
        module Roles

        open System

        exception Stop
        exception Problem of string

        type Failure(message: string) =
            inherit Exception(message)

        type Other() =
            inherit Exception("other")

        type Service() =
            let mutable count = 0
            member val Name = "" with get, set
            member this.Count = count
            member this.Work() = count <- count + 1
            member this.Fail() = raise (Failure("x"))
            static member Create() = Service()

        let twice x = x * 2

        let run (service: Service) (error: exn) =
            let created = Service.Create()
            service.Work()
            let doubled = twice 3
            let handler = twice
            let made = new Service()
            let named = Service(Name = "x")
            let mutable total = 0
            total <- total + doubled
            let copy = total
            let pointer = &total
            let applied = [ 1; 2 ] |> List.map twice
            let unused = Problem "y"
            try
                service.Fail()
            with
            | :? Failure as failure -> raise error
            | Problem text -> raise Stop
            | :? ArgumentException | :? FormatException -> raise <| Other()
            | e -> Other() |> raise
        """;

    private const string Project = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net8.0</TargetFramework>
          </PropertyGroup>
          <ItemGroup>
            <Compile Include="Roles.fs" />
          </ItemGroup>
        </Project>
        """;

    private static readonly Lazy<Index> Built = new(() =>
    {
        var directory = Path.Combine(Path.GetTempPath(), "scip-fsharp-roles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            File.WriteAllText(Path.Combine(directory, "Roles.fs"), Source);
            File.WriteAllText(Path.Combine(directory, "P.fsproj"), Project);
            return FSharpProjectIndexer.Build(new FSharpIndexOptions(directory, [])).Index;
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    });

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var document = Built.Value.Documents.Single(d => d.RelativePath == "Roles.fs");
        var rows = Source.Split('\n');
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

    /// <summary>Every occurrence at the name: there is one, and the roles of all of them.</summary>
    private static async Task<OccurrenceRole> RolesAt(string line, string text, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found).IsNotEmpty();
        return (OccurrenceRole)found.Aggregate(0, (roles, o) => roles | o.OccurrenceRoles);
    }

    private static async Task AssertRoles(string line, string text, OccurrenceRole expected, int nth = 0) =>
        await Assert.That(await RolesAt(line, text, nth)).IsEqualTo(expected);

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Aggregate(0, (roles, o) => roles | o.SymbolRoles) & Access).IsEqualTo(expected);
    }

    [Test]
    public async Task AppliedFunctionsAndMethodsAreCalls()
    {
        await AssertRoles("let created = Service.Create()", "Create", OccurrenceRole.Call);
        await AssertRoles("service.Work()", "Work", OccurrenceRole.Call);
        await AssertRoles("let doubled = twice 3", "twice", OccurrenceRole.Call);
        await AssertRoles("service.Fail()", "Fail", OccurrenceRole.Call);
    }

    [Test]
    public async Task FunctionsAsValuesAndDeclarationsAreNotCalls()
    {
        await AssertRoles("let handler = twice", "twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("let applied = [ 1; 2 ] |> List.map twice", "twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("let twice x = x * 2", "twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("member this.Work() = count <- count + 1", "Work", OccurrenceRole.UnspecifiedOccurrenceRole);
        // the property read is not called
        await AssertRoles("member this.Count = count", "count", OccurrenceRole.UnspecifiedOccurrenceRole);
        // the class a static method is called on is used, not called or instantiated
        await AssertRoles("let created = Service.Create()", "Service", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task ConstructedClassesAreInstantiated()
    {
        await AssertRoles("static member Create() = Service()", "Service", OccurrenceRole.Instantiation);
        await AssertRoles("let made = new Service()", "Service", OccurrenceRole.Instantiation);
        await AssertRoles("let named = Service(Name = \"x\")", "Service", OccurrenceRole.Instantiation);
        await AssertRoles("let unused = Problem \"y\"", "Problem", OccurrenceRole.Instantiation);
    }

    [Test]
    public async Task InheritanceIsNotInstantiation()
    {
        await AssertRoles("inherit Exception(message)", "Exception", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task RaisedObjectsAreRaised()
    {
        await AssertRoles("member this.Fail() = raise (Failure(\"x\"))", "Failure", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        await AssertRoles("| Problem text -> raise Stop", "Stop", OccurrenceRole.Raise);
        await AssertRoles("| :? ArgumentException | :? FormatException -> raise <| Other()", "Other", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        await AssertRoles("| e -> Other() |> raise", "Other", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        // raise itself is a function called
        await AssertRoles("member this.Fail() = raise (Failure(\"x\"))", "raise", OccurrenceRole.Call);
    }

    [Test]
    public async Task ARaisedValueIsNotARaise()
    {
        await AssertRoles("| :? Failure as failure -> raise error", "error", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertAccess("| :? Failure as failure -> raise error", "error", Read);
    }

    [Test]
    public async Task HandledTypesAreCaught()
    {
        await AssertRoles("| :? Failure as failure -> raise error", "Failure", OccurrenceRole.Catch);
        await AssertRoles("| Problem text -> raise Stop", "Problem", OccurrenceRole.Catch);
        await AssertRoles("| :? ArgumentException | :? FormatException -> raise <| Other()", "ArgumentException", OccurrenceRole.Catch);
        await AssertRoles("| :? ArgumentException | :? FormatException -> raise <| Other()", "FormatException", OccurrenceRole.Catch);
        // a type test outside a handler, the bound name and the declaration are not
        await AssertRoles("exception Problem of string", "Problem", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRoles("| :? Failure as failure -> raise error", "failure", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task ValuesAreReadAndAssignedTargetsWritten()
    {
        await AssertAccess("total <- total + doubled", "total", Write);
        await AssertAccess("total <- total + doubled", "total", Read, nth: 1);
        await AssertAccess("total <- total + doubled", "doubled", Read);
        await AssertAccess("let copy = total", "total", Read);
        await AssertAccess("member this.Work() = count <- count + 1", "count", Write);
        await AssertAccess("member this.Work() = count <- count + 1", "count", Read, nth: 1);
        await AssertAccess("service.Work()", "service", Read);
    }

    [Test]
    public async Task AddressesNamedArgumentsFunctionsAndDefinitionsHaveNoAccess()
    {
        await AssertAccess("let pointer = &total", "total", 0);
        await AssertAccess("let named = Service(Name = \"x\")", "Name", 0);
        await AssertAccess("let handler = twice", "twice", 0);
        await AssertAccess("let copy = total", "copy", 0);
    }

    [Test]
    public async Task NoDefinitionCarriesARoleOrAnAccess()
    {
        var definitions = Built.Value.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
