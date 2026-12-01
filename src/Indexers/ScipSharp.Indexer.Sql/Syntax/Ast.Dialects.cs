namespace ScipSharp.Indexer.Sql.Syntax;

/// <summary>A lambda <c>x -> x + 1</c> or <c>(a, b) -> a + b</c> (Trino, Spark, DuckDB, ClickHouse, Snowflake): its parameters are locals of the body.</summary>
public sealed class LambdaExpr(List<Ident> parameters, Expr body) : ExprItem
{
    public List<Ident> Parameters { get; } = parameters;

    public Expr Body { get; } = body;
}

/// <summary>
/// Field access on an operand that is not a plain name chain: <c>(rec).field</c>, <c>(t.col).a.b</c>, <c>arr[OFFSET(0)].a</c>,
/// <c>:rec.a.b</c>. <see cref="Target"/> is the operand (a name or a variable).
/// </summary>
public sealed class FieldAccess(ExprItem target, List<Ident> path) : ExprItem
{
    public ExprItem Target { get; } = target;

    public List<Ident> Path { get; } = path;
}

/// <summary>
/// A struct literal with named fields: BigQuery <c>STRUCT(1 AS a)</c> or DuckDB <c>{'a': 1}</c>.
/// Each field's value expression is bound in the enclosing scope.
/// </summary>
public sealed class StructLiteral(List<(Ident Name, Expr Value)> fields) : ExprItem
{
    public List<(Ident Name, Expr Value)> Fields { get; } = fields;

    /// <summary>Names in unnamed field values (bound, but they define no field).</summary>
    public List<ExprItem> Unnamed { get; init; } = [];
}

/// <summary>
/// The structure of a declared data type, as far as it matters for field resolution: the fields of a
/// <c>STRUCT&lt;…&gt;</c> / <c>ROW(…)</c> / <c>Tuple(…)</c> / <c>OBJECT(…)</c>, the element of an array, map or
/// <c>Nested(…)</c>, or a named (user-defined) type.
/// </summary>
public sealed class TypeSpec
{
    public List<FieldDef>? Fields { get; init; }

    /// <summary>Array / multiset element, map value, or the rows of a ClickHouse <c>Nested</c>.</summary>
    public TypeSpec? Element { get; init; }

    /// <summary>A user-defined type (composite, object or table type), resolved by the binder.</summary>
    public QName? Named { get; init; }

    public bool IsStructured => Fields is not null || Named is not null || Element is { IsStructured: true };
}

/// <summary>A declared field of a structured type (<c>a INT64</c> in <c>STRUCT&lt;a INT64&gt;</c>).</summary>
public sealed class FieldDef(Ident name, TypeSpec? type, string text)
{
    public Ident Name { get; } = name;

    public TypeSpec? Type { get; } = type;

    /// <summary>The field declaration's source text (documentation).</summary>
    public string Text { get; } = text;
}
