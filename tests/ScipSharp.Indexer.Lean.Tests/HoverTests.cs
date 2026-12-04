using static ScipSharp.Indexer.Lean.Tests.TestSupport;

namespace ScipSharp.Indexer.Lean.Tests;

/// <summary>Hover text: the declaration's signature (up to <c>:=</c>) and its <c>/-- -/</c> doc comment.</summary>
public class HoverTests
{
    private static readonly Indexed P = Build("A.lean", """
        /-! Module doc: not attached to anything. -/

        /-- Adds two numbers.

        Works for `Nat` only. -/
        @[simp] theorem add_comm' (a b : Nat) :
            a + b = b + a := Nat.add_comm a b

        /-- A wrapper. -/
        structure Box (α : Type) where
          /-- The content. -/
          val : α

        def plain : Nat := 0
        """);

    [Test]
    public async Task SignatureStopsBeforeTheBodyAndIsSquashed()
    {
        var info = P.Info(Pkg + "`add_comm'`.");
        await Assert.That(info.SignatureDocumentation.Language).IsEqualTo("lean");
        await Assert.That(info.SignatureDocumentation.Text).IsEqualTo("theorem add_comm' (a b : Nat) : a + b = b + a");
        await Assert.That(info.DisplayName).IsEqualTo("add_comm'");
    }

    [Test]
    public async Task DocCommentIsTheDocumentation()
    {
        var info = P.Info(Pkg + "`add_comm'`.");
        await Assert.That(info.Documentation.Single()).IsEqualTo("Adds two numbers.\n\nWorks for `Nat` only.");
        await Assert.That(P.Info(Pkg + "Box#").Documentation.Single()).IsEqualTo("A wrapper.");
        await Assert.That(P.Info(Pkg + "Box#val.").Documentation.Single()).IsEqualTo("The content.");
        await Assert.That(P.Info(Pkg + "Box#val.").SignatureDocumentation.Text).IsEqualTo("Box.val : α");
        await Assert.That(P.Info(Pkg + "plain.").Documentation).IsEmpty();
    }

    [Test]
    public async Task LocalsHaveDisplayNamesAndEnclosingSymbols()
    {
        var a = P.Info(P.Sym("A.lean", "theorem add_comm'", "a")!);
        await Assert.That(a.DisplayName).IsEqualTo("a");
        await Assert.That(a.EnclosingSymbol).IsEqualTo(Pkg + "`add_comm'`.");
    }
}
