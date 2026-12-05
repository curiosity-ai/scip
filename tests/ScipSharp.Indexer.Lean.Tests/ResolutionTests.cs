using static ScipSharp.Indexer.Lean.Tests.TestSupport;

namespace ScipSharp.Indexer.Lean.Tests;

/// <summary>Name resolution, following Lean's <c>ResolveName.resolveGlobalName</c>.</summary>
public class ResolutionTests
{
    [Test]
    public async Task InnermostNamespaceWinsAndRootEscapes()
    {
        var p = Build("A.lean", """
            def top : Nat := 1
            namespace Outer
            def top : Nat := 2
            namespace Inner
            def a : Nat := top + _root_.top
            end Inner
            end Outer
            def b : Nat := Outer.top + top
            """);
        await Assert.That(p.Sym("A.lean", "def a", "top")).IsEqualTo(Pkg + "Outer/top.");
        await Assert.That(p.Sym("A.lean", "def a", "_root_.top")).IsEqualTo(Pkg + "top.");
        await Assert.That(p.Sym("A.lean", "def b", "Outer.top")).IsEqualTo(Pkg + "Outer/top.");
        await Assert.That(p.Sym("A.lean", "def b", "top", 1)).IsEqualTo(Pkg + "top.");
        await Assert.That(p.Sym("A.lean", "namespace Inner", "Inner")).IsEqualTo(Pkg + "Outer/Inner/");
        await Assert.That(p.Sym("A.lean", "end Inner", "Inner")).IsEqualTo(Pkg + "Outer/Inner/");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task OpenSimpleExplicitHidingRenamingAndIn()
    {
        var p = Build("A.lean", """
            namespace N
            def f : Nat := 1
            def g : Nat := 2
            protected def p : Nat := 3
            end N
            section
            open N
            def useF : Nat := f + g
            def useP : Nat := p
            end
            def outside : Nat := f
            open N (g) in
            def useG : Nat := g
            open N hiding f
            def hid : Nat := f + g
            open N renaming f → ff
            def ren : Nat := ff
            """);
        await Assert.That(p.Sym("A.lean", "def useF", "f")).IsEqualTo(Pkg + "N/f.");
        await Assert.That(p.Sym("A.lean", "def useF", "g")).IsEqualTo(Pkg + "N/g.");

        // a protected name is not brought into scope by `open`
        await Assert.That(p.Sym("A.lean", "def useP", "p")).IsEqualTo(Ext + "p.");

        // `open` ends with its section; `open … in` with its command
        await Assert.That(p.Sym("A.lean", "def outside", "f")).IsEqualTo(Ext + "f.");
        await Assert.That(p.Sym("A.lean", "def useG", "g")).IsEqualTo(Pkg + "N/g.");
        await Assert.That(p.Sym("A.lean", "open N (g) in", "g")).IsEqualTo(Pkg + "N/g.");

        await Assert.That(p.Sym("A.lean", "def hid", "f")).IsEqualTo(Ext + "f.");
        await Assert.That(p.Sym("A.lean", "def hid", "g")).IsEqualTo(Pkg + "N/g.");
        await Assert.That(p.Sym("A.lean", "def ren", "ff")).IsEqualTo(Pkg + "N/f.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task DottedDeclarationNamesOpenTheirNamespace()
    {
        var p = Build("A.lean", """
            structure S where
              n : Nat
            def S.double (s : S) : Nat := s.n * 2
            def S.quad (s : S) : Nat := double s + double s
            """);
        await Assert.That(p.Sym("A.lean", "def S.quad", "double")).IsEqualTo(Pkg + "S#double.");
        await Assert.That(p.Sym("A.lean", "def S.quad", "S.quad")).IsEqualTo(Pkg + "S#quad.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task PrivateNamesAreVisibleInTheirModuleOnly()
    {
        var p = Build(new()
        {
            ["A.lean"] = "private def secret : Nat := 1\ndef pub : Nat := secret\n",
            ["B.lean"] = "import A\ndef other : Nat := pub + secret\n",
        }, Opts);
        await Assert.That(p.Sym("A.lean", "def pub", "secret")).IsEqualTo(Pkg + "`A.lean`/secret.");
        await Assert.That(p.Sym("B.lean", "def other", "pub")).IsEqualTo(Pkg + "pub.");
        await Assert.That(p.Sym("B.lean", "def other", "secret")).IsEqualTo(Ext + "secret.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task ExportCreatesAliases()
    {
        var p = Build("A.lean", """
            namespace N
            def f : Nat := 1
            end N
            namespace M
            export N (f)
            end M
            def g : Nat := M.f
            """);
        await Assert.That(p.Sym("A.lean", "def g", "M.f")).IsEqualTo(Pkg + "N/f.");
        await Assert.That(p.Sym("A.lean", "export N (f)", "f")).IsEqualTo(Pkg + "N/f.");
    }

    [Test]
    public async Task ImportsAreModuleReferences()
    {
        var p = Build(new()
        {
            ["Pkg/A.lean"] = "def a : Nat := 1\n",
            ["Pkg/B.lean"] = "import Pkg.A\nimport Mathlib.Tactic\ndef b : Nat := a\n",
        }, Opts);
        var import = p.At("Pkg/B.lean", "import Pkg.A", "Pkg.A").Single();
        await Assert.That(import.Symbol).IsEqualTo(Pkg + "`Pkg/A.lean`/");
        await Assert.That(SymbolRole.Import.Matches(import)).IsTrue();
        await Assert.That(p.Sym("Pkg/B.lean", "import Mathlib", "Mathlib.Tactic")).IsEqualTo(Ext + "`Mathlib/Tactic.lean`/");

        // each module is a definition at the start of its file
        var module = p.Doc("Pkg/A.lean").Occurrences.First();
        await Assert.That(module.Symbol).IsEqualTo(Pkg + "`Pkg/A.lean`/");
        await Assert.That(SymbolRole.Definition.Matches(module)).IsTrue();
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task UnresolvedNamesAreExternalAsWritten()
    {
        var p = Build("A.lean", "theorem t : Nat.succ 0 = 1 := Nat.succ_eq_add_one 0\n");
        await Assert.That(p.Sym("A.lean", "theorem t", "Nat.succ")).IsEqualTo(Ext + "Nat/succ.");
        await Assert.That(p.Sym("A.lean", "theorem t", "Nat.succ_eq_add_one")).IsEqualTo(Ext + "Nat/succ_eq_add_one.");
        await Assert.That(p.Externals).Contains(Ext + "Nat/succ.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task OpenedExternalNamespaceDoesNotGuess()
    {
        // `open Nat` + `succ`: the name could be `Nat.succ` or a root `succ`; without Lean's environment it is kept as written
        var p = Build("A.lean", "open Nat\ndef x : Nat := succ 0\n");
        await Assert.That(p.Sym("A.lean", "open Nat", "Nat")).IsEqualTo(Ext + "Nat/");
        await Assert.That(p.Sym("A.lean", "def x", "succ")).IsEqualTo(Ext + "succ.");
    }

    [Test]
    public async Task BindersShadowGlobals()
    {
        var p = Build("A.lean", """
            def x : Nat := 1
            def f (x : Nat) : Nat := x + 1
            def g : Nat → Nat := fun x => x
            def h : Nat := let x := 2; x
            theorem t (n : Nat) : n = n := by
              intro
              induction n with
              | zero => rfl
              | succ k ih => rfl
            """);
        await Assert.That(p.Sym("A.lean", "def f", "x", 1)).StartsWith("local ");
        await Assert.That(p.Sym("A.lean", "def g", "x", 1)).StartsWith("local ");
        await Assert.That(p.Sym("A.lean", "def h", "x", 1)).StartsWith("local ");
        await Assert.That(p.IsDef("A.lean", "| succ k ih", "k")).IsTrue();
        await Assert.That(Lint(p.Index)).IsEmpty();
    }

    [Test]
    public async Task AutoBoundImplicitsFollowTheOption()
    {
        const string source = "def id' (a : α) : α := a\n";
        var on = Build("A.lean", source);
        await Assert.That(on.Sym("A.lean", "def id'", "α")).StartsWith("local ");
        await Assert.That(on.IsDef("A.lean", "def id'", "α")).IsTrue();
        await Assert.That(on.Sym("A.lean", "def id'", "α", 1)).IsEqualTo(on.Sym("A.lean", "def id'", "α"));

        // `autoImplicit = false` in the lakefile, or `set_option autoImplicit false`: an unbound α is an unknown name
        var off = Build(new() { ["lakefile.toml"] = "name = \"p\"\n[leanOptions]\nautoImplicit = false\n", ["A.lean"] = source });
        await Assert.That(off.Sym("A.lean", "def id'", "α")).IsEqualTo(Ext + "`α`.");
        var setOption = Build("A.lean", "set_option autoImplicit false\n" + source);
        await Assert.That(setOption.Sym("A.lean", "def id'", "α")).IsEqualTo(Ext + "`α`.");
    }

    [Test]
    public async Task VariablesAreSharedBySectionDeclarations()
    {
        var p = Build("A.lean", """
            section
            variable {α : Type} (xs : List α)
            def len : Nat := xs.length
            end
            """);
        var def = p.At("A.lean", "variable", "xs").Single();
        await Assert.That(SymbolRole.Definition.Matches(def)).IsTrue();
        await Assert.That(p.Sym("A.lean", "def len", "xs")).IsEqualTo(def.Symbol);
    }

    [Test]
    public async Task GuillemetsAndUnicodeUseUtf16Columns()
    {
        var p = Build("A.lean", "def «my name» : Nat := 1\ndef 𝔽two : Nat := 2\ndef use : Nat := «my name» + 𝔽two\n");
        await Assert.That(p.Sym("A.lean", "def use", "«my name»")).IsEqualTo(Pkg + "`my name`.");

        // 𝔽 is outside the BMP: two UTF-16 code units, and the occurrence spans both
        var occ = p.At("A.lean", "def use", "𝔽two").Single();
        await Assert.That(occ.Symbol).IsEqualTo(Pkg + "`𝔽two`.");
        await Assert.That(occ.TryGetSourceRange(out var r)).IsTrue();
        await Assert.That(r.End.Character - r.Start.Character).IsEqualTo("𝔽two".Length);
        await Assert.That("𝔽two".Length).IsEqualTo(5);
        await Assert.That(p.Doc("A.lean").PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
    }

    [Test]
    public async Task NotationsAreDefinedAndReferenced()
    {
        var p = Build("A.lean", """
            def sq (n : Nat) : Nat := n * n
            notation:max "⌊" x "⌋" => sq x
            infixl:65 " +++ " => Nat.add
            def use : Nat := ⌊3⌋ +++ 1
            """);
        var notation = p.At("A.lean", "notation:max", "\"⌊\"").Single();
        await Assert.That(SymbolRole.Definition.Matches(notation)).IsTrue();
        await Assert.That(p.Sym("A.lean", "def use", "⌊")).IsEqualTo(notation.Symbol);
        await Assert.That(p.Sym("A.lean", "def use", "+++")).IsNotNull();
        await Assert.That(p.Sym("A.lean", "notation:max", "sq")).IsEqualTo(Pkg + "sq.");
        await Assert.That(Lint(p.Index)).IsEmpty();
    }
}
