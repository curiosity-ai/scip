using System.Text;
using ScipSharp.Indexer.Go.Syntax;

namespace ScipSharp.Indexer.Go.Tests;

public class ScannerTests
{
    private static List<(Tok Tok, string Lit)> Scan(string src)
    {
        var fset = new FileSet();
        var s = new Scanner(fset.AddFile("x.go", Encoding.UTF8.GetBytes(src)));
        var result = new List<(Tok, string)>();
        while (true)
        {
            var (_, tok, lit) = s.Scan();
            if (tok == Tok.Eof)
            {
                return result;
            }

            result.Add((tok, lit));
        }
    }

    [Test]
    public async Task InsertsSemicolonsAtLineEnds()
    {
        var toks = Scan("x := 1\nreturn\n}\nf(a)\n");
        await Assert.That(toks.Count(t => t.Tok == Tok.Semicolon && t.Lit == "\n")).IsEqualTo(4);
        var noSemi = Scan("a +\nb");
        await Assert.That(noSemi.Select(t => t.Tok).ToList()).IsEquivalentTo(new List<Tok> { Tok.Ident, Tok.Add, Tok.Ident, Tok.Semicolon });
    }

    [Test]
    public async Task ScansLiterals()
    {
        var toks = Scan("`raw\nstring` 'x' '\\n' 1.5e3 0x1p-2 3i 0b101 0o17 1_000 .5 \"esc\\\"aped\"");
        await Assert.That(toks[0]).IsEqualTo((Tok.String, "`raw\nstring`"));
        await Assert.That(toks[1]).IsEqualTo((Tok.Char, "'x'"));
        await Assert.That(toks[2]).IsEqualTo((Tok.Char, "'\\n'"));
        await Assert.That(toks[3]).IsEqualTo((Tok.Float, "1.5e3"));
        await Assert.That(toks[4]).IsEqualTo((Tok.Float, "0x1p-2"));
        await Assert.That(toks[5]).IsEqualTo((Tok.Imag, "3i"));
        await Assert.That(toks[6]).IsEqualTo((Tok.Int, "0b101"));
        await Assert.That(toks[7]).IsEqualTo((Tok.Int, "0o17"));
        await Assert.That(toks[8]).IsEqualTo((Tok.Int, "1_000"));
        await Assert.That(toks[9]).IsEqualTo((Tok.Float, ".5"));
        await Assert.That(toks[10]).IsEqualTo((Tok.String, "\"esc\\\"aped\""));
    }

    [Test]
    public async Task CommentsAndOperators()
    {
        var toks = Scan("a &^= b // c\n/* d\ne */ x <- y ~T ...");
        await Assert.That(toks.Select(t => t.Tok).ToList()).IsEquivalentTo(new List<Tok>
        {
            Tok.Ident, Tok.AndNotAssign, Tok.Ident, Tok.Comment, Tok.Semicolon, Tok.Comment, Tok.Ident, Tok.Arrow, Tok.Ident,
            Tok.Tilde, Tok.Ident, Tok.Ellipsis,
        });
    }

    [Test]
    public async Task UnicodeIdentifiersAndByteColumns()
    {
        var fset = new FileSet();
        var f = fset.AddFile("x.go", Encoding.UTF8.GetBytes("ñandú := \"😹\"; b := 1"));
        var s = new Scanner(f);
        var (p0, t0, l0) = s.Scan();
        await Assert.That(t0).IsEqualTo(Tok.Ident);
        await Assert.That(l0).IsEqualTo("ñandú");
        _ = s.Scan();
        _ = s.Scan();
        _ = s.Scan();
        var (pb, _, lb) = s.Scan();
        await Assert.That(lb).IsEqualTo("b");
        await Assert.That(f.LineColumn(pb).Column).IsEqualTo(Encoding.UTF8.GetByteCount("ñandú := \"😹\"; "));
        await Assert.That(p0).IsEqualTo(f.Base);
    }
}

public class ParserTests
{
    internal static GoFile Parse(string src)
    {
        var fset = new FileSet();
        return Parser.Parse(fset.AddFile("x.go", Encoding.UTF8.GetBytes(src)));
    }

    [Test]
    public async Task ParsesGenericDeclarations()
    {
        var f = Parse("""
            package p
            type A [N]int
            type B[T any] struct{ v T }
            type C[T interface{ ~int | ~string }, U comparable] map[T]U
            type D[P *Q, Q any] struct{}
            type E[P *int,] struct{}
            func F[S ~[]E, E any](s S) E { var z E; return z }
            var x = F[[]int](nil)
            var y = Pair[int, string]{}
            """);
        await Assert.That(f.ParseErrors).IsEqualTo(0);
        var specs = f.Decls.OfType<GenDecl>().SelectMany(d => d.Specs).OfType<TypeSpec>().ToList();
        await Assert.That(specs[0].TypeParams).IsNull();
        await Assert.That(specs[0].Type).IsTypeOf<ScipSharp.Indexer.Go.Syntax.ArrayType>();
        await Assert.That(specs[1].TypeParams!.List.Count).IsEqualTo(1);
        await Assert.That(specs[2].TypeParams!.NumFields()).IsEqualTo(2);
        await Assert.That(specs[3].TypeParams!.NumFields()).IsEqualTo(2);
        await Assert.That(specs[4].TypeParams!.NumFields()).IsEqualTo(1);
        var fn = f.Decls.OfType<FuncDecl>().Single();
        await Assert.That(fn.Type.TypeParams!.NumFields()).IsEqualTo(2);
        var values = f.Decls.OfType<GenDecl>().SelectMany(d => d.Specs).OfType<ValueSpec>().ToList();
        await Assert.That(((CallExpr)values[0].Values[0]).Fun).IsTypeOf<IndexExpr>();
        await Assert.That(((CompositeLit)values[1].Values[0]).Type).IsTypeOf<IndexListExpr>();
    }

    [Test]
    public async Task DistinguishesCompositeLiteralsFromBlocks()
    {
        var f = Parse("""
            package p
            func f() {
                if x == (T{}) { }
                for _, v := range []T{{1}, {2}} { _ = v }
                switch t := x.(type) { case int: _ = t }
                if v, ok := m[k]; ok { }
                s := struct{ a int }{a: 1}
                _ = s
            }
            """);
        await Assert.That(f.ParseErrors).IsEqualTo(0);
        var body = f.Decls.OfType<FuncDecl>().Single().Body!.List;
        await Assert.That(body[0]).IsTypeOf<IfStmt>();
        await Assert.That(body[1]).IsTypeOf<RangeStmt>();
        await Assert.That(body[2]).IsTypeOf<TypeSwitchStmt>();
        await Assert.That(((IfStmt)body[3]).Init).IsTypeOf<AssignStmt>();
    }

    [Test]
    public async Task ParsesStatements()
    {
        var f = Parse("""
            package p
            func f(ch chan int, done <-chan struct{}) (n int, err error) {
            outer:
                for i := 0; i < 10; i++ {
                    select {
                    case v, ok := <-ch:
                        _, _ = v, ok
                        continue outer
                    case ch <- 1:
                    case <-done:
                        break outer
                    default:
                        goto end
                    }
                }
            end:
                defer func() { recover() }()
                go func(x int) {}(1)
                n++
                n <<= 2
                return
            }
            """);
        await Assert.That(f.ParseErrors).IsEqualTo(0);
        var body = f.Decls.OfType<FuncDecl>().Single().Body!.List;
        await Assert.That(body[0]).IsTypeOf<LabeledStmt>();
        await Assert.That(body[1]).IsTypeOf<LabeledStmt>();
    }

    [Test]
    public async Task AttachesDocAndLineComments()
    {
        var f = Parse("""
            // Package p is documented.
            package p

            // T is a type.
            type T struct {
                // A is a field.
                A int // trailing
            }

            const (
                // X doc
                X = iota // x
                Y
            )
            """);
        await Assert.That(CommentGroup.TextOf(f.Doc)).IsEqualTo("Package p is documented.\n");
        var gd = f.Decls.OfType<GenDecl>().First();
        await Assert.That(CommentGroup.TextOf(gd.Doc)).IsEqualTo("T is a type.\n");
        var field = ((StructType)((TypeSpec)gd.Specs[0]).Type).Fields.List[0];
        await Assert.That(CommentGroup.TextOf(field.Doc)).IsEqualTo("A is a field.\n");
        await Assert.That(CommentGroup.TextOf(field.Comment)).IsEqualTo("trailing\n");
        var consts = f.Decls.OfType<GenDecl>().Last();
        await Assert.That(CommentGroup.TextOf(((ValueSpec)consts.Specs[0]).Doc)).IsEqualTo("X doc\n");
        await Assert.That(((ValueSpec)consts.Specs[1]).Iota).IsEqualTo(1);
    }

    [Test]
    public async Task CommentTextDropsDirectives()
    {
        var f = Parse("""
            //go:build linux
            //line foo.go:10
            // Real doc.
            //go:noinline
            package p
            """);
        await Assert.That(CommentGroup.TextOf(f.Doc)).IsEqualTo("Real doc.\n");
        await Assert.That(CommentGroup.IsDirective("go:generate x")).IsTrue();
        await Assert.That(CommentGroup.IsDirective("line x.go:1")).IsTrue();
        await Assert.That(CommentGroup.IsDirective("TODO: x")).IsFalse();
    }

    [Test]
    public async Task LineDirectivesDoNotAffectPositions()
    {
        var f = Parse("package p\n//line other.go:100\nvar x = 1\n");
        var spec = (ValueSpec)((GenDecl)f.Decls[0]).Specs[0];
        await Assert.That(f.Source.LineColumn(spec.Names[0].Pos)).IsEqualTo((2, 4));
    }

    [Test]
    public async Task MissingPackageClauseMarksTheFile()
    {
        await Assert.That(Parse("// no package\nfunc f() {}").BadHeader).IsTrue();
        await Assert.That(Parse("package p").BadHeader).IsFalse();
    }

    [Test]
    public async Task EndPositionsMatchGoAst()
    {
        var f = Parse("package p\n\nfunc f(a int) (r int) { return a }\n\ntype T struct {\n\tA int `json:\"a\"`\n}\n");
        var fn = (FuncDecl)f.Decls[0];
        await Assert.That(f.Source.LineColumn(fn.End)).IsEqualTo((2, 34));
        var field = ((StructType)((TypeSpec)((GenDecl)f.Decls[1]).Specs[0]).Type).Fields.List[0];
        await Assert.That(f.Source.LineColumn(field.End)).IsEqualTo((5, 17));
    }
}
