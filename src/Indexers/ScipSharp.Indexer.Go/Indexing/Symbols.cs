namespace ScipSharp.Indexer.Go.Indexing;

using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;
using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

/// <summary>Symbol construction helpers (port of <c>internal/symbols</c>).</summary>
internal static class GoSymbols
{
    public const string Scheme = "scip-go";

    public static SymbolDescriptor D(string name, Suffix suffix) => new() { Name = name, Suffix = suffix };

    public static string FromDescriptors(ModuleInfo module, IEnumerable<SymbolDescriptor> descriptors)
    {
        var sym = new Symbol
        {
            Scheme = Scheme,
            Package = new ScipSharp.Package { Manager = "gomod", Name = module.Path, Version = module.Version },
        };
        sym.Descriptors.AddRange(descriptors);
        return SymbolFormatter.Verbose.Format(sym);
    }

    /// <summary>Port of <c>KindForObject</c>.</summary>
    public static SymbolInformation.Types.Kind KindForObject(GoObject? obj)
    {
        switch (obj)
        {
            case null:
                return SymbolInformation.Types.Kind.UnspecifiedKind;
            case Func f:
                {
                    if (f.Type is not Signature sig || sig.Recv is null)
                    {
                        return SymbolInformation.Types.Kind.Function;
                    }

                    return TypeUtil.IsInterface(sig.Recv.Type) ? SymbolInformation.Types.Kind.MethodSpecification : SymbolInformation.Types.Kind.Method;
                }

            case TypeName tn:
                if (tn.IsAlias)
                {
                    return SymbolInformation.Types.Kind.TypeAlias;
                }

                return tn.Type.Underlying switch
                {
                    Struct => SymbolInformation.Types.Kind.Struct,
                    Interface => SymbolInformation.Types.Kind.Interface,
                    _ => SymbolInformation.Types.Kind.Type,
                };
            case Var v:
                return v.IsField ? SymbolInformation.Types.Kind.Field : SymbolInformation.Types.Kind.Variable;
            case Const:
                return SymbolInformation.Types.Kind.Constant;
            case PkgName:
                return SymbolInformation.Types.Kind.Package;
            default:
                return SymbolInformation.Types.Kind.UnspecifiedKind;
        }
    }

    /// <summary>Port of <c>IsDocDeprecated</c>.</summary>
    public static bool IsDocDeprecated(IEnumerable<string> docs)
    {
        foreach (var d in docs)
        {
            foreach (var line in d.Split('\n'))
            {
                if (line.StartsWith("Deprecated:", StringComparison.Ordinal))
                {
                    return true;
                }
            }
        }

        return false;
    }
}

/// <summary>Symbols declared by a package, keyed by declaration position (port of <c>lookup.Package</c>).</summary>
internal sealed class PackageSymbols(GoPackage pkg, FileSet fset)
{
    private readonly Dictionary<int, SymbolInformation> _fields = [];

    public GoPackage Pkg { get; } = pkg;

    public void Set(int pos, SymbolInformation symbol)
    {
        if (_fields.TryGetValue(pos, out var original) && original.Symbol == symbol.Symbol)
        {
            return;
        }

        _fields[pos] = symbol;
    }

    public SymbolInformation? Get(int pos) => _fields.GetValueOrDefault(pos);

    public string? GetSymbol(int pos) => _fields.TryGetValue(pos, out var s) ? s.Symbol : null;

    public List<SymbolInformation> SymbolsForFile(SourceFile file)
    {
        var result = new List<SymbolInformation>();
        foreach (var (pos, sym) in _fields)
        {
            if (ReferenceEquals(fset.File(pos), file))
            {
                result.Add(sym);
            }
        }

        return result;
    }
}

/// <summary>Builds symbols for objects of any package (port of <c>symbols.Composer</c>).</summary>
internal sealed class Composer(Loader loader)
{
    private readonly Dictionary<GoObject, string> _compositions = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Package, Dictionary<Var, TypeName>> _owners = new(ReferenceEqualityComparer.Instance);

    public string Compose(GoObject? obj)
    {
        if (obj?.Pkg is null)
        {
            return "";
        }

        obj = obj switch
        {
            Var v => v.Origin,
            Func f => f.Origin,
            _ => obj,
        };
        if (_compositions.TryGetValue(obj, out var c))
        {
            return c;
        }

        var descriptors = obj switch
        {
            PkgName pn => [GoSymbols.D(pn.Imported.Path, Suffix.Namespace)],
            TypeName tn => [GoSymbols.D(tn.Pkg!.Path, Suffix.Namespace), GoSymbols.D(tn.Name, Suffix.Type)],
            Const k => [GoSymbols.D(k.Pkg!.Path, Suffix.Namespace), GoSymbols.D(k.Name, Suffix.Term)],
            Func f => DescribeFunc(f),
            Var v => DescribeVar(v),
            _ => (List<SymbolDescriptor>)[],
        };
        if (descriptors.Count == 0)
        {
            return "";
        }

        var module = loader.PackageOf(obj.Pkg!)?.Module ?? new ModuleInfo(".", ".");
        var symbol = GoSymbols.FromDescriptors(module, descriptors);
        _compositions[obj] = symbol;
        return symbol;
    }

    private static List<SymbolDescriptor> DescribeFunc(Func fn)
    {
        if (fn.Type is not Signature sig)
        {
            return [];
        }

        if (sig.Recv is { } recv)
        {
            var recvName = NameType(recv.Type);
            if (recvName.Length == 0)
            {
                return [];
            }

            var suffix = recv.Type.Underlying is Interface ? Suffix.Term : Suffix.Method;
            return [GoSymbols.D(fn.Pkg!.Path, Suffix.Namespace), GoSymbols.D(recvName, Suffix.Type), GoSymbols.D(fn.Name, suffix)];
        }

        return [GoSymbols.D(fn.Pkg!.Path, Suffix.Namespace), GoSymbols.D(fn.Name, Suffix.Method)];
    }

    private static string NameType(GoType t)
    {
        for (var i = 0; i < 10; i++)
        {
            switch (TypeUtil.Unalias(t))
            {
                case Pointer p:
                    t = p.Elem;
                    continue;
                case Named n:
                    return n.Obj.Name;
                default:
                    return "";
            }
        }

        return "";
    }

    private List<SymbolDescriptor> DescribeVar(Var v)
    {
        if (!v.IsField)
        {
            return [GoSymbols.D(v.Pkg!.Path, Suffix.Namespace), GoSymbols.D(v.Name, Suffix.Term)];
        }

        var owner = LocateOwner(v);
        if (owner is null)
        {
            return [];
        }

        return [GoSymbols.D(v.Pkg!.Path, Suffix.Namespace), GoSymbols.D(owner.Name, Suffix.Type), GoSymbols.D(v.Name, Suffix.Term)];
    }

    /// <summary>Port of <c>locateOwner</c>: the package-level named struct type declaring <paramref name="field"/>.</summary>
    private TypeName? LocateOwner(Var field)
    {
        var pkg = field.Pkg!;
        if (!_owners.TryGetValue(pkg, out var map))
        {
            map = new Dictionary<Var, TypeName>(ReferenceEqualityComparer.Instance);
            foreach (var name in pkg.Scope.Names())
            {
                if (pkg.Scope.Lookup(name) is TypeName tn && tn.Type is Named n && n.Underlying is Struct st)
                {
                    foreach (var f in st.Fields)
                    {
                        map.TryAdd(f, tn);
                    }
                }
            }

            _owners[pkg] = map;
        }

        return map.GetValueOrDefault(field);
    }
}

/// <summary>Symbols across all loaded packages (port of <c>lookup.Global</c>).</summary>
internal sealed class GlobalSymbols(Composer composer)
{
    private readonly Dictionary<string, PackageSymbols> _symbols = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _pkgSymbols = new(StringComparer.Ordinal);

    public Composer Composer => composer;

    public void Add(PackageSymbols pkgSymbols) => _symbols[pkgSymbols.Pkg.ImportPath] = pkgSymbols;

    public string SetPkgSymbol(GoPackage pkg, FileSet fset)
    {
        var sym = GoSymbols.FromDescriptors(pkg.Module, [GoSymbols.D(pkg.ImportPath, Suffix.Namespace)]);
        _pkgSymbols[pkg.ImportPath] = sym;
        _symbols[pkg.ImportPath] = new PackageSymbols(pkg, fset);
        return sym;
    }

    public string? GetPkgSymbol(string importPath) => _pkgSymbols.GetValueOrDefault(importPath);

    public PackageSymbols? GetPackage(string importPath) => _symbols.GetValueOrDefault(importPath);

    /// <summary>Port of <c>GetSymbolOfObject</c>: null if the object should be ignored or has no symbol.</summary>
    public SymbolInformation? GetSymbolOfObject(GoObject obj)
    {
        switch (obj)
        {
            case PkgName or Nil or Label or Builtin:
                return null;
        }

        var pkg = obj.Pkg;
        if (pkg is null || pkg.Path == "unsafe")
        {
            return null;
        }

        var path = pkg.Path;
        foreach (var combination in new[] { path, path + ".test", $"{path} [{path}.test]" })
        {
            if (_symbols.TryGetValue(combination, out var ps) && ps.Get(obj.Pos) is { } info)
            {
                return info;
            }
        }

        if (_symbols.ContainsKey(path))
        {
            var sym = composer.Compose(obj);
            if (sym.Length > 0)
            {
                return new SymbolInformation { Symbol = sym };
            }
        }

        return null;
    }

    public SymbolInformation? GetSymbolInformation(string importPath, int pos) =>
        _symbols.TryGetValue(importPath, out var ps) ? ps.Get(pos) : null;
}
