using System.Text;
using ScipSharp.Indexer.Cap.Model;
using ScipSharp.Indexer.Cap.Syntax;
using ScipSharp.Indexer.Cap.Vocabularies;

namespace ScipSharp.Indexer.Cap.Semantics;

/// <summary>An i18n text referenced as <c>{i18n&gt;key}</c>.</summary>
internal sealed record I18nTarget(I18nFile File, I18nEntry Entry);

/// <summary>Creates <see cref="SymbolInformation"/> (kind, display name, docs, signature, relationships) for model objects.</summary>
internal sealed class SymbolInfos(CapModel model, I18nCatalog i18n, SymbolRegistry registry)
{
    private const int MaxSignatureLength = 400;

    /// <summary>Annotations whose text documents a definition.</summary>
    private static readonly string[] DocAnnotations = ["title", "description", "Core.Description", "Common.Label", "EndUserText.label"];

    public SymbolInformation Create(string symbol, object? target)
    {
        var info = target switch
        {
            Def d => ForDef(d),
            Member m => ForMember(m),
            NamespaceRef n => new SymbolInformation { Kind = SymbolInformation.Types.Kind.Namespace, DisplayName = n.FullName[(n.FullName.LastIndexOf('.') + 1)..] },
            I18nTarget t => ForI18n(t),
            VocabTerm t => Vocabulary(SymbolInformation.Types.Kind.Property, t.Name, t.Description, $"Term `{t.FullName}`" + (t.Type.Length > 0 ? $": `{t.Type}`" : "")),
            VocabType t => Vocabulary(
                t.Kind switch
                {
                    VocabTypeKind.Enum => SymbolInformation.Types.Kind.Enum,
                    VocabTypeKind.Definition => SymbolInformation.Types.Kind.TypeAlias,
                    _ => SymbolInformation.Types.Kind.Struct,
                },
                t.Name,
                t.Description,
                $"Vocabulary type `{t.FullName}`" + (t.BaseType is { } b ? $": `{b}`" : "")),
            VocabProperty p => Vocabulary(SymbolInformation.Types.Kind.Property, p.Name, p.Description, $"Property `{p.Name}` of `{p.RecordType.FullName}`: `{p.Type}`", ODataSymbols.Type(p.RecordType)),
            VocabEnumMember m => Vocabulary(SymbolInformation.Types.Kind.EnumMember, m.Name, m.Description, $"Member `{m.Name}` of `{m.Enum.FullName}`", ODataSymbols.Type(m.Enum)),
            AppliedAnnotation a => ForAppliedAnnotation(symbol, a),
            ODataTarget o => new SymbolInformation { Kind = o.Kind, DisplayName = DisplayFromSymbol(symbol), Documentation = { o.Documentation } },
            _ => new SymbolInformation { DisplayName = DisplayFromSymbol(symbol) },
        };
        info.Symbol = symbol;
        return info;
    }

    private static SymbolInformation Vocabulary(SymbolInformation.Types.Kind kind, string name, string description, string signature, string? enclosing = null)
    {
        var info = new SymbolInformation { Kind = kind, DisplayName = name };
        info.Documentation.Add(signature);
        if (description.Length > 0)
        {
            info.Documentation.Add(description);
        }

        if (enclosing is not null)
        {
            info.EnclosingSymbol = enclosing;
        }

        return info;
    }

    private SymbolInformation ForAppliedAnnotation(string symbol, AppliedAnnotation a)
    {
        var info = new SymbolInformation
        {
            Kind = SymbolInformation.Types.Kind.Property,
            DisplayName = "@" + a.Term.Name + (string.IsNullOrEmpty(a.Qualifier) ? "" : "#" + a.Qualifier),
            EnclosingSymbol = a.OwnerSymbol,
        };
        info.Documentation.Add($"Annotation `@{a.Key}`");
        var relationships = new List<Relationship>();
        AddRelationship(relationships, symbol, ODataSymbols.Term(a.Term), a.Term, r => r.IsReference = true);
        if (ODataOwner(a.Owner) is { } odataOwner)
        {
            var odata = ODataSymbols.Annotation(odataOwner, a.Term.FullName, a.Qualifier);
            AddRelationship(relationships, symbol, odata, new ODataTarget(SymbolInformation.Types.Kind.Property, $"Annotation `@{a.Key}` in the OData service"), r => r.IsReference = true);
        }

        info.Relationships.AddRange(relationships);
        return info;
    }

    /// <summary>The <c>scip-odata</c> symbol of a CAP service entity, bound action or element of a service entity (see <see cref="CapModel.ODataSymbol(object)"/>).</summary>
    private string? ODataOwner(object owner) => model.ODataSymbol(owner)?.Symbol;

    /// <summary>Relationships from CAP service definitions to the symbols of the OData service CAP serves.</summary>
    private void AddODataRelationships(List<Relationship> relationships, string self, object target)
    {
        if (model.ODataSymbol(target) is not { } odata)
        {
            return;
        }

        AddRelationship(relationships, self, odata.Symbol, new ODataTarget(odata.Kind, odata.Documentation), r => r.IsReference = true);
        if (odata.EntitySet is { } set)
        {
            AddRelationship(relationships, self, set, new ODataTarget(SymbolInformation.Types.Kind.Field, odata.Documentation.Replace("Entity type", "Entity set", StringComparison.Ordinal)), r => r.IsReference = true);
        }
    }

    private static SymbolInformation ForI18n(I18nTarget t)
    {
        var info = new SymbolInformation { Kind = SymbolInformation.Types.Kind.Constant, DisplayName = t.Entry.Key };
        if (t.Entry.Value.Length > 0)
        {
            info.Documentation.Add(t.Entry.Value);
        }

        return info;
    }

    private static string DisplayFromSymbol(string symbol)
    {
        if (!SymbolParser.TryParse(symbol, out var parsed, out _) || parsed.Descriptors.Count == 0)
        {
            return symbol;
        }

        return parsed.Descriptors[^1].Name;
    }

    private static SymbolInformation.Types.Kind KindOf(Def d) => d.Kind switch
    {
        DefinitionKind.Entity => SymbolInformation.Types.Kind.Class,
        DefinitionKind.Aspect => SymbolInformation.Types.Kind.Mixin,
        DefinitionKind.Type when d.Syntax?.Enum is not null => SymbolInformation.Types.Kind.Enum,
        DefinitionKind.Type when d.Syntax?.Elements is not null || d.Syntax?.Type is StructType => SymbolInformation.Types.Kind.Struct,
        DefinitionKind.Type when d.Syntax is null => SymbolInformation.Types.Kind.Type,
        DefinitionKind.Type => SymbolInformation.Types.Kind.TypeAlias,
        DefinitionKind.Event => SymbolInformation.Types.Kind.Event,
        DefinitionKind.Service => SymbolInformation.Types.Kind.Interface,
        DefinitionKind.Context => SymbolInformation.Types.Kind.Namespace,
        DefinitionKind.Action => SymbolInformation.Types.Kind.Method,
        DefinitionKind.Function => SymbolInformation.Types.Kind.Function,
        DefinitionKind.Annotation => SymbolInformation.Types.Kind.Attribute,
        _ => SymbolInformation.Types.Kind.UnspecifiedKind,
    };

    private SymbolInformation ForDef(Def d)
    {
        var info = new SymbolInformation { Kind = d.IsPhantom ? SymbolInformation.Types.Kind.UnspecifiedKind : KindOf(d), DisplayName = d.Name };
        if (d.Syntax is { } s)
        {
            AddDocs(info, s.Doc, s.Annotations, d.File);
            SetSignature(info, d.File, s.SignatureSpan);
        }
        else if (d.IsPhantom)
        {
            info.Documentation.Add($"Imported from `{d.File.AbsolutePath}` (package not installed).");
        }
        else if (BuiltIns.Types.TryGetValue(d.Name, out var description))
        {
            info.Documentation.Add($"Built-in type `{d.FullName}`: {description}.");
        }

        if (d.Parent is { } parent)
        {
            info.EnclosingSymbol = parent.Symbol;
        }

        var relationships = new List<Relationship>();
        foreach (var (name, scope) in (d.Syntax?.Includes.Select(n => (n, d.Scope)) ?? []).Concat(d.Includes))
        {
            if (model.ResolveDefOnly(name, scope) is { } include && include != d)
            {
                AddRelationship(relationships, d.Symbol, include, r => r.IsImplementation = true);
            }
        }

        if (d.TextsOf is { } textsOf)
        {
            info.Documentation.Add($"Generated entity with the translated texts of `{textsOf.FullName}`.");
        }

        if (d.ExposedFrom is { } exposedFrom)
        {
            info.Documentation.Add($"Auto-exposed in `{d.Parent?.FullName}` as a projection on `{exposedFrom.FullName}`.");
            AddRelationship(relationships, d.Symbol, exposedFrom, r => r.IsReference = true);
        }

        if (d.Query is { } q && PrimarySource(d, q) is { } source)
        {
            AddRelationship(relationships, d.Symbol, source, r => r.IsReference = true);
        }

        if (model.TypeDefinition(d.Type, d.Scope) is { } type)
        {
            AddRelationship(relationships, d.Symbol, type, r => r.IsTypeDefinition = true);
        }

        AddODataRelationships(relationships, d.Symbol, d);
        info.Relationships.AddRange(relationships);
        return info;
    }

    private Def? PrimarySource(Def d, Query q)
    {
        var select = q as SelectQuery ?? (q as SetQuery)?.Queries.OfType<SelectQuery>().FirstOrDefault();
        return select is null ? null : model.QueryScope(d, select, d.Scope).Primary as Def;
    }

    private static SymbolInformation.Types.Kind KindOf(Member m) => m.Kind switch
    {
        MemberKind.Action => SymbolInformation.Types.Kind.Method,
        MemberKind.Function => SymbolInformation.Types.Kind.Method,
        MemberKind.Parameter => SymbolInformation.Types.Kind.Parameter,
        MemberKind.EnumValue => SymbolInformation.Types.Kind.EnumMember,
        _ => SymbolInformation.Types.Kind.Field,
    };

    private SymbolInformation ForMember(Member m)
    {
        var info = new SymbolInformation
        {
            Kind = m.IsPhantom ? SymbolInformation.Types.Kind.UnspecifiedKind : KindOf(m),
            DisplayName = m.Name,
            EnclosingSymbol = m.Parent?.Symbol ?? m.Owner.Symbol,
        };
        if (m.Decl is { } e)
        {
            AddDocs(info, e.Doc, e.Annotations, m.File);
            SetSignature(info, m.File, e.SignatureSpan);
        }
        else if (m.Action is { } a)
        {
            AddDocs(info, a.Doc, a.Annotations, m.File);
            SetSignature(info, m.File, a.SignatureSpan);
        }
        else if (m.Column is { } c)
        {
            AddDocs(info, c.Doc, c.Annotations, m.File);
            SetSignature(info, m.File, c.Span);
        }
        else if (m.EnumDecl is { } v)
        {
            AddDocs(info, v.Doc, v.Annotations, m.File);
            SetSignature(info, m.File, v.Span);
        }

        if (m.GeneratedDoc is { } generatedDoc)
        {
            info.Documentation.Add(generatedDoc);
        }
        else if (m.GeneratedTarget is { } generated)
        {
            info.Documentation.Add($"Generated association to `{generated.FullName}`.");
        }
        else if (m.Decl is null && m.Column is null && m.Action is null && m.EnumDecl is null && !m.IsPhantom)
        {
            info.Documentation.Add("Generated element.");
        }

        var relationships = new List<Relationship>();
        if (m.GeneratedTarget is { } target)
        {
            AddRelationship(relationships, m.Symbol, target, r => r.IsTypeDefinition = true);
        }

        if (m.Origin is { } origin && origin != m && origin.Symbol != m.Symbol)
        {
            AddRelationship(relationships, m.Symbol, origin, r => r.IsReference = true);
        }

        var typeDef = m.Column?.RedirectedTo is { } redirected
            ? model.ResolveName(redirected, m.Scope, null) as Def
            : model.TypeDefinition(m.Type, m.Scope);
        if (typeDef is not null)
        {
            AddRelationship(relationships, m.Symbol, typeDef, r => r.IsTypeDefinition = true);
        }

        AddODataRelationships(relationships, m.Symbol, m);
        info.Relationships.AddRange(relationships);
        return info;
    }

    private void AddRelationship(List<Relationship> into, string self, object target, Action<Relationship> configure)
    {
        var symbol = target switch
        {
            Def d => d.Symbol,
            Member m => m.Symbol,
            _ => "",
        };
        AddRelationship(into, self, symbol, target, configure);
    }

    private void AddRelationship(List<Relationship> into, string self, string symbol, object target, Action<Relationship> configure)
    {
        if (symbol.Length == 0 || symbol == self)
        {
            return;
        }

        var existing = into.FirstOrDefault(r => r.Symbol == symbol);
        if (existing is null)
        {
            existing = new Relationship { Symbol = symbol };
            into.Add(existing);
        }

        configure(existing);
        registry.Reference(symbol, target);
    }

    private void AddDocs(SymbolInformation info, string? doc, List<Annotation> annotations, ModelFile file)
    {
        if (!string.IsNullOrWhiteSpace(doc))
        {
            info.Documentation.Add(doc.Trim());
        }

        foreach (var name in DocAnnotations)
        {
            var a = annotations.FirstOrDefault(x => x.NameText == name);
            if (a?.Value is LiteralValue { IsString: true } literal && literal.Text.Length > 0)
            {
                info.Documentation.Add($"@{name}: {ResolveTexts(literal.Text, file)}");
            }
        }
    }

    /// <summary>Replaces <c>{i18n&gt;key}</c> with the text of the key, when found.</summary>
    private string ResolveTexts(string text, ModelFile file)
    {
        if (!text.Contains("{i18n>", StringComparison.Ordinal))
        {
            return text;
        }

        var b = new StringBuilder();
        var last = 0;
        foreach (var (start, key) in I18nCatalog.References(text))
        {
            if (i18n.Lookup(file.Directory, key) is { } hit)
            {
                b.Append(text, last, start - 6 - last).Append(hit.Entry.Value);
                last = start + key.Length + 1;
            }
        }

        return b.Append(text, last, text.Length - last).ToString();
    }

    private static void SetSignature(SymbolInformation info, ModelFile file, TextSpan span)
    {
        if (span.IsNone || file.IsCsn)
        {
            return;
        }

        var text = Normalize(file.Source.Slice(span.Start, span.End));
        if (text.Length > 0)
        {
            info.SignatureDocumentation = new Signature { Language = "cds", Text = text };
        }
    }

    /// <summary>Collapses whitespace and line comments of a source slice into a one-line signature.</summary>
    public static string Normalize(string text)
    {
        var b = new StringBuilder();
        var space = false;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                while (i < text.Length && text[i] != '\n')
                {
                    i++;
                }

                space = b.Length > 0;
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                space = b.Length > 0;
                continue;
            }

            if (space)
            {
                b.Append(' ');
                space = false;
            }

            b.Append(c);
            if (b.Length > MaxSignatureLength)
            {
                b.Append(" …");
                break;
            }
        }

        return b.ToString();
    }
}
