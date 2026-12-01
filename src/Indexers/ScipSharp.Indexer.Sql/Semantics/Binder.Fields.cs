using ScipSharp.Indexer.Sql.Syntax;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Sql.Semantics;

/// <summary>
/// The structured type of a column, field, variable or alias: declared fields (STRUCT, ROW, Tuple, OBJECT, composite
/// literals), an element (arrays, maps, ClickHouse Nested), or a named composite / object type (its attributes).
/// </summary>
internal sealed class FieldType
{
    public List<OutCol>? Fields { get; init; }

    public FieldType? Element { get; init; }

    /// <summary>Symbol of a named composite / object / table type whose columns are the fields.</summary>
    public string? Named { get; init; }
}

/// <summary>
/// Fields below the column. Types are recorded per symbol (columns, fields, view columns, aliases, variables) as they are
/// defined; a path such as <c>t.col.a.b</c>, <c>(rec).a</c> or <c>x.a</c> (with <c>x</c> from <c>UNNEST(t.arr)</c>) walks
/// them one part at a time, so resolution is linear in the path length.
/// </summary>
internal sealed partial class Binder
{
    /// <summary>Bound on following element / named-type indirections (guards cyclic type definitions).</summary>
    private const int MaxTypeIndirections = 32;

    /// <summary>Types of global symbols recorded in this pass; the catalog pass's map is the fallback for forward references.</summary>
    private readonly Dictionary<string, FieldType> _types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, FieldType>? _finalTypes;

    /// <summary>Types of the current document's local symbols (emitting pass only: the catalog pass has no distinct locals).</summary>
    private readonly Dictionary<string, FieldType> _localTypes = new(StringComparer.Ordinal);

    /// <summary>Type of the last bound expression item / expression (when it is a single item).</summary>
    private FieldType? _itemType;
    private FieldType? _exprType;

    /// <summary>Result type and first-argument type of the last bound call.</summary>
    private FieldType? _callType;
    private FieldType? _callFirstArg;

    private FieldType? TypeOf(string? symbol)
    {
        if (symbol is null || symbol.Length == 0)
        {
            return null;
        }

        if (IsLocal(symbol))
        {
            return _emit ? _localTypes.GetValueOrDefault(symbol) : null;
        }

        return _types.GetValueOrDefault(symbol) ?? _finalTypes?.GetValueOrDefault(symbol);
    }

    private void SetType(string? symbol, FieldType? type)
    {
        if (symbol is null || symbol.Length == 0 || type is null)
        {
            return;
        }

        if (IsLocal(symbol))
        {
            if (_emit)
            {
                _localTypes[symbol] = type;
            }

            return;
        }

        // A global symbol must not carry fields that are locals of some document.
        if (!HasLocalFields(type))
        {
            _types[symbol] = type;
        }
    }

    private void CopyType(string? to, string? from)
    {
        if (to is not null && from is not null && to != from && TypeOf(from) is { } t)
        {
            SetType(to, t);
        }
    }

    private static bool HasLocalFields(FieldType type)
    {
        var t = type;
        for (var guard = 0; t is not null && guard < MaxTypeIndirections; guard++)
        {
            if (t.Fields is { } fs)
            {
                return fs.Any(f => f.Symbol is { } s && IsLocal(s));
            }

            t = t.Element;
        }

        return false;
    }

    /// <summary>Unwraps arrays, maps and collection types: the type whose fields a <c>.name</c> applies to.</summary>
    private (List<OutCol>? Fields, DbObject? Named) FieldsOf(FieldType? type)
    {
        var t = type;
        for (var guard = 0; t is not null && guard < MaxTypeIndirections; guard++)
        {
            if (t.Fields is { } fs)
            {
                return (fs, null);
            }

            if (t.Named is { } named)
            {
                if (LookupBySymbol(named) is { } obj && (obj.Columns.Count > 0 || TypeOf(named) is null))
                {
                    return (null, obj);
                }

                t = TypeOf(named);
                continue;
            }

            t = t.Element;
        }

        return (null, null);
    }

    /// <summary>The element of an array (or the value of a map); a collection type's element.</summary>
    private FieldType? ElementOf(FieldType? type)
    {
        var t = type;
        for (var guard = 0; t is not null && guard < MaxTypeIndirections; guard++)
        {
            if (t.Element is { } e)
            {
                return e;
            }

            if (t.Named is { } named && TypeOf(named) is { } nt)
            {
                t = nt;
                continue;
            }

            return null;
        }

        return null;
    }

    /// <summary>The fields of a struct-typed element, as source columns (<c>UNNEST(arr)</c> of <c>ARRAY&lt;STRUCT&lt;…&gt;&gt;</c>).</summary>
    private List<OutCol>? ElementFields(FieldType? element)
    {
        if (element is null)
        {
            return null;
        }

        var (fields, named) = FieldsOf(element.Element is null ? element : null);
        if (fields is not null)
        {
            return [.. fields.Select(f => new OutCol(f.Key, f.Name, f.Symbol) { Source = f.Symbol })];
        }

        return named is not null ? ColumnsOf(named) : null;
    }

    /// <summary>The symbol of field <paramref name="key"/> of a value of symbol <paramref name="symbol"/>.</summary>
    private string? FieldSymbol(string symbol, string key)
    {
        var (fields, named) = FieldsOf(TypeOf(symbol));
        if (fields is not null)
        {
            return fields.FirstOrDefault(f => f.Key == key)?.Symbol;
        }

        return named is not null ? FindColumn(named, key)?.Symbol : null;
    }

    /// <summary>
    /// Resolves <c>parts[from..]</c> as a field path below <paramref name="symbol"/>, emitting a reference per resolved
    /// part. Stops (without attributing anything) at the first part that is not a declared field.
    /// </summary>
    private string? WalkPath(string? symbol, IReadOnlyList<Ident> parts, int from)
    {
        for (var i = from; i < parts.Count; i++)
        {
            if (symbol is null)
            {
                return null;
            }

            var field = FieldSymbol(symbol, parts[i].Key);
            if (field is null)
            {
                return null;
            }

            Ref(parts[i].Token, field, Kind.Field, parts[i].Text);
            symbol = field;
        }

        return symbol;
    }

    /// <summary>
    /// Defines the declared fields of <paramref name="spec"/>. Fields of a global column are terms below it
    /// (<c>t#col.a.b.</c>, array elements are transparent); fields of a local (variable, alias) are locals.
    /// </summary>
    private FieldType? BuildType(TypeSpec? spec, SymbolDescriptor[]? parent, bool nested = false)
    {
        if (spec is null)
        {
            return null;
        }

        EnsureStack();
        if (spec.Fields is { } fields)
        {
            var list = new List<OutCol>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var f in fields)
            {
                if (!seen.Add(f.Name.Key))
                {
                    continue;
                }

                SymbolDescriptor[]? descriptors = parent is null ? null : [.. parent, SymbolNames.Term(f.Name.Key)];
                var sym = descriptors is null ? NewLocal() : Sym(descriptors);
                Def(f.Name.Token, sym, Kind.Field, f.Name.Text, [Code(f.Text)]);
                list.Add(new OutCol(f.Name.Key, f.Name.Text, sym));
                SetType(sym, BuildType(f.Type, descriptors, nested: true));
            }

            return new FieldType { Fields = list };
        }

        if (spec.Element is { } el)
        {
            return BuildType(el, parent, nested) is { } e ? new FieldType { Element = e } : null;
        }

        if (spec.Named is { } q && FindRelation(q) is { Kind: ObjectKind.Type or ObjectKind.Table } named)
        {
            if (nested)
            {
                ResolveRelationRef(q, Kind.Type);
            }

            return new FieldType { Named = named.Symbol };
        }

        return null;
    }

    /// <summary>Defines the fields of a column / attribute and records its type.</summary>
    private void DefineColumnType(DbObject obj, Ident column, string columnSymbol, TypeSpec? spec)
    {
        if (spec is not null)
        {
            SetType(columnSymbol, BuildType(spec, [.. obj.Descriptors, SymbolNames.Term(column.Key)]));
        }
    }

    /// <summary>A struct literal: its named fields are locals typed by their values.</summary>
    private FieldType BindStructLiteral(StructLiteral s, Scope scope)
    {
        var list = new List<OutCol>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (name, value) in s.Fields)
        {
            var valueSym = BindExpr(value, scope);
            var valueType = _exprType;
            if (!seen.Add(name.Key))
            {
                continue;
            }

            var local = NewLocal();
            Def(name.Token, local, Kind.Field, name.Text, [Code("struct field " + name.Text)]);
            list.Add(new OutCol(name.Key, name.Text, local) { Source = valueSym });
            SetType(local, valueType);
        }

        foreach (var item in s.Unnamed)
        {
            BindItem(item, scope);
        }

        return new FieldType { Fields = list };
    }

    /// <summary>Result type of calls that pass a structured value through (element access, aggregation, coalescing).</summary>
    private FieldType? CallType(FuncCall f, FieldType? firstArg)
    {
        if (firstArg is null || f.Name.Parts.Count != 1)
        {
            return null;
        }

        return f.Name.Last.Token.Upper switch
        {
            "UNNEST" or "EXPLODE" or "EXPLODE_OUTER" or "ELEMENT_AT" or "ARRAY_FIRST" or "ARRAY_LAST" or "ARRAYELEMENT" or "GET" => ElementOf(firstArg),
            "ANY_VALUE" or "MIN" or "MAX" or "COALESCE" or "IFNULL" or "NVL" or "ISNULL" or "FIRST" or "LAST" or "FIRST_VALUE" or "LAST_VALUE"
                or "LAG" or "LEAD" or "NTH_VALUE" or "ARBITRARY" or "ANY" or "ASSUMENOTNULL" or "TONULLABLE" or "NULLIF" or "ARRAY_CONCAT"
                or "ARRAY_REVERSE" or "ARRAY_SLICE" or "ARRAY_DISTINCT" => firstArg,
            "ARRAY_AGG" or "COLLECT_LIST" or "COLLECT_SET" or "LIST" or "GROUPARRAY" => new FieldType { Element = firstArg },
            _ => null,
        };
    }

    private static bool IsUnnestFunction(FuncCall call) =>
        call.Name.Parts.Count == 1 && call.Name.Last.Token.Upper is "UNNEST" or "EXPLODE" or "EXPLODE_OUTER" or "INLINE" or "INLINE_OUTER" or "TABLE";
}
