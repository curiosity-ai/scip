namespace ScipSharp.Indexer.Fortran.Tests;

/// <summary>
/// The access roles (<see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>) and the <see cref="OccurrenceRole"/>s
/// (<see cref="Occurrence.OccurrenceRoles"/>) the indexer sets: each test looks at the reference spanning exactly one name of a small
/// program and checks which roles it carries, and which references must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private const string Module = """
        module shapes
          implicit none
          type :: point
            real :: x, y
          contains
            procedure :: shift
          end type point
        contains
          subroutine shift(self, dx)
            class(point), intent(inout) :: self
            real, intent(in) :: dx
            self%x = self%x + dx
          end subroutine shift
          real function twice(v)
            real, intent(in) :: v
            twice = v * 2
          end function twice
        end module shapes
        """;

    private const string Main = """
        program main
          use shapes
          implicit none
          include 'consts.inc'
          type(point) :: p
          real :: a, b, c(10)
          integer :: i
          procedure(twice), pointer :: fp
          a = b + twice(c(1))
          c(i) = a
          p = point(1.0, 2.0)
          p%x = a
          call shift(p, b)
          call p%shift(a)
          if (a > b) b = abs(a)
          do i = 1, 10
            c(i) = 0
          end do
          fp => twice
          b = kmax
        end program main
        """;

    private static readonly Lazy<Indexed> Built = new(() => TestSupport.Build(new()
    {
        ["shapes.f90"] = Module,
        ["main.f90"] = Main,
        ["consts.inc"] = "integer, parameter :: kmax = 3\n",
    }));

    /// <summary>The references spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0, string file = "main.f90")
    {
        var source = file == "main.f90" ? Main : Module;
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

        var doc = Built.Value.Index.Documents.Single(d => d.RelativePath == file);
        return [.. doc.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column
                                             && r.End.Character == column + text.Length && !SymbolRole.Definition.Matches(o))];
    }

    private static async Task<Occurrence> Single(string line, string text, int nth = 0, string file = "main.f90")
    {
        var found = At(line, text, nth, file);
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0, string file = "main.f90") =>
        await Assert.That((await Single(line, text, nth, file)).SymbolRoles & Access).IsEqualTo(expected);

    private static async Task AssertRole(string line, string text, OccurrenceRole expected, int nth = 0) =>
        await Assert.That((OccurrenceRole)(await Single(line, text, nth)).OccurrenceRoles).IsEqualTo(expected);

    [Test]
    public async Task AssignmentsWriteTheTargetAndReadTheValue()
    {
        await AssertAccess("a = b + twice(c(1))", "a", Write);
        await AssertAccess("a = b + twice(c(1))", "b", Read);
        await AssertAccess("c(i) = a", "c", Write);
        await AssertAccess("c(i) = a", "i", Read);
        await AssertAccess("c(i) = a", "a", Read);
        await AssertAccess("b = kmax", "kmax", Read);
        await AssertAccess("twice = v * 2", "v", Read, file: "shapes.f90");
    }

    [Test]
    public async Task AComponentAssignedToIsWrittenNotItsBase()
    {
        await AssertAccess("p%x = a", "x", Write);
        await AssertAccess("p%x = a", "p", 0);
        await AssertAccess("self%x = self%x + dx", "x", Write, file: "shapes.f90");
        await AssertAccess("self%x = self%x + dx", "x", Read, nth: 1, file: "shapes.f90");
        await AssertAccess("self%x = self%x + dx", "self", Read, nth: 1, file: "shapes.f90");
    }

    [Test]
    public async Task ConditionsAndLoopsReadAndWrite()
    {
        await AssertAccess("if (a > b) b = abs(a)", "a", Read);
        await AssertAccess("if (a > b) b = abs(a)", "b", Write, nth: 1);
        // the argument of an intrinsic function is read
        await AssertAccess("if (a > b) b = abs(a)", "a", Read, nth: 2);
        await AssertAccess("do i = 1, 10", "i", Write);
    }

    [Test]
    public async Task ActualArgumentsOfProceduresHaveNoAccess()
    {
        await AssertAccess("a = b + twice(c(1))", "c", 0, nth: 1);
        await AssertAccess("call shift(p, b)", "p", 0);
        await AssertAccess("call shift(p, b)", "b", 0);
        await AssertAccess("call p%shift(a)", "a", 0, nth: 1);
    }

    [Test]
    public async Task CallsAndFunctionReferencesAreCalls()
    {
        await AssertRole("call shift(p, b)", "shift", OccurrenceRole.Call);
        await AssertRole("a = b + twice(c(1))", "twice", OccurrenceRole.Call);
        await AssertRole("call p%shift(a)", "shift", OccurrenceRole.Call);
        await AssertAccess("a = b + twice(c(1))", "twice", 0);
    }

    [Test]
    public async Task AStructureConstructorInstantiatesItsType()
    {
        await AssertRole("p = point(1.0, 2.0)", "point", OccurrenceRole.Instantiation);
        await AssertRole("type(point) :: p", "point", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task ProcedureValuesUsesAndDeclarationsAreNotCalls()
    {
        await AssertRole("fp => twice", "twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRole("procedure(twice), pointer :: fp", "twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertAccess("fp => twice", "fp", 0);
        // USE is an import, not an include, and imports carry no role
        var use = await Single("use shapes", "shapes");
        await Assert.That(use.OccurrenceRoles).IsEqualTo(0);
        var definitions = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
