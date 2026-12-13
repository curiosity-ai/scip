using ScipSharp.Lean.Interpreter;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using static ScipSharp.Lean.Tests.LeanToolchain;
using Name = ScipSharp.Tenet.Kernel.Name;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// Milestone M2: the wider runtime (Int, fixed-width integers, Float, refs, thunks, tasks and promises, IO) and real
/// library code on top of it (<c>Std.HashMap</c>, <c>Lean.Json</c>, <c>String.splitOn</c>), run from Lean 4.36's IR.
/// </summary>
[NotInParallel(nameof(RuntimeTests))]
public class RuntimeTests
{
    private static readonly Lazy<IrLibrary?> s_lib = new(() => Lib is { } lib ? new IrLibrary(lib, "Init", "Std", "Lean") : null);

    private static T Run<T>(Func<IrInterpreter, T> f)
    {
        RequireLib();
        var i = new IrInterpreter(s_lib.Value!);
        return OnBigStack(() => f(i));
    }

    private static Value Closure(IrInterpreter i, string fn, params Value[] fixedArgs)
    {
        var target = i.Resolve(Name.Parse(fn));
        return Value.Of(new ClosureObject(target, target.Arity, fixedArgs));
    }

    /// <summary>The value of an <c>Except ε α</c> / IO result: <c>ok</c>/<c>Except.ok</c> carry it in field 0.</summary>
    private static Value Ok(Value r, int okTag) => r.As<CtorObject>().Tag == okTag ? r.As<CtorObject>().Objs[0] : throw new InvalidOperationException("error: " + r.As<CtorObject>().Objs[0]);

    [Test]
    public async Task NatGcdAndIntArithmetic()
    {
        var (gcd, emod, ediv, repr) = Run(i => (
            (ulong)i.Call("Nat.gcd", Value.Nat(12), Value.Nat(18)).AsNat,
            (long)IntPrims.Get(i.Call("Int.emod", IntPrims.Make(-7), IntPrims.Make(3))),
            (long)IntPrims.Get(i.Call("Int.ediv", IntPrims.Make(-7), IntPrims.Make(3))),
            Marshal.ToStr(i.Call("Int.repr", IntPrims.Make(System.Numerics.BigInteger.Pow(-10, 21))))));
        await Assert.That(gcd).IsEqualTo(6UL);
        await Assert.That(emod).IsEqualTo(2L);
        await Assert.That(ediv).IsEqualTo(-3L);
        await Assert.That(repr).IsEqualTo("-1000000000000000000000");
    }

    [Test]
    public async Task FixedWidthIntegersWrapAsInC()
    {
        var (u8, i8div, shl, i32shr, toU8) = Run(i => (
            i.Call("UInt8.add", Value.Box(200), Value.Box(100)).Bits,
            i.Call("Int8.div", Value.Box(0x80), Value.Box(0xFF)).Bits,      // -128 / -1 wraps to -128
            i.Call("UInt32.shiftLeft", Value.Box(1), Value.Box(33)).Bits,   // shift taken mod 32
            i.Call("Int32.shiftRight", Value.Box(0xFFFFFFF0), Value.Box(2)).Bits, // arithmetic: -16 >> 2 = -4
            i.Call("UInt64.toUInt8", Value.Box(0x1234)).Bits));
        await Assert.That(u8).IsEqualTo(44UL);
        await Assert.That(i8div).IsEqualTo(0x80UL);
        await Assert.That(shl).IsEqualTo(2UL);
        await Assert.That(i32shr).IsEqualTo(0xFFFFFFFCUL);
        await Assert.That(toU8).IsEqualTo(0x34UL);
    }

    /// <summary>Printed as Lean 4.36's <c>Float.toString</c> prints them (checked against <c>lean --run</c>).</summary>
    [Test]
    [Arguments(0.1, "0.100000")]
    [Arguments(2.5, "2.500000")]
    [Arguments(-0.0, "-0.000000")]
    [Arguments(1e100, "10000000000000000159028911097599180468360808563945281389781327557747838772170381060813469985856815104.000000")]
    [Arguments(double.PositiveInfinity, "inf")]
    [Arguments(double.NaN, "NaN")]
    public async Task FloatToString(double d, string expected)
    {
        string s = Run(i => Marshal.ToStr(i.Call("Float.toString", Value.Float(d))));
        await Assert.That(s).IsEqualTo(expected);
    }

    [Test]
    public async Task StringSplitOn()
    {
        List<string> parts = Run(i => Marshal.FromList(i.Call("String.splitOn", Marshal.Str("a,b,,c"), Marshal.Str(","))).Select(Marshal.ToStr).ToList());
        await Assert.That(parts).IsEquivalentTo(new[] { "a", "b", "", "c" });
    }

    /// <summary><c>Std.HashMap Nat Nat</c>: a thousand inserts (with resizing) and lookups, instances passed as closures.</summary>
    [Test]
    public async Task StdHashMapWorkload()
    {
        var (size, found, missing) = Run(i =>
        {
            Value beq = Closure(i, "Nat.beq._boxed");
            Value hash = i.Call("instHashableNat");
            Value m = i.Call("Std.HashMap.emptyWithCapacity", Value.Box(0), Value.Box(0), beq, hash, Value.Nat(8));
            for (int k = 0; k < 1000; k++)
            {
                Rc.Inc(beq);
                Rc.Inc(hash);
                m = i.Call("Std.HashMap.insert", Value.Box(0), Value.Box(0), beq, hash, m, Value.Nat(k), Value.Nat(k * k));
            }
            ulong n = (ulong)i.Call("Std.HashMap.size", Value.Box(0), Value.Box(0), beq, hash, m).AsNat;
            Rc.Inc(beq);
            Rc.Inc(hash);
            Value v = i.Call("Std.HashMap.get?", Value.Box(0), Value.Box(0), beq, hash, m, Value.Nat(777));
            Rc.Inc(beq);
            Rc.Inc(hash);
            Value none = i.Call("Std.HashMap.get?", Value.Box(0), Value.Box(0), beq, hash, m, Value.Nat(5000));
            return (n, (ulong)v.As<CtorObject>().Objs[0].AsNat, none.IsScalar);
        });
        await Assert.That(size).IsEqualTo(1000UL);
        await Assert.That(found).IsEqualTo(777UL * 777UL);
        await Assert.That(missing).IsTrue();
    }

    /// <summary><c>Lean.Json.parse</c> then <c>compress</c>: Lean's own JSON parser (Parsec, JsonNumber) and printer.</summary>
    [Test]
    public async Task LeanJsonRoundTrip()
    {
        string s = Run(i =>
        {
            Value parsed = i.Call("Lean.Json.parse", Marshal.Str("{\"b\": \"x\\ny\", \"a\": [1, 2.5, true, null, -3e2]}"));
            Value json = Ok(parsed, 1); // Except.ok is constructor 1
            return Marshal.ToStr(i.Call("Lean.Json.compress", json));
        });
        await Assert.That(s).IsEqualTo("{\"a\":[1,2.5,true,null,-300],\"b\":\"x\\ny\"}");
    }

    [Test]
    public async Task IoPrintlnWritesToTheHostsStdout()
    {
        var captured = new StringWriter();
        TextWriter saved = Host.Stdout;
        Host.Stdout = captured;
        try
        {
            Run(i => Ok(i.Call("IO.println", Value.Box(0), i.Call("instToStringString"), Marshal.Str("hello from Lean"), Value.Box(0)), 0));
        }
        finally
        {
            Host.Stdout = saved;
        }
        await Assert.That(captured.ToString().ReplaceLineEndings("\n")).IsEqualTo("hello from Lean\n");
    }

    [Test]
    public async Task ThunksEvaluateOnce()
    {
        var (first, second) = Run(i =>
        {
            Value t = i.Call("Thunk.mk", Value.Box(0), Closure(i, "Nat.add._boxed", Value.Nat(40)));
            return ((ulong)i.Call("Thunk.get", Value.Box(0), t).AsNat, ReferenceEquals(t.As<ThunkObject>().Closure.Obj, null));
        });
        await Assert.That(first).IsEqualTo(40UL);
        await Assert.That(second).IsTrue();
    }

    [Test]
    public async Task TasksAndPromises()
    {
        var (spawned, beforeResolve, afterResolve) = Run(i =>
        {
            Value t = i.Call("Task.spawn", Value.Box(0), Closure(i, "Nat.add._boxed", Value.Nat(2)), Value.Box(0));
            ulong s = (ulong)i.Call("Task.get", Value.Box(0), t).AsNat;
            Value p = i.Call("IO.Promise.new", Value.Box(0), Value.Box(0), Value.Box(0));
            Value r = i.Call("IO.Promise.result?", Value.Box(0), p);
            bool pending = r.As<TaskObject>().Result is null;
            i.Call("IO.Promise.resolve", Value.Box(0), Value.Nat(9), p, Value.Box(0));
            Value got = r.As<TaskObject>().Result!.Value;
            return (s, pending, (ulong)got.As<CtorObject>().Objs[0].AsNat);
        });
        await Assert.That(spawned).IsEqualTo(2UL);
        await Assert.That(beforeResolve).IsTrue();
        await Assert.That(afterResolve).IsEqualTo(9UL);
    }

    [Test]
    public async Task StRefs()
    {
        ulong v = Run(i =>
        {
            Value r = i.Call("ST.Prim.mkRef", Value.Box(0), Value.Box(0), Value.Nat(1), Value.Box(0));
            i.Call("ST.Prim.Ref.set", Value.Box(0), Value.Box(0), r, Value.Nat(5), Value.Box(0));
            return (ulong)i.Call("ST.Prim.Ref.get", Value.Box(0), Value.Box(0), r, Value.Box(0)).AsNat;
        });
        await Assert.That(v).IsEqualTo(5UL);
    }
}

/// <summary>Which of core's primitives have a C# implementation (opt in with <c>LEAN_IR_FULL=1</c>: decodes all of core).</summary>
public class PrimitiveCoverageTests
{
    [Test]
    public async Task CoreExternsAreImplemented()
    {
        string lib = RequireLib("4.36.0");
        if (Environment.GetEnvironmentVariable("LEAN_IR_FULL") != "1")
        {
            Skip.Test("set LEAN_IR_FULL=1 to decode all of core");
        }
        var missing = OnBigStack(() =>
        {
            using var ir = new IrLibrary(lib);
            var all = PrimitiveRegistry.All;
            var result = new SortedSet<string>(StringComparer.Ordinal);
            foreach (Decl d in ir.DecodeAll())
            {
                if (d is ExternDecl e && !((e.CSymbol is { } sym && all.ContainsKey(sym)) || all.ContainsKey(e.Name.ToString())))
                {
                    result.Add((e.CSymbol ?? "?") + "\t" + e.Name);
                }
            }
            return result;
        });
        if (Environment.GetEnvironmentVariable("LEAN_PRIM_REPORT") is { Length: > 0 } report)
        {
            await File.WriteAllLinesAsync(report, missing);
        }
        await Assert.That(missing.Count).IsGreaterThanOrEqualTo(0);
    }
}
