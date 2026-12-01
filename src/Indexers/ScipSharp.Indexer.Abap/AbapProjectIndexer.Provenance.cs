using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Syntax;
using ScipSharp.Indexer.Abap.Types;
using ScipSharp.Indexer.Abap.Types.Basic;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Where the operand of a dynamic statement comes from, when that is certainly a database column: <c>SELECT SINGLE col FROM tab INTO @lv</c>
/// (also <c>INTO @DATA(lv)</c>, <c>INTO (@a, @b)</c>, <c>SELECT SINGLE *</c>, <c>INTO CORRESPONDING FIELDS OF</c>), <c>SELECT … INTO TABLE @lt</c> /
/// <c>APPENDING TABLE</c> and the rows of <c>lt</c> (<c>LOOP AT lt INTO ls / ASSIGNING &lt;fs&gt; / REFERENCE INTO lr</c>, <c>READ TABLE</c>, <c>lt[ … ]-col</c>,
/// <c>VALUE #( lt[ … ]-col OPTIONAL )</c>), and variables assigned from those (<c>lv = ls-col.</c>). The operand gets a reference to the
/// column (<c>ZDISPATCH#HANDLER_CLASS.</c>, a CDS element, or an external field), and the values of the column in the table contents
/// kept in the repository are its possible targets (see <c>AbapProjectIndexer.TableContents.cs</c>).
/// </summary>
/// <remarks>
/// Intraprocedural and conservative, like the variables assigned once: a variable is followed only when it is a local of a method,
/// form or function module (or a global of a single-file program), every write to it is one of the statements above (or <c>CLEAR</c>,
/// <c>FREE</c>, <c>REFRESH</c>, <c>SORT</c>, <c>DELETE</c> of a table, which add no value), every read cannot change it, and no field symbol
/// or reference bound to its rows is written. Several such writes before the operand give several columns; any other write (a literal, a
/// parameter, a concatenation, a method call) gives none. Each write is analysed once; copies are followed at most
/// <see cref="MaxProvenanceDepth"/> steps, a variable with more than <see cref="MaxBindings"/> writes is not followed, and at most
/// <see cref="MaxCandidates"/> values are taken per operand; at most <see cref="MaxWritesPerOperand"/> writes are analysed for one operand.
/// </remarks>
internal sealed partial class AbapProjectIndexer
{
    private const int MaxProvenanceDepth = 8;
    private const int MaxBindings = 64;
    private const int MaxRowSources = 64;
    private const int MaxCandidates = 50;
    private const int MaxSpotsPerValue = 20;
    private const int MaxWritesPerOperand = 4096;

    private readonly Dictionary<DeclKey, VariableFlow> _flows = [];
    private readonly Dictionary<(string File, int Row, int Col), Origin?> _contributions = [];
    private readonly HashSet<(string File, int Row, int Col)> _contributionsInProgress = [];

    /// <summary>Set when an analysis stopped at the depth limit or at a cycle: its result depends on where it started and is not cached.</summary>
    private bool _truncated;

    /// <summary>The writes still to analyse for the current operand: a bound on the work per operand whatever the code.</summary>
    private int _budget;
    private readonly Dictionary<string, HashSet<string>> _keyFields = new(StringComparer.Ordinal);
    private readonly Dictionary<Column, List<(string Value, List<Cell> Spots)>> _columnValues = [];
    private readonly Dictionary<(string File, int Row, int Col), List<KnownName>> _namesAt = [];

    /// <summary>The literal equalities on key fields the rows of a column were selected with (a superset of the rows is fine).</summary>
    private sealed class KeyFilter : IEquatable<KeyFilter>
    {
        public static readonly KeyFilter None = new([]);

        public KeyFilter(IReadOnlyList<(string Key, string Value)> conditions)
        {
            Conditions = conditions;
            Text = string.Join("\u0001", conditions.Select(c => c.Key + "\u0002" + c.Value));
        }

        public IReadOnlyList<(string Key, string Value)> Conditions { get; }

        public string Text { get; }

        public bool Equals(KeyFilter? other) => other != null && other.Text == Text;

        public override bool Equals(object? obj) => obj is KeyFilter k && Equals(k);

        public override int GetHashCode() => Text.GetHashCode(StringComparison.Ordinal);
    }

    /// <summary>A column of a table or CDS entity (upper case), read with <see cref="Filter"/>.</summary>
    private sealed record Column(string Table, string Name, KeyFilter Filter);

    /// <summary>What a variable holds: values of columns, or rows (a structure, the rows of a table or of a reference to a row).</summary>
    private abstract record Origin;

    private sealed record ScalarOrigin(HashSet<Column> Columns) : Origin;

    private sealed record RowsOrigin(List<RowSource> Sources) : Origin;

    /// <summary>
    /// A source of rows: every component is the column of the same name of <see cref="StarTable"/> (<c>SELECT *</c>), or the components
    /// in <see cref="Map"/> are columns (null: a computed field, not a column); other components hold no value of the database.
    /// </summary>
    private sealed record RowSource(string? StarTable, KeyFilter Filter, Dictionary<string, Column?>? Map);

    /// <summary>The writes of a variable and whether it can be followed.</summary>
    private sealed class VariableFlow
    {
        public bool Clean { get; set; }

        public List<AbstractToken> Bindings { get; } = [];

        /// <summary>The field symbols and references bound to rows of this table (<c>ASSIGNING</c>, <c>REFERENCE INTO</c>).</summary>
        public List<AbstractToken> Aliases { get; } = [];
    }

    // ------------------------------------------------------------------ operands
    /// <summary>
    /// The names a dynamic operand holds: the one known statically, or else, when the operand comes from database columns, the
    /// values of those columns in the table contents of the repository (possible targets). The references to the columns are added here.
    /// </summary>
    private List<KnownName> Names(FileState f, IExpressionOrTokenNode? node)
    {
        if (Known(f, node) is { } known)
        {
            return [known];
        }

        if (OperandChain(node) is not { } chain || chain.GetLastToken() is not { } anchor || anchor.GetStart() is VirtualPosition)
        {
            return [];
        }

        var at = (f.Path, anchor.GetRow(), anchor.GetCol());
        if (_namesAt.TryGetValue(at, out var cached))
        {
            return cached;
        }

        var names = new List<KnownName>();
        _namesAt[at] = names;
        _budget = MaxWritesPerOperand;
        if (ChainOrigin(f, chain, anchor.GetStart(), 0) is not { } columns)
        {
            return names;
        }

        // in a stable order: the columns are a set
        var ordered = columns.OrderBy(c => c.Table, StringComparer.Ordinal).ThenBy(c => c.Name, StringComparer.Ordinal)
            .ThenBy(c => c.Filter.Text, StringComparer.Ordinal).ToList();
        foreach (var column in ordered)
        {
            if (ColumnSymbol(column.Table, column.Name) is { } symbol)
            {
                Add(f, FileState.RangeOf(anchor), symbol, Kind.Field, SymbolRole.UnspecifiedSymbolRole);
            }
        }

        // the distinct values of the columns, in the order of the rows
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var column in ordered)
        {
            foreach (var (value, spots) in ValuesOf(column))
            {
                if (names.Count >= MaxCandidates)
                {
                    return names;
                }

                if (seen.Add(value))
                {
                    names.Add(new KnownName(value, anchor, -1) { Spots = spots });
                }
            }
        }

        return names;
    }

    /// <summary>The field chain of an operand (<c>(x)</c>, a source, a function name).</summary>
    private static ExpressionNode? OperandChain(IExpressionOrTokenNode? node)
    {
        for (var depth = 0; depth < 8 && node is ExpressionNode e; depth++)
        {
            switch (e.Get())
            {
                case Ex.FieldChain:
                    return e;
                case Ex.Dynamic or Ex.Source or Ex.SimpleSource1 or Ex.SimpleSource2 or Ex.SimpleSource3 or Ex.SimpleSource4 or Ex.FunctionName:
                    var inner = e.GetChildren().OfType<ExpressionNode>().ToList();
                    if (inner.Count != 1)
                    {
                        return null;
                    }

                    node = inner[0];
                    continue;
                default:
                    return null;
            }
        }

        return null;
    }

    /// <summary>The distinct non-empty values of a column in the rows that match its filter, with where they are spelled.</summary>
    private List<(string Value, List<Cell> Spots)> ValuesOf(Column column)
    {
        if (_columnValues.TryGetValue(column, out var values))
        {
            return values;
        }

        values = [];
        _columnValues[column] = values;
        if (!_tableContents.TryGetValue(column.Table, out var contents))
        {
            return values;
        }

        var byValue = new Dictionary<string, List<Cell>>(StringComparer.Ordinal);
        foreach (var row in contents.Rows)
        {
            if (!column.Filter.Conditions.All(c => Matches(row.TryGetValue(c.Key, out var cell) ? cell.Value : "", c.Value))
                || !row.TryGetValue(column.Name, out var found))
            {
                continue;
            }

            var value = found.Value.Trim();
            if (value.Length == 0 || value.Length > MaxDynamicNameLength)
            {
                continue;
            }

            var upper = value.ToUpperInvariant();
            if (!byValue.TryGetValue(upper, out var spots))
            {
                if (byValue.Count >= MaxCandidates)
                {
                    continue;
                }

                byValue[upper] = spots = [];
                values.Add((upper, spots));
            }

            if (spots.Count < MaxSpotsPerValue && found.Length >= 0)
            {
                // the trimmed value inside the spelling
                var lead = found.Value.Length - found.Value.TrimStart().Length;
                spots.Add(found with { Column = found.Column + lead, Length = value.Length });
            }
        }

        return values;
    }

    /// <summary>A cell matches a literal of a key condition: numerically, or case-insensitively without trailing blanks.</summary>
    private static bool Matches(string cell, string literal)
    {
        var a = cell.Trim();
        var b = literal.Trim();
        if (long.TryParse(a, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var x)
            && long.TryParse(b, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var y))
        {
            return x == y;
        }

        return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    // ------------------------------------------------------------------ chains
    /// <summary>The columns a chain's value comes from: <c>lv</c>, <c>ls-col</c>, <c>&lt;fs&gt;-col</c>, <c>lr-&gt;col</c>, <c>lt[ … ]-col</c>.</summary>
    private HashSet<Column>? ChainOrigin(FileState f, ExpressionNode chain, Position at, int depth)
    {
        var c = chain.GetChildren();
        if (c.Count == 0 || c[0] is not ExpressionNode head || head.Get() is not (Ex.SourceField or Ex.SourceFieldSymbol) || VariableAt(f, head.GetFirstToken()) is not { } id)
        {
            return null;
        }

        if (c.Count == 1)
        {
            return OriginOf(f, id, at, depth) is ScalarOrigin scalar ? scalar.Columns : null;
        }

        var component = c switch
        {
            [_, TokenNode { } dash, ExpressionNode { } name] when dash.GetFirstToken().GetStr() == "-" && name.Get() is Ex.ComponentName => name,
            [_, TokenNode { } arrow, ExpressionNode { } name] when arrow.GetFirstToken().GetStr() == "->" && name.Get() is Ex.AttributeName => name,
            [_, ExpressionNode { } index, TokenNode { } dash, ExpressionNode { } name]
                when index.Get() is Ex.TableExpression && dash.GetFirstToken().GetStr() == "-" && name.Get() is Ex.ComponentName => name,
            _ => null,
        };
        return component != null && OriginOf(f, id, at, depth) is RowsOrigin rows ? ColumnsOf(rows, AbapSymbols.Upper(component.GetFirstToken().GetStr())) : null;
    }

    /// <summary>The columns a component of rows holds; null when it may be computed.</summary>
    private static HashSet<Column>? ColumnsOf(RowsOrigin rows, string component)
    {
        var columns = new HashSet<Column>();
        foreach (var source in rows.Sources)
        {
            if (source.StarTable != null)
            {
                columns.Add(new Column(source.StarTable, component, source.Filter));
            }
            else if (source.Map != null && source.Map.TryGetValue(component, out var column))
            {
                if (column == null)
                {
                    return null;
                }

                columns.Add(column);
            }
        }

        return columns;
    }

    /// <summary>The variable (or field symbol) the syntax check resolved at the token.</summary>
    private TypedIdentifier? VariableAt(FileState f, AbstractToken token)
    {
        if (token.GetStart() is VirtualPosition)
        {
            return null;
        }

        // the names in PERFORM (x) IN PROGRAM (y) are not checked: the variable in scope
        return _resolvedAt.GetValueOrDefault((f.Path, token.GetRow(), token.GetCol())) as TypedIdentifier
               ?? (f.StatementAt(token)?.Get() is St.Perform ? ScopeAt(f, token)?.FindVariable(token.GetStr()) : null);
    }

    // ------------------------------------------------------------------ variables
    /// <summary>What a variable holds at <paramref name="use"/>: the union of its writes before it; null when it cannot be followed.</summary>
    private Origin? OriginOf(FileState f, TypedIdentifier id, Position use, int depth)
    {
        if (depth > MaxProvenanceDepth)
        {
            _truncated = true;
            return null;
        }

        var flow = Flow(f, id);
        if (!flow.Clean)
        {
            return null;
        }

        foreach (var alias in flow.Aliases)
        {
            if (VariableAt(f, alias) is not { } aliasId || Flow(f, aliasId) is not { Clean: true } aliasFlow
                || aliasFlow.Bindings.Any(b => f.StatementAt(b)?.Get() is not (St.Loop or St.ReadTable)))
            {
                return null; // a field symbol or reference to its rows may change them
            }
        }

        Origin? result = null;
        foreach (var binding in flow.Bindings)
        {
            // every write must come from the database, also those after the use
            if (Contribution(f, binding, depth) is not { } contribution)
            {
                return null;
            }

            if (!binding.GetStart().IsBefore(use))
            {
                continue;
            }

            switch (result, contribution)
            {
                case (null, _):
                    result = contribution switch
                    {
                        ScalarOrigin s => new ScalarOrigin([.. s.Columns]),
                        RowsOrigin r => new RowsOrigin([.. r.Sources]),
                        _ => null,
                    };
                    break;
                case (ScalarOrigin a, ScalarOrigin b):
                    a.Columns.UnionWith(b.Columns);
                    break;
                case (RowsOrigin a, RowsOrigin b):
                    a.Sources.AddRange(b.Sources);
                    if (a.Sources.Count > MaxRowSources)
                    {
                        return null;
                    }

                    break;
                default:
                    return null;
            }
        }

        return result;
    }

    /// <summary>The writes of a variable, once; it is clean when every write and read is one that can be followed.</summary>
    private VariableFlow Flow(FileState f, TypedIdentifier id)
    {
        var key = Key(id.GetFilename(), id.GetToken(), id.GetName());
        if (_flows.TryGetValue(key, out var flow))
        {
            return flow;
        }

        flow = new VariableFlow();
        _flows[key] = flow;
        if (!VariableRange(f, id, key, out var from, out var to) || id.GetValue() != null)
        {
            return flow; // a constant, a VALUE, a variable of another file or of a program with includes
        }

        var declaration = id.GetToken();
        var at = new HashSet<(int, int)> { (declaration.GetRow(), declaration.GetCol()) };
        if (f.StatementAt(declaration)?.Get() is St.Select or St.SelectLoop or St.Loop or St.ReadTable or St.Move)
        {
            flow.Bindings.Add(declaration); // DATA(x), FIELD-SYMBOL(<x>) inline
        }

        foreach (var r in ReferencesByDeclaration().GetValueOrDefault(key) ?? [])
        {
            var token = r.Position.GetToken();
            if (r.Position.GetFilename() != f.Path || token.GetStart() is VirtualPosition)
            {
                return flow;
            }

            at.Add((token.GetRow(), token.GetCol()));
            if (token.GetRow() == declaration.GetRow() && token.GetCol() == declaration.GetCol())
            {
                continue;
            }

            if (f.StatementAt(token) is not { } statement)
            {
                return flow;
            }

            if (r.ReferenceType == ReferenceType.DataWriteReference)
            {
                switch (statement.Get())
                {
                    case St.Loop or St.ReadTable when !Same(RowTarget(statement), token):
                        // LOOP AT x ASSIGNING <fs>: the table, written through the field symbol, if at all
                        if (RowAlias(statement) is not { } alias || !Same(RowSourceToken(statement), token))
                        {
                            return flow;
                        }

                        flow.Aliases.Add(alias);
                        break;
                    case St.Select or St.SelectLoop or St.Loop or St.ReadTable or St.Move:
                        flow.Bindings.Add(token);
                        break;
                    case St.Clear or St.Free or St.Refresh or St.Sort or St.DeleteInternal:
                        break; // no value of another source
                    default:
                        return flow;
                }
            }
            else if (r.ReferenceType != ReferenceType.DataReadReference || !IsSafeRead(statement, token))
            {
                return flow;
            }
            else if (statement.Get() is St.Loop or St.ReadTable && Same(RowSourceToken(statement), token) && RowAlias(statement) is { } alias)
            {
                flow.Aliases.Add(alias);
            }
        }

        flow.Clean = flow.Bindings.Count <= MaxBindings && AllSpellingsRecorded(f, id, at, from, to);
        return flow;
    }

    /// <summary>The variable a <c>LOOP AT</c> or <c>READ TABLE</c> binds to a row (<c>INTO x</c>, <c>ASSIGNING &lt;x&gt;</c>, <c>REFERENCE INTO x</c>).</summary>
    private static AbstractToken? RowTarget(StatementNode statement)
    {
        var target = statement.FindDirectExpression<Ex.LoopTarget>() ?? statement.FindDirectExpression<Ex.ReadTableTarget>();
        return target?.FindDirectExpression<Ex.FSTarget>() is { } fs ? NameOfTarget(fs) : target?.FindDirectExpression<Ex.Target>() is { } t ? NameOfTarget(t) : null;
    }

    /// <summary>The table a <c>LOOP AT</c> or <c>READ TABLE</c> reads, when it is a single name.</summary>
    private static AbstractToken? RowSourceToken(StatementNode statement)
    {
        var source = statement.Get() is St.Loop ? statement.FindDirectExpression<Ex.LoopSource>()?.FindDirectExpression<Ex.SimpleSource2>() : statement.FindDirectExpression<Ex.SimpleSource2>();
        return source?.GetChildren() is [ExpressionNode { } chain] && chain.Get() is Ex.FieldChain && chain.GetChildren() is [ExpressionNode { } head]
               && head.Get() is Ex.SourceField or Ex.SourceFieldSymbol && head.GetFirstToken().GetStart() is not VirtualPosition
            ? head.GetFirstToken()
            : null;
    }

    /// <summary>The field symbol or reference a <c>LOOP AT</c> or <c>READ TABLE</c> binds to the rows (<c>ASSIGNING</c>, <c>REFERENCE INTO</c>).</summary>
    private static AbstractToken? RowAlias(StatementNode statement)
    {
        var target = statement.FindDirectExpression<Ex.LoopTarget>() ?? statement.FindDirectExpression<Ex.ReadTableTarget>();
        if (target == null || target.GetFirstToken().GetStr().Equals("INTO", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return target.FindDirectExpression<Ex.FSTarget>() is { } fs ? NameOfTarget(fs) : target.FindDirectExpression<Ex.Target>() is { } t ? NameOfTarget(t) : null;
    }

    /// <summary>The name of a target that is a single variable or field symbol (<c>x</c>, <c>DATA(x)</c>, <c>&lt;x&gt;</c>, <c>FIELD-SYMBOL(&lt;x&gt;)</c>).</summary>
    private static AbstractToken? NameOfTarget(ExpressionNode target)
    {
        if (target.GetChildren() is not [ExpressionNode only])
        {
            return null;
        }

        var field = only.Get() switch
        {
            Ex.TargetField or Ex.TargetFieldSymbol => only,
            Ex.InlineData => only.FindDirectExpression<Ex.TargetField>(),
            Ex.InlineFS => only.FindDirectExpression<Ex.TargetFieldSymbol>(),
            _ => null,
        };
        return field?.GetChildren() is [ExpressionNode { } name] && name.GetChildren() is [TokenNode { } token] && token.GetFirstToken().GetStart() is not VirtualPosition
            ? token.GetFirstToken()
            : null;
    }

    private static bool Same(AbstractToken? a, AbstractToken b) => a != null && a.GetRow() == b.GetRow() && a.GetCol() == b.GetCol();

    // ------------------------------------------------------------------ writes
    /// <summary>What one write gives the variable written at <paramref name="token"/>; null when it is not (only) from the database.</summary>
    private Origin? Contribution(FileState f, AbstractToken token, int depth)
    {
        var at = (f.Path, token.GetRow(), token.GetCol());
        if (_contributions.TryGetValue(at, out var cached))
        {
            return cached;
        }

        if (depth > MaxProvenanceDepth || --_budget < 0 || !_contributionsInProgress.Add(at))
        {
            _truncated = true;
            return null; // a cycle of copies, or too long a chain
        }

        var outer = _truncated;
        _truncated = false;
        Origin? origin = null;
        if (f.StatementAt(token) is { } statement)
        {
            origin = statement.Get() switch
            {
                St.Select or St.SelectLoop => statement.FindDirectExpression<Ex.Select>() is { } select ? SelectContribution(f, select, token) : null,
                St.Loop or St.ReadTable => RowBinding(f, statement, token, depth),
                St.Move => MoveContribution(f, statement, token, depth),
                _ => null,
            };
        }

        _contributionsInProgress.Remove(at);
        if (!_truncated)
        {
            _contributions[at] = origin;
        }

        _truncated |= outer;
        return origin;
    }

    /// <summary><c>LOOP AT lt INTO ls</c>, <c>READ TABLE lt ASSIGNING &lt;fs&gt;</c>, <c>REFERENCE INTO lr</c>: the rows of <c>lt</c>.</summary>
    private RowsOrigin? RowBinding(FileState f, StatementNode statement, AbstractToken token, int depth)
    {
        return Same(RowTarget(statement), token) && RowSourceToken(statement) is { } source && VariableAt(f, source) is { } table
            ? OriginOf(f, table, statement.GetStart(), depth + 1) as RowsOrigin
            : null;
    }

    /// <summary><c>lv = ls-col.</c>, <c>DATA(lv) = lt[ … ]-col.</c>, <c>lv = VALUE #( lt[ … ]-col OPTIONAL ).</c>, <c>lv = other.</c></summary>
    private ScalarOrigin? MoveContribution(FileState f, StatementNode move, AbstractToken token, int depth)
    {
        if (move.FindDirectExpression<Ex.Target>() is not { } target || !Same(NameOfTarget(target), token) || move.FindDirectExpression<Ex.Source>() is not { } source)
        {
            return null;
        }

        for (var i = 0; i < 4; i++)
        {
            switch (source.GetChildren())
            {
                case [ExpressionNode { } chain] when chain.Get() is Ex.FieldChain:
                    return ChainOrigin(f, chain, move.GetStart(), depth + 1) is { } columns ? new ScalarOrigin(columns) : null;
                case [TokenNode { } value, ExpressionNode { } infer, TokenNode, ExpressionNode { } body, TokenNode]
                    when value.GetFirstToken().GetStr().Equals("VALUE", StringComparison.OrdinalIgnoreCase) && infer.Get() is Ex.TypeNameOrInfer
                         && body.Get() is Ex.ValueBody && body.GetChildren() is [ExpressionNode { } inner, TokenNode { } optional]
                         && inner.Get() is Ex.Source && optional.GetFirstToken().GetStr().Equals("OPTIONAL", StringComparison.OrdinalIgnoreCase):
                    source = inner; // VALUE #( lt[ … ]-col OPTIONAL ): the component or nothing
                    continue;
                default:
                    return null;
            }
        }

        return null;
    }

    /// <summary>A <c>SELECT</c> into the variable written at <paramref name="token"/>.</summary>
    private Origin? SelectContribution(FileState f, ExpressionNode select, AbstractToken token)
    {
        // the sources: tables, views or CDS entities named statically, with their aliases
        var body = select.FindDirectExpression<Ex.SQLFrom>()?.FindDirectExpression<Ex.SQLFromBody>();
        if (body == null)
        {
            return null;
        }

        var tables = new List<string>();
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var source in body.FindAllExpressionsRecursive<Ex.SQLFromSource>())
        {
            if (source.FindDirectExpression<Ex.DatabaseTable>() is not { } table || table.GetChildren() is not [TokenNode { } name] || !IsName(name.GetFirstToken().GetStr()))
            {
                return null;
            }

            var upper = AbapSymbols.Upper(name.GetFirstToken().GetStr());
            tables.Add(upper);
            aliases[upper] = upper;
            if (source.FindDirectExpression<Ex.SQLAsName>() is { } alias)
            {
                aliases[AbapSymbols.Upper(alias.GetFirstToken().GetStr())] = upper;
            }
        }

        if (tables.Count == 0)
        {
            return null;
        }

        var single = tables.Count == 1 ? tables[0] : null;
        var filter = single != null ? FilterOf(f, select.FindDirectExpression<Ex.SQLCond>(), single) : KeyFilter.None;

        // the field list: * or fields (a column, or computed), each with its alias
        var list = select.FindDirectExpression<Ex.SQLFieldList>() ?? select.FindDirectExpression<Ex.SQLFieldListLoop>() ?? select.FindDirectExpression<Ex.SQLFields>();
        if (list == null)
        {
            return null;
        }

        var star = false;
        var fields = new List<(Column? Column, string? Name)>();
        if (!FieldsOf(list, fields, ref star, 0) || (star && fields.Count > 0))
        {
            return null;
        }

        var columns = fields.Select(field => (Column: field.Column is { } c ? ResolveField(c.Name, aliases, single, filter) : null, field.Name)).ToList();

        // the target
        var into = select.FindDirectExpression<Ex.SQLIntoList>() ?? select.FindDirectExpression<Ex.SQLIntoStructure>() ?? select.FindDirectExpression<Ex.SQLIntoTable>();
        if (into == null)
        {
            return null;
        }

        var targets = into.FindDirectExpressions<Ex.SQLTarget>().Select(t => t.FindDirectExpression<Ex.Target>()).ToList();
        var index = targets.FindIndex(t => t != null && Same(NameOfTarget(t), token));
        if (index < 0)
        {
            return null;
        }

        if (into.Get() is Ex.SQLIntoList)
        {
            return !star && columns.Count == targets.Count && columns[index].Column is { } c ? new ScalarOrigin([c]) : null;
        }

        if (targets.Count != 1)
        {
            return null;
        }

        var isTable = into.Get() is Ex.SQLIntoTable;
        var corresponding = into.GetChildren().Any(n => n is TokenNode t && t.GetFirstToken().GetStr().Equals("CORRESPONDING", StringComparison.OrdinalIgnoreCase));
        var inline = targets[0]!.FindDirectExpression<Ex.InlineData>() != null;
        if (star)
        {
            return single != null ? new RowsOrigin([new RowSource(single, filter, null)]) : null;
        }

        var type = VariableAt(f, token)?.GetType();
        if (isTable)
        {
            type = (type as TableType)?.GetRowType();
        }

        if (corresponding || (inline && (isTable || columns.Count > 1)))
        {
            // by name: the alias, else the field's name
            var map = new Dictionary<string, Column?>(StringComparer.Ordinal);
            foreach (var (column, name) in columns)
            {
                if (name == null)
                {
                    return null;
                }

                map[name] = column;
            }

            return new RowsOrigin([new RowSource(null, KeyFilter.None, map)]);
        }

        if (type is StructureType structure)
        {
            // positional: the n-th field into the n-th component
            var components = structure.GetComponents();
            if (components.Count != columns.Count || components.Any(c => c.AsInclude == true))
            {
                return null;
            }

            var map = new Dictionary<string, Column?>(StringComparer.Ordinal);
            for (var i = 0; i < components.Count; i++)
            {
                map[AbapSymbols.Upper(components[i].Name)] = columns[i].Column;
            }

            return new RowsOrigin([new RowSource(null, KeyFilter.None, map)]);
        }

        return !isTable && columns.Count == 1 && columns[0].Column is { } only && type is not (StructureType or TableType) ? new ScalarOrigin([only]) : null;
    }

    /// <summary>The fields of a field list: <c>*</c>, or each field with the column it names (null when computed) and its result name.</summary>
    private static bool FieldsOf(ExpressionNode list, List<(Column? Column, string? Name)> fields, ref bool star, int depth)
    {
        if (depth > 8)
        {
            return false;
        }

        foreach (var child in list.GetChildren())
        {
            switch (child)
            {
                case TokenNode t when t.GetFirstToken().GetStr() == "*":
                    star = true;
                    break;
                case TokenNode t when t.GetFirstToken().GetStr() == "," || t.GetFirstToken().GetStr().Equals("FIELDS", StringComparison.OrdinalIgnoreCase):
                    break;
                case ExpressionNode e when e.Get() is Ex.SQLFieldList or Ex.SQLFieldListLoop or Ex.SQLFields:
                    if (!FieldsOf(e, fields, ref star, depth + 1))
                    {
                        return false;
                    }

                    break;
                case ExpressionNode e when e.Get() is Ex.SQLField:
                {
                    var alias = e.FindDirectExpression<Ex.SQLAsName>()?.GetFirstToken().GetStr();
                    var children = e.GetChildren();
                    var isColumn = children.Count is 1 or 3 && children[0] is ExpressionNode { } n && n.Get() is Ex.SQLFieldName && n.GetChildren() is [TokenNode];
                    var name = isColumn ? children[0].GetFirstToken().GetStr() : null;
                    var resultName = alias ?? (name != null ? name[(name.IndexOf('~', StringComparison.Ordinal) + 1)..] : null);
                    fields.Add((name != null ? new Column("", AbapSymbols.Upper(name), KeyFilter.None) : null, resultName != null ? AbapSymbols.Upper(resultName) : null));
                    break;
                }

                default:
                    return false;
            }
        }

        return true;
    }

    /// <summary>The column a field name (<c>col</c>, <c>tab~col</c>, <c>alias~col</c>) selects.</summary>
    private static Column? ResolveField(string name, Dictionary<string, string> aliases, string? single, KeyFilter filter)
    {
        var tilde = name.IndexOf('~', StringComparison.Ordinal);
        if (tilde < 0)
        {
            return single != null && IsName(name) ? new Column(single, name, filter) : null;
        }

        var column = name[(tilde + 1)..];
        return aliases.TryGetValue(name[..tilde], out var table) && IsName(column) ? new Column(table, column, single != null ? filter : KeyFilter.None) : null;
    }

    /// <summary>
    /// The literal equalities on key fields among the conditions joined by <c>AND</c> (<c>WHERE key = 'x' AND …</c>); none when the
    /// condition has an <c>OR</c> or <c>NOT</c> at its top. Other conditions only narrow the rows, so they are left out.
    /// </summary>
    private KeyFilter FilterOf(FileState f, ExpressionNode? cond, string table)
    {
        if (cond == null)
        {
            return KeyFilter.None;
        }

        if (!_keyFields.TryGetValue(table, out var keys))
        {
            _keyFields[table] = keys = KeyFields(table);
        }

        var conditions = new List<(string Key, string Value)>();
        foreach (var child in cond.GetChildren())
        {
            if (child is TokenNode t)
            {
                if (!t.GetFirstToken().GetStr().Equals("AND", StringComparison.OrdinalIgnoreCase))
                {
                    return KeyFilter.None;
                }

                continue;
            }

            if (child is not ExpressionNode { } compare || compare.Get() is not Ex.SQLCompare || compare.GetChildren() is not [ExpressionNode { } field, ExpressionNode { } op, ExpressionNode { } value]
                || field.Get() is not Ex.SQLFieldName || op.GetFirstToken().GetStr() != "=" || value.Get() is not Ex.SQLSource)
            {
                continue;
            }

            var name = field.GetFirstToken().GetStr();
            name = AbapSymbols.Upper(name[(name.IndexOf('~', StringComparison.Ordinal) + 1)..]);
            if (!keys.Contains(name))
            {
                continue;
            }

            var operand = value.GetChildren().OfType<ExpressionNode>().FirstOrDefault();
            string? literal = operand?.FindFirstExpression<Ex.Integer>() is { } integer && operand.GetAllTokens().Count == 1
                ? integer.GetFirstToken().GetStr()
                : Known(f, operand)?.Text;
            if (literal != null)
            {
                conditions.Add((name, literal));
            }
        }

        return conditions.Count == 0 ? KeyFilter.None : new KeyFilter([.. conditions.OrderBy(c => c.Key, StringComparer.Ordinal)]);
    }
}
