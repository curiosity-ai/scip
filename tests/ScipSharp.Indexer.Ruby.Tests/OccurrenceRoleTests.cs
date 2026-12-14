namespace ScipSharp.Indexer.Ruby.Tests;

/// <summary>
/// The roles the indexer gives a reference: each test looks at the occurrences spanning exactly one name of a small source and
/// checks the <see cref="OccurrenceRole"/>s and the upstream access roles they carry, and which must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Source = """
        class AppError < StandardError
        end

        class OtherError < StandardError
        end

        class Service
          LIMIT = 3

          def initialize
            @count = 0
          end

          def work(n)
            @count += n
            helper(n)
            @count
          end

          def helper(x)
            x
          end

          def self.build
            Service.new
          end
        end

        module Runner
          def self.go(items)
            svc = Service.new
            svc.work(Service::LIMIT)
            total = items.size
            total = total + 1
            raise AppError, "bad" if total > 10
            raise OtherError.new("x") unless total
            raise AppError
            begin
              svc.work(1)
            rescue AppError, OtherError => e
              raise e
            rescue
              nil
            end
            value = svc.helper(2) rescue OtherError
            Service.build.work(3)
            total
          end
        end
        """;

    private const OccurrenceRole None = OccurrenceRole.UnspecifiedOccurrenceRole;
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private static readonly Lazy<Document> Built = new(() => RubyIndexer.IndexSources([("a.rb", Source)], new GemMetadata("g", "1.0"))[0]);

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var rows = Source.Split('\n');
        // a line ending in a newline is matched whole
        var row = Array.FindIndex(rows, r => line.EndsWith('\n') ? r.Trim() == line.TrimEnd('\n') : r.TrimStart().StartsWith(line, StringComparison.Ordinal));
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

        return [.. Built.Value.Occurrences.Where(o => o.SingleLineRange is { } r && r.Line == row && r.StartCharacter == column && r.EndCharacter == column + text.Length)];
    }

    /// <summary>Asserts that some occurrence at the name has exactly <paramref name="roles"/> and <paramref name="access"/>, and none has other roles.</summary>
    private static async Task AssertRoles(string line, string text, OccurrenceRole roles, int access, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found).IsNotEmpty();
        await Assert.That(found.Select(o => (OccurrenceRole)o.OccurrenceRoles).Distinct()).IsEquivalentTo(new[] { roles });
        await Assert.That(found.Any(o => (o.SymbolRoles & Access) == access)).IsTrue();
    }

    [Test]
    public async Task MethodCallsAreCalls()
    {
        await AssertRoles("helper(n)", "helper", OccurrenceRole.Call, 0);
        await AssertRoles("svc.work(Service::LIMIT)", "work", OccurrenceRole.Call, 0);
        await AssertRoles("value = svc.helper(2)", "helper", OccurrenceRole.Call, 0);
    }

    [Test]
    public async Task DefinitionsAreNotCalls()
    {
        await AssertRoles("def work(n)", "work", None, 0);
        await AssertRoles("def helper(x)", "helper", None, 0);
    }

    [Test]
    public async Task NewInstantiatesTheClass()
    {
        await AssertRoles("svc = Service.new", "Service", OccurrenceRole.Instantiation, 0);
        await AssertRoles("Service.new", "Service", OccurrenceRole.Instantiation, 0);
        // a class a method is called on, a scope qualifier and a superclass are not instantiated
        await AssertRoles("Service.build.work(3)", "Service", None, 0);
        await AssertRoles("svc.work(Service::LIMIT)", "Service", None, 0);
        await AssertRoles("class AppError < StandardError", "StandardError", None, 0);
    }

    [Test]
    public async Task RaisedClassesAreRaisedAndARaisedVariableIsNot()
    {
        await AssertRoles("raise AppError, \"bad\"", "AppError", OccurrenceRole.Raise, 0);
        await AssertRoles("raise OtherError.new", "OtherError", OccurrenceRole.Raise | OccurrenceRole.Instantiation, 0);
        await AssertRoles("raise AppError\n", "AppError", OccurrenceRole.Raise, 0);
        await AssertRoles("raise e", "e", None, Read, nth: 1);
    }

    [Test]
    public async Task RescuedClassesAreCaught()
    {
        await AssertRoles("rescue AppError, OtherError", "AppError", OccurrenceRole.Catch, 0);
        await AssertRoles("rescue AppError, OtherError", "OtherError", OccurrenceRole.Catch, 0);
        // a bare rescue catches StandardError, referenced at the keyword
        await Assert.That(At("rescue\n", "rescue").Single().OccurrenceRoles).IsEqualTo((int)OccurrenceRole.Catch);
        // the value of a rescue modifier is not caught
        await AssertRoles("value = svc.helper(2) rescue OtherError", "OtherError", None, 0);
    }

    [Test]
    public async Task DataIsReadAndWrittenAndAClassIsNotData()
    {
        await AssertRoles("total = total + 1", "total", None, Write);
        await AssertRoles("total = total + 1", "total", None, Read, nth: 1);
        await AssertRoles("svc.work(Service::LIMIT)", "LIMIT", None, Read);
        await AssertRoles("svc.work(Service::LIMIT)", "svc", None, Read);
        await AssertRoles("@count += n", "@count", None, Write);
        await AssertRoles("@count += n", "@count", None, Read);
        await AssertRoles("svc = Service.new", "Service", OccurrenceRole.Instantiation, 0);
        await Assert.That(At("svc = Service.new", "Service").All(o => (o.SymbolRoles & Access) == 0)).IsTrue();
    }
}
