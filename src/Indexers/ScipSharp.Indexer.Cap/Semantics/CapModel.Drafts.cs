using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>
/// Definition-level annotations that change the model (<c>@fiori.draft.enabled</c>, <c>@odata.draft.enabled</c>,
/// <c>@cds.redirection.target</c>) and the elements CAP generates for them: <c>ID_texts</c> of texts entities and the
/// draft elements of draft-enabled service entities.
/// </summary>
internal sealed partial class CapModel
{
    /// <summary>The draft administrative data entity CAP adds for draft-enabled services.</summary>
    public const string DraftAdministrativeData = "DRAFT.DraftAdministrativeData";

    /// <summary>Elements of <c>DRAFT.DraftAdministrativeData</c> (as visible in the OData metadata of draft-enabled CAP services).</summary>
    private static readonly string[] DraftAdministrativeDataElements =
    [
        "DraftUUID", "CreationDateTime", "CreatedByUser", "DraftIsCreatedByMe", "LastChangeDateTime", "LastChangedByUser",
        "InProcessByUser", "DraftIsProcessedByMe",
    ];

    /// <summary>Annotations of definitions: their own, plus those of <c>annotate X with @…</c> and <c>extend X with @…</c>.</summary>
    private readonly Dictionary<Def, List<Annotation>> _defAnnotations = [];

    private void CollectDefAnnotations()
    {
        foreach (var def in Defs.Values)
        {
            if (def.Syntax is { Annotations.Count: > 0 } s && DefBySyntax.GetValueOrDefault(s) == def)
            {
                AnnotationsOf(def).AddRange(s.Annotations);
            }
        }

        foreach (var file in _loader.Files)
        {
            foreach (var (statement, scope) in AllStatements(file, file.Syntax.Statements, null, 0))
            {
                var (target, annotations) = statement switch
                {
                    AnnotateStatement { Target.ElementPath.Count: 0 } a => (a.Target, a.Annotations),
                    ExtendStatement { Target.ElementPath.Count: 0 } x => (x.Target, x.Annotations),
                    _ => (null, null),
                };
                if (target is not null && annotations is { Count: > 0 } && ResolveDefOnly(target, scope) is { } def)
                {
                    AnnotationsOf(def).AddRange(annotations);
                }
            }
        }
    }

    private List<Annotation> AnnotationsOf(Def def)
    {
        if (!_defAnnotations.TryGetValue(def, out var list))
        {
            _defAnnotations[def] = list = [];
        }

        return list;
    }

    /// <summary>The value of a boolean definition annotation (<c>@x</c> or <c>@x: true</c> → true, <c>@x: false</c> → false), else null.</summary>
    public bool? FlagAnnotation(Def def, string name)
    {
        bool? result = null;
        if (_defAnnotations.TryGetValue(def, out var list))
        {
            foreach (var a in list)
            {
                if (a.NameText == name)
                {
                    result = a.Value switch
                    {
                        null => true,
                        LiteralValue { Text: "true" } => true,
                        LiteralValue { Text: "false" } => false,
                        _ => result,
                    };
                }
            }
        }

        return result;
    }

    /// <summary>The single-source projection chain of a definition (itself first), bounded.</summary>
    private IEnumerable<Def> ProjectionChain(Def def)
    {
        var seen = new HashSet<Def>();
        for (var d = def; d is not null && seen.Add(d) && seen.Count < 32;)
        {
            yield return d;
            d = ProjectionSource(d);
        }
    }

    /// <summary>The entity an auto-exposed entity or single-source projection is based on.</summary>
    public Def? ProjectionSource(Def d) =>
        d.ExposedFrom ?? (d.Query is SelectQuery { Sources.Count: 1 } q && q.Sources[0].Entity is { ElementPath.Count: 0 } n ? ResolveDefOnly(n, d.Scope) : null);

    /// <summary>
    /// Is <paramref name="def"/> annotated <c>@fiori.draft.enabled</c> (directly or on an entity it projects, or on a
    /// projection of it)? CAP then gives its texts entity a <c>ID_texts</c> key.
    /// </summary>
    private HashSet<Def> FioriDraftEnabled()
    {
        var result = new HashSet<Def>();
        foreach (var (def, _) in _defAnnotations)
        {
            if (FlagAnnotation(def, "fiori.draft.enabled") == true)
            {
                result.UnionWith(ProjectionChain(def));
            }
        }

        return result;
    }

    /// <summary>
    /// Draft-enabled service entities (<c>@odata.draft.enabled</c> on the entity or on an entity it projects) and the
    /// composition children reachable from them in the same service get CAP's draft elements.
    /// </summary>
    private void GenerateDraftElements()
    {
        var roots = new List<Def>();
        foreach (var def in Defs.Values)
        {
            if (def.Kind != DefinitionKind.Entity || def.IsPhantom || ServiceOf(def) is null)
            {
                continue;
            }

            foreach (var d in ProjectionChain(def))
            {
                var flag = FlagAnnotation(d, "odata.draft.enabled");
                if (flag is not null)
                {
                    if (flag == true)
                    {
                        roots.Add(def);
                    }

                    break;
                }
            }
        }

        if (roots.Count == 0)
        {
            return;
        }

        var admin = DraftAdministrativeDataDef();
        var nodes = new List<Def>();
        var seen = new HashSet<Def>();
        var queue = new Queue<Def>();
        foreach (var root in roots.OrderBy(r => r.FullName, StringComparer.Ordinal))
        {
            if (seen.Add(root))
            {
                queue.Enqueue(root);
            }
        }

        while (queue.Count > 0 && seen.Count < 10_000)
        {
            var entity = queue.Dequeue();
            nodes.Add(entity);
            foreach (var m in MembersOf(entity))
            {
                if (m.Type is AssociationType { IsComposition: true } && NavigateIn(m, entity) is Def child && child.Kind == DefinitionKind.Entity
                    && ServiceOf(child) == ServiceOf(entity) && seen.Add(child))
                {
                    queue.Enqueue(child);
                }
            }
        }

        foreach (var entity in nodes)
        {
            if (entity.OwnElements.Any(m => m.Name == "IsActiveEntity"))
            {
                continue;
            }

            var holder = entity.Syntax is not null && DefBySyntax.GetValueOrDefault(entity.Syntax) == entity ? entity : ServiceOf(entity)!;
            Member Add(string name, Def? target = null)
            {
                var m = new Member(name, MemberKind.Element, entity, null, entity.File, entity.Scope) { GeneratedTarget = target, GeneratedDoc = "Generated draft element." };
                m.Symbol = MemberSymbol(entity.Symbol, m);
                entity.OwnElements.Add(m);
                holder.Generated.Add(m);
                return m;
            }

            Add("IsActiveEntity");
            Add("HasActiveEntity");
            Add("HasDraftEntity");
            Add("DraftAdministrativeData", admin);
            Add("DraftAdministrativeData_DraftUUID");
            Add("SiblingEntity", entity);
        }

        ClearMemberCaches();
    }

    private Def DraftAdministrativeDataDef()
    {
        if (Defs.TryGetValue(DraftAdministrativeData, out var existing))
        {
            return existing;
        }

        var file = _loader.BuiltinTypesFile ?? _loader.Files.First();
        var def = new Def(DraftAdministrativeData, DefinitionKind.Entity, file, null, null);
        def.Symbol = DefSymbol(def);
        Defs[DraftAdministrativeData] = def;
        AddNamespace("DRAFT", file.Package);
        foreach (var name in DraftAdministrativeDataElements)
        {
            var m = new Member(name, MemberKind.Element, def, null, file, def.Scope) { GeneratedDoc = "Element of the draft administrative data." };
            m.Symbol = MemberSymbol(def.Symbol, m);
            def.OwnElements.Add(m);
        }

        _children = null;
        return def;
    }

    /// <summary>
    /// <c>@cds.redirection.target</c> of a service entity: true makes it the target of auto-redirection even when the
    /// service has several projections of the same entity, false excludes it.
    /// </summary>
    private bool? RedirectionTarget(Def def) => FlagAnnotation(def, "cds.redirection.target");
}
