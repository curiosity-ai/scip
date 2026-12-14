namespace ScipSharp.Indexer.Vb6.Tests;

/// <summary>
/// The access roles (<see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/>) and the <see cref="OccurrenceRole"/>s
/// (<see cref="Occurrence.OccurrenceRoles"/>) the indexer sets: each test looks at the reference spanning exactly one name of a small
/// project and checks which roles it carries, and which references must not carry them.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;
    private const int Access = Read | Write;

    private const string Account = """
        VERSION 1.0 CLASS
        BEGIN
          MultiUse = -1  'True
        END
        Attribute VB_Name = "Account"
        Private m_balance As Currency
        Public Property Get Balance() As Currency
            Balance = m_balance
        End Property
        Public Property Let Balance(ByVal value As Currency)
            m_balance = value
        End Property
        Public Sub Deposit(ByVal amount As Currency)
            m_balance = m_balance + amount
        End Sub
        """;

    private const string Main = """
        Attribute VB_Name = "Main"
        Private m_auto As New Account
        Private Declare Function GetTickCount Lib "kernel32" () As Long
        Public Function Twice(ByVal n As Long) As Long
            Twice = n * 2
        End Function
        Public Sub Run()
            Dim acc As Account
            Dim total As Long
            Dim items(10) As Long
            Dim i As Long
            Set acc = New Account
            acc.Deposit total
            acc.Balance = total
            total = acc.Balance + Twice(i)
            items(i) = total
            If total > i Then Call Run
            For i = 1 To total
            Next i
            total = GetTickCount
            Call Helper(AddressOf Twice)
            Twice total
        End Sub
        Private Sub Helper(ByVal p As Long)
        End Sub
        """;

    private sealed record Indexed(Index Index);

    private static readonly Lazy<Indexed> Built = new(() =>
    {
        using var dir = TestSupport.Files(("Account.cls", Account), ("Main.bas", Main));
        return new Indexed(TestSupport.Build(dir.Path));
    });

    /// <summary>The references spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line containing <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0, string file = "Main.bas")
    {
        var rows = (file == "Main.bas" ? Main : Account).ReplaceLineEndings("\n").Split('\n');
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

    private static async Task<Occurrence> Single(string line, string text, int nth = 0, string file = "Main.bas")
    {
        var found = At(line, text, nth, file);
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0, string file = "Main.bas") =>
        await Assert.That((await Single(line, text, nth, file)).SymbolRoles & Access).IsEqualTo(expected);

    private static async Task AssertRole(string line, string text, OccurrenceRole expected, int nth = 0, string file = "Main.bas") =>
        await Assert.That((OccurrenceRole)(await Single(line, text, nth, file)).OccurrenceRoles).IsEqualTo(expected);

    [Test]
    public async Task AssignmentsWriteTheTargetAndReadTheValue()
    {
        await AssertAccess("total = acc.Balance + Twice(i)", "total", Write);
        await AssertAccess("total = acc.Balance + Twice(i)", "acc", Read);
        await AssertAccess("total = acc.Balance + Twice(i)", "Balance", Read);
        await AssertAccess("items(i) = total", "items", Write);
        await AssertAccess("items(i) = total", "i", Read, nth: 1);
        await AssertAccess("items(i) = total", "total", Read);
        await AssertAccess("acc.Balance = total", "Balance", Write);
        await AssertAccess("acc.Balance = total", "acc", 0);
        await AssertAccess("m_balance = m_balance + amount", "m_balance", Write, file: "Account.cls");
        await AssertAccess("m_balance = m_balance + amount", "m_balance", Read, nth: 1, file: "Account.cls");
        await AssertAccess("m_balance = m_balance + amount", "amount", Read, file: "Account.cls");
    }

    [Test]
    public async Task ConditionsAndLoops()
    {
        await AssertAccess("If total > i Then", "total", Read);
        await AssertAccess("If total > i Then", "i", Read);
        await AssertAccess("For i = 1 To total", "i", Write);
        await AssertAccess("For i = 1 To total", "total", Read);
    }

    [Test]
    public async Task ArgumentsAndReturnValuesHaveNoAccess()
    {
        // ByRef by default: the procedure may read or write them
        await AssertAccess("total = acc.Balance + Twice(i)", "i", 0, nth: 1);
        await AssertAccess("acc.Deposit total", "total", 0);
        // the return value of a function or property is assigned or read inside it: no access, no call
        await AssertAccess("Twice = n * 2", "Twice", 0);
        await AssertRole("Twice = n * 2", "Twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertAccess("Balance = m_balance", "Balance", 0, file: "Account.cls");
        await AssertAccess("Balance = m_balance", "m_balance", Read, file: "Account.cls");
    }

    [Test]
    public async Task ProceduresAreCalledWithOrWithoutParentheses()
    {
        await AssertRole("total = acc.Balance + Twice(i)", "Twice", OccurrenceRole.Call);
        await AssertRole("acc.Deposit total", "Deposit", OccurrenceRole.Call);
        await AssertRole("If total > i Then Call Run", "Run", OccurrenceRole.Call);
        await AssertRole("total = GetTickCount", "GetTickCount", OccurrenceRole.Call);
        await AssertRole("    Twice total", "Twice", OccurrenceRole.Call);
        await AssertRole("Call Helper(AddressOf Twice)", "Helper", OccurrenceRole.Call);
        await AssertAccess("total = acc.Balance + Twice(i)", "Twice", 0);
    }

    [Test]
    public async Task AddressOfAndPropertiesAreNotCalls()
    {
        await AssertRole("Call Helper(AddressOf Twice)", "Twice", OccurrenceRole.UnspecifiedOccurrenceRole);
        await AssertRole("acc.Balance = total", "Balance", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task NewInstantiatesTheClass()
    {
        await AssertRole("Set acc = New Account", "Account", OccurrenceRole.Instantiation);
        await AssertAccess("Set acc = New Account", "acc", Write);
        await AssertRole("Private m_auto As New Account", "Account", OccurrenceRole.Instantiation);
        await AssertRole("Dim acc As Account", "Account", OccurrenceRole.UnspecifiedOccurrenceRole);
    }

    [Test]
    public async Task DefinitionsCarryNoRole()
    {
        var definitions = Built.Value.Index.Documents.SelectMany(d => d.Occurrences).Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & Access) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
