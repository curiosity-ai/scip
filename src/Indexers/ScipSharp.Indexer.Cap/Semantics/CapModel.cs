using System.Text;
using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>Per-file name context: the namespace and the aliases introduced by <c>using</c>.</summary>
internal sealed class FileContext
{
    public string? Namespace { get; set; }

    /// <summary>alias → fully qualified name.</summary>
    public Dictionary<string, string> Aliases { get; } = new(StringComparer.Ordinal);

    /// <summary>Prefixes imported with <c>using { a.b.* }</c>.</summary>
    public List<string> Wildcards { get; } = [];
}

/// <summary>One resolved part of a name: its span and the symbol it refers to.</summary>
internal readonly record struct ResolvedPart(TextSpan Span, string Symbol, object? Target);

/// <summary>
/// The whole CDS model of a project (all loaded files, including dependencies): definitions by fully qualified name,
/// namespaces, per-file aliases, members, and the resolver. Built in two passes: <see cref="Build"/> registers every
/// definition and applies <c>extend</c>s; references are resolved lazily afterwards (<see cref="ResolveName"/>,
/// <see cref="MembersOf(Def)"/>, path resolution) with memoization and cycle/depth guards.
/// </summary>
internal sealed partial class CapModel
{
    public const string Scheme = "scip-cap";
    public const string Manager = "npm";

    private readonly Dictionary<ModelFile, FileContext> _contexts = [];
    private readonly Dictionary<string, PackageInfo> _namespaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<PackageInfo>> _namespacePackages = new(StringComparer.Ordinal);
    private readonly ModelLoader _loader;
    private readonly Action<string>? _warn;

    public CapModel(ModelLoader loader, Action<string>? warn)
    {
        _loader = loader;
        _warn = warn;
    }

    public Dictionary<string, Def> Defs { get; } = new(StringComparer.Ordinal);

    public Dictionary<DefinitionStatement, Def> DefBySyntax { get; } = [];

    public Dictionary<ElementDecl, Member> MemberByDecl { get; } = [];

    public Dictionary<ActionDecl, Member> ActionByDecl { get; } = [];

    public Dictionary<EnumValue, Member> EnumByDecl { get; } = [];

    public Dictionary<Column, Member> ColumnMembers { get; } = [];

    /// <summary>Columns that re-export a source element unchanged (no new symbol).</summary>
    public HashSet<Column> ReusedColumns { get; } = [];

    public IReadOnlyCollection<ModelFile> Files => _loader.Files;

    public FileContext ContextOf(ModelFile file) => _contexts.TryGetValue(file, out var c) ? c : new FileContext();

    public bool IsNamespace(string fullName) => _namespaces.ContainsKey(fullName);

    public PackageInfo? NamespacePackage(string fullName) => _namespaces.GetValueOrDefault(fullName);

    // ---------------------------------------------------------------------------------------------------------
    // Pass 1: registration
    // ---------------------------------------------------------------------------------------------------------

    public void Build()
    {
        foreach (var file in _loader.Files)
        {
            _contexts[file] = CreateContext(file);
        }

        if (_loader.BuiltinTypesFile is { } builtins)
        {
            RegisterBuiltins(builtins);
        }

        foreach (var file in _loader.Files)
        {
            RegisterStatements(file, file.Syntax.Statements, parent: null, prefix: ContextOf(file).Namespace);
        }

        // Definitions inside `extend service S { … }` need S resolved first.
        foreach (var file in _loader.Files)
        {
            RegisterExtensionDefinitions(file, file.Syntax.Statements, null, 0);
        }

        foreach (var def in Defs.Values.ToList())
        {
            AssignSymbols(def);
        }

        RegisterPhantoms();
        ApplyExtensions();
        CollectDefAnnotations();
        GenerateTexts();
        AutoExpose();
        GenerateDraftElements();
    }

    /// <summary>
    /// Does <paramref name="def"/> (or an aspect it includes, at any depth) declare a <c>localized</c> element? Walks the
    /// include graph once with a visited set: following every path of `aspect X : Y, Z; aspect Y : X, Z; …` was exponential.
    /// <paramref name="known"/> holds finished answers: a false one covers everything its definition reaches.
    /// </summary>
    private bool HasLocalized(Def def, Dictionary<Def, bool> known)
    {
        if (known.TryGetValue(def, out var answer))
        {
            return answer;
        }

        HashSet<Def> visited = [];
        Stack<Def> pending = new([def]);
        var found = false;
        while (!found && pending.TryPop(out var d))
        {
            if (!visited.Add(d))
            {
                continue;
            }

            if (known.TryGetValue(d, out var reached))
            {
                found = reached;
                continue;
            }

            if (d.OwnElements.Any(m => m.Decl?.IsLocalized == true))
            {
                found = true;
                continue;
            }

            foreach (var (name, scope) in (d.Syntax?.Includes.Select(n => (n, d.Scope)) ?? []).Concat(d.Includes))
            {
                if (ResolveDefOnly(name, scope) is { } include)
                {
                    pending.Push(include);
                }
            }
        }

        known[def] = found;
        return found;
    }

    /// <summary>
    /// For each entity with localized elements CAP generates <c>E.texts</c> (keys, <c>locale</c> and the localized
    /// elements) and the associations <c>E:texts</c> and <c>E:localized</c>.
    /// </summary>
    private void GenerateTexts()
    {
        var fioriDraft = FioriDraftEnabled();
        Dictionary<Def, bool> localized = [];
        foreach (var def in Defs.Values.Where(d => d.Kind == DefinitionKind.Entity && d.Syntax is not null && d.Query is null && !d.IsPhantom).ToList())
        {
            if (!HasLocalized(def, localized) || Defs.ContainsKey(def.FullName + ".texts"))
            {
                continue;
            }

            var texts = new Def(def.FullName + ".texts", DefinitionKind.Entity, def.File, null, def.Parent) { TextsOf = def };
            texts.Symbol = DefSymbol(texts);
            Defs[texts.FullName] = texts;
            var locale = new Member("locale", MemberKind.Element, texts, null, def.File, def.Scope);
            locale.Symbol = MemberSymbol(texts.Symbol, locale);
            texts.OwnElements.Add(locale);
            var textsAssociation = new Member("texts", MemberKind.Element, def, null, def.File, def.Scope) { GeneratedTarget = texts };
            textsAssociation.Symbol = MemberSymbol(def.Symbol, textsAssociation);
            var localizedAssociation = new Member("localized", MemberKind.Element, def, null, def.File, def.Scope) { GeneratedTarget = texts };
            localizedAssociation.Symbol = MemberSymbol(def.Symbol, localizedAssociation);
            def.OwnElements.Add(textsAssociation);
            def.OwnElements.Add(localizedAssociation);
            def.Generated.AddRange([texts, locale, textsAssociation, localizedAssociation]);
            if (fioriDraft.Contains(def))
            {
                // Draft-enabled localized data: the texts entity gets a generated UUID key `ID_texts`.
                var idTexts = new Member("ID_texts", MemberKind.Element, texts, null, def.File, def.Scope) { GeneratedDoc = "Generated key of the texts entity of a `@fiori.draft.enabled` entity." };
                idTexts.Symbol = MemberSymbol(texts.Symbol, idTexts);
                texts.OwnElements.Insert(0, idTexts);
                def.Generated.Add(idTexts);
            }
        }

        ClearMemberCaches();
    }

    /// <summary>
    /// CAP exposes the composition targets of an exposed entity (and targets annotated <c>@cds.autoexpose</c>) in the
    /// service automatically, as <c>Service.TargetName</c>.
    /// </summary>
    private void AutoExpose()
    {
        var autoexpose = new HashSet<Def>();
        foreach (var file in _loader.Files)
        {
            foreach (var (statement, scope) in AllStatements(file, file.Syntax.Statements, null, 0))
            {
                if (statement is AnnotateStatement a && a.Annotations.Any(IsAutoExpose) && ResolveDefOnly(a.Target, scope) is { } target)
                {
                    autoexpose.Add(target);
                }
            }
        }

        bool IsAutoExposed(Def d) =>
            autoexpose.Contains(d) || (d.Syntax?.Annotations.Any(IsAutoExpose) ?? false)
            || (d.Syntax?.Includes.Any(i => ResolveDefOnly(i, d.Scope) is { } inc && (inc.Syntax?.Annotations.Any(IsAutoExpose) ?? false)) ?? false);

        foreach (var service in Defs.Values.Where(d => d.Kind == DefinitionKind.Service && !d.IsPhantom).ToList())
        {
            var queue = new Queue<Def>(ChildrenOf(service).Where(d => d.Kind == DefinitionKind.Entity));
            var seen = new HashSet<Def>(queue);
            while (queue.Count > 0 && seen.Count < 10_000)
            {
                var entity = queue.Dequeue();
                foreach (var m in MembersOf(entity))
                {
                    if (m.Type is not (AssociationType or NamedType) || NavigateTarget(m) is not Def target || target.Kind != DefinitionKind.Entity)
                    {
                        continue;
                    }

                    var isComposition = m.Type is AssociationType { IsComposition: true };
                    if (!isComposition && !IsAutoExposed(target))
                    {
                        continue;
                    }

                    var name = service.FullName + "." + target.Name;
                    if (!Defs.TryGetValue(name, out var exposed))
                    {
                        exposed = new Def(name, DefinitionKind.Entity, service.File, null, service) { ExposedFrom = target };
                        exposed.Symbol = DefSymbol(exposed);
                        Defs[name] = exposed;
                        service.AutoExposed.Add(exposed);
                    }

                    if (seen.Add(exposed))
                    {
                        queue.Enqueue(exposed);
                    }
                }
            }
        }

        _children = null;
    }

    private ILookup<Def, Def>? _children;

    /// <summary>The definitions nested in a service or context (snapshot taken on first use).</summary>
    public IEnumerable<Def> ChildrenOf(Def parent)
    {
        _children ??= Defs.Values.Where(d => d.Parent is not null).ToLookup(d => d.Parent!);
        return _children[parent];
    }

    private static bool IsAutoExpose(Annotation a) =>
        a.NameText == "cds.autoexpose" && a.Value is null or LiteralValue { Text: "true" };

    /// <summary>Every statement of a file with its lexical scope (descending into services, contexts and extends).</summary>
    public IEnumerable<(Statement Statement, Scope Scope)> AllStatements(ModelFile file, List<Statement> statements, Def? enclosing, int depth)
    {
        if (depth > 50)
        {
            yield break;
        }

        foreach (var s in statements)
        {
            yield return (s, new Scope(file, enclosing));
            if (s is DefinitionStatement { Body: { } body } d && DefBySyntax.TryGetValue(d, out var def))
            {
                foreach (var nested in AllStatements(file, body, def, depth + 1))
                {
                    yield return nested;
                }
            }
            else if (s is ExtendStatement { Definitions.Count: > 0 } x)
            {
                foreach (var nested in AllStatements(file, x.Definitions, ResolveDefOnly(x.Target, new Scope(file, enclosing)), depth + 1))
                {
                    yield return nested;
                }
            }
        }
    }

    private static FileContext CreateContext(ModelFile file)
    {
        var ctx = new FileContext { Namespace = file.Syntax.Namespace?.Name.Text };
        foreach (var u in file.Syntax.Usings)
        {
            foreach (var item in u.Items)
            {
                if (item.Wildcard)
                {
                    ctx.Wildcards.Add(item.Name.Text);
                }
                else
                {
                    ctx.Aliases[item.Alias?.Text ?? item.Name.Last.Text] = item.Name.Text;
                }
            }
        }

        return ctx;
    }

    private void RegisterBuiltins(ModelFile file)
    {
        void Add(string name)
        {
            var def = new Def(name, DefinitionKind.Type, file, null, null);
            Defs.TryAdd(name, def);
        }

        foreach (var t in BuiltIns.Types.Keys)
        {
            Add("cds." + t);
        }

        foreach (var t in BuiltIns.HanaTypes)
        {
            Add("cds.hana." + t);
        }

        AddNamespace("cds", file.Package);
        AddNamespace("cds.hana", file.Package);
    }

    private void AddNamespace(string fullName, PackageInfo package)
    {
        var name = fullName;
        while (name.Length > 0)
        {
            _namespaces.TryAdd(name, package);
            if (!_namespacePackages.TryGetValue(name, out var set))
            {
                _namespacePackages[name] = set = [];
            }

            set.Add(package);
            var dot = name.LastIndexOf('.');
            name = dot < 0 ? "" : name[..dot];
        }
    }

    private static string Qualify(string? prefix, string name) => string.IsNullOrEmpty(prefix) ? name : prefix + "." + name;

    private void RegisterStatements(ModelFile file, List<Statement> statements, Def? parent, string? prefix)
    {
        foreach (var statement in statements)
        {
            switch (statement)
            {
                case NamespaceStatement ns:
                    AddNamespace(ns.Name.Text, file.Package);
                    break;
                case DefinitionStatement d:
                    RegisterDefinition(file, d, parent, Qualify(prefix, d.Name.Text));
                    break;
            }
        }
    }

    private void RegisterDefinition(ModelFile file, DefinitionStatement d, Def? parent, string fullName)
    {
        var def = new Def(fullName, d.Kind, file, d, parent);
        DefBySyntax[d] = def;
        if (!Defs.TryAdd(fullName, def))
        {
            // A duplicate definition keeps the symbol of the first one; it is still indexed.
            def = Defs[fullName];
            DefBySyntax[d] = def;
            if (def.Syntax == d)
            {
                return;
            }
        }

        var dot = fullName.LastIndexOf('.');
        if (dot > 0)
        {
            AddNamespace(fullName[..dot], file.Package);
        }

        if (d.Body is { } body)
        {
            RegisterStatements(file, body, DefBySyntax[d], DefBySyntax[d].FullName);
        }
    }

    private void RegisterExtensionDefinitions(ModelFile file, List<Statement> statements, Def? enclosing, int depth)
    {
        if (depth > 50)
        {
            return;
        }

        foreach (var statement in statements)
        {
            if (statement is ExtendStatement { Definitions.Count: > 0 } ext)
            {
                var target = ResolveDefOnly(ext.Target, new Scope(file, enclosing));
                var prefix = target?.FullName ?? Qualify(ContextOf(file).Namespace, ext.Target.Text);
                foreach (var d in ext.Definitions.OfType<DefinitionStatement>())
                {
                    if (!DefBySyntax.ContainsKey(d))
                    {
                        RegisterDefinition(file, d, target, Qualify(prefix, d.Name.Text));
                        if (DefBySyntax.TryGetValue(d, out var created) && string.IsNullOrEmpty(created.Symbol))
                        {
                            AssignSymbols(created);
                        }
                    }
                }

                RegisterExtensionDefinitions(file, ext.Definitions, target, depth + 1);
            }
            else if (statement is DefinitionStatement { Body: { } body } d && DefBySyntax.TryGetValue(d, out var def))
            {
                RegisterExtensionDefinitions(file, body, def, depth + 1);
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Symbols
    // ---------------------------------------------------------------------------------------------------------

    public static string Escape(string name)
    {
        if (name.Length == 0)
        {
            return "_";
        }

        foreach (var c in name)
        {
            if (!(c is '_' or '+' or '-' or '$' || char.IsAsciiLetterOrDigit(c)))
            {
                return "`" + name.Replace("`", "``", StringComparison.Ordinal) + "`";
            }
        }

        return name;
    }

    private static string EscapePackagePart(string value) => value.Length == 0 ? "." : value.Replace(" ", "  ", StringComparison.Ordinal);

    public static string PackagePrefix(PackageInfo package) =>
        $"{Scheme} {Manager} {EscapePackagePart(package.Name)} {EscapePackagePart(package.Version)} ";

    /// <summary>The descriptors for the prefixes of <paramref name="fullName"/> (namespaces, or types for entity prefixes).</summary>
    private string PrefixDescriptors(string fullName)
    {
        var segments = fullName.Split('.');
        var b = new StringBuilder();
        var prefix = "";
        for (var i = 0; i < segments.Length - 1; i++)
        {
            prefix = i == 0 ? segments[0] : prefix + "." + segments[i];
            var isType = Defs.TryGetValue(prefix, out var d) && !d.IsNamespaceLike;
            b.Append(Escape(segments[i])).Append(isType ? '#' : '/');
        }

        return b.ToString();
    }

    public string NamespaceSymbol(string fullName, PackageInfo package) =>
        PackagePrefix(package) + PrefixDescriptors(fullName) + Escape(fullName[(fullName.LastIndexOf('.') + 1)..]) + "/";

    private string DefSymbol(Def def)
    {
        var last = Escape(def.Name);
        var suffix = def.Kind switch
        {
            DefinitionKind.Service or DefinitionKind.Context => last + "/",
            DefinitionKind.Action or DefinitionKind.Function => last + "().",
            _ => last + "#",
        };
        return PackagePrefix(def.File.Package) + PrefixDescriptors(def.FullName) + suffix;
    }

    public static string MemberSymbol(string ownerSymbol, Member m) => m.Kind switch
    {
        MemberKind.Action or MemberKind.Function => ownerSymbol + Escape(m.Name) + "().",
        MemberKind.Parameter => ownerSymbol + "(" + Escape(m.Name) + ")",
        _ => ownerSymbol + Escape(m.Name) + ".",
    };

    /// <summary>Assigns symbols to a definition and creates its declared members.</summary>
    private void AssignSymbols(Def def)
    {
        if (def.Symbol.Length > 0)
        {
            return;
        }

        def.Symbol = DefSymbol(def);
        if (def.Syntax is not { } d || DefBySyntax.GetValueOrDefault(d) != def)
        {
            return;
        }

        CreateMembers(def, d, def.File);
    }

    private void CreateMembers(Def def, DefinitionStatement d, ModelFile file)
    {
        var scope = def.Scope;
        foreach (var p in d.Parameters)
        {
            def.Parameters.Add(CreateElement(def, null, def.Symbol, p, file, scope, MemberKind.Parameter));
        }

        if (d.Elements is { } elements)
        {
            foreach (var e in elements)
            {
                def.OwnElements.Add(CreateElement(def, null, def.Symbol, e, file, scope, MemberKind.Element));
            }
        }

        if (d.Enum is { } values)
        {
            foreach (var v in values)
            {
                def.EnumValues.Add(CreateEnumValue(def, null, def.Symbol, v, file, scope));
            }
        }

        if (d.Type is StructType st)
        {
            foreach (var e in st.Elements)
            {
                def.OwnElements.Add(CreateElement(def, null, def.Symbol, e, file, scope, MemberKind.Element));
            }
        }

        foreach (var a in d.Actions)
        {
            def.Actions.Add(CreateAction(def, a, file, scope));
        }

        if (d.Action is { } action)
        {
            foreach (var p in action.Parameters)
            {
                def.Parameters.Add(CreateElement(def, null, def.Symbol, p, file, scope, MemberKind.Parameter));
            }

            if (action.Returns is { } returns && InlineStructure(returns) is { } inline)
            {
                foreach (var e in inline)
                {
                    def.ReturnElements.Add(CreateElement(def, null, def.Symbol, e, file, scope, MemberKind.Element));
                }
            }
        }
    }

    private static List<ElementDecl>? InlineStructure(TypeExpr type) => type switch
    {
        StructType s => s.Elements,
        ArrayType { Item: StructType s } => s.Elements,
        _ => null,
    };

    public Member CreateElement(Def owner, Member? parent, string parentSymbol, ElementDecl e, ModelFile file, Scope scope, MemberKind kind, int depth = 0)
    {
        var m = new Member(e.Name.Text, kind, owner, parent, file, scope) { Decl = e };
        m.Symbol = MemberSymbol(parentSymbol, m);
        MemberByDecl.TryAdd(e, m);
        if (depth < 100 && e.StructElements is { } children)
        {
            foreach (var c in children)
            {
                m.Children.Add(CreateElement(owner, m, m.Symbol, c, file, scope, MemberKind.Element, depth + 1));
            }

            if (e.Type is AssociationType { IsComposition: true, InlineTarget: not null } && parent is null)
            {
                // A composition of an anonymous aspect gets a generated backlink `up_` to its parent.
                var up = new Member("up_", MemberKind.Element, owner, m, file, scope) { GeneratedTarget = owner };
                up.Symbol = MemberSymbol(m.Symbol, up);
                m.Children.Add(up);
                m.Generated.Add(up);
            }
        }

        if (e.Enum is { } values)
        {
            foreach (var v in values)
            {
                CreateEnumValue(owner, m, m.Symbol, v, file, scope);
            }
        }

        return m;
    }

    private Member CreateEnumValue(Def owner, Member? parent, string parentSymbol, EnumValue v, ModelFile file, Scope scope)
    {
        var m = new Member(v.Name.Text, MemberKind.EnumValue, owner, parent, file, scope) { EnumDecl = v };
        m.Symbol = MemberSymbol(parentSymbol, m);
        EnumByDecl.TryAdd(v, m);
        return m;
    }

    private Member CreateAction(Def owner, ActionDecl a, ModelFile file, Scope scope)
    {
        var m = new Member(a.Name.Text, a.Kind == DefinitionKind.Function ? MemberKind.Function : MemberKind.Action, owner, null, file, scope) { Action = a };
        m.Symbol = MemberSymbol(owner.Symbol, m);
        ActionByDecl.TryAdd(a, m);
        foreach (var p in a.Parameters)
        {
            m.Children.Add(CreateElement(owner, m, m.Symbol, p, file, scope, MemberKind.Parameter));
        }

        if (a.Returns is { } returns && InlineStructure(returns) is { } inline)
        {
            foreach (var e in inline)
            {
                m.ReturnElements.Add(CreateElement(owner, m, m.Symbol, e, file, scope, MemberKind.Element));
            }
        }

        return m;
    }

    /// <summary>Creates stand-ins for names imported from packages that are not installed.</summary>
    private void RegisterPhantoms()
    {
        foreach (var u in _loader.Unresolved)
        {
            if (u.From.StartsWith('.') || Path.IsPathRooted(u.From))
            {
                continue;
            }

            var segments = u.From.Split('/');
            var packageName = u.From.StartsWith('@') && segments.Length >= 2 ? segments[0] + "/" + segments[1] : segments[0];
            var package = _loader.Packages.Virtual(packageName);
            var phantomFile = new ModelFile(u.From, u.From, package, isDocument: false, new CdsFile(u.From, ""), isCsn: false);
            foreach (var item in u.Using.Items.Where(i => !i.Wildcard))
            {
                var name = item.Name.Text;
                if (Defs.ContainsKey(name) || IsNamespace(name))
                {
                    continue;
                }

                var def = new Def(name, DefinitionKind.Entity, phantomFile, null, null) { IsPhantom = true };
                Defs[name] = def;
                var dot = name.LastIndexOf('.');
                if (dot > 0)
                {
                    AddNamespace(name[..dot], package);
                }

                def.Symbol = DefSymbol(def);
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Extensions
    // ---------------------------------------------------------------------------------------------------------

    private void ApplyExtensions()
    {
        var deferred = new List<(ModelFile File, ExtendStatement Ext, Scope Scope)>();
        foreach (var file in _loader.Files)
        {
            foreach (var (ext, scope) in Extensions(file, file.Syntax.Statements, null, 0))
            {
                if (ext.Target.ElementPath.Count == 0 && ResolveDefOnly(ext.Target, scope) is { } def)
                {
                    ApplyExtension(file, ext, scope, def);
                }
                else
                {
                    deferred.Add((file, ext, scope));
                }
            }
        }

        foreach (var (file, ext, scope) in deferred)
        {
            switch (ResolveName(ext.Target, scope, null))
            {
                case Def def:
                    ApplyExtension(file, ext, scope, def);
                    break;
                case Member m:
                    foreach (var e in ext.Elements)
                    {
                        m.Children.Add(CreateElement(m.Owner, m, m.Symbol, e, file, scope, MemberKind.Element));
                    }

                    break;
                default:
                    _warn?.Invoke($"warning: {file.RelativePath}: cannot resolve extend target '{ext.Target}'");
                    break;
            }
        }
    }

    private IEnumerable<(ExtendStatement, Scope)> Extensions(ModelFile file, List<Statement> statements, Def? enclosing, int depth)
    {
        if (depth > 50)
        {
            yield break;
        }

        foreach (var s in statements)
        {
            switch (s)
            {
                case ExtendStatement ext:
                    var scope = new Scope(file, enclosing);
                    yield return (ext, scope);
                    if (ext.Definitions.Count > 0)
                    {
                        var target = ResolveDefOnly(ext.Target, scope);
                        foreach (var nested in Extensions(file, ext.Definitions, target, depth + 1))
                        {
                            yield return nested;
                        }
                    }

                    break;
                case DefinitionStatement { Body: { } body } d when DefBySyntax.TryGetValue(d, out var def):
                    foreach (var nested in Extensions(file, body, def, depth + 1))
                    {
                        yield return nested;
                    }

                    break;
            }
        }
    }

    private void ApplyExtension(ModelFile file, ExtendStatement ext, Scope scope, Def def)
    {
        if (def.IsPhantom || def.Symbol.Length == 0)
        {
            return;
        }

        foreach (var include in ext.Includes)
        {
            def.Includes.Add((include, scope));
        }

        foreach (var e in ext.Elements)
        {
            def.OwnElements.Add(CreateElement(def, null, def.Symbol, e, file, scope, MemberKind.Element));
        }

        foreach (var a in ext.Actions)
        {
            def.Actions.Add(CreateAction(def, a, file, scope));
        }

        foreach (var v in ext.EnumValues)
        {
            def.EnumValues.Add(CreateEnumValue(def, null, def.Symbol, v, file, scope));
        }

        foreach (var c in ext.Columns)
        {
            def.ExtraColumns.Add((c, scope));
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Name resolution
    // ---------------------------------------------------------------------------------------------------------

    private bool IsKnown(string fullName) => Defs.ContainsKey(fullName) || _namespaces.ContainsKey(fullName);

    /// <summary>Candidates for the fully qualified name of the first segment of a name, in lookup order.</summary>
    private IEnumerable<string> FirstSegmentCandidates(string first, Scope scope)
    {
        for (var e = scope.Enclosing; e is not null; e = e.Parent)
        {
            yield return e.FullName + "." + first;
        }

        var ctx = ContextOf(scope.File);
        if (ctx.Aliases.TryGetValue(first, out var aliased))
        {
            yield return aliased;
        }

        foreach (var w in ctx.Wildcards)
        {
            yield return w + "." + first;
        }

        if (ctx.Namespace is { Length: > 0 } ns)
        {
            yield return ns + "." + first;
        }

        yield return first;
        yield return "cds." + first;
    }

    /// <summary>Resolves a name to a definition without navigating into elements (used before members exist).</summary>
    public Def? ResolveDefOnly(Name name, Scope scope)
    {
        foreach (var candidate in FirstSegmentCandidates(name.Parts[0].Text, scope))
        {
            if (!IsKnown(candidate))
            {
                continue;
            }

            var current = candidate;
            for (var i = 1; i < name.Parts.Count; i++)
            {
                current = current + "." + name.Parts[i].Text;
            }

            return Defs.GetValueOrDefault(current);
        }

        return null;
    }

    /// <summary>
    /// Resolves a (dotted, optionally <c>:</c>-pathed) name to a <see cref="Def"/> or <see cref="Member"/>, reporting the
    /// symbol of every resolvable part to <paramref name="parts"/>.
    /// </summary>
    public object? ResolveName(Name name, Scope scope, List<ResolvedPart>? parts, PackageInfo? preferredPackage = null)
    {
        string? baseName = null;
        foreach (var candidate in FirstSegmentCandidates(name.Parts[0].Text, scope))
        {
            if (IsKnown(candidate))
            {
                baseName = candidate;
                break;
            }
        }

        if (baseName is null)
        {
            return null;
        }

        // Longest known prefix, then element navigation for the rest.
        var names = new List<string> { baseName };
        var current = baseName;
        var consumed = 1;
        for (var i = 1; i < name.Parts.Count; i++)
        {
            var next = current + "." + name.Parts[i].Text;
            if (!IsKnown(next))
            {
                break;
            }

            current = next;
            names.Add(current);
            consumed++;
        }

        // The definition reached (the last known name that is a definition).
        var defIndex = -1;
        for (var i = names.Count - 1; i >= 0; i--)
        {
            if (Defs.ContainsKey(names[i]))
            {
                defIndex = i;
                break;
            }
        }

        Def? def = defIndex >= 0 ? Defs[names[defIndex]] : null;
        if (parts is not null)
        {
            var package = def?.File.Package
                          ?? (preferredPackage is not null && _namespacePackages.TryGetValue(names[^1], out var owners) && owners.Contains(preferredPackage) ? preferredPackage : null)
                          ?? NamespacePackage(names[^1]) ?? scope.File.Package;
            for (var i = 0; i < names.Count; i++)
            {
                if (Defs.TryGetValue(names[i], out var d))
                {
                    if (d.Symbol.Length > 0)
                    {
                        parts.Add(new ResolvedPart(name.Parts[i].Span, d.Symbol, d));
                    }
                }
                else
                {
                    parts.Add(new ResolvedPart(name.Parts[i].Span, NamespaceSymbol(names[i], package), new NamespaceRef(names[i], package)));
                }
            }
        }

        if (def is null)
        {
            return consumed == name.Parts.Count && name.ElementPath.Count == 0 ? new NamespaceRef(names[^1], NamespacePackage(names[^1]) ?? scope.File.Package) : null;
        }

        if (defIndex != names.Count - 1)
        {
            return null;
        }

        object? target = def;
        foreach (var part in name.Parts.Skip(consumed).Concat(name.ElementPath))
        {
            var container = target is Member m ? NavigateTarget(m) : target;
            var member = container is null ? null : FindElement(container, part.Text, parts, part.Span);
            if (member is null)
            {
                return null;
            }

            target = member;
        }

        return target;
    }
}

/// <summary>A reference to a namespace (e.g. a <c>using { sap.common }</c> alias).</summary>
internal sealed record NamespaceRef(string FullName, PackageInfo Package);
