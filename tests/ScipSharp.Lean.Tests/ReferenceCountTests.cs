using ScipSharp.Lean.Interpreter;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;
using static ScipSharp.Lean.Tests.LeanToolchain;
using Name = ScipSharp.Tenet.Kernel.Name;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// Object identity and reference counting as Lean's runtime keeps them: in-place updates depend on exact counts, and
/// <c>ptrEq</c> on unique addresses. Each case is a bug that once made elaboration slow or wrong.
/// </summary>
[NotInParallel(Serial)]
public class ReferenceCountTests
{
    /// <summary>A dying object releases its fields (<c>lean_del_core</c>), so a field taken out of it is exclusive again.</summary>
    [Test]
    public async Task ADeadObjectReleasesItsFields()
    {
        var inner = new ArrayObject([Value.Box(1)], 1);
        var outer = new CtorObject(0, [Value.Of(inner)]);
        Rc.Inc(Value.Of(inner));           // proj + inc: the array now has two owners
        Rc.Dec(Value.Of(outer));           // the structure dies, releasing its reference
        await Assert.That(Rc.IsExclusive(Value.Of(inner))).IsTrue();
    }

    /// <summary>Releasing goes down chains of any length without recursion, and stops at persistent objects.</summary>
    [Test]
    public async Task ReleasingALongListNeitherRecursesNorTouchesPersistentObjects()
    {
        var shared = new CtorObject(0, []) { Rc = 0 };
        Value list = Value.Box(0);
        for (int k = 0; k < 1_000_000; k++)
        {
            list = Value.Of(new CtorObject(1, [Value.Of(shared), list]));
        }
        var last = list.As<CtorObject>();
        Rc.Dec(list);
        await Assert.That(last.Rc).IsEqualTo(0);
        await Assert.That(shared.Rc).IsEqualTo(0);
    }

    /// <summary><c>ptrAddrUnsafe</c> is unique per object (hash codes collide), even, and stable.</summary>
    [Test]
    public async Task PointerAddressesAreUnique()
    {
        var objects = Enumerable.Range(0, 200_000).Select(_ => new CtorObject(0, [])).ToArray();
        var addresses = objects.Select(o => o.Address).ToArray();
        await Assert.That(addresses.Distinct().Count()).IsEqualTo(objects.Length);
        await Assert.That(addresses.All(a => a != 0 && a % 2 == 0)).IsTrue();
        await Assert.That(objects[123].Address).IsEqualTo(addresses[123]);
    }

    private static readonly Lazy<IrLibrary?> s_lib = new(() => Lib is { } lib ? new IrLibrary(lib, "Init", "Std", "Lean") : null);

    /// <summary>
    /// Inserting into a <c>Std.HashMap</c> updates its bucket array in place: before dead objects released their fields,
    /// every insert copied the whole array (quadratic; importing <c>Init</c> copied 357M elements).
    /// </summary>
    [Test]
    public async Task HashMapInsertsUpdateInPlace()
    {
        RequireLib();
        var i = new IrInterpreter(s_lib.Value!);
        long copied = OnBigStack(() =>
        {
            var target = i.Resolve(Name.Parse("Nat.beq._boxed"));
            Value beq = Value.Of(new ClosureObject(target, target.Arity, []));
            Value hash = i.Call("instHashableNat");
            Value m = i.Call("Std.HashMap.emptyWithCapacity", Value.Box(0), Value.Box(0), beq, hash, Value.Nat(8));
            long before = ArrayPrims.CopiedElements;
            for (int k = 0; k < 20_000; k++)
            {
                Rc.Inc(beq);
                Rc.Inc(hash);
                m = i.Call("Std.HashMap.insert", Value.Box(0), Value.Box(0), beq, hash, m, Value.Nat(k), Value.Nat(k));
            }
            return ArrayPrims.CopiedElements - before;
        });
        await Assert.That(copied).IsLessThan(1_000);
    }

    /// <summary>
    /// <c>IO.setStdout</c> installs a stream for the calling thread only, as the C runtime's thread-local streams do: a
    /// task capturing its output must not capture another thread's.
    /// </summary>
    [Test]
    public async Task StdStreamsArePerThread()
    {
        RequireLib();
        var i = new IrInterpreter(s_lib.Value!);
        var (mainBefore, mainAfter, otherAfter, installed) = OnBigStack(() =>
        {
            i.Activate();
            LeanObject? Current() => i.Call("IO.getStdout", Value.Unit).Obj; // a BaseIO: the stream itself
            LeanObject? before = Current();
            LeanObject? seen = null, mine = null;
            var other = new Thread(() =>
            {
                var buffer = new RefObject(Value.Of(new CtorObject(0, [Value.Of(new ByteArrayObject([], 0)), Value.Nat(0)])));
                Value stream = i.Call("IO.FS.Stream.ofBuffer", Value.Of(buffer));
                mine = stream.Obj;
                Rc.Inc(stream);
                i.Call("IO.setStdout", stream, Value.Unit);
                seen = Current();
            }, 64 << 20);
            other.Start();
            other.Join();
            return (before, Current(), seen, mine);
        });
        await Assert.That(ReferenceEquals(mainAfter, mainBefore)).IsTrue();
        await Assert.That(ReferenceEquals(otherAfter, installed)).IsTrue();
    }
}
