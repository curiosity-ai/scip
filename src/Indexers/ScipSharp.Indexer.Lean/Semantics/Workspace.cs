using static ScipSharp.SymbolDescriptor.Types;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>
/// Every declaration, namespace, alias and notation of the project, collected before anything is resolved, and the
/// symbol scheme: <c>scip-lean lake &lt;package&gt; &lt;version&gt; &lt;descriptors&gt;</c>. A Lean name <c>A.B.c</c> becomes
/// <c>A/B/c.</c>; a prefix that is one of the project's own types (structure, class, inductive) is a type descriptor
/// (<c>S#field.</c>), and the declaration itself is a type (<c>#</c>), a notation/macro (<c>!</c>) or a term (<c>.</c>).
/// Private declarations are named under their module (<c>`A/B.lean`/foo.</c>), since another file may declare the same
/// private name. Names that do not resolve in the project are external, with an empty package.
/// </summary>
internal sealed class Workspace
{
    public const string Scheme = "scip-lean";

    /// <summary>Public (non-private) declarations by full name.</summary>
    public Dictionary<string, Decl> Decls { get; } = new(StringComparer.Ordinal);

    /// <summary>Private declarations by module, then full name.</summary>
    public Dictionary<string, Dictionary<string, Decl>> Privates { get; } = new(StringComparer.Ordinal);

    /// <summary>Project namespaces (declared with <c>namespace</c>, or prefixes of declaration names).</summary>
    public HashSet<string> Namespaces { get; } = new(StringComparer.Ordinal);

    /// <summary>Aliases created by <c>export</c>: alias full name → target full name.</summary>
    public Dictionary<string, string> Aliases { get; } = new(StringComparer.Ordinal);

    /// <summary>Notation atoms → the notation that declares them (only atoms declared by exactly one notation).</summary>
    public Dictionary<string, Decl> NotationAtoms { get; } = new(StringComparer.Ordinal);

    public HashSet<string> AmbiguousAtoms { get; } = new(StringComparer.Ordinal);

    /// <summary>Module name → file.</summary>
    public Dictionary<string, LeanFile> Modules { get; } = new(StringComparer.Ordinal);

    public List<Decl> All { get; } = [];

    /// <summary>Declarations of the dependencies, from their <c>.olean</c> files (empty when none were found or loading is off).</summary>
    public LeanEnvironment Env { get; set; } = LeanEnvironment.Empty;

    public void Add(Decl d)
    {
        All.Add(d);
        if (d.Private)
        {
            if (!Privates.TryGetValue(d.File.Module, out var map))
            {
                Privates[d.File.Module] = map = new Dictionary<string, Decl>(StringComparer.Ordinal);
            }

            map.TryAdd(d.FullName, d);
        }
        else
        {
            Decls.TryAdd(d.FullName, d);
        }

        var dot = LastDot(d.FullName);
        while (dot > 0)
        {
            Namespaces.Add(d.FullName[..dot]);
            dot = LastDot(d.FullName[..dot]);
        }
    }

    public void AddAtom(string atom, Decl notation)
    {
        if (AmbiguousAtoms.Contains(atom))
        {
            return;
        }

        if (NotationAtoms.TryGetValue(atom, out var other) && other != notation)
        {
            NotationAtoms.Remove(atom);
            AmbiguousAtoms.Add(atom);
            return;
        }

        NotationAtoms[atom] = notation;
    }

    /// <summary>The project declaration named <paramref name="name"/>, as seen from <paramref name="module"/>.</summary>
    public Decl? Find(string name, string module)
    {
        if (Decls.TryGetValue(name, out var d))
        {
            return d;
        }

        return Privates.TryGetValue(module, out var map) && map.TryGetValue(name, out d) ? d : null;
    }

    public bool IsType(string name) => Decls.TryGetValue(name, out var d) && d.IsType;

    /// <summary>Index of the dot separating the last name component (escaped components may contain dots).</summary>
    public static int LastDot(string name)
    {
        for (var i = name.Length - 1; i >= 0; i--)
        {
            if (name[i] == '»')
            {
                i = name.LastIndexOf('«', i);
                if (i < 0)
                {
                    return -1;
                }

                continue;
            }

            if (name[i] == '.')
            {
                return i;
            }
        }

        return -1;
    }

    public static List<string> SplitName(string name)
    {
        var parts = new List<string>();
        var start = 0;
        for (var i = 0; i < name.Length; i++)
        {
            if (name[i] == '«')
            {
                var close = name.IndexOf('»', i);
                i = close < 0 ? name.Length - 1 : close;
                continue;
            }

            if (name[i] == '.')
            {
                parts.Add(Unescape(name[start..i]));
                start = i + 1;
            }
        }

        parts.Add(Unescape(name[start..]));
        return parts;
    }

    private static string Unescape(string part) => part.Length >= 2 && part[0] == '«' && part[^1] == '»' ? part[1..^1] : part;

    /// <summary>Joins name components, escaping those that are not plain identifiers with «».</summary>
    public static string JoinName(IEnumerable<string> parts) => string.Join('.', parts.Select(Escape));

    public static string Escape(string part)
    {
        if (part.Length > 0 && Syntax.Lexer.IsIdFirst(char.ConvertToUtf32(part, 0)) && !part.Contains('.', StringComparison.Ordinal)
            && !Syntax.Lexer.Keywords.Contains(part))
        {
            var ok = true;
            for (var i = 0; i < part.Length; i += char.IsSurrogatePair(part, i) ? 2 : 1)
            {
                if (!Syntax.Lexer.IsIdRest(char.ConvertToUtf32(part, i)))
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
            {
                return part;
            }
        }

        return "«" + part + "»";
    }

    // ---- symbols ----

    public static string ModuleDescriptorName(string module) => string.Join('/', SplitName(module)) + ".lean";

    public string SymbolOf(Decl d)
    {
        if (d.Symbol is not null)
        {
            return d.Symbol;
        }

        var descriptors = new List<SymbolDescriptor>();
        if (d.Private)
        {
            descriptors.Add(Desc(ModuleDescriptorName(d.File.Module), Suffix.Namespace));
        }

        var parts = SplitName(d.FullName);
        AddPrefix(descriptors, parts, parts.Count - 1);
        descriptors.Add(Desc(parts[^1], d.IsType ? Suffix.Type : d.IsNotation ? Suffix.Macro : Suffix.Term));
        d.Symbol = Format(d.File.Package, descriptors);
        return d.Symbol;
    }

    /// <summary>The symbol of a project namespace; a namespace that is also a project type is that type.</summary>
    public string NamespaceSymbol(string ns, LeanPackage package)
    {
        if (Decls.TryGetValue(ns, out var d) && d.IsType)
        {
            return SymbolOf(d);
        }

        var parts = SplitName(ns);
        var descriptors = new List<SymbolDescriptor>();
        AddPrefix(descriptors, parts, parts.Count - 1);
        descriptors.Add(Desc(parts[^1], Suffix.Namespace));
        return Format(package, descriptors);
    }

    /// <summary>
    /// The symbol of a name that is not the project's: a dependency's declaration or namespace found in <see cref="Env"/>
    /// (full name, its package, type prefixes as <c>#</c>), else the name as written with an empty package.
    /// </summary>
    public string ExternalSymbolOf(string name, bool isNamespace = false)
    {
        if (Env.Find(name) is { } c)
        {
            return Env.Symbol(name, isNamespace: false, c.Module.Package);
        }

        if (isNamespace && Env.IsNamespace(name))
        {
            return Env.Symbol(name, isNamespace: true, Env.NamespacePackage(name));
        }

        return ExternalSymbol(name, isNamespace);
    }

    public static string ExternalSymbol(string name, bool isNamespace = false)
    {
        var parts = SplitName(name);
        var descriptors = new List<SymbolDescriptor>();
        for (var i = 0; i < parts.Count - 1; i++)
        {
            descriptors.Add(Desc(parts[i], Suffix.Namespace));
        }

        descriptors.Add(Desc(parts[^1], isNamespace ? Suffix.Namespace : Suffix.Term));
        return Format(null, descriptors);
    }

    public static string ModuleSymbol(string module, LeanPackage? package) =>
        Format(package, [Desc(ModuleDescriptorName(module), Suffix.Namespace)]);

    private void AddPrefix(List<SymbolDescriptor> descriptors, List<string> parts, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var prefix = JoinName(parts.Take(i + 1));
            descriptors.Add(Desc(parts[i], IsType(prefix) || Env.IsType(prefix) ? Suffix.Type : Suffix.Namespace));
        }
    }

    private static SymbolDescriptor Desc(string name, Suffix suffix) => new() { Name = name, Suffix = suffix };

    internal static string Format(LeanPackage? package, List<SymbolDescriptor> descriptors)
    {
        var symbol = new Symbol
        {
            Scheme = Scheme,
            Package = package is null
                ? new Package { Manager = "", Name = "", Version = "" }
                : new Package { Manager = package.Manager, Name = package.Name, Version = package.Version },
        };
        symbol.Descriptors.AddRange(descriptors);
        return SymbolFormatter.Verbose.Format(symbol);
    }
}
