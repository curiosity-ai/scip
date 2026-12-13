using ScipSharp.Lean.Interpreter.IR;
using static ScipSharp.Lean.Tests.LeanToolchain;

namespace ScipSharp.Lean.Tests;

/// <summary>Decoding Lean's compiled IR (<c>.ir</c> files). Counts are Lean 4.36.0's, agreed with an independent Python decoder.</summary>
public class IrDecoderTests
{
    [Test]
    public async Task ThePreludeDecodes()
    {
        string lib = RequireLib("4.36.0");
        var (fdecls, externs) = OnBigStack(() =>
        {
            using var ir = new IrLibrary(lib, "Init/Prelude");
            var all = ir.DecodeAll().ToList();
            return (all.Count(d => d is FDecl), all.Count(d => d is ExternDecl));
        });
        await Assert.That(fdecls).IsEqualTo(1165);
        await Assert.That(externs).IsEqualTo(67);
    }

    [Test]
    public async Task ExternsNameTheirCSymbols()
    {
        string lib = RequireLib();
        using var ir = new IrLibrary(lib, "Init/Prelude");
        var add = (ExternDecl)ir.Find(ScipSharp.Tenet.Kernel.Name.Parse("Nat.add"))!;
        await Assert.That(add.CSymbol).IsEqualTo("lean_nat_add");
        await Assert.That(add.Params.All(p => p.Borrow)).IsTrue();
    }

    /// <summary>All of core (2,588 modules, about 7 million IR nodes): opt in with <c>LEAN_IR_FULL=1</c>, it takes a while.</summary>
    [Test]
    public async Task AllOfCoreDecodes()
    {
        string lib = RequireLib("4.36.0");
        if (Environment.GetEnvironmentVariable("LEAN_IR_FULL") != "1")
        {
            Skip.Test("set LEAN_IR_FULL=1 to decode all of core");
        }
        var (fdecls, externs) = OnBigStack(() =>
        {
            using var ir = new IrLibrary(lib);
            int f = 0, e = 0;
            foreach (Decl d in ir.DecodeAll())
            {
                if (d is FDecl)
                {
                    f++;
                }
                else
                {
                    e++;
                }
            }
            return (f, e);
        });
        await Assert.That(fdecls).IsEqualTo(419_741);
        await Assert.That(externs).IsEqualTo(1_029);
    }
}
