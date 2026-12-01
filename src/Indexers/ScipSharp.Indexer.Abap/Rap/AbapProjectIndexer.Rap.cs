using ScipSharp.Indexer.Abap.Bdef.Expressions;
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Rap;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// RAP: behavior definitions (BDEF), service definitions (SRVD) and bindings (SRVB), access controls (DCLS), and the ABAP
/// that uses them (EML, derived types, behavior pools). See README.md, "CDS and RAP".
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    private const string BdefFence = "bdef";

    private readonly List<(BehaviorDefinition Bdef, FileState File)> _bdefs = [];

    /// <summary>Actions, functions, determinations, validations and events by entity: entity → name → symbol (upper-case).</summary>
    private readonly Dictionary<string, Dictionary<string, string>> _behaviorMembers = new(StringComparer.Ordinal);

    /// <summary><c>use action X</c> of a projection: the projection's symbol and the name in the base.</summary>
    private readonly List<(string Entity, string Symbol, string Name)> _behaviorUses = [];

    private readonly Dictionary<string, BehaviorDefinition?> _poolBdefs = new(StringComparer.Ordinal);

    /// <summary>Service definitions by object name.</summary>
    private readonly Dictionary<string, string> _services = new(StringComparer.Ordinal);

    /// <summary>
    /// Access controls, service definitions and bindings are not dictionary types and are often named like the entity
    /// they are for, so their symbols are qualified by the object type: <c>DCLS/ZI_TRAVEL#</c>, <c>SRVD/ZUI_TRAVEL#</c>.
    /// </summary>
    private string ObjectSymbol(string type, string name) => _symbols.Global(AbapSymbols.Namespace(type), AbapSymbols.Type(name));

    // ------------------------------------------------------------------ BDEF
    private void DeclareBehaviors(List<IObject> objects)
    {
        foreach (var bdef in objects.OfType<BehaviorDefinition>())
        {
            if (bdef.FindSourceFile() is not { } file || !_files.TryGetValue(file.GetFilename(), out var f))
            {
                continue;
            }

            if (bdef.GetTree() is not { } tree)
            {
                _log($"scip-abap: the source of BDEF {bdef.GetName()} does not parse");
                continue;
            }

            _bdefs.Add((bdef, f));
            foreach (var define in tree.FindDirectExpressions<BDEFDefineBehavior>())
            {
                if (define.FindDirectExpression<BDEFName>() is not { } entityNode)
                {
                    continue;
                }

                var entity = AbapSymbols.Upper(CdsNodes.CompactName(entityNode));
                var entitySymbol = _symbols.Global(AbapSymbols.Type(entity));
                foreach (var item in define.GetChildren().OfType<ExpressionNode>())
                {
                    var (name, kind, descriptor) = item.Get() switch
                    {
                        BDEFAction => (NameAfter(item, "ACTION", "FUNCTION"), item.FindDirectTokenByText("FUNCTION") != null ? Kind.Function : Kind.Method, "()"),
                        BDEFDetermination => (NameAfter(item, "DETERMINATION", "VALIDATION"), Kind.Method, "()"),
                        BDEFDetermineAction => (NameAfter(item, "ACTION"), Kind.Method, "()"),
                        BDEFEvent => (NameAfter(item, "EVENT"), Kind.Event, "."),
                        BDEFUse when item.FindDirectTokenByText("ACTION") != null || item.FindDirectTokenByText("FUNCTION") != null =>
                            (NameAfter(item, "ACTION", "FUNCTION"), item.FindDirectTokenByText("FUNCTION") != null ? Kind.Function : Kind.Method, "()"),
                        BDEFUse when item.FindDirectTokenByText("EVENT") != null => (NameAfter(item, "EVENT"), Kind.Event, "."),
                        _ => (null, Kind.UnspecifiedKind, ""),
                    };
                    if (name == null)
                    {
                        continue;
                    }

                    var text = CdsNodes.CompactName(name);
                    var symbol = AbapSymbols.Child(entitySymbol, descriptor == "()" ? AbapSymbols.Method(text) : AbapSymbols.Term(text));
                    if (!_behaviorMembers.TryGetValue(entity, out var members))
                    {
                        _behaviorMembers[entity] = members = new Dictionary<string, string>(StringComparer.Ordinal);
                    }

                    if (!members.TryAdd(AbapSymbols.Upper(text), symbol))
                    {
                        continue;
                    }

                    var statement = item.ConcatTokens();
                    Info(symbol, text, kind, f, null, Shorten(statement), BdefFence);
                    DefineHere(f, Range(name), symbol, Span(item.GetFirstToken(), item.GetLastToken()));
                    if (item.Get() is BDEFUse)
                    {
                        _behaviorUses.Add((entity, symbol, AbapSymbols.Upper(text)));
                    }
                }
            }
        }
    }

    /// <summary>The <c>BDEFName</c> directly after one of the keywords (options in parentheses may come between).</summary>
    private static ExpressionNode? NameAfter(ExpressionNode node, params string[] keywords)
    {
        var children = node.GetChildren();
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TokenNode t && keywords.Contains(t.Get().GetUpperStr()))
            {
                for (var j = i + 1; j < children.Count; j++)
                {
                    switch (children[j])
                    {
                        case ExpressionNode n when n.Get() is BDEFName:
                            return n;
                        case ExpressionNode n when n.Get() is BDEFOptions:
                            continue;
                        default:
                            return null;
                    }
                }
            }
        }

        return null;
    }

    private string? BehaviorMember(string? entity, string name)
    {
        if (entity == null)
        {
            return null;
        }

        var upper = AbapSymbols.Upper(entity);
        if (_behaviorMembers.TryGetValue(upper, out var members))
        {
            return members.GetValueOrDefault(AbapSymbols.Upper(name));
        }

        if (IsProjectEntity(upper))
        {
            return null;
        }

        var external = AbapSymbols.Child(_symbols.External(AbapSymbols.Type(upper)), AbapSymbols.Method(name));
        EnsureExternal(external, Kind.Method);
        return external;
    }

    private void ReferenceBehaviors()
    {
        foreach (var (bdef, f) in _bdefs)
        {
            var tree = bdef.GetTree()!;
            var aliases = bdef.ListEntities()
                .Where(e => e.alias != null)
                .GroupBy(e => AbapSymbols.Upper(e.alias!), StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First().name, StringComparer.Ordinal);
            string Entity(string name) => aliases.GetValueOrDefault(AbapSymbols.Upper(name)) ?? name;

            foreach (var child in tree.GetChildren().OfType<ExpressionNode>())
            {
                switch (child.Get())
                {
                    case BDEFImplementationType:
                    case BDEFHeader:
                        foreach (var impl in child.FindAllExpressionsRecursive<BDEFImplementationIn>())
                        {
                            ClassReference(f, impl.FindDirectExpression<BDEFName>());
                        }

                        if (child.FindExpressionAfterToken("CLASS") is { } aux && aux.Get() is BDEFName)
                        {
                            ClassReference(f, aux);
                        }

                        if (child.FindExpressionAfterToken("ENTITY") is { } foreign && foreign.Get() is BDEFName)
                        {
                            f.Add(Range(foreign), EntitySymbol(CdsNodes.CompactName(foreign)), SymbolRole.UnspecifiedSymbolRole);
                        }

                        break;
                    case BDEFDefineBehavior:
                        ReferenceBehavior(child, f, Entity);
                        break;
                }
            }
        }

        // "use action X" in a projection: the action of the entity projected
        foreach (var (entity, symbol, name) in _behaviorUses)
        {
            if (_cdsEntities.TryGetValue(entity, out var model) && model.ProjectionBase != null
                && BehaviorMember(model.ProjectionBase.Name, name) is { } baseSymbol && baseSymbol != symbol
                && _symbolStates.TryGetValue(symbol, out var state))
            {
                state.Info.Relationships.Add(new Relationship { Symbol = baseSymbol, IsReference = true, IsImplementation = true });
            }
        }
    }

    private void ClassReference(FileState f, ExpressionNode? name)
    {
        if (name == null)
        {
            return;
        }

        var symbol = ResolveOo(CdsNodes.CompactName(name), f.Path);
        EnsureExternal(symbol, Kind.Class);
        f.Add(Range(name), symbol, SymbolRole.UnspecifiedSymbolRole);
    }

    private void ReferenceBehavior(ExpressionNode define, FileState f, Func<string, string> entityOf)
    {
        if (define.FindDirectExpression<BDEFName>() is not { } entityNode)
        {
            return;
        }

        var entity = CdsNodes.CompactName(entityNode);
        f.Add(Range(entityNode), EntitySymbol(entity), SymbolRole.UnspecifiedSymbolRole);
        if (define.FindDirectExpression<BDEFAlias>()?.FindDirectExpression<BDEFName>() is { } alias)
        {
            f.Add(Range(alias), EntitySymbol(entity), SymbolRole.UnspecifiedSymbolRole);
        }

        // options between the entity and "{": tables, lock and etag fields, the implementation class
        var children = define.GetChildren();
        var body = false;
        for (var i = 0; i < children.Count; i++)
        {
            var c = children[i];
            if (c is TokenNode open && open.Get().GetStr() == "{")
            {
                body = true;
                continue;
            }

            if (c is not ExpressionNode e)
            {
                continue;
            }

            if (!body)
            {
                switch (e.Get())
                {
                    case BDEFImplementationIn:
                        ClassReference(f, e.FindDirectExpression<BDEFName>());
                        break;
                    case BDEFName when e != entityNode:
                        var previous = i > 0 && children[i - 1] is TokenNode p ? p.Get().GetUpperStr() : "";
                        switch (previous)
                        {
                            case "TABLE":
                                f.Add(Range(e), EntitySymbol(CdsNodes.CompactName(e)), SymbolRole.UnspecifiedSymbolRole);
                                break;
                            case "QUERY":
                                ClassReference(f, e);
                                break;
                            case "MASTER" or "ETAG" or "BY" or "=":
                                MemberReference(f, entity, e);
                                break;
                            case "USING":
                                f.Add(Range(e), EntitySymbol(CdsNodes.CompactName(e)), SymbolRole.UnspecifiedSymbolRole);
                                break;
                        }

                        break;
                }

                continue;
            }

            ReferenceBehaviorItem(e, f, entity, entityOf);
        }
    }

    private void MemberReference(FileState f, string? entity, ExpressionNode name)
    {
        if (MemberSymbol(entity, CdsNodes.CompactName(name)) is { } symbol)
        {
            f.Add(Range(name), symbol, SymbolRole.UnspecifiedSymbolRole);
        }
    }

    /// <summary><c>_Assoc.Field</c>: each name is a member of the target of the one before it.</summary>
    private void FieldPathReference(FileState f, string entity, ExpressionNode path)
    {
        string? current = entity;
        foreach (var name in path.FindDirectExpressions<BDEFName>())
        {
            var text = CdsNodes.CompactName(name);
            if (current == null || MemberSymbol(current, text) is not { } symbol)
            {
                return;
            }

            f.Add(Range(name), symbol, SymbolRole.UnspecifiedSymbolRole);
            current = AssociationTarget(current, text);
        }
    }

    private void BehaviorReference(FileState f, string entity, ExpressionNode reference, Func<string, string> entityOf)
    {
        // "name", "Entity ~ name", "Entity~name" (one token), "Entity~ name", "Entity ~name"
        var names = reference.FindDirectExpressions<BDEFName>();
        var tokens = reference.GetDirectTokens();
        if (names.Count == 2)
        {
            var target = entityOf(CdsNodes.CompactName(names[0]));
            f.Add(Range(names[0]), EntitySymbol(target), SymbolRole.UnspecifiedSymbolRole);
            if (BehaviorMember(target, CdsNodes.CompactName(names[1])) is { } s)
            {
                f.Add(Range(names[1]), s, SymbolRole.UnspecifiedSymbolRole);
            }

            return;
        }

        if (names.Count == 1 && tokens.Count == 0)
        {
            if (BehaviorMember(entity, CdsNodes.CompactName(names[0])) is { } s)
            {
                f.Add(Range(names[0]), s, SymbolRole.UnspecifiedSymbolRole);
            }

            return;
        }

        var all = reference.GetTokens();
        var joined = string.Concat(all.Select(t => t.GetStr()));
        var tilde = joined.IndexOf('~', StringComparison.Ordinal);
        if (tilde > 0 && all.Count > 0 && all[0].GetRow() == all[^1].GetRow())
        {
            var target = entityOf(joined[..tilde]);
            var member = joined[(tilde + 1)..];
            var start = all[0].GetCol() - 1;
            var row = all[0].GetRow() - 1;
            var memberStart = all[^1].GetEnd().GetCol() - 1 - member.Length;
            f.Add([row, start, start + tilde], EntitySymbol(target), SymbolRole.UnspecifiedSymbolRole);
            if (BehaviorMember(target, member) is { } s)
            {
                f.Add([row, memberStart, memberStart + member.Length], s, SymbolRole.UnspecifiedSymbolRole);
            }
        }
    }

    private void ReferenceBehaviorItem(ExpressionNode item, FileState f, string entity, Func<string, string> entityOf)
    {
        switch (item.Get())
        {
            case BDEFField:
            case BDEFDetermination:
            case BDEFKey:
                foreach (var path in item.FindAllExpressionsRecursive<BDEFFieldPath>())
                {
                    FieldPathReference(f, entity, path);
                }

                if (item.Get() is BDEFKey)
                {
                    foreach (var name in item.FindDirectExpressions<BDEFName>().Skip(1))
                    {
                        MemberReference(f, entity, name);
                    }
                }

                break;
            case BDEFAction:
                foreach (var typed in item.FindDirectExpressionsMulti(typeof(BDEFParameter), typeof(BDEFResult)))
                {
                    if (typed.FindDirectExpression<BDEFName>() is { } type && !CdsNodes.CompactName(type).StartsWith('$'))
                    {
                        f.Add(Range(type), EntitySymbol(CdsNodes.CompactName(type)), SymbolRole.UnspecifiedSymbolRole);
                    }
                }

                break;
            case BDEFEvent:
                if (item.FindDirectExpression<BDEFParameter>()?.FindDirectExpression<BDEFName>() is { } parameter)
                {
                    f.Add(Range(parameter), EntitySymbol(CdsNodes.CompactName(parameter)), SymbolRole.UnspecifiedSymbolRole);
                }

                break;
            case BDEFDetermineAction:
                foreach (var reference in item.FindDirectExpressions<BDEFReference>())
                {
                    BehaviorReference(f, entity, reference, entityOf);
                }

                break;
            case BDEFAssociation:
                if (NameAfter(item, "ASSOCIATION") is { } association)
                {
                    MemberReference(f, entity, association);
                }

                if (item.FindExpressionAfterToken("USING") is { } usingName && usingName.Get() is BDEFName)
                {
                    f.Add(Range(usingName), EntitySymbol(CdsNodes.CompactName(usingName)), SymbolRole.UnspecifiedSymbolRole);
                }

                break;
            case BDEFUse:
                if (item.FindDirectTokenByText("ASSOCIATION") != null && NameAfter(item, "ASSOCIATION") is { } used)
                {
                    MemberReference(f, entity, used);
                }

                break;
            case BDEFMapping:
                ReferenceMapping(item, f, entity);
                break;
            case BDEFSideEffects:
                foreach (var path in item.FindAllExpressionsRecursive<BDEFFieldPath>())
                {
                    FieldPathReference(f, entity, path);
                }

                foreach (var reference in item.FindAllExpressionsRecursive<BDEFReference>())
                {
                    BehaviorReference(f, entity, reference, entityOf);
                }

                foreach (var name in item.FindDirectExpressions<BDEFName>())
                {
                    if (MemberSymbol(entity, CdsNodes.CompactName(name)) is { } member)
                    {
                        f.Add(Range(name), member, SymbolRole.UnspecifiedSymbolRole);
                    }
                }

                break;
            case BDEFHierarchy:
                if (item.FindDirectExpression<BDEFName>() is { } hierarchy)
                {
                    f.Add(Range(hierarchy), EntitySymbol(CdsNodes.CompactName(hierarchy)), SymbolRole.UnspecifiedSymbolRole);
                }

                foreach (var path in item.FindAllExpressionsRecursive<BDEFFieldPath>())
                {
                    FieldPathReference(f, entity, path);
                }

                break;
        }
    }

    /// <summary><c>mapping for ztable [corresponding] { Element = field; }</c>.</summary>
    private void ReferenceMapping(ExpressionNode mapping, FileState f, string entity)
    {
        var children = mapping.GetChildren();
        string? table = null;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is not ExpressionNode name || name.Get() is not BDEFName)
            {
                continue;
            }

            var previous = i > 0 && children[i - 1] is TokenNode p ? p.Get().GetUpperStr() : "";
            var next = i + 1 < children.Count && children[i + 1] is TokenNode n ? n.Get().GetStr() : "";
            if (previous == "FOR" && table == null)
            {
                table = CdsNodes.CompactName(name);
                f.Add(Range(name), EntitySymbol(table), SymbolRole.UnspecifiedSymbolRole);
            }
            else if (next == "=" && previous != "SUB")
            {
                MemberReference(f, entity, name);
            }
            else if (previous == "=" && table != null && (i < 2 || children[i - 2] is not ExpressionNode sub || sub.Get() is not BDEFName
                                                         || !(i >= 3 && children[i - 3] is TokenNode s && s.Get().GetUpperStr() == "SUB")))
            {
                MemberReference(f, table, name);
            }
            else if (previous is "EXCEPT" or ",")
            {
                MemberReference(f, entity, name);
            }
        }
    }

    // ------------------------------------------------------------------ SRVD, SRVB
    private void DeclareServices(List<IObject> objects)
    {
        foreach (var o in objects)
        {
            switch (o)
            {
                case ServiceDefinition srvd when srvd.FindSourceFile() is { } file && _files.TryGetValue(file.GetFilename(), out var f):
                    var definition = ServiceDefinitionReader.Read(f.Text);
                    if (definition == null)
                    {
                        DeclareAtXml(o, Kind.Interface);
                        continue;
                    }

                    var symbol = ObjectSymbol("SRVD", definition.Name.Text);
                    _services.TryAdd(AbapSymbols.Upper(o.GetName()), symbol);
                    Info(symbol, definition.Name.Text, Kind.Interface, f, definition.Label ?? o.GetDescription(), "define service " + definition.Name.Text, CdsFence);
                    var last = definition.Exposures.Count > 0 ? definition.Exposures[^1] : null;
                    DefineHere(f, Range(definition.Name.First, definition.Name.Last), symbol,
                        Span(definition.Name.First, last == null ? definition.Name.Last : (last.Alias ?? last.Entity).Last));
                    foreach (var exposure in definition.Exposures)
                    {
                        var name = exposure.Alias ?? exposure.Entity;
                        var member = AbapSymbols.Child(symbol, AbapSymbols.Term(name.Text));
                        Info(member, name.Text, Kind.Property, f, null, $"expose {exposure.Entity.Text}" + (exposure.Alias is { } a ? $" as {a.Text}" : ""), CdsFence);
                        DefineHere(f, Range(name.First, name.Last), member);
                    }

                    break;
                case ServiceBinding srvb when srvb.GetXMLFile() is { } xml && _files.TryGetValue(xml.GetFilename(), out var xf):
                    var binding = ServiceBindingReader.Read(xf.Text);
                    var bindingSymbol = ObjectSymbol("SRVB", o.GetName());
                    var details = binding == null ? null
                        : string.Join("\n\n", new[]
                        {
                            binding.Description,
                            binding.Type != null ? $"Binding type: {binding.Type}" + (binding.Version != null ? " " + binding.Version : "") : null,
                            binding.ServiceDefinitions.Count > 0 ? "Service definition: " + string.Join(", ", binding.ServiceDefinitions) : null,
                        }.Where(s => !string.IsNullOrEmpty(s)));
                    Info(bindingSymbol, o.GetName(), Kind.Module, xf, details, $"SRVB {AbapSymbols.Upper(o.GetName())}", CdsFence);
                    if (xf.Find(o.GetName()) is { } range)
                    {
                        DefineHere(xf, range, bindingSymbol);
                    }

                    break;
            }
        }
    }

    private void DeclareAtXml(IObject o, Kind kind)
    {
        if (o.GetXMLFile() is not { } xml || !_files.TryGetValue(xml.GetFilename(), out var xf))
        {
            return;
        }

        var symbol = ObjectSymbol(o.GetType(), o.GetName());
        _services.TryAdd(AbapSymbols.Upper(o.GetName()), symbol);
        Info(symbol, o.GetName(), kind, xf, o.GetDescription(), $"{o.GetType()} {AbapSymbols.Upper(o.GetName())}");
        if (xf.Find(o.GetName()) is { } range)
        {
            DefineHere(xf, range, symbol);
        }
    }

    private void ReferenceServices()
    {
        foreach (var f in _files.Values)
        {
            if (f.Owner is ServiceDefinition srvd && srvd.FindSourceFile()?.GetFilename() == f.Path && ServiceDefinitionReader.Read(f.Text) is { } definition)
            {
                var symbol = ObjectSymbol("SRVD", definition.Name.Text);
                foreach (var exposure in definition.Exposures)
                {
                    var entity = EntitySymbol(exposure.Entity.Text);
                    f.Add(Range(exposure.Entity.First, exposure.Entity.Last), entity, SymbolRole.UnspecifiedSymbolRole);
                    var member = AbapSymbols.Child(symbol, AbapSymbols.Term((exposure.Alias ?? exposure.Entity).Text));
                    if (_symbolStates.TryGetValue(member, out var state) && state.Info.Relationships.Count == 0)
                    {
                        state.Info.Relationships.Add(new Relationship { Symbol = entity, IsTypeDefinition = true });
                    }
                }

                foreach (var (token, entityName) in definition.EntityAnnotations)
                {
                    f.Add(InnerRange(token), EntitySymbol(entityName), SymbolRole.UnspecifiedSymbolRole);
                }
            }

            if (f.Owner is ServiceBinding srvb && srvb.GetXMLFile()?.GetFilename() == f.Path && ServiceBindingReader.Read(f.Text) is { } binding)
            {
                var bindingSymbol = ObjectSymbol("SRVB", srvb.GetName());
                foreach (var name in binding.ServiceDefinitions)
                {
                    var upper = AbapSymbols.Upper(name);
                    string target;
                    if (_services.TryGetValue(upper, out var known))
                    {
                        target = known;
                    }
                    else
                    {
                        target = _symbols.External(AbapSymbols.Namespace("SRVD"), AbapSymbols.Type(upper));
                        EnsureExternal(target, Kind.Interface);
                    }

                    foreach (var range in f.FindAll(name).Where(r => !string.Equals(name, srvb.GetName(), StringComparison.OrdinalIgnoreCase)))
                    {
                        f.Add(range, target, SymbolRole.UnspecifiedSymbolRole);
                    }

                    if (_symbolStates.TryGetValue(bindingSymbol, out var state) && !state.Info.Relationships.Any(r => r.Symbol == target))
                    {
                        state.Info.Relationships.Add(new Relationship { Symbol = target, IsReference = true });
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------ DCLS
    private void ReferenceAccessControls()
    {
        foreach (var f in _files.Values.Where(f => f.Path.EndsWith(".asdcls", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f.Path, StringComparer.Ordinal))
        {
            if (AccessControlReader.Read(f.Text) is not { } role)
            {
                continue;
            }

            var symbol = ObjectSymbol("DCLS", role.Name.Text);
            Info(symbol, role.Name.Text, Kind.Object, f, role.Label ?? f.Owner?.GetDescription(), "define role " + role.Name.Text, CdsFence);
            DefineHere(f, Range(role.Name.First, role.Name.Last), symbol);
            foreach (var grant in role.Grants)
            {
                f.Add(Range(grant.Entity.First, grant.Entity.Last), EntitySymbol(grant.Entity.Text), SymbolRole.UnspecifiedSymbolRole);
                foreach (var inherited in grant.Entities)
                {
                    f.Add(Range(inherited.First, inherited.Last), EntitySymbol(inherited.Text), SymbolRole.UnspecifiedSymbolRole);
                }

                foreach (var path in grant.Paths)
                {
                    string? entity = grant.Entity.Text;
                    for (var i = 0; i < path.Count && entity != null; i++)
                    {
                        if (MemberSymbol(entity, path[i].Text) is not { } member)
                        {
                            break;
                        }

                        f.Add(Range(path[i].First, path[i].Last), member, SymbolRole.UnspecifiedSymbolRole);
                        entity = i + 1 < path.Count ? AssociationTarget(entity, path[i].Text) : null;
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------ ABAP: EML, derived types, behavior pools
    /// <summary>The behavior definition of the behavior pool a file belongs to (<c>CLASS zbp_x DEFINITION FOR BEHAVIOR OF zi_x</c>).</summary>
    private BehaviorDefinition? PoolBdef(FileState f)
    {
        if (f.Owner is not Class c || _registry == null)
        {
            return null;
        }

        if (!_poolBdefs.TryGetValue(c.GetName(), out var bdef))
        {
            var name = c.GetClassDefinition()?.BehaviorDefinitionName;
            bdef = name == null ? null : _registry.GetObject("BDEF", name) as BehaviorDefinition;
            _poolBdefs[c.GetName()] = bdef;
        }

        return bdef;
    }

    /// <summary>An entity named in ABAP: an alias of the behavior definition in use, else the name itself.</summary>
    private string? RapEntity(string name, BehaviorDefinition? bdef, BehaviorDefinition? pool, bool requireKnown)
    {
        var alias = bdef?.FindEntityNameByAlias(name) ?? pool?.FindEntityNameByAlias(name);
        if (alias != null)
        {
            return alias;
        }

        var upper = AbapSymbols.Upper(name);
        if (_cdsEntities.ContainsKey(upper) || _behaviorMembers.ContainsKey(upper))
        {
            return name;
        }

        return requireKnown ? null : name;
    }

    private void RapStatementOccurrences(FileState f, StatementNode s)
    {
        var pool = PoolBdef(f);
        var tokens = s.GetTokens();
        switch (s.Get())
        {
            case St.ClassDefinition:
                if (s.FindFirstExpression<Ex.BehaviorDefinitionName>()?.GetFirstToken() is { } bdefName && bdefName.GetStart() is not VirtualPosition)
                {
                    f.Add(FileState.RangeOf(bdefName), EntitySymbol(bdefName.GetStr()), SymbolRole.UnspecifiedSymbolRole);
                }

                break;
            case St.ReadEntities or St.ModifyEntities or St.CommitEntities or St.RollbackEntities or St.GetPermissions or St.SetLocks:
                EmlReferences(f, tokens, pool);
                break;
        }

        SqlFieldReferences(f, s, tokens);

        // derived types and handler declarations: "zi_travel\_booking", "Travel~acceptTravel", an alias after FOR
        string? method = null;
        if (s.Get() is St.MethodDef && tokens.Any(t => t.GetUpperStr() == "FOR")
            && s.FindDirectExpression<Ex.MethodName>()?.GetFirstToken() is { } mt
            && _declarations.TryGetValue(Key(f.Path, mt, mt.GetStr()), out var ms))
        {
            method = ms;
        }

        // entity names and aliases are typed: TYPE TABLE FOR CREATE Travel, METHODS ... FOR Travel
        var typeTokens = s.FindAllExpressionsRecursive<Ex.TypeName>().Concat(s.FindAllExpressionsRecursive<Ex.EntityAssociation>())
            .Select(e => e.GetFirstToken()).ToHashSet();
        var forSeen = false;
        for (var i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (t.GetStart() is VirtualPosition)
            {
                continue;
            }

            var text = t.GetStr();
            if (t.GetUpperStr() == "FOR")
            {
                forSeen = true;
                continue;
            }

            var tilde = text.IndexOf('~', StringComparison.Ordinal);
            if (tilde > 0 && tilde < text.Length - 1 && RapEntity(text[..tilde], null, pool, requireKnown: true) is { } entity)
            {
                var row = t.GetRow() - 1;
                var col = t.GetCol() - 1;
                f.Add([row, col, col + tilde], EntitySymbol(entity), SymbolRole.UnspecifiedSymbolRole);
                if (BehaviorMember(entity, text[(tilde + 1)..]) is { } member)
                {
                    f.Add([row, col + tilde + 1, col + text.Length], member, SymbolRole.UnspecifiedSymbolRole);
                    if (method != null && _symbolStates.TryGetValue(method, out var state) && !state.Info.Relationships.Any(r => r.Symbol == member))
                    {
                        // the handler method implements the action, determination or validation
                        state.Info.Relationships.Add(new Relationship { Symbol = member, IsImplementation = true, IsReference = true });
                    }
                }

                continue;
            }

            if (!forSeen || s.Get() is St.ReadEntities or St.ModifyEntities or St.CommitEntities or St.RollbackEntities or St.GetPermissions or St.SetLocks)
            {
                continue;
            }

            // after FOR: an entity or alias, possibly followed by associations "\_Booking"
            if (!typeTokens.Contains(t))
            {
                continue;
            }

            var followedByAssociation = i + 1 < tokens.Count && IsAssociationToken(tokens[i + 1]);
            var isAlias = pool?.FindEntityNameByAlias(text) != null;
            if ((isAlias || followedByAssociation) && IsName(text) && RapEntity(text, null, pool, requireKnown: true) is { } named)
            {
                if (isAlias)
                {
                    f.Add(FileState.RangeOf(t), EntitySymbol(named), SymbolRole.UnspecifiedSymbolRole);
                }

                var current = named;
                for (var j = i + 1; j < tokens.Count && IsAssociationToken(tokens[j]) && tokens[j] is var association && current != null; j++)
                {
                    var assoc = association.GetStr().TrimStart('\\');
                    if (MemberSymbol(current, assoc) is { } a)
                    {
                        f.Add([association.GetRow() - 1, association.GetCol(), association.GetCol() + assoc.Length], a, SymbolRole.UnspecifiedSymbolRole);
                    }

                    current = AssociationTarget(current, assoc);
                    i = j;
                }
            }
        }
    }

    /// <summary>READ/MODIFY ENTITIES and friends: the root entity, ENTITY aliases, EXECUTE actions, BY associations, FIELDS.</summary>
    private void EmlReferences(FileState f, List<AbstractToken> tokens, BehaviorDefinition? pool)
    {
        BehaviorDefinition? bdef = null;
        string? root = null;
        string? entity = null;
        string? fieldEntity = null;
        string? operation = null;
        for (var i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            var upper = t.GetUpperStr();
            var previous = i > 0 ? tokens[i - 1].GetUpperStr() : "";
            if (t.GetStart() is VirtualPosition)
            {
                continue;
            }

            // the types of what goes in and out: WITH/FROM a table of the entity (with %target for CREATE BY \_assoc),
            // RESULT DATA(x) rows of the entity read (the target when read by an association), FAILED DATA(x) the responses
            switch (upper)
            {
                case "CREATE" or "UPDATE" or "DELETE" or "EXECUTE" or "READ" when previous != "FOR":
                    operation = upper;
                    break;
                case "WITH" or "FROM" when i + 1 < tokens.Count && entity != null && RapEntity(entity, null, null, requireKnown: true) is { } known:
                    var target = operation == "CREATE" && fieldEntity != null ? fieldEntity : null;
                    _expectedAt[tokens[i + 1]] = new RapShape(known, RapForm.Table, target);
                    break;
                case "RESULT" or "LINK" when previous != "BY":
                    var read = fieldEntity ?? entity;
                    EmlInlineShape(f, tokens, i, read == null ? null : RapEntity(read, null, null, requireKnown: true), bdef);
                    break;
                case "FAILED" or "REPORTED" or "MAPPED":
                    EmlInlineShape(f, tokens, i, root ?? entity, bdef);
                    break;
            }

            switch (upper)
            {
                case "OF" when previous is "ENTITIES" or "LOCKS" or "RESPONSE" && i + 1 < tokens.Count:
                    var rootToken = tokens[++i];
                    if (IsName(rootToken.GetStr()))
                    {
                        root = rootToken.GetStr();
                        bdef = _registry?.GetObject("BDEF", root) as BehaviorDefinition;
                        f.Add(FileState.RangeOf(rootToken), EntitySymbol(root), SymbolRole.UnspecifiedSymbolRole);
                    }

                    break;
                case "ENTITY" when previous != "FOR":
                    var j = i + 1;
                    while (j < tokens.Count && tokens[j].GetUpperStr() is "IN" or "LOCAL" or "MODE")
                    {
                        j++;
                    }

                    if (j >= tokens.Count || !IsName(tokens[j].GetStr()))
                    {
                        break;
                    }

                    var named = tokens[j];
                    entity = RapEntity(named.GetStr(), bdef, pool, requireKnown: root != null);
                    fieldEntity = null;
                    if (entity != null)
                    {
                        f.Add(FileState.RangeOf(named), EntitySymbol(entity), SymbolRole.UnspecifiedSymbolRole);
                    }

                    i = j;
                    while (i + 1 < tokens.Count && IsAssociationToken(tokens[i + 1]) && tokens[i + 1] is var association && entity != null)
                    {
                        i++;
                        AssociationReference(f, association, ref entity);
                    }

                    break;
                case "EXECUTE" when i + 1 < tokens.Count:
                    fieldEntity = null;
                    var action = tokens[++i];
                    if (BehaviorMember(entity, action.GetStr()) is { } a)
                    {
                        f.Add(FileState.RangeOf(action), a, SymbolRole.UnspecifiedSymbolRole);
                    }

                    break;
                case "BY":
                    fieldEntity = entity;
                    while (i + 1 < tokens.Count && IsAssociationToken(tokens[i + 1]) && tokens[i + 1] is var association && fieldEntity != null)
                    {
                        i++;
                        AssociationReference(f, association, ref fieldEntity);
                    }

                    break;
                case "CREATE" or "UPDATE" or "DELETE" or "RESULT" or "FROM" or "LINK":
                    if (previous != "BY")
                    {
                        fieldEntity = null;
                    }

                    break;
                case "FIELDS" when i + 1 < tokens.Count && tokens[i + 1].GetStr() == "(":
                    i += 2;
                    for (; i < tokens.Count && tokens[i].GetStr() != ")"; i++)
                    {
                        if (MemberSymbol(fieldEntity ?? entity, tokens[i].GetStr()) is { } field && tokens[i].GetStart() is not VirtualPosition)
                        {
                            f.Add(FileState.RangeOf(tokens[i]), field, SymbolRole.UnspecifiedSymbolRole);
                        }
                    }

                    break;
            }
        }
    }

    /// <summary>
    /// Field names in ABAP SQL (<c>SELECT travel_id FROM ztravel WHERE …</c>, <c>t~field</c>): the fields of the tables and CDS
    /// entities in the sources. Only names the entity is known to have are linked.
    /// </summary>
    private void SqlFieldReferences(FileState f, StatementNode s, List<AbstractToken> tokens)
    {
        var tables = s.FindAllExpressionsRecursive<Ex.DatabaseTable>();
        if (tables.Count == 0)
        {
            return;
        }

        var byAlias = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var names = new List<string>();
        foreach (var table in tables)
        {
            var name = table.ConcatTokens().Replace(" ", "", StringComparison.Ordinal);
            if (!IsName(name) || !IsProjectEntity(name))
            {
                continue;
            }

            names.Add(name);
            byAlias.TryAdd(name, name);
            var at = tokens.IndexOf(table.GetLastToken());
            if (at >= 0 && at + 2 < tokens.Count && tokens[at + 1].GetUpperStr() == "AS")
            {
                byAlias.TryAdd(tokens[at + 2].GetStr(), name);
            }
        }

        if (names.Count == 0)
        {
            return;
        }

        foreach (var field in s.FindAllExpressionsRecursive<Ex.SQLFieldName>())
        {
            var t = field.GetFirstToken();
            if (t.GetStart() is VirtualPosition)
            {
                continue;
            }

            var text = t.GetStr();
            var tilde = text.IndexOf('~', StringComparison.Ordinal);
            string? entity;
            var column = text;
            var offset = 0;
            if (tilde > 0)
            {
                entity = byAlias.GetValueOrDefault(text[..tilde]);
                column = text[(tilde + 1)..];
                offset = tilde + 1;
            }
            else
            {
                entity = tables.Count == 1 ? names[0] : null;
            }

            if (entity != null && column != "*" && MemberSymbol(entity, column) is { } member)
            {
                f.Add([t.GetRow() - 1, t.GetCol() - 1 + offset, t.GetCol() - 1 + text.Length], member, SymbolRole.UnspecifiedSymbolRole);
            }
        }
    }

    /// <summary><c>\_Booking</c>: the lexer makes it an AssociationName only without a blank before the backslash.</summary>
    private static bool IsAssociationToken(AbstractToken t) => t.GetStr().Length > 1 && t.GetStr()[0] == '\\';

    private void AssociationReference(FileState f, AbstractToken association, ref string? entity)
    {
        var name = association.GetStr().TrimStart('\\');
        if (MemberSymbol(entity, name) is { } a)
        {
            f.Add([association.GetRow() - 1, association.GetCol(), association.GetCol() + name.Length], a, SymbolRole.UnspecifiedSymbolRole);
        }

        entity = AssociationTarget(entity, name);
    }
}
