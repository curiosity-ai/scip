namespace ScipSharp.Indexer.Go.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/> bits and the upstream access bits the indexer sets: each test looks at the occurrences spanning
/// exactly one name of a small module and checks which bits they carry, and which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Lib = """
        package lib

        type Point struct {
        	X, Y int
        }

        type Box[T any] struct {
        	V T
        }

        type Names []string

        type Shape interface {
        	Area() int
        }

        var Count int

        const Limit = 10

        func NewPoint(x int) *Point { return &Point{X: x} }

        func (p *Point) Area() int { return p.X * p.Y }

        func Map[T any](v T) T { return v }
        """;

    private const string Main = """
        package main

        import (
        	"fmt"

        	"example.com/m/lib"
        )

        type local struct{ n int }

        func apply(f func(int) *lib.Point) {}

        func main() {
        	p := lib.NewPoint(1)
        	q := lib.Point{X: 1, Y: 2}
        	r := &lib.Point{Y: 3}
        	b := lib.Box[int]{V: 1}
        	ns := lib.Names{"a"}
        	l := new(local)
        	var s lib.Shape = p
        	n := s.Area()
        	n = p.Area()
        	n += lib.Limit
        	lib.Count = n
        	lib.Count++
        	q.X = lib.Count
        	l.n -= q.Y
        	m := map[string]int{}
        	m["k"] = n
        	f := lib.NewPoint
        	apply(lib.NewPoint)
        	g := lib.Map[int]
        	n = lib.Map[int](n)
        	n = f(n).X
        	n, e := g(n), 0
        	use(&n)
        	for n = range ns {
        	}
        	fmt.Println(r, b, e, n, int64(n))
        	defer func() { recover() }()
        	panic(lib.Point{})
        }

        func use(n *int) {}
        """;

    private static readonly Lazy<(Index Index, Dictionary<string, string> Sources)> Built = new(() =>
    {
        var files = new Dictionary<string, string> { ["lib/lib.go"] = Lib, ["main.go"] = Main };
        using var p = new TestProject(files);
        return (p.Index(), files);
    });

    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Call = (int)OccurrenceRole.Call;
    private const int Instantiation = (int)OccurrenceRole.Instantiation;

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string file, string line, string text, int nth = 0)
    {
        var (index, sources) = Built.Value;
        var document = index.Documents.Single(d => d.RelativePath == file);
        var rows = sources[file].Split('\n');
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

        // the sources are ASCII with tab indentation: a character is a UTF-8 byte
        return [.. document.Occurrences.Where(o => o.GetSourceRange() == new ScipSharp.Range(row, column, row, column + text.Length))];
    }

    /// <summary>The single occurrence of <paramref name="symbolSuffix"/> (or of a local, for <c>local</c>) at <paramref name="text"/>.</summary>
    private static Occurrence One(string line, string text, string symbolSuffix, int nth = 0, string file = "main.go")
    {
        var found = At(file, line, text, nth).Where(o => symbolSuffix == "local" ? o.Symbol.StartsWith("local ", StringComparison.Ordinal) : o.Symbol.EndsWith(symbolSuffix, StringComparison.Ordinal)).ToList();
        if (found.Count != 1)
        {
            throw new InvalidOperationException($"{found.Count} occurrences of '{symbolSuffix}' at '{text}' on '{line}'");
        }

        return found[0];
    }

    private static async Task AssertRoles(string line, string text, string symbolSuffix, int roles, int access, int nth = 0, string file = "main.go")
    {
        var occurrence = One(line, text, symbolSuffix, nth, file);
        await Assert.That(occurrence.OccurrenceRoles).IsEqualTo(roles);
        await Assert.That(occurrence.SymbolRoles & (Read | Write)).IsEqualTo(access);
    }

    [Test]
    public async Task FunctionsAndMethodsAreCalled()
    {
        await AssertRoles("p := lib.NewPoint(1)", "NewPoint", "/NewPoint().", Call, 0);
        await AssertRoles("n := s.Area()", "Area", "/Shape#Area.", Call, 0);
        await AssertRoles("n = p.Area()", "Area", "/Point#Area().", Call, 0);
        // a generic function with explicit type arguments
        await AssertRoles("n = lib.Map[int](n)", "Map", "/Map().", Call, 0);
        await AssertRoles("use(&n)", "use", "/use().", Call, 0);
    }

    [Test]
    public async Task AFunctionUsedAsAValueIsNotCalled()
    {
        await AssertRoles("f := lib.NewPoint", "NewPoint", "/NewPoint().", 0, 0);
        await AssertRoles("apply(lib.NewPoint)", "NewPoint", "/NewPoint().", 0, 0);
        await AssertRoles("apply(lib.NewPoint)", "apply", "/apply().", Call, 0);
        await AssertRoles("g := lib.Map[int]", "Map", "/Map().", 0, 0);
        // calling a variable that holds a function reads the variable: it names no function
        await AssertRoles("n = f(n).X", "f", "local", 0, Read);
    }

    [Test]
    public async Task DeclarationsCarryNoBits()
    {
        var definitions = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & (Read | Write)) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task CompositeLiteralsAndNewInstantiateTheirType()
    {
        await AssertRoles("q := lib.Point{X: 1, Y: 2}", "Point", "/Point#", Instantiation, 0);
        await AssertRoles("r := &lib.Point{Y: 3}", "Point", "/Point#", Instantiation, 0);
        await AssertRoles("b := lib.Box[int]{V: 1}", "Box", "/Box#", Instantiation, 0);
        await AssertRoles("ns := lib.Names{\"a\"}", "Names", "/Names#", Instantiation, 0);
        await AssertRoles("l := new(local)", "local", "/local#", Instantiation, 0);
        await AssertRoles("func NewPoint(x int) *Point { return &Point{X: x} }", "Point", "/Point#", Instantiation, 0, nth: 2, file: "lib/lib.go");
        // panic is a call of a builtin, not a raise: the literal is still instantiated, nothing is raised
        await AssertRoles("panic(lib.Point{})", "Point", "/Point#", Instantiation, 0);
    }

    [Test]
    public async Task TypeUsesAndConversionsAreNotInstantiations()
    {
        await AssertRoles("func NewPoint(x int) *Point { return &Point{X: x} }", "Point", "/Point#", 0, 0, nth: 1, file: "lib/lib.go");
        await AssertRoles("var s lib.Shape = p", "Shape", "/Shape#", 0, 0);
        await AssertRoles("func apply(f func(int) *lib.Point) {}", "Point", "/Point#", 0, 0);
    }

    [Test]
    public async Task DataReadInValuePositionIsRead()
    {
        await AssertRoles("var s lib.Shape = p", "p", "local", 0, Read, nth: 1);
        await AssertRoles("n += lib.Limit", "Limit", "/Limit.", 0, Read);
        await AssertRoles("q.X = lib.Count", "Count", "/Count.", 0, Read);
        await AssertRoles("l.n -= q.Y", "Y", "/Point#Y.", 0, Read);
        await AssertRoles("l.n -= q.Y", "q", "local", 0, Read);
        // the receiver of a field assignment is read; the field is written
        await AssertRoles("q.X = lib.Count", "q", "local", 0, Read);
        await AssertRoles("func (p *Point) Area() int { return p.X * p.Y }", "X", "/Point#X.", 0, Read, file: "lib/lib.go");
    }

    [Test]
    public async Task AssignmentTargetsAreWritten()
    {
        await AssertRoles("n = p.Area()", "n", "local", 0, Write);
        await AssertRoles("lib.Count = n", "Count", "/Count.", 0, Write);
        await AssertRoles("q.X = lib.Count", "X", "/Point#X.", 0, Write);
        // the key of a struct literal sets the field
        await AssertRoles("q := lib.Point{X: 1, Y: 2}", "X", "/Point#X.", 0, Write);
        // a name := redeclares is assigned
        await AssertRoles("n, e := g(n), 0", "n", "local", 0, Write);
        await AssertRoles("for n = range ns {", "n", "local", 0, Write);
        await AssertRoles("for n = range ns {", "ns", "local", 0, Read);
    }

    [Test]
    public async Task CompoundAssignmentsAndIncrementsReadAndWrite()
    {
        await AssertRoles("n += lib.Limit", "n", "local", 0, Read | Write);
        await AssertRoles("lib.Count++", "Count", "/Count.", 0, Read | Write);
        await AssertRoles("l.n -= q.Y", "n", "/local#n.", 0, Read | Write);
        // an element assignment changes the map's contents
        await AssertRoles("m[\"k\"] = n", "m", "local", 0, Read | Write);
    }

    [Test]
    public async Task TakingTheAddressIsNeitherReadNorWrite()
    {
        await AssertRoles("use(&n)", "n", "local", 0, 0);
    }

    [Test]
    public async Task TypesFunctionsAndPackagesHaveNoAccessBits()
    {
        await AssertRoles("q := lib.Point{X: 1, Y: 2}", "lib", "/lib`/", 0, 0);
        await AssertRoles("\"example.com/m/lib\"", "example.com/m/lib", "/lib`/", 0, 0);
    }

    [Test]
    public async Task UpstreamModeSetsNoRolesAndReadsEveryReference()
    {
        using var p = new TestProject(new Dictionary<string, string> { ["lib/lib.go"] = Lib, ["main.go"] = Main });
        var references = p.Index(emitExternal: false, occurrenceRoles: false).Documents.SelectMany(d => d.Occurrences).Where(o => !SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(references).IsNotEmpty();
        await Assert.That(references.All(o => o.OccurrenceRoles == 0 && o.SymbolRoles == Read)).IsTrue();
    }
}
