using ScipSharp.Indexer.Sql.Lexing;

namespace ScipSharp.Indexer.Sql.Syntax;

/// <summary>
/// Recovers the structure of a data type that <see cref="SqlParser.ParseType"/> has already skipped over: the fields of
/// <c>STRUCT&lt;a INT64, b STRUCT&lt;c STRING&gt;&gt;</c> (BigQuery), <c>STRUCT&lt;a: INT&gt;</c> (Spark family),
/// <c>ROW(a INT)</c> (Trino), <c>STRUCT(a INT)</c> (DuckDB), <c>Tuple(a Int32)</c> / <c>Nested(a Int32)</c>
/// (ClickHouse), <c>OBJECT(a INT)</c> (Snowflake), the element of <c>ARRAY&lt;T&gt;</c>, <c>Array(T)</c>, <c>T[]</c>,
/// <c>MAP&lt;K, V&gt;</c>, and named (user-defined) types. The scan is a single forward pass over the type's tokens.
/// </summary>
public sealed partial class SqlParser
{
    /// <summary>Nesting beyond this depth is not modelled (the rest of the type is skipped).</summary>
    private const int MaxTypeDepth = 64;

    private readonly record struct TypeArg(Ident? Name, TypeSpec? Type, int Start, int End);

    /// <summary>The structure of the type in tokens <c>[from, to)</c>; null when it has none worth resolving.</summary>
    private TypeSpec? ScanTypeSpec(int from, int to)
    {
        if (to <= from || to > _t.Count)
        {
            return null;
        }

        var i = from;
        var pending = 0;
        var spec = ScanType(ref i, to, 0, ref pending);
        return spec is { IsStructured: true } ? spec : null;
    }

    private TypeSpec? ScanType(ref int i, int end, int depth, ref int pending)
    {
        if (depth > MaxTypeDepth || i >= end || !_t[i].IsName)
        {
            return null;
        }

        var first = _t[i];
        var parts = new List<Ident> { MakeIdent(first) };
        i++;
        while (i + 1 < end && _t[i].IsOp(".") && _t[i + 1].IsName)
        {
            parts.Add(MakeIdent(_t[i + 1]));
            i += 2;
        }

        var upper = parts.Count == 1 && first.IsWord ? first.Upper : "";
        return ScanTypeRest(ref i, end, depth, ref pending, upper, parts);
    }

    /// <summary>After the type name: its arguments, array suffixes, and the resulting structure.</summary>
    private TypeSpec? ScanTypeRest(ref int i, int end, int depth, ref int pending, string upper, List<Ident>? parts)
    {
        List<TypeArg>? args = null;
        if (i < end && _t[i].IsOp("<") && upper.Length > 0)
        {
            args = ScanTypeArgs(ref i, end, ">", depth, ref pending);
        }
        else if (i < end && _t[i].IsOp("("))
        {
            args = ScanTypeArgs(ref i, end, ")", depth, ref pending);
        }

        TypeSpec? spec;
        switch (upper)
        {
            case "STRUCT" or "ROW" or "OBJECT" or "TUPLE" or "RECORD" when args is not null:
                spec = Fields(args) is { } fs ? new TypeSpec { Fields = fs } : null;
                break;
            case "NESTED" when args is not null:
                spec = Fields(args) is { } nfs ? new TypeSpec { Element = new TypeSpec { Fields = nfs } } : null;
                break;
            case "ARRAY" or "LIST" or "SET" or "MULTISET" or "VARRAY" when args is { Count: > 0 }:
                spec = args[0].Type is { } el ? new TypeSpec { Element = el } : null;
                break;
            case "MAP" when args is { Count: > 1 }:
                spec = args[1].Type is { } value ? new TypeSpec { Element = value } : null;
                break;
            case "NULLABLE" or "LOWCARDINALITY" when args is { Count: > 0 }:
                spec = args[0].Type;
                break;
            default:
                spec = parts is not null && args is null && !Keywords.BuiltinTypes.Contains(upper) ? new TypeSpec { Named = new QName(parts) } : null;
                break;
        }

        // Array suffixes: T[], T[3], T ARRAY (PostgreSQL, DuckDB, HANA).
        while (i < end)
        {
            if (_t[i].IsOp("["))
            {
                while (i < end && !_t[i].IsOp("]") && !_t[i].IsTerminator)
                {
                    i++;
                }

                if (i < end && _t[i].IsOp("]"))
                {
                    i++;
                }

                spec = spec is null ? null : new TypeSpec { Element = spec };
                continue;
            }

            if (_t[i].Is("ARRAY") && !(i + 1 < end && (_t[i + 1].IsOp("<") || _t[i + 1].IsOp("("))))
            {
                i++;
                spec = spec is null ? null : new TypeSpec { Element = spec };
                continue;
            }

            break;
        }

        return spec;
    }

    private List<FieldDef>? Fields(List<TypeArg> args)
    {
        List<FieldDef>? fields = null;
        foreach (var a in args)
        {
            if (a.Name is { } n)
            {
                (fields ??= []).Add(new FieldDef(n, a.Type, TextOf(a.Start, a.End)));
            }
        }

        return fields;
    }

    /// <summary>
    /// At <c>&lt;</c> or <c>(</c>: the comma-separated arguments up to the matching closer. Each is <c>name type</c>,
    /// <c>name: type</c> or a bare type; field attributes (<c>NOT NULL</c>, <c>OPTIONS(…)</c>, <c>COMMENT '…'</c>) are
    /// skipped. A <c>&gt;&gt;</c> token closes this list and the enclosing one (<paramref name="pending"/>).
    /// </summary>
    private List<TypeArg> ScanTypeArgs(ref int i, int end, string closer, int depth, ref int pending)
    {
        i++; // opener
        var args = new List<TypeArg>();
        while (i < end)
        {
            var tk = _t[i];
            if (tk.IsOp(closer))
            {
                i++;
                return args;
            }

            if (closer == ">" && tk.IsOp(">>"))
            {
                i++;
                pending++;
                return args;
            }

            if (tk.IsTerminator || tk.IsOp(")") || tk.IsOp("]") || tk.IsOp(">") || tk.IsOp(">>"))
            {
                return args; // mismatched closer: leave it to the enclosing level
            }

            var start = i;
            Ident? name = null;
            TypeSpec? type = null;
            var next = i + 1 < end ? _t[i + 1] : null;
            if (tk.IsName && next is not null && next.Kind == TokenKind.Variable && next.Text.Length > 1 && next.Text[0] == ':')
            {
                // Spark "a: INT" lexes ":INT" as a bind variable.
                name = MakeIdent(tk);
                i += 2;
                type = ScanTypeRest(ref i, end, depth + 1, ref pending, next.Text[1..].ToUpperInvariant(), null);
            }
            else if (tk.IsName && next is not null && (next.IsName || next.IsOp(":")) && !IsTypeSuffixWord(next))
            {
                name = MakeIdent(tk);
                i++;
                if (_t[i].IsOp(":"))
                {
                    i++;
                }

                type = ScanType(ref i, end, depth + 1, ref pending);
            }
            else
            {
                type = ScanType(ref i, end, depth + 1, ref pending);
            }

            if (pending > 0)
            {
                // The inner list's '>>' closed this list too.
                pending--;
                args.Add(new TypeArg(name, type, start, i));
                return args;
            }

            // Attributes up to the next ',' or the closer at this level.
            var nest = 0;
            while (i < end && !_t[i].IsTerminator)
            {
                var x = _t[i];
                if (nest == 0 && (x.IsOp(",") || x.IsOp(closer) || (closer == ">" && x.IsOp(">>"))))
                {
                    break;
                }

                if (x.IsOp("(") || x.IsOp("["))
                {
                    nest++;
                }
                else if (x.IsOp(")") || x.IsOp("]"))
                {
                    if (nest == 0)
                    {
                        break;
                    }

                    nest--;
                }

                i++;
            }

            args.Add(new TypeArg(name, type, start, i));
            if (i < end && _t[i].IsOp(","))
            {
                i++;
            }
            else if (i == start)
            {
                return args; // no progress: give up on this list
            }
        }

        return args;
    }

    /// <summary>Words that continue a type rather than follow a field name (<c>DOUBLE PRECISION</c>, <c>INT ARRAY</c>).</summary>
    private static bool IsTypeSuffixWord(Token t) => t.IsWord && t.Upper is "PRECISION" or "VARYING" or "ARRAY" or "UNSIGNED" or "WITH" or "WITHOUT";
}
