namespace ScipSharp.Indexer.Go.Syntax;

/// <summary>Port of <c>ast.Visitor</c>: returns the visitor for the children of <paramref name="node"/>, or null to skip them.</summary>
internal interface IAstVisitor
{
    IAstVisitor? Visit(Node node);
}

/// <summary>Depth-first traversal in exactly the child order of <c>ast.Walk</c>.</summary>
internal static class AstWalk
{
    private sealed class Inspector(Func<Node, bool> f) : IAstVisitor
    {
        public IAstVisitor? Visit(Node node) => f(node) ? this : null;
    }

    public static void Inspect(Node node, Func<Node, bool> f) => Walk(new Inspector(f), node);

    public static void Walk(IAstVisitor v, Node? node)
    {
        if (node is null)
        {
            return;
        }

        var w = v.Visit(node);
        if (w is null)
        {
            return;
        }

        switch (node)
        {
            case Comment or Ident or BasicLit or BadExpr or BadStmt or BadDecl or EmptyStmt:
                break;
            case CommentGroup g:
                foreach (var c in g.List)
                {
                    Walk(w, c);
                }

                break;
            case Field f:
                Walk(w, f.Doc);
                WalkList(w, f.Names);
                Walk(w, f.Type);
                Walk(w, f.Tag);
                Walk(w, f.Comment);
                break;
            case FieldList fl:
                WalkList(w, fl.List);
                break;
            case Ellipsis e:
                Walk(w, e.Elt);
                break;
            case FuncLit fl:
                Walk(w, fl.Type);
                Walk(w, fl.Body);
                break;
            case CompositeLit cl:
                Walk(w, cl.Type);
                WalkList(w, cl.Elts);
                break;
            case ParenExpr p:
                Walk(w, p.X);
                break;
            case SelectorExpr s:
                Walk(w, s.X);
                Walk(w, s.Sel);
                break;
            case IndexExpr i:
                Walk(w, i.X);
                Walk(w, i.Index);
                break;
            case IndexListExpr il:
                Walk(w, il.X);
                WalkList(w, il.Indices);
                break;
            case SliceExpr se:
                Walk(w, se.X);
                Walk(w, se.Low);
                Walk(w, se.High);
                Walk(w, se.Max);
                break;
            case TypeAssertExpr ta:
                Walk(w, ta.X);
                Walk(w, ta.Type);
                break;
            case CallExpr c:
                Walk(w, c.Fun);
                WalkList(w, c.Args);
                break;
            case StarExpr s:
                Walk(w, s.X);
                break;
            case UnaryExpr u:
                Walk(w, u.X);
                break;
            case BinaryExpr b:
                Walk(w, b.X);
                Walk(w, b.Y);
                break;
            case KeyValueExpr kv:
                Walk(w, kv.Key);
                Walk(w, kv.Value);
                break;
            case ArrayType a:
                Walk(w, a.Len);
                Walk(w, a.Elt);
                break;
            case StructType st:
                Walk(w, st.Fields);
                break;
            case FuncType ft:
                Walk(w, ft.TypeParams);
                Walk(w, ft.Params);
                Walk(w, ft.Results);
                break;
            case InterfaceType it:
                Walk(w, it.Methods);
                break;
            case MapType m:
                Walk(w, m.Key);
                Walk(w, m.Value);
                break;
            case ChanType ch:
                Walk(w, ch.Value);
                break;
            case DeclStmt ds:
                Walk(w, ds.Decl);
                break;
            case LabeledStmt ls:
                Walk(w, ls.Label);
                Walk(w, ls.Stmt);
                break;
            case ExprStmt es:
                Walk(w, es.X);
                break;
            case SendStmt ss:
                Walk(w, ss.Chan);
                Walk(w, ss.Value);
                break;
            case IncDecStmt ids:
                Walk(w, ids.X);
                break;
            case AssignStmt a:
                WalkList(w, a.Lhs);
                WalkList(w, a.Rhs);
                break;
            case GoStmt g:
                Walk(w, g.Call);
                break;
            case DeferStmt d:
                Walk(w, d.Call);
                break;
            case ReturnStmt r:
                WalkList(w, r.Results);
                break;
            case BranchStmt b:
                Walk(w, b.Label);
                break;
            case BlockStmt b:
                WalkList(w, b.List);
                break;
            case IfStmt i:
                Walk(w, i.Init);
                Walk(w, i.Cond);
                Walk(w, i.Body);
                Walk(w, i.Else);
                break;
            case CaseClause cc:
                if (cc.List is not null)
                {
                    WalkList(w, cc.List);
                }

                WalkList(w, cc.Body);
                break;
            case SwitchStmt s:
                Walk(w, s.Init);
                Walk(w, s.Tag);
                Walk(w, s.Body);
                break;
            case TypeSwitchStmt ts:
                Walk(w, ts.Init);
                Walk(w, ts.Assign);
                Walk(w, ts.Body);
                break;
            case CommClause cc:
                Walk(w, cc.Comm);
                WalkList(w, cc.Body);
                break;
            case SelectStmt s:
                Walk(w, s.Body);
                break;
            case ForStmt f:
                Walk(w, f.Init);
                Walk(w, f.Cond);
                Walk(w, f.Post);
                Walk(w, f.Body);
                break;
            case RangeStmt r:
                Walk(w, r.Key);
                Walk(w, r.Value);
                Walk(w, r.X);
                Walk(w, r.Body);
                break;
            case ImportSpec i:
                Walk(w, i.Doc);
                Walk(w, i.Name);
                Walk(w, i.Path);
                Walk(w, i.Comment);
                break;
            case ValueSpec vs:
                Walk(w, vs.Doc);
                WalkList(w, vs.Names);
                Walk(w, vs.Type);
                WalkList(w, vs.Values);
                Walk(w, vs.Comment);
                break;
            case TypeSpec ts:
                Walk(w, ts.Doc);
                Walk(w, ts.Name);
                Walk(w, ts.TypeParams);
                Walk(w, ts.Type);
                Walk(w, ts.Comment);
                break;
            case GenDecl gd:
                Walk(w, gd.Doc);
                WalkList(w, gd.Specs);
                break;
            case FuncDecl fd:
                Walk(w, fd.Doc);
                Walk(w, fd.Recv);
                Walk(w, fd.Name);
                Walk(w, fd.Type);
                Walk(w, fd.Body);
                break;
            case GoFile f:
                Walk(w, f.Doc);
                Walk(w, f.Name);
                WalkList(w, f.Decls);
                break;
        }
    }

    private static void WalkList<T>(IAstVisitor v, List<T> list)
        where T : Node
    {
        foreach (var n in list)
        {
            Walk(v, n);
        }
    }
}
