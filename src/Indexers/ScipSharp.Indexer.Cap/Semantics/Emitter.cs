using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>
/// Pass 2: walks the syntax tree of one model file and emits definition and reference occurrences (plus symbol
/// information for what the file defines) into a SCIP document.
/// </summary>
internal sealed partial class Emitter
{
    private const int MaxDepth = 400;

    private readonly CapModel _model;
    private readonly I18nCatalog _i18n;
    private readonly SymbolInfos _infos;
    private readonly ModelFile _file;
    private readonly DocumentBuilder _doc;
    private readonly SymbolRegistry _registry;
    private readonly AppliedAnnotations _applied;
    private int _depth;

    /// <summary>The element whose default/value is being emitted (for <c>#enum</c> symbols).</summary>
    private Member? _enumContext;

    /// <summary>The member the last path of the current expression sequence resolved to (for <c>x = #enum</c>).</summary>
    private Member? _lastPath;

    private Emitter(CapModel model, I18nCatalog i18n, SymbolInfos infos, ModelFile file, DocumentBuilder doc, SymbolRegistry registry, AppliedAnnotations applied)
    {
        _applied = applied;
        _registry = registry;
        _model = model;
        _i18n = i18n;
        _infos = infos;
        _file = file;
        _doc = doc;
    }

    public static Document Emit(CapModel model, I18nCatalog i18n, SymbolInfos infos, SymbolRegistry registry, AppliedAnnotations applied, ModelFile file)
    {
        var doc = new DocumentBuilder(file.RelativePath, file.IsCsn ? "JSON" : "CDS", file.Source, registry);
        var emitter = new Emitter(model, i18n, infos, file, doc, registry, applied);
        emitter.EmitStatements(file.Syntax.Statements, null);
        return doc.Build();
    }

    /// <summary>
    /// A first walk over a file that only records which vocabulary annotations are applied to which definitions and
    /// elements (so that annotation paths such as <c>'@UI.FieldGroup#Details'</c> can find their target in any file).
    /// </summary>
    public static void CollectAnnotations(CapModel model, I18nCatalog i18n, SymbolInfos infos, AppliedAnnotations applied, ModelFile file)
    {
        var registry = new SymbolRegistry();
        var doc = new DocumentBuilder(file.RelativePath, "", file.Source, registry) { Discard = true };
        new Emitter(model, i18n, infos, file, doc, registry, applied).EmitStatements(file.Syntax.Statements, null);
    }

    private bool Enter()
    {
        if (_depth >= MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return false;
        }

        _depth++;
        return true;
    }

    private void Leave() => _depth--;

    // ---------------------------------------------------------------------------------------------------------
    // Occurrences
    // ---------------------------------------------------------------------------------------------------------

    private void Reference(TextSpan span, string symbol, object? target, SymbolRole access = SymbolRole.UnspecifiedSymbolRole) =>
        _doc.Add(span, symbol, access, target);

    private void Define(TextSpan span, string symbol, object target, TextSpan enclosing)
    {
        if (symbol.Length == 0)
        {
            return;
        }

        _doc.Add(span, symbol, SymbolRole.Definition, target, enclosing);
        _doc.AddInfo(symbol, () => _infos.Create(symbol, target));
    }

    private void AddGeneratedInfo(object generated)
    {
        var symbol = generated switch
        {
            Def g => g.Symbol,
            Member g => g.Symbol,
            _ => "",
        };
        if (symbol.Length > 0)
        {
            _doc.AddInfo(symbol, () => _infos.Create(symbol, generated));
        }
    }

    private void Unresolved(TextSpan span, string name)
    {
        if (!_doc.Discard && _registry.Unresolved.Count < 100_000)
        {
            _registry.Unresolved.Add($"{_file.RelativePath}:{_file.Source.Position(span.Start).Line + 1}: {name}");
        }
    }

    private void References(List<ResolvedPart> parts, object? read = null)
    {
        foreach (var p in parts)
        {
            Reference(p.Span, p.Symbol, p.Target, read is not null && ReferenceEquals(p.Target, read) ? SymbolRole.ReadAccess : SymbolRole.UnspecifiedSymbolRole);
        }
    }

    /// <summary>
    /// Emits the parts of <paramref name="name"/>. With <paramref name="source"/> (the <c>from</c> of a query or <c>projection on</c>)
    /// the entity the whole name resolves to is read: the part naming it gets <see cref="SymbolRole.ReadAccess"/>. A path to an
    /// association (<c>Books:author</c>) reads the association's target, which has no occurrence there, so nothing is marked.
    /// </summary>
    private object? EmitName(Name? name, Scope scope, bool source = false)
    {
        if (name is null)
        {
            return null;
        }

        var parts = new List<ResolvedPart>();
        var target = _model.ResolveName(name, scope, parts);
        References(parts, source && target is Def { Kind: DefinitionKind.Entity } ? target : null);
        if (target is null)
        {
            Unresolved(name.Span, name.ToString());
        }

        return target;
    }

    // ---------------------------------------------------------------------------------------------------------
    // Statements
    // ---------------------------------------------------------------------------------------------------------

    private void EmitStatements(List<Statement> statements, Def? enclosing)
    {
        if (!Enter())
        {
            return;
        }

        foreach (var statement in statements)
        {
            switch (statement)
            {
                case NamespaceStatement ns:
                    EmitNamespace(ns);
                    break;
                case UsingStatement u:
                    EmitUsing(u);
                    break;
                case DefinitionStatement d:
                    EmitDefinition(d, enclosing);
                    break;
                case ExtendStatement x:
                    EmitExtend(x, enclosing);
                    break;
                case AnnotateStatement a:
                    EmitAnnotate(a, enclosing);
                    break;
            }
        }

        Leave();
    }

    private void EmitNamespace(NamespaceStatement ns)
    {
        var full = ns.Name.Text;
        var target = new NamespaceRef(full, _file.Package);
        Define(ns.Name.Span, _model.NamespaceSymbol(full, _file.Package), target, ns.Span);
        AddNamespaceInfos(full);
    }

    /// <summary>Symbol information for the namespaces enclosing <paramref name="fullName"/> (and itself).</summary>
    private void AddNamespaceInfos(string fullName)
    {
        var name = fullName;
        while (name.Length > 0)
        {
            if (!_model.Defs.ContainsKey(name))
            {
                var symbol = _model.NamespaceSymbol(name, _file.Package);
                var target = new NamespaceRef(name, _file.Package);
                _doc.AddInfo(symbol, () => _infos.Create(symbol, target));
            }

            var dot = name.LastIndexOf('.');
            name = dot < 0 ? "" : name[..dot];
        }
    }

    private void EmitUsing(UsingStatement u)
    {
        var scope = new Scope(_file, null);
        var imported = _file.Imports.TryGetValue(u, out var files) && files.Count > 0 ? files[0].Package : null;
        foreach (var item in u.Items)
        {
            var parts = new List<ResolvedPart>();
            _model.ResolveName(item.Name, scope, parts, imported);
            References(parts);
            if (item.Alias is { } alias && parts.Count == item.Name.Parts.Count && parts.Count > 0)
            {
                Reference(alias.Span, parts[^1].Symbol, parts[^1].Target);
            }
        }
    }

    private void EmitDefinition(DefinitionStatement d, Def? enclosing)
    {
        if (!_model.DefBySyntax.TryGetValue(d, out var def) || !Enter())
        {
            return;
        }

        var scope = new Scope(_file, enclosing ?? def.Parent);
        EmitDefinitionNamePrefix(d, def);
        Define(d.Name.Last.Span, def.Symbol, def, d.Span);
        foreach (var exposed in def.AutoExposed)
        {
            _doc.AddInfo(exposed.Symbol, () => _infos.Create(exposed.Symbol, exposed));
        }

        if (def.Syntax == d)
        {
            foreach (var generated in def.Generated)
            {
                AddGeneratedInfo(generated);
            }
        }

        var primary = def.Syntax == d;
        var self = CapModel.ElementScope(def);
        EmitAnnotations(d.Annotations, self, scope, def);
        foreach (var p in d.Parameters)
        {
            if (primary && _model.MemberByDecl.TryGetValue(p, out var pm))
            {
                EmitElement(pm, p, scope, self);
            }
        }

        foreach (var include in d.Includes)
        {
            EmitName(include, scope);
        }

        foreach (var e in d.Elements ?? [])
        {
            if (primary && _model.MemberByDecl.TryGetValue(e, out var m))
            {
                EmitElement(m, e, scope, self);
            }
        }

        if (d.Type is { } type)
        {
            EmitType(type, scope, self, null, def);
        }

        foreach (var v in d.Enum ?? [])
        {
            EmitEnumValue(v, scope, self);
        }

        if (d.Query is { } query)
        {
            EmitQuery(def, query, scope, null);
        }

        foreach (var a in d.Actions)
        {
            if (_model.ActionByDecl.TryGetValue(a, out var am))
            {
                EmitAction(am, a, scope, self);
            }
        }

        if (d.Action is { } action)
        {
            EmitAnnotations(action.Annotations, self, scope, def);
            foreach (var p in action.Parameters)
            {
                if (_model.MemberByDecl.TryGetValue(p, out var pm))
                {
                    EmitElement(pm, p, scope, self);
                }
            }

            if (action.Returns is { } returns)
            {
                EmitType(returns, scope, self, null, def);
            }
        }

        if (d.Body is { } body)
        {
            EmitStatements(body, def);
        }

        Leave();
    }

    /// <summary>References for the namespace (or definition) prefixes of a dotted definition name.</summary>
    private void EmitDefinitionNamePrefix(DefinitionStatement d, Def def)
    {
        if (d.Name.Parts.Count < 2)
        {
            if (def.FullName.Contains('.', StringComparison.Ordinal))
            {
                AddNamespaceInfos(def.FullName[..def.FullName.LastIndexOf('.')]);
            }

            return;
        }

        var segments = def.FullName.Split('.');
        var offset = segments.Length - d.Name.Parts.Count;
        for (var i = 0; i < d.Name.Parts.Count - 1; i++)
        {
            var prefix = string.Join('.', segments.Take(offset + i + 1));
            if (_model.Defs.TryGetValue(prefix, out var pd))
            {
                Reference(d.Name.Parts[i].Span, pd.Symbol, pd);
            }
            else
            {
                Reference(d.Name.Parts[i].Span, _model.NamespaceSymbol(prefix, def.File.Package), new NamespaceRef(prefix, def.File.Package));
            }
        }

        AddNamespaceInfos(def.FullName[..def.FullName.LastIndexOf('.')]);
    }

    private void EmitElement(Member m, ElementDecl e, Scope scope, ExprScope exprScope)
    {
        if (!Enter())
        {
            return;
        }

        Define(e.Name.Span, m.Symbol, m, e.Span);
        foreach (var generated in m.Generated)
        {
            AddGeneratedInfo(generated);
        }

        EmitAnnotations(e.Annotations, exprScope, scope, m);
        if (e.Type is { } type)
        {
            EmitType(type, scope, exprScope, m, m.Owner);
        }

        var outerContext = _enumContext;
        _enumContext = m;
        if (e.Default is { } d)
        {
            EmitExpr(d, exprScope, scope);
        }

        if (e.Value is { } v)
        {
            EmitExpr(v, exprScope, scope);
        }

        _enumContext = outerContext;

        foreach (var value in e.Enum ?? [])
        {
            EmitEnumValue(value, scope, exprScope);
        }

        Leave();
    }

    private void EmitEnumValue(EnumValue v, Scope scope, ExprScope exprScope)
    {
        if (_model.EnumByDecl.TryGetValue(v, out var m))
        {
            Define(v.Name.Span, m.Symbol, m, v.Span);
        }

        EmitAnnotations(v.Annotations, exprScope, scope, _model.EnumByDecl.GetValueOrDefault(v));
        if (v.Value is { } value)
        {
            EmitExpr(value, exprScope, scope);
        }
    }

    private void EmitChildren(List<ElementDecl> elements, Scope scope, ExprScope exprScope)
    {
        foreach (var child in elements)
        {
            if (_model.MemberByDecl.TryGetValue(child, out var cm))
            {
                EmitElement(cm, child, scope, exprScope);
            }
        }
    }

    private void EmitType(TypeExpr type, Scope scope, ExprScope exprScope, Member? owner, Def def)
    {
        if (!Enter())
        {
            return;
        }

        switch (type)
        {
            case NamedType named:
                EmitName(named.Name, scope);
                break;
            case AssociationType a:
                var target = EmitName(a.Target, scope);
                if (a.InlineTarget is { } inline)
                {
                    EmitChildren(inline, scope, owner is null ? exprScope : CapModel.ElementScope(owner));
                }

                if (a.On is { } on)
                {
                    EmitExpr(on, exprScope, scope);
                }

                var targetScope = target is Def td ? CapModel.ElementScope(td, exprScope) : null;
                if (targetScope is not null)
                {
                    foreach (var key in a.ForeignKeys ?? [])
                    {
                        EmitExpr(key.Path, targetScope, scope);
                    }

                    if (a.Filter is { } filter)
                    {
                        EmitExpr(filter, targetScope, scope);
                    }
                }

                break;
            case ArrayType arr:
                EmitType(arr.Item, scope, exprScope, owner, def);
                break;
            case StructType st:
                EmitChildren(st.Elements, scope, exprScope);
                break;
            case ProjectionType p:
                EmitQuery(def, p.Query, scope, null);
                break;
        }

        Leave();
    }

    private void EmitAction(Member action, ActionDecl a, Scope scope, ExprScope self)
    {
        Define(a.Name.Span, action.Symbol, action, a.Span);
        EmitAnnotations(a.Annotations, self, scope, action);
        foreach (var p in a.Parameters)
        {
            if (_model.MemberByDecl.TryGetValue(p, out var pm))
            {
                EmitElement(pm, p, scope, self);
            }
        }

        if (a.Returns is { } returns)
        {
            EmitType(returns, scope, self, null, action.Owner);
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // extend / annotate
    // ---------------------------------------------------------------------------------------------------------

    private static object? Container(object? target, CapModel model) => target switch
    {
        Def d => d,
        Member m => model.NavigateTarget(m) ?? m,
        _ => null,
    };

    private void EmitExtend(ExtendStatement x, Def? enclosing)
    {
        if (!Enter())
        {
            return;
        }

        var scope = new Scope(_file, enclosing);
        var target = EmitName(x.Target, scope);
        var container = Container(target, _model);
        var def = target as Def ?? (target as Member)?.Owner;
        var self = container is null ? new ExprScope(null) : CapModel.ElementScope(container);
        EmitAnnotations(x.Annotations, self, scope, target);
        foreach (var include in x.Includes)
        {
            EmitName(include, scope);
        }

        EmitChildren(x.Elements, scope, self);
        foreach (var a in x.Actions)
        {
            if (_model.ActionByDecl.TryGetValue(a, out var am))
            {
                EmitAction(am, a, scope, self);
            }
        }

        foreach (var v in x.EnumValues)
        {
            EmitEnumValue(v, scope, self);
        }

        if (x.Columns.Count > 0 && def is not null)
        {
            _model.MembersOf(def);
            var qs = def.Query is SelectQuery sq ? _model.QueryScope(def, sq, def.Scope) : self;
            EmitColumns(x.Columns, qs, scope, def);
        }

        if (x.Definitions.Count > 0)
        {
            EmitStatements(x.Definitions, target as Def ?? enclosing);
        }

        Leave();
    }

    private void EmitAnnotate(AnnotateStatement a, Def? enclosing)
    {
        if (!Enter())
        {
            return;
        }

        var scope = new Scope(_file, enclosing);
        var target = EmitName(a.Target, scope);
        var def = target as Def ?? (target as Member)?.Owner;
        object? siblings = target switch
        {
            Def d => d,
            Member m when a.Target.ElementPath.Count == 0 => Container(m, _model),
            Member { Parent: { } parent } => parent,
            Member m => m.Owner,
            _ => null,
        };
        var self = siblings is null ? new ExprScope(null) : CapModel.ElementScope(siblings);
        // `annotate S.Books.texts with @…` names the entity an association leads to, not the association element.
        var owner = target is Member { Kind: MemberKind.Element } tm && a.Target.ElementPath.Count == 0 && _model.NavigateTarget(tm) is Def targetDef ? targetDef : target;
        EmitAnnotations(a.Annotations, self, scope, owner);
        if (Container(target, _model) is { } container)
        {
            EmitAnnotatedElements(a.Elements, container, CapModel.ElementScope(container), scope);
        }
        else
        {
            foreach (var e in a.Elements)
            {
                EmitAnnotations(e.Annotations, self, scope, null);
            }
        }

        foreach (var action in a.Actions)
        {
            var am = def is null ? null : CapModel.FindAction(def, action.Name.Text);
            if (am is not null)
            {
                Reference(action.Name.Span, am.Symbol, am);
            }

            EmitAnnotations(action.Annotations, self, scope, am);
            foreach (var p in action.Parameters)
            {
                var pm = am?.Children.FirstOrDefault(c => c.Name == p.Name.Text);
                if (pm is not null)
                {
                    Reference(p.Name.Span, pm.Symbol, pm);
                }

                EmitAnnotations(p.Annotations, self, scope, pm);
            }
        }

        foreach (var p in a.Parameters)
        {
            var pm = def?.Parameters.FirstOrDefault(c => c.Name == p.Name.Text);
            if (pm is not null)
            {
                Reference(p.Name.Span, pm.Symbol, pm);
            }

            EmitAnnotations(p.Annotations, self, scope, pm);
        }

        Leave();
    }

    private void EmitAnnotatedElements(List<AnnotatedElement> elements, object container, ExprScope self, Scope scope)
    {
        if (!Enter())
        {
            return;
        }

        foreach (var e in elements)
        {
            var parts = new List<ResolvedPart>();
            var m = _model.FindElement(container, e.Name.Text, parts, e.Name.Span);
            References(parts);
            if (m is null)
            {
                Unresolved(e.Name.Span, e.Name.Text);
            }
            EmitAnnotations(e.Annotations, self, scope, m);
            if (e.Elements.Count > 0 && m is not null && Container(m, _model) is { } nested)
            {
                // Paths in annotations of sub-elements are relative to the structure, then to the outer scope.
                var inner = CapModel.ElementScope(nested);
                inner.Sources.AddRange(self.Sources);
                EmitAnnotatedElements(e.Elements, nested, inner, scope);
            }
        }

        Leave();
    }

    // ---------------------------------------------------------------------------------------------------------
    // Annotations
    // ---------------------------------------------------------------------------------------------------------

    private void EmitI18nReferences(TextSpan span)
    {
        var raw = _file.Source.Slice(span.Start, span.End);
        foreach (var (start, key) in I18nCatalog.References(raw))
        {
            if (_i18n.Lookup(_file.Directory, key) is { } hit)
            {
                var symbol = I18nCatalog.Symbol(hit.File.Package, key);
                Reference(new TextSpan(span.Start + start, span.Start + start + key.Length), symbol, new I18nTarget(hit.File, hit.Entry));
            }
        }
    }

    // ---------------------------------------------------------------------------------------------------------
    // Queries and expressions
    // ---------------------------------------------------------------------------------------------------------

    private void EmitQuery(Def? def, Query query, Scope scope, ExprScope? outer)
    {
        if (!Enter())
        {
            return;
        }

        switch (query)
        {
            case SetQuery set:
                foreach (var q in set.Queries)
                {
                    EmitQuery(def, q, scope, outer);
                }

                break;
            case SelectQuery select:
                EmitSelect(def, select, scope, outer);
                break;
        }

        Leave();
    }

    private void EmitSelect(Def? def, SelectQuery q, Scope scope, ExprScope? outer)
    {
        if (def is not null)
        {
            _model.MembersOf(def);
        }

        var qs = _model.QueryScope(def, q, scope, outer);
        foreach (var source in q.Sources)
        {
            var target = EmitName(source.Entity, scope, source: true);
            var container = Container(target, _model);
            if (source.Alias is { } alias && target is Def td)
            {
                Reference(alias.Span, td.Symbol, td);
            }

            if (source.Filter is { } filter && container is not null)
            {
                EmitExpr(filter, CapModel.ElementScope(container, qs), scope);
            }

            foreach (var arg in source.Arguments ?? [])
            {
                EmitExpr(arg, qs, scope);
            }

            if (source.SubQuery is { } sub)
            {
                EmitQuery(null, sub, scope, outer);
            }

            if (source.On is { } on)
            {
                EmitExpr(on, qs, scope);
            }
        }

        foreach (var mixin in q.Mixins)
        {
            if (qs.Mixins.TryGetValue(mixin.Element.Name.Text, out var m) && m.Decl == mixin.Element)
            {
                EmitElement(m, mixin.Element, scope, qs);
            }
        }

        if (q.Columns is { } columns)
        {
            EmitColumns(columns, qs, scope, def);
        }

        if (qs.Primary is { } primary)
        {
            foreach (var name in q.Excluding)
            {
                if (_model.FindElement(primary, name.Text) is { } m)
                {
                    Reference(name.Span, m.Symbol, m);
                }
            }
        }

        foreach (var clause in q.Clauses)
        {
            EmitExpr(clause, qs, scope);
        }
    }

    private void EmitColumns(List<Column> columns, ExprScope qs, Scope scope, Def? def)
    {
        if (!Enter())
        {
            return;
        }

        var self = def is null ? qs : CapModel.ElementScope(def);
        foreach (var c in columns)
        {
            if (c.Kind == ColumnKind.Star)
            {
                continue;
            }

            EmitAnnotations(c.Annotations, self, scope, _model.ColumnMembers.GetValueOrDefault(c));
            object? origin = null;
            var declaresElement = c.Type is not null && c.Alias is null && c.Path is { Steps.Count: 1 };
            if (c.Expression is PathExpr { IsFunctionCall: false } path)
            {
                var parts = new List<ResolvedPart>();
                origin = _model.ResolvePath(path, qs, parts, (f, fs) => EmitExpr(f, fs, scope));
                References(parts);

                // `name : Type` / `name : Association to X on …` may declare a new element of the projection.
                if (origin is null && !declaresElement && !path.Steps[0].Name.Text.StartsWith('$'))
                {
                    Unresolved(path.Span, string.Join('.', path.Steps.Select(s => s.Name.Text)));
                }
            }
            else if (c.Expression is { } e)
            {
                EmitExpr(e, qs, scope);
            }

            if (_model.ColumnMembers.TryGetValue(c, out var member) && !_model.ReusedColumns.Contains(c))
            {
                var span = c.Alias?.Span ?? c.Path?.Steps[^1].Name.Span ?? TextSpan.None;
                Define(span, member.Symbol, member, c.Span);
            }

            if (c.Type is { } type && def is not null)
            {
                EmitType(type, scope, declaresElement ? self : qs, null, def);
            }

            EmitName(c.RedirectedTo, scope);
            if (c.Nested is { } nested)
            {
                var target = origin switch
                {
                    Member m => _model.NavigateTarget(m),
                    Def d => d,
                    _ => null,
                };
                var inner = target is null ? new ExprScope(null) { Outer = qs } : CapModel.ElementScope(target, qs);
                EmitColumns(nested, inner, scope, def);
                if (target is not null)
                {
                    foreach (var name in c.Excluding)
                    {
                        if (_model.FindElement(target, name.Text) is { } m)
                        {
                            Reference(name.Span, m.Symbol, m);
                        }
                    }
                }
            }
        }

        Leave();
    }

    private void EmitExpr(Expr expr, ExprScope scope, Scope names)
    {
        if (!Enter())
        {
            return;
        }

        switch (expr)
        {
            case PathExpr path when path.IsFunctionCall:
                foreach (var arg in path.Steps[0].Arguments ?? [])
                {
                    EmitExpr(arg, scope, names);
                }

                foreach (var (_, value) in path.Steps[0].NamedArguments ?? [])
                {
                    EmitExpr(value, scope, names);
                }

                break;
            case PathExpr path:
                var parts = new List<ResolvedPart>();
                var resolved = _model.ResolvePath(path, scope, parts, (f, fs) => EmitExpr(f, fs, names));
                References(parts);
                if (resolved is null && !path.Steps[0].Name.Text.StartsWith('$'))
                {
                    Unresolved(path.Span, string.Join('.', path.Steps.Select(s => s.Name.Text)));
                }

                _lastPath = resolved as Member;
                break;
            case LiteralExpr { Text: "#" } symbol:
                EmitEnumSymbol(symbol.Span);
                break;
            case ParamRefExpr param:
                EmitParameterRef(param, scope);
                break;
            case SequenceExpr seq:
                var outerLast = _lastPath;
                _lastPath = null;
                foreach (var item in seq.Items)
                {
                    EmitExpr(item, scope, names);
                }

                _lastPath = outerLast;
                break;
            case ListExpr list:
                foreach (var item in list.Items)
                {
                    EmitExpr(item, scope, names);
                }

                break;
            case QueryExpr q:
                EmitQuery(null, q.Query, names, scope);
                break;
            case CastExpr cast:
                EmitExpr(cast.Operand, scope, names);
                if (cast.Type is NamedType nt)
                {
                    EmitName(nt.Name, names);
                }

                break;
        }

        Leave();
    }

    /// <summary><c>#name</c>: an enum value of the element compared with (<c>status = #open</c>) or being defined (<c>default #open</c>).</summary>
    private void EmitEnumSymbol(TextSpan span)
    {
        if (span.End - span.Start < 2)
        {
            return;
        }

        var name = _file.Source.Slice(span.Start + 1, span.End);
        foreach (var candidate in new[] { _lastPath, _enumContext })
        {
            if (candidate is not null && _model.FindEnumValue(candidate, name) is { } value)
            {
                Reference(new TextSpan(span.Start + 1, span.End), value.Symbol, value);
                return;
            }
        }
    }

    private void EmitParameterRef(ParamRefExpr param, ExprScope scope)
    {
        Def? owner = null;
        for (var s = scope; s is not null && owner is null; s = s.Outer)
        {
            owner = s.ParameterOwner ?? s.Self as Def;
        }

        var first = param.Path.Steps[0];
        var p = owner?.Parameters.FirstOrDefault(x => x.Name == first.Name.Text);
        if (p is not null)
        {
            Reference(first.Name.Span, p.Symbol, p);
        }
    }
}
