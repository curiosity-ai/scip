using ScipSharp.Lean.Interpreter;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using static ScipSharp.Lean.Tests.LeanToolchain;
using Name = ScipSharp.Lean.Kernel.Name;

namespace ScipSharp.Lean.Tests;

/// <summary>Functions of Lean's <c>Init</c>, run from their compiled IR on the C# runtime.</summary>
[NotInParallel(Serial)]
public class InterpreterTests
{
    private static readonly Lazy<IrLibrary?> s_init = new(() => Lib is { } lib ? new IrLibrary(lib, "Init") : null);

    private static IrInterpreter New()
    {
        RequireLib();
        return new IrInterpreter(s_init.Value!);
    }

    private static T Run<T>(Func<IrInterpreter, T> f)
    {
        IrInterpreter i = New();
        return OnBigStack(() => f(i));
    }

    private static Value Nat(long n) => Value.Nat(n);

    private static List<ulong> Nats(Value list) => Marshal.FromList(list).Select(v => (ulong)v.AsNat).ToList();

    /// <summary>The interpreter takes its compiler and diagnostic settings from <see cref="LeanSessionOptions"/> (no environment variables).</summary>
    [Test]
    public async Task OptionsConfigureTheInterpreterAndTheRuntime()
    {
        RequireLib();
        var traced = new RuntimeDiagnostics { DebugTasks = true };
        var off = new IrInterpreter(s_init.Value!, new LeanSessionOptions { Compile = false, Runtime = traced });
        await Assert.That(off.CompileThreshold).IsEqualTo(int.MaxValue);
        await Assert.That(Host.Diagnostics).IsSameReferenceAs(traced);
        await Assert.That(new IrInterpreter(s_init.Value!, new LeanSessionOptions { CompileThreshold = 7 }).CompileThreshold).IsEqualTo(7);
        await Assert.That(new IrInterpreter(s_init.Value!, new LeanSessionOptions { Profile = true }).CompileThreshold).IsEqualTo(int.MaxValue);
        IrInterpreter plain = New();
        await Assert.That(plain.CompileThreshold).IsEqualTo(500);
        await Assert.That(Host.Diagnostics).IsSameReferenceAs(RuntimeDiagnostics.None);
    }

    [Test]
    public async Task NatToDigits()
    {
        string digits = Run(i => new string(Marshal.FromList(i.Call("Nat.toDigits", Nat(10), Nat(12345))).Select(c => (char)c.Bits).ToArray()));
        await Assert.That(digits).IsEqualTo("12345");
    }

    [Test]
    public async Task ListRange()
    {
        List<ulong> r = Run(i => Nats(i.Call("List.range", Nat(10))));
        await Assert.That(r).IsEquivalentTo(Enumerable.Range(0, 10).Select(x => (ulong)x));
    }

    /// <summary><c>List.foldl Nat.add 0 (List.range 10)</c>: a closure of a primitive (through its boxed wrapper), applied by the IR.</summary>
    [Test]
    public async Task FoldWithAClosure()
    {
        ulong sum = Run(i =>
        {
            var add = Value.Of(new ClosureObject(i.Resolve(Name.Parse("Nat.add._boxed")), 2, []));
            Value list = i.Call("List.range", Nat(10));
            return (ulong)i.Call("List.foldl", Value.Box(0), Value.Box(0), add, Nat(0), list).AsNat;
        });
        await Assert.That(sum).IsEqualTo(45UL);
    }

    [Test]
    [Arguments(7L, "7")]
    [Arguments(300L, "300")]
    public async Task NatReprFast(long n, string expected)
    {
        string s = Run(i => Marshal.ToStr(i.Call("Nat.reprFast", Nat(n))));
        await Assert.That(s).IsEqualTo(expected);
    }

    [Test]
    public async Task NatReprOfABigNumber()
    {
        string s = Run(i => Marshal.ToStr(i.Call("Nat.reprFast", Value.Nat(System.Numerics.BigInteger.Pow(2, 70)))));
        await Assert.That(s).IsEqualTo("1180591620717411303424");
    }

    [Test]
    public async Task StringIntercalate()
    {
        string s = Run(i => Marshal.ToStr(i.Call("String.intercalate", Marshal.Str(", "), Marshal.List(new[] { "a", "b", "c" }.Select(Marshal.Str)))));
        await Assert.That(s).IsEqualTo("a, b, c");
    }

    [Test]
    [Arguments("Lean.Elab.Frontend", "Lean.Elab.Frontend")]
    [Arguments("Nat.add_succ", "Nat.add_succ")]
    public async Task NameToString(string dotted, string expected)
    {
        string s = Run(i => Marshal.ToStr(i.Call("Lean.Name.toString", Marshal.Name(dotted), Value.Bool(true))));
        await Assert.That(s).IsEqualTo(expected);
    }

    /// <summary>A component that is not an identifier is escaped with «» when <c>escape</c> is true.</summary>
    [Test]
    public async Task NameToStringEscapes()
    {
        string s = Run(i => Marshal.ToStr(i.Call("Lean.Name.toString", Names.Str(Names.Parse("Foo"), "my name"), Value.Bool(true))));
        await Assert.That(s).IsEqualTo("Foo.«my name»");
    }

    /// <summary><c>Name.mkStr</c> run from the IR computes the same hash as the kernel's port of Lean's <c>Name.hash</c>.</summary>
    [Test]
    public async Task InterpretedNameHashMatchesKernel()
    {
        ulong hash = Run(i =>
        {
            Value n = i.Call("Lean.Name.mkStr", i.Call("Lean.Name.mkStr", Value.Box(0), Marshal.Str("Lean")), Marshal.Str("Syntax"));
            return i.Call("Lean.Name.hash._override", n).Bits;
        });
        await Assert.That(hash).IsEqualTo(ScipSharp.Lean.Kernel.Export.LeanHash.Name(Name.Parse("Lean.Syntax")));
    }

    /// <summary>An exclusive array grows in place; a shared one is copied and left as it was.</summary>
    [Test]
    public async Task ArrayPushUpdatesInPlaceOnlyWhenExclusive()
    {
        var (sameWhenExclusive, sameWhenShared, sharedSize) = Run(i =>
        {
            var exclusive = new ArrayObject(4);
            Value r1 = i.Call("Array.push", Value.Box(0), Value.Of(exclusive), Nat(1));
            var shared = new ArrayObject(4) { Rc = 2 };
            Value r2 = i.Call("Array.push", Value.Box(0), Value.Of(shared), Nat(1));
            return (ReferenceEquals(r1.Obj, exclusive), ReferenceEquals(r2.Obj, shared), shared.Size);
        });
        await Assert.That(sameWhenExclusive).IsTrue();
        await Assert.That(sameWhenShared).IsFalse();
        await Assert.That(sharedSize).IsEqualTo(0);
    }

    [Test]
    public async Task AMissingPrimitiveIsNamedWhenCalled()
    {
        IrInterpreter i = New();
        // allocprof wraps the C++ runtime's allocation profiler, which has no C# counterpart.
        var e = Assert.Throws<MissingFunctionException>(() => i.Call("allocprof", Value.Box(0), Value.Box(0), Value.Box(0), Value.Box(0)));
        await Assert.That(e.Message).Contains("lean_io_allocprof");
    }
}
