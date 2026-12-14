using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Clang.Tests;

/// <summary>
/// The <see cref="OccurrenceRole"/> bits and the access bits the indexer sets: each test looks at the occurrences spanning exactly
/// one name of a small translation unit and checks which bits they carry, and which occurrences must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Header = """
        #pragma once
        struct Error {
            Error(const char* m) : msg(m) {}
            const char* msg;
        };
        struct Other {};
        """;

    private const string Source = """
        #include "h.h"
        #define TWICE(x) ((x) * 2)
        #define LIMIT 10

        struct Base {
            Base(int v) : value(v) {}
            int value;
        };

        struct Point : public Base {
            Point(int x, int y) : Base(x), y(y) {}
            Point() : Base(0), y(0) {}
            int y;
            int norm() const { return value * value + y * y; }
            void shift(int d);
        };

        int counter = 0;

        void Point::shift(int d) {
            value += d;
            this->y = d;
            counter++;
        }

        int helper(const Point& p) { return p.norm(); }

        int apply(int (*f)(const Point&), const Point& p) { return f(p); }

        void use(int* n) {}

        int main() {
            Point p(1, 2);
            Point* q = new Point(3, 4);
            Point r = Point(5, 6);
            int n = helper(p);
            int m = apply(helper, *q);
            p.shift(n);
            n = TWICE(m);
        #ifdef LIMIT
            n += LIMIT;
        #endif
            use(&n);
            int* k = &n;
            *k = 7;
            counter = n;
            try {
                if (n > 3) throw Error("x");
                throw Other{};
            } catch (const Error& e) {
                throw;
            } catch (Other) {
            }
            delete q;
            return r.norm() + Point{}.y;
        }
        """;

    private static readonly Lazy<Task<Document>> Built = new(async () =>
    {
        var dir = Directory.CreateTempSubdirectory("scip-clang-roles").FullName;
        try
        {
            var src = Path.Combine(dir, "a.cc");
            await File.WriteAllTextAsync(src, Source);
            await File.WriteAllTextAsync(Path.Combine(dir, "h.h"), Header);
            await File.WriteAllTextAsync(Path.Combine(dir, "compile_commands.json"),
                System.Text.Json.JsonSerializer.Serialize(new[] { new { directory = dir, file = src, arguments = new[] { "cc", "-std=c++17", "-c", src } } }));
            var output = Path.Combine(dir, "index.scip");
            var code = await new ClangIndexer().IndexAsync(new IndexerOptions(dir, output, []), CancellationToken.None);
            if (code != 0)
            {
                throw new InvalidOperationException("indexing failed");
            }

            return Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output)).Documents.Single(d => d.RelativePath == "a.cc");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    });

    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Call = (int)OccurrenceRole.Call;
    private const int Instantiation = (int)OccurrenceRole.Instantiation;
    private const int Raise = (int)OccurrenceRole.Raise;
    private const int Catch = (int)OccurrenceRole.Catch;

    /// <summary>The single occurrence of <paramref name="symbolSuffix"/> (of a local, for <c>local</c>; of a function, for a name ending in <c>(</c>) spanning the <paramref name="nth"/> <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static async Task<Occurrence> One(string line, string text, string symbolSuffix, int nth = 0)
    {
        var document = await Built.Value;
        var rows = Source.Split('\n');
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
            .Where(o => symbolSuffix switch
            {
                "local" => o.Symbol.StartsWith("local ", StringComparison.Ordinal),
                // a function: the name up to its disambiguator
                [.., '('] => o.Symbol.Contains(symbolSuffix, StringComparison.Ordinal),
                _ => o.Symbol.EndsWith(symbolSuffix, StringComparison.Ordinal),
            })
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
    public async Task FunctionsMethodsAndFunctionLikeMacrosAreCalled()
    {
        await AssertRoles("int n = helper(p);", "helper", " helper(", Call, 0);
        await AssertRoles("p.shift(n);", "shift", "#shift(", Call, 0);
        await AssertRoles("int helper(const Point& p) { return p.norm(); }", "norm", "#norm(", Call, 0);
        await AssertRoles("n = TWICE(m);", "TWICE", "!", Call, 0);
    }

    [Test]
    public async Task FunctionValuesObjectLikeMacrosAndDeclarationsAreNotCalls()
    {
        await AssertRoles("int m = apply(helper, *q);", "helper", " helper(", 0, 0);
        await AssertRoles("int m = apply(helper, *q);", "apply", " apply(", Call, 0);
        // calling through a function pointer reads the parameter: it names no function
        await AssertRoles("return f(p); }", "f", "local", 0, Read, nth: 1);
        await AssertRoles("n += LIMIT;", "LIMIT", "!", 0, 0);
        await AssertRoles("#ifdef LIMIT", "LIMIT", "!", 0, 0);
        await AssertRoles("void shift(int d);", "shift", "#shift(", 0, 0);
    }

    [Test]
    public async Task DefinitionsCarryNoBits()
    {
        var definitions = (await Built.Value).Occurrences.Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & (Read | Write)) != 0).Select(o => o.Symbol)).IsEmpty();
    }

    [Test]
    public async Task CreatedObjectsAreInstantiated()
    {
        await AssertRoles("Point* q = new Point(3, 4);", "Point", " Point#", Instantiation, 0, nth: 1);
        await AssertRoles("Point r = Point(5, 6);", "Point", " Point#", Instantiation, 0, nth: 1);
        await AssertRoles("return r.norm() + Point{}.y;", "Point", " Point#", Instantiation, 0);
        // the variable of a constructor-call declaration names the constructor: the only occurrence there
        await AssertRoles("Point p(1, 2);", "p", "#Point(", Instantiation, 0);
    }

    [Test]
    public async Task TypesBaseClausesAndBaseInitializersAreNotInstantiations()
    {
        await AssertRoles("Point p(1, 2);", "Point", " Point#", 0, 0);
        await AssertRoles("struct Point : public Base {", "Base", " Base#", 0, 0);
        await AssertRoles("Point(int x, int y) : Base(x), y(y) {}", "Base", "#Base(", 0, 0);
        await AssertRoles("int helper(const Point& p) { return p.norm(); }", "Point", " Point#", 0, 0);
    }

    [Test]
    public async Task ThrownAndCaughtClassesAreMarked()
    {
        await AssertRoles("if (n > 3) throw Error(\"x\");", "Error", " Error#", Raise | Instantiation, 0);
        await AssertRoles("throw Other{};", "Other", " Other#", Raise | Instantiation, 0);
        await AssertRoles("} catch (const Error& e) {", "Error", " Error#", Catch, 0);
        await AssertRoles("} catch (Other) {", "Other", " Other#", Catch, 0);
    }

    [Test]
    public async Task TheIncludedFileIsIncluded()
    {
        await AssertRoles("#include \"h.h\"", "h.h", "h.h`/", (int)OccurrenceRole.Include, 0);
    }

    [Test]
    public async Task DataInValuePositionIsRead()
    {
        await AssertRoles("int n = helper(p);", "p", "local", 0, Read, nth: 1);
        await AssertRoles("int norm() const { return value * value + y * y; }", "value", "#value.", 0, Read);
        await AssertRoles("counter = n;", "n", "local", 0, Read, nth: 1);
    }

    [Test]
    public async Task AssignmentTargetsAreWritten()
    {
        await AssertRoles("counter = n;", "counter", " counter.", 0, Write);
        await AssertRoles("this->y = d;", "y", "#y.", 0, Write);
        await AssertRoles("n = TWICE(m);", "n", "local", 0, Write);
    }

    [Test]
    public async Task CompoundAssignmentsAndIncrementsReadAndWrite()
    {
        await AssertRoles("value += d;", "value", "#value.", 0, Read | Write);
        await AssertRoles("counter++;", "counter", " counter.", 0, Read | Write);
        await AssertRoles("n += LIMIT;", "n", "local", 0, Read | Write);
    }

    [Test]
    public async Task AddressesAndDereferencedTargetsAreNotWrites()
    {
        await AssertRoles("use(&n);", "n", "local", 0, 0);
        await AssertRoles("int* k = &n;", "n", "local", 0, 0, nth: 1);
        await AssertRoles("*k = 7;", "k", "local", 0, Read);
        // a member initializer initializes the member: neither
        await AssertRoles("Point(int x, int y) : Base(x), y(y) {}", "y", "#y.", 0, 0, nth: 1);
    }
}
