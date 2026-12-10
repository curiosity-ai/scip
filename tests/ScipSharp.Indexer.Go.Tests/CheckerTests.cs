using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>Unit tests of the native type checker (no standard library needed unless stated).</summary>
public class CheckerTests
{
    [Test]
    public async Task ConstantsAndIota()
    {
        using var c = new Checked("""
            package p
            type Weekday int
            const (
                Sunday Weekday = iota
                Monday
                Tuesday
            )
            const (
                KB = 1 << (10 * (iota + 1))
                MB
            )
            const Pi = 3.14159
            const Big = 1 << 100 >> 98
            const S = "a" + "b"
            const Third = 1.0 / 3
            const Mask = ^uint8(0)
            const R = 'x'
            const C = 2i * 2
            """);
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Tuesday")!)).IsEqualTo("const Tuesday Weekday = 2");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("MB")!)).IsEqualTo("const MB untyped int = 1048576");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Pi")!)).IsEqualTo("const Pi untyped float = 3.14159");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Big")!)).IsEqualTo("const Big untyped int = 4");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("S")!)).IsEqualTo("const S untyped string = \"ab\"");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Third")!)).IsEqualTo("const Third untyped float = 0.333333");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Mask")!)).IsEqualTo("const Mask uint8 = 255");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("R")!)).IsEqualTo("const R untyped rune = 120");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("C")!)).IsEqualTo("const C untyped complex = (0 + 4i)");
    }

    [Test]
    public async Task UntypedDefaultsAndInference()
    {
        using var c = new Checked("""
            package p
            func f() (int, error) { return 0, nil }
            func g() {
                a := 1
                b := 1.5
                d := 'r'
                e := "s"[0]
                n, err := f()
                m := map[string][]int{}
                v, ok := m["x"]
                ch := make(chan<- *int, 1)
                s := []byte("x")[1:]
                arr := [...]string{2: "c", 0: "a"}
                _, _, _, _, _, _, _, _, _, _, _ = a, b, d, e, n, err, v, ok, ch, s, arr
            }
            """);
        await Assert.That(c.TypeOf("a")).IsEqualTo("int");
        await Assert.That(c.TypeOf("b")).IsEqualTo("float64");
        await Assert.That(c.TypeOf("d")).IsEqualTo("rune");
        await Assert.That(c.TypeOf("e")).IsEqualTo("byte");
        await Assert.That(c.TypeOf("n")).IsEqualTo("int");
        await Assert.That(c.TypeOf("err")).IsEqualTo("error");
        await Assert.That(c.TypeOf("v")).IsEqualTo("[]int");
        await Assert.That(c.TypeOf("ok")).IsEqualTo("bool");
        await Assert.That(c.TypeOf("ch")).IsEqualTo("chan<- *int");
        await Assert.That(c.TypeOf("s")).IsEqualTo("[]byte");
        await Assert.That(c.TypeOf("arr")).IsEqualTo("[3]string");
    }

    [Test]
    public async Task GenericsInstantiationAndInference()
    {
        using var c = new Checked("""
            package p
            type Number interface{ ~int | ~float64 }
            type Box[T any] struct{ Value T }
            func (b Box[T]) Get() T { return b.Value }
            type Pair[K comparable, V any] struct { Key K; Val V }
            func Map[S ~[]E, E, R any](s S, f func(E) R) []R { return nil }
            func Sum[T Number](xs ...T) T { var t T; return t }
            type MyInts []int
            func use() {
                b := Box[int]{Value: 1}
                x := b.Get()
                p := Pair[string, Box[bool]]{}
                y := p.Val.Get()
                z := Map(MyInts{1}, func(i int) string { return "" })
                w := Sum(1.5, 2)
                _, _, _, _ = x, y, z, w
            }
            """);
        await Assert.That(c.TypeOf("x")).IsEqualTo("int");
        await Assert.That(c.TypeOf("y")).IsEqualTo("bool");
        await Assert.That(c.TypeOf("z")).IsEqualTo("[]string");
        await Assert.That(c.TypeOf("w")).IsEqualTo("float64");
        var get = (Func)c.ObjectOf("Get", 1)!;
        await Assert.That(get.Origin.Pos).IsEqualTo(c.Ident("Get").Pos);
        var value = (Var)c.ObjectOf("Value", 2)!;
        await Assert.That(value.Origin.Pos).IsEqualTo(c.Ident("Value").Pos);
    }

    [Test]
    public async Task EmbeddingPromotesFieldsAndMethods()
    {
        using var c = new Checked("""
            package p
            type Inner struct{ X int }
            func (*Inner) M() {}
            type Outer struct {
                *Inner
                Y string
            }
            func use(o Outer) {
                _ = o.X
                o.M()
                _ = o.Inner
            }
            """);
        await Assert.That(c.ObjectOf("X", 1)).IsSameReferenceAs(c.ObjectOf("X", 0));
        await Assert.That(c.ObjectOf("M", 1)).IsSameReferenceAs(c.ObjectOf("M", 0));
        var embedded = c.Info.Defs[c.Ident("Inner", 2)];
        await Assert.That(embedded).IsTypeOf<Var>();
        await Assert.That(((Var)embedded!).Embedded).IsTrue();
        await Assert.That(c.Info.Uses[c.Ident("Inner", 2)]).IsTypeOf<TypeName>();
    }

    [Test]
    public async Task MethodSetsAndImplements()
    {
        using var c = new Checked("""
            package p
            type I interface{ M(); N() int }
            type T struct{}
            func (T) M() {}
            func (*T) N() int { return 0 }
            type E struct{ *T }
            """);
        var i = (Interface)c.ObjectOf("I")!.Type.Underlying;
        var t = c.ObjectOf("T")!.Type;
        var e = c.ObjectOf("E")!.Type;
        await Assert.That(Lookup.Implements(t, i)).IsFalse();
        await Assert.That(Lookup.Implements(new Pointer(t), i)).IsTrue();
        await Assert.That(Lookup.Implements(e, i)).IsTrue();
        await Assert.That(Lookup.MethodSet(t).Select(m => m.Name).ToList()).IsEquivalentTo(new List<string> { "M" });
        await Assert.That(Lookup.IntuitiveMethodSet(t).Select(m => m.Name).ToList()).IsEquivalentTo(new List<string> { "M", "N" });
    }

    [Test]
    public async Task TypeSwitchesDeclareOneObjectPerClause()
    {
        using var c = new Checked("""
            package p
            func f(x any) {
                switch v := x.(type) {
                case int:
                    _ = v
                case string, error:
                    _ = v
                default:
                    _ = v
                }
            }
            """);
        var objs = c.Info.Implicits.Values.OfType<Var>().ToList();
        await Assert.That(objs.Count).IsEqualTo(3);
        await Assert.That(c.Info.Defs[c.Ident("v")]).IsNull();
        await Assert.That(c.TypeOf("v", 1)).IsEqualTo("int");
        await Assert.That(c.TypeOf("v", 2)).IsEqualTo("any");
        await Assert.That(c.TypeOf("v", 3)).IsEqualTo("any");
    }

    [Test]
    public async Task ScopesShadowingAndLabels()
    {
        using var c = new Checked("""
            package p
            type table struct{}
            func get(table string) *table { return nil }
            func loop() {
                x := 1
                {
                    x := "inner"
                    _ = x
                }
                _ = x
            outer:
                for {
                    break outer
                }
                goto outer
            }
            """);
        await Assert.That(c.ObjectOf("table", 2)).IsTypeOf<TypeName>();
        await Assert.That(c.TypeOf("x", 3)).IsEqualTo("int");
        await Assert.That(c.TypeOf("x", 2)).IsEqualTo("string");
        await Assert.That(c.ObjectOf("outer", 1)).IsSameReferenceAs(c.ObjectOf("outer", 0));
        await Assert.That(c.ObjectOf("outer", 2)).IsSameReferenceAs(c.ObjectOf("outer", 0));
    }

    [Test]
    public async Task AliasesAndGenericAliases()
    {
        using var c = new Checked("""
            package p
            type Map[K comparable, V any] struct{ m map[K]V }
            type Set[K comparable] = Map[K, bool]
            type IntSet = Set[int]
            type B = byte
            var s IntSet
            """);
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("Set")!)).IsEqualTo("type Set[K comparable] = Map[K, bool]");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("IntSet")!)).IsEqualTo("type IntSet = Set[int]");
        await Assert.That(DocumentBuilder.TypeStringForObject(c.ObjectOf("B")!)).IsEqualTo("type B = byte");
        await Assert.That(TypeString.Of(c.ObjectOf("s")!.Type.Underlying, p => p.Name)).IsEqualTo("struct{m map[int]bool}");
        await Assert.That(GoSymbols.KindForObject(c.ObjectOf("IntSet"))).IsEqualTo(SymbolInformation.Types.Kind.TypeAlias);
    }

    [Test]
    public async Task RangeOverIntegersAndFunctions()
    {
        using var c = new Checked("""
            package p
            func seq(yield func(string, float32) bool) {}
            func f() {
                for i := range 10 { _ = i }
                for k, v := range seq { _, _ = k, v }
                for r := range "héllo" { _ = r }
                for _, c := range "x" { _ = c }
            }
            """);
        await Assert.That(c.TypeOf("i")).IsEqualTo("int");
        await Assert.That(c.TypeOf("k")).IsEqualTo("string");
        await Assert.That(c.TypeOf("v")).IsEqualTo("float32");
        await Assert.That(c.TypeOf("r")).IsEqualTo("int");
        await Assert.That(c.TypeOf("c")).IsEqualTo("rune");
    }

    [Test]
    public async Task ErroneousCodeStillResolvesWhatItCan()
    {
        using var c = new Checked("""
            package p
            func f(a float32) {
                b := a * *a
                c := undefinedThing + 1
                d := append([]int{}, missing...)
                _, _, _ = b, c, d
                _ = a
            }
            """);
        await Assert.That(c.ObjectOf("a", 1)).IsSameReferenceAs(c.ObjectOf("a", 0));
        await Assert.That(c.TypeOf("b")).IsEqualTo("invalid type");
        await Assert.That(c.TypeOf("d")).IsEqualTo("invalid type");
    }

    [Test]
    public async Task InstancesAreSharedWithinAProgram()
    {
        using var c = new Checked("""
            package p
            type Box[T any] struct{ Value T }
            type Alias[T any] = Box[T]
            var b1 Box[int]
            var b2 Box[int]
            var b3 Box[string]
            var a1 Alias[int]
            var a2 Alias[int]
            """);
        await Assert.That(c.ObjectOf("b1")!.Type).IsSameReferenceAs(c.ObjectOf("b2")!.Type);
        await Assert.That(c.ObjectOf("b3")!.Type).IsNotSameReferenceAs(c.ObjectOf("b1")!.Type);
        await Assert.That(c.ObjectOf("a1")!.Type).IsSameReferenceAs(c.ObjectOf("a2")!.Type);
    }

    [Test]
    public async Task InstancesDoNotOutliveTheirProgram()
    {
        // A process that checks one program after another (an indexing server) must not keep the earlier ones alive
        // through the instances of their generic types.
        var origin = CheckAndForget();

        for (var i = 0; i < 3 && origin.IsAlive; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        await Assert.That(origin.IsAlive).IsFalse();
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference CheckAndForget()
    {
        using var c = new Checked("""
            package p
            type Box[T any] struct{ Value T }
            type Alias[T any] = Box[T]
            var b Box[int]
            var a Alias[string]
            """);
        var instance = (Named)c.ObjectOf("b")!.Type!;
        return new WeakReference(instance.Origin);
    }
}
