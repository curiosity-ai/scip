using ScipSharp.Indexer.Sql.Lexing;
using ScipSharp.Indexer.Sql.Syntax;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Sql.Semantics;

/// <summary>SAP HANA: SQLScript assignments, synonyms, CE functions and the HDI artefacts (calculation views, roles, grants).</summary>
internal sealed partial class Binder
{
    private static readonly HashSet<string> CeRelationFunctions = ["CE_COLUMN_TABLE", "CE_JOIN_VIEW", "CE_OLAP_VIEW", "CE_CALC_VIEW"];

    /// <summary>The key of a variable token: <c>:x</c> (SQLScript, PL/SQL bind variables) is the variable <c>x</c>.</summary>
    private string VarKey(Token t) => _v.Normalize(t.Text.StartsWith(':') ? t.Text[1..] : t.Text, quoted: false);

    // ------------------------------------------------------------ SQLScript

    /// <summary>
    /// <c>lt = SELECT ...;</c> / <c>v := expr;</c>. The first assignment to an undeclared name declares a table variable
    /// (a local) whose columns are those of the query; later assignments and <c>:lt</c> references resolve to it.
    /// </summary>
    private void BindAssign(AssignStmt a)
    {
        Shape? shape = null;
        if (a.Query is { } q)
        {
            shape = BindQuery(q, new Scope(null), null);
        }

        var scope = new Scope(null);
        BindExprs(a.Indexes, scope);
        var ceSource = a.Value is { } value ? BindHanaValue(value, scope) : null;
        var info = FindVar(a.Target.Key);
        if (info is null)
        {
            var sym = NewLocal();
            var what = shape is not null ? " = SELECT ..." : " = ...";
            Def(a.Target.Token, sym, Kind.Variable, a.Target.Text, StmtDocs(a.Target.Text + what));
            info = new VarInfo(sym);
            DeclareVar(RoutineCtx() ?? _ctx, a.Target, info);
        }
        else
        {
            Ref(a.Target.Token, info.Symbol, Kind.Variable);
        }

        if (a.Field is { } f && info.Fields?.FirstOrDefault(c => c.Key == f.Key) is { Symbol: { } fs })
        {
            Ref(f.Token, fs, Kind.Field, f.Text);
        }

        if (info.Fields is not null || info.Row is not null || a.Field is not null || a.Indexes.Count > 0)
        {
            return;
        }

        if (shape is not null)
        {
            info.Fields = shape.Columns;
        }
        else if (a.Value is { Items: [VarRef vr] } && vr.Field is null && FindVar(VarKey(vr.Token)) is { } other && other != info)
        {
            info.Fields = other.Fields;
            info.Row = other.Row;
        }
        else if (ceSource is not null)
        {
            info.Row = ceSource;
        }
    }

    /// <summary>Binds an assigned expression; returns the relation of a <c>CE_COLUMN_TABLE("T")</c>-style call.</summary>
    private DbObject? BindHanaValue(Expr value, Scope scope)
    {
        if (value.Items is [FuncCall fc, ..] && fc.Name.Parts.Count == 1 && CeRelationFunctions.Contains(fc.Name.Last.Text.ToUpperInvariant()))
        {
            BindExpr(value, scope);
            return fc.Args.FirstOrDefault() is { Items: [NameRef n] } ? FindRelation(n.Name) : null;
        }

        BindExpr(value, scope);
        return null;
    }

    /// <summary>
    /// <c>CE_*</c> calculation-engine functions: the first argument of <c>CE_COLUMN_TABLE</c>/<c>CE_JOIN_VIEW</c>/...
    /// names a relation; table-variable arguments (<c>:lt</c>) are sources for the quoted column lists.
    /// Returns false when <paramref name="f"/> is not one.
    /// </summary>
    private bool BindCeCall(FuncCall f, Scope scope)
    {
        if (_d != SqlDialect.Hana || f.Name.Parts.Count != 1)
        {
            return false;
        }

        var upper = f.Name.Last.Text.ToUpperInvariant();
        if (!upper.StartsWith("CE_", StringComparison.Ordinal))
        {
            return false;
        }

        var ceScope = new Scope(scope);
        var rest = new List<Expr>();
        for (var i = 0; i < f.Args.Count; i++)
        {
            var arg = f.Args[i];
            if (i == 0 && CeRelationFunctions.Contains(upper) && arg.Items is [NameRef n])
            {
                ceScope.Sources.Add(TableSource(ResolveRelationRef(n.Name, access: SymbolRole.ReadAccess)));
                continue;
            }

            if (arg.Items is [VarRef { Field: null } vr] && ResolveVarRef(vr) is not null && FindVar(VarKey(vr.Token)) is { } info)
            {
                ceScope.Sources.Add(new Source { Key = VarKey(vr.Token), Columns = info.Fields ?? [], Object = info.Row, Opaque = info.Fields is null });
                continue;
            }

            rest.Add(arg);
        }

        BindExprs(rest, ceScope);
        return true;
    }

    /// <summary>The columns of a table-typed parameter (<c>OUT t TABLE (a INT)</c>) as locals; null for other parameters.</summary>
    private List<OutCol>? TableParamFields(ParamDef p)
    {
        if (p.TableColumns.Count == 0)
        {
            return null;
        }

        var fields = new List<OutCol>();
        foreach (var col in p.TableColumns)
        {
            var csym = NewLocal();
            Def(col.Name.Token, csym, Kind.Field, col.Name.Text, [Code(StmtText(col))]);
            fields.Add(new OutCol(col.Name.Key, col.Name.Text, csym));
            if (col.TypeName is { } ctn)
            {
                ResolveTypeRef(ctn);
            }
        }

        return fields;
    }

    // ------------------------------------------------------------ synonyms

    /// <summary>The object a synonym (chain) points to, looked up when needed so that targets defined later resolve.</summary>
    private DbObject? SynonymTarget(DbObject o)
    {
        var cur = o;
        for (var i = 0; i < 8 && cur.SynonymTarget is { } t; i++)
        {
            var from = cur;
            var next = Lookup(ObjectKind.Table, t.Db, t.Schema, t.Name, x => x.Symbol != from.Symbol && x.Symbol != o.Symbol);
            if (next is null)
            {
                return null;
            }

            cur = next;
        }

        return cur == o || cur.Kind == ObjectKind.Synonym ? null : cur;
    }

    private void BindCreateSynonym(CreateSynonymStmt s)
    {
        var (dbId, schemaId, nameId) = Split(s.Name);
        var db = dbId?.Key ?? _db;
        var schema = schemaId?.Key ?? (s.Public ? _v.Normalize("public", quoted: false) : CurrentSchema);
        var descriptors = (SymbolDescriptor[])[.. SchemaDescriptors(db, schema), SymbolNames.Type(nameId.Key)];
        var symbol = Sym(descriptors);
        var targetParts = s.Target is { Parts.Count: > 0 } t ? Split(t) : default;
        var existing = s.Config ? Lookup(ObjectKind.Table, dbId?.Key, schemaId?.Key, nameId.Key, x => x.Kind == ObjectKind.Synonym) : null;
        if (existing is not null)
        {
            symbol = existing.Symbol;
            descriptors = existing.Descriptors;
            (db, schema) = (existing.DbKey, existing.SchemaKey);
        }

        var obj = new DbObject(ObjectKind.Synonym, db, schema, nameId.Key, existing?.Name ?? nameId.Text, descriptors, symbol)
        {
            SynonymTarget = s.Target is { Parts.Count: > 0 } ? (targetParts.Db?.Key, targetParts.Schema?.Key, targetParts.Name.Key) : existing?.SynonymTarget,
            Opaque = true,
        };
        _cat.Add(obj);
        _ever.Add(obj);
        EmitQualifiers((dbId, schemaId, nameId), obj);
        if (existing is not null)
        {
            Ref(nameId.Token, symbol, Kind.TypeAlias, obj.Name);
        }
        else
        {
            var header = (s.Public ? "PUBLIC SYNONYM " : "SYNONYM ") + Qualified(obj) + (s.Target is { } tq ? " FOR " + tq : "");
            Def(nameId.Token, symbol, Kind.TypeAlias, nameId.Text, StmtDocs(header), Range(_stmt));
        }
        if (s.Target is not { Parts.Count: > 0 } target)
        {
            return;
        }

        // The target: a relation (not the synonym itself), else a routine, else an unresolved relation.
        var rel = Lookup(ObjectKind.Table, targetParts.Db?.Key, targetParts.Schema?.Key, targetParts.Name.Key, x => x.Symbol != symbol);
        string? targetSymbol;
        if (rel is not null)
        {
            EmitQualifiers(targetParts, rel);
            Ref(targetParts.Name.Token, rel.Symbol, KindOf(rel), rel.Name);
            targetSymbol = rel.Symbol;
        }
        else if (ResolveRoutineRef(target, -1) is { } routine)
        {
            targetSymbol = routine.Symbol;
        }
        else
        {
            var unresolved = Unresolved(targetParts);
            EmitQualifiers(targetParts, unresolved);
            Ref(targetParts.Name.Token, unresolved.Symbol, Kind.Class, unresolved.Name);
            targetSymbol = unresolved.Symbol;
        }

        Relate(symbol, targetSymbol, reference: true);
    }

    // ------------------------------------------------------------ HDI roles, grants, privileges

    private void BindHdiObjectRefs(HdiObjectRefsStmt s)
    {
        foreach (var schema in s.Schemas)
        {
            var schemaObj = Lookup(ObjectKind.Schema, null, null, schema.Key);
            Ref(schema.Token, schemaObj?.Symbol ?? Sym(SchemaDescriptors(_db, schema.Key)), Kind.Namespace, schema.Text);
        }

        foreach (var (name, type) in s.Objects)
        {
            if (name.Parts.Count == 0)
            {
                continue;
            }

            var routineType = type is "PROCEDURE" or "FUNCTION";
            if (!routineType && FindRelation(name) is not null)
            {
                ResolveRelationRef(name);
            }
            else if (ResolveRoutineRef(name, -1) is null && type is "" or "TABLE" or "VIEW")
            {
                ResolveRelationRef(name);
            }
        }
    }

    // ------------------------------------------------------------ calculation views

    /// <summary>A data source or node of a calculation view while binding it.</summary>
    private sealed class CalcNodeState(string symbol, DbObject? relation)
    {
        public string Symbol { get; } = symbol;

        /// <summary>The table/view of a data source (its columns are the relation's).</summary>
        public DbObject? Relation { get; } = relation;

        /// <summary>Node columns: name → local symbol.</summary>
        public Dictionary<string, string> Columns { get; } = new(StringComparer.Ordinal);

        /// <summary>Node columns: name → the base-table column they are mapped from (for relationships).</summary>
        public Dictionary<string, string> Origins { get; } = new(StringComparer.Ordinal);
    }

    private void BindCalcView(CalcViewStmt cv)
    {
        var view = CreateRelation(new QName([cv.Name]), ObjectKind.View, "CALCULATION VIEW", Describe(cv.DataCategory, cv.Description));
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var p in cv.Parameters)
        {
            var psym = NewLocal();
            Def(p.Token, psym, Kind.Parameter, p.Text, [Code("PARAMETER $$" + p.Text + "$$")]);
            parameters.TryAdd(p.Text, psym);
        }

        var nodes = new Dictionary<string, CalcNodeState>(StringComparer.Ordinal);
        foreach (var ds in cv.DataSources)
        {
            var sym = NewLocal();
            var rel = ds.Resource is { Parts.Count: > 0 } res ? ResolveRelationRef(res, access: SymbolRole.ReadAccess) : null;
            Def(ds.Id.Token, sym, Kind.Variable, ds.Id.Text, [Code("DATA SOURCE " + ds.Id.Text + (ds.Resource is { } r ? " = " + r : ""))]);
            nodes.TryAdd(ds.Id.Text, new CalcNodeState(sym, rel));
        }

        foreach (var n in cv.Nodes)
        {
            var sym = NewLocal();
            Def(n.Id.Token, sym, Kind.Class, n.Id.Text, [Code(n.Type + " " + n.Id.Text)]);
            var state = new CalcNodeState(sym, null);
            foreach (var c in n.Columns)
            {
                var csym = NewLocal();
                Def(c.Id.Token, csym, Kind.Field, c.Id.Text, [Code(c.Role + " " + n.Id.Text + "." + c.Id.Text)]);
                state.Columns.TryAdd(c.Id.Text, csym);
            }

            nodes[n.Id.Text] = state;
        }

        string? ColumnOf(CalcNodeState node, Ident col) =>
            node.Relation is { } rel ? ColumnSymbol(rel, col, synthesize: true) : node.Columns.GetValueOrDefault(col.Text);

        string? OriginOf(CalcNodeState node, Ident col) =>
            node.Relation is not null ? ColumnOf(node, col) : node.Origins.GetValueOrDefault(col.Text);

        CalcNodeState? NodeRef(Ident id)
        {
            if (nodes.TryGetValue(id.Text, out var node))
            {
                Ref(id.Token, node.Symbol, Kind.Variable);
            }

            return node;
        }

        void Uses(CalcNodeState state, IEnumerable<Ident> names, IEnumerable<Ident> paramUses, IReadOnlyDictionary<string, string>? first = null)
        {
            foreach (var name in names)
            {
                if (first is not null && first.TryGetValue(name.Key, out var fsym))
                {
                    Ref(name.Token, fsym, Kind.Field, name.Text);
                }
                else if (state.Columns.TryGetValue(name.Key, out var sym))
                {
                    Ref(name.Token, sym, Kind.Field, name.Text);
                }
            }

            foreach (var p in paramUses)
            {
                if (parameters.TryGetValue(p.Text, out var psym))
                {
                    Ref(p.Token, psym, Kind.Parameter, p.Text);
                }
            }
        }

        var lineage = new List<(CalcNodeState Target, string Column, CalcNodeState Source, Ident SourceColumn)>();
        foreach (var n in cv.Nodes)
        {
            var state = nodes[n.Id.Text];
            foreach (var input in n.Inputs)
            {
                var source = NodeRef(input.Node);
                foreach (var (target, src) in input.Mappings)
                {
                    if (target is not null && state.Columns.TryGetValue(target.Text, out var tsym))
                    {
                        Ref(target.Token, tsym, Kind.Field, target.Text);
                    }

                    if (src is not null && source is not null && ColumnOf(source, src) is { } ssym)
                    {
                        Ref(src.Token, ssym, Kind.Field, src.Text);
                        if (target is not null)
                        {
                            lineage.Add((state, target.Text, source, src));
                        }
                    }
                }
            }

            foreach (var c in n.Columns)
            {
                Uses(state, c.FormulaNames, c.ParameterUses);
            }

            Uses(state, n.Uses, n.ParameterUses);
        }

        // Propagate base-table origins through the node graph (bounded by the number of nodes, so cycles terminate).
        for (var pass = 0; pass <= cv.Nodes.Count; pass++)
        {
            var changed = false;
            foreach (var (target, column, source, sourceColumn) in lineage)
            {
                if (!target.Origins.ContainsKey(column) && OriginOf(source, sourceColumn) is { } origin)
                {
                    target.Origins[column] = origin;
                    changed = true;
                }
            }

            if (!changed)
            {
                break;
            }
        }

        if (cv.Output is not { } output)
        {
            view.Opaque = true;
            return;
        }

        var top = NodeRef(output.Id);
        var outputColumns = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var c in output.Columns)
        {
            var csym = Sym(view, SymbolNames.Term(c.Id.Key));
            view.AddColumn(new ColumnInfo(c.Id.Key, c.Id.Text, csym));
            Def(c.Id.Token, csym, Kind.Field, c.Id.Text, [Code(c.Role + " " + view.Name + "." + c.Id.Text), .. c.Description.Length > 0 ? [c.Description] : Array.Empty<string>()]);
            outputColumns.TryAdd(c.Id.Key, csym);
            if (c.Mapping is { } m && NodeRef(m.Node) is { } node && ColumnOf(node, m.Column) is { } msym)
            {
                Ref(m.Column.Token, msym, Kind.Field, m.Column.Text);
                if (OriginOf(node, m.Column) is { } origin)
                {
                    Relate(csym, origin, reference: true);
                }
            }
        }

        var empty = top ?? new CalcNodeState("", null);
        foreach (var c in output.Columns)
        {
            Uses(empty, c.FormulaNames, c.ParameterUses, outputColumns);
        }

        Uses(empty, output.Uses, output.ParameterUses, outputColumns);
    }

    private static string? Describe(string category, string description)
    {
        var parts = new List<string>();
        if (description.Length > 0)
        {
            parts.Add(description);
        }

        if (category.Length > 0)
        {
            parts.Add("Data category: " + category + ".");
        }

        return parts.Count == 0 ? null : string.Join('\n', parts);
    }
}
