using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Syntax;
using ScipSharp.Indexer.Abap.Types;
using ScipSharp.Indexer.Abap.Types.Basic;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Id = ScipSharp.Indexer.Abap.FileInformation.Identifier;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Dynamic ABAP whose names are known statically: <c>CREATE OBJECT x TYPE ('ZCL_X')</c>, <c>CALL METHOD (cls)=&gt;('M')</c>,
/// <c>CREATE DATA r TYPE ('ZCL_X=&gt;TY')</c>, <c>ASSIGN ('ZCL_X=&gt;ATTR') TO &lt;fs&gt;</c>, <c>ASSIGN COMPONENT 'F' OF STRUCTURE s</c>,
/// <c>SELECT … FROM ('ZTABLE')</c>, <c>SUBMIT ('ZPROG')</c>, <c>PERFORM ('FORM') IN PROGRAM zprog</c>,
/// <c>cl_abap_typedescr=&gt;describe_by_name( 'T' )</c>. A name is known when it is a literal, a constant, or a local variable
/// that is assigned a literal once and never changed or passed on where it could change. It is resolved exactly as the static
/// form would be; a literal gets a reference on each name inside the quotes, an identifier one more reference, to the target,
/// on itself. Names that are not plain names (concatenations, spaces, …) or that are not found are not guessed.
/// </summary>
/// <remarks>
/// Linear: each statement is looked at once; a name has at most <see cref="MaxDynamicParts"/> parts and
/// <see cref="MaxDynamicNameLength"/> characters; super classes are followed at most <see cref="MaxSuperClassDepth"/> steps; the
/// references and the names of each file are indexed once, and the analysis of each variable is cached.
/// </remarks>
internal sealed partial class AbapProjectIndexer
{
    private const int MaxDynamicNameLength = 256;
    private const int MaxDynamicParts = 16;
    private const int MaxSuperClassDepth = 50;

    private readonly List<(ABAPObject Object, ISyntaxResult Result)> _syntaxRuns = [];
    private Dictionary<string, List<ISpaghettiScope>>? _spaghettiByFile;
    private Dictionary<DeclKey, List<IReference>>? _referencesByDeclaration;
    private Dictionary<string, Dictionary<string, string>>? _formsByProgram;
    private readonly Dictionary<string, Dictionary<string, List<AbstractToken>>> _namesByFile = new(StringComparer.Ordinal);
    private readonly Dictionary<DeclKey, (string? Value, Position? Init)> _singleAssignments = [];

    /// <summary>A statically known name: its upper-case text and where it is spelled.</summary>
    /// <param name="Text">The name, upper-case, without quotes and surrounding spaces.</param>
    /// <param name="Token">The literal, or the identifier whose value it is.</param>
    /// <param name="Column">The 0-based column of the name's first character inside the literal; -1 for an identifier.</param>
    private sealed record KnownName(string Text, AbstractToken Token, int Column)
    {
        public bool IsLiteral => Column >= 0;

        /// <summary>
        /// For a value of a database column (a possible target, see <c>AbapProjectIndexer.Provenance.cs</c>): where it is spelled in the
        /// table contents of the repository. Null for a name known statically.
        /// </summary>
        public IReadOnlyList<Cell>? Spots { get; init; }

        public bool IsCandidate => Spots != null;
    }

    /// <summary>One resolved part of a name: its offset and length in the name and the symbol it refers to.</summary>
    private readonly record struct Hit(int Offset, int Length, string Symbol, Kind Kind);

    /// <summary>One part of a name: the separator before it (<c>""</c>, <c>=&gt;</c>, <c>-&gt;</c>, <c>-</c>) and its offset.</summary>
    private readonly record struct NamePart(string Separator, string Name, int Offset);

    private enum MemberKind
    {
        Method,
        Attribute,
        Type,
    }

    /// <summary>The built-in types of ABAP (and the generic ones), which have no symbol.</summary>
    private static readonly HashSet<string> BuiltInTypes = new(StringComparer.Ordinal)
    {
        "STRING", "XSTRING", "I", "INT1", "INT2", "INT4", "INT8", "P", "C", "N", "D", "T", "X", "F", "B", "S", "DECFLOAT16", "DECFLOAT34", "UTCLONG",
        "ANY", "DATA", "SIMPLE", "CSEQUENCE", "CLIKE", "XSEQUENCE", "NUMERIC", "DECFLOAT", "OBJECT", "TABLE", "INDEX", "STANDARD", "SORTED", "HASHED",
    };

    private static readonly HashSet<string> RttsTypeClasses = new(StringComparer.Ordinal)
    {
        "CL_ABAP_TYPEDESCR", "CL_ABAP_DATADESCR", "CL_ABAP_ELEMDESCR", "CL_ABAP_STRUCTDESCR", "CL_ABAP_TABLEDESCR",
        "CL_ABAP_REFDESCR", "CL_ABAP_COMPLEXDESCR",
    };

    private static readonly HashSet<string> RttsObjectClasses = new(StringComparer.Ordinal)
    {
        "CL_ABAP_CLASSDESCR", "CL_ABAP_INTFDESCR", "CL_ABAP_OBJECTDESCR",
    };

    // ------------------------------------------------------------------ statements
    private void DynamicOccurrences(FileState f, StatementNode s, string? currentClass)
    {
        switch (s.Get())
        {
            case St.CreateObject:
                foreach (var cn in Names(f, s.FindDirectExpression<Ex.Dynamic>()))
                {
                    Emit(f, cn, ResolveClass(f, cn.Text, out var hits) != null, hits, targetRoles: OccurrenceRole.Instantiation);
                }

                break;
            case St.CreateData:
                CreateData(f, s);
                break;
            case St.Call:
                if (s.FindDirectExpression<Ex.MethodSource>() is { } source)
                {
                    CallMethod(f, source, currentClass);
                }

                break;
            case St.Assign:
                Assign(f, s);
                break;
            case St.Perform:
                Perform(f, s);
                break;
            case St.Submit:
                foreach (var pn in Names(f, s.FindDirectExpression<Ex.Dynamic>()))
                {
                    if (IsName(pn.Text) && (!pn.IsCandidate || _programs.Contains(pn.Text)))
                    {
                        Emit(f, pn, true, [new Hit(0, pn.Text.Length, ProgramSymbol(pn.Text), Kind.Namespace)], SymbolRole.Import, OccurrenceRole.Submit);
                    }
                }

                break;
            case St.CallFunction:
                // the literal is linked in StatementOccurrences; a constant or a variable assigned once is linked here
                foreach (var fn in Names(f, s.FindDirectExpression<Ex.FunctionName>()?.FindDirectExpression<Ex.FieldChain>()))
                {
                    if (IsName(fn.Text))
                    {
                        var symbol = _functionModules.Contains(fn.Text) ? _symbols.Global(AbapSymbols.Method(fn.Text)) : _symbols.External(AbapSymbols.Method(fn.Text));
                        Emit(f, fn, true, [new Hit(0, fn.Text.Length, symbol, Kind.Function)], targetRoles: OccurrenceRole.Call);
                    }
                }

                break;
        }

        DatabaseTables(f, s);
        DynamicComponents(f, s);
        if (s.GetTokens().Any(t => t.GetStr().Equals("describe_by_name", StringComparison.OrdinalIgnoreCase)))
        {
            DescribeByName(f, s);
        }
    }

    private void CreateData(FileState f, StatementNode s)
    {
        var children = s.GetChildren();
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is not ExpressionNode { } dynamic || dynamic.Get() is not Ex.Dynamic)
            {
                continue;
            }

            // TYPE [TABLE OF | REF TO | LINE OF …] (name), LIKE [TABLE OF …] (name); WITH KEY (name) is not a type
            string? keyword = null;
            for (var j = i - 1; j >= 0 && keyword == null; j--)
            {
                if (children[j] is TokenNode t && t.GetFirstToken().GetStr().ToUpperInvariant() is ("TYPE" or "LIKE" or "KEY") and var k)
                {
                    keyword = k;
                }
            }

            foreach (var name in Names(f, dynamic))
            {
                var hits = new List<Hit>();
                var complete = keyword switch
                {
                    "TYPE" => ResolveType(f, name.Token, name.Text, hits),
                    "LIKE" => ResolveData(f, name.Token, name.Text, hits),
                    _ => false,
                };
                Emit(f, name, complete, hits);
            }
        }
    }

    private void CallMethod(FileState f, ExpressionNode source, string? currentClass)
    {
        var children = source.GetChildren();
        if (children.Count == 1 && children[0] is ExpressionNode { } only && only.Get() is Ex.Dynamic)
        {
            // CALL METHOD ('METH'): a method of the class it is called in (or 'CLS=>METH')
            foreach (var name in Names(f, only))
            {
                var hits = new List<Hit>();
                var parts = SplitName(name.Text);
                if (parts is [var c, { Separator: "=>" } m])
                {
                    var cls = ResolveClass(f, c.Name, out var classHits);
                    hits.AddRange(classHits);
                    Emit(f, name, cls != null && MemberHits(f, cls, m.Name, m.Offset, MemberKind.Method, hits, out _), hits, targetRoles: OccurrenceRole.Call);
                }
                else if (currentClass != null && parts is [var single])
                {
                    Emit(f, name, MemberHits(f, currentClass, single.Name, 0, MemberKind.Method, hits, out _), hits, targetRoles: OccurrenceRole.Call);
                }
            }

            return;
        }

        if (children.Count < 3 || children[1] is not TokenNode arrow)
        {
            return;
        }

        // the class: one known name, or the possible targets from a column
        var isStatic = arrow.GetFirstToken().GetStr() == "=>";
        var classSymbols = new List<string>();
        switch (children[0])
        {
            case ExpressionNode { } d when d.Get() is Ex.Dynamic && isStatic:
                foreach (var cn in Names(f, d))
                {
                    if (ResolveClass(f, cn.Text, out var hits) is { } resolved)
                    {
                        Emit(f, cn, true, hits);
                        if (!cn.IsCandidate || !AbapSymbols.IsExternal(resolved))
                        {
                            classSymbols.Add(resolved);
                        }
                    }
                }

                break;
            case ExpressionNode { } c when c.Get() is Ex.ClassName && isStatic:
                if (c.GetFirstToken() is { } ct && ct.GetStart() is not VirtualPosition && IsName(ct.GetStr()))
                {
                    classSymbols.Add(ResolveOo(ct.GetStr(), f.Path));
                }

                break;
            case ExpressionNode { } field when field.Get() is Ex.SourceField && !isStatic:
                if (ClassOf(ShapeAtToken(f, field.GetFirstToken())) is { } typed)
                {
                    classSymbols.Add(typed);
                }

                break;
        }

        if (classSymbols.Count == 0 || children.Count != 3 || children[2] is not ExpressionNode member)
        {
            return;
        }

        if (member.Get() is Ex.Dynamic)
        {
            // a method of each class (bounded: at most MaxCandidates classes and names)
            foreach (var mn in Names(f, member))
            {
                if (SplitName(mn.Text) is not [var m])
                {
                    continue;
                }

                foreach (var classSymbol in classSymbols)
                {
                    var hits = new List<Hit>();
                    Emit(f, mn, MemberHits(f, classSymbol, m.Name, 0, MemberKind.Method, hits, out _), hits, targetRoles: OccurrenceRole.Call);
                }
            }
        }
        else if (children[0] is ExpressionNode { } first && first.Get() is Ex.Dynamic)
        {
            // CALL METHOD ('CLS')=>meth: the syntax check cannot resolve the static method name of a dynamic class
            var token = member.GetFirstToken();
            foreach (var classSymbol in classSymbols)
            {
                var hits = new List<Hit>();
                if (token.GetStart() is not VirtualPosition && IsName(token.GetStr())
                    && MemberHits(f, classSymbol, AbapSymbols.Upper(token.GetStr()), 0, MemberKind.Method, hits, out _))
                {
                    Emit(f, new KnownName(AbapSymbols.Upper(token.GetStr()), token, token.GetStart().GetCol() - 1), true, hits, targetRoles: OccurrenceRole.Call);
                }
            }
        }
    }

    private void Assign(FileState f, StatementNode s)
    {
        // CASTING TYPE (name), CASTING LIKE (name)
        var children = s.GetChildren();
        for (var i = 1; i < children.Count; i++)
        {
            if (children[i] is not ExpressionNode { } d || d.Get() is not Ex.Dynamic || children[i - 1] is not TokenNode k)
            {
                continue;
            }

            foreach (var cast in Names(f, d))
            {
                var hits = new List<Hit>();
                var complete = k.GetFirstToken().GetStr().ToUpperInvariant() switch
                {
                    "TYPE" => ResolveType(f, cast.Token, cast.Text, hits),
                    "LIKE" => ResolveData(f, cast.Token, cast.Text, hits),
                    _ => false,
                };
                Emit(f, cast, complete, hits);
            }
        }

        if (s.FindDirectExpression<Ex.AssignSource>() is not { } source)
        {
            return;
        }

        var parts = source.GetChildren();
        if (parts.Count == 5 && parts[0] is TokenNode c && c.GetFirstToken().GetStr().Equals("COMPONENT", StringComparison.OrdinalIgnoreCase))
        {
            // ASSIGN COMPONENT 'NAME' OF STRUCTURE s: a component of the type of s
            if (parts[4] is ExpressionNode structure && SimpleHead(structure) is { } head)
            {
                foreach (var comp in Names(f, parts[1]))
                {
                    if (IsName(comp.Text) && Member(ShapeAtToken(f, head), comp.Text, null) is { Symbol: { } symbol })
                    {
                        Emit(f, comp, true, [new Hit(0, comp.Text.Length, symbol, Kind.Field)]);
                    }
                }
            }

            return;
        }

        if (parts.Count == 1 && parts[0] is ExpressionNode { } alone && alone.Get() is Ex.Dynamic)
        {
            // ASSIGN ('NAME') / ('CLS=>ATTR') / ('(PROG)VAR') TO <fs>
            foreach (var name in Names(f, alone))
            {
                var hits = new List<Hit>();
                Emit(f, name, ResolveData(f, name.Token, name.Text, hits), hits);
            }

            return;
        }

        if (parts.Count != 3 || parts[1] is not TokenNode arrow || parts[2] is not ExpressionNode attribute || attribute.Get() is not Ex.Dynamic)
        {
            return;
        }

        var classes = new List<string>();
        if (arrow.GetFirstToken().GetStr() == "=>")
        {
            if (parts[0] is ExpressionNode { } d && d.Get() is Ex.Dynamic)
            {
                // ASSIGN ('CLS')=>('ATTR')
                foreach (var cn in Names(f, d))
                {
                    if (ResolveClass(f, cn.Text, out var hits) is { } resolved)
                    {
                        Emit(f, cn, true, hits);
                        if (!cn.IsCandidate || !AbapSymbols.IsExternal(resolved))
                        {
                            classes.Add(resolved);
                        }
                    }
                }
            }
            else if (parts[0] is ExpressionNode { } src && SimpleHead(src) is { } ct && ct.GetStart() is not VirtualPosition && IsName(ct.GetStr())
                     && ShapeAtToken(f, ct) == null)
            {
                // ASSIGN cls=>('ATTR'): the syntax check records nothing for the class name
                var cls = ResolveOo(ct.GetStr(), f.Path);
                EnsureExternal(cls, Kind.Class);
                f.Add(FileState.RangeOf(ct), cls, SymbolRole.UnspecifiedSymbolRole);
                classes.Add(cls);
            }
        }
        else if (parts[0] is ExpressionNode { } src && SimpleHead(src) is { } head && ClassOf(ShapeAtToken(f, head)) is { } typed)
        {
            // ASSIGN obj->('ATTR'): an attribute of the static type of obj
            classes.Add(typed);
        }

        if (classes.Count == 0)
        {
            return;
        }

        foreach (var an in Names(f, attribute))
        {
            if (SplitName(an.Text) is not { Count: > 0 } names || names[0].Separator != "")
            {
                continue;
            }

            foreach (var cls in classes)
            {
                var hits = new List<Hit>();
                var complete = MemberHits(f, cls, names[0].Name, 0, MemberKind.Attribute, hits, out var shape)
                               && ComponentHits(names, 1, shape, null, hits);
                Emit(f, an, complete, hits);
            }
        }
    }

    /// <summary>
    /// <c>PERFORM (form) IN PROGRAM prog</c>, <c>PERFORM form IN PROGRAM (prog)</c>, <c>PERFORM form(prog)</c>, <c>PERFORM form IN PROGRAM prog</c>:
    /// the program is imported, the form is a reference when both names are known; the syntax check does not look at these.
    /// </summary>
    private void Perform(FileState f, StatementNode s)
    {
        var children = s.GetChildren();
        if (children.Count < 2)
        {
            return;
        }

        foreach (var dynamic in s.FindDirectExpressions<Ex.Dynamic>())
        {
            ReadOfUncheckedVariable(f, dynamic);
        }

        List<KnownName> forms = children[1] switch
        {
            ExpressionNode { } d when d.Get() is Ex.Dynamic => Names(f, d),
            ExpressionNode { } n when n.Get() is Ex.FormName && n.GetFirstToken() is { } t && t.GetStart() is not VirtualPosition && n.GetChildren().Count == 1
                => [new KnownName(AbapSymbols.Upper(t.GetStr()), t, t.GetStart().GetCol() - 1)],
            _ => [],
        };

        // the program: PERFORM form(prog), or IN PROGRAM prog / (prog)
        List<KnownName> programs = [];
        var hasProgram = false;
        for (var i = 2; i < children.Count; i++)
        {
            var previous = children[i - 1];
            var isProgram = (previous is TokenNode p && p.GetFirstToken().GetStr().Equals("PROGRAM", StringComparison.OrdinalIgnoreCase))
                            || (i == 3 && children[2] is TokenNode { } paren && paren.GetFirstToken().GetStr() == "(");
            if (!isProgram || children[i] is not ExpressionNode e)
            {
                continue;
            }

            hasProgram = true;
            if (e.Get() is Ex.Dynamic)
            {
                programs = Names(f, e);
            }
            else if (e.Get() is Ex.IncludeName && e.GetChildren().Count == 1 && e.GetFirstToken() is { } t && t.GetStart() is not VirtualPosition)
            {
                programs = [new KnownName(AbapSymbols.Upper(t.GetStr()), t, t.GetStart().GetCol() - 1)];
            }

            break;
        }

        // a possible target from the table contents is a program of the sources
        programs = [.. programs.Where(p => IsName(p.Text) && (!p.IsCandidate || _programs.Contains(p.Text)))];
        foreach (var program in programs)
        {
            Emit(f, program, true, [new Hit(0, program.Text.Length, ProgramSymbol(program.Text), Kind.Namespace)], SymbolRole.Import);
        }

        if (hasProgram && programs.Count == 0)
        {
            return;
        }

        foreach (var form in forms)
        {
            if (!IsName(form.Text))
            {
                continue;
            }

            if (!hasProgram)
            {
                if (children[1] is ExpressionNode { } formDynamic && formDynamic.Get() is Ex.Dynamic)
                {
                    // PERFORM ('FORM') / (constant) in the program itself; a static name is resolved by the syntax check
                    var found = ScopeAt(f, form.Token)?.FindFormDefinition(form.Text);
                    if (found != null && _declarations.GetValueOrDefault(Key(found.GetFilename(), found.GetToken(), found.GetName())) is { } own)
                    {
                        Emit(f, form, true, [new Hit(0, form.Text.Length, own, Kind.Function)], targetRoles: OccurrenceRole.Call);
                    }
                }

                continue;
            }

            foreach (var program in programs)
            {
                var symbol = _programs.Contains(program.Text)
                    ? FormsByProgram().GetValueOrDefault(program.Text)?.GetValueOrDefault(form.Text)
                    : _symbols.External(AbapSymbols.Namespace(program.Text), AbapSymbols.Method(form.Text));
                if (symbol != null)
                {
                    Emit(f, form, true, [new Hit(0, form.Text.Length, symbol, Kind.Function)], targetRoles: OccurrenceRole.Call);
                }
            }
        }
    }

    /// <summary>The read of the variable in <c>PERFORM (name) IN PROGRAM …</c>, which the syntax check does not check.</summary>
    private void ReadOfUncheckedVariable(FileState f, ExpressionNode dynamic)
    {
        if (dynamic.FindDirectExpression<Ex.FieldChain>() is not { } chain || SimpleHead(chain) is not { } token || token.GetStart() is VirtualPosition
            || _resolvedAt.ContainsKey((f.Path, token.GetRow(), token.GetCol())))
        {
            return;
        }

        if (ScopeAt(f, token)?.FindVariable(token.GetStr()) is { } v
            && _declarations.TryGetValue(Key(v.GetFilename(), v.GetToken(), v.GetName()), out var symbol)
            && (!SymbolParser.IsLocalSymbol(symbol) || (_symbolStates.TryGetValue(symbol, out var local) && local.File == f.Path)))
        {
            f.Add(FileState.RangeOf(token), symbol, SymbolRole.ReadAccess);
        }
    }

    /// <summary><c>FROM ('ZTABLE')</c>, <c>UPDATE ('ZTABLE')</c>, …, and a dynamic field list naming a single field of the one table.</summary>
    private void DatabaseTables(FileState f, StatementNode s)
    {
        var tables = s.FindAllExpressionsRecursive<Ex.DatabaseTable>();
        if (tables.Count == 0)
        {
            return;
        }

        string? only = null;
        for (var i = 0; i < tables.Count; i++)
        {
            var table = tables[i];
            if (table.GetChildren() is [ExpressionNode { } d] && d.Get() is Ex.Dynamic)
            {
                foreach (var name in Names(f, d))
                {
                    if (IsName(name.Text) && (!name.IsCandidate || IsProjectEntity(name.Text)))
                    {
                        Emit(f, name, true, [new Hit(0, name.Text.Length, EntitySymbol(name.Text), Kind.Struct)], TableAccess(s, i));
                        only = name.IsCandidate ? null : name.Text;
                    }
                }
            }
            else if (table.GetFirstToken() is { } t && IsName(t.GetStr()))
            {
                only = AbapSymbols.Upper(t.GetStr());
            }
        }

        if (tables.Count != 1 || only == null || !IsProjectEntity(only))
        {
            return;
        }

        foreach (var list in s.FindAllExpressionsRecursive<Ex.SQLFieldList>().Concat(s.FindAllExpressionsRecursive<Ex.SQLFieldListLoop>())
                     .Concat(s.FindAllExpressionsRecursive<Ex.SQLOrderBy>()).Concat(s.FindAllExpressionsRecursive<Ex.SQLGroupBy>()))
        {
            foreach (var d in list.FindDirectExpressions<Ex.Dynamic>())
            {
                foreach (var field in Names(f, d))
                {
                    if (IsName(field.Text) && MemberSymbol(only, field.Text) is { } symbol)
                    {
                        Emit(f, field, true, [new Hit(0, field.Text.Length, symbol, Kind.Field)]);
                    }
                }
            }
        }
    }

    /// <summary><c>s-('COMP')</c> and <c>obj->('ATTR')</c> inside a chain (7.57): a component of the type of the head.</summary>
    private void DynamicComponents(FileState f, StatementNode s)
    {
        foreach (var chain in s.FindAllExpressionsRecursive<Ex.FieldChain>())
        {
            var c = chain.GetChildren();
            if (c.Count < 5 || c[0] is not ExpressionNode head || head.Get() is not (Ex.SourceField or Ex.SourceFieldSymbol)
                || c[1] is not TokenNode sep || c[2] is not TokenNode { } open || open.GetFirstToken().GetStr() != "(")
            {
                continue;
            }

            var shape = ShapeAtToken(f, head.GetFirstToken());
            foreach (var name in Names(f, c[3]))
            {
                if (!IsName(name.Text))
                {
                    continue;
                }

                var hits = new List<Hit>();
                if (sep.GetFirstToken().GetStr() == "-")
                {
                    if (Member(shape, name.Text, null) is { Symbol: { } symbol })
                    {
                        hits.Add(new Hit(0, name.Text.Length, symbol, Kind.Field));
                    }
                }
                else if (sep.GetFirstToken().GetStr() == "->" && ClassOf(shape) is { } cls)
                {
                    MemberHits(f, cls, name.Text, 0, MemberKind.Attribute, hits, out _);
                }

                Emit(f, name, hits.Count > 0, hits);
            }
        }
    }

    /// <summary><c>cl_abap_typedescr=&gt;describe_by_name( 'T' )</c> and its relatives: the type or class named.</summary>
    private void DescribeByName(FileState f, StatementNode s)
    {
        foreach (var call in s.FindAllExpressionsRecursive<Ex.MethodCallChain>())
        {
            var c = call.GetChildren();
            if (c.Count < 3 || c[0] is not ExpressionNode cls || cls.Get() is not Ex.ClassName || c[2] is not ExpressionNode method || method.Get() is not Ex.MethodCall)
            {
                continue;
            }

            var classToken = cls.GetFirstToken();
            var className = AbapSymbols.Upper(classToken.GetStr());
            var objects = RttsObjectClasses.Contains(className);
            if ((!objects && !RttsTypeClasses.Contains(className))
                || method.FindDirectExpression<Ex.MethodName>()?.GetFirstToken() is not { } methodToken
                || !methodToken.GetStr().Equals("describe_by_name", StringComparison.OrdinalIgnoreCase)
                || methodToken.GetStart() is VirtualPosition)
            {
                continue;
            }

            foreach (var name in Names(f, DescribeByNameArgument(method)))
            {
                var hits = new List<Hit>();
                var complete = objects ? ResolveClass(f, name.Text, out hits) != null : ResolveType(f, name.Token, name.Text, hits);
                Emit(f, name, complete, hits);
            }
        }
    }

    /// <summary>The name passed: <c>describe_by_name( x )</c> or <c>describe_by_name( p_name = x )</c>.</summary>
    private static ExpressionNode? DescribeByNameArgument(ExpressionNode call)
    {
        if (call.FindDirectExpression<Ex.MethodCallParam>() is not { } param)
        {
            return null;
        }

        if (param.FindDirectExpression<Ex.Source>() is { } positional)
        {
            return positional;
        }

        return param.FindDirectExpression<Ex.ParameterListS>()?.FindDirectExpressions<Ex.ParameterS>() is [var p]
               && p.FindDirectExpression<Ex.ParameterName>()?.GetFirstToken().GetStr().Equals("p_name", StringComparison.OrdinalIgnoreCase) == true
            ? p.FindDirectExpression<Ex.Source>()
            : null;
    }

    // ------------------------------------------------------------------ emission
    /// <summary>
    /// Adds the references of a resolved name: a literal gets one on each part inside the quotes, an identifier one on itself to
    /// what the whole name resolves to, if it resolves completely. <paramref name="targetRoles"/> (<see cref="OccurrenceRole"/>) go
    /// only on the reference to what the whole name resolves to (the method of <c>'CLS=&gt;METH'</c>), not on its qualifiers.
    /// </summary>
    private void Emit(FileState f, KnownName name, bool complete, List<Hit> hits, SymbolRole role = SymbolRole.UnspecifiedSymbolRole, OccurrenceRole targetRoles = OccurrenceRole.UnspecifiedOccurrenceRole)
    {
        if (hits.Count == 0 || name.Token.GetStart() is VirtualPosition)
        {
            return;
        }

        if (!name.IsLiteral)
        {
            // a possible target from the table contents must be in the sources: an external name may be anything
            if (complete && (!name.IsCandidate || !AbapSymbols.IsExternal(hits[^1].Symbol)))
            {
                Add(f, FileState.RangeOf(name.Token), hits[^1].Symbol, hits[^1].Kind, role, targetRoles);
                foreach (var spot in name.Spots ?? [])
                {
                    if (_files.TryGetValue(spot.File, out var data))
                    {
                        Add(data, [spot.Line, spot.Column, spot.Column + spot.Length], hits[^1].Symbol, hits[^1].Kind, SymbolRole.UnspecifiedSymbolRole);
                    }
                }
            }

            return;
        }

        var row = name.Token.GetStart().GetRow() - 1;
        for (var i = 0; i < hits.Count; i++)
        {
            var h = hits[i];
            Add(f, [row, name.Column + h.Offset, name.Column + h.Offset + h.Length], h.Symbol, h.Kind, role, complete && i == hits.Count - 1 ? targetRoles : OccurrenceRole.UnspecifiedOccurrenceRole);
        }
    }

    private void Add(FileState f, int[] range, string symbol, Kind kind, SymbolRole role, OccurrenceRole occurrenceRoles = OccurrenceRole.UnspecifiedOccurrenceRole)
    {
        if (SymbolParser.IsLocalSymbol(symbol) && (!_symbolStates.TryGetValue(symbol, out var local) || local.File != f.Path))
        {
            return;
        }

        EnsureExternal(symbol, kind);
        f.Add(range, symbol, role, occurrenceRoles);
    }

    // ------------------------------------------------------------------ known names
    /// <summary>The name a dynamic operand holds, when it is known statically.</summary>
    private KnownName? Known(FileState f, IExpressionOrTokenNode? node)
    {
        for (var depth = 0; depth < 8 && node is ExpressionNode e; depth++)
        {
            switch (e.Get())
            {
                case Ex.Dynamic:
                    node = e.GetChildren().OfType<ExpressionNode>().FirstOrDefault();
                    continue;
                case Ex.Source or Ex.SimpleSource1 or Ex.SimpleSource2 or Ex.SimpleSource3 or Ex.SimpleSource4 or Ex.Constant:
                    if (e.GetChildren() is not [ExpressionNode only])
                    {
                        return null;
                    }

                    node = only;
                    continue;
                case Ex.ConstantString:
                    return Literal(e.GetFirstToken());
                case Ex.FieldChain:
                    return ValueOf(f, e);
                default:
                    return null;
            }
        }

        return null;
    }

    /// <summary>The name inside a literal <c>'name'</c> or <c>`name`</c>.</summary>
    private static KnownName? Literal(AbstractToken token)
    {
        var text = Unquote(token.GetStr(), out var lead);
        return text == null || token.GetStart() is VirtualPosition ? null : new KnownName(text, token, token.GetStart().GetCol() - 1 + 1 + lead);
    }

    /// <summary>The upper-case text of a quoted literal without its quotes and surrounding spaces; null if it is not a short single literal.</summary>
    private static string? Unquote(string? literal, out int lead)
    {
        lead = 0;
        if (literal == null || literal.Length < 3 || literal.Length > MaxDynamicNameLength + 2 || literal[0] is not ('\'' or '`') || literal[^1] != literal[0])
        {
            return null;
        }

        var inner = literal[1..^1];
        if (inner.Contains(literal[0], StringComparison.Ordinal))
        {
            return null; // an escaped quote: not a name
        }

        var trimmed = inner.Trim(' ');
        lead = inner.Length - inner.TrimStart(' ').Length;
        return trimmed.Length == 0 ? null : trimmed.ToUpperInvariant();
    }

    /// <summary>
    /// The value of a constant (<c>lc_x</c>, <c>lc-name</c>, <c>zcl_x=&gt;lc_x</c>, <c>zif_x=&gt;lc-name</c>) or of a local variable assigned a
    /// literal once; null when it is not known.
    /// </summary>
    private KnownName? ValueOf(FileState f, ExpressionNode chain)
    {
        var c = chain.GetChildren();
        int start;
        AbstractToken token;
        if (c.Count >= 1 && c[0] is ExpressionNode { } field && field.Get() is Ex.SourceField)
        {
            token = field.GetFirstToken();
            start = 1;
        }
        else if (c.Count >= 3 && c[0] is ExpressionNode { } cls && cls.Get() is Ex.ClassName && c[1] is TokenNode { } arrow && arrow.GetFirstToken().GetStr() == "=>"
                 && c[2] is ExpressionNode { } attr && attr.Get() is Ex.AttributeName)
        {
            token = attr.GetFirstToken();
            start = 3;
        }
        else
        {
            return null;
        }

        if (token.GetStart() is VirtualPosition)
        {
            return null;
        }

        Id? id = _resolvedAt.GetValueOrDefault((f.Path, token.GetRow(), token.GetCol()));
        if (id == null && start == 1)
        {
            id = ScopeAt(f, token)?.FindVariable(token.GetStr());
        }

        if (id is not TypedIdentifier typed)
        {
            return null;
        }

        // lc-name-sub: the components of a constant structure
        var anchor = token;
        var current = typed;
        for (var i = start; i < c.Count; i += 2)
        {
            if (i + 1 >= c.Count || c[i] is not TokenNode dash || dash.GetFirstToken().GetStr() != "-" || c[i + 1] is not ExpressionNode comp
                || comp.Get() is not Ex.ComponentName || current.GetType() is not StructureType s || FindComponent(s, comp.GetFirstToken().GetStr()) is not { Declaration: { } d })
            {
                return null;
            }

            current = d;
            anchor = comp.GetFirstToken();
        }

        string? value;
        if (IsConstant(current) && IsConstant(typed))
        {
            value = Unquote(current.GetValue() as string, out _);
        }
        else if (current == typed && start == 1)
        {
            value = SingleAssignment(f, typed, token);
        }
        else
        {
            return null;
        }

        return value == null || anchor.GetStart() is VirtualPosition ? null : new KnownName(value, anchor, -1);
    }

    private bool IsConstant(TypedIdentifier id)
    {
        var meta = id.GetMeta();
        return meta.Contains(IdentifierMeta.ReadOnly) && meta.Contains(IdentifierMeta.Static) && !meta.Contains(IdentifierMeta.BuiltIn)
               && _files.ContainsKey(id.GetFilename());
    }

    // ------------------------------------------------------------------ variables assigned once
    /// <summary>
    /// The literal a variable holds when that is certain: a local of a method, form or function module (or a global of a program
    /// that is a single file) declared with <c>VALUE 'x'</c>, or with <c>DATA(x) = 'x'.</c>, or assigned <c>x = 'x'.</c> once before
    /// <paramref name="use"/>; never written otherwise, never passed where it can change (<c>ASSIGN x TO</c>, <c>GET REFERENCE OF x</c>,
    /// <c>REF #( x )</c>, <c>PERFORM … USING/CHANGING/TABLES x</c>, method and function parameters other than importing ones), and
    /// never spelled where the syntax check recorded no reference (a macro, an unknown statement).
    /// </summary>
    private string? SingleAssignment(FileState f, TypedIdentifier id, AbstractToken use)
    {
        var key = Key(id.GetFilename(), id.GetToken(), id.GetName());
        if (!_singleAssignments.TryGetValue(key, out var known))
        {
            _singleAssignments[key] = known = SingleAssignmentOf(f, id, key);
        }

        // the value holds after its assignment
        return known.Init == null || known.Init.IsBefore(use.GetStart()) ? known.Value : null;
    }

    private (string? Value, Position? Init) SingleAssignmentOf(FileState f, TypedIdentifier id, DeclKey key)
    {
        if (!VariableRange(f, id, key, out var from, out var to))
        {
            return (null, null);
        }

        var references = ReferencesByDeclaration().GetValueOrDefault(key) ?? [];
        var at = new HashSet<(int, int)> { (id.GetToken().GetRow(), id.GetToken().GetCol()) };
        var declaration = f.StatementAt(id.GetToken());
        string? value = null;
        Position? init = null;
        if (Unquote(id.GetValue() as string, out _) is { } declared)
        {
            value = declared; // DATA x TYPE string VALUE 'x'.
        }
        else if (declaration?.Get() is St.Move && LiteralAssignment(declaration, id.GetToken()) is { } inline)
        {
            value = inline; // DATA(x) = 'x'.
        }

        foreach (var r in references)
        {
            var token = r.Position.GetToken();
            if (r.Position.GetFilename() != f.Path || token.GetStart() is VirtualPosition)
            {
                return (null, null);
            }

            at.Add((token.GetRow(), token.GetCol()));
            if (token.GetRow() == id.GetToken().GetRow() && token.GetCol() == id.GetToken().GetCol())
            {
                continue;
            }

            var statement = f.StatementAt(token);
            if (statement == null)
            {
                return (null, null);
            }

            if (r.ReferenceType == ReferenceType.DataWriteReference)
            {
                // the one assignment x = 'x'.
                if (value != null || statement.Get() is not St.Move || LiteralAssignment(statement, token) is not { } assigned)
                {
                    return (null, null);
                }

                value = assigned;
                init = token.GetStart();
            }
            else if (r.ReferenceType != ReferenceType.DataReadReference || !IsSafeRead(statement, token))
            {
                return (null, null);
            }
        }

        return AllSpellingsRecorded(f, id, at, from, to) ? (value, init) : (null, null);
    }

    /// <summary>
    /// The range a variable lives in when it is analysed here: a local of a method, form or function module (its procedure), or a
    /// global of a program that is a single file (the file). Not for constants or variables of other files.
    /// </summary>
    private bool VariableRange(FileState f, TypedIdentifier id, DeclKey key, out Position from, out Position? to)
    {
        from = new Position(1, 1);
        to = null;
        if (id.GetFilename() != f.Path || f.Abap == null || id.GetToken().GetStart() is VirtualPosition
            || !_declarations.TryGetValue(key, out var symbol) || id.GetMeta().Contains(IdentifierMeta.ReadOnly))
        {
            return false;
        }

        if (SymbolParser.IsLocalSymbol(symbol))
        {
            var node = ScopeAt(f, id.GetToken());
            while (node != null && !ProcedureScopes.Contains(node.GetIdentifier().Stype))
            {
                node = node.GetParent();
            }

            if (node == null || node.GetIdentifier().Filename != f.Path)
            {
                return false;
            }

            (from, to) = node.CalcCoverage();
            return true;
        }

        return f.Owner is Program p && p.GetABAPFiles().Count == 1
               && symbol == _symbols.Global(AbapSymbols.Namespace(OwnerName(f.Path)), AbapSymbols.Term(id.GetName()));
    }

    /// <summary>
    /// Every spelling of the name in its range is the declaration or a reference the syntax check recorded (<paramref name="at"/>):
    /// no macro or unknown statement touches it. <c>PERFORM (x) IN PROGRAM p</c> is a read the syntax check does not record.
    /// </summary>
    private bool AllSpellingsRecorded(FileState f, TypedIdentifier id, HashSet<(int, int)> at, Position from, Position? to)
    {
        foreach (var t in NamesIn(f).GetValueOrDefault(AbapSymbols.Upper(id.GetName())) ?? [])
        {
            var p = t.GetStart();
            if (p.IsBefore(from) || (to != null && to.IsBefore(p)))
            {
                continue;
            }

            if (!at.Contains((t.GetRow(), t.GetCol()))
                && (f.StatementAt(t) is not { } s || s.Get() is not St.Perform || PathTo(s, t) is not { } path || !path.Any(e => e.Get() is Ex.Dynamic)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The literal of <c>x = 'lit'.</c> or <c>DATA(x) = 'lit'.</c>, where <paramref name="target"/> is x.</summary>
    private static string? LiteralAssignment(StatementNode move, AbstractToken target)
    {
        if (move.FindDirectExpression<Ex.Target>() is not { } t || move.FindDirectExpression<Ex.Source>() is not { } source
            || t.GetAllTokens() is not { } targetTokens || source.GetChildren() is not [ExpressionNode { } constant] || constant.Get() is not Ex.Constant
            || constant.GetChildren() is not [ExpressionNode { } str] || str.Get() is not Ex.ConstantString)
        {
            return null;
        }

        // x, or DATA ( x )
        var names = targetTokens.Where(k => k.GetStr() is not ("(" or ")")).ToList();
        var single = names.Count == 1 || (names.Count == 2 && t.FindDirectExpression<Ex.InlineData>() != null && names[0].GetStr().Equals("DATA", StringComparison.OrdinalIgnoreCase));
        return single && names[^1].GetRow() == target.GetRow() && names[^1].GetCol() == target.GetCol() ? Unquote(str.GetFirstToken().GetStr(), out _) : null;
    }

    /// <summary>A read that cannot change the variable or let something else change it later.</summary>
    private static bool IsSafeRead(StatementNode statement, AbstractToken token)
    {
        if (statement.Get() is St.GetReference or St.Unknown or St.MacroCall)
        {
            return false;
        }

        var path = PathTo(statement, token);
        if (path == null)
        {
            return false;
        }

        for (var i = 0; i < path.Count; i++)
        {
            var node = path[i];
            switch (node.Get())
            {
                case Ex.Dynamic:
                    return true; // the name of something, not the variable itself
                case Ex.PerformUsing or Ex.PerformTables or Ex.PerformChanging:
                    return false;
                case Ex.Target when node.GetFirstToken().GetRow() == token.GetRow() && node.GetFirstToken().GetCol() == token.GetCol():
                    return false;
                case Ex.Source when node.GetChildren() is [TokenNode { } first, ..] && first.GetFirstToken().GetStr().Equals("REF", StringComparison.OrdinalIgnoreCase):
                    return false; // REF #( x )
                case Ex.AssignSource:
                    // ASSIGN x TO <fs> aliases x; the component name in ASSIGN COMPONENT x OF … does not
                    var child = i + 1 < path.Count ? path[i + 1] : null;
                    var children = node.GetChildren();
                    var isComponentName = children.Count == 5 && children[0] is TokenNode c && c.GetFirstToken().GetStr().Equals("COMPONENT", StringComparison.OrdinalIgnoreCase)
                                          && child == children[1];
                    if (!isComponentName && child?.Get() is not Ex.Dynamic)
                    {
                        return false;
                    }

                    break;
            }
        }

        return true;
    }

    /// <summary>The expressions from the statement down to the token.</summary>
    private static List<ExpressionNode>? PathTo(StatementNode statement, AbstractToken token)
    {
        var path = new List<ExpressionNode>();
        IEnumerable<IExpressionOrTokenNode> level = statement.GetChildren();
        var row = token.GetRow();
        var col = token.GetCol();
        for (var depth = 0; depth < MaxWalkDepth; depth++)
        {
            ExpressionNode? next = null;
            foreach (var child in level)
            {
                if (child is TokenNode t && t.GetFirstToken().GetRow() == row && t.GetFirstToken().GetCol() == col)
                {
                    return path;
                }

                if (child is ExpressionNode e && Contains(e, row, col))
                {
                    next = e;
                    break;
                }
            }

            if (next == null)
            {
                return null;
            }

            path.Add(next);
            level = next.GetChildren();
        }

        return null;
    }

    private static bool Contains(ExpressionNode e, int row, int col)
    {
        var first = e.GetFirstToken().GetStart();
        var last = e.GetLastToken().GetStart();
        return (first.GetRow() < row || (first.GetRow() == row && first.GetCol() <= col)) && (row < last.GetRow() || (row == last.GetRow() && col <= last.GetCol()));
    }

    /// <summary>The data references of the syntax check by the declaration they resolve to, built once.</summary>
    private Dictionary<DeclKey, List<IReference>> ReferencesByDeclaration()
    {
        if (_referencesByDeclaration != null)
        {
            return _referencesByDeclaration;
        }

        _referencesByDeclaration = [];
        var seen = new HashSet<(string File, int Row, int Col, string Type, DeclKey Key)>();
        foreach (var (_, result) in _syntaxRuns)
        {
            foreach (var (node, _) in AllScopes(result.Spaghetti.GetTop(), []))
            {
                foreach (var r in node.GetData().References)
                {
                    if (r.Resolved is TypedIdentifier t && r.ReferenceType is ReferenceType.DataReadReference or ReferenceType.DataWriteReference)
                    {
                        // the same reference is seen by every syntax run that covers the file
                        var key = Key(t.GetFilename(), t.GetToken(), t.GetName());
                        var token = r.Position.GetToken();
                        if (!seen.Add((r.Position.GetFilename(), token.GetRow(), token.GetCol(), r.ReferenceType, key)))
                        {
                            continue;
                        }

                        if (!_referencesByDeclaration.TryGetValue(key, out var list))
                        {
                            _referencesByDeclaration[key] = list = [];
                        }

                        list.Add(r);
                    }
                }
            }
        }

        return _referencesByDeclaration;
    }

    /// <summary>The names spelled in a file (identifiers not after <c>-</c>, <c>-&gt;</c>, <c>=&gt;</c>), by upper-case name, built once.</summary>
    private Dictionary<string, List<AbstractToken>> NamesIn(FileState f)
    {
        if (_namesByFile.TryGetValue(f.Path, out var names))
        {
            return names;
        }

        names = new Dictionary<string, List<AbstractToken>>(StringComparer.Ordinal);
        foreach (var s in f.Abap!.GetStatements())
        {
            AbstractToken? previous = null;
            foreach (var t in s.GetTokens())
            {
                if (t.GetStart() is not VirtualPosition && t is not StringToken && previous?.GetStr() is not ("-" or "->" or "=>"))
                {
                    var upper = AbapSymbols.Upper(t.GetStr());
                    if (!names.TryGetValue(upper, out var list))
                    {
                        names[upper] = list = [];
                    }

                    list.Add(t);
                }

                previous = t;
            }
        }

        _namesByFile[f.Path] = names;
        return names;
    }

    // ------------------------------------------------------------------ scopes
    /// <summary>The innermost scope of the syntax check at the token.</summary>
    private ISpaghettiScopeNode? ScopeAt(FileState f, AbstractToken token)
    {
        if (_spaghettiByFile == null)
        {
            _spaghettiByFile = new Dictionary<string, List<ISpaghettiScope>>(StringComparer.Ordinal);
            foreach (var (_, result) in _syntaxRuns)
            {
                foreach (var file in AllScopes(result.Spaghetti.GetTop(), []).Select(s => s.Node.GetIdentifier().Filename).Distinct(StringComparer.Ordinal))
                {
                    if (!_spaghettiByFile.TryGetValue(file, out var list))
                    {
                        _spaghettiByFile[file] = list = [];
                    }

                    list.Add(result.Spaghetti);
                }
            }
        }

        foreach (var spaghetti in _spaghettiByFile.GetValueOrDefault(f.Path) ?? [])
        {
            if (spaghetti.LookupPosition(token.GetStart(), f.Path) is { } node)
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>The forms of each program and function group (its main program <c>SAPLx</c>), with those of its includes.</summary>
    private Dictionary<string, Dictionary<string, string>> FormsByProgram()
    {
        if (_formsByProgram != null)
        {
            return _formsByProgram;
        }

        _formsByProgram = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (var (o, result) in _syntaxRuns)
        {
            if (o is not (Program or FunctionGroup))
            {
                continue;
            }

            var forms = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (node, _) in AllScopes(result.Spaghetti.GetTop(), []))
            {
                foreach (var form in node.GetData().Forms)
                {
                    if (_declarations.TryGetValue(Key(form.GetFilename(), form.GetToken(), form.GetName()), out var symbol))
                    {
                        forms.TryAdd(AbapSymbols.Upper(form.GetName()), symbol);
                    }
                }
            }

            _formsByProgram.TryAdd(AbapSymbols.Upper(ProgramName(o)), forms);
        }

        return _formsByProgram;
    }

    // ------------------------------------------------------------------ resolution
    private string ProgramSymbol(string name) => _programs.Contains(name) ? ObjectNamespace(name) : _symbols.External(AbapSymbols.Namespace(name));

    /// <summary>The parts of a relative name: <c>A</c>, <c>A=&gt;B</c>, <c>A-&gt;B</c>, <c>A-B-C</c> (<c>~</c> stays inside a part).</summary>
    private static List<NamePart>? SplitName(string text)
    {
        var parts = new List<NamePart>();
        var i = 0;
        var separator = "";
        while (i < text.Length)
        {
            var start = i;
            while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] is '_' or '/' or '~' or '!'))
            {
                i++;
            }

            if (i == start || parts.Count >= MaxDynamicParts)
            {
                return null;
            }

            parts.Add(new NamePart(separator, text[start..i], start));
            if (i == text.Length)
            {
                return parts;
            }

            separator = text.AsSpan(i).StartsWith("=>") ? "=>" : text.AsSpan(i).StartsWith("->") ? "->" : text[i] == '-' ? "-" : "";
            if (separator.Length == 0)
            {
                return null;
            }

            i += separator.Length;
        }

        return null; // ends with a separator
    }

    /// <summary>The parts of an absolute type name <c>\PROGRAM=P\CLASS=C\TYPE=T</c>: kind, name and offset of the name.</summary>
    private static List<(string Kind, string Name, int Offset)>? SplitAbsolute(string text)
    {
        var parts = new List<(string, string, int)>();
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] != '\\' || parts.Count >= MaxDynamicParts)
            {
                return null;
            }

            var eq = text.IndexOf('=', i);
            var next = text.IndexOf('\\', i + 1);
            if (next < 0)
            {
                next = text.Length;
            }

            if (eq < 0 || eq > next)
            {
                return null;
            }

            var name = text[(eq + 1)..next];
            if (!IsName(name))
            {
                return null;
            }

            parts.Add((text[(i + 1)..eq], name, eq + 1));
            i = next;
        }

        return parts.Count == 0 ? null : parts;
    }

    /// <summary>A class or interface: <c>ZCL_X</c>, <c>\CLASS=ZCL_X</c>, <c>\PROGRAM=P\CLASS=LCL</c>.</summary>
    private string? ResolveClass(FileState f, string text, out List<Hit> hits)
    {
        hits = [];
        if (text.StartsWith('\\'))
        {
            return Absolute(f, text, hits, out var last) && last is { Kind: Kind.Class or Kind.Interface } ? last.Value.Symbol : null;
        }

        if (!IsName(text) || text.Contains('~', StringComparison.Ordinal))
        {
            return null;
        }

        var symbol = ResolveOo(text, f.Path);
        hits.Add(new Hit(0, text.Length, symbol, Kind.Class));
        return symbol;
    }

    /// <summary>A type: local, of the program, of a class (<c>ZCL_X=&gt;TY</c>), of the dictionary or CDS, a class, components after <c>-</c>.</summary>
    private bool ResolveType(FileState f, AbstractToken at, string text, List<Hit> hits)
    {
        if (text.StartsWith('\\'))
        {
            return Absolute(f, text, hits, out _);
        }

        if (SplitName(text) is not { } parts || parts[0].Name.Contains('~', StringComparison.Ordinal))
        {
            return false;
        }

        var first = parts[0];
        if (parts.Count > 1 && parts[1].Separator == "=>")
        {
            var cls = ResolveOo(first.Name, f.Path);
            hits.Add(new Hit(0, first.Name.Length, cls, Kind.Class));
            return MemberHits(f, cls, parts[1].Name, parts[1].Offset, MemberKind.Type, hits, out var shape) && ComponentHits(parts, 2, shape, null, hits);
        }

        string symbol;
        Shape? typeShape = null;
        string? entity = null;
        var kind = Kind.Type;
        if (BuiltInTypes.Contains(first.Name))
        {
            return false;
        }

        if (ScopeAt(f, at)?.FindType(first.Name) is { } local)
        {
            if (!_declarations.TryGetValue(Key(local.GetFilename(), local.GetToken(), local.GetName()), out var declared))
            {
                return false; // a built-in type
            }

            symbol = declared;
            typeShape = ShapeOfIdentifier(local);
        }
        else if (ResolveOo(first.Name, f.Path) is var oo && OoBySymbol().ContainsKey(oo))
        {
            symbol = oo;
            kind = Kind.Class;
        }
        else if (IsProjectEntity(first.Name))
        {
            symbol = EntitySymbol(first.Name);
            typeShape = ShapeOf(DdicType(first.Name));
            entity = first.Name;
            kind = Kind.Struct;
        }
        else
        {
            symbol = _symbols.External(AbapSymbols.Type(first.Name));
            entity = first.Name;
        }

        hits.Add(new Hit(0, first.Name.Length, symbol, kind));
        return ComponentHits(parts, 1, typeShape, entity, hits);
    }

    /// <summary>A data object: a variable in scope, <c>ZCL_X=&gt;ATTR</c>, <c>(PROG)VAR</c>, components after <c>-</c>.</summary>
    private bool ResolveData(FileState f, AbstractToken at, string text, List<Hit> hits)
    {
        if (text.StartsWith('('))
        {
            // (PROG)VAR: a global of another program
            var close = text.IndexOf(')', StringComparison.Ordinal);
            if (close < 2 || text[1..close] is not { } program || !IsName(program) || SplitName(text[(close + 1)..]) is not [var v])
            {
                return false;
            }

            hits.Add(new Hit(1, program.Length, ProgramSymbol(program), Kind.Namespace));
            var global = _symbols.Global(AbapSymbols.Namespace(program), AbapSymbols.Term(v.Name));
            if (!_programs.Contains(program) || !_symbolStates.ContainsKey(global))
            {
                return false;
            }

            hits.Add(new Hit(close + 1, v.Name.Length, global, Kind.Variable));
            return true;
        }

        if (SplitName(text) is not { } parts || parts[0].Name.Contains('~', StringComparison.Ordinal))
        {
            return false;
        }

        var first = parts[0];
        if (parts.Count > 1 && parts[1].Separator == "=>")
        {
            var cls = ResolveOo(first.Name, f.Path);
            hits.Add(new Hit(0, first.Name.Length, cls, Kind.Class));
            return MemberHits(f, cls, parts[1].Name, parts[1].Offset, MemberKind.Attribute, hits, out var shape) && ComponentHits(parts, 2, shape, null, hits);
        }

        if (ScopeAt(f, at)?.FindVariable(first.Name) is not { } variable
            || !_declarations.TryGetValue(Key(variable.GetFilename(), variable.GetToken(), variable.GetName()), out var symbol))
        {
            return false;
        }

        hits.Add(new Hit(0, first.Name.Length, symbol, Kind.Variable));
        var start = 1;
        var current = ShapeOfIdentifier(variable);
        if (parts.Count > 1 && parts[1].Separator == "->" && ClassOf(current) is { } cls2)
        {
            if (!MemberHits(f, cls2, parts[1].Name, parts[1].Offset, MemberKind.Attribute, hits, out current))
            {
                return false;
            }

            start = 2;
        }

        return ComponentHits(parts, start, current, null, hits);
    }

    /// <summary><c>\TYPE=T</c>, <c>\CLASS=C</c>, <c>\INTERFACE=I</c>, <c>\PROGRAM=P\…</c>, <c>\CLASS=C\TYPE=T</c>, <c>\CLASS=C\METHOD=M</c> (best effort).</summary>
    private bool Absolute(FileState f, string text, List<Hit> hits, out Hit? last)
    {
        last = null;
        if (SplitAbsolute(text) is not { } parts)
        {
            return false;
        }

        string? program = null;
        string? owner = null;
        foreach (var (kind, name, offset) in parts)
        {
            Hit hit;
            switch (kind)
            {
                case "PROGRAM" or "FUNCTION-POOL" when owner == null && program == null:
                    program = kind == "FUNCTION-POOL" ? "SAPL" + name : name;
                    if (kind == "FUNCTION-POOL" && !_programs.Contains(program))
                    {
                        return false;
                    }

                    hit = new Hit(offset, name.Length, ProgramSymbol(program), Kind.Namespace);
                    break;
                case "CLASS" or "INTERFACE" when owner == null:
                    var symbol = program == null
                        ? (_symbolStates.ContainsKey(_symbols.Global(AbapSymbols.Type(name))) || _globalOo.Contains(name) ? _symbols.Global(AbapSymbols.Type(name)) : _symbols.External(AbapSymbols.Type(name)))
                        : _programs.Contains(program) ? _symbols.Global(AbapSymbols.Namespace(program), AbapSymbols.Type(name)) : null;
                    if (symbol == null || (!AbapSymbols.IsExternal(symbol) && !_symbolStates.ContainsKey(symbol)))
                    {
                        return false;
                    }

                    owner = symbol;
                    hit = new Hit(offset, name.Length, symbol, kind == "CLASS" ? Kind.Class : Kind.Interface);
                    break;
                case "TYPE" or "METHOD" or "DATA" when owner != null:
                    if (!MemberHits(f, owner, name, offset, kind == "TYPE" ? MemberKind.Type : kind == "METHOD" ? MemberKind.Method : MemberKind.Attribute, hits, out _))
                    {
                        return false;
                    }

                    last = hits[^1];
                    owner = null;
                    continue;

                case "TYPE" when program != null:
                {
                    var type = _symbols.Global(AbapSymbols.Namespace(program), AbapSymbols.Type(name));
                    if (!_programs.Contains(program) || !_symbolStates.ContainsKey(type))
                    {
                        return false;
                    }

                    hit = new Hit(offset, name.Length, type, Kind.Type);
                    owner = null;
                    break;
                }

                case "TYPE" when parts.Count == 1:
                    // a dictionary type (or CDS entity)
                    hit = new Hit(offset, name.Length, IsProjectEntity(name) ? EntitySymbol(name) : _symbols.External(AbapSymbols.Type(name)), Kind.Type);
                    break;

                default:
                    return false;
            }

            hits.Add(hit);
            last = hit;
        }

        return true;
    }

    /// <summary>The components after <paramref name="start"/> (each after <c>-</c>) of a structure, or of an entity outside the shapes.</summary>
    private bool ComponentHits(List<NamePart> parts, int start, Shape? shape, string? entity, List<Hit> hits)
    {
        for (var i = start; i < parts.Count; i++)
        {
            var part = parts[i];
            if (part.Separator != "-" || part.Name.Contains('~', StringComparison.Ordinal))
            {
                return false;
            }

            string? symbol;
            if (shape != null)
            {
                (symbol, shape) = Member(shape, part.Name, null);
            }
            else if (entity != null && i == start)
            {
                symbol = MemberSymbol(entity, part.Name);
            }
            else
            {
                return false;
            }

            if (symbol == null)
            {
                return false;
            }

            hits.Add(new Hit(part.Offset, part.Name.Length, symbol, Kind.Field));
            entity = null;
        }

        return true;
    }

    /// <summary>
    /// A member of a class or interface, looked up through its super classes: <c>METH</c>, or <c>ZIF_X~METH</c> of an implemented
    /// interface. A member of a class outside the sources is an external symbol; one that a class in the sources lacks is not linked.
    /// </summary>
    private bool MemberHits(FileState f, string cls, string name, int offset, MemberKind kind, List<Hit> hits, out Shape? shape)
    {
        shape = null;
        var tilde = name.IndexOf('~', StringComparison.Ordinal);
        if (tilde >= 0)
        {
            if (tilde == 0 || tilde == name.Length - 1 || name.IndexOf('~', tilde + 1) >= 0)
            {
                return false;
            }

            var intf = ResolveOo(name[..tilde], f.Path);
            hits.Add(new Hit(offset, tilde, intf, Kind.Interface));
            cls = intf;
            offset += tilde + 1;
            name = name[(tilde + 1)..];
        }

        if (!IsName(name))
        {
            return false;
        }

        var bySymbol = OoBySymbol();
        var current = cls;
        for (var depth = 0; depth < MaxSuperClassDepth; depth++)
        {
            if (AbapSymbols.IsExternal(current))
            {
                var (descriptor, externalKind) = kind switch
                {
                    MemberKind.Method => (AbapSymbols.Method(name), Kind.Method),
                    MemberKind.Type => (AbapSymbols.Type(name), Kind.Type),
                    _ => (AbapSymbols.Term(name), Kind.Field),
                };
                hits.Add(new Hit(offset, name.Length, AbapSymbols.Child(current, descriptor), externalKind));
                return true;
            }

            if (!bySymbol.TryGetValue(current, out var def))
            {
                return false;
            }

            string? symbol = null;
            var memberKind = Kind.Method;
            switch (kind)
            {
                case MemberKind.Method:
                    if (def.GetMethodDefinitions()?.GetByName(name) is { } m && !m.GetName().Contains('~', StringComparison.Ordinal))
                    {
                        symbol = AbapSymbols.Child(current, AbapSymbols.Method(name));
                    }
                    else if ((def.GetAliases() ?? []).Any(a => AbapSymbols.Upper(a.GetName()) == name))
                    {
                        symbol = AbapSymbols.Child(current, AbapSymbols.Term(name));
                    }

                    break;
                case MemberKind.Attribute:
                    if (def.GetAttributes()?.FindByName(name) is { } a)
                    {
                        symbol = AbapSymbols.Child(current, AbapSymbols.Term(name));
                        shape = ShapeOfIdentifier(a);
                        memberKind = a.GetMeta().Contains(IdentifierMeta.ReadOnly) && a.GetMeta().Contains(IdentifierMeta.Static) ? Kind.Constant : Kind.Field;
                    }

                    break;
                case MemberKind.Type:
                    if (def.GetTypeDefinitions()?.GetByName(name) is { } t)
                    {
                        symbol = AbapSymbols.Child(current, AbapSymbols.Type(name));
                        shape = ShapeOfIdentifier(t);
                        memberKind = Kind.Type;
                    }

                    break;
            }

            if (symbol != null)
            {
                if (!_symbolStates.ContainsKey(symbol))
                {
                    return false;
                }

                hits.Add(new Hit(offset, name.Length, symbol, memberKind));
                return true;
            }

            if (def.GetSuperClass() is not { Length: > 0 } super)
            {
                return false;
            }

            current = ResolveOo(super, def.GetFilename());
        }

        return false;
    }

    private Dictionary<string, IInterfaceDefinition> OoBySymbol() =>
        _ooBySymbol ??= _ooDefinitions.GroupBy(d => d.Symbol, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Def, StringComparer.Ordinal);

    /// <summary>The class or interface of an object reference.</summary>
    private string? ClassOf(Shape? shape)
    {
        if (shape is not TypeShape { Type: ObjectReferenceType o })
        {
            return null;
        }

        var id = o.GetIdentifier();
        return _declarations.TryGetValue(Key(id.GetFilename(), id.GetToken(), id.GetName()), out var symbol) && symbol.EndsWith('#')
            ? symbol
            : _files.ContainsKey(id.GetFilename()) ? null : _symbols.External(AbapSymbols.Type(o.GetIdentifierName()));
    }

    /// <summary>The shape of the name at the token: what the syntax check resolved there, or the declaration there.</summary>
    private Shape? ShapeAtToken(FileState f, AbstractToken token)
    {
        if (_resolvedAt.TryGetValue((f.Path, token.GetRow(), token.GetCol()), out var id))
        {
            return ShapeOfIdentifier(id);
        }

        return _typedDeclarations.TryGetValue(Key(f.Path, token, token.GetStr()), out var declared) ? ShapeOfIdentifier(declared) : null;
    }

    /// <summary>The token of an expression that is a single name (<c>x</c>, <c>&lt;fs&gt;</c>), through sources and chains.</summary>
    private static AbstractToken? SimpleHead(IExpressionOrTokenNode node)
    {
        for (var depth = 0; depth < 8; depth++)
        {
            if (node is not ExpressionNode e || e.GetChildren() is not [var only])
            {
                return null;
            }

            if (e.Get() is Ex.SourceField or Ex.SourceFieldSymbol or Ex.Field or Ex.FieldSymbol)
            {
                return only is TokenNode t ? t.GetFirstToken() : SimpleHead(only);
            }

            node = only;
        }

        return null;
    }

    private sealed partial class FileState
    {
        /// <summary>The statement that contains the token.</summary>
        public StatementNode? StatementAt(AbstractToken token)
        {
            var p = token.GetStart();
            return StatementsOnRow(p.GetRow()).FirstOrDefault(s => !p.IsBefore(s.GetStart()) && !s.GetEnd().IsBefore(p));
        }
    }
}
