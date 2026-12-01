using System.Text;

namespace ScipSharp.Indexer.Go.Syntax;

#pragma warning disable CA1716 // node names mirror go/ast

/// <summary>Base of all syntax nodes (port of <c>go/ast</c>). Positions are <see cref="FileSet"/> positions.</summary>
internal abstract class Node
{
    public abstract int Pos { get; }

    public abstract int End { get; }
}

internal abstract class Expr : Node;

internal abstract class Stmt : Node;

internal abstract class Decl : Node;

internal abstract class Spec : Node;

internal sealed class Comment(int slash, string text) : Node
{
    public string Text { get; } = text;

    public override int Pos => slash;

    public override int End => slash + Encoding.UTF8.GetByteCount(Text);
}

internal sealed class CommentGroup(List<Comment> list) : Node
{
    public List<Comment> List { get; } = list;

    public override int Pos => List[0].Pos;

    public override int End => List[^1].End;

    /// <summary>Port of <c>ast.CommentGroup.Text</c>: comment text without markers, directives and surrounding blank lines.</summary>
    public static string TextOf(CommentGroup? g)
    {
        if (g is null)
        {
            return "";
        }

        var lines = new List<string>();
        foreach (var c in g.List)
        {
            var t = c.Text;
            switch (t[1])
            {
                case '/':
                    t = t[2..];
                    if (t.Length == 0)
                    {
                        break;
                    }

                    if (t[0] == ' ')
                    {
                        t = t[1..];
                        break;
                    }

                    if (IsDirective(t))
                    {
                        continue;
                    }

                    break;
                case '*':
                    t = t[2..^2];
                    break;
            }

            foreach (var l in t.Split('\n'))
            {
                lines.Add(l.TrimEnd(' ', '\t', '\n', '\r'));
            }
        }

        // Remove leading blank lines; collapse runs of blank lines.
        var n = 0;
        var result = new List<string>(lines.Count);
        foreach (var line in lines)
        {
            if (line.Length > 0 || (n > 0 && result[n - 1].Length > 0))
            {
                result.Add(line);
                n++;
            }
        }

        // Add a final "" entry to get a trailing newline from the join.
        if (n > 0 && result[n - 1].Length > 0)
        {
            result.Add("");
        }

        return string.Join('\n', result);
    }

    /// <summary>Port of <c>ast.isDirective</c>.</summary>
    public static bool IsDirective(string c)
    {
        if (c.StartsWith("line ", StringComparison.Ordinal) || c.StartsWith("extern ", StringComparison.Ordinal) ||
            c.StartsWith("export ", StringComparison.Ordinal))
        {
            return true;
        }

        var colon = c.IndexOf(':', StringComparison.Ordinal);
        if (colon <= 0 || colon + 1 >= c.Length)
        {
            return false;
        }

        for (var i = 0; i <= colon + 1; i++)
        {
            if (i == colon)
            {
                continue;
            }

            var b = c[i];
            if (!(b is >= 'a' and <= 'z' || b is >= '0' and <= '9'))
            {
                return false;
            }
        }

        return true;
    }
}

internal sealed class Field : Node
{
    public CommentGroup? Doc { get; set; }

    public List<Ident> Names { get; init; } = [];

    public Expr? Type { get; set; }

    public BasicLit? Tag { get; set; }

    public CommentGroup? Comment { get; set; }

    public override int Pos => Names.Count > 0 ? Names[0].Pos : Type?.Pos ?? 0;

    public override int End => Tag?.End ?? Type?.End ?? (Names.Count > 0 ? Names[^1].End : 0);
}

internal sealed class FieldList : Node
{
    public int Opening { get; init; }

    public List<Field> List { get; init; } = [];

    public int Closing { get; init; }

    public override int Pos => Opening != 0 ? Opening : List.Count > 0 ? List[0].Pos : 0;

    public override int End => Closing != 0 ? Closing + 1 : List.Count > 0 ? List[^1].End : 0;

    public int NumFields()
    {
        var n = 0;
        foreach (var f in List)
        {
            n += Math.Max(1, f.Names.Count);
        }

        return n;
    }
}

// ---- Expressions ----

internal sealed class BadExpr(int from, int to) : Expr
{
    public override int Pos => from;

    public override int End => to;
}

internal sealed class Ident(int namePos, string name, int byteLength) : Expr
{
    public Ident(int namePos, string name)
        : this(namePos, name, Encoding.UTF8.GetByteCount(name))
    {
    }

    public string Name { get; } = name;

    public override int Pos => namePos;

    public override int End => namePos + byteLength;

    public override string ToString() => Name;
}

internal sealed class Ellipsis(int ellipsis, Expr? elt) : Expr
{
    public Expr? Elt { get; } = elt;

    public override int Pos => ellipsis;

    public override int End => Elt?.End ?? ellipsis + 3;
}

internal sealed class BasicLit(int valuePos, Tok kind, string value) : Expr
{
    public Tok Kind { get; } = kind;

    public string Value { get; } = value;

    public override int Pos => valuePos;

    public override int End => valuePos + Encoding.UTF8.GetByteCount(Value);
}

internal sealed class FuncLit(FuncType type, BlockStmt body) : Expr
{
    public FuncType Type { get; } = type;

    public BlockStmt Body { get; } = body;

    public override int Pos => Type.Pos;

    public override int End => Body.End;
}

internal sealed class CompositeLit : Expr
{
    public Expr? Type { get; init; }

    public int Lbrace { get; init; }

    public List<Expr> Elts { get; init; } = [];

    public int Rbrace { get; init; }

    public bool Incomplete { get; init; }

    public override int Pos => Type?.Pos ?? Lbrace;

    public override int End => Rbrace + 1;
}

internal sealed class ParenExpr(int lparen, Expr x, int rparen) : Expr
{
    public Expr X { get; } = x;

    public override int Pos => lparen;

    public override int End => rparen + 1;
}

internal sealed class SelectorExpr(Expr x, Ident sel) : Expr
{
    public Expr X { get; } = x;

    public Ident Sel { get; } = sel;

    public override int Pos => X.Pos;

    public override int End => Sel.End;
}

internal sealed class IndexExpr(Expr x, int lbrack, Expr index, int rbrack) : Expr
{
    public Expr X { get; } = x;

    public Expr Index { get; } = index;

    public int Lbrack => lbrack;

    public override int Pos => X.Pos;

    public override int End => rbrack + 1;
}

internal sealed class IndexListExpr(Expr x, int lbrack, List<Expr> indices, int rbrack) : Expr
{
    public Expr X { get; } = x;

    public List<Expr> Indices { get; } = indices;

    public int Lbrack => lbrack;

    public override int Pos => X.Pos;

    public override int End => rbrack + 1;
}

internal sealed class SliceExpr : Expr
{
    public required Expr X { get; init; }

    public Expr? Low { get; init; }

    public Expr? High { get; init; }

    public Expr? Max { get; init; }

    public bool Slice3 { get; init; }

    public int Rbrack { get; init; }

    public override int Pos => X.Pos;

    public override int End => Rbrack + 1;
}

internal sealed class TypeAssertExpr(Expr x, Expr? type, int lparen, int rparen) : Expr
{
    public Expr X { get; } = x;

    /// <summary>Null for <c>x.(type)</c>.</summary>
    public Expr? Type { get; } = type;

    public int Lparen => lparen;

    public override int Pos => X.Pos;

    public override int End => rparen + 1;
}

internal sealed class CallExpr : Expr
{
    public required Expr Fun { get; init; }

    public int Lparen { get; init; }

    public List<Expr> Args { get; init; } = [];

    public int Ellipsis { get; init; }

    public int Rparen { get; init; }

    public override int Pos => Fun.Pos;

    public override int End => Rparen + 1;
}

internal sealed class StarExpr(int star, Expr x) : Expr
{
    public Expr X { get; } = x;

    public override int Pos => star;

    public override int End => X.End;
}

internal sealed class UnaryExpr(int opPos, Tok op, Expr x) : Expr
{
    public Tok Op { get; } = op;

    public Expr X { get; } = x;

    public override int Pos => opPos;

    public override int End => X.End;
}

internal sealed class BinaryExpr(Expr x, int opPos, Tok op, Expr y) : Expr
{
    public Expr X { get; } = x;

    public int OpPos => opPos;

    public Tok Op { get; } = op;

    public Expr Y { get; } = y;

    public override int Pos => X.Pos;

    public override int End => Y.End;
}

internal sealed class KeyValueExpr(Expr key, int colon, Expr value) : Expr
{
    public Expr Key { get; } = key;

    public int Colon => colon;

    public Expr Value { get; } = value;

    public override int Pos => Key.Pos;

    public override int End => Value.End;
}

internal sealed class ArrayType(int lbrack, Expr? len, Expr elt) : Expr
{
    /// <summary>Null for slices; an <see cref="Ellipsis"/> for <c>[...]T</c>.</summary>
    public Expr? Len { get; } = len;

    public Expr Elt { get; } = elt;

    public override int Pos => lbrack;

    public override int End => Elt.End;
}

internal sealed class StructType(int structPos, FieldList fields) : Expr
{
    public FieldList Fields { get; } = fields;

    public override int Pos => structPos;

    public override int End => Fields.End;
}

internal sealed class FuncType : Expr
{
    public int Func { get; init; }

    public FieldList? TypeParams { get; init; }

    public required FieldList Params { get; init; }

    public FieldList? Results { get; init; }

    public override int Pos => Func != 0 ? Func : Params.Pos;

    public override int End => Results?.End ?? Params.End;
}

internal sealed class InterfaceType(int interfacePos, FieldList methods) : Expr
{
    public FieldList Methods { get; } = methods;

    public override int Pos => interfacePos;

    public override int End => Methods.End;
}

internal sealed class MapType(int mapPos, Expr key, Expr value) : Expr
{
    public Expr Key { get; } = key;

    public Expr Value { get; } = value;

    public override int Pos => mapPos;

    public override int End => Value.End;
}

internal enum ChanDir : byte
{
    Both = 3,
    Send = 1,
    Recv = 2,
}

internal sealed class ChanType(int begin, int arrow, ChanDir dir, Expr value) : Expr
{
    public int Begin { get; set; } = begin;

    public int Arrow { get; set; } = arrow;

    public ChanDir Dir { get; set; } = dir;

    public Expr Value { get; } = value;

    public override int Pos => Begin;

    public override int End => Value.End;
}

// ---- Statements ----

internal sealed class BadStmt(int from, int to) : Stmt
{
    public override int Pos => from;

    public override int End => to;
}

internal sealed class DeclStmt(GenDecl decl) : Stmt
{
    public GenDecl Decl { get; } = decl;

    public override int Pos => Decl.Pos;

    public override int End => Decl.End;
}

internal sealed class EmptyStmt(int semicolon, bool @implicit) : Stmt
{
    public override int Pos => semicolon;

    public override int End => @implicit ? semicolon : semicolon + 1;
}

internal sealed class LabeledStmt(Ident label, int colon, Stmt stmt) : Stmt
{
    public int Colon => colon;

    public Ident Label { get; } = label;

    public Stmt Stmt { get; set; } = stmt;

    public override int Pos => Label.Pos;

    public override int End => Stmt.End;
}

internal sealed class ExprStmt(Expr x) : Stmt
{
    public Expr X { get; } = x;

    public override int Pos => X.Pos;

    public override int End => X.End;
}

internal sealed class SendStmt(Expr chan, int arrow, Expr value) : Stmt
{
    public int Arrow => arrow;

    public Expr Chan { get; } = chan;

    public Expr Value { get; } = value;

    public override int Pos => Chan.Pos;

    public override int End => Value.End;
}

internal sealed class IncDecStmt(Expr x, int tokPos, Tok tok) : Stmt
{
    public Expr X { get; } = x;

    public Tok Tok { get; } = tok;

    public override int Pos => X.Pos;

    public override int End => tokPos + 2;
}

internal sealed class AssignStmt(List<Expr> lhs, int tokPos, Tok tok, List<Expr> rhs) : Stmt
{
    public List<Expr> Lhs { get; } = lhs;

    public int TokPos => tokPos;

    public Tok Tok { get; } = tok;

    public List<Expr> Rhs { get; } = rhs;

    public override int Pos => Lhs[0].Pos;

    public override int End => Rhs[^1].End;
}

internal sealed class GoStmt(int go, CallExpr call) : Stmt
{
    public CallExpr Call { get; } = call;

    public override int Pos => go;

    public override int End => Call.End;
}

internal sealed class DeferStmt(int defer, CallExpr call) : Stmt
{
    public CallExpr Call { get; } = call;

    public override int Pos => defer;

    public override int End => Call.End;
}

internal sealed class ReturnStmt(int @return, List<Expr> results) : Stmt
{
    public List<Expr> Results { get; } = results;

    public override int Pos => @return;

    public override int End => Results.Count > 0 ? Results[^1].End : @return + 6;
}

internal sealed class BranchStmt(int tokPos, Tok tok, Ident? label) : Stmt
{
    public Tok Tok { get; } = tok;

    public Ident? Label { get; } = label;

    public override int Pos => tokPos;

    public override int End => Label?.End ?? tokPos + Tokens.Text(Tok).Length;
}

internal sealed class BlockStmt(int lbrace, List<Stmt> list, int rbrace) : Stmt
{
    public List<Stmt> List { get; } = list;

    public int Lbrace => lbrace;

    public int Rbrace => rbrace;

    public override int Pos => lbrace;

    public override int End => rbrace != 0 ? rbrace + 1 : List.Count > 0 ? List[^1].End : lbrace + 1;
}

internal sealed class IfStmt : Stmt
{
    public int If { get; init; }

    public Stmt? Init { get; init; }

    public required Expr Cond { get; init; }

    public required BlockStmt Body { get; init; }

    public Stmt? Else { get; init; }

    public override int Pos => If;

    public override int End => Else?.End ?? Body.End;
}

internal sealed class CaseClause(int @case, List<Expr>? list, int colon, List<Stmt> body) : Stmt
{
    /// <summary>Null for <c>default</c>.</summary>
    public List<Expr>? List { get; } = list;

    public List<Stmt> Body { get; } = body;

    public override int Pos => @case;

    public override int End => Body.Count > 0 ? Body[^1].End : colon + 1;
}

internal sealed class SwitchStmt : Stmt
{
    public int Switch { get; init; }

    public Stmt? Init { get; init; }

    public Expr? Tag { get; init; }

    public required BlockStmt Body { get; init; }

    public override int Pos => Switch;

    public override int End => Body.End;
}

internal sealed class TypeSwitchStmt : Stmt
{
    public int Switch { get; init; }

    public Stmt? Init { get; init; }

    /// <summary><c>x := y.(type)</c> (an <see cref="AssignStmt"/>) or <c>y.(type)</c> (an <see cref="ExprStmt"/>).</summary>
    public required Stmt Assign { get; init; }

    public required BlockStmt Body { get; init; }

    public override int Pos => Switch;

    public override int End => Body.End;
}

internal sealed class CommClause(int @case, Stmt? comm, int colon, List<Stmt> body) : Stmt
{
    public Stmt? Comm { get; } = comm;

    public List<Stmt> Body { get; } = body;

    public override int Pos => @case;

    public override int End => Body.Count > 0 ? Body[^1].End : colon + 1;
}

internal sealed class SelectStmt(int select, BlockStmt body) : Stmt
{
    public BlockStmt Body { get; } = body;

    public override int Pos => select;

    public override int End => Body.End;
}

internal sealed class ForStmt : Stmt
{
    public int For { get; init; }

    public Stmt? Init { get; init; }

    public Expr? Cond { get; init; }

    public Stmt? Post { get; init; }

    public required BlockStmt Body { get; init; }

    public override int Pos => For;

    public override int End => Body.End;
}

internal sealed class RangeStmt : Stmt
{
    public int For { get; init; }

    public Expr? Key { get; init; }

    public Expr? Value { get; init; }

    public int TokPos { get; init; }

    /// <summary><see cref="Tok.Illegal"/> when there is no key/value.</summary>
    public Tok Tok { get; init; }

    public int Range { get; init; }

    public required Expr X { get; init; }

    public required BlockStmt Body { get; init; }

    public override int Pos => For;

    public override int End => Body.End;
}

// ---- Specs and declarations ----

internal sealed class ImportSpec : Spec
{
    public CommentGroup? Doc { get; set; }

    public Ident? Name { get; init; }

    public required BasicLit Path { get; init; }

    public CommentGroup? Comment { get; set; }

    public override int Pos => Name?.Pos ?? Path.Pos;

    public override int End => Path.End;
}

internal sealed class ValueSpec : Spec
{
    public CommentGroup? Doc { get; set; }

    public List<Ident> Names { get; init; } = [];

    public Expr? Type { get; init; }

    public List<Expr> Values { get; init; } = [];

    public CommentGroup? Comment { get; set; }

    /// <summary>Index of the spec in its <c>const</c> group (used for <c>iota</c>).</summary>
    public int Iota { get; init; }

    public override int Pos => Names[0].Pos;

    public override int End => Values.Count > 0 ? Values[^1].End : Type?.End ?? Names[^1].End;
}

internal sealed class TypeSpec : Spec
{
    public CommentGroup? Doc { get; set; }

    public required Ident Name { get; init; }

    public FieldList? TypeParams { get; init; }

    public int Assign { get; init; }

    public required Expr Type { get; init; }

    public CommentGroup? Comment { get; set; }

    public override int Pos => Name.Pos;

    public override int End => Type.End;
}

internal sealed class BadDecl(int from, int to) : Decl
{
    public override int Pos => from;

    public override int End => to;
}

internal sealed class GenDecl : Decl
{
    public CommentGroup? Doc { get; set; }

    public int TokPos { get; init; }

    public Tok Tok { get; init; }

    public int Lparen { get; init; }

    public List<Spec> Specs { get; init; } = [];

    public int Rparen { get; init; }

    public override int Pos => TokPos;

    public override int End => Rparen != 0 ? Rparen + 1 : Specs.Count > 0 ? Specs[0].End : TokPos + Tokens.Text(Tok).Length;
}

internal sealed class FuncDecl : Decl
{
    public CommentGroup? Doc { get; set; }

    public FieldList? Recv { get; init; }

    public required Ident Name { get; init; }

    public required FuncType Type { get; init; }

    public BlockStmt? Body { get; init; }

    public override int Pos => Type.Pos;

    public override int End => Body?.End ?? Type.End;
}

internal sealed class GoFile : Node
{
    public CommentGroup? Doc { get; set; }

    public int Package { get; init; }

    public required Ident Name { get; init; }

    public List<Decl> Decls { get; init; } = [];

    public List<ImportSpec> Imports { get; init; } = [];

    public List<CommentGroup> Comments { get; init; } = [];

    public required SourceFile Source { get; init; }

    /// <summary>The minimum Go version from a <c>//go:build</c> constraint (e.g. <c>go1.21</c>), if any.</summary>
    public string GoVersion { get; set; } = "";

    public int ParseErrors { get; set; }

    /// <summary>True when the package clause could not be parsed (go/parser returns no file in that case).</summary>
    public bool BadHeader { get; init; }

    public override int Pos => Package;

    public override int End => Decls.Count > 0 ? Decls[^1].End : Name.End;
}
