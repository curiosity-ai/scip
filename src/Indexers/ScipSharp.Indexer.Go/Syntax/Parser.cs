using System.Runtime.CompilerServices;

namespace ScipSharp.Indexer.Go.Syntax;

/// <summary>
/// Recursive-descent Go parser (port of <c>go/parser</c> with <c>ParseComments</c>), including generics.
/// Errors are counted and recovered from like upstream; nesting that would exhaust the stack aborts the file
/// (keeping the declarations parsed so far), mirroring go/parser's "exceeded max nesting depth" bailout.
/// </summary>
internal sealed class Parser
{
    private sealed class BailoutException : Exception;

    private readonly SourceFile _file;
    private readonly Scanner _scanner;

    private int _pos;
    private Tok _tok;
    private string _lit = "";

    private CommentGroup? _leadComment;
    private CommentGroup? _lineComment;
    private readonly List<CommentGroup> _comments = [];
    private readonly List<ImportSpec> _imports = [];
    private readonly List<Decl> _decls = [];

    private int _syncPos;
    private int _syncCnt;
    private int _exprLev;
    private bool _inRhs;
    private int _nestLev;
    private const int MaxNestLev = 100_000;

    public int ErrorCount { get; private set; }

    private Parser(SourceFile file)
    {
        _file = file;
        _scanner = new Scanner(file);
        Next();
    }

    public static GoFile Parse(SourceFile file)
    {
        var p = new Parser(file);
        return p.ParseFile();
    }

    // ---- token handling ----

    private void Next0() => (_pos, _tok, _lit) = _scanner.Scan();

    private (Comment Comment, int EndLine) ConsumeComment()
    {
        var endline = _file.Line(_pos);
        if (_lit.Length > 1 && _lit[1] == '*')
        {
            foreach (var c in _lit)
            {
                if (c == '\n')
                {
                    endline++;
                }
            }
        }

        var comment = new Comment(_pos, _lit);
        Next0();
        return (comment, endline);
    }

    private (CommentGroup Group, int EndLine) ConsumeCommentGroup(int n)
    {
        var list = new List<Comment>();
        var endline = _file.Line(_pos);
        while (_tok == Tok.Comment && _file.Line(_pos) <= endline + n)
        {
            Comment c;
            (c, endline) = ConsumeComment();
            list.Add(c);
        }

        var g = new CommentGroup(list);
        _comments.Add(g);
        return (g, endline);
    }

    private void Next()
    {
        _leadComment = null;
        _lineComment = null;
        var prev = _pos;
        Next0();
        if (_tok == Tok.Comment)
        {
            CommentGroup? comment = null;
            int endline;
            if (_file.Line(_pos) == _file.Line(prev))
            {
                (comment, endline) = ConsumeCommentGroup(0);
                if (_file.Line(_pos) != endline || _tok == Tok.Semicolon || _tok == Tok.Eof)
                {
                    _lineComment = comment;
                }
            }

            endline = -1;
            while (_tok == Tok.Comment)
            {
                (comment, endline) = ConsumeCommentGroup(1);
            }

            if (endline + 1 == _file.Line(_pos))
            {
                _leadComment = comment;
            }
        }
    }

    private void Error() => ErrorCount++;

    private int Expect(Tok tok)
    {
        var pos = _pos;
        if (_tok != tok)
        {
            Error();
        }

        Next();
        return pos;
    }

    private int Expect2(Tok tok)
    {
        var pos = 0;
        if (_tok == tok)
        {
            pos = _pos;
        }
        else
        {
            Error();
        }

        Next();
        return pos;
    }

    private int ExpectClosing(Tok tok)
    {
        if (_tok != tok && _tok == Tok.Semicolon && _lit == "\n")
        {
            Error();
            Next();
        }

        return Expect(tok);
    }

    private CommentGroup? ExpectSemi()
    {
        if (_tok != Tok.RParen && _tok != Tok.RBrace)
        {
            switch (_tok)
            {
                case Tok.Comma:
                    Error();
                    goto case Tok.Semicolon;
                case Tok.Semicolon:
                    CommentGroup? comment;
                    if (_lit == ";")
                    {
                        Next();
                        comment = _lineComment;
                    }
                    else
                    {
                        comment = _lineComment;
                        Next();
                    }

                    return comment;
                default:
                    Error();
                    Advance(StmtStart);
                    break;
            }
        }

        return null;
    }

    private bool AtComma(Tok follow)
    {
        if (_tok == Tok.Comma)
        {
            return true;
        }

        if (_tok != follow)
        {
            Error();
            return true;
        }

        return false;
    }

    private static bool StmtStart(Tok t) => t is Tok.Break or Tok.Const or Tok.Continue or Tok.Defer or Tok.Fallthrough or Tok.For
        or Tok.Go or Tok.Goto or Tok.If or Tok.Return or Tok.Select or Tok.Switch or Tok.Type or Tok.Var;

    private static bool DeclStart(Tok t) => t is Tok.Import or Tok.Const or Tok.Type or Tok.Var;

    private static bool ExprEnd(Tok t) => t is Tok.Comma or Tok.Colon or Tok.Semicolon or Tok.RParen or Tok.RBrack or Tok.RBrace;

    private void Advance(Func<Tok, bool> to)
    {
        for (; _tok != Tok.Eof; Next())
        {
            if (to(_tok))
            {
                if (_pos == _syncPos && _syncCnt < 10)
                {
                    _syncCnt++;
                    return;
                }

                if (_pos > _syncPos)
                {
                    _syncPos = _pos;
                    _syncCnt = 0;
                    return;
                }
            }
        }
    }

    private void IncNest()
    {
        _nestLev++;
        if (_nestLev > MaxNestLev || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            Error();
            throw new BailoutException();
        }
    }

    private void DecNest() => _nestLev--;

    private int SafePos(int pos) => pos > _file.Base + _file.Size ? _file.Base + _file.Size : pos;

    // ---- identifiers ----

    private Ident ParseIdent()
    {
        var pos = _pos;
        var name = "_";
        if (_tok == Tok.Ident)
        {
            name = _lit;
            Next();
        }
        else
        {
            Expect(Tok.Ident);
        }

        return new Ident(pos, name);
    }

    private List<Ident> ParseIdentList()
    {
        var list = new List<Ident> { ParseIdent() };
        while (_tok == Tok.Comma)
        {
            Next();
            list.Add(ParseIdent());
        }

        return list;
    }

    private List<Expr> ParseExprList()
    {
        var list = new List<Expr> { ParseExpr() };
        while (_tok == Tok.Comma)
        {
            Next();
            list.Add(ParseExpr());
        }

        return list;
    }

    private List<Expr> ParseList(bool inRhs)
    {
        var old = _inRhs;
        _inRhs = inRhs;
        var list = ParseExprList();
        _inRhs = old;
        return list;
    }

    // ---- types ----

    private Expr ParseType()
    {
        var typ = TryIdentOrType();
        if (typ is null)
        {
            var pos = _pos;
            Error();
            Advance(ExprEnd);
            return new BadExpr(pos, _pos);
        }

        return typ;
    }

    private Expr ParseQualifiedIdent(Ident? ident)
    {
        var typ = ParseTypeName(ident);
        if (_tok == Tok.LBrack)
        {
            typ = ParseTypeInstance(typ);
        }

        return typ;
    }

    private Expr ParseTypeName(Ident? ident)
    {
        ident ??= ParseIdent();
        if (_tok == Tok.Period)
        {
            Next();
            var sel = ParseIdent();
            return new SelectorExpr(ident, sel);
        }

        return ident;
    }

    private ArrayType ParseArrayType(int lbrack, Expr? len)
    {
        if (len is null)
        {
            _exprLev++;
            if (_tok == Tok.Ellipsis)
            {
                len = new Ellipsis(_pos, null);
                Next();
            }
            else if (_tok != Tok.RBrack)
            {
                len = ParseRhs();
            }

            _exprLev--;
        }

        if (_tok == Tok.Comma)
        {
            Error();
            Next();
        }

        Expect(Tok.RBrack);
        var elt = ParseType();
        return new ArrayType(lbrack, len, elt);
    }

    private (Ident? Name, Expr Type) ParseArrayFieldOrTypeInstance(Ident x)
    {
        var lbrack = Expect(Tok.LBrack);
        var trailingComma = 0;
        var args = new List<Expr>();
        if (_tok != Tok.RBrack)
        {
            _exprLev++;
            args.Add(ParseRhs());
            while (_tok == Tok.Comma)
            {
                var comma = _pos;
                Next();
                if (_tok == Tok.RBrack)
                {
                    trailingComma = comma;
                    break;
                }

                args.Add(ParseRhs());
            }

            _exprLev--;
        }

        var rbrack = Expect(Tok.RBrack);
        if (args.Count == 0)
        {
            var elt = ParseType();
            return (x, new ArrayType(lbrack, null, elt));
        }

        if (args.Count == 1)
        {
            var elt = TryIdentOrType();
            if (elt is not null)
            {
                if (trailingComma != 0)
                {
                    Error();
                }

                return (x, new ArrayType(lbrack, args[0], elt));
            }
        }

        return (null, PackIndexExpr(x, lbrack, args, rbrack));
    }

    private Field ParseFieldDecl()
    {
        var doc = _leadComment;
        var names = new List<Ident>();
        Expr typ;
        switch (_tok)
        {
            case Tok.Ident:
                {
                    var name = ParseIdent();
                    if (_tok is Tok.Period or Tok.String or Tok.Semicolon or Tok.RBrace)
                    {
                        typ = name;
                        if (_tok == Tok.Period)
                        {
                            typ = ParseQualifiedIdent(name);
                        }
                    }
                    else
                    {
                        names.Add(name);
                        while (_tok == Tok.Comma)
                        {
                            Next();
                            names.Add(ParseIdent());
                        }

                        if (names.Count == 1 && _tok == Tok.LBrack)
                        {
                            Ident? n;
                            (n, typ) = ParseArrayFieldOrTypeInstance(name);
                            if (n is null)
                            {
                                names.Clear();
                            }
                        }
                        else
                        {
                            typ = ParseType();
                        }
                    }

                    break;
                }

            case Tok.Mul:
                {
                    var star = _pos;
                    Next();
                    if (_tok == Tok.LParen)
                    {
                        Error();
                        Next();
                        typ = ParseQualifiedIdent(null);
                        if (_tok == Tok.RParen)
                        {
                            Next();
                        }
                    }
                    else
                    {
                        typ = ParseQualifiedIdent(null);
                    }

                    typ = new StarExpr(star, typ);
                    break;
                }

            case Tok.LParen:
                {
                    Error();
                    Next();
                    if (_tok == Tok.Mul)
                    {
                        var star = _pos;
                        Next();
                        typ = new StarExpr(star, ParseQualifiedIdent(null));
                    }
                    else
                    {
                        typ = ParseQualifiedIdent(null);
                    }

                    if (_tok == Tok.RParen)
                    {
                        Next();
                    }

                    break;
                }

            default:
                {
                    var pos = _pos;
                    Error();
                    Advance(ExprEnd);
                    typ = new BadExpr(pos, _pos);
                    break;
                }
        }

        BasicLit? tag = null;
        if (_tok == Tok.String)
        {
            tag = new BasicLit(_pos, _tok, _lit);
            Next();
        }

        var comment = ExpectSemi();
        return new Field { Doc = doc, Names = names, Type = typ, Tag = tag, Comment = comment };
    }

    private StructType ParseStructType()
    {
        var pos = Expect(Tok.Struct);
        var lbrace = Expect(Tok.LBrace);
        var list = new List<Field>();
        while (_tok is Tok.Ident or Tok.Mul or Tok.LParen)
        {
            list.Add(ParseFieldDecl());
        }

        var rbrace = Expect(Tok.RBrace);
        return new StructType(pos, new FieldList { Opening = lbrace, List = list, Closing = rbrace });
    }

    private StarExpr ParsePointerType()
    {
        var star = Expect(Tok.Mul);
        var b = ParseType();
        return new StarExpr(star, b);
    }

    private Ellipsis ParseDotsType()
    {
        var pos = Expect(Tok.Ellipsis);
        var elt = ParseType();
        return new Ellipsis(pos, elt);
    }

    private (Ident? Name, Expr? Type) ParseParamDecl(Ident? name, bool typeSetsOK)
    {
        Ident? fname = null;
        Expr? ftyp = null;
        var ptok = _tok;
        if (name is not null)
        {
            _tok = Tok.Ident;
        }
        else if (typeSetsOK && _tok == Tok.Tilde)
        {
            return (null, EmbeddedElem(null));
        }

        switch (_tok)
        {
            case Tok.Ident:
                if (name is not null)
                {
                    fname = name;
                    _tok = ptok;
                }
                else
                {
                    fname = ParseIdent();
                }

                switch (_tok)
                {
                    case Tok.Ident or Tok.Mul or Tok.Arrow or Tok.Func or Tok.Chan or Tok.Map or Tok.Struct or Tok.Interface or Tok.LParen:
                        ftyp = ParseType();
                        break;
                    case Tok.LBrack:
                        (fname, ftyp) = ParseArrayFieldOrTypeInstance(fname!);
                        break;
                    case Tok.Ellipsis:
                        ftyp = ParseDotsType();
                        return (fname, ftyp);
                    case Tok.Period:
                        ftyp = ParseQualifiedIdent(fname);
                        fname = null;
                        break;
                    case Tok.Tilde:
                        if (typeSetsOK)
                        {
                            ftyp = EmbeddedElem(null);
                            return (fname, ftyp);
                        }

                        break;
                    case Tok.Or:
                        if (typeSetsOK)
                        {
                            ftyp = EmbeddedElem(fname);
                            return (null, ftyp);
                        }

                        break;
                }

                break;
            case Tok.Mul or Tok.Arrow or Tok.Func or Tok.LBrack or Tok.Chan or Tok.Map or Tok.Struct or Tok.Interface or Tok.LParen:
                ftyp = ParseType();
                break;
            case Tok.Ellipsis:
                ftyp = ParseDotsType();
                return (fname, ftyp);
            default:
                Error();
                Advance(ExprEnd);
                break;
        }

        if (typeSetsOK && _tok == Tok.Or && ftyp is not null)
        {
            ftyp = EmbeddedElem(ftyp);
        }

        return (fname, ftyp);
    }

    private List<Field> ParseParameterList(Ident? name0, Expr? typ0, Tok closing)
    {
        var tparams = closing == Tok.RBrack;
        var list = new List<(Ident? Name, Expr? Type)>();
        var named = 0;
        var typed = 0;
        while (name0 is not null || (_tok != closing && _tok != Tok.Eof))
        {
            (Ident? Name, Expr? Type) par;
            if (typ0 is not null)
            {
                if (tparams)
                {
                    typ0 = EmbeddedElem(typ0);
                }

                par = (name0, typ0);
            }
            else
            {
                par = ParseParamDecl(name0, tparams);
            }

            name0 = null;
            typ0 = null;
            if (par.Name is not null || par.Type is not null)
            {
                list.Add(par);
                if (par.Name is not null && par.Type is not null)
                {
                    named++;
                }

                if (par.Type is not null)
                {
                    typed++;
                }
            }

            if (!AtComma(closing))
            {
                break;
            }

            Next();
        }

        var result = new List<Field>();
        if (list.Count == 0)
        {
            return result;
        }

        if (named == 0)
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (list[i].Name is { } typ)
                {
                    list[i] = (null, typ);
                }
            }

            if (tparams)
            {
                Error();
            }
        }
        else if (named != list.Count)
        {
            var err = false;
            Expr? typ = null;
            for (var i = list.Count - 1; i >= 0; i--)
            {
                var par = list[i];
                if (par.Type is not null)
                {
                    typ = par.Type;
                    if (par.Name is null)
                    {
                        err = true;
                        list[i] = (new Ident(typ.Pos, "_"), typ);
                    }
                }
                else if (typ is not null)
                {
                    list[i] = (par.Name, typ);
                }
                else
                {
                    err = true;
                    list[i] = (par.Name, new BadExpr(par.Name!.Pos, _pos));
                }
            }

            if (err)
            {
                Error();
            }
        }

        if (named == 0)
        {
            foreach (var par in list)
            {
                result.Add(new Field { Type = par.Type });
            }

            return result;
        }

        var names = new List<Ident>();
        Expr? curTyp = null;
        foreach (var par in list)
        {
            if (!ReferenceEquals(par.Type, curTyp))
            {
                if (names.Count > 0)
                {
                    result.Add(new Field { Names = names, Type = curTyp });
                    names = [];
                }

                curTyp = par.Type;
            }

            names.Add(par.Name!);
        }

        if (names.Count > 0)
        {
            result.Add(new Field { Names = names, Type = curTyp });
        }

        return result;
    }

    private (FieldList? TParams, FieldList Params) ParseParameters(bool acceptTParams)
    {
        FieldList? tparams = null;
        if (acceptTParams && _tok == Tok.LBrack)
        {
            var opening = _pos;
            Next();
            var list = ParseParameterList(null, null, Tok.RBrack);
            var rbrack = Expect(Tok.RBrack);
            tparams = new FieldList { Opening = opening, List = list, Closing = rbrack };
            if (tparams.NumFields() == 0)
            {
                Error();
                tparams = null;
            }
        }

        var open = Expect(Tok.LParen);
        var fields = new List<Field>();
        if (_tok != Tok.RParen)
        {
            fields = ParseParameterList(null, null, Tok.RParen);
        }

        var rparen = Expect(Tok.RParen);
        return (tparams, new FieldList { Opening = open, List = fields, Closing = rparen });
    }

    private FieldList? ParseResult()
    {
        if (_tok == Tok.LParen)
        {
            return ParseParameters(false).Params;
        }

        var typ = TryIdentOrType();
        if (typ is not null)
        {
            return new FieldList { List = [new Field { Type = typ }] };
        }

        return null;
    }

    private FuncType ParseFuncType()
    {
        var pos = Expect(Tok.Func);
        var (tparams, pars) = ParseParameters(true);
        if (tparams is not null)
        {
            Error();
        }

        var results = ParseResult();
        return new FuncType { Func = pos, Params = pars, Results = results };
    }

    private Field ParseMethodSpec()
    {
        var doc = _leadComment;
        var idents = new List<Ident>();
        Expr typ;
        var x = ParseTypeName(null);
        if (x is Ident ident)
        {
            if (_tok == Tok.LBrack)
            {
                var lbrack = _pos;
                Next();
                _exprLev++;
                var x2 = ParseExpr();
                _exprLev--;
                if (x2 is Ident name0 && _tok != Tok.Comma && _tok != Tok.RBrack)
                {
                    _ = ParseParameterList(name0, null, Tok.RBrack);
                    Expect(Tok.RBrack);
                    Error();
                    var (_, pars) = ParseParameters(false);
                    var results = ParseResult();
                    idents.Add(ident);
                    typ = new FuncType { Params = pars, Results = results };
                }
                else
                {
                    var list = new List<Expr> { x2 };
                    if (AtComma(Tok.RBrack))
                    {
                        _exprLev++;
                        Next();
                        while (_tok != Tok.RBrack && _tok != Tok.Eof)
                        {
                            list.Add(ParseType());
                            if (!AtComma(Tok.RBrack))
                            {
                                break;
                            }

                            Next();
                        }

                        _exprLev--;
                    }

                    var rbrack = ExpectClosing(Tok.RBrack);
                    typ = PackIndexExpr(ident, lbrack, list, rbrack);
                }
            }
            else if (_tok == Tok.LParen)
            {
                var (_, pars) = ParseParameters(false);
                var results = ParseResult();
                idents.Add(ident);
                typ = new FuncType { Params = pars, Results = results };
            }
            else
            {
                typ = x;
            }
        }
        else
        {
            typ = x;
            if (_tok == Tok.LBrack)
            {
                typ = ParseTypeInstance(typ);
            }
        }

        return new Field { Doc = doc, Names = idents, Type = typ };
    }

    private Expr EmbeddedElem(Expr? x)
    {
        x ??= EmbeddedTerm();
        while (_tok == Tok.Or)
        {
            var opPos = _pos;
            Next();
            var y = EmbeddedTerm();
            x = new BinaryExpr(x, opPos, Tok.Or, y);
        }

        return x;
    }

    private Expr EmbeddedTerm()
    {
        if (_tok == Tok.Tilde)
        {
            var opPos = _pos;
            Next();
            var t = ParseType();
            return new UnaryExpr(opPos, Tok.Tilde, t);
        }

        var typ = TryIdentOrType();
        if (typ is null)
        {
            var pos = _pos;
            Error();
            Advance(ExprEnd);
            return new BadExpr(pos, _pos);
        }

        return typ;
    }

    private InterfaceType ParseInterfaceType()
    {
        var pos = Expect(Tok.Interface);
        var lbrace = Expect(Tok.LBrace);
        var list = new List<Field>();
        while (true)
        {
            if (_tok == Tok.Ident)
            {
                var f = ParseMethodSpec();
                if (f.Names.Count == 0)
                {
                    f.Type = EmbeddedElem(f.Type);
                }

                f.Comment = ExpectSemi();
                list.Add(f);
            }
            else if (_tok == Tok.Tilde)
            {
                var typ = EmbeddedElem(null);
                var comment = ExpectSemi();
                list.Add(new Field { Type = typ, Comment = comment });
            }
            else if (TryIdentOrType() is { } t)
            {
                var typ = EmbeddedElem(t);
                var comment = ExpectSemi();
                list.Add(new Field { Type = typ, Comment = comment });
            }
            else
            {
                break;
            }
        }

        var rbrace = Expect(Tok.RBrace);
        return new InterfaceType(pos, new FieldList { Opening = lbrace, List = list, Closing = rbrace });
    }

    private MapType ParseMapType()
    {
        var pos = Expect(Tok.Map);
        Expect(Tok.LBrack);
        var key = ParseType();
        Expect(Tok.RBrack);
        var value = ParseType();
        return new MapType(pos, key, value);
    }

    private ChanType ParseChanType()
    {
        var pos = _pos;
        var dir = ChanDir.Both;
        var arrow = 0;
        if (_tok == Tok.Chan)
        {
            Next();
            if (_tok == Tok.Arrow)
            {
                arrow = _pos;
                Next();
                dir = ChanDir.Send;
            }
        }
        else
        {
            arrow = Expect(Tok.Arrow);
            Expect(Tok.Chan);
            dir = ChanDir.Recv;
        }

        var value = ParseType();
        return new ChanType(pos, arrow, dir, value);
    }

    private Expr ParseTypeInstance(Expr typ)
    {
        var opening = Expect(Tok.LBrack);
        _exprLev++;
        var list = new List<Expr>();
        while (_tok != Tok.RBrack && _tok != Tok.Eof)
        {
            list.Add(ParseType());
            if (!AtComma(Tok.RBrack))
            {
                break;
            }

            Next();
        }

        _exprLev--;
        var closing = ExpectClosing(Tok.RBrack);
        if (list.Count == 0)
        {
            Error();
            return new IndexExpr(typ, opening, new BadExpr(opening + 1, closing), closing);
        }

        return PackIndexExpr(typ, opening, list, closing);
    }

    private Expr? TryIdentOrType()
    {
        IncNest();
        try
        {
            switch (_tok)
            {
                case Tok.Ident:
                    {
                        var typ = ParseTypeName(null);
                        if (_tok == Tok.LBrack)
                        {
                            typ = ParseTypeInstance(typ);
                        }

                        return typ;
                    }

                case Tok.LBrack:
                    {
                        var lbrack = Expect(Tok.LBrack);
                        return ParseArrayType(lbrack, null);
                    }

                case Tok.Struct:
                    return ParseStructType();
                case Tok.Mul:
                    return ParsePointerType();
                case Tok.Func:
                    return ParseFuncType();
                case Tok.Interface:
                    return ParseInterfaceType();
                case Tok.Map:
                    return ParseMapType();
                case Tok.Chan or Tok.Arrow:
                    return ParseChanType();
                case Tok.LParen:
                    {
                        var lparen = _pos;
                        Next();
                        var typ = ParseType();
                        var rparen = Expect(Tok.RParen);
                        return new ParenExpr(lparen, typ, rparen);
                    }
            }

            return null;
        }
        finally
        {
            DecNest();
        }
    }

    // ---- blocks ----

    private List<Stmt> ParseStmtList()
    {
        var list = new List<Stmt>();
        while (_tok != Tok.Case && _tok != Tok.Default && _tok != Tok.RBrace && _tok != Tok.Eof)
        {
            list.Add(ParseStmt());
        }

        return list;
    }

    private BlockStmt ParseBody()
    {
        var lbrace = Expect(Tok.LBrace);
        var list = ParseStmtList();
        var rbrace = Expect2(Tok.RBrace);
        return new BlockStmt(lbrace, list, rbrace);
    }

    private BlockStmt ParseBlockStmt() => ParseBody();

    // ---- expressions ----

    private Expr ParseFuncTypeOrLit()
    {
        var typ = ParseFuncType();
        if (_tok != Tok.LBrace)
        {
            return typ;
        }

        _exprLev++;
        var body = ParseBody();
        _exprLev--;
        return new FuncLit(typ, body);
    }

    private Expr ParseOperand()
    {
        switch (_tok)
        {
            case Tok.Ident:
                return ParseIdent();
            case Tok.Int or Tok.Float or Tok.Imag or Tok.Char or Tok.String:
                {
                    var x = new BasicLit(_pos, _tok, _lit);
                    Next();
                    return x;
                }

            case Tok.LParen:
                {
                    var lparen = _pos;
                    Next();
                    _exprLev++;
                    var x = ParseRhs();
                    _exprLev--;
                    var rparen = Expect(Tok.RParen);
                    return new ParenExpr(lparen, x, rparen);
                }

            case Tok.Func:
                return ParseFuncTypeOrLit();
        }

        if (TryIdentOrType() is { } typ)
        {
            return typ;
        }

        var pos = _pos;
        Error();
        Advance(StmtStart);
        return new BadExpr(pos, _pos);
    }

    private Expr ParseTypeAssertion(Expr x)
    {
        var lparen = Expect(Tok.LParen);
        Expr? typ = null;
        if (_tok == Tok.Type)
        {
            Next();
        }
        else
        {
            typ = ParseType();
        }

        var rparen = Expect(Tok.RParen);
        return new TypeAssertExpr(x, typ, lparen, rparen);
    }

    private Expr ParseIndexOrSliceOrInstance(Expr x)
    {
        var lbrack = Expect(Tok.LBrack);
        if (_tok == Tok.RBrack)
        {
            Error();
            var rb = _pos;
            Next();
            return new IndexExpr(x, lbrack, new BadExpr(rb, rb), rb);
        }

        _exprLev++;
        var args = new List<Expr>();
        var index = new Expr?[3];
        var colons = new int[2];
        if (_tok != Tok.Colon)
        {
            index[0] = ParseRhs();
        }

        var ncolons = 0;
        switch (_tok)
        {
            case Tok.Colon:
                while (_tok == Tok.Colon && ncolons < colons.Length)
                {
                    colons[ncolons] = _pos;
                    ncolons++;
                    Next();
                    if (_tok != Tok.Colon && _tok != Tok.RBrack && _tok != Tok.Eof)
                    {
                        index[ncolons] = ParseRhs();
                    }
                }

                break;
            case Tok.Comma:
                args.Add(index[0]!);
                while (_tok == Tok.Comma)
                {
                    Next();
                    if (_tok != Tok.RBrack && _tok != Tok.Eof)
                    {
                        args.Add(ParseType());
                    }
                }

                break;
        }

        _exprLev--;
        var rbrack = Expect(Tok.RBrack);
        if (ncolons > 0)
        {
            var slice3 = false;
            if (ncolons == 2)
            {
                slice3 = true;
                if (index[1] is null)
                {
                    Error();
                    index[1] = new BadExpr(colons[0] + 1, colons[1]);
                }

                if (index[2] is null)
                {
                    Error();
                    index[2] = new BadExpr(colons[1] + 1, rbrack);
                }
            }

            return new SliceExpr { X = x, Low = index[0], High = index[1], Max = index[2], Slice3 = slice3, Rbrack = rbrack };
        }

        if (args.Count == 0)
        {
            return new IndexExpr(x, lbrack, index[0]!, rbrack);
        }

        return PackIndexExpr(x, lbrack, args, rbrack);
    }

    private CallExpr ParseCallOrConversion(Expr fun)
    {
        var lparen = Expect(Tok.LParen);
        _exprLev++;
        var list = new List<Expr>();
        var ellipsis = 0;
        while (_tok != Tok.RParen && _tok != Tok.Eof && ellipsis == 0)
        {
            list.Add(ParseRhs());
            if (_tok == Tok.Ellipsis)
            {
                ellipsis = _pos;
                Next();
            }

            if (!AtComma(Tok.RParen))
            {
                break;
            }

            Next();
        }

        _exprLev--;
        var rparen = ExpectClosing(Tok.RParen);
        return new CallExpr { Fun = fun, Lparen = lparen, Args = list, Ellipsis = ellipsis, Rparen = rparen };
    }

    private Expr ParseValue() => _tok == Tok.LBrace ? ParseLiteralValue(null) : ParseExpr();

    private Expr ParseElement()
    {
        var x = ParseValue();
        if (_tok == Tok.Colon)
        {
            var colon = _pos;
            Next();
            x = new KeyValueExpr(x, colon, ParseValue());
        }

        return x;
    }

    private List<Expr> ParseElementList()
    {
        var list = new List<Expr>();
        while (_tok != Tok.RBrace && _tok != Tok.Eof)
        {
            list.Add(ParseElement());
            if (!AtComma(Tok.RBrace))
            {
                break;
            }

            Next();
        }

        return list;
    }

    private Expr ParseLiteralValue(Expr? typ)
    {
        IncNest();
        try
        {
            var lbrace = Expect(Tok.LBrace);
            var elts = new List<Expr>();
            _exprLev++;
            if (_tok != Tok.RBrace)
            {
                elts = ParseElementList();
            }

            _exprLev--;
            var rbrace = ExpectClosing(Tok.RBrace);
            return new CompositeLit { Type = typ, Lbrace = lbrace, Elts = elts, Rbrace = rbrace };
        }
        finally
        {
            DecNest();
        }
    }

    private static Expr Unparen(Expr e)
    {
        while (e is ParenExpr p)
        {
            e = p.X;
        }

        return e;
    }

    private Expr ParsePrimaryExpr(Expr? x)
    {
        x ??= ParseOperand();
        var n = 0;
        try
        {
            while (true)
            {
                n++;
                IncNest();
                switch (_tok)
                {
                    case Tok.Period:
                        Next();
                        switch (_tok)
                        {
                            case Tok.Ident:
                                x = new SelectorExpr(x, ParseIdent());
                                break;
                            case Tok.LParen:
                                x = ParseTypeAssertion(x);
                                break;
                            default:
                                {
                                    var pos = _pos;
                                    Error();
                                    if (_tok != Tok.RBrace)
                                    {
                                        Next();
                                    }

                                    x = new SelectorExpr(x, new Ident(pos, "_"));
                                    break;
                                }
                        }

                        break;
                    case Tok.LBrack:
                        x = ParseIndexOrSliceOrInstance(x);
                        break;
                    case Tok.LParen:
                        x = ParseCallOrConversion(x);
                        break;
                    case Tok.LBrace:
                        {
                            var t = Unparen(x);
                            switch (t)
                            {
                                case BadExpr or Ident or SelectorExpr:
                                    if (_exprLev < 0)
                                    {
                                        return x;
                                    }

                                    break;
                                case IndexExpr or IndexListExpr:
                                    if (_exprLev < 0)
                                    {
                                        return x;
                                    }

                                    break;
                                case ArrayType or StructType or MapType:
                                    break;
                                default:
                                    return x;
                            }

                            if (!ReferenceEquals(t, x))
                            {
                                Error();
                            }

                            x = ParseLiteralValue(x);
                            break;
                        }

                    default:
                        return x;
                }
            }
        }
        finally
        {
            _nestLev -= n;
        }
    }

    private Expr ParseUnaryExpr()
    {
        IncNest();
        try
        {
            switch (_tok)
            {
                case Tok.Add or Tok.Sub or Tok.Not or Tok.Xor or Tok.And or Tok.Tilde:
                    {
                        var pos = _pos;
                        var op = _tok;
                        Next();
                        var x = ParseUnaryExpr();
                        return new UnaryExpr(pos, op, x);
                    }

                case Tok.Arrow:
                    {
                        var arrow = _pos;
                        Next();
                        var x = ParseUnaryExpr();
                        if (x is ChanType typ)
                        {
                            var dir = ChanDir.Send;
                            ChanType? cur = typ;
                            while (cur is not null && dir == ChanDir.Send)
                            {
                                if (cur.Dir == ChanDir.Recv)
                                {
                                    Error();
                                }

                                (arrow, cur.Begin, cur.Arrow) = (cur.Arrow, arrow, arrow);
                                (dir, cur.Dir) = (cur.Dir, ChanDir.Recv);
                                cur = cur.Value as ChanType;
                            }

                            if (dir == ChanDir.Send)
                            {
                                Error();
                            }

                            return x;
                        }

                        return new UnaryExpr(arrow, Tok.Arrow, x);
                    }

                case Tok.Mul:
                    {
                        var pos = _pos;
                        Next();
                        var x = ParseUnaryExpr();
                        return new StarExpr(pos, x);
                    }
            }

            return ParsePrimaryExpr(null);
        }
        finally
        {
            DecNest();
        }
    }

    private (Tok Tok, int Prec) TokPrec()
    {
        var tok = _tok;
        if (_inRhs && tok == Tok.Assign)
        {
            tok = Tok.Eql;
        }

        return (tok, Tokens.Precedence(tok));
    }

    private Expr ParseBinaryExpr(Expr? x, int prec1)
    {
        x ??= ParseUnaryExpr();
        var n = 0;
        try
        {
            while (true)
            {
                n++;
                IncNest();
                var (op, oprec) = TokPrec();
                if (oprec < prec1)
                {
                    return x;
                }

                var pos = Expect(op == Tok.Eql && _tok == Tok.Assign ? Tok.Assign : op);
                var y = ParseBinaryExpr(null, oprec + 1);
                x = new BinaryExpr(x, pos, op, y);
            }
        }
        finally
        {
            _nestLev -= n;
        }
    }

    private Expr ParseExpr() => ParseBinaryExpr(null, 1);

    private Expr ParseRhs()
    {
        var old = _inRhs;
        _inRhs = true;
        var x = ParseExpr();
        _inRhs = old;
        return x;
    }

    // ---- statements ----

    private const int Basic = 0;
    private const int LabelOk = 1;
    private const int RangeOk = 2;

    private (Stmt Stmt, bool IsRange) ParseSimpleStmt(int mode)
    {
        var x = ParseList(false);
        switch (_tok)
        {
            case Tok.Define or Tok.Assign or Tok.AddAssign or Tok.SubAssign or Tok.MulAssign or Tok.QuoAssign or Tok.RemAssign
                or Tok.AndAssign or Tok.OrAssign or Tok.XorAssign or Tok.ShlAssign or Tok.ShrAssign or Tok.AndNotAssign:
                {
                    var pos = _pos;
                    var tok = _tok;
                    Next();
                    List<Expr> y;
                    var isRange = false;
                    if (mode == RangeOk && _tok == Tok.Range && tok is Tok.Define or Tok.Assign)
                    {
                        var rpos = _pos;
                        Next();
                        y = [new UnaryExpr(rpos, Tok.Range, ParseRhs())];
                        isRange = true;
                    }
                    else
                    {
                        y = ParseList(true);
                    }

                    return (new AssignStmt(x, pos, tok, y), isRange);
                }
        }

        if (x.Count > 1)
        {
            Error();
        }

        switch (_tok)
        {
            case Tok.Colon:
                {
                    var colon = _pos;
                    Next();
                    if (mode == LabelOk && x[0] is Ident label)
                    {
                        return (new LabeledStmt(label, colon, ParseStmt()), false);
                    }

                    Error();
                    return (new BadStmt(x[0].Pos, colon + 1), false);
                }

            case Tok.Arrow:
                {
                    var arrow = _pos;
                    Next();
                    var y = ParseRhs();
                    return (new SendStmt(x[0], arrow, y), false);
                }

            case Tok.Inc or Tok.Dec:
                {
                    var s = new IncDecStmt(x[0], _pos, _tok);
                    Next();
                    return (s, false);
                }
        }

        return (new ExprStmt(x[0]), false);
    }

    private CallExpr? ParseCallExpr()
    {
        var x = ParseRhs();
        var t = Unparen(x);
        if (!ReferenceEquals(t, x))
        {
            Error();
            x = t;
        }

        if (x is CallExpr call)
        {
            return call;
        }

        if (x is not BadExpr)
        {
            Error();
        }

        return null;
    }

    private Stmt ParseGoStmt()
    {
        var pos = Expect(Tok.Go);
        var call = ParseCallExpr();
        ExpectSemi();
        return call is null ? new BadStmt(pos, pos + 2) : new GoStmt(pos, call);
    }

    private Stmt ParseDeferStmt()
    {
        var pos = Expect(Tok.Defer);
        var call = ParseCallExpr();
        ExpectSemi();
        return call is null ? new BadStmt(pos, pos + 5) : new DeferStmt(pos, call);
    }

    private ReturnStmt ParseReturnStmt()
    {
        var pos = _pos;
        Expect(Tok.Return);
        var x = new List<Expr>();
        if (_tok != Tok.Semicolon && _tok != Tok.RBrace)
        {
            x = ParseList(true);
        }

        ExpectSemi();
        return new ReturnStmt(pos, x);
    }

    private BranchStmt ParseBranchStmt(Tok tok)
    {
        var pos = Expect(tok);
        Ident? label = null;
        if (tok != Tok.Fallthrough && _tok == Tok.Ident)
        {
            label = ParseIdent();
        }

        ExpectSemi();
        return new BranchStmt(pos, tok, label);
    }

    private Expr? MakeExpr(Stmt? s)
    {
        if (s is null)
        {
            return null;
        }

        if (s is ExprStmt es)
        {
            return es.X;
        }

        Error();
        return new BadExpr(s.Pos, SafePos(s.End));
    }

    private (Stmt? Init, Expr Cond) ParseIfHeader()
    {
        if (_tok == Tok.LBrace)
        {
            Error();
            return (null, new BadExpr(_pos, _pos));
        }

        var prevLev = _exprLev;
        _exprLev = -1;
        Stmt? init = null;
        if (_tok != Tok.Semicolon)
        {
            if (_tok == Tok.Var)
            {
                Next();
                Error();
            }

            init = ParseSimpleStmt(Basic).Stmt;
        }

        Stmt? condStmt = null;
        var semiPos = 0;
        if (_tok != Tok.LBrace)
        {
            if (_tok == Tok.Semicolon)
            {
                semiPos = _pos;
                Next();
            }
            else
            {
                Expect(Tok.Semicolon);
            }

            if (_tok != Tok.LBrace)
            {
                condStmt = ParseSimpleStmt(Basic).Stmt;
            }
        }
        else
        {
            condStmt = init;
            init = null;
        }

        Expr? cond = null;
        if (condStmt is not null)
        {
            cond = MakeExpr(condStmt);
        }
        else if (semiPos != 0)
        {
            Error();
        }

        cond ??= new BadExpr(_pos, _pos);
        _exprLev = prevLev;
        return (init, cond);
    }

    private IfStmt ParseIfStmt()
    {
        IncNest();
        try
        {
            var pos = Expect(Tok.If);
            var (init, cond) = ParseIfHeader();
            var body = ParseBlockStmt();
            Stmt? elseStmt = null;
            if (_tok == Tok.Else)
            {
                Next();
                switch (_tok)
                {
                    case Tok.If:
                        elseStmt = ParseIfStmt();
                        break;
                    case Tok.LBrace:
                        elseStmt = ParseBlockStmt();
                        ExpectSemi();
                        break;
                    default:
                        Error();
                        elseStmt = new BadStmt(_pos, _pos);
                        break;
                }
            }
            else
            {
                ExpectSemi();
            }

            return new IfStmt { If = pos, Init = init, Cond = cond, Body = body, Else = elseStmt };
        }
        finally
        {
            DecNest();
        }
    }

    private CaseClause ParseCaseClause()
    {
        var pos = _pos;
        List<Expr>? list = null;
        if (_tok == Tok.Case)
        {
            Next();
            list = ParseList(true);
        }
        else
        {
            Expect(Tok.Default);
        }

        var colon = Expect(Tok.Colon);
        var body = ParseStmtList();
        return new CaseClause(pos, list, colon, body);
    }

    private static bool IsTypeSwitchAssert(Expr x) => x is TypeAssertExpr { Type: null };

    private bool IsTypeSwitchGuard(Stmt? s)
    {
        switch (s)
        {
            case ExprStmt es:
                return IsTypeSwitchAssert(es.X);
            case AssignStmt a when a.Lhs.Count == 1 && a.Rhs.Count == 1 && IsTypeSwitchAssert(a.Rhs[0]):
                if (a.Tok == Tok.Assign)
                {
                    Error();
                    return true;
                }

                return a.Tok == Tok.Define;
        }

        return false;
    }

    private Stmt ParseSwitchStmt()
    {
        var pos = Expect(Tok.Switch);
        Stmt? s1 = null;
        Stmt? s2 = null;
        if (_tok != Tok.LBrace)
        {
            var prevLev = _exprLev;
            _exprLev = -1;
            if (_tok != Tok.Semicolon)
            {
                s2 = ParseSimpleStmt(Basic).Stmt;
            }

            if (_tok == Tok.Semicolon)
            {
                Next();
                s1 = s2;
                s2 = null;
                if (_tok != Tok.LBrace)
                {
                    s2 = ParseSimpleStmt(Basic).Stmt;
                }
            }

            _exprLev = prevLev;
        }

        var typeSwitch = IsTypeSwitchGuard(s2);
        var lbrace = Expect(Tok.LBrace);
        var list = new List<Stmt>();
        while (_tok is Tok.Case or Tok.Default)
        {
            list.Add(ParseCaseClause());
        }

        var rbrace = Expect(Tok.RBrace);
        ExpectSemi();
        var body = new BlockStmt(lbrace, list, rbrace);
        if (typeSwitch)
        {
            return new TypeSwitchStmt { Switch = pos, Init = s1, Assign = s2!, Body = body };
        }

        return new SwitchStmt { Switch = pos, Init = s1, Tag = MakeExpr(s2), Body = body };
    }

    private CommClause ParseCommClause()
    {
        var pos = _pos;
        Stmt? comm = null;
        if (_tok == Tok.Case)
        {
            Next();
            var lhs = ParseList(false);
            if (_tok == Tok.Arrow)
            {
                if (lhs.Count > 1)
                {
                    Error();
                }

                var arrow = _pos;
                Next();
                var rhs = ParseRhs();
                comm = new SendStmt(lhs[0], arrow, rhs);
            }
            else
            {
                var tok = _tok;
                if (tok is Tok.Assign or Tok.Define)
                {
                    if (lhs.Count > 2)
                    {
                        Error();
                        lhs = lhs[..2];
                    }

                    var p2 = _pos;
                    Next();
                    var rhs = ParseRhs();
                    comm = new AssignStmt(lhs, p2, tok, [rhs]);
                }
                else
                {
                    if (lhs.Count > 1)
                    {
                        Error();
                    }

                    comm = new ExprStmt(lhs[0]);
                }
            }
        }
        else
        {
            Expect(Tok.Default);
        }

        var colon = Expect(Tok.Colon);
        var body = ParseStmtList();
        return new CommClause(pos, comm, colon, body);
    }

    private SelectStmt ParseSelectStmt()
    {
        var pos = Expect(Tok.Select);
        var lbrace = Expect(Tok.LBrace);
        var list = new List<Stmt>();
        while (_tok is Tok.Case or Tok.Default)
        {
            list.Add(ParseCommClause());
        }

        var rbrace = Expect(Tok.RBrace);
        ExpectSemi();
        return new SelectStmt(pos, new BlockStmt(lbrace, list, rbrace));
    }

    private Stmt ParseForStmt()
    {
        var pos = Expect(Tok.For);
        Stmt? s1 = null;
        Stmt? s2 = null;
        Stmt? s3 = null;
        var isRange = false;
        if (_tok != Tok.LBrace)
        {
            var prevLev = _exprLev;
            _exprLev = -1;
            if (_tok != Tok.Semicolon)
            {
                if (_tok == Tok.Range)
                {
                    var rpos = _pos;
                    Next();
                    var y = new List<Expr> { new UnaryExpr(rpos, Tok.Range, ParseRhs()) };
                    s2 = new AssignStmt([], 0, Tok.Illegal, y);
                    isRange = true;
                }
                else
                {
                    (s2, isRange) = ParseSimpleStmt(RangeOk);
                }
            }

            if (!isRange && _tok == Tok.Semicolon)
            {
                Next();
                s1 = s2;
                s2 = null;
                if (_tok != Tok.Semicolon)
                {
                    s2 = ParseSimpleStmt(Basic).Stmt;
                }

                ExpectSemi();
                if (_tok != Tok.LBrace)
                {
                    s3 = ParseSimpleStmt(Basic).Stmt;
                }
            }

            _exprLev = prevLev;
        }

        var body = ParseBlockStmt();
        ExpectSemi();
        if (isRange)
        {
            var a = (AssignStmt)s2!;
            Expr? key = null;
            Expr? value = null;
            switch (a.Lhs.Count)
            {
                case 0:
                    break;
                case 1:
                    key = a.Lhs[0];
                    break;
                case 2:
                    key = a.Lhs[0];
                    value = a.Lhs[1];
                    break;
                default:
                    Error();
                    return new BadStmt(pos, SafePos(body.End));
            }

            var rx = ((UnaryExpr)a.Rhs[0]).X;
            return new RangeStmt
            {
                For = pos,
                Key = key,
                Value = value,
                TokPos = a.TokPos,
                Tok = a.Tok,
                Range = a.Rhs[0].Pos,
                X = rx,
                Body = body,
            };
        }

        return new ForStmt { For = pos, Init = s1, Cond = MakeExpr(s2), Post = s3, Body = body };
    }

    private Stmt ParseStmt()
    {
        IncNest();
        try
        {
            Stmt s;
            switch (_tok)
            {
                case Tok.Const or Tok.Type or Tok.Var:
                    {
                        var d = ParseDecl(StmtStart);
                        s = d is GenDecl g ? new DeclStmt(g) : new BadStmt(d.Pos, d.End);
                        break;
                    }

                case Tok.Ident or Tok.Int or Tok.Float or Tok.Imag or Tok.Char or Tok.String or Tok.Func or Tok.LParen
                    or Tok.LBrack or Tok.Struct or Tok.Map or Tok.Chan or Tok.Interface
                    or Tok.Add or Tok.Sub or Tok.Mul or Tok.And or Tok.Xor or Tok.Arrow or Tok.Not:
                    s = ParseSimpleStmt(LabelOk).Stmt;
                    if (s is not LabeledStmt)
                    {
                        ExpectSemi();
                    }

                    break;
                case Tok.Go:
                    s = ParseGoStmt();
                    break;
                case Tok.Defer:
                    s = ParseDeferStmt();
                    break;
                case Tok.Return:
                    s = ParseReturnStmt();
                    break;
                case Tok.Break or Tok.Continue or Tok.Goto or Tok.Fallthrough:
                    s = ParseBranchStmt(_tok);
                    break;
                case Tok.LBrace:
                    s = ParseBlockStmt();
                    ExpectSemi();
                    break;
                case Tok.If:
                    s = ParseIfStmt();
                    break;
                case Tok.Switch:
                    s = ParseSwitchStmt();
                    break;
                case Tok.Select:
                    s = ParseSelectStmt();
                    break;
                case Tok.For:
                    s = ParseForStmt();
                    break;
                case Tok.Semicolon:
                    s = new EmptyStmt(_pos, _lit == "\n");
                    Next();
                    break;
                case Tok.RBrace:
                    s = new EmptyStmt(_pos, true);
                    break;
                default:
                    {
                        var pos = _pos;
                        Error();
                        Advance(StmtStart);
                        s = new BadStmt(pos, _pos);
                        break;
                    }
            }

            return s;
        }
        finally
        {
            DecNest();
        }
    }

    // ---- declarations ----

    private ImportSpec ParseImportSpec(CommentGroup? doc, Tok keyword, int iota)
    {
        Ident? ident = null;
        switch (_tok)
        {
            case Tok.Ident:
                ident = ParseIdent();
                break;
            case Tok.Period:
                ident = new Ident(_pos, ".");
                Next();
                break;
        }

        var pos = _pos;
        var path = "";
        if (_tok == Tok.String)
        {
            path = _lit;
            Next();
        }
        else if (_tok is Tok.Int or Tok.Float or Tok.Imag or Tok.Char)
        {
            Error();
            Next();
        }
        else
        {
            Error();
            Advance(ExprEnd);
        }

        var comment = ExpectSemi();
        var spec = new ImportSpec { Doc = doc, Name = ident, Path = new BasicLit(pos, Tok.String, path), Comment = comment };
        _imports.Add(spec);
        return spec;
    }

    private ValueSpec ParseValueSpec(CommentGroup? doc, Tok keyword, int iota)
    {
        var idents = ParseIdentList();
        Expr? typ = null;
        var values = new List<Expr>();
        if (keyword == Tok.Const)
        {
            if (_tok != Tok.Eof && _tok != Tok.Semicolon && _tok != Tok.RParen)
            {
                typ = TryIdentOrType();
                if (_tok == Tok.Assign)
                {
                    Next();
                    values = ParseList(true);
                }
            }
        }
        else
        {
            if (_tok != Tok.Assign)
            {
                typ = ParseType();
            }

            if (_tok == Tok.Assign)
            {
                Next();
                values = ParseList(true);
            }
        }

        var comment = ExpectSemi();
        return new ValueSpec { Doc = doc, Names = idents, Type = typ, Values = values, Comment = comment, Iota = iota };
    }

    private TypeSpec ParseTypeSpec(CommentGroup? doc, Tok keyword, int iota)
    {
        var name = ParseIdent();
        FieldList? tparams = null;
        var assign = 0;
        Expr type;
        if (_tok == Tok.LBrack)
        {
            var lbrack = _pos;
            Next();
            if (_tok == Tok.Ident)
            {
                Expr x = ParseIdent();
                if (_tok != Tok.LBrack)
                {
                    _exprLev++;
                    var lhs = ParsePrimaryExpr(x);
                    x = ParseBinaryExpr(lhs, 1);
                    _exprLev--;
                }

                var (pname, ptype) = ExtractName(x, _tok == Tok.Comma);
                if (pname is not null && (ptype is not null || _tok != Tok.RBrack))
                {
                    var list = ParseParameterList(pname, ptype, Tok.RBrack);
                    var closePos = Expect(Tok.RBrack);
                    tparams = new FieldList { Opening = lbrack, List = list, Closing = closePos };
                    if (_tok == Tok.Assign)
                    {
                        assign = _pos;
                        Next();
                    }

                    type = ParseType();
                }
                else
                {
                    type = ParseArrayType(lbrack, x);
                }
            }
            else
            {
                type = ParseArrayType(lbrack, null);
            }
        }
        else
        {
            if (_tok == Tok.Assign)
            {
                assign = _pos;
                Next();
            }

            type = ParseType();
        }

        var comment = ExpectSemi();
        return new TypeSpec { Doc = doc, Name = name, TypeParams = tparams, Assign = assign, Type = type, Comment = comment };
    }

    private static (Ident? Name, Expr? Type) ExtractName(Expr x, bool force)
    {
        switch (x)
        {
            case Ident id:
                return (id, null);
            case BinaryExpr b:
                switch (b.Op)
                {
                    case Tok.Mul:
                        if (b.X is Ident name && (force || IsTypeElem(b.Y)))
                        {
                            return (name, new StarExpr(b.OpPos, b.Y));
                        }

                        break;
                    case Tok.Or:
                        {
                            var (name2, lhs) = ExtractName(b.X, force || IsTypeElem(b.Y));
                            if (name2 is not null && lhs is not null)
                            {
                                return (name2, new BinaryExpr(lhs, b.OpPos, b.Op, b.Y));
                            }

                            break;
                        }
                }

                break;
            case CallExpr c:
                if (c.Fun is Ident fname && c.Args.Count == 1 && c.Ellipsis == 0 && (force || IsTypeElem(c.Args[0])))
                {
                    return (fname, new ParenExpr(c.Lparen, c.Args[0], c.Rparen));
                }

                break;
        }

        return (null, x);
    }

    private static bool IsTypeElem(Expr x) => x switch
    {
        ArrayType or StructType or FuncType or InterfaceType or MapType or ChanType => true,
        BinaryExpr b => IsTypeElem(b.X) || IsTypeElem(b.Y),
        UnaryExpr u => u.Op == Tok.Tilde,
        ParenExpr p => IsTypeElem(p.X),
        _ => false,
    };

    private GenDecl ParseGenDecl(Tok keyword, Func<CommentGroup?, Tok, int, Spec> f)
    {
        var doc = _leadComment;
        var pos = Expect(keyword);
        var lparen = 0;
        var rparen = 0;
        var list = new List<Spec>();
        if (_tok == Tok.LParen)
        {
            lparen = _pos;
            Next();
            for (var iota = 0; _tok != Tok.RParen && _tok != Tok.Eof; iota++)
            {
                list.Add(f(_leadComment, keyword, iota));
            }

            rparen = Expect(Tok.RParen);
            ExpectSemi();
        }
        else
        {
            list.Add(f(null, keyword, 0));
        }

        return new GenDecl { Doc = doc, TokPos = pos, Tok = keyword, Lparen = lparen, Specs = list, Rparen = rparen };
    }

    private FuncDecl ParseFuncDecl()
    {
        var doc = _leadComment;
        var pos = Expect(Tok.Func);
        FieldList? recv = null;
        if (_tok == Tok.LParen)
        {
            recv = ParseParameters(false).Params;
        }

        var ident = ParseIdent();
        var (tparams, pars) = ParseParameters(true);
        if (recv is not null && tparams is not null)
        {
            Error();
            tparams = null;
        }

        var results = ParseResult();
        BlockStmt? body = null;
        switch (_tok)
        {
            case Tok.LBrace:
                body = ParseBody();
                ExpectSemi();
                break;
            case Tok.Semicolon:
                Next();
                if (_tok == Tok.LBrace)
                {
                    Error();
                    body = ParseBody();
                    ExpectSemi();
                }

                break;
            default:
                ExpectSemi();
                break;
        }

        return new FuncDecl
        {
            Doc = doc,
            Recv = recv,
            Name = ident,
            Type = new FuncType { Func = pos, TypeParams = tparams, Params = pars, Results = results },
            Body = body,
        };
    }

    private Decl ParseDecl(Func<Tok, bool> sync)
    {
        switch (_tok)
        {
            case Tok.Import:
                return ParseGenDecl(_tok, (d, k, i) => ParseImportSpec(d, k, i));
            case Tok.Const or Tok.Var:
                return ParseGenDecl(_tok, (d, k, i) => ParseValueSpec(d, k, i));
            case Tok.Type:
                return ParseGenDecl(_tok, (d, k, i) => ParseTypeSpec(d, k, i));
            case Tok.Func:
                return ParseFuncDecl();
            default:
                {
                    var pos = _pos;
                    Error();
                    Advance(sync);
                    return new BadDecl(pos, _pos);
                }
        }
    }

    private GoFile ParseFile()
    {
        var doc = _leadComment;
        var pos = Expect(Tok.Package);
        var ident = ParseIdent();
        ExpectSemi();
        var headerErrors = ErrorCount;
        if (headerErrors == 0)
        {
            try
            {
                while (_tok == Tok.Import)
                {
                    _decls.Add(ParseGenDecl(Tok.Import, (d, k, i) => ParseImportSpec(d, k, i)));
                }

                while (_tok != Tok.Eof)
                {
                    _decls.Add(ParseDecl(DeclStart));
                }
            }
            catch (BailoutException)
            {
                // Too deeply nested: keep what was parsed (go/parser gives up on the file entirely).
            }
        }

        return new GoFile
        {
            Doc = doc,
            Package = pos,
            Name = ident,
            Decls = _decls,
            Imports = _imports,
            Comments = _comments,
            Source = _file,
            ParseErrors = ErrorCount + _scanner.ErrorCount,
            BadHeader = headerErrors > 0,
        };
    }

    private static Expr PackIndexExpr(Expr x, int lbrack, List<Expr> exprs, int rbrack) =>
        exprs.Count == 1 ? new IndexExpr(x, lbrack, exprs[0], rbrack) : new IndexListExpr(x, lbrack, exprs, rbrack);
}
