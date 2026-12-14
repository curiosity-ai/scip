using ScipSharp.Indexer.Lean.Syntax;

namespace ScipSharp.Indexer.Lean.Semantics;

/// <summary>Name resolution, following <c>Lean.ResolveName.resolveGlobalName</c> over the project's own declarations.</summary>
internal sealed partial class FileAnalyzer
{
    /// <summary>A scope frame: the file root, a <c>namespace</c> component, a <c>section</c>, <c>mutual</c>, or a temporary
    /// <c>open … in</c> frame.</summary>
    private sealed class Frame
    {
        public required string Kind { get; init; }

        /// <summary>The component name of a namespace frame / the label of a section, as written.</summary>
        public string? Label { get; init; }

        public required string Namespace { get; init; }

        public List<OpenDecl> Opens { get; } = [];

        public Dictionary<string, LocalVar> Variables { get; } = new(StringComparer.Ordinal);

        public bool? AutoImplicit { get; set; }
    }

    /// <summary>Outcome of resolving a name.</summary>
    private readonly record struct Resolution(Decl? Decl, string? External, int Consumed);

    private readonly List<Frame> _frames = [];

    private string CurrentNamespace => _frames[^1].Namespace;

    private bool AutoImplicit
    {
        get
        {
            for (var i = _frames.Count - 1; i >= 0; i--)
            {
                if (_frames[i].AutoImplicit is { } b)
                {
                    return b;
                }
            }

            return _file.Package.AutoImplicit;
        }
    }

    private static IEnumerable<string> NamespacePrefixes(string ns)
    {
        while (ns.Length > 0)
        {
            yield return ns;
            var dot = Workspace.LastDot(ns);
            ns = dot < 0 ? "" : ns[..dot];
        }
    }

    private static string Join(string ns, string id) => ns.Length == 0 ? id : ns + "." + id;

    private IEnumerable<OpenDecl> Opens()
    {
        for (var i = _frames.Count - 1; i >= 0; i--)
        {
            foreach (var o in _frames[i].Opens)
            {
                yield return o;
            }
        }
    }

    private Decl? Exists(string name, bool atomic, bool checkProtected)
    {
        var d = _ws.Find(name, _file.Module);
        if (d is not null && checkProtected && atomic && d.Protected)
        {
            return null;
        }

        return d;
    }

    private Decl? Alias(string name) =>
        _ws.Aliases.TryGetValue(name, out var target) ? _ws.Find(target, _file.Module) : null;

    /// <summary>A dependency's declaration (from its <c>.olean</c>) named <paramref name="name"/>, if it may be named so.</summary>
    private string? EnvExists(string name, bool atomic, bool checkProtected) =>
        _ws.Env.Exists(name, atomic, checkProtected) ? name : null;

    /// <summary>The dependency declaration an alias names: a project <c>export</c> of it, or one of the dependencies' own.</summary>
    private string? EnvAlias(string name)
    {
        if (_ws.Aliases.TryGetValue(name, out var target) && _ws.Env.Find(target) is not null)
        {
            return target;
        }

        return _ws.Env.Alias(name);
    }

    /// <summary>A namespace of the project or of a dependency (a type is a namespace too).</summary>
    private bool IsKnownNamespace(string name) => _ws.Namespaces.Contains(name) || _ws.Env.IsNamespace(name) || _ws.Env.IsType(name);

    /// <summary>Resolves <paramref name="parts"/>[0..n] as a global name, trying the longest prefix first; the rest are projections.</summary>
    private Resolution ResolveGlobal(List<string> parts)
    {
        var root = parts[0] == "_root_";
        for (var n = parts.Count; n >= (root ? 2 : 1); n--)
        {
            var id = Workspace.JoinName(parts.Skip(root ? 1 : 0).Take(n - (root ? 1 : 0)));
            var atomic = n == 1;
            if (root)
            {
                if (Exists(id, false, false) is { } exact)
                {
                    return new Resolution(exact, null, n);
                }

                if (EnvExists(id, false, false) is { } envExact)
                {
                    return new Resolution(null, envExact, n);
                }

                continue;
            }

            // surrounding namespaces, innermost first
            foreach (var ns in NamespacePrefixes(CurrentNamespace))
            {
                var candidate = Join(ns, id);
                if (Exists(candidate, atomic, checkProtected: true) is { } d)
                {
                    return new Resolution(d, null, n);
                }

                if (Alias(candidate) is { } a && !(atomic && a.Protected))
                {
                    return new Resolution(a, null, n);
                }

                if (EnvExists(candidate, atomic, checkProtected: true) is { } e)
                {
                    return new Resolution(null, e, n);
                }

                if (EnvAlias(candidate) is { } ea)
                {
                    return new Resolution(null, ea, n);
                }
            }

            if (Exists(id, atomic, checkProtected: false) is { } plain)
            {
                return new Resolution(plain, null, n);
            }

            if (EnvExists(id, atomic, checkProtected: false) is { } envPlain)
            {
                return new Resolution(null, envPlain, n);
            }

            foreach (var open in Opens())
            {
                if (open.IsExplicit)
                {
                    if (open.OpenedId == id)
                    {
                        return _ws.Find(open.Target!, _file.Module) is { } t ? new Resolution(t, null, n) : new Resolution(null, open.Target, n);
                    }

                    if (id.StartsWith(open.OpenedId + ".", StringComparison.Ordinal))
                    {
                        var longer = open.Target + id[open.OpenedId!.Length..];
                        if (_ws.Find(longer, _file.Module) is { } t2)
                        {
                            return new Resolution(t2, null, n);
                        }

                        if (EnvExists(longer, false, false) is { } e2)
                        {
                            return new Resolution(null, e2, n);
                        }
                    }

                    continue;
                }

                if (open.Hiding?.Contains(id) == true)
                {
                    continue;
                }

                if (Exists(Join(open.Namespace, id), atomic, checkProtected: true) is { } od)
                {
                    return new Resolution(od, null, n);
                }

                if (EnvExists(Join(open.Namespace, id), atomic, checkProtected: true) is { } oe)
                {
                    return new Resolution(null, oe, n);
                }
            }

            if (Alias(id) is { } alias && !(atomic && alias.Protected))
            {
                return new Resolution(alias, null, n);
            }

            if (EnvAlias(id) is { } envAlias)
            {
                return new Resolution(null, envAlias, n);
            }
        }

        return default;
    }

    /// <summary>Resolves a namespace name as <c>open</c>/<c>export</c> do; null when it is neither a project namespace nor a dependency's.</summary>
    private string? ResolveNamespace(string id)
    {
        foreach (var ns in NamespacePrefixes(CurrentNamespace))
        {
            if (IsKnownNamespace(Join(ns, id)))
            {
                return Join(ns, id);
            }
        }

        if (IsKnownNamespace(id))
        {
            return id;
        }

        foreach (var open in Opens())
        {
            if (!open.IsExplicit && IsKnownNamespace(Join(open.Namespace, id)))
            {
                return Join(open.Namespace, id);
            }
        }

        return null;
    }

    /// <summary>The namespace candidates of an <c>open</c>ed / <c>export</c>ed name, for pass 1 when namespaces are not all known.</summary>
    private List<string> NamespaceCandidates(string id)
    {
        var list = NamespacePrefixes(CurrentNamespace).Select(ns => Join(ns, id)).ToList();
        list.Add(id);
        return list;
    }

    /// <summary>Strict auto-bound implicit names: one character followed by digits, subscripts, '_' or '\''.</summary>
    private static bool IsStrictAutoBoundName(string s)
    {
        if (s.Length == 0 || s == "_")
        {
            return false;
        }

        var first = char.IsSurrogatePair(s, 0) ? 2 : 1;
        for (var i = first; i < s.Length; i++)
        {
            var c = s[i];
            if (!(char.IsAsciiDigit(c) || c == '_' || c == '\'' || Lexer.IsSubScriptAlnum(c)))
            {
                return false;
            }
        }

        return true;
    }
}
