using System.Runtime.CompilerServices;
using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Csn;

/// <summary>
/// Reads CSN (the JSON form of CDS models, https://cap.cloud.sap/docs/cds/csn) into the same syntax tree as CDL, with
/// spans pointing at the JSON strings, so that CSN files are resolved and indexed like <c>.cds</c> files (best effort:
/// definitions, elements, includes, types, associations, queries' <c>from</c>/columns, actions, extensions).
/// CSN names are absolute, so the produced tree has no namespace or aliases.
/// </summary>
internal static class CsnReader
{
    private const int MaxDepth = 200;

    public static CdsFile Read(string text, string path)
    {
        var file = new CdsFile(path, text);
        if (JsonTree.Parse(text) is not JsonObject root)
        {
            return file;
        }

        if (root["requires"] is JsonArray requires)
        {
            foreach (var r in requires.Items.OfType<JsonString>())
            {
                file.Statements.Add(new UsingStatement(Span(r)) { From = r.Value, FromSpan = Span(r) });
            }
        }

        if (root["definitions"] is JsonObject defs)
        {
            foreach (var p in defs.Properties)
            {
                if (p.Value is JsonObject d && ReadDefinition(p, d, 0) is { } statement)
                {
                    file.Statements.Add(statement);
                }
            }
        }

        if (root["extensions"] is JsonArray extensions)
        {
            foreach (var e in extensions.Items.OfType<JsonObject>())
            {
                if (ReadExtension(e) is { } statement)
                {
                    file.Statements.Add(statement);
                }
            }
        }

        return file;
    }

    private static TextSpan Span(JsonNode n) => new(n.Start, n.End);

    /// <summary>The parts of a dotted name held in a JSON string (exact offsets when the string has no escapes).</summary>
    private static Name NameOf(string value, int contentStart, bool exact, int start, int end)
    {
        var parts = new List<NamePart>();
        var offset = 0;
        foreach (var segment in value.Split('.'))
        {
            var span = exact ? new TextSpan(contentStart + offset, contentStart + offset + segment.Length) : new TextSpan(start, end);
            parts.Add(new NamePart(segment, span));
            offset += segment.Length + 1;
        }

        return new Name(parts);
    }

    private static Name NameOf(JsonString s) => NameOf(s.Value, s.ContentStart, s.IsExact, s.Start, s.End);

    private static Name NameOfKey(JsonProperty p) => NameOf(p.Key, p.KeyStart + 1, p.KeyIsExact, p.KeyStart, p.KeyEnd);

    private static NamePart PartOfKey(JsonProperty p) =>
        new(p.Key, p.KeyIsExact ? new TextSpan(p.KeyStart + 1, p.KeyEnd - 1) : new TextSpan(p.KeyStart, p.KeyEnd));

    private static NamePart PartOf(JsonString s) =>
        new(s.Value, s.IsExact ? new TextSpan(s.Start + 1, s.End - 1) : new TextSpan(s.Start, s.End));

    private static DefinitionKind KindOf(JsonObject d) => (d["kind"] as JsonString)?.Value switch
    {
        "entity" => DefinitionKind.Entity,
        "aspect" => DefinitionKind.Aspect,
        "event" => DefinitionKind.Event,
        "service" => DefinitionKind.Service,
        "context" => DefinitionKind.Context,
        "action" => DefinitionKind.Action,
        "function" => DefinitionKind.Function,
        "annotation" => DefinitionKind.Annotation,
        _ => DefinitionKind.Type,
    };

    private static DefinitionStatement? ReadDefinition(JsonProperty p, JsonObject d, int depth)
    {
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return null;
        }

        var kind = KindOf(d);
        var def = new DefinitionStatement(kind, NameOfKey(p), new TextSpan(p.KeyStart, d.End)) { SignatureSpan = TextSpan.None };
        ReadAnnotations(d, def.Annotations, depth);
        def.Doc = (d["doc"] as JsonString)?.Value;
        if (d["includes"] is JsonArray includes)
        {
            def.Includes.AddRange(includes.Items.OfType<JsonString>().Select(NameOf));
        }

        if (d["params"] is JsonObject parameters)
        {
            def.Parameters.AddRange(ReadElements(parameters, depth + 1));
        }

        if (kind is DefinitionKind.Action or DefinitionKind.Function)
        {
            var action = new ActionDecl(kind, def.Name.Last, def.Span);
            action.Parameters.AddRange(def.Parameters);
            def.Parameters.Clear();
            if (d["returns"] is JsonObject returns)
            {
                action.Returns = ReadType(returns, depth + 1);
            }

            action.Annotations.AddRange(def.Annotations);
            def.Action = action;
            return def;
        }

        if (d["query"] is JsonObject query)
        {
            def.Query = ReadQuery(query, depth + 1);
        }
        else if (d["projection"] is JsonObject projection)
        {
            def.Query = ReadSelect(projection, isProjection: true, depth + 1);
        }

        if (d["elements"] is JsonObject elements)
        {
            if (def.Query is null)
            {
                def.Elements = ReadElements(elements, depth + 1);
            }
        }
        else if (kind is DefinitionKind.Type or DefinitionKind.Event or DefinitionKind.Annotation && def.Query is null)
        {
            def.Type = ReadType(d, depth + 1);
            def.Enum = ReadEnum(d);
        }

        if (d["actions"] is JsonObject actions)
        {
            foreach (var a in actions.Properties)
            {
                if (a.Value is JsonObject ao)
                {
                    def.Actions.Add(ReadAction(a, ao, depth + 1));
                }
            }
        }

        return def;
    }

    private static ActionDecl ReadAction(JsonProperty p, JsonObject a, int depth)
    {
        var kind = (a["kind"] as JsonString)?.Value == "function" ? DefinitionKind.Function : DefinitionKind.Action;
        var action = new ActionDecl(kind, PartOfKey(p), new TextSpan(p.KeyStart, a.End));
        ReadAnnotations(a, action.Annotations, depth);
        action.Doc = (a["doc"] as JsonString)?.Value;
        if (a["params"] is JsonObject parameters)
        {
            action.Parameters.AddRange(ReadElements(parameters, depth + 1));
        }

        if (a["returns"] is JsonObject returns)
        {
            action.Returns = ReadType(returns, depth + 1);
        }

        return action;
    }

    private static List<ElementDecl> ReadElements(JsonObject elements, int depth)
    {
        var result = new List<ElementDecl>();
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return result;
        }

        foreach (var p in elements.Properties)
        {
            if (p.Value is not JsonObject e)
            {
                continue;
            }

            var element = new ElementDecl(PartOfKey(p), new TextSpan(p.KeyStart, e.End))
            {
                IsKey = e["key"] is JsonLiteral { Raw: "true" },
                IsVirtual = e["virtual"] is JsonLiteral { Raw: "true" },
                IsLocalized = e["localized"] is JsonLiteral { Raw: "true" },
                Doc = (e["doc"] as JsonString)?.Value,
                Type = ReadType(e, depth + 1),
                Enum = ReadEnum(e),
            };
            if (e["value"] is JsonObject value)
            {
                element.Value = ReadExpression(value, depth + 1);
            }

            ReadAnnotations(e, element.Annotations, depth);
            result.Add(element);
        }

        return result;
    }

    private static List<EnumValue>? ReadEnum(JsonObject e)
    {
        if (e["enum"] is not JsonObject values)
        {
            return null;
        }

        var result = new List<EnumValue>();
        foreach (var p in values.Properties)
        {
            var annotations = new List<Annotation>();
            if (p.Value is JsonObject vo)
            {
                ReadAnnotations(vo, annotations, 0);
            }

            result.Add(new EnumValue(PartOfKey(p), null, annotations, null, new TextSpan(p.KeyStart, p.Value.End)));
        }

        return result;
    }

    private static TypeExpr? ReadType(JsonObject e, int depth)
    {
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return null;
        }

        var span = Span(e);
        if (e["items"] is JsonObject items)
        {
            return ReadType(items, depth + 1) is { } item ? new ArrayType(item, span) : null;
        }

        var typeName = (e["type"] as JsonString)?.Value;
        if (typeName is "cds.Association" or "cds.Composition" || e["target"] is not null || e["targetAspect"] is not null)
        {
            var isMany = e["cardinality"] is JsonObject card && card["max"] is JsonString { Value: "*" } or JsonLiteral { Raw: not "1" and not "0" };
            Name? target = e["target"] is JsonString t ? NameOf(t) : e["targetAspect"] is JsonString ta ? NameOf(ta) : null;
            List<ElementDecl>? inline = e["targetAspect"] is JsonObject inlineAspect && inlineAspect["elements"] is JsonObject inlineElements
                ? ReadElements(inlineElements, depth + 1)
                : null;
            var on = e["on"] is JsonArray onArray ? ReadExpressionArray(onArray, depth + 1) : null;
            List<ForeignKey>? keys = null;
            if (e["keys"] is JsonArray keyArray)
            {
                keys = [];
                foreach (var k in keyArray.Items.OfType<JsonObject>())
                {
                    if (ReadRef(k, depth + 1) is { } path)
                    {
                        keys.Add(new ForeignKey(path, k["as"] is JsonString alias ? PartOf(alias) : null));
                    }
                }
            }

            return new AssociationType(typeName == "cds.Composition", isMany, target, inline, on, keys, null, span);
        }

        if (e["type"] is JsonString type)
        {
            return new NamedType(NameOf(type), false, span);
        }

        if (e["type"] is JsonObject { } typeRef && typeRef["ref"] is JsonArray refParts && refParts.Items.Count > 0 && refParts.Items[0] is JsonString head)
        {
            var name = NameOf(head);
            var path = refParts.Items.Skip(1).OfType<JsonString>().Select(PartOf).ToList();
            return new NamedType(new Name(name.Parts, path), true, span);
        }

        if (e["elements"] is JsonObject elements)
        {
            return new StructType(ReadElements(elements, depth + 1), span);
        }

        return null;
    }

    private static Query? ReadQuery(JsonObject q, int depth)
    {
        if (q["SELECT"] is JsonObject select)
        {
            return ReadSelect(select, isProjection: false, depth + 1);
        }

        if (q["SET"] is JsonObject set && set["args"] is JsonArray args)
        {
            var queries = args.Items.OfType<JsonObject>().Select(a => ReadQuery(a, depth + 1)).OfType<Query>().ToList();
            return new SetQuery(queries, Span(q));
        }

        return null;
    }

    private static SelectQuery? ReadSelect(JsonObject s, bool isProjection, int depth)
    {
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return null;
        }

        var q = new SelectQuery(Span(s), isProjection);
        if (s["from"] is JsonObject from)
        {
            ReadSources(from, q, depth + 1);
        }

        if (s["columns"] is JsonArray columns)
        {
            q.Columns = ReadColumns(columns, depth + 1);
        }

        if (s["excluding"] is JsonArray excluding)
        {
            q.Excluding.AddRange(excluding.Items.OfType<JsonString>().Select(PartOf));
        }

        foreach (var clause in new[] { "where", "having", "groupBy", "orderBy" })
        {
            if (s[clause] is JsonArray xpr)
            {
                q.Clauses.Add(ReadExpressionArray(xpr, depth + 1));
            }
        }

        return q;
    }

    private static void ReadSources(JsonObject from, SelectQuery q, int depth)
    {
        if (depth > MaxDepth)
        {
            return;
        }

        if (from["join"] is not null && from["args"] is JsonArray args)
        {
            foreach (var a in args.Items.OfType<JsonObject>())
            {
                ReadSources(a, q, depth + 1);
            }

            if (from["on"] is JsonArray on && q.Sources.Count > 0)
            {
                q.Sources[^1] = q.Sources[^1] with { On = ReadExpressionArray(on, depth + 1) };
            }

            return;
        }

        var alias = from["as"] is JsonString a1 ? PartOf(a1) : null;
        if (from["ref"] is JsonArray refs && refs.Items.Count > 0)
        {
            var head = refs.Items[0] switch
            {
                JsonString str => NameOf(str),
                JsonObject { } o when o["id"] is JsonString id => NameOf(id),
                _ => null,
            };
            if (head is null)
            {
                return;
            }

            var path = refs.Items.Skip(1).Select(r => r switch
            {
                JsonString str => PartOf(str),
                JsonObject { } o when o["id"] is JsonString id => PartOf(id),
                _ => null,
            }).OfType<NamePart>().ToList();
            q.Sources.Add(new QuerySource(new Name(head.Parts, path), null, alias, null, null, null, Span(from)));
        }
        else if (from["SELECT"] is not null || from["SET"] is not null)
        {
            q.Sources.Add(new QuerySource(null, ReadQuery(from, depth + 1), alias, null, null, null, Span(from)));
        }
    }

    private static List<Column> ReadColumns(JsonArray columns, int depth)
    {
        var result = new List<Column>();
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return result;
        }

        foreach (var c in columns.Items)
        {
            if (c is JsonString { Value: "*" } star)
            {
                result.Add(new Column(ColumnKind.Star, Span(star)));
                continue;
            }

            if (c is not JsonObject o)
            {
                continue;
            }

            var kind = o["expand"] is JsonArray ? ColumnKind.Expand : o["inline"] is JsonArray ? ColumnKind.Inline : ColumnKind.Expression;
            var column = new Column(kind, Span(o))
            {
                Expression = ReadExpression(o, depth + 1),
                Alias = o["as"] is JsonString alias ? PartOf(alias) : null,
                IsKey = o["key"] is JsonLiteral { Raw: "true" },
                IsVirtual = o["virtual"] is JsonLiteral { Raw: "true" },
            };
            if (o["cast"] is JsonObject cast)
            {
                if (cast["target"] is JsonString redirect)
                {
                    column.RedirectedTo = NameOf(redirect);
                }
                else
                {
                    column.Type = ReadType(cast, depth + 1);
                }
            }

            if ((o["expand"] ?? o["inline"]) is JsonArray nested)
            {
                column.Nested = ReadColumns(nested, depth + 1);
            }

            ReadAnnotations(o, column.Annotations, depth);
            result.Add(column);
        }

        return result;
    }

    private static PathExpr? ReadRef(JsonObject o, int depth)
    {
        if (o["ref"] is not JsonArray refs)
        {
            return null;
        }

        var steps = new List<PathStep>();
        foreach (var r in refs.Items)
        {
            switch (r)
            {
                case JsonString s:
                    steps.Add(new PathStep(PartOf(s), null, null, null));
                    break;
                case JsonObject { } step when step["id"] is JsonString id:
                    var filter = step["where"] is JsonArray w ? ReadExpressionArray(w, depth + 1) : null;
                    steps.Add(new PathStep(PartOf(id), filter, null, null));
                    break;
            }
        }

        return steps.Count == 0 ? null : new PathExpr(steps, Span(o));
    }

    private static Expr ReadExpression(JsonObject o, int depth)
    {
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return new LiteralExpr("", Span(o));
        }

        if (ReadRef(o, depth) is { } path)
        {
            return path;
        }

        if (o["xpr"] is JsonArray xpr)
        {
            return ReadExpressionArray(xpr, depth + 1);
        }

        if (o["func"] is JsonString func)
        {
            var args = o["args"] is JsonArray a ? a.Items.OfType<JsonObject>().Select(x => ReadExpression(x, depth + 1)).ToList() : [];
            return new PathExpr([new PathStep(PartOf(func), null, args, null)], Span(o));
        }

        if (o["list"] is JsonArray list)
        {
            return new ListExpr(list.Items.OfType<JsonObject>().Select(x => ReadExpression(x, depth + 1)).ToList(), Span(o));
        }

        if (o["SELECT"] is not null || o["SET"] is not null)
        {
            return ReadQuery(o, depth + 1) is { } q ? new QueryExpr(q, Span(o)) : new LiteralExpr("", Span(o));
        }

        return new LiteralExpr("", Span(o));
    }

    private static SequenceExpr ReadExpressionArray(JsonArray xpr, int depth) =>
        new(xpr.Items.OfType<JsonObject>().Select(x => ReadExpression(x, depth + 1)).ToList(), Span(xpr));

    private static void ReadAnnotations(JsonObject o, List<Annotation> into, int depth)
    {
        foreach (var p in o.Properties)
        {
            if (!p.Key.StartsWith('@'))
            {
                continue;
            }

            var name = p.Key[1..].Split('.').Select(s => new NamePart(s, new TextSpan(p.KeyStart, p.KeyEnd))).ToList();
            into.Add(new Annotation(name, ReadAnnotationValue(p.Value, depth + 1), new TextSpan(p.KeyStart, p.Value.End)));
        }
    }

    private static AnnotationValue ReadAnnotationValue(JsonNode v, int depth)
    {
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return new LiteralValue("", false, Span(v));
        }

        switch (v)
        {
            case JsonString s:
                return new LiteralValue(s.Value, true, Span(s));
            case JsonArray a:
                return new ArrayValue(a.Items.Select(x => ReadAnnotationValue(x, depth + 1)).ToList(), Span(a));
            case JsonObject o when o["="] is JsonString path:
                var parts = new List<PathStep>();
                var offset = 0;
                foreach (var segment in path.Value.Split('.'))
                {
                    var span = path.IsExact ? new TextSpan(path.ContentStart + offset, path.ContentStart + offset + segment.Length) : Span(path);
                    parts.Add(new PathStep(new NamePart(segment, span), null, null, null));
                    offset += segment.Length + 1;
                }

                return new ExpressionValue(new PathExpr(parts, Span(path)), Span(o));
            case JsonObject o when o["#"] is JsonString symbol:
                return new EnumSymbolValue(symbol.Value, Span(o));
            case JsonObject o:
                var entries = o.Properties
                    .Select(p => (p.Key.Split('.').Select(s => new NamePart(s, new TextSpan(p.KeyStart, p.KeyEnd))).ToList(), (AnnotationValue?)ReadAnnotationValue(p.Value, depth + 1)))
                    .ToList();
                return new RecordValue(entries, Span(o));
            default:
                return new LiteralValue(v is JsonLiteral l ? l.Raw : "", false, Span(v));
        }
    }

    private static Statement? ReadExtension(JsonObject e)
    {
        if (e["extend"] is JsonString extend)
        {
            var ext = new ExtendStatement(NameOf(extend), Span(e));
            if (e["elements"] is JsonObject elements)
            {
                ext.Elements.AddRange(ReadElements(elements, 1));
            }

            if (e["includes"] is JsonArray includes)
            {
                ext.Includes.AddRange(includes.Items.OfType<JsonString>().Select(NameOf));
            }

            if (e["actions"] is JsonObject actions)
            {
                foreach (var a in actions.Properties)
                {
                    if (a.Value is JsonObject ao)
                    {
                        ext.Actions.Add(ReadAction(a, ao, 1));
                    }
                }
            }

            if (e["columns"] is JsonArray columns)
            {
                ext.Columns.AddRange(ReadColumns(columns, 1));
            }

            ReadAnnotations(e, ext.Annotations, 0);
            return ext;
        }

        if (e["annotate"] is JsonString annotate)
        {
            var ann = new AnnotateStatement(NameOf(annotate), Span(e));
            ReadAnnotations(e, ann.Annotations, 0);
            if (e["elements"] is JsonObject elements)
            {
                ann.Elements.AddRange(ReadAnnotatedElements(elements, 1));
            }

            if (e["actions"] is JsonObject actions)
            {
                foreach (var a in actions.Properties)
                {
                    var annotations = new List<Annotation>();
                    if (a.Value is JsonObject ao)
                    {
                        ReadAnnotations(ao, annotations, 1);
                    }

                    ann.Actions.Add(new AnnotatedAction(PartOfKey(a), annotations, []));
                }
            }

            return ann;
        }

        return null;
    }

    private static List<AnnotatedElement> ReadAnnotatedElements(JsonObject elements, int depth)
    {
        var result = new List<AnnotatedElement>();
        if (depth > MaxDepth || !RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return result;
        }

        foreach (var p in elements.Properties)
        {
            var annotations = new List<Annotation>();
            var nested = new List<AnnotatedElement>();
            if (p.Value is JsonObject o)
            {
                ReadAnnotations(o, annotations, depth);
                if (o["elements"] is JsonObject sub)
                {
                    nested = ReadAnnotatedElements(sub, depth + 1);
                }
            }

            result.Add(new AnnotatedElement(PartOfKey(p), annotations, nested));
        }

        return result;
    }
}
