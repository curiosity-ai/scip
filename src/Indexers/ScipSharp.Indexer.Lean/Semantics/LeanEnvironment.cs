using ScipSharp.Indexing;
using ScipSharp.Lean.Kernel.Olean;
using static ScipSharp.SymbolDescriptor.Types;
using TName = ScipSharp.Lean.Kernel.Name;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>
/// The declarations of the project's dependencies, read from compiled <c>.olean</c> files with ScipSharp.Lean.Kernel's reader (managed
/// code; nothing is run). It gives the resolver what it otherwise lacks: the full names of external declarations
/// (<c>open Nat</c> then <c>succ</c> is <c>Nat.succ</c>), which of them are <c>protected</c>, <c>export</c> aliases, which
/// are types (so <c>Nat.succ</c> is <c>Nat#succ.</c> as when <c>Nat</c> itself is indexed), the package each comes from,
/// and docstrings. Only the import closure of the project's own imports is loaded, as one environment for the whole
/// project (Lean uses each file's own closure).
/// </summary>
internal sealed class LeanEnvironment
{
    public static LeanEnvironment Empty { get; } = new();

    /// <summary>A loaded dependency module.</summary>
    internal sealed record Module(string Name, string OleanPath, LeanPackage? Package);

    /// <summary>An external constant visible to the resolver.</summary>
    internal sealed class Constant(string name, Module module)
    {
        public string Name { get; } = name;

        public Module Module { get; } = module;

        public bool Protected { get; set; }

        public bool IsType { get; set; }

        /// <summary>The Lean name as the kernel reader decodes it (for docstring lookups).</summary>
        public TName? Raw { get; init; }
    }

    private readonly Dictionary<string, Constant> _constants = new(StringComparer.Ordinal);
    private readonly HashSet<string> _namespaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _aliases = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Module> _modules = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<TName, string>?> _docs = new(StringComparer.Ordinal);

    public bool IsEmpty => _modules.Count == 0;

    public int ModuleCount => _modules.Count;

    public int ConstantCount => _constants.Count;

    public Constant? Find(string name) => _constants.GetValueOrDefault(name);

    /// <summary>Whether <paramref name="name"/> exists and may be named as written (a protected name never by its last component alone).</summary>
    public bool Exists(string name, bool atomic, bool checkProtected) =>
        _constants.TryGetValue(name, out var c) && !(checkProtected && atomic && c.Protected);

    public bool IsNamespace(string name) => _namespaces.Contains(name);

    public bool IsType(string name) => _constants.TryGetValue(name, out var c) && c.IsType;

    /// <summary>The target of an <c>export</c> alias, when <paramref name="name"/> is one and its target is loaded.</summary>
    public string? Alias(string name) => _aliases.TryGetValue(name, out var t) && _constants.ContainsKey(t) ? t : null;

    public Module? FindModule(string name) => _modules.GetValueOrDefault(name);

    // ---------------------------------------------------------------- symbols

    /// <summary>
    /// The symbol of an external constant or namespace, in the scheme the indexer gives the same declaration when it
    /// indexes the dependency itself: each prefix that is a type is a type descriptor.
    /// </summary>
    public string Symbol(string name, bool isNamespace, LeanPackage? package)
    {
        var parts = Workspace.SplitName(name);
        var descriptors = new List<SymbolDescriptor>();
        for (var i = 0; i < parts.Count - 1; i++)
        {
            descriptors.Add(new SymbolDescriptor
            {
                Name = parts[i],
                Suffix = IsType(Workspace.JoinName(parts.Take(i + 1))) ? Suffix.Type : Suffix.Namespace,
            });
        }

        descriptors.Add(new SymbolDescriptor
        {
            Name = parts[^1],
            Suffix = IsType(name) ? Suffix.Type : isNamespace ? Suffix.Namespace : Suffix.Term,
        });
        return Workspace.Format(package, descriptors);
    }

    /// <summary>The package of a namespace: that of a constant it holds (the first one loaded), or none.</summary>
    public LeanPackage? NamespacePackage(string ns)
    {
        if (_constants.TryGetValue(ns, out var c))
        {
            return c.Module.Package;
        }

        return _namespacePackages.GetValueOrDefault(ns);
    }

    private readonly Dictionary<string, LeanPackage?> _namespacePackages = new(StringComparer.Ordinal);

    /// <summary>The docstring Lean stored for a constant (read on first use, one module at a time).</summary>
    public string? DocOf(Constant c)
    {
        if (c.Raw is null)
        {
            return null;
        }

        if (!_docs.TryGetValue(c.Module.OleanPath, out var docs))
        {
            docs = null;
            try
            {
                using var module = new OleanModule(c.Module.OleanPath, includePrivate: false);
                docs = [];
                foreach (var n in module.ConstantNames)
                {
                    if (module.DocStringOf(n) is { } d)
                    {
                        docs[n] = d;
                    }
                }
            }
            catch (Exception e) when (e is OleanFormatException or IOException or UnauthorizedAccessException)
            {
            }

            _docs[c.Module.OleanPath] = docs;
        }

        return docs?.GetValueOrDefault(c.Raw);
    }

    // ---------------------------------------------------------------- loading

    /// <summary>
    /// Loads the import closure of <paramref name="imports"/> from the search roots, in order (the first root holding a
    /// module wins). Modules of the project itself (<paramref name="projectModules"/>) are not loaded: its sources win.
    /// Missing or unreadable modules are reported once through <paramref name="message"/> and skipped.
    /// </summary>
    public static LeanEnvironment Load(
        IReadOnlyList<(string Root, LeanPackage? Package)> roots,
        IEnumerable<string> imports,
        IReadOnlySet<string> projectModules,
        IIndexingProgress? progress)
    {
        var env = new LeanEnvironment();
        if (roots.Count == 0)
        {
            return env;
        }

        var queue = new Queue<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var i in imports)
        {
            queue.Enqueue(i);
        }

        var missing = new List<string>();
        var types = new List<string>();
        while (queue.Count > 0)
        {
            var name = queue.Dequeue();
            if (!seen.Add(name) || projectModules.Contains(name))
            {
                continue;
            }

            var (path, package) = FindOlean(roots, name);
            if (path is null)
            {
                missing.Add(name);
                continue;
            }

            try
            {
                using var olean = new OleanModule(path, includePrivate: false);
                var module = new Module(name, path, package);
                env._modules[name] = module;
                foreach (var import in olean.Imports)
                {
                    if (Text(import.Module) is { } im)
                    {
                        queue.Enqueue(im);
                    }
                }

                foreach (var raw in olean.ConstantNames)
                {
                    if (Text(raw) is not { } full || env._constants.ContainsKey(full))
                    {
                        continue;
                    }

                    env._constants[full] = new Constant(full, module) { Raw = raw };
                    if (full.EndsWith(".rec", StringComparison.Ordinal))
                    {
                        types.Add(full[..^".rec".Length]);
                    }

                    var dot = Workspace.LastDot(full);
                    while (dot > 0)
                    {
                        var ns = full[..dot];
                        if (!env._namespaces.Add(ns))
                        {
                            break;
                        }

                        env._namespacePackages[ns] = package;
                        dot = Workspace.LastDot(ns);
                    }
                }

                foreach (var p in olean.NameEntriesOf(TName.Of("Lean", "protectedExt")))
                {
                    if (Text(p) is { } pn && env._constants.TryGetValue(pn, out var pc))
                    {
                        pc.Protected = true;
                    }
                }

                foreach (var (alias, target) in olean.NamePairEntriesOf(TName.Of("Lean", "aliasExtension")))
                {
                    if (Text(alias) is { } a && Text(target) is { } t)
                    {
                        env._aliases.TryAdd(a, t);
                    }
                }
            }
            catch (Exception e) when (e is OleanFormatException or IOException or UnauthorizedAccessException)
            {
                progress?.Message($"lean: cannot read {path}: {e.Message}");
            }
        }

        foreach (var t in types)
        {
            if (env._constants.TryGetValue(t, out var c))
            {
                c.IsType = true;
            }
        }

        if (missing.Count > 0)
        {
            progress?.Message($"lean: {missing.Count} imported module(s) have no .olean in the search path (e.g. {string.Join(", ", missing.Take(3))}); their names stay unresolved");
        }

        return env;
    }

    private static (string? Path, LeanPackage? Package) FindOlean(IReadOnlyList<(string Root, LeanPackage? Package)> roots, string module)
    {
        var rel = Path.Combine([.. Workspace.SplitName(module)]) + ".olean";
        foreach (var (root, package) in roots)
        {
            var p = Path.Combine(root, rel);
            if (File.Exists(p))
            {
                return (p, package);
            }
        }

        return (null, null);
    }

    /// <summary>
    /// A Lean name in the indexer's spelling (components joined with dots, «escaped» where needed), or null for names
    /// no source can write: numeric components (private and generated names) and components starting with <c>_</c>.
    /// </summary>
    private static string? Text(TName name)
    {
        var parts = new List<string>();
        for (var n = name; !n.IsAnonymous; n = n.Prefix)
        {
            if (n.LastString is not { } s || s.Length == 0 || s[0] == '_')
            {
                return null;
            }

            parts.Add(s);
        }

        if (parts.Count == 0)
        {
            return null;
        }

        parts.Reverse();
        return Workspace.JoinName(parts);
    }
}
