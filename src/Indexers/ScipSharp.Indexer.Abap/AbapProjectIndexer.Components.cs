using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Syntax;
using ScipSharp.Indexer.Abap.Types;
using ScipSharp.Indexer.Abap.Types.Basic;
using TableType = ScipSharp.Indexer.Abap.Types.Basic.TableType;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Id = ScipSharp.Indexer.Abap.FileInformation.Identifier;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Components of structures: <c>ls_row-field</c>, <c>&lt;fs&gt;-comp</c>, <c>lr_ref-&gt;comp</c>, <c>a-b-c</c>, the names in
/// <c>VALUE #( field = … )</c>, <c>CORRESPONDING … MAPPING</c>, table expressions, <c>READ TABLE … WITH KEY</c>, <c>LOOP … WHERE</c>,
/// <c>SORT … BY</c>, <c>DELETE … WHERE</c>, <c>MODIFY … TRANSPORTING</c> and <c>TYPE ztable-field</c>. The syntax check records only the
/// first name of a chain; the rest is resolved here with the types it computed (structures declared in the sources, dictionary
/// tables, CDS entities) and, for the RAP derived types the syntax check leaves void (<c>TYPE TABLE FOR CREATE x</c>, handler
/// parameters, <c>RESULT DATA(x)</c>), with the entity they are derived from.
/// </summary>
/// <remarks>
/// Linear in the size of a statement: each expression node is visited once, a chain is followed at most
/// <see cref="MaxChainLength"/> steps, the walk descends at most <see cref="MaxWalkDepth"/> levels, and the walk over the
/// types that declares the components visits every structure once and stops at <see cref="MaxTypeDepth"/>.
/// </remarks>
internal sealed partial class AbapProjectIndexer
{
    private const int MaxChainLength = 64;
    private const int MaxWalkDepth = 400;
    private const int MaxTypeDepth = 16;

    /// <summary>The identifier each data, type or method reference resolved to, by the position of its token.</summary>
    private readonly Dictionary<(string File, int Row, int Col), Id> _resolvedAt = [];

    /// <summary>Declared data, types, attributes and parameters with their types, by declaration.</summary>
    private readonly Dictionary<DeclKey, TypedIdentifier> _typedDeclarations = [];

    /// <summary>The RAP derived types of declarations the syntax check leaves void.</summary>
    private readonly Dictionary<DeclKey, RapShape> _rapShapes = [];

    /// <summary>Components of each structure by upper-case name, built once per structure.</summary>
    private readonly Dictionary<StructureType, Dictionary<string, IStructureComponent>> _componentIndex = new(ReferenceEqualityComparer.Instance);

    /// <summary>The type a source is expected to have, by its first token (<c>WITH VALUE #( … )</c> in EML).</summary>
    private readonly Dictionary<AbstractToken, Shape> _expectedAt = new(ReferenceEqualityComparer.Instance);

    private readonly Dictionary<string, AbstractType?> _ddicTypes = new(StringComparer.Ordinal);

    // ------------------------------------------------------------------ shapes
    /// <summary>What a name holds, as far as components are concerned.</summary>
    private abstract record Shape;

    /// <summary>A type the syntax check computed.</summary>
    private sealed record TypeShape(AbstractType Type) : Shape;

    /// <summary>The form of a RAP derived type.</summary>
    private enum RapForm
    {
        /// <summary>A table of rows (<c>TYPE TABLE FOR …</c>, <c>keys</c>, <c>RESULT DATA(x)</c>).</summary>
        Table,

        /// <summary>A row: the fields of the entity and the <c>%</c> components.</summary>
        Row,

        /// <summary>The groups <c>%tky</c>, <c>%key</c>, <c>%data</c>, <c>%control</c>, …: the fields of the entity.</summary>
        Fields,

        /// <summary><c>%action</c>, <c>%assoc</c>: actions and associations of the entity.</summary>
        Members,

        /// <summary><c>failed</c>, <c>mapped</c>, <c>reported</c>: a table per entity, named by its alias.</summary>
        Response,
    }

    /// <summary>A RAP derived type of <paramref name="Entity"/>; <paramref name="Target"/> is the entity of <c>%target</c>.</summary>
    private sealed record RapShape(string Entity, RapForm Form, string? Target = null, BehaviorDefinition? Bdef = null) : Shape;

    private static TypeShape? ShapeOf(AbstractType? type) => type == null ? null : new TypeShape(type);

    private static bool IsTable(Shape? shape) => shape is TypeShape { Type: TableType } or RapShape { Form: RapForm.Table };

    private static Shape? RowOf(Shape? shape) => shape switch
    {
        TypeShape { Type: TableType t } => ShapeOf(t.GetRowType()),
        RapShape { Form: RapForm.Table } r => r with { Form = RapForm.Row },
        _ => null,
    };

    /// <summary>The row of a table, else the shape itself (the target of a structure or of a table).</summary>
    private static Shape? RowOrSelf(Shape? shape) => IsTable(shape) ? RowOf(shape) : shape;

    // ------------------------------------------------------------------ declarations
    /// <summary>Remembers a declared identifier with its type, for the chains that start at it.</summary>
    private void RememberTyped(Id id)
    {
        if (id is TypedIdentifier typed)
        {
            _typedDeclarations.TryAdd(Key(id.GetFilename(), id.GetToken(), id.GetName()), typed);
        }
    }

    private void RememberResolved(IReference r)
    {
        if (r.Resolved is not (TypedIdentifier or IMethodDefinition) || r.Position.GetToken().GetStart() is VirtualPosition)
        {
            return;
        }

        var t = r.Position.GetToken();
        _resolvedAt.TryAdd((r.Position.GetFilename(), t.GetRow(), t.GetCol()), r.Resolved);
    }

    /// <summary>
    /// Declares the components of the structures declared in the sources (<c>TYPES BEGIN OF</c>, <c>DATA BEGIN OF</c>, …): a
    /// component is a member of the structure that declares it, <c>ZCL_FOO#TY_ROW#FIELD.</c>, <c>ZPROG/GS_X.FIELD.</c>, or a local.
    /// </summary>
    private void DeclareComponents()
    {
        var visited = new HashSet<StructureType>(ReferenceEqualityComparer.Instance);
        foreach (var id in _typedDeclarations.Values.ToList())
        {
            DeclareComponentsOf(id.GetType(), visited, 0);
        }
    }

    private void DeclareComponentsOf(AbstractType type, HashSet<StructureType> visited, int depth)
    {
        // iterative over tables and references, recursive (bounded) over nested structures
        for (var hops = 0; hops < MaxTypeDepth && depth < MaxTypeDepth; hops++)
        {
            switch (type)
            {
                case TableType t:
                    type = t.GetRowType();
                    continue;
                case StructureType s when visited.Add(s):
                    foreach (var c in s.GetComponents())
                    {
                        if (c.Declaration != null)
                        {
                            DeclaredComponent(c);
                        }

                        DeclareComponentsOf(c.Type, visited, depth + 1);
                    }

                    return;
                default:
                    return;
            }
        }
    }

    /// <summary>The symbol of a component declared in the sources, declaring it the first time.</summary>
    private string? DeclaredComponent(IStructureComponent c)
    {
        var d = c.Declaration!;
        var key = Key(d.GetFilename(), d.GetToken(), d.GetName());
        if (_declarations.TryGetValue(key, out var known))
        {
            return known;
        }

        if (c.Parent is not { } parent || !_files.ContainsKey(d.GetFilename())
            || !_declarations.TryGetValue(Key(parent.GetFilename(), parent.GetToken(), parent.GetName()), out var owner))
        {
            return null;
        }

        var symbol = SymbolParser.IsLocalSymbol(owner) ? $"local {_localCounter++}" : AbapSymbols.Child(owner, AbapSymbols.Term(d.GetName()));
        var kind = parent.GetMeta().Contains(IdentifierMeta.ReadOnly) ? Kind.Constant : Kind.Field;
        Declare(d.GetFilename(), d.GetToken(), d.GetName(), symbol, kind, docAtToken: true);
        return _declarations.GetValueOrDefault(key);
    }

    // ------------------------------------------------------------------ RAP derived types of declarations
    private static readonly HashSet<string> RapGroups = new(StringComparer.Ordinal)
    {
        "%TKY", "%KEY", "%PKY", "%DATA", "%CONTROL", "%ELEMENT", "%FIELD",
    };

    /// <summary>
    /// The RAP derived types of declarations (<c>DATA x TYPE TABLE FOR UPDATE zi_travel</c>, <c>TYPES</c>, attributes) and of the
    /// parameters of handler methods (<c>IMPORTING keys FOR ACTION Travel~accept RESULT result</c>, and the implicit
    /// <c>failed</c>, <c>mapped</c>, <c>reported</c>). Twice: a declaration typed with a type declared later in another file.
    /// </summary>
    private void DeclareRapShapes()
    {
        for (var pass = 0; pass < 2; pass++)
        {
            foreach (var f in _files.Values.Where(f => f.Abap != null).OrderBy(f => f.Path, StringComparer.Ordinal))
            {
                var pool = PoolBdef(f);
                foreach (var s in f.Abap!.GetStatements())
                {
                    switch (s.Get())
                    {
                        case St.Data or St.Type or St.ClassData or St.Static or St.Constant:
                            DeclarationShape(f, s, pool, pass);
                            break;
                        case St.MethodDef when pass == 0:
                            HandlerParameterShapes(f, s, pool);
                            break;
                    }
                }
            }
        }
    }

    private void DeclarationShape(FileState f, StatementNode s, BehaviorDefinition? pool, int pass)
    {
        var name = (s.FindFirstExpression<Ex.DefinitionName>() ?? s.FindFirstExpression<Ex.NamespaceSimpleName>())?.GetFirstToken();
        if (name == null || name.GetStart() is VirtualPosition)
        {
            return;
        }

        var key = Key(f.Path, name, name.GetStr());
        if (_rapShapes.ContainsKey(key))
        {
            return;
        }

        var tokens = s.GetTokens();
        var at = -1;
        for (var i = 0; i + 2 < tokens.Count; i++)
        {
            if (tokens[i].GetUpperStr() == "TYPE" && tokens[i + 1].GetUpperStr() is "TABLE" or "STRUCTURE" or "RESPONSE" or "REQUEST"
                && tokens[i + 2].GetUpperStr() == "FOR")
            {
                at = i;
                break;
            }
        }

        if (at >= 0 && pass == 0)
        {
            var form = tokens[at + 1].GetUpperStr() switch
            {
                "TABLE" => RapForm.Table,
                "STRUCTURE" => RapForm.Row,
                _ => RapForm.Response,
            };
            var entity = s.FindFirstExpression<Ex.TypeName>() ?? s.FindFirstExpression<Ex.EntityAssociation>();
            if (entity == null)
            {
                return;
            }

            var operations = tokens.Skip(at + 3).TakeWhile(t => t != entity.GetFirstToken()).Select(t => t.GetUpperStr()).ToHashSet(StringComparer.Ordinal);
            if (DerivedShape(entity.ConcatTokens().Replace(" ", "", StringComparison.Ordinal), form, operations, pool, resultSide: operations.Contains("RESULT")) is { } shape)
            {
                _rapShapes[key] = shape;
            }

            return;
        }

        // DATA x TYPE ty, DATA x TYPE LINE OF ty, where ty is a derived type
        if (at < 0 && s.FindFirstExpression<Ex.TypeName>() is { } typeName && TypeNameIdentifier(f, typeName) is { } typeId
            && _rapShapes.TryGetValue(Key(typeId.GetFilename(), typeId.GetToken(), typeId.GetName()), out var typed))
        {
            var upper = s.ConcatTokens().ToUpperInvariant();
            _rapShapes[key] = upper.Contains(" LINE OF ", StringComparison.Ordinal) ? (RowOf(typed) as RapShape ?? typed)
                : upper.Contains(" TABLE OF ", StringComparison.Ordinal) && typed.Form == RapForm.Row ? typed with { Form = RapForm.Table }
                : typed;
        }
    }

    /// <summary>
    /// The shape of a derived type of <paramref name="text"/> (<c>zi_travel</c>, <c>Travel\_Booking</c>, <c>Travel~accept</c>).
    /// <c>CREATE</c> by an association has the association's target as <c>%target</c>; the result of reading by an association
    /// (<paramref name="resultSide"/>) holds the target's rows.
    /// </summary>
    private RapShape? DerivedShape(string text, RapForm form, HashSet<string> operations, BehaviorDefinition? pool, bool resultSide)
    {
        var cut = text.IndexOfAny(['\\', '~']);
        var baseName = cut > 0 ? text[..cut] : text;
        string? association = null;
        if (cut > 0 && text[cut] == '\\')
        {
            var rest = text[(cut + 1)..];
            var end = rest.IndexOfAny(['\\', '~']);
            association = end > 0 ? rest[..end] : rest;
        }

        if (!IsName(baseName) || RapEntity(baseName, null, pool, requireKnown: true) is not { } entity)
        {
            return null;
        }

        if (form == RapForm.Response)
        {
            return new RapShape(entity, RapForm.Response, Bdef: _registry?.GetObject("BDEF", entity) as BehaviorDefinition ?? pool);
        }

        if (association == null)
        {
            return new RapShape(entity, form);
        }

        var target = AssociationTarget(entity, association);
        if (resultSide && operations.Contains("READ"))
        {
            return target == null ? null : new RapShape(target, form);
        }

        return new RapShape(entity, form, operations.Contains("CREATE") ? target : null);
    }

    /// <summary>The parameters of a handler method: each takes the entity of the <c>FOR …</c> after it (or, after it, before it).</summary>
    private void HandlerParameterShapes(FileState f, StatementNode s, BehaviorDefinition? pool)
    {
        var tokens = s.GetTokens();
        var importing = tokens.FindIndex(t => t.GetUpperStr() == "IMPORTING");
        if (importing < 0 || !tokens.Skip(importing).Any(t => t.GetUpperStr() == "FOR"))
        {
            return;
        }

        var parameters = s.FindDirectExpressions<Ex.MethodParamName>().Select(e => e.GetFirstToken()).ToHashSet(ReferenceEqualityComparer.Instance);
        var entityTokens = s.FindAllExpressionsRecursive<Ex.TypeName>().Concat(s.FindAllExpressionsRecursive<Ex.EntityAssociation>())
            .Select(e => e.GetFirstToken()).ToHashSet(ReferenceEqualityComparer.Instance);
        var pending = new List<(AbstractToken Name, string Keyword)>();
        AbstractToken? first = null;
        string? lastEntity = null;
        string? lastTarget = null;
        var keyword = "IMPORTING";
        for (var i = importing + 1; i < tokens.Count; i++)
        {
            var t = tokens[i];
            var upper = t.GetUpperStr();
            if (parameters.Contains(t))
            {
                first ??= t;
                pending.Add((t, keyword));
                continue;
            }

            if (upper is "REQUEST" or "RESULT" or "LINK" or "FULL")
            {
                keyword = upper;
                continue;
            }

            if (upper != "FOR")
            {
                continue;
            }

            // FOR [ACTION|CREATE|READ|…] entity: the first entity-like token after it
            var operations = new HashSet<string>(StringComparer.Ordinal);
            var j = i + 1;
            for (; j < tokens.Count && !entityTokens.Contains(tokens[j]) && !tokens[j].GetStr().Contains('~', StringComparison.Ordinal) && !parameters.Contains(tokens[j]); j++)
            {
                operations.Add(tokens[j].GetUpperStr());
            }

            if (j >= tokens.Count || parameters.Contains(tokens[j]))
            {
                continue;
            }

            var text = tokens[j].GetStr();
            if (j + 1 < tokens.Count && IsAssociationToken(tokens[j + 1]))
            {
                text += tokens[j + 1].GetStr();
            }

            var shape = DerivedShape(text, RapForm.Table, operations, pool, resultSide: false);
            lastEntity = shape?.Entity;
            lastTarget = shape == null ? null : DerivedShape(text, RapForm.Table, operations, pool, resultSide: true)?.Entity;
            foreach (var (p, kw) in pending)
            {
                if (shape != null)
                {
                    _rapShapes[Key(f.Path, p, p.GetStr())] = kw == "REQUEST" ? shape with { Form = RapForm.Row } : shape;
                }
            }

            pending.Clear();
            keyword = "IMPORTING";
            i = j;
        }

        // RESULT result, LINK links, after the entity
        foreach (var (p, kw) in pending)
        {
            if (kw is "RESULT" or "LINK" && (kw == "RESULT" ? lastTarget ?? lastEntity : lastEntity) is { } e)
            {
                _rapShapes[Key(f.Path, p, p.GetStr())] = new RapShape(e, RapForm.Table);
            }
        }

        // failed, mapped and reported are declared at the first parameter (see MethodParameters.WorkaroundRAP)
        if (first != null && lastEntity != null)
        {
            var response = new RapShape(lastEntity, RapForm.Response, Bdef: pool);
            foreach (var implicitName in (string[])["failed", "mapped", "reported"])
            {
                _rapShapes[new DeclKey(f.Path, first.GetStart().GetRow(), first.GetStart().GetCol(), AbapSymbols.Upper(implicitName))] = response;
            }
        }
    }

    /// <summary>EML: <c>RESULT DATA(x)</c> holds rows of the entity, <c>FAILED DATA(x)</c> and friends the responses.</summary>
    private void EmlInlineShape(FileState f, List<AbstractToken> tokens, int i, string? entity, BehaviorDefinition? bdef)
    {
        if (entity == null || i + 3 >= tokens.Count || tokens[i + 1].GetUpperStr() != "DATA" || tokens[i + 2].GetStr() != "(")
        {
            return;
        }

        var name = tokens[i + 3];
        if (name.GetStart() is VirtualPosition || !IsName(name.GetStr()))
        {
            return;
        }

        var shape = tokens[i].GetUpperStr() is "RESULT" or "LINK"
            ? new RapShape(entity, RapForm.Table)
            : new RapShape(entity, RapForm.Response, Bdef: bdef ?? PoolBdef(f));
        _rapShapes[Key(f.Path, name, name.GetStr())] = shape;
    }

    // ------------------------------------------------------------------ statements
    /// <summary>Links the components named in a statement.</summary>
    private void ComponentOccurrences(FileState f, StatementNode s)
    {
        var walker = new ComponentWalker(this, f);
        walker.Statement(s);
        _expectedAt.Clear();
    }

    /// <summary>The identifier a type name names: a declared type (resolved by the syntax check).</summary>
    private Id? TypeNameIdentifier(FileState f, ExpressionNode typeName)
    {
        foreach (var t in typeName.GetAllTokens())
        {
            if (t is Dash)
            {
                break;
            }

            if (_resolvedAt.TryGetValue((f.Path, t.GetRow(), t.GetCol()), out var id))
            {
                return id;
            }
        }

        return null;
    }

    /// <summary>The type of a dictionary table, structure, table type or CDS entity in the sources.</summary>
    private AbstractType? DdicType(string name)
    {
        var upper = AbapSymbols.Upper(name);
        if (_registry == null || !IsProjectEntity(upper))
        {
            return null;
        }

        if (!_ddicTypes.TryGetValue(upper, out var type))
        {
            try
            {
                type = new DDIC(_registry).LookupNoVoid(upper)?.Type;
            }
#pragma warning disable CA1031 // a dictionary object the checker cannot type is not linked
            catch (Exception)
#pragma warning restore CA1031
            {
                type = null;
            }

            _ddicTypes[upper] = type;
        }

        return type;
    }

    private IStructureComponent? FindComponent(StructureType s, string name)
    {
        if (!_componentIndex.TryGetValue(s, out var index))
        {
            index = new Dictionary<string, IStructureComponent>(StringComparer.Ordinal);
            foreach (var c in s.GetComponents())
            {
                index.TryAdd(AbapSymbols.Upper(c.Name), c);
            }

            _componentIndex[s] = index;
        }

        return index.GetValueOrDefault(AbapSymbols.Upper(name));
    }

    /// <summary>The symbol of a component of a structure the syntax check typed.</summary>
    private string? ComponentSymbol(IStructureComponent c, StructureType parent)
    {
        if (c.Declaration != null)
        {
            return DeclaredComponent(c);
        }

        if (c.Owner is { } owner && IsProjectEntity(owner))
        {
            return MemberSymbol(owner, c.OwnerField ?? c.Name);
        }

        return parent.GetDDICName() is { } ddic && IsProjectEntity(ddic) ? MemberSymbol(ddic, c.Name) : null;
    }

    /// <summary>Names the syntax check gives void types that are not dictionary names (besides those with "todo").</summary>
    private static readonly HashSet<string> VoidMarkers = new(StringComparer.OrdinalIgnoreCase)
    {
        "RapMethodParameter", "check_syntax", "Dynamic", "noSuperClass", "SCREEN", "ReadEntities", "ModifyEntities", "CommitEntities",
        "GetPermissions", "GET_PF_STATUS", "ExternalView", "Exception", "CONSTRUCTOR", "DYNAMIC_SELECT_OPTION",
    };

    private static bool IsVoidStructureName(string voided) =>
        IsName(voided) && !VoidMarkers.Contains(voided) && !voided.Contains("todo", StringComparison.OrdinalIgnoreCase);

    /// <summary>The symbol of component <paramref name="name"/> of <paramref name="shape"/>, and the shape of the component.</summary>
    private (string? Symbol, Shape? Next) Member(Shape? shape, string name, BehaviorDefinition? pool)
    {
        if (name.Length == 0)
        {
            return (null, null);
        }

        switch (shape)
        {
            case TypeShape { Type: StructureType s }:
                var c = FindComponent(s, name);
                return c == null ? (null, null) : (ComponentSymbol(c, s), ShapeOf(c.Type));
            case TypeShape { Type: TableType t } when t.IsWithHeader():
                return Member(ShapeOf(t.GetRowType()), name, pool);
            case TypeShape { Type: VoidType v } when v.GetVoided() is { } voided && IsVoidStructureName(voided)
                                                     && IsName(name) && !name.StartsWith('%'):
                // a structure outside the sources: an external symbol of its component
                var external = AbapSymbols.Child(_symbols.External(AbapSymbols.Type(voided)), AbapSymbols.Term(name));
                EnsureExternal(external, Kind.Field);
                return (external, null);
            case RapShape r:
                return RapMember(r, name, pool);
            default:
                return (null, null);
        }
    }

    private (string? Symbol, Shape? Next) RapMember(RapShape r, string name, BehaviorDefinition? pool)
    {
        var upper = AbapSymbols.Upper(name);
        switch (r.Form)
        {
            case RapForm.Response:
                return RapEntity(name, r.Bdef, pool, requireKnown: true) is { } entity && IsName(name)
                    ? (EntitySymbol(entity), new RapShape(entity, RapForm.Table, Bdef: r.Bdef))
                    : (null, null);
            case RapForm.Members:
                return (BehaviorMember(r.Entity, name) ?? (IsProjectEntity(r.Entity) ? MemberSymbol(r.Entity, name) : null), null);
            default:
                if (upper.StartsWith('%'))
                {
                    return upper switch
                    {
                        _ when RapGroups.Contains(upper) => (null, r with { Form = RapForm.Fields, Target = null }),
                        "%TARGET" when r.Form == RapForm.Row && r.Target != null => (null, new RapShape(r.Target, RapForm.Table)),
                        "%ACTION" or "%ASSOC" => (null, r with { Form = RapForm.Members }),
                        _ => (null, null),
                    };
                }

                return (IsName(name) && IsProjectEntity(r.Entity) ? MemberSymbol(r.Entity, name) : null, null);
        }
    }

    /// <summary>
    /// Walks the expressions of one statement, following each chain from the type of its first name and giving relative
    /// component names (in <c>WHERE</c>, <c>WITH KEY</c>, <c>VALUE #( … )</c>, …) the row or structure they belong to.
    /// </summary>
    private sealed class ComponentWalker(AbapProjectIndexer indexer, FileState f)
    {
        private readonly BehaviorDefinition? _pool = indexer.PoolBdef(f);
        private readonly HashSet<ExpressionNode> _done = new(ReferenceEqualityComparer.Instance);

        public void Statement(StatementNode s)
        {
            Shape? row = null;
            Shape? expected = null;
            ExpressionNode? expectedFor = null;
            var relativeHeads = false;
            switch (s.Get())
            {
                case St.Loop:
                case St.ReadTable:
                {
                    var table = s.GetChildren().OfType<ExpressionNode>().FirstOrDefault(e => e.Get() is Ex.LoopSource or Ex.SimpleSource2 or Ex.Source);
                    var shape = Done(table, null);
                    row = RowOf(shape);
                    var target = s.FindDirectExpression<Ex.LoopTarget>() ?? s.FindDirectExpression<Ex.ReadTableTarget>();
                    if (target != null)
                    {
                        Inline(target, row);
                    }

                    break;
                }

                case St.Sort:
                case St.DeleteInternal:
                case St.ModifyInternal:
                {
                    var table = s.FindDirectExpression<Ex.Target>();
                    var shape = Done(table, null);
                    row = RowOf(shape);
                    relativeHeads = s.Get() is St.DeleteInternal;
                    if (s.Get() is St.ModifyInternal)
                    {
                        expected = row;
                        expectedFor = s.FindExpressionAfterToken("FROM");
                    }

                    break;
                }

                case St.Append:
                case St.InsertInternal:
                case St.Collect:
                {
                    var table = s.GetChildren().OfType<ExpressionNode>().FirstOrDefault(e => e.Get() is Ex.Target);
                    var shape = Done(table, null);
                    var lines = s.GetTokens().Any(t => t.GetUpperStr() == "LINES");
                    expected = lines ? shape : RowOf(shape);
                    expectedFor = s.GetChildren().OfType<ExpressionNode>().FirstOrDefault(e => e.Get() is Ex.Source or Ex.SimpleSource4);
                    if (s.FindDirectExpression<Ex.FSTarget>() is { } fs)
                    {
                        Inline(fs, RowOf(shape));
                    }

                    break;
                }

                case St.Move:
                {
                    var target = s.FindDirectExpression<Ex.Target>();
                    var source = s.FindDirectExpression<Ex.Source>();
                    if (target?.FindDirectExpression<Ex.InlineData>() != null && source != null)
                    {
                        var shape = Done(source, null);
                        Inline(target, shape);
                    }
                    else
                    {
                        expected = Done(target, null);
                        expectedFor = source;
                    }

                    break;
                }

                case St.Assign:
                {
                    var source = s.FindDirectExpression<Ex.AssignSource>();
                    var shape = source?.FindDirectExpression<Ex.Source>() is { } src && source.GetChildren().Count == 1 ? Done(src, null) : null;
                    if (s.FindDirectExpression<Ex.FSTarget>() is { } fs)
                    {
                        Inline(fs, shape);
                    }

                    break;
                }
            }

            foreach (var child in s.GetChildren())
            {
                if (child is ExpressionNode e && !_done.Contains(e))
                {
                    Walk(e, row, e == expectedFor ? expected : null, relativeHeads, 0);
                }
            }
        }

        /// <summary>Evaluates a node once (a chain, a source or a target) and returns its shape.</summary>
        private Shape? Done(ExpressionNode? node, Shape? expected)
        {
            if (node == null || !_done.Add(node))
            {
                return null;
            }

            return node.Get() switch
            {
                Ex.Source => Source(node, expected, 0),
                Ex.LoopSource or Ex.SimpleSource2 or Ex.SimpleSource4 => node.GetChildren().Count == 1 && node.GetChildren()[0] is ExpressionNode only
                    ? Done(only, expected)
                    : WalkReturningNull(node),
                Ex.Target or Ex.FieldChain => Chain(node, null, false, 0),
                _ => WalkReturningNull(node),
            };
        }

        private Shape? WalkReturningNull(ExpressionNode node)
        {
            Walk(node, null, null, false, 0);
            return null;
        }

        /// <summary>An inline declaration (<c>INTO DATA(x)</c>, <c>ASSIGNING FIELD-SYMBOL(&lt;x&gt;)</c>) gets a RAP shape the syntax check leaves void.</summary>
        private void Inline(ExpressionNode node, Shape? shape)
        {
            if (shape is not RapShape rap)
            {
                return;
            }

            var inline = node.Get() is Ex.InlineData or Ex.InlineFS ? node : node.FindFirstExpression<Ex.InlineData>() ?? node.FindFirstExpression<Ex.InlineFS>();
            var name = (inline?.FindFirstExpression<Ex.TargetField>() ?? inline?.FindFirstExpression<Ex.TargetFieldSymbol>())?.GetFirstToken();
            if (name != null && name.GetStart() is not VirtualPosition)
            {
                indexer._rapShapes[Key(f.Path, name, name.GetStr())] = rap;
            }
        }

        private void Walk(ExpressionNode node, Shape? row, Shape? expected, bool relativeHeads, int depth)
        {
            if (depth > MaxWalkDepth)
            {
                return;
            }

            switch (node.Get())
            {
                case Ex.FieldChain or Ex.Target or Ex.SimpleFieldChain or Ex.SimpleFieldChain2:
                    Chain(node, row, relativeHeads, depth);
                    return;
                case Ex.Source:
                    Source(node, expected, depth);
                    return;
                case Ex.ComponentChainSimple or Ex.ComponentChain:
                    if (row != null)
                    {
                        Continue(node.GetChildren(), 0, row, relative: true, write: false, depth);
                    }
                    else
                    {
                        WalkChildren(node, null, depth);
                    }

                    return;
                case Ex.ComponentCompare:
                    // comp IN ( a, b ): the list holds data objects, not components
                    foreach (var child in node.GetChildren().OfType<ExpressionNode>())
                    {
                        Walk(child, child.Get() is Ex.ComponentChainSimple ? row : null, null, false, depth + 1);
                    }

                    return;
                case Ex.FieldSub:
                    if (row != null)
                    {
                        FieldSub(node, row, write: false);
                    }

                    return;
                case Ex.TypeName:
                    TypeName(node, needShape: false);
                    return;
                case Ex.For:
                    For(node, depth);
                    return;
            }

            WalkChildren(node, row, depth, relativeHeads);
        }

        private void WalkChildren(ExpressionNode node, Shape? row, int depth, bool relativeHeads = false)
        {
            foreach (var child in node.GetChildren())
            {
                if (child is ExpressionNode e)
                {
                    Walk(e, row, null, relativeHeads, depth + 1);
                }
            }
        }

        /// <summary>A source: a chain (its shape is returned), a constructor expression typed by its type or the expected type, or anything else.</summary>
        private Shape? Source(ExpressionNode node, Shape? expected, int depth)
        {
            if (depth > MaxWalkDepth)
            {
                return null;
            }

            if (indexer._expectedAt.TryGetValue(node.GetFirstToken(), out var eml))
            {
                expected = eml;
            }

            var children = node.GetChildren();
            if (children.Count > 1 && children[0] is TokenNode { } keyword && keyword.Get().GetUpperStr() is "VALUE" or "CORRESPONDING"
                && children[1] is ExpressionNode { } infer && infer.Get() is Ex.TypeNameOrInfer)
            {
                var type = infer.FindDirectExpression<Ex.TypeName>() is { } typeName ? TypeName(typeName, needShape: true) : expected;
                foreach (var child in children.Skip(2))
                {
                    switch (child)
                    {
                        case ExpressionNode { } body when body.Get() is Ex.ValueBody:
                            ValueBody(body, type, depth + 1);
                            break;
                        case ExpressionNode { } body when body.Get() is Ex.CorrespondingBody:
                            Corresponding(body, type, depth + 1);
                            break;
                        case ExpressionNode { } other:
                            Walk(other, null, null, false, depth + 1);
                            break;
                    }
                }

                return type;
            }

            Shape? shape = null;
            var single = true;
            for (var i = 0; i < children.Count; i++)
            {
                switch (children[i])
                {
                    case ExpressionNode { } chain when chain.Get() is Ex.FieldChain:
                        shape = Chain(chain, null, false, depth + 1);
                        break;
                    case ExpressionNode { } call when call.Get() is Ex.MethodCallChain:
                        WalkChildren(call, null, depth);
                        shape = MethodResult(call);
                        break;
                    case ExpressionNode { } deref when deref.Get() is Ex.Dereference:
                        shape = Deref(shape);
                        break;
                    case TokenNode { } dash when dash.Get() is Dash && i + 1 < children.Count && children[i + 1] is ExpressionNode { } components
                                                    && components.Get() is Ex.ComponentChain:
                        // meth( )-comp
                        shape = Continue(components.GetChildren(), 0, shape, relative: true, write: false, depth + 1);
                        i++;
                        break;
                    case ExpressionNode { } other:
                        single = false;
                        Walk(other, null, null, false, depth + 1);
                        break;
                    case TokenNode:
                        single = false;
                        break;
                }
            }

            return single ? shape : null;
        }

        /// <summary>The type a functional method call returns.</summary>
        private TypeShape? MethodResult(ExpressionNode call)
        {
            var last = call.GetChildren().OfType<ExpressionNode>().LastOrDefault(e => e.Get() is Ex.MethodCall);
            var name = last?.FindDirectExpression<Ex.MethodName>()?.GetFirstToken();
            if (name == null || !indexer._resolvedAt.TryGetValue((f.Path, name.GetRow(), name.GetCol()), out var id) || id is not IMethodDefinition m)
            {
                return null;
            }

            try
            {
                return ShapeOf(m.GetParameters().GetReturning()?.GetType());
            }
#pragma warning disable CA1031 // a method whose parameters cannot be read returns nothing to follow
            catch (Exception)
#pragma warning restore CA1031
            {
                return null;
            }
        }

        /// <summary>A chain that starts with a name (or, with <paramref name="relativeHead"/>, with a component of <paramref name="row"/>).</summary>
        private Shape? Chain(ExpressionNode node, Shape? row, bool relativeHead, int depth)
        {
            var children = node.GetChildren();
            var write = node.Get() is Ex.Target;
            if (children.Count == 0)
            {
                return null;
            }

            Shape? shape;
            var next = 1;
            switch (children[0])
            {
                case ExpressionNode { } head when head.Get() is Ex.SourceField or Ex.TargetField or Ex.Field or Ex.SourceFieldSymbol or Ex.TargetFieldSymbol:
                    var token = head.GetFirstToken();
                    shape = ShapeAt(token);
                    if (shape == null && relativeHead && row != null && !indexer.IsDeclaredAt(f, token))
                    {
                        shape = Component(row, token, write);
                    }

                    break;
                case ExpressionNode { } inline when inline.Get() is Ex.InlineData or Ex.InlineFS:
                    var name = (inline.FindFirstExpression<Ex.TargetField>() ?? inline.FindFirstExpression<Ex.TargetFieldSymbol>())?.GetFirstToken();
                    shape = name == null ? null : ShapeAt(name);
                    break;
                case ExpressionNode { } cls when cls.Get() is Ex.ClassName:
                    // zcl_x=>attr: the attribute's reference
                    shape = null;
                    if (children.Count > 2 && children[2] is ExpressionNode { } attribute && attribute.Get() is Ex.AttributeName)
                    {
                        shape = ShapeAt(attribute.GetFirstToken());
                        next = 3;
                    }

                    break;
                default:
                    shape = null;
                    next = 0;
                    break;
            }

            return Continue(children, next, shape, relative: false, write, depth);
        }

        /// <summary>
        /// The rest of a chain from <paramref name="start"/>: <c>-comp</c>, <c>-&gt;attr</c> (a component behind a data reference),
        /// <c>-&gt;*</c>, <c>[ … ]</c>. With <paramref name="relative"/> the first child is a component name of <paramref name="shape"/>.
        /// </summary>
        private Shape? Continue(IReadOnlyList<IExpressionOrTokenNode> children, int start, Shape? shape, bool relative, bool write, int depth)
        {
            var separator = relative ? "-" : null;
            var steps = 0;
            for (var i = start; i < children.Count && steps < MaxChainLength; i++, steps++)
            {
                switch (children[i])
                {
                    case TokenNode { } token:
                        var t = token.Get();
                        separator = t switch
                        {
                            Dash => "-",
                            InstanceArrow => "->",
                            StaticArrow => "=>",
                            _ when t.GetStr() == "*" && separator == "->" => Mark(ref shape, Deref(shape)),
                            _ => Mark(ref shape, null),
                        };
                        break;
                    case ExpressionNode { } e:
                        switch (e.Get())
                        {
                            case Ex.ArrowOrDash:
                                separator = e.GetFirstToken() switch
                                {
                                    Dash => "-",
                                    InstanceArrow => "->",
                                    _ => "=>",
                                };
                                break;
                            case Ex.ComponentName when separator == "-":
                                shape = Component(shape, e.GetFirstToken(), write);
                                separator = null;
                                break;
                            case Ex.ComponentName or Ex.AttributeName when separator == "->":
                                // behind a data reference a component; behind an object reference the attribute the syntax check resolved
                                shape = Deref(shape) is { } target ? Component(target, e.GetFirstToken(), write) : ShapeAt(e.GetFirstToken());
                                separator = null;
                                break;
                            case Ex.AttributeName or Ex.ComponentName:
                                shape = ShapeAt(e.GetFirstToken());
                                separator = null;
                                break;
                            case Ex.Dereference:
                                shape = Deref(shape);
                                separator = null;
                                break;
                            case Ex.TableExpression:
                                var row = RowOf(shape);
                                TableExpression(e, row, depth + 1);
                                shape = row;
                                separator = null;
                                break;
                            case Ex.TableBody:
                                break;
                            default:
                                // offsets, lengths, dynamic names: their own sources, and the chain ends
                                Walk(e, null, null, false, depth + 1);
                                shape = null;
                                separator = null;
                                break;
                        }

                        break;
                }
            }

            return shape;
        }

        private static string? Mark(ref Shape? shape, Shape? value)
        {
            shape = value;
            return null;
        }

        private static TypeShape? Deref(Shape? shape) => shape is TypeShape { Type: DataReference d } ? ShapeOf(d.GetType()) : null;

        /// <summary>Links one component name and returns the component's shape.</summary>
        private Shape? Component(Shape? shape, AbstractToken token, bool write)
        {
            if (shape == null)
            {
                return null;
            }

            var (symbol, next) = indexer.Member(shape, token.GetStr(), _pool);
            if (symbol != null && token.GetStart() is not VirtualPosition
                && (!SymbolParser.IsLocalSymbol(symbol) || (indexer._symbolStates.TryGetValue(symbol, out var local) && local.File == f.Path)))
            {
                // failed-travel, reported-travel, mapped-travel: the response's table for the entity is accessed, not the entity
                var access = shape is RapShape { Form: RapForm.Response } ? SymbolRole.UnspecifiedSymbolRole : write ? SymbolRole.WriteAccess : SymbolRole.ReadAccess;
                f.Add(FileState.RangeOf(token), symbol, access);
            }

            return next;
        }

        private Shape? ShapeAt(AbstractToken token)
        {
            if (indexer._resolvedAt.TryGetValue((f.Path, token.GetRow(), token.GetCol()), out var id))
            {
                return indexer.ShapeOfIdentifier(id);
            }

            return indexer._typedDeclarations.TryGetValue(Key(f.Path, token, token.GetStr()), out var declared) ? indexer.ShapeOfIdentifier(declared) : null;
        }

        /// <summary><c>lt[ comp = x ]</c>, <c>lt[ KEY k COMPONENTS comp = x ]</c>: the names are components of the row.</summary>
        private void TableExpression(ExpressionNode node, Shape? row, int depth)
        {
            foreach (var child in node.GetChildren().OfType<ExpressionNode>())
            {
                if (child.Get() is Ex.ComponentChainSimple)
                {
                    if (row != null)
                    {
                        Continue(child.GetChildren(), 0, row, relative: true, write: false, depth);
                    }
                }
                else
                {
                    Walk(child, null, null, false, depth + 1);
                }
            }
        }

        /// <summary><c>field-sub</c> in <c>VALUE #( field-sub = … )</c>, <c>TRANSPORTING</c>, <c>COMPARING</c>.</summary>
        private Shape? FieldSub(ExpressionNode node, Shape? shape, bool write)
        {
            foreach (var child in node.GetChildren())
            {
                if (child is not TokenNode { } token)
                {
                    break;
                }

                if (token.Get() is Dash)
                {
                    continue;
                }

                shape = Component(shape, token.Get(), write);
            }

            return shape;
        }

        /// <summary><c>TYPE ztable-field</c>, <c>TYPE ty_row-comp</c>: the components after the type; the shape of the whole name when asked for.</summary>
        private Shape? TypeName(ExpressionNode node, bool needShape)
        {
            var tokens = node.GetAllTokens();
            var dash = tokens.FindIndex(t => t is Dash);
            if (dash < 0 && !needShape)
            {
                return null;
            }

            var head = dash < 0 ? tokens : tokens.Take(dash).ToList();
            Shape? shape = null;
            if (indexer.TypeNameIdentifier(f, node) is { } id)
            {
                shape = indexer.ShapeOfIdentifier(id);
            }

            // a dictionary type the syntax check resolves without a reference (or with one to the whole name)
            if (shape is not (TypeShape { Type: StructureType or TableType } or RapShape) && head.Count == 1 && indexer.DdicType(head[0].GetStr()) is { } ddic)
            {
                shape = ShapeOf(ddic);
            }

            for (var i = dash; i >= 0 && i + 1 < tokens.Count && shape != null; i += 2)
            {
                shape = Component(shape, tokens[i + 1], write: false);
            }

            return shape;
        }

        /// <summary>The body of <c>VALUE</c>: assignments to the components of the structure, or of the rows of the table.</summary>
        private void ValueBody(ExpressionNode body, Shape? type, int depth)
        {
            if (depth > MaxWalkDepth)
            {
                return;
            }

            var structure = RowOrSelf(type);
            var row = IsTable(type) ? RowOf(type) : null;
            foreach (var child in body.GetChildren().OfType<ExpressionNode>())
            {
                switch (child.Get())
                {
                    case Ex.ValueBase:
                        if (child.FindDirectExpression<Ex.Source>() is { } baseSource)
                        {
                            Source(baseSource, type, depth + 1);
                        }

                        break;
                    case Ex.For:
                        For(child, depth + 1);
                        break;
                    case Ex.FieldAssignment:
                        FieldAssignment(child, structure, depth + 1);
                        break;
                    case Ex.ValueBodyLine:
                        ValueLine(child, row, depth + 1);
                        break;
                    case Ex.Source:
                        Source(child, null, depth + 1);
                        break;
                    default:
                        Walk(child, null, null, false, depth + 1);
                        break;
                }
            }
        }

        private void ValueLine(ExpressionNode line, Shape? row, int depth)
        {
            foreach (var child in line.GetChildren().OfType<ExpressionNode>())
            {
                switch (child.Get())
                {
                    case Ex.FieldAssignment:
                        FieldAssignment(child, row, depth + 1);
                        break;
                    case Ex.ValueBodyLines:
                        foreach (var inner in child.FindDirectExpressions<Ex.ValueBodyLine>())
                        {
                            ValueLine(inner, RowOf(row), depth + 1);
                        }

                        break;
                    case Ex.Source:
                        Source(child, row, depth + 1);
                        break;
                    default:
                        Walk(child, null, null, false, depth + 1);
                        break;
                }
            }
        }

        private void FieldAssignment(ExpressionNode assignment, Shape? structure, int depth)
        {
            Shape? component = null;
            foreach (var child in assignment.GetChildren().OfType<ExpressionNode>())
            {
                switch (child.Get())
                {
                    case Ex.FieldSub:
                        component = FieldSub(child, structure, write: true);
                        break;
                    case Ex.Source:
                        Source(child, component, depth + 1);
                        break;
                    default:
                        Walk(child, null, null, false, depth + 1);
                        break;
                }
            }
        }

        /// <summary><c>CORRESPONDING type( [BASE ( b )] source MAPPING target_comp = source_comp EXCEPT comp )</c>.</summary>
        private void Corresponding(ExpressionNode body, Shape? type, int depth)
        {
            Shape? source = null;
            foreach (var child in body.GetChildren().OfType<ExpressionNode>())
            {
                switch (child.Get())
                {
                    case Ex.CorrespondingBodyBase:
                        if (child.FindDirectExpression<Ex.Source>() is { } baseSource)
                        {
                            Source(baseSource, type, depth + 1);
                        }

                        break;
                    case Ex.Source:
                        source = Source(child, null, depth + 1);
                        break;
                    case Ex.CorrespondingBodyMapping:
                        foreach (var m in child.GetChildren().OfType<ExpressionNode>())
                        {
                            if (m.Get() is Ex.ComponentName)
                            {
                                Component(RowOrSelf(type), m.GetFirstToken(), write: true);
                            }
                            else if (m.Get() is Ex.ComponentChain && RowOrSelf(source) is { } from)
                            {
                                Continue(m.GetChildren(), 0, from, relative: true, write: false, depth + 1);
                            }
                        }

                        break;
                    case Ex.Field:
                        // EXCEPT comp
                        Component(RowOrSelf(type), child.GetFirstToken(), write: false);
                        break;
                    default:
                        Walk(child, null, null, false, depth + 1);
                        break;
                }
            }
        }

        /// <summary><c>FOR x IN itab [WHERE ( … )]</c>: <c>x</c> is a row of the table.</summary>
        private void For(ExpressionNode node, int depth)
        {
            // the row of FOR x IN itab is the context of WHERE ( comp = … ), which follows the loop definition
            Shape? row = null;
            foreach (var child in node.GetChildren().OfType<ExpressionNode>())
            {
                if (child.Get() is Ex.ComponentCond)
                {
                    Walk(child, row, null, false, depth + 1);
                    continue;
                }

                if (child.Get() is not Ex.InlineLoopDefinition)
                {
                    Walk(child, null, null, false, depth + 1);
                    continue;
                }

                var source = child.FindDirectExpression<Ex.Source>();
                row = source == null ? null : RowOf(Source(source, null, depth + 1));
                if (row is RapShape rap && (child.FindDirectExpression<Ex.TargetField>() ?? child.FindDirectExpression<Ex.TargetFieldSymbol>())?.GetFirstToken() is { } name
                    && name.GetStart() is not VirtualPosition)
                {
                    indexer._rapShapes[Key(f.Path, name, name.GetStr())] = rap;
                }

                foreach (var rest in child.GetChildren().OfType<ExpressionNode>().Where(e => e != source && e.Get() is not (Ex.TargetField or Ex.TargetFieldSymbol)))
                {
                    Walk(rest, null, null, false, depth + 1);
                }
            }
        }
    }

    private Shape? ShapeOfIdentifier(Id id)
    {
        if (_rapShapes.TryGetValue(Key(id.GetFilename(), id.GetToken(), id.GetName()), out var rap))
        {
            return rap;
        }

        return id is TypedIdentifier typed ? ShapeOf(typed.GetType()) : null;
    }

    /// <summary>The token is the name of a declaration (an inline one, or a name the syntax check knows here).</summary>
    private bool IsDeclaredAt(FileState f, AbstractToken token) => _declarations.ContainsKey(Key(f.Path, token, token.GetStr()));
}
