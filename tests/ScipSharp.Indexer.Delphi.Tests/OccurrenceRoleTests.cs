namespace ScipSharp.Indexer.Delphi.Tests;

/// <summary>
/// The <see cref="Occurrence.OccurrenceRoles"/> and the data access roles the indexer sets: each test looks at the occurrences
/// spanning exactly one name of a small program and checks which roles they carry, and which occurrences must not carry them.
/// The program is the Pascal indexer's test program (in Delphi syntax): both indexers set the roles by the same rules.
/// </summary>
public class OccurrenceRoleTests
{
    private const string Source = """
        program P;
        uses System.SysUtils;
        type
          EMine = class(Exception)
          end;
          TPoint = record
            X, Y: Integer;
          end;
          TNotify = procedure;
          TSvc = class
          private
            FCount: Integer;
          public
            Pos: TPoint;
            constructor Create;
            function Next: Integer;
            procedure Work(A: Integer; var B: Integer; out C: Integer; const D: Integer);
            property Count: Integer read FCount write FCount;
          end;

        var
          gSvc: TSvc;
          gN, gM, gK: Integer;
          gP: TPoint;
          gHook: TNotify;
          gPtr: ^Integer;
          gArr: array of Integer;

        constructor TSvc.Create;
        begin
          inherited;
          FCount := 0;
        end;

        function TSvc.Next: Integer;
        begin
          Result := FCount;
        end;

        procedure TSvc.Work(A: Integer; var B: Integer; out C: Integer; const D: Integer);
        begin
        end;

        procedure Tick;
        begin
        end;

        function Ready: Boolean;
        begin
          Ready := True;
        end;

        begin
          gSvc := TSvc.Create;
          gSvc := TSvc.Create();
          gN := gSvc.Next;
          gN := gSvc.Next + 1;
          gSvc.Work(gN, gM, gK, gN);
          Tick;
          gHook := Tick;
          gHook := @Tick;
          if Ready then
            Tick;
          gSvc.Count := gN;
          gM := gSvc.Count;
          gP.X := 1;
          gN := gP.Y;
          gSvc.Pos.X := 2;
          gPtr^ := 3;
          Inc(gN);
          for gN in gArr do
            Tick;
          gPtr := @gM;
          try
            raise EMine.Create('x');
          except
            on E: EMine do
              raise;
            on Exception do
              raise EMine.CreateFmt('%d', [gN]);
          end;
          try
            Tick;
          except
            on E: Exception do
              raise E;
          end;
        end.
        """;

    private static readonly Lazy<Document> Built = new(() =>
        TestUtil.Index(new Dictionary<string, string> { ["p.dpr"] = Source }).Documents.Single(d => d.RelativePath == "p.dpr"));

    /// <summary>The occurrences spanning exactly the <paramref name="nth"/> spelling of <paramref name="text"/> on the first line starting with <paramref name="line"/>.</summary>
    private static List<Occurrence> At(string line, string text, int nth = 0)
    {
        var rows = Source.Split('\n');
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line.TrimStart(), StringComparison.Ordinal));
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

        return [.. Built.Value.Occurrences.Where(o => o.GetSourceRange() is { } r && r.Start.Line == row && r.Start.Character == column && r.End.Character == column + text.Length)];
    }

    /// <summary>The one occurrence of the name.</summary>
    private static async Task<Occurrence> One(string line, string text, int nth = 0)
    {
        var found = At(line, text, nth);
        await Assert.That(found.Count).IsEqualTo(1);
        return found[0];
    }

    private static async Task AssertRoles(string line, string text, OccurrenceRole expected, int nth = 0)
    {
        var occ = await One(line, text, nth);
        await Assert.That(occ.OccurrenceRoles).IsEqualTo((int)expected);
    }

    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private static async Task AssertAccess(string line, string text, int expected, int nth = 0)
    {
        var occ = await One(line, text, nth);
        await Assert.That(occ.SymbolRoles & (Read | Write)).IsEqualTo(expected);
    }

    [Test]
    public async Task RoutinesCalledWithArgumentsOrAsStatementsAreCalls()
    {
        await AssertRoles("gSvc.Work(gN, gM, gK, gN);", "Work", OccurrenceRole.Call);
        await AssertRoles("Tick;", "Tick", OccurrenceRole.Call);
        await AssertRoles("gN := gSvc.Next + 1;", "Next", OccurrenceRole.Call);
        await AssertRoles("if Ready then", "Ready", OccurrenceRole.Call);
        // a function without arguments assigned to an Integer is called
        await AssertRoles("gN := gSvc.Next;", "Next", OccurrenceRole.Call);
        // inherited; calls the inherited constructor
        await AssertRoles("inherited;", "inherited", OccurrenceRole.Call);
    }

    [Test]
    public async Task DeclarationsAndRoutineValuesAreNotCalls()
    {
        await AssertRoles("function Next: Integer;", "Next", 0);
        await AssertRoles("function TSvc.Next: Integer;", "Next", 0);
        await AssertRoles("procedure Tick;", "Tick", 0);
        // a procedure assigned to a procedural variable, or its address taken, is not called
        await AssertRoles("gHook := Tick;", "Tick", 0);
        await AssertRoles("gHook := @Tick;", "Tick", 0);
        // a function's own name as its result is written to, not called (and is no data)
        await AssertRoles("Ready := True;", "Ready", 0);
        await AssertAccess("Ready := True;", "Ready", 0);
    }

    [Test]
    public async Task ConstructorsThroughAClassInstantiateIt()
    {
        await AssertRoles("gSvc := TSvc.Create;", "TSvc", OccurrenceRole.Instantiation);
        await AssertRoles("gSvc := TSvc.Create;", "Create", OccurrenceRole.Call);
        await AssertRoles("gSvc := TSvc.Create();", "TSvc", OccurrenceRole.Instantiation);
        await AssertRoles("gSvc := TSvc.Create();", "Create", OccurrenceRole.Call);
        // the declaration and the implementation of the constructor, and the class in a type, are not
        await AssertRoles("constructor TSvc.Create;", "TSvc", 0);
        await AssertRoles("gSvc: TSvc;", "TSvc", 0);
    }

    [Test]
    public async Task RaisedClassesAreRaisedAndCreated()
    {
        await AssertRoles("raise EMine.Create('x');", "EMine", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        await AssertRoles("raise EMine.Create('x');", "Create", OccurrenceRole.Call);
        await AssertRoles("raise EMine.CreateFmt('%d', [gN]);", "EMine", OccurrenceRole.Raise | OccurrenceRole.Instantiation);
        // raising an object again raises no class
        await AssertRoles("raise E;", "E", 0);
        await AssertAccess("raise E;", "E", Read);
    }

    [Test]
    public async Task HandledClassesAreCaught()
    {
        await AssertRoles("on E: EMine do", "EMine", OccurrenceRole.Catch);
        await AssertRoles("on Exception do", "Exception", OccurrenceRole.Catch);
        await AssertRoles("on E: Exception do", "Exception", OccurrenceRole.Catch);
        // the handler's variable is declared, not caught; the class declaration is no catch
        await AssertRoles("on E: EMine do", "E", 0);
        await AssertRoles("EMine = class(Exception)", "Exception", 0);
    }

    [Test]
    public async Task PropertySpecifiersNameTheirAccessors()
    {
        // read FCount / write FCount in a declaration access nothing
        await AssertAccess("property Count: Integer read FCount write FCount;", "FCount", 0);
        await AssertAccess("property Count: Integer read FCount write FCount;", "FCount", 0, nth: 1);
    }

    [Test]
    public async Task AssignmentTargetsAreWrittenAndValuesRead()
    {
        await AssertAccess("gN := gSvc.Next;", "gN", Write);
        await AssertAccess("gN := gSvc.Next;", "gSvc", Read);
        await AssertAccess("FCount := 0;", "FCount", Write);
        await AssertAccess("Result := FCount;", "FCount", Read);
        // Result is not recorded as an occurrence here
        await Assert.That(At("Result := FCount;", "Result")).IsEmpty();
        await AssertAccess("gSvc.Count := gN;", "Count", Write);
        await AssertAccess("gSvc.Count := gN;", "gSvc", Read);
        await AssertAccess("gSvc.Count := gN;", "gN", Read);
        await AssertAccess("gM := gSvc.Count;", "Count", Read);
        // the variable of a for-in loop is written
        await AssertAccess("for gN in gArr do", "gN", Write);
        await AssertAccess("for gN in gArr do", "gArr", Read);
        await AssertAccess("Inc(gN);", "gN", Read | Write);
    }

    [Test]
    public async Task ValueQualifiersShareTheAccessAndReferencesAreRead()
    {
        await AssertAccess("gP.X := 1;", "gP", Write);
        await AssertAccess("gP.X := 1;", "X", Write);
        await AssertAccess("gN := gP.Y;", "gP", Read);
        await AssertAccess("gSvc.Pos.X := 2;", "gSvc", Read);
        await AssertAccess("gSvc.Pos.X := 2;", "Pos", Write);
        // the pointer is read, what it points to is written
        await AssertAccess("gPtr^ := 3;", "gPtr", Read);
    }

    [Test]
    public async Task ArgumentsFollowTheirParameters()
    {
        await AssertAccess("gSvc.Work(gN, gM, gK, gN);", "gN", Read);
        await AssertAccess("gSvc.Work(gN, gM, gK, gN);", "gM", 0);
        await AssertAccess("gSvc.Work(gN, gM, gK, gN);", "gK", Write);
        await AssertAccess("gSvc.Work(gN, gM, gK, gN);", "gN", Read, nth: 1);
        // an address taken is neither read nor written
        await AssertAccess("gPtr := @gM;", "gM", 0);
        await AssertAccess("gPtr := @gM;", "gPtr", Write);
    }

    [Test]
    public async Task NoDeclarationCarriesARole()
    {
        var definitions = Built.Value.Occurrences.Where(o => SymbolRole.Definition.Matches(o)).ToList();
        await Assert.That(definitions).IsNotEmpty();
        await Assert.That(definitions.Where(o => o.OccurrenceRoles != 0 || (o.SymbolRoles & (Read | Write)) != 0).Select(o => o.Symbol)).IsEmpty();
    }
}
