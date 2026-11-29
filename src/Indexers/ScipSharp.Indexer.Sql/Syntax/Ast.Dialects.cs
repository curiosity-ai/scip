namespace ScipSharp.Indexer.Sql.Syntax;

/// <summary>A lambda <c>x -> x + 1</c> or <c>(a, b) -> a + b</c> (Trino, Spark, DuckDB, ClickHouse, Snowflake): its parameters are locals of the body.</summary>
public sealed class LambdaExpr(List<Ident> parameters, Expr body) : ExprItem
{
    public List<Ident> Parameters { get; } = parameters;

    public Expr Body { get; } = body;
}
