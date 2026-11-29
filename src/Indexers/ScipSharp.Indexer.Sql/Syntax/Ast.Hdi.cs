namespace ScipSharp.Indexer.Sql.Syntax;

// AST of the SAP HANA HDI design-time artefacts that are not SQL (JSON and XML). Their identifiers carry synthetic
// tokens whose offsets point into the artefact's text, so occurrences land on the JSON string or XML attribute value.

/// <summary>Object references from <c>.hdbrole</c>, <c>.hdbgrants</c> and <c>.hdbanalyticprivilege</c> artefacts.</summary>
public sealed class HdiObjectRefsStmt : Stmt
{
    /// <summary>Referenced objects with the privilege's object type (<c>TABLE</c>, <c>PROCEDURE</c>, ...; empty if not given).</summary>
    public List<(QName Name, string Type)> Objects { get; } = [];

    public List<Ident> Schemas { get; } = [];
}

/// <summary>A calculation view (<c>.hdbcalculationview</c>).</summary>
public sealed class CalcViewStmt(Ident name) : Stmt
{
    public Ident Name { get; } = name;

    public string Description { get; set; } = "";

    public string DataCategory { get; set; } = "";

    public List<CalcDataSource> DataSources { get; } = [];

    public List<CalcNode> Nodes { get; } = [];

    /// <summary>The output (<c>logicalModel</c>); its <see cref="CalcNode.Id"/> references the top node.</summary>
    public CalcNode? Output { get; set; }

    /// <summary>Input parameters and variables (<c>localVariables/variable</c>).</summary>
    public List<Ident> Parameters { get; } = [];
}

/// <summary>A <c>DataSource</c>: a table, view, synonym or another calculation view.</summary>
public sealed class CalcDataSource(Ident id, QName? resource) : Stmt
{
    public Ident Id { get; } = id;

    public QName? Resource { get; } = resource;
}

/// <summary>A node (<c>calculationView</c>: projection, join, aggregation, union, rank, ...) or the logical model.</summary>
public sealed class CalcNode(Ident id, string type) : Stmt
{
    public Ident Id { get; } = id;

    public string Type { get; } = type;

    public List<CalcColumn> Columns { get; } = [];

    public List<CalcInput> Inputs { get; } = [];

    /// <summary>Column names used by the node's filter expression and join attributes.</summary>
    public List<Ident> Uses { get; } = [];

    public List<Ident> ParameterUses { get; } = [];
}

/// <summary>A view attribute, calculated attribute, measure or output attribute.</summary>
public sealed class CalcColumn(Ident id, string role) : Stmt
{
    public Ident Id { get; } = id;

    /// <summary><c>attribute</c>, <c>measure</c>, <c>calculated attribute</c>, ...</summary>
    public string Role { get; } = role;

    public string Description { get; set; } = "";

    /// <summary>Output columns: <c>keyMapping</c>/<c>measureMapping</c> (node, column).</summary>
    public (Ident Node, Ident Column)? Mapping { get; set; }

    /// <summary>Column names in the formula (candidates; names that match no column are ignored).</summary>
    public List<Ident> FormulaNames { get; } = [];

    public List<Ident> ParameterUses { get; } = [];
}

/// <summary>An <c>input</c> of a node with its attribute mappings.</summary>
public sealed class CalcInput(Ident node) : Stmt
{
    public Ident Node { get; } = node;

    public List<(Ident? Target, Ident? Source)> Mappings { get; } = [];
}
