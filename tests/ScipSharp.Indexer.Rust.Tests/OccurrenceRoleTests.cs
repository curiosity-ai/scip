namespace ScipSharp.Indexer.Rust.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/> bits and the access bits the indexer sets: each test looks at the occurrences spanning exactly
/// one name of a small crate and checks which bits they carry, and which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Main = """
        pub struct Point {
            pub x: i32,
            pub y: i32,
        }

        pub struct Wrap(pub i32);

        pub static mut TOTAL: i32 = 0;
        pub const LIMIT: i32 = 10;

        macro_rules! twice {
            ($e:expr) => { $e * 2 };
        }

        impl Point {
            pub fn new(x: i32) -> Point {
                Point { x, y: 0 }
            }

            pub fn origin() -> Self {
                Self { x: 0, y: 0 }
            }

            pub fn norm(&self) -> i32 {
                self.x * self.x + self.y * self.y
            }

            pub fn shift(&mut self, d: i32) {
                self.x += d;
                self.y = d;
            }
        }

        fn helper(p: &Point) -> i32 {
            p.norm()
        }

        fn apply(f: fn(&Point) -> i32, p: &Point) -> i32 {
            f(p)
        }

        fn main() {
            let mut p = Point::new(1);
            let q = Point { x: 1, y: 2 };
            let w = Wrap(3);
            let n = helper(&q);
            let m = apply(crate::helper, &p);
            p.shift(n);
            let Point { x, y } = q;
            let Wrap(inner) = w;
            match p {
                Point { x: 0, .. } => {}
                _ => {}
            }
            let mut total = x + y + inner + m;
            total += LIMIT;
            total = twice!(total);
            let r = &mut total;
            *r = 5;
            unsafe {
                TOTAL = total;
            }
            let v = vec![Point { x: 1, y: 1 }];
            let k = v.len();
            println!("{}", k);
        }
        """;

    private static readonly Lazy<Task<Index>> Built = new(async () => (await ProjectFixture.IndexAsync(new Dictionary<string, string>
    {
        ["Cargo.toml"] = "[package]\nname = \"roles\"\nversion = \"0.1.0\"\nedition = \"2021\"\n",
        ["src/main.rs"] = Main,
    })).Index);

    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Call = (int)OccurrenceRole.Call;
    private const int Instantiation = (int)OccurrenceRole.Instantiation;

    /// <summary>The single occurrence of <paramref name="symbolSuffix"/> (or of a local, for <c>local</c>) spanning the <paramref name="nth"/> <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static async Task<Occurrence> One(string line, string text, string symbolSuffix, int nth = 0)
    {
        var document = (await Built.Value).Documents.Single(d => d.RelativePath == "src/main.rs");
        var rows = Main.Split('\n');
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

        // the source is ASCII: a character is a UTF-8 byte
        var found = document.Occurrences
            .Where(o => o.GetSourceRange() == new ScipSharp.Range(row, column, row, column + text.Length))
            .Where(o => symbolSuffix == "local" ? o.Symbol.StartsWith("local ", StringComparison.Ordinal) : o.Symbol.EndsWith(symbolSuffix, StringComparison.Ordinal))
            .ToList();
        if (found.Count != 1)
        {
            throw new InvalidOperationException($"{found.Count} occurrences of '{symbolSuffix}' at '{text}' on '{line}'");
        }

        return found[0];
    }

    private static async Task AssertRoles(string line, string text, string symbolSuffix, int roles, int access, int nth = 0)
    {
        var occurrence = await One(line, text, symbolSuffix, nth);
        await Assert.That(occurrence.OccurrenceRoles).IsEqualTo(roles);
        await Assert.That(occurrence.SymbolRoles & (Read | Write)).IsEqualTo(access);
    }

    [Test]
    public async Task FunctionsMethodsAndMacrosAreCalled()
    {
        await AssertRoles("let mut p = Point::new(1);", "new", "]new().", Call, 0);
        await AssertRoles("let n = helper(&q);", "helper", " helper().", Call, 0);
        await AssertRoles("p.shift(n);", "shift", "]shift().", Call, 0);
        await AssertRoles("p.norm()", "norm", "]norm().", Call, 0);
        await AssertRoles("total = twice!(total);", "twice", " twice!", Call, 0);
    }

    [Test]
    public async Task AFunctionPassedAsAValueIsNotCalled()
    {
        await AssertRoles("let m = apply(crate::helper, &p);", "helper", " helper().", 0, 0);
        await AssertRoles("let m = apply(crate::helper, &p);", "apply", " apply().", Call, 0);
        // calling a parameter that holds a function reads the parameter: it names no function
        await AssertRoles("f(p)", "f", "local", 0, Read);
    }

    [Test]
    public async Task DeclarationsCarryNoBits()
    {
        var definitions = (await Built.Value).Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & (Read | Write)) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task StructExpressionsAndTupleConstructorsInstantiate()
    {
        await AssertRoles("let q = Point { x: 1, y: 2 };", "Point", " Point#", Instantiation, 0);
        await AssertRoles("Point { x, y: 0 }", "Point", " Point#", Instantiation, 0);
        await AssertRoles("let w = Wrap(3);", "Wrap", " Wrap#", Instantiation, 0);
        await AssertRoles("let v = vec![Point { x: 1, y: 1 }];", "vec", "macros/vec!", Call, 0);
        await AssertRoles("println!(\"{}\", k);", "println", "macros/println!", Call, 0);
        await AssertRoles("let k = v.len();", "len", "]len().", Call, 0);
    }

    [Test]
    public async Task PatternsAndTypesAreNotInstantiations()
    {
        await AssertRoles("let Point { x, y } = q;", "Point", " Point#", 0, 0);
        await AssertRoles("let Wrap(inner) = w;", "Wrap", " Wrap#", 0, 0);
        await AssertRoles("Point { x: 0, .. } => {}", "Point", " Point#", 0, 0);
        await AssertRoles("pub fn new(x: i32) -> Point {", "Point", " Point#", 0, 0);
        await AssertRoles("impl Point {", "Point", " Point#", 0, 0);
        await AssertRoles("fn helper(p: &Point) -> i32 {", "Point", " Point#", 0, 0);
        // a macro's arguments can be a pattern (matches!(x, Point { .. })): a struct there is not marked
        await AssertRoles("let v = vec![Point { x: 1, y: 1 }];", "Point", " Point#", 0, 0);
    }

    [Test]
    public async Task DataInValuePositionIsRead()
    {
        await AssertRoles("let n = helper(&q);", "n", "local", 0, 0);
        await AssertRoles("p.shift(n);", "n", "local", 0, Read);
        await AssertRoles("p.shift(n);", "p", "local", 0, Read);
        await AssertRoles("self.x * self.x + self.y * self.y", "x", "#x.", 0, Read);
        await AssertRoles("total += LIMIT;", "LIMIT", " LIMIT.", 0, Read);
        await AssertRoles("let mut total = x + y + inner + m;", "inner", "local", 0, Read);
    }

    [Test]
    public async Task AssignmentTargetsAreWritten()
    {
        await AssertRoles("self.y = d;", "y", "#y.", 0, Write);
        await AssertRoles("self.y = d;", "self", "local", 0, Read);
        await AssertRoles("total = twice!(total);", "total", "local", 0, Write);
        await AssertRoles("TOTAL = total;", "TOTAL", " TOTAL.", 0, Write);
        await AssertRoles("TOTAL = total;", "total", "local", 0, Read);
    }

    [Test]
    public async Task CompoundAssignmentsReadAndWrite()
    {
        await AssertRoles("total += LIMIT;", "total", "local", 0, Read | Write);
        await AssertRoles("self.x += d;", "x", "#x.", 0, Read | Write);
    }

    [Test]
    public async Task BorrowsAndDereferencedTargetsAreNotWrites()
    {
        await AssertRoles("let n = helper(&q);", "q", "local", 0, 0);
        await AssertRoles("let r = &mut total;", "total", "local", 0, 0);
        // *r = 5 writes what r points to, r itself is only read
        await AssertRoles("*r = 5;", "r", "local", 0, Read);
    }

    [Test]
    public async Task StructLiteralFieldsHaveNoAccess()
    {
        // a field named in braces is set in an expression and read in a pattern: neither is marked
        await AssertRoles("let q = Point { x: 1, y: 2 };", "x", "#x.", 0, 0);
        await AssertRoles("Point { x: 0, .. } => {}", "x", "#x.", 0, 0);
    }
}
