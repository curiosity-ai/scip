using static ScipSharp.Indexer.Lean.Tests.TestSupport;

namespace ScipSharp.Indexer.Lean.Tests;

/// <summary>Every declaration form gets a definition with the right symbol, kind and enclosing range.</summary>
public class DeclarationTests
{
    private const string Source = """
        namespace Geo

        structure Point where
          x : Nat
          y : Nat := 0

        structure Point3 extends Point where
          z : Nat

        inductive Color where
          | red | green
          | rgb (r g b : Nat)

        class Size (α : Type) where
          size : α → Nat

        instance : Size Point where
          size p := p.x + p.y

        instance pointSize3 : Size Point3 := ⟨fun p => p.z⟩

        def origin : Point := ⟨0, 0⟩
        theorem origin_x : origin.x = 0 := rfl
        lemma origin_y : origin.y = 0 := rfl
        abbrev Coord := Nat
        axiom magic : Nat
        opaque hidden : Nat
        example : origin.x = 0 := rfl

        def Point.norm (p : Point) : Nat := p.x * p.x + p.y * p.y

        def withAux (n : Nat) : Nat := aux n + 1
        where
          aux (k : Nat) : Nat := k * 2

        mutual
          def isEven : Nat → Bool
            | 0 => true
            | n + 1 => isOdd n
          def isOdd : Nat → Bool
            | 0 => false
            | n + 1 => isEven n
        end

        end Geo
        """;

    private static readonly Indexed P = Build("Geo.lean", Source);

    [Test]
    public async Task IndexIsLintClean() => await Assert.That(Lint(P.Index)).IsEmpty();

    [Test]
    [Arguments("structure Point where", "Point", "Geo/Point#", SymbolInformation.Types.Kind.Struct)]
    [Arguments("  x : Nat", "x", "Geo/Point#x.", SymbolInformation.Types.Kind.Field)]
    [Arguments("  z : Nat", "z", "Geo/Point3#z.", SymbolInformation.Types.Kind.Field)]
    [Arguments("inductive Color", "Color", "Geo/Color#", SymbolInformation.Types.Kind.Type)]
    [Arguments("| red | green", "red", "Geo/Color#red.", SymbolInformation.Types.Kind.Constructor)]
    [Arguments("| red | green", "green", "Geo/Color#green.", SymbolInformation.Types.Kind.Constructor)]
    [Arguments("| rgb (r g b", "rgb", "Geo/Color#rgb.", SymbolInformation.Types.Kind.Constructor)]
    [Arguments("class Size", "Size", "Geo/Size#", SymbolInformation.Types.Kind.TypeClass)]
    [Arguments("size : α → Nat", "size", "Geo/Size#size.", SymbolInformation.Types.Kind.TypeClassMethod)]
    [Arguments("instance pointSize3", "pointSize3", "Geo/pointSize3.", SymbolInformation.Types.Kind.Instance)]
    [Arguments("def origin", "origin", "Geo/origin.", SymbolInformation.Types.Kind.Function)]
    [Arguments("theorem origin_x", "origin_x", "Geo/origin_x.", SymbolInformation.Types.Kind.Theorem)]
    [Arguments("lemma origin_y", "origin_y", "Geo/origin_y.", SymbolInformation.Types.Kind.Lemma)]
    [Arguments("abbrev Coord", "Coord", "Geo/Coord.", SymbolInformation.Types.Kind.Function)]
    [Arguments("axiom magic", "magic", "Geo/magic.", SymbolInformation.Types.Kind.Axiom)]
    [Arguments("opaque hidden", "hidden", "Geo/hidden.", SymbolInformation.Types.Kind.Constant)]
    [Arguments("def Point.norm", "Point.norm", "Geo/Point#norm.", SymbolInformation.Types.Kind.Function)]
    [Arguments("aux (k : Nat)", "aux", "Geo/withAux/aux.", SymbolInformation.Types.Kind.Function)]
    [Arguments("def isEven", "isEven", "Geo/isEven.", SymbolInformation.Types.Kind.Function)]
    public async Task DeclarationIsDefined(string line, string token, string symbol, SymbolInformation.Types.Kind kind)
    {
        await Assert.That(P.Sym("Geo.lean", line, token)).IsEqualTo(Pkg + symbol);
        await Assert.That(P.IsDef("Geo.lean", line, token)).IsTrue();
        await Assert.That(P.Info(Pkg + symbol).Kind).IsEqualTo(kind);
    }

    [Test]
    public async Task AnonymousInstanceIsNamedLikeLean()
    {
        // Lean's NameGen: `inst` + the class and argument heads
        var occ = P.At("Geo.lean", "instance : Size Point", "instance").Single();
        await Assert.That(occ.Symbol).IsEqualTo(Pkg + "Geo/instSizePoint.");
        await Assert.That(SymbolRole.Definition.Matches(occ)).IsTrue();
        var info = P.Info(Pkg + "Geo/instSizePoint.");
        await Assert.That(info.Relationships.Single().Symbol).IsEqualTo(Pkg + "Geo/Size#");
        await Assert.That(info.Relationships.Single().IsImplementation).IsTrue();
    }

    [Test]
    public async Task ExampleHasNoSymbol()
    {
        var doc = P.Doc("Geo.lean");
        await Assert.That(doc.Symbols.Any(static s => s.Symbol.Contains("example", StringComparison.Ordinal))).IsFalse();

        // ... but its body is still resolved
        await Assert.That(P.Sym("Geo.lean", "example : origin.x", "origin")).IsEqualTo(Pkg + "Geo/origin.");
    }

    [Test]
    public async Task DefinitionsCarryEnclosingRanges()
    {
        var def = P.At("Geo.lean", "structure Point where", "Point").Single();
        await Assert.That(def.TryGetEnclosingSourceRange(out var r)).IsTrue();
        await Assert.That(r.Start.Line).IsEqualTo(2);
        await Assert.That(r.End.Line).IsEqualTo(4);

        var mutualDef = P.At("Geo.lean", "def isOdd", "isOdd").Single();
        await Assert.That(mutualDef.TryGetEnclosingSourceRange(out var m)).IsTrue();
        await Assert.That(m.Start.Line).IsEqualTo(m.End.Line - 2);
    }

    [Test]
    public async Task StructureExtendsIsARelationship()
    {
        var info = P.Info(Pkg + "Geo/Point3#");
        await Assert.That(info.Relationships.Select(static r => r.Symbol)).Contains(Pkg + "Geo/Point#");
        await Assert.That(P.Sym("Geo.lean", "structure Point3 extends Point", "Point")).IsEqualTo(Pkg + "Geo/Point#");
    }

    [Test]
    public async Task MembersResolveInsideTheirDeclarations()
    {
        await Assert.That(P.Sym("Geo.lean", "def withAux", "aux")).IsEqualTo(Pkg + "Geo/withAux/aux.");
        await Assert.That(P.Sym("Geo.lean", "| n + 1 => isOdd n", "isOdd")).IsEqualTo(Pkg + "Geo/isOdd.");
        await Assert.That(P.Sym("Geo.lean", "| n + 1 => isEven n", "isEven")).IsEqualTo(Pkg + "Geo/isEven.");

        // `size p := …` in an instance refers to the class method; `p` is a binder of that method
        await Assert.That(P.Sym("Geo.lean", "size p := p.x", "size")).IsEqualTo(Pkg + "Geo/Size#size.");
        await Assert.That(P.Sym("Geo.lean", "size p := p.x", "p")).StartsWith("local ");
    }

    [Test]
    public async Task ConstructorArgumentsAreLocals()
    {
        var r = P.At("Geo.lean", "| rgb (r g b : Nat)", "r").Single();
        await Assert.That(r.Symbol).StartsWith("local ");
        await Assert.That(SymbolRole.Definition.Matches(r)).IsTrue();
    }
}
