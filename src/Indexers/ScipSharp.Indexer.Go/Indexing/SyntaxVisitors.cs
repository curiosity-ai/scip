namespace ScipSharp.Indexer.Go.Indexing;

using System.Globalization;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

/// <summary>
/// First pass over a package's syntax: registers the global (non-local) symbols of every file, keyed by the position
/// of their identifier (port of <c>visitors.VisitPackageSyntax</c> with its type, var and func visitors, quirks included).
/// </summary>
internal static class SyntaxVisitors
{
    public static void VisitPackageSyntax(string moduleRoot, GoPackage pkg, Dictionary<string, DocumentBuilder> pathToDocuments, PackageSymbols pkgSymbols, GlobalSymbols global)
    {
        foreach (var f in pkg.Files)
        {
            var abs = f.Source.Name;
            var relative = Path.GetRelativePath(moduleRoot, abs).Replace('\\', '/');
            var doc = new DocumentBuilder(relative, pkg, pkgSymbols);
            new TypeVisitor(doc, pkg, new DescriptorScope(pkg.ImportPath)).Walk(f);
            foreach (var decl in f.Decls)
            {
                switch (decl)
                {
                    case GenDecl { Tok: Tok.Var or Tok.Const } gd:
                        AstWalk.Walk(new VarVisitor(doc, pkg, new DescriptorScope(pkg.ImportPath)), gd);
                        break;
                    case FuncDecl fd:
                        new FuncVisitor(doc, pkg, new DescriptorScope(pkg.ImportPath)).Visit(fd);
                        break;
                }
            }

            pathToDocuments[abs] = doc;
        }

        global.Add(pkgSymbols);
    }

    /// <summary>Port of <c>getIdentOfTypeExpr</c>.</summary>
    public static List<Ident> IdentsOfTypeExpr(Expr? ty) => ty switch
    {
        Ident id => [id],
        SelectorExpr se => [se.Sel],
        StarExpr s => IdentsOfTypeExpr(s.X),
        IndexExpr ix => IdentsOfTypeExpr(ix.X),
        BinaryExpr => [],
        UnaryExpr u => IdentsOfTypeExpr(u.X),
        IndexListExpr il => IdentsOfTypeExpr(il.X),
        _ => [],
    };

    /// <summary>Port of <c>typeVisitor</c> (a value type in Go: per-branch state is passed down explicitly).</summary>
    private sealed class TypeVisitor(DocumentBuilder doc, GoPackage pkg, DescriptorScope scope)
    {
        public void Walk(GoFile f)
        {
            foreach (var decl in f.Decls)
            {
                if (decl is GenDecl gd)
                {
                    VisitGenDecl(gd);
                }
            }
        }

        private void VisitGenDecl(GenDecl gd)
        {
            foreach (var s in gd.Specs)
            {
                var isInterface = s is TypeSpec { Type: InterfaceType };
                if (s is TypeSpec ts)
                {
                    VisitTypeSpec(ts, gd, isInterface);
                }
            }
        }

        private void VisitTypeSpec(TypeSpec ts, GenDecl curDecl, bool isInterface)
        {
            scope.Push(ts.Name.Name, Suffix.Type);
            try
            {
                doc.SetNewSymbol(scope.Current(pkg), curDecl, ts.Name);
                Walk(ts.Type, curDecl, isInterface);
            }
            finally
            {
                scope.Pop();
            }
        }

        /// <summary>Walks nodes for which upstream's Visit returns the visitor (File, StructType, InterfaceType, FieldList, Ident).</summary>
        private void Walk(Node? n, GenDecl? curDecl, bool isInterface)
        {
            switch (n)
            {
                case StructType st:
                    Walk(st.Fields, curDecl, isInterface);
                    break;
                case InterfaceType it:
                    Walk(it.Methods, curDecl, isInterface);
                    break;
                case FieldList fl:
                    foreach (var f in fl.List)
                    {
                        VisitField(f, curDecl, isInterface);
                    }

                    break;
                case TypeSpec ts when curDecl is not null:
                    VisitTypeSpec(ts, curDecl, isInterface);
                    break;
            }
        }

        private void VisitField(Field node, GenDecl? curDecl, bool isInterface)
        {
            if (node.Names.Count == 0)
            {
                if (isInterface)
                {
                    return;
                }

                foreach (var name in IdentsOfTypeExpr(node.Type))
                {
                    var embeddedSymbol = scope.MakeSymbol(pkg, name.Name, Suffix.Term);
                    doc.SetNewSymbolForPos(embeddedSymbol, node, name, name.Pos);
                }

                return;
            }

            foreach (var name in node.Names)
            {
                doc.SetNewSymbol(scope.MakeSymbol(pkg, name.Name, Suffix.Term), node, name);
                WalkAnonymousTypeFields(node.Type, curDecl, isInterface);
            }
        }

        private void WalkAnonymousTypeFields(Expr? expr, GenDecl? curDecl, bool isInterface)
        {
            switch (expr)
            {
                case MapType m:
                    WalkAnonymousTypeFields(m.Key, curDecl, isInterface);
                    WalkAnonymousTypeFields(m.Value, curDecl, isInterface);
                    break;
                case ArrayType a:
                    WalkAnonymousTypeFields(a.Elt, curDecl, isInterface);
                    break;
                case StarExpr s:
                    WalkAnonymousTypeFields(s.X, curDecl, isInterface);
                    break;
                case StructType or InterfaceType:
                    {
                        var key = DocumentBuilder.AnonTypeKey(pkg, expr);
                        if (key.Length > 0)
                        {
                            scope.Push(key, Suffix.Type);
                            try
                            {
                                Walk(expr, curDecl, isInterface);
                            }
                            finally
                            {
                                scope.Pop();
                            }
                        }

                        break;
                    }
            }
        }
    }

    /// <summary>Port of <c>varVisitor</c> (a pointer receiver in Go: its state is shared across the walk).</summary>
    private sealed class VarVisitor(DocumentBuilder doc, GoPackage pkg, DescriptorScope scope) : IAstVisitor
    {
        private Node? _curDecl;

        public IAstVisitor? Visit(Node n)
        {
            switch (n)
            {
                case GenDecl gd:
                    if (gd.Tok is Tok.Var or Tok.Const)
                    {
                        _curDecl = gd;
                        return this;
                    }

                    return null;
                case ValueSpec vs:
                    {
                        foreach (var name in vs.Names)
                        {
                            doc.SetNewSymbol(scope.MakeSymbol(pkg, name.Name, Suffix.Term), _curDecl, name);
                        }

                        if (vs.Names.Count > 0)
                        {
                            string scopeName;
                            if (vs.Names.Count == 1)
                            {
                                scopeName = vs.Names[0].Name;
                            }
                            else
                            {
                                var (line, col) = vs.Names[0].Pos is var p && pkg.Files.Count > 0 ? LineCol(p) : (0, 0);
                                scopeName = string.Create(CultureInfo.InvariantCulture, $"inline-{line + 1}-{col + 1}");
                            }

                            scope.Push(scopeName, Suffix.Meta);
                            if (vs.Type is not null)
                            {
                                switch (vs.Type)
                                {
                                    case FuncType or Ident or ChanType or ArrayType or MapType or StarExpr or SelectorExpr or IndexExpr or IndexListExpr:
                                        break;
                                    case InterfaceType or StructType:
                                        AstWalk.Walk(this, vs.Type);
                                        break;
                                    default:
                                        // Upstream returns here without popping the scope.
                                        return null;
                                }
                            }

                            foreach (var v in vs.Values)
                            {
                                AstWalk.Walk(this, v);
                            }

                            scope.Pop();
                        }

                        return null;
                    }

                case Field f:
                    if (f.Names.Count == 0)
                    {
                        foreach (var name in IdentsOfTypeExpr(f.Type))
                        {
                            var embeddedSymbol = scope.MakeSymbol(pkg, name.Name, Suffix.Term);
                            doc.SetNewSymbolForPos(embeddedSymbol, f, name, f.Pos);
                        }
                    }
                    else
                    {
                        foreach (var name in f.Names)
                        {
                            doc.SetNewSymbol(scope.MakeSymbol(pkg, name.Name, Suffix.Term), f, name);
                            WalkAnonymousTypeFields(f.Type);
                        }
                    }

                    return null;
                default:
                    return this;
            }
        }

        private (int Line, int Col) LineCol(int pos)
        {
            foreach (var f in pkg.Files)
            {
                if (pos >= f.Source.Base && pos <= f.Source.Base + f.Source.Size)
                {
                    return f.Source.LineColumn(pos);
                }
            }

            return (0, 0);
        }

        private void WalkAnonymousTypeFields(Expr? expr)
        {
            switch (expr)
            {
                case MapType m:
                    WalkAnonymousTypeFields(m.Key);
                    WalkAnonymousTypeFields(m.Value);
                    break;
                case ArrayType a:
                    WalkAnonymousTypeFields(a.Elt);
                    break;
                case StarExpr s:
                    WalkAnonymousTypeFields(s.X);
                    break;
                case StructType or InterfaceType:
                    {
                        var key = DocumentBuilder.AnonTypeKey(pkg, expr);
                        if (key.Length > 0)
                        {
                            scope.Push(key, Suffix.Type);
                            try
                            {
                                AstWalk.Walk(this, expr);
                            }
                            finally
                            {
                                scope.Pop();
                            }
                        }

                        break;
                    }
            }
        }
    }

    /// <summary>Port of <c>funcVisitor</c>.</summary>
    private sealed class FuncVisitor(DocumentBuilder doc, GoPackage pkg, DescriptorScope scope) : IAstVisitor
    {
        public IAstVisitor? Visit(Node n)
        {
            switch (n)
            {
                case FuncDecl fd:
                    {
                        if (ReceiverTypeName(fd) is { } recv)
                        {
                            scope.Push(recv, Suffix.Type);
                        }

                        var symbol = scope.MakeSymbol(pkg, fd.Name.Name, Suffix.Method);
                        doc.SetNewSymbol(symbol, fd, fd.Name);
                        scope.Push("func", Suffix.Meta);
                        scope.Push(fd.Name.Name, Suffix.Meta);
                        AstWalk.Walk(this, fd.Type);
                        scope.Pop();
                        return null;
                    }

                case FuncType ft:
                    if (ft.Results is not null)
                    {
                        AstWalk.Walk(this, ft.Results);
                    }

                    return null;
                case BlockStmt:
                    return null;
                case InterfaceType it:
                    foreach (var field in it.Methods.List)
                    {
                        foreach (var name in field.Names)
                        {
                            doc.SetNewSymbol(scope.MakeSymbol(pkg, name.Name, Suffix.Method), field, name);
                        }
                    }

                    return null;
                default:
                    return this;
            }
        }

        private static string? ReceiverTypeName(FuncDecl f)
        {
            if (f.Recv is null || f.Recv.List.Count == 0)
            {
                return null;
            }

            return BaseTypeName(f.Recv.List[0].Type);
        }

        private static string? BaseTypeName(Expr? x) => x switch
        {
            Ident id => id.Name,
            StarExpr s => BaseTypeName(s.X),
            IndexExpr ix => BaseTypeName(ix.X),
            IndexListExpr il => BaseTypeName(il.X),
            ParenExpr p => BaseTypeName(p.X),
            _ => null,
        };
    }
}
