namespace ScipSharp.Indexer.Go.Indexing;

using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Types;

/// <summary>Implementation relationships between types and interfaces (port of <c>internal/implementations</c>).</summary>
internal sealed class Implementations(GlobalSymbols global)
{
    private sealed class ImplDef
    {
        public required SymbolInformation Symbol { get; init; }

        public required Named Named { get; init; }

        public required Dictionary<string, SymbolInformation> Methods { get; init; }

        public required HashSet<string> MethodIds { get; init; }

        public int MethodCount { get; init; }

        public bool HasUnexported { get; init; }

        public required string PkgPath { get; init; }
    }

    private sealed record Visibility(HashSet<Package> DirectImports, HashSet<TypeName> TypeNames);

    private Visibility? _visible;

    /// <summary>Remote types and methods taking part in relationships, by symbol (for external symbol information).</summary>
    public Dictionary<string, GoObject> RemoteObjects { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Approximates which remote declarations go/packages exposes: scip-go loads dependencies from export data, so a
    /// direct import of a project package exposes its whole exported API, while an indirect dependency only exposes
    /// the types that the direct imports' exported API refers to (transitively).
    /// </summary>
    private static Visibility ExportDataVisibility(List<GoPackage> project, HashSet<string> projectPaths)
    {
        var direct = new HashSet<Package>(ReferenceEqualityComparer.Instance);
        foreach (var p in project)
        {
            foreach (var imp in p.Types.Imports)
            {
                if (!projectPaths.Contains(imp.Path))
                {
                    direct.Add(imp);
                }
            }
        }

        var visible = new HashSet<TypeName>(ReferenceEqualityComparer.Instance);
        var seenTypes = new HashSet<GoType>(ReferenceEqualityComparer.Instance);
        var work = new Stack<GoType>();
        foreach (var pkg in direct)
        {
            foreach (var name in pkg.Scope.NamesInOrder)
            {
                if (pkg.Scope.Lookup(name) is { Exported: true } obj)
                {
                    work.Push(obj.Type);
                }
            }
        }

        while (work.Count > 0)
        {
            var t = work.Pop();
            if (!seenTypes.Add(t))
            {
                continue;
            }

            switch (t)
            {
                case Named n:
                    {
                        var origin = n.Origin;
                        visible.Add(origin.Obj);
                        foreach (var a in n.TypeArgs)
                        {
                            work.Push(a);
                        }

                        if (!ReferenceEquals(origin, n))
                        {
                            work.Push(origin);
                            break;
                        }

                        work.Push(origin.Underlying);
                        foreach (var m in origin.DeclaredMethods)
                        {
                            work.Push(m.Type);
                        }

                        break;
                    }

                case Alias a:
                    work.Push(a.Actual);
                    break;
                case Pointer p:
                    work.Push(p.Elem);
                    break;
                case Slice s:
                    work.Push(s.Elem);
                    break;
                case ArrayT arr:
                    work.Push(arr.Elem);
                    break;
                case MapT m:
                    work.Push(m.Key);
                    work.Push(m.Elem);
                    break;
                case ChanT c:
                    work.Push(c.Elem);
                    break;
                case Struct st:
                    foreach (var f in st.Fields)
                    {
                        work.Push(f.Type);
                    }

                    break;
                case Tuple tup:
                    foreach (var v in tup.Vars)
                    {
                        work.Push(v.Type);
                    }

                    break;
                case Signature sig:
                    work.Push(sig.Params);
                    work.Push(sig.Results);
                    foreach (var tp in sig.TypeParams)
                    {
                        work.Push(tp.Bound);
                    }

                    break;
                case Interface it:
                    foreach (var m in it.Methods)
                    {
                        work.Push(m.Type);
                    }

                    foreach (var e in it.Embeddeds)
                    {
                        work.Push(e);
                    }

                    break;
                case Union u:
                    foreach (var term in u.Terms)
                    {
                        work.Push(term.Type);
                    }

                    break;
                case TypeParam tparam:
                    work.Push(tparam.Bound);
                    break;
            }
        }

        return new Visibility(direct, visible);
    }

    /// <summary>Adds relationships to project symbols; returns remote type symbols that gained relationships.</summary>
    public List<SymbolInformation> AddImplementationRelationships(IEnumerable<GoPackage> projectPackages, IEnumerable<GoPackage> allPackages)
    {
        var project = projectPackages.ToList();
        var (localInterfaces, localTypes) = Extract(project, local: true);
        var projectPaths = project.Select(p => p.ImportPath).ToHashSet(StringComparer.Ordinal);
        var remote = allPackages.Where(p => !projectPaths.Contains(p.ImportPath)).OrderBy(p => p.ImportPath, StringComparer.Ordinal).ToList();
        _visible = ExportDataVisibility(project, projectPaths);
        var (remoteInterfaces, remoteTypes) = Extract(remote, local: false);

        FindImplementations(localTypes, localInterfaces);
        FindImplementations(localTypes, remoteInterfaces);
        FindImplementations(remoteTypes, localInterfaces);

        return remoteTypes.Values.Where(t => t.Symbol.Relationships.Count > 0).Select(t => t.Symbol).ToList();
    }

    private (Dictionary<string, ImplDef> Interfaces, Dictionary<string, ImplDef> Concretes) Extract(List<GoPackage> pkgs, bool local)
    {
        var interfaces = new Dictionary<string, ImplDef>(StringComparer.Ordinal);
        var concretes = new Dictionary<string, ImplDef>(StringComparer.Ordinal);
        foreach (var pkg in pkgs)
        {
            if (pkg.Name == "builtin" || pkg.Types.Fake)
            {
                continue;
            }

            if (local && pkg.Info is { } info)
            {
                var pkgSymbols = global.GetPackage(pkg.ImportPath);
                if (pkgSymbols is null)
                {
                    continue;
                }

                foreach (var (_, obj) in info.Defs)
                {
                    if (obj is not TypeName tn || !ReferenceEquals(tn.Parent, pkg.Types.Scope) || tn.Type is not Named named)
                    {
                        continue;
                    }

                    if (pkgSymbols.Get(tn.Pos) is not { } sym)
                    {
                        continue;
                    }

                    Classify(named, sym, pkg.ImportPath, interfaces, concretes);
                }
            }
            else if (!local)
            {
                var scope = pkg.Types.Scope;
                var direct = _visible!.DirectImports.Contains(pkg.Types);
                foreach (var name in scope.Names())
                {
                    if (scope.Lookup(name) is not TypeName tn || !tn.Exported || tn.Type is not Named named)
                    {
                        continue;
                    }

                    if (!direct && !_visible.TypeNames.Contains(tn))
                    {
                        continue;
                    }

                    var sym = global.Composer.Compose(tn);
                    if (sym.Length == 0)
                    {
                        continue;
                    }

                    Classify(named, new SymbolInformation { Symbol = sym }, pkg.ImportPath, interfaces, concretes, remote: true);
                }
            }
        }

        return (interfaces, concretes);
    }

    private void Classify(Named named, SymbolInformation sym, string pkgPath, Dictionary<string, ImplDef> interfaces, Dictionary<string, ImplDef> concretes, bool remote = false)
    {
        List<Func> methods;
        try
        {
            methods = Lookup.IntuitiveMethodSet(named);
        }
        catch (InvalidOperationException)
        {
            return;
        }

        if (methods.Count == 0)
        {
            return;
        }

        var methodSymbols = new Dictionary<string, SymbolInformation>(StringComparer.Ordinal);
        foreach (var m in methods)
        {
            if (global.GetSymbolOfObject(m) is { } ms)
            {
                methodSymbols[m.Id] = ms;
                if (remote)
                {
                    RemoteObjects.TryAdd(ms.Symbol, m);
                }
            }
        }

        var impl = new ImplDef
        {
            Symbol = sym,
            Named = named,
            Methods = methodSymbols,
            MethodIds = methods.Select(m => m.Id).ToHashSet(StringComparer.Ordinal),
            MethodCount = methods.Count,
            HasUnexported = methods.Exists(m => !m.Exported),
            PkgPath = pkgPath,
        };
        if (remote)
        {
            RemoteObjects.TryAdd(sym.Symbol, named.Obj);
        }

        if (TypeUtil.IsInterface(named))
        {
            interfaces[sym.Symbol] = impl;
        }
        else
        {
            concretes[sym.Symbol] = impl;
        }
    }

    private static void FindImplementations(Dictionary<string, ImplDef> concreteTypes, Dictionary<string, ImplDef> interfaces)
    {
        foreach (var ty in concreteTypes.Values)
        {
            foreach (var iface in interfaces.Values)
            {
                if (iface.Named.Underlying is not Interface ifaceType)
                {
                    continue;
                }

                if (iface.HasUnexported && ty.PkgPath != iface.PkgPath)
                {
                    continue;
                }

                if (ty.MethodCount < iface.MethodCount || !iface.MethodIds.IsSubsetOf(ty.MethodIds))
                {
                    continue;
                }

                if (!Lookup.Implements(ty.Named, ifaceType) && !Lookup.Implements(new Pointer(ty.Named), ifaceType))
                {
                    continue;
                }

                ty.Symbol.Relationships.Add(new Relationship { Symbol = iface.Symbol.Symbol, IsImplementation = true });
                foreach (var (name, implMethod) in iface.Methods)
                {
                    if (ty.Methods.TryGetValue(name, out var tyMethodInfo))
                    {
                        tyMethodInfo.Relationships.Add(new Relationship { Symbol = implMethod.Symbol, IsImplementation = true });
                    }
                }
            }

            Canonicalize(ty.Symbol);
            foreach (var m in ty.Methods.Values)
            {
                Canonicalize(m);
            }
        }
    }

    private static void Canonicalize(SymbolInformation s)
    {
        var rels = Canonicalizer.CanonicalizeRelationships(s.Relationships);
        s.Relationships.Clear();
        s.Relationships.AddRange(rels);
    }
}
