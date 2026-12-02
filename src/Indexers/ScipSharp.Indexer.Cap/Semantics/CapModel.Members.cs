using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

internal sealed partial class CapModel
{
    /// <summary>Bound on nested member computations (projection chains, includes, type chains).</summary>
    private const int MaxResolutionDepth = 200;

    private readonly Dictionary<Def, List<Member>> _members = [];
    private readonly Dictionary<Def, Dictionary<string, Member>> _memberIndex = [];
    private readonly HashSet<Def> _computing = [];
    private readonly Dictionary<Def, ExprScope> _queryScopes = [];
    private int _resolutionDepth;

    /// <summary>Member lists a cycle or a depth guard cut short: valid only until the outermost <see cref="MembersOf(Def)"/> returns.</summary>
    private readonly Dictionary<Def, (List<Member> List, Dictionary<string, Member> Index)> _cutMembers = [];

    /// <summary>Times a guard (a cycle, the depth bound) cut a resolution short; a result computed while it moved is not cached.</summary>
    private int _resolutionCuts;

    private readonly Dictionary<Member, object?> _navigateTargets = [];
    private readonly HashSet<Member> _navigating = [];
    private readonly Dictionary<Def, object?> _derivedTypeTargets = [];
    private readonly HashSet<Def> _derivingTypeTargets = [];

    private void ClearMemberCaches()
    {
        _members.Clear();
        _memberIndex.Clear();
        _queryScopes.Clear();
        _navigateTargets.Clear();
        _derivedTypeTargets.Clear();
    }

    private bool EnterResolution()
    {
        if (_resolutionDepth >= MaxResolutionDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            _resolutionCuts++;
            return false;
        }

        _resolutionDepth++;
        return true;
    }

    private void LeaveResolution() => _resolutionDepth--;

    /// <summary>All elements of a definition: included aspects, own and extended elements, or a query's columns.</summary>
    public IReadOnlyList<Member> MembersOf(Def def) => Members(def).List;

    /// <summary>The members of <paramref name="def"/> by name.</summary>
    private Dictionary<string, Member>? MemberIndexOf(Def def) => Members(def).Index;

    private (List<Member> List, Dictionary<string, Member>? Index) Members(Def def)
    {
        if (_members.TryGetValue(def, out var cached))
        {
            return (cached, _memberIndex[def]);
        }

        if (_cutMembers.TryGetValue(def, out var cut))
        {
            return cut;
        }

        if (!_computing.Add(def))
        {
            _resolutionCuts++; // `aspect X : Y; aspect Y : X;`
            return ([], null);
        }

        if (!EnterResolution())
        {
            _computing.Remove(def);
            return ([], null);
        }

        var cuts = _resolutionCuts;

        var result = new Dictionary<string, Member>(StringComparer.Ordinal);
        var order = new List<string>();
        void Put(Member m)
        {
            if (!result.ContainsKey(m.Name))
            {
                order.Add(m.Name);
            }

            result[m.Name] = m;
        }

        try
        {
            if (def.TextsOf is { } localized)
            {
                foreach (var m in def.OwnElements)
                {
                    Put(m);
                }

                foreach (var m in MembersOf(localized))
                {
                    if (m.Decl is { IsKey: true } or { IsLocalized: true })
                    {
                        Put(m);
                    }
                }
            }
            else if (def.ExposedFrom is { } exposed)
            {
                foreach (var m in MembersOf(exposed))
                {
                    Put(m);
                }
            }
            else if (def.Query is { } query)
            {
                foreach (var m in QueryMembers(def, query))
                {
                    Put(m);
                }
            }
            else if (def.Type is { } type && def.Syntax?.Elements is null && def.Kind is DefinitionKind.Type or DefinitionKind.Event)
            {
                // A derived type: `type A : B;` has the elements of B.
                switch (ResolveTypeTarget(type, def.Scope))
                {
                    case Def target when def.Type is NamedType:
                        foreach (var m in MembersOf(target))
                        {
                            Put(m);
                        }

                        break;
                }
            }

            foreach (var (name, scope) in def.Syntax?.Includes.Select(n => (n, def.Scope)).Concat(def.Includes) ?? def.Includes)
            {
                if (ResolveDefOnly(name, scope) is { } include && include != def)
                {
                    foreach (var m in MembersOf(include))
                    {
                        Put(m);
                    }
                }
            }

            foreach (var m in def.OwnElements)
            {
                Put(m);
            }
        }
        finally
        {
            LeaveResolution();
            _computing.Remove(def);
        }

        var list = order.Select(n => result[n]).ToList();
        if (cuts == _resolutionCuts)
        {
            _members[def] = list;
            _memberIndex[def] = result;
        }
        else
        {
            // a cycle (or the depth bound) cut this list short: reuse it while the outermost computation runs, so a
            // cycle is walked once, and compute it again afterwards rather than keep the partial list for the run
            _cutMembers[def] = (list, result);
        }

        if (_computing.Count == 0)
        {
            _cutMembers.Clear();
        }

        return (list, result);
    }

    /// <summary>The members of a container (<see cref="Def"/> or structured <see cref="Member"/>).</summary>
    public IReadOnlyList<Member> MembersOf(object container) => container switch
    {
        Def d => MembersOf(d),
        Member m => m.Children.Count > 0 || m.HasStructure ? m.Children : NavigateTarget(m) is { } t && t != (object)m ? MembersOf(t) : [],
        _ => [],
    };

    /// <summary>Finds element <paramref name="name"/> of a container; also resolves generated foreign key names (<c>author_ID</c>).</summary>
    public Member? FindElement(object container, string name, List<ResolvedPart>? parts = null, TextSpan span = default, int depth = 0)
    {
        var member = FindDirect(container, name);
        if (member is not null)
        {
            parts?.Add(new ResolvedPart(span, member.Symbol, member));
            return member;
        }

        // Foreign key of a managed association: `author_ID` → author, then ID of its target.
        if (depth < 8)
        {
            for (var i = name.IndexOf('_', 1); i > 0 && i < name.Length - 1; i = name.IndexOf('_', i + 1))
            {
                var association = FindDirect(container, name[..i]);
                if (association is null || association.Type is not (AssociationType { On: null } or NamedType) || NavigateTarget(association) is not Def target)
                {
                    continue;
                }

                var keyParts = parts is null ? null : new List<ResolvedPart>();
                var keySpan = span.IsNone || span == default ? span : new TextSpan(span.Start + i + 1, span.End);
                var key = FindElement(target, name[(i + 1)..], keyParts, keySpan, depth + 1);
                if (key is null)
                {
                    continue;
                }

                if (parts is not null)
                {
                    parts.Add(new ResolvedPart(span.IsNone || span == default ? span : new TextSpan(span.Start, span.Start + i), association.Symbol, association));
                    parts.AddRange(keyParts!);
                }

                return key;
            }
        }

        return null;
    }

    private Member? FindDirect(object container, string name)
    {
        switch (container)
        {
            case Def d:
                if (d.IsPhantom)
                {
                    return PhantomMember(d, null, name);
                }

                return MemberIndexOf(d)?.GetValueOrDefault(name);
            case Member m:
                if (m.IsPhantom)
                {
                    return PhantomMember(m.Owner, m, name);
                }

                foreach (var c in MembersOf(m))
                {
                    if (c.Name == name)
                    {
                        return c;
                    }
                }

                return null;
            default:
                return null;
        }
    }

    private readonly Dictionary<(Def, Member?, string), Member> _phantomMembers = [];

    private Member PhantomMember(Def owner, Member? parent, string name)
    {
        if (!_phantomMembers.TryGetValue((owner, parent, name), out var m))
        {
            m = new Member(name, MemberKind.Element, owner, parent, owner.File, owner.Scope) { IsPhantom = true };
            m.Symbol = MemberSymbol(parent?.Symbol ?? owner.Symbol, m);
            _phantomMembers[(owner, parent, name)] = m;
        }

        return m;
    }

    /// <summary>The enum value <paramref name="name"/> of an element's inline enum or of its (derived) enum type.</summary>
    public Member? FindEnumValue(Member m, string name)
    {
        if (m.Decl?.Enum is { } inline)
        {
            var decl = inline.FirstOrDefault(v => v.Name.Text == name);
            return decl is not null && EnumByDecl.TryGetValue(decl, out var value) ? value : null;
        }

        var type = TypeDefinition(m.Type, m.Scope);
        for (var hops = 0; type is not null && hops < 32; hops++)
        {
            if (type.EnumValues.FirstOrDefault(v => v.Name == name) is { } value)
            {
                return value;
            }

            type = type.Syntax?.Enum is null ? TypeDefinition(type.Type, type.Scope) : null;
        }

        return null;
    }

    /// <summary>A bound action of a definition (declared or added by <c>extend … with actions</c>).</summary>
    public static Member? FindAction(Def def, string name) => def.Actions.FirstOrDefault(a => a.Name == name);

    /// <summary>Where a path continues after <paramref name="m"/>: its structure, or the target of its association/type.</summary>
    public object? NavigateTarget(Member m)
    {
        if (m.IsPhantom)
        {
            return m;
        }

        if (m.GeneratedTarget is { } generated)
        {
            return generated;
        }

        if (m.HasStructure || m.Children.Count > 0 && m.Kind == MemberKind.Element)
        {
            return m;
        }

        if (_navigateTargets.TryGetValue(m, out var known))
        {
            return known;
        }

        if (!_navigating.Add(m))
        {
            _resolutionCuts++; // an origin or type chain that comes back to this member
            return null;
        }

        if (!EnterResolution())
        {
            _navigating.Remove(m);
            return null;
        }

        var cuts = _resolutionCuts;
        object? target;
        try
        {
            if (m.Column?.RedirectedTo is { } redirected)
            {
                target = ResolveName(redirected, m.Scope, null) as Def;
            }
            else if (m.Type is { } type)
            {
                target = ResolveTypeTarget(type, m.Scope);
            }
            else
            {
                target = m.Origin is { } origin && origin != m ? NavigateTarget(origin) : null;
            }
        }
        finally
        {
            LeaveResolution();
            _navigating.Remove(m);
        }

        if (cuts == _resolutionCuts)
        {
            _navigateTargets[m] = target;
        }

        return target;
    }

    /// <summary>The structure a type gives access to: an association target, a structured type, or null for scalars.</summary>
    public object? ResolveTypeTarget(TypeExpr type, Scope scope)
    {
        if (!EnterResolution())
        {
            return null;
        }

        try
        {
            switch (type)
            {
                case AssociationType a when a.Target is { } target:
                    return ResolveName(target, scope, null) as Def;
                case ArrayType arr:
                    return ResolveTypeTarget(arr.Item, scope);
                case NamedType named:
                    var resolved = ResolveName(named.Name, scope, null);
                    return resolved switch
                    {
                        Def { IsPhantom: true } p => p,
                        Def d when d.Kind is DefinitionKind.Type && d.Syntax?.Elements is null && d.Type is { } && d.Type is not StructType => DerivedTypeTarget(d),
                        Def d when d.Kind is DefinitionKind.Type && d.Symbol.Length > 0 && d.Syntax is null => null,
                        Def d => d,
                        Member mem => NavigateTarget(mem),
                        _ => null,
                    };
                default:
                    return null;
            }
        }
        finally
        {
            LeaveResolution();
        }
    }

    /// <summary>What a derived type `type A : B;` gives access to; memoised, and null for a cycle `type A : B; type B : A;`.</summary>
    private object? DerivedTypeTarget(Def d)
    {
        if (_derivedTypeTargets.TryGetValue(d, out var known))
        {
            return known;
        }

        if (!_derivingTypeTargets.Add(d))
        {
            _resolutionCuts++;
            return null;
        }

        var cuts = _resolutionCuts;
        object? target;
        try
        {
            target = ResolveTypeTarget(d.Type!, d.Scope);
        }
        finally
        {
            _derivingTypeTargets.Remove(d);
        }

        if (cuts == _resolutionCuts)
        {
            _derivedTypeTargets[d] = target;
        }

        return target;
    }

    /// <summary>The definition a type refers to (for <c>is_type_definition</c> relationships and hover).</summary>
    public Def? TypeDefinition(TypeExpr? type, Scope scope) => type switch
    {
        AssociationType { Target: { } t } => ResolveName(t, scope, null) as Def,
        ArrayType a => TypeDefinition(a.Item, scope),
        NamedType { IsTypeOf: false, Name.ElementPath.Count: 0 } n => ResolveName(n.Name, scope, null) as Def,
        _ => null,
    };

    // ---------------------------------------------------------------------------------------------------------
    // Queries
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>The scope of a definition's query (sources by alias), cached.</summary>
    public ExprScope QueryScope(Def? def, SelectQuery q, Scope scope, ExprScope? outer = null)
    {
        if (outer is null && def is not null && def.Query == q && _queryScopes.TryGetValue(def, out var cached))
        {
            return cached;
        }

        var qs = new ExprScope(def) { ParameterOwner = def, Projection = def, Outer = outer };
        foreach (var source in q.Sources)
        {
            object? container = null;
            string? symbol = null;
            if (source.Entity is { } name)
            {
                var resolved = ResolveName(name, scope, null);
                container = resolved is Member m ? NavigateTarget(m) : resolved as Def;
                symbol = (container as Def)?.Symbol;
                var alias = source.Alias?.Text ?? (name.ElementPath.Count > 0 ? name.ElementPath[^1].Text : name.Last.Text);
                if (container is not null)
                {
                    qs.Sources.Add((alias, container, symbol));
                }
            }
            else if (source.SubQuery is SelectQuery sub && source.Alias is { } subAlias)
            {
                // A sub-query source: its elements are those of its own primary source.
                var inner = QueryScope(def, sub, scope, outer);
                if (inner.Primary is { } p)
                {
                    qs.Sources.Add((subAlias.Text, p, null));
                }
            }
        }

        foreach (var mixin in def is null ? [] : q.Mixins)
        {
            if (MemberByDecl.TryGetValue(mixin.Element, out var m))
            {
                qs.Mixins[m.Name] = m;
            }
            else
            {
                var created = CreateElement(def!, null, def!.Symbol, mixin.Element, def.File, scope, MemberKind.Element);
                qs.Mixins[created.Name] = created;
            }
        }

        if (outer is null && def is not null && def.Query == q)
        {
            _queryScopes[def] = qs;
        }

        return qs;
    }

    private List<Member> QueryMembers(Def def, Query query)
    {
        var select = query switch
        {
            SelectQuery s => s,
            SetQuery set => set.Queries.OfType<SelectQuery>().FirstOrDefault(),
            _ => null,
        };
        if (select is null)
        {
            return [];
        }

        var qs = QueryScope(def, select, def.Scope);
        var result = new List<Member>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        var columns = select.Columns ?? [new Column(ColumnKind.Star, TextSpan.None)];
        var explicitNames = new HashSet<string>(columns.Select(ColumnName).OfType<string>(), StringComparer.Ordinal);
        AddColumns(def, null, def.Symbol, columns, qs, def.Scope, result, names, explicitNames, select.Excluding, 0);
        foreach (var (column, scope) in def.ExtraColumns)
        {
            AddColumns(def, null, def.Symbol, [column], qs, scope, result, names, explicitNames, [], 0);
        }

        return result;
    }

    private static string? ColumnName(Column c) =>
        c.Alias?.Text ?? (c.Path is { } p ? p.Steps[^1].Name.Text : null);

    private void AddColumns(
        Def def,
        Member? parent,
        string parentSymbol,
        List<Column> columns,
        ExprScope qs,
        Scope scope,
        List<Member> result,
        HashSet<string> names,
        HashSet<string> explicitNames,
        List<NamePart> excluding,
        int depth)
    {
        if (depth > 50 || !EnterResolution())
        {
            return;
        }

        try
        {
            var excluded = new HashSet<string>(excluding.Select(e => e.Text), StringComparer.Ordinal);
            foreach (var column in columns)
            {
                if (column.Kind == ColumnKind.Star)
                {
                    if (qs.Primary is { } primary)
                    {
                        foreach (var m in MembersOf(primary))
                        {
                            if (!explicitNames.Contains(m.Name) && !excluded.Contains(m.Name) && names.Add(m.Name))
                            {
                                result.Add(m);
                            }
                        }
                    }

                    continue;
                }

                var path = column.Path;
                var origin = path is null ? null : ResolvePath(path, qs, null, null) as Member;
                if (column.Kind == ColumnKind.Inline)
                {
                    var target = origin is null ? null : NavigateTarget(origin);
                    if (target is not null && column.Nested is { } inlineColumns)
                    {
                        var inner = new ExprScope(def) { ParameterOwner = def, Projection = def, Outer = qs };
                        inner.Sources.Add(("", target, null));
                        AddColumns(def, parent, parentSymbol, inlineColumns, inner, scope, result, names, [], column.Excluding, depth + 1);
                    }

                    continue;
                }

                var name = ColumnName(column);
                if (name is null || excluded.Contains(name))
                {
                    continue;
                }

                var reuse = column.Kind == ColumnKind.Expression && path is { Steps.Count: 1 } && column.Alias is null && column.Type is null
                            && column.RedirectedTo is null && origin is not null && origin.Kind == MemberKind.Element;
                if (reuse)
                {
                    ReusedColumns.Add(column);
                    ColumnMembers[column] = origin!;
                    if (names.Add(name))
                    {
                        result.Add(origin!);
                    }
                    else
                    {
                        result[result.FindIndex(r => r.Name == name)] = origin!;
                    }

                    continue;
                }

                var member = ColumnMembers.TryGetValue(column, out var existing) && !ReusedColumns.Contains(column)
                    ? existing
                    : new Member(name, MemberKind.Element, def, parent, scope.File, scope) { Column = column, Origin = origin, ColumnScope = qs };
                member.Symbol = member.Symbol.Length > 0 ? member.Symbol : MemberSymbol(parentSymbol, member);
                ColumnMembers[column] = member;
                if (column.Kind == ColumnKind.Expand && column.Nested is { } nested && member.Children.Count == 0)
                {
                    var target = origin is null ? null : NavigateTarget(origin);
                    var inner = new ExprScope(def) { ParameterOwner = def, Projection = def, Outer = qs };
                    if (target is not null)
                    {
                        inner.Sources.Add(("", target, null));
                    }

                    var childNames = new HashSet<string>(StringComparer.Ordinal);
                    var nestedExplicit = new HashSet<string>(nested.Select(ColumnName).OfType<string>(), StringComparer.Ordinal);
                    var children = new List<Member>();
                    AddColumns(def, member, member.Symbol, nested, inner, scope, children, childNames, nestedExplicit, column.Excluding, depth + 1);
                    member.Children.AddRange(children);
                }

                if (names.Add(name))
                {
                    result.Add(member);
                }
                else
                {
                    result[result.FindIndex(r => r.Name == name)] = member;
                }
            }
        }
        finally
        {
            LeaveResolution();
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Expression paths
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Looks up the first step of a path in an expression scope.</summary>
    private (object? Target, string? Symbol) FirstStep(string name, ExprScope scope, List<ResolvedPart>? parts, TextSpan span)
    {
        for (var s = scope; s is not null; s = s.Outer)
        {
            foreach (var (alias, container, symbol) in s.Sources)
            {
                if (alias.Length > 0 && alias == name)
                {
                    return (container, symbol);
                }
            }

            if (s.Mixins.TryGetValue(name, out var mixin))
            {
                parts?.Add(new ResolvedPart(span, mixin.Symbol, mixin));
                return (mixin, mixin.Symbol);
            }

            foreach (var (_, container, _) in s.Sources)
            {
                var probe = new List<ResolvedPart>();
                if (FindElement(container, name, probe, span) is { } m)
                {
                    parts?.AddRange(probe);
                    return (m, m.Symbol);
                }
            }

            if (s.Sources.Count > 0 && s.Projection is { } projection && !_computing.Contains(projection))
            {
                // Column aliases (order by, having).
                var probe = new List<ResolvedPart>();
                if (FindElement(projection, name, probe, span) is { } m && m.Owner == projection)
                {
                    parts?.AddRange(probe);
                    return (m, m.Symbol);
                }
            }

            if (s.Sources.Count == 0 && s.Self is { } self)
            {
                var probe = new List<ResolvedPart>();
                if (FindElement(self, name, probe, span) is { } m)
                {
                    parts?.AddRange(probe);
                    return (m, m.Symbol);
                }
            }
        }

        return (null, null);
    }

    /// <summary>
    /// Resolves a path expression (<c>author.name</c>, <c>$self.items</c>, <c>books[stock &gt; 0].title</c>); reports each
    /// resolvable step to <paramref name="parts"/> and each infix filter (with the scope of its step) to
    /// <paramref name="onFilter"/>. Returns the last resolved <see cref="Member"/> (or source <see cref="Def"/>).
    /// </summary>
    public object? ResolvePath(PathExpr path, ExprScope scope, List<ResolvedPart>? parts, Action<Expr, ExprScope>? onFilter)
    {
        if (path.Steps.Count == 0 || path.IsFunctionCall)
        {
            return null;
        }

        var first = path.Steps[0];
        object? target;
        var start = 1;
        var name = first.Name.Text;
        if (name is "$self" or "$projection")
        {
            target = scope.Self ?? scope.Projection;
        }
        else if (name is "_it" or "in" && FirstStep(name, scope, null, first.Name.Span).Target is null)
        {
            // The implicit binding parameter of a bound action (in annotations such as Core.OperationAvailable).
            target = scope.Self ?? scope.Projection;
        }
        else if (name.StartsWith('$'))
        {
            return null;
        }
        else
        {
            (target, var symbol) = FirstStep(name, scope, parts, first.Name.Span);
            if (target is Def && symbol is not null)
            {
                parts?.Add(new ResolvedPart(first.Name.Span, symbol, target));
            }
        }

        if (target is null)
        {
            return null;
        }

        if (first.Filter is { } f0 && onFilter is not null && Navigate(target) is { } c0)
        {
            onFilter(f0, ElementScope(c0, scope));
        }

        var from = target is Member ? FirstContainer(scope, target) : target;
        for (var i = start; i < path.Steps.Count; i++)
        {
            var step = path.Steps[i];
            var container = target is Member tm ? NavigateIn(tm, from) : target;
            from = container;
            if (container is null)
            {
                return null;
            }

            var member = FindElement(container, step.Name.Text, parts, step.Name.Span);
            if (member is null)
            {
                return null;
            }

            target = member;
            if (step.Filter is { } filter && onFilter is not null && Navigate(member) is { } c)
            {
                onFilter(filter, ElementScope(c, scope));
            }
        }

        return target;
    }

    private object? Navigate(object target) => target is Member m ? NavigateTarget(m) : target;

    /// <summary>The source container that holds the first member of a path (for auto-redirection).</summary>
    private static object? FirstContainer(ExprScope scope, object member)
    {
        for (var s = scope; s is not null; s = s.Outer)
        {
            foreach (var (_, container, _) in s.Sources)
            {
                return container;
            }

            if (s.Self is { } self)
            {
                return self;
            }
        }

        return (member as Member)?.Owner;
    }

    /// <summary>
    /// Navigates association <paramref name="m"/> reached from <paramref name="from"/>: inside a service, CAP redirects
    /// an association to the service's projection of its target when there is exactly one (auto-redirection).
    /// </summary>
    public object? NavigateIn(Member m, object? from)
    {
        var target = NavigateTarget(m);
        if (target is not Def t || m.Column?.RedirectedTo is not null || ServiceOf(from) is not { } service || ServiceOf(t) == service)
        {
            return target;
        }

        return Redirect(service, t) ?? t;
    }

    public static Def? ServiceOf(object? container)
    {
        var d = container switch
        {
            Def def => def,
            Member mem => mem.Owner,
            _ => null,
        };
        for (var p = d; p is not null; p = p.Parent)
        {
            if (p.Kind == DefinitionKind.Service)
            {
                return p;
            }
        }

        return null;
    }

    private readonly Dictionary<Def, Dictionary<Def, Def?>> _redirects = [];

    private Def? Redirect(Def service, Def target)
    {
        if (!_redirects.TryGetValue(service, out var map))
        {
            map = [];
            var preferred = new HashSet<Def>();
            foreach (var d in ChildrenOf(service).Where(d => d.Kind == DefinitionKind.Entity))
            {
                var source = d.ExposedFrom ?? (d.Query is SelectQuery { Sources.Count: 1 } q && q.Sources[0].Entity is { ElementPath.Count: 0 } name ? ResolveDefOnly(name, d.Scope) : null);
                if (source is null)
                {
                    continue;
                }

                // Several projections of the same entity: ambiguous, no redirection, unless one of them is annotated
                // `@cds.redirection.target` (`@cds.redirection.target: false` excludes a projection).
                var preference = RedirectionTarget(d);
                if (preference == false)
                {
                    continue;
                }

                if (preference == true)
                {
                    map[source] = d;
                    preferred.Add(source);
                }
                else if (!preferred.Contains(source))
                {
                    map[source] = map.ContainsKey(source) ? null : d;
                }
            }

            _redirects[service] = map;
        }

        // Follow projection chains: a service entity on a projection of the target also counts.
        var t = target;
        for (var hops = 0; t is not null && hops < 32; hops++)
        {
            if (map.TryGetValue(t, out var r))
            {
                return r;
            }

            t = t.Query is SelectQuery { Sources.Count: 1 } q && q.Sources[0].Entity is { ElementPath.Count: 0 } n ? ResolveDefOnly(n, t.Scope) : null;
        }

        return null;
    }

    /// <summary>An expression scope over the elements of <paramref name="container"/> (infix filters, expand).</summary>
    public static ExprScope ElementScope(object container, ExprScope? outer = null)
    {
        var s = new ExprScope(container) { Outer = outer is null ? null : new ExprScope(outer.Self) { ParameterOwner = outer.ParameterOwner } };
        s.Sources.Add(("", container, null));
        return s;
    }
}
