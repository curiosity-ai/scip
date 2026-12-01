using ScipSharp.Indexer.Cap.Syntax;
using ScipSharp.Indexer.Cap.Vocabularies;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>A vocabulary annotation applied to a definition or element (<c>@UI.FieldGroup #Details</c> on <c>Books</c>).</summary>
internal sealed record AppliedAnnotation(object Owner, string OwnerSymbol, VocabTerm Term, string? Qualifier)
{
    public string Key => AppliedAnnotations.Key(Term, Qualifier);
}

/// <summary>Which vocabulary annotations (term + qualifier) are applied to which definitions and elements.</summary>
internal sealed class AppliedAnnotations
{
    private readonly Dictionary<object, HashSet<string>> _byOwner = new(ReferenceEqualityComparer.Instance);

    public static string Key(VocabTerm term, string? qualifier) => term.FullName + (string.IsNullOrEmpty(qualifier) ? "" : "#" + qualifier);

    public void Add(object owner, string key)
    {
        if (!_byOwner.TryGetValue(owner, out var keys))
        {
            _byOwner[owner] = keys = new HashSet<string>(StringComparer.Ordinal);
        }

        keys.Add(key);
    }

    public bool Has(object owner, string key) => _byOwner.TryGetValue(owner, out var keys) && keys.Contains(key);
}

/// <summary>
/// Vocabulary linking of annotations: annotation names (<c>@UI.LineItem</c>, flattened <c>@UI: { LineItem: … }</c>,
/// <c>@UI.HeaderInfo.TypeName</c>, <c>.@UI.TextArrangement</c>) → terms and record properties, CAP shortcuts
/// (<c>@title</c> → <c>Common.Label</c>), record values (<c>$Type</c>, property names), enum values (<c>#High</c>)
/// and string paths (<c>Target: 'texts/@UI.LineItem'</c>). Symbols are those of the UI5 indexer's OData scheme.
/// </summary>
internal sealed partial class Emitter
{
    private const int MaxNamespaceParts = 8;
    private const int MaxOwnerSearch = 64;

    /// <summary>CAP annotations that its OData output translates to vocabulary terms (capire, "Serving OData APIs").</summary>
    private static readonly Dictionary<string, string[]> Shortcuts = new(StringComparer.Ordinal)
    {
        ["title"] = ["Common.Label"],
        ["description"] = ["Core.Description"],
        ["mandatory"] = ["Common.FieldControl"],
        ["assert.format"] = ["Validation.Pattern"],
        ["assert.range"] = ["Validation.Minimum", "Validation.Maximum"],
        ["odata.draft.enabled"] = ["Common.DraftRoot"],
        ["cds.odata.valuelist"] = ["Common.ValueList"],
    };

    /// <summary><c>@readonly</c>: <c>Core.Computed</c> on elements, insert/update/delete restrictions on entities.</summary>
    private static readonly string[] ReadonlyEntity = ["Capabilities.InsertRestrictions", "Capabilities.UpdateRestrictions", "Capabilities.DeleteRestrictions"];

    private static readonly string[] ReadonlyElement = ["Core.Computed"];

    private enum CursorState
    {
        /// <summary>Not a (known) vocabulary annotation.</summary>
        None,

        /// <summary>Expecting a vocabulary alias.</summary>
        Root,

        /// <summary>After a vocabulary alias: expecting a term.</summary>
        Namespace,

        /// <summary>A value of a known type: expecting record properties.</summary>
        Value,
    }

    /// <summary>Where vocabulary resolution stands after (part of) an annotation name.</summary>
    private readonly record struct VocabCursor(CursorState State, string? Namespace, VocabValueType Value, int NamespaceStart)
    {
        public static readonly VocabCursor None = new(CursorState.None, null, VocabValueType.Unknown, -1);
        public static readonly VocabCursor Root = new(CursorState.Root, null, VocabValueType.Unknown, -1);

        public static VocabCursor Of(VocabValueType value) => value.IsKnown ? new(CursorState.Value, null, value, -1) : None;
    }

    private static VocabularyCatalog Vocabulary => VocabularyCatalog.Default;

    private void EmitAnnotations(List<Annotation> annotations, ExprScope self, Scope scope, object? owner)
    {
        foreach (var a in annotations)
        {
            var cursor = ResolveAnnotationName(a.Name, VocabCursor.Root, owner, a.Span);
            if (cursor.State is CursorState.None or CursorState.Root)
            {
                EmitShortcut(a, owner);
            }

            if (a.Value is { } v)
            {
                EmitAnnotationValue(v, self, scope, cursor, owner);
            }
        }
    }

    /// <summary>CAP's own annotations that stand for vocabulary terms reference those terms.</summary>
    private void EmitShortcut(Annotation a, object? owner)
    {
        var parts = a.Name.Where(p => !p.Text.StartsWith('#')).ToList();
        if (parts.Count == 0)
        {
            return;
        }

        var name = string.Join('.', parts.Select(p => p.Text));
        var terms = name == "readonly" ? owner is Def ? ReadonlyEntity : ReadonlyElement : Shortcuts.GetValueOrDefault(name);
        if (terms is null)
        {
            return;
        }

        var span = new TextSpan(parts[0].Span.Start, parts[^1].Span.End);
        foreach (var t in terms)
        {
            var dot = t.IndexOf('.', StringComparison.Ordinal);
            if (Vocabulary.Namespace(t[..dot]) is { } ns && Vocabulary.Term(ns, t[(dot + 1)..]) is { } term)
            {
                Reference(span, ODataSymbols.Term(term), term);
            }
        }
    }

    /// <summary>Splits name parts that hold several segments (delimited <c>![@UI.Importance]</c>, CSN keys <c>Text#q</c>).</summary>
    private List<NamePart> ExpandParts(List<NamePart> parts)
    {
        if (!parts.Any(p => p.Text.IndexOfAny(['.', '#'], 1) > 0))
        {
            return parts;
        }

        var result = new List<NamePart>(parts.Count + 2);
        var src = _file.Source.Text;
        foreach (var p in parts)
        {
            var text = p.Text;
            if (text.IndexOfAny(['.', '#'], 1) <= 0)
            {
                result.Add(p);
                continue;
            }

            // Offset of the text in the source: `![…]` or `"…"` delimiters; otherwise (CSN) every segment gets the whole span.
            var offset = -1;
            var length = p.Span.End - p.Span.Start;
            if (!p.Span.IsNone && p.Span.End <= src.Length)
            {
                if (length == text.Length + 3 && src[p.Span.Start] == '!' && string.CompareOrdinal(src, p.Span.Start + 2, text, 0, text.Length) == 0)
                {
                    offset = p.Span.Start + 2;
                }
                else if (length == text.Length + 2 && string.CompareOrdinal(src, p.Span.Start + 1, text, 0, text.Length) == 0)
                {
                    offset = p.Span.Start + 1;
                }
            }

            var start = 0;
            for (var i = 1; i <= text.Length; i++)
            {
                if (i < text.Length && text[i] is not ('.' or '#'))
                {
                    continue;
                }

                // A `.` separates segments and is dropped; a `#` starts a qualifier segment.
                var segment = text[start..i];
                if (segment.Length > 0)
                {
                    var span = offset < 0 ? p.Span : new TextSpan(offset + start, offset + i);
                    result.Add(new NamePart(segment, span));
                }

                start = i < text.Length && text[i] == '.' ? i + 1 : i;
            }
        }

        return result;
    }

    /// <summary>
    /// Resolves (the rest of) an annotation name from <paramref name="cursor"/>, referencing terms and record
    /// properties. When <paramref name="owner"/> is given, the first term is an annotation applied to the owner and is
    /// defined as <c>&lt;owner&gt;`@namespace.Term#Qualifier`.</c>.
    /// </summary>
    private VocabCursor ResolveAnnotationName(List<NamePart> rawParts, VocabCursor cursor, object? owner, TextSpan enclosing)
    {
        var parts = ExpandParts(rawParts);
        VocabTerm? applied = null;
        var appliedSpan = TextSpan.None;
        string? qualifier = null;
        var lastWasTerm = false;
        for (var i = 0; i < parts.Count && cursor.State != CursorState.None; i++)
        {
            var text = parts[i].Text;
            var span = parts[i].Span;
            if (text.StartsWith('#'))
            {
                if (lastWasTerm && applied is not null && qualifier is null)
                {
                    qualifier = text[1..];
                }

                continue;
            }

            lastWasTerm = false;
            if (text.StartsWith('@'))
            {
                // An annotation of the annotation (or of a record): not applied to the owner.
                DefineApplied(owner, applied, qualifier, appliedSpan, enclosing);
                applied = null;
                owner = null;
                cursor = VocabCursor.Root;
                text = text[1..];
                span = span.End - span.Start == text.Length + 1 ? new TextSpan(span.Start + 1, span.End) : span;
            }

            switch (cursor.State)
            {
                case CursorState.Root:
                {
                    var ns = Vocabulary.Namespace(text);
                    var j = i;
                    var joined = text;
                    while (ns is null && j + 1 < parts.Count && j - i < MaxNamespaceParts && parts[j + 1].Text is { Length: > 0 } next && next[0] is not ('#' or '@'))
                    {
                        joined += "." + next;
                        j++;
                        ns = Vocabulary.Namespace(joined);
                    }

                    if (ns is null)
                    {
                        cursor = VocabCursor.None;
                        break;
                    }

                    cursor = new VocabCursor(CursorState.Namespace, ns, VocabValueType.Unknown, span.Start);
                    i = j;
                    break;
                }

                case CursorState.Namespace:
                {
                    if (Vocabulary.Term(cursor.Namespace!, text) is not { } term)
                    {
                        cursor = VocabCursor.None;
                        break;
                    }

                    var termSpan = cursor.NamespaceStart >= 0 && cursor.NamespaceStart <= span.Start ? new TextSpan(cursor.NamespaceStart, span.End) : span;
                    Reference(termSpan, ODataSymbols.Term(term), term);
                    if (owner is not null && applied is null)
                    {
                        applied = term;
                        appliedSpan = termSpan;
                    }

                    lastWasTerm = true;
                    cursor = VocabCursor.Of(Vocabulary.ValueType(term.Type));
                    break;
                }

                case CursorState.Value:
                {
                    if (cursor.Value is not { IsCollection: false, Type: { Kind: VocabTypeKind.Complex } type }
                        || Vocabulary.FindProperty(Vocabulary.ConcreteType(type), text) is not { } property)
                    {
                        cursor = VocabCursor.None;
                        break;
                    }

                    Reference(span, ODataSymbols.Property(property), property);
                    cursor = VocabCursor.Of(Vocabulary.ValueType(property.Type));
                    break;
                }
            }
        }

        DefineApplied(owner, applied, qualifier, appliedSpan, enclosing);
        return cursor;
    }

    private void DefineApplied(object? owner, VocabTerm? term, string? qualifier, TextSpan span, TextSpan enclosing)
    {
        var ownerSymbol = owner switch
        {
            Def d => d.Symbol,
            Member m => m.Symbol,
            _ => "",
        };
        if (term is null || ownerSymbol.Length == 0)
        {
            return;
        }

        var target = new AppliedAnnotation(owner!, ownerSymbol, term, qualifier);
        _applied.Add(owner!, target.Key);
        Define(span, ODataSymbols.Annotation(ownerSymbol, term.FullName, qualifier), target, enclosing);
    }

    private void EmitAnnotationValue(AnnotationValue value, ExprScope self, Scope scope, VocabCursor cursor, object? owner)
    {
        if (!Enter())
        {
            return;
        }

        switch (value)
        {
            case LiteralValue { IsString: true } s:
                EmitI18nReferences(s.Span);
                if (cursor is { State: CursorState.Value, Value.Type: null, Value.Primitive: var primitive } && IsPathType(primitive))
                {
                    EmitStringPath(s, self, primitive is "Edm.AnnotationPath" or "Edm.ModelElementPath");
                }

                break;
            case EnumSymbolValue e:
                EmitVocabEnum(e.Name, e.Span, cursor, hashPrefix: true);
                break;
            case ExpressionValue { Expression: PathExpr { IsFunctionCall: false, Steps: [{ Filter: null } step] } } when IsEnumMember(cursor, step.Name.Text):
                EmitVocabEnum(step.Name.Text, step.Name.Span, cursor, hashPrefix: false);
                break;
            case ExpressionValue e:
                EmitExpr(e.Expression, self, scope);
                break;
            case ArrayValue arr:
                var item = cursor.State == CursorState.Value ? cursor with { Value = cursor.Value.Item } : VocabCursor.None;
                foreach (var v in arr.Items)
                {
                    EmitAnnotationValue(v, self, scope, item, null);
                }

                break;
            case RecordValue rec:
                EmitRecord(rec, self, scope, cursor, owner);
                break;
        }

        Leave();
    }

    private void EmitRecord(RecordValue rec, ExprScope self, Scope scope, VocabCursor cursor, object? owner)
    {
        // `@UI: { LineItem: …, FieldGroup #Details: … }`: the keys continue the annotation name (and are applied to the owner).
        if (cursor.State == CursorState.Namespace)
        {
            foreach (var (key, v) in rec.Entries)
            {
                var entrySpan = key.Count == 0 ? rec.Span : new TextSpan(key[0].Span.Start, v?.Span.End ?? key[^1].Span.End);
                var c = ResolveAnnotationName(key, cursor with { NamespaceStart = -1 }, owner, entrySpan);
                if (v is not null)
                {
                    EmitAnnotationValue(v, self, scope, c, null);
                }
            }

            return;
        }

        VocabType? recordType = cursor is { State: CursorState.Value, Value: { IsCollection: false, Type: { Kind: VocabTypeKind.Complex } t } } ? Vocabulary.ConcreteType(t) : null;
        foreach (var (key, v) in rec.Entries)
        {
            if (key is [{ Text: "$Type" }] && v is LiteralValue { IsString: true } typeName && Vocabulary.ResolveTypeName(typeName.Text) is { } explicitType)
            {
                if (StringContentSpan(typeName) is { } contentSpan)
                {
                    Reference(contentSpan, ODataSymbols.Type(explicitType), explicitType);
                }

                if (explicitType.Kind == VocabTypeKind.Complex)
                {
                    recordType = explicitType;
                }
            }
        }

        foreach (var (key, v) in rec.Entries)
        {
            var first = key.Count > 0 ? key[0].Text : "";
            VocabCursor c;
            if (first == "$Type")
            {
                continue;
            }
            else if (first == "$value")
            {
                // `{ $value: x, ![@UI.TextArrangement]: #TextOnly }`: the annotation's own value plus annotations of it.
                c = cursor;
            }
            else if (first.StartsWith('@'))
            {
                c = ResolveAnnotationName(key, VocabCursor.Root, null, rec.Span);
            }
            else if (recordType is not null)
            {
                c = ResolveAnnotationName(key, VocabCursor.Of(new VocabValueType(recordType, "", false)), null, rec.Span);
            }
            else
            {
                c = VocabCursor.None;
            }

            if (v is not null)
            {
                EmitAnnotationValue(v, self, scope, c, null);
            }
        }
    }

    private static bool IsPathType(string primitive) =>
        primitive is "Edm.AnnotationPath" or "Edm.PropertyPath" or "Edm.NavigationPropertyPath" or "Edm.Path" or "Edm.ModelElementPath" or "Edm.AnyPropertyPath";

    private static bool IsEnumMember(VocabCursor cursor, string name) =>
        cursor is { State: CursorState.Value, Value.Type: { Kind: VocabTypeKind.Enum } e } && e.Members.ContainsKey(name);

    /// <summary><c>#High</c> (or a bare <c>High</c>) as a member of the expected enum type.</summary>
    private void EmitVocabEnum(string name, TextSpan span, VocabCursor cursor, bool hashPrefix)
    {
        if (!IsEnumMember(cursor, name))
        {
            return;
        }

        var e = cursor.Value.Type!;
        var src = _file.Source.Text;
        if (hashPrefix && !span.IsNone && span.Start < src.Length && src[span.Start] == '#')
        {
            span = new TextSpan(span.Start + 1, span.End);
        }

        var member = new VocabEnumMember(e, name, e.Members[name]);
        Reference(span, ODataSymbols.EnumMember(member), member);
    }

    /// <summary>The span of a string literal's content, when the source holds it verbatim between quotes.</summary>
    private TextSpan? StringContentSpan(LiteralValue s)
    {
        var src = _file.Source.Text;
        var span = s.Span;
        return !span.IsNone && span.End <= src.Length && span.End - span.Start == s.Text.Length + 2
            && string.CompareOrdinal(src, span.Start + 1, s.Text, 0, s.Text.Length) == 0
            ? new TextSpan(span.Start + 1, span.End - 1)
            : null;
    }

    /// <summary>
    /// A path in a string (<c>'author/name'</c>, <c>'texts/@UI.LineItem'</c>, <c>'@UI.FieldGroup#Details'</c>),
    /// relative to the annotated entity: elements, navigation (with CAP's auto-redirection), a term and, for
    /// annotation paths, the annotation applied to the entity reached.
    /// </summary>
    private void EmitStringPath(LiteralValue s, ExprScope self, bool annotationPath)
    {
        if (StringContentSpan(s) is not { } content)
        {
            return;
        }

        var text = s.Text;
        var container = self.Self;
        var i = 0;
        for (var steps = 0; i < text.Length && steps < 64; steps++)
        {
            var slash = text.IndexOf('/', i);
            var end = slash < 0 ? text.Length : slash;
            var segment = text[i..end];
            if (segment.StartsWith('@'))
            {
                var hash = segment.IndexOf('#', StringComparison.Ordinal);
                var termName = hash < 0 ? segment[1..] : segment[1..hash];
                var dot = termName.LastIndexOf('.');
                if (dot > 0 && Vocabulary.Namespace(termName[..dot]) is { } ns && Vocabulary.Term(ns, termName[(dot + 1)..]) is { } term)
                {
                    Reference(new TextSpan(content.Start + i + 1, content.Start + i + 1 + termName.Length), ODataSymbols.Term(term), term);
                    var qualifier = hash < 0 ? null : segment[(hash + 1)..];
                    if (annotationPath && container is not null && FindAnnotationOwner(container, AppliedAnnotations.Key(term, qualifier)) is { } owner)
                    {
                        var ownerSymbol = owner is Def d ? d.Symbol : ((Member)owner).Symbol;
                        Reference(new TextSpan(content.Start + i, content.Start + end), ODataSymbols.Annotation(ownerSymbol, term.FullName, qualifier),
                            new AppliedAnnotation(owner, ownerSymbol, term, qualifier));
                    }
                }

                return;
            }

            if (segment.Length == 0 || segment.StartsWith('$') || segment.Contains('.', StringComparison.Ordinal) || container is null
                || _model.FindElement(container, segment) is not { } member)
            {
                return;
            }

            Reference(new TextSpan(content.Start + i, content.Start + end), member.Symbol, member);
            container = _model.NavigateIn(member, container) ?? member;
            i = end + 1;
        }
    }

    /// <summary>
    /// The definition or element that carries annotation <paramref name="key"/> for <paramref name="container"/>:
    /// itself, else what it is projected from (projection sources, auto-exposed entities, included aspects, the
    /// element a column selects) — annotations propagate along these.
    /// </summary>
    private object? FindAnnotationOwner(object container, string key)
    {
        var queue = new Queue<object>();
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        queue.Enqueue(container);
        seen.Add(container);
        while (queue.Count > 0 && seen.Count <= MaxOwnerSearch)
        {
            var c = queue.Dequeue();
            if (_applied.Has(c, key))
            {
                return c;
            }

            void Enqueue(object? next)
            {
                if (next is not null && seen.Add(next))
                {
                    queue.Enqueue(next);
                }
            }

            switch (c)
            {
                case Def d:
                    Enqueue(_model.ProjectionSource(d));
                    foreach (var (name, scope) in (d.Syntax?.Includes.Select(n => (n, d.Scope)) ?? []).Concat(d.Includes))
                    {
                        Enqueue(_model.ResolveDefOnly(name, scope));
                    }

                    break;
                case Member m:
                    Enqueue(m.Origin);
                    break;
            }
        }

        return null;
    }
}
