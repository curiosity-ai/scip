using System.Text.RegularExpressions;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Objects;
using Ex = ScipSharp.Indexer.Abap.Statements.Expressions;
using Kind = ScipSharp.SymbolInformation.Types.Kind;
using St = ScipSharp.Indexer.Abap.Statements.Statements;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// The abapGit objects that are not code and the code that names them: messages (<c>.msag.xml</c>, <c>MESSAGE</c>, <c>RAISE … MESSAGE</c>,
/// T100 keys), screens and their flow logic (the dynpros of <c>.prog.xml</c> / <c>.fugr.xml</c>, <c>MODULE</c>, <c>CALL SCREEN</c>),
/// transactions (<c>.tran.xml</c>, <c>CALL TRANSACTION</c>), authorization objects and fields (<c>.suso.xml</c>, <c>.auth.xml</c>,
/// <c>AUTHORITY-CHECK</c>), transformations (<c>CALL TRANSFORMATION</c>) and the names one object's XML gives another (a data element's
/// domain, a table's check table, a transaction's program, an ICF node's handler, a BAdI implementation's class, …).
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    /// <summary>The object types whose names are ABAP types (<c>TYPE ztable</c>): their symbol is <c>NAME#</c>; every other object is <c>TYPE/NAME#</c>.</summary>
    private static readonly HashSet<string> TypeNamespaceObjects = new(StringComparer.Ordinal) { "TABL", "VIEW", "DTEL", "TTYP" };

    /// <summary>The objects of the sources declared as <c>TYPE/NAME#</c>, as <c>"TYPE NAME"</c>.</summary>
    private readonly HashSet<string> _typedObjects = new(StringComparer.Ordinal);

    /// <summary>The non-include programs an include is part of, through <c>INCLUDE</c> statements (also nested ones).</summary>
    private readonly Dictionary<string, List<string>> _mainsOfInclude = new(StringComparer.Ordinal);

    /// <summary>The message class a program declares with <c>MESSAGE-ID</c>, by program (a function group's is <c>SAPL…</c>).</summary>
    private readonly Dictionary<string, string> _programMessageClass = new(StringComparer.Ordinal);

    /// <summary>The message class of a global class (<c>MSG_ID</c> of its <c>.clas.xml</c>), by class.</summary>
    private readonly Dictionary<string, string> _classMessageClass = new(StringComparer.Ordinal);

    private static string TypedKey(string type, string name) => type + " " + AbapSymbols.Upper(name);

    /// <summary>An object of <paramref name="type"/> named <paramref name="name"/>: the declared one, or an external symbol.</summary>
    private string TypedObject(string type, string name) =>
        _typedObjects.Contains(TypedKey(type, name))
            ? ObjectSymbol(type, name)
            : _symbols.External(AbapSymbols.Namespace(type), AbapSymbols.Type(name));

    private string MessageSymbol(string messageClass, string number) =>
        AbapSymbols.Child(TypedObject("MSAG", messageClass), AbapSymbols.Term(number));

    private string ScreenSymbol(string program, string number) =>
        _symbols.Global(AbapSymbols.Namespace(program), AbapSymbols.Type(number));

    /// <summary>A module of the flow logic: a method of its program, told apart from a form of the same name.</summary>
    private string ModuleSymbol(string program, string name) =>
        _symbols.Global(
            AbapSymbols.Namespace(program),
            new SymbolDescriptor { Name = AbapSymbols.Upper(name), Disambiguator = "module", Suffix = SymbolDescriptor.Types.Suffix.Method });

    // ------------------------------------------------------------------ programs and their includes
    /// <summary>
    /// The program the code of <paramref name="f"/> runs in: a function group's <c>SAPL…</c>, a program, or the single program an include
    /// is part of. Null for an include that no program or several include, and for classes and interfaces.
    /// </summary>
    private string? MainProgram(FileState f) => f.Owner switch
    {
        FunctionGroup fg => AbapSymbols.Upper(ProgramName(fg)),
        Program p when p.IsInclude() => _mainsOfInclude.TryGetValue(AbapSymbols.Upper(p.GetName()), out var mains) && mains.Count == 1 ? mains[0] : null,
        Program p => AbapSymbols.Upper(p.GetName()),
        _ => null,
    };

    /// <summary>Reads the <c>INCLUDE</c> statements and the <c>MESSAGE-ID</c> of every program, before any statement is indexed.</summary>
    private void ScanPrograms(List<IObject> objects)
    {
        var includes = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal); // includer → included
        var roots = new HashSet<string>(StringComparer.Ordinal);
        var messageIds = new List<(FileState File, string Class)>();
        foreach (var o in objects.Where(o => o is Program or FunctionGroup))
        {
            var program = AbapSymbols.Upper(ProgramName(o));
            if (o is not Program { } p || !p.IsInclude())
            {
                roots.Add(program);
            }

            foreach (var file in ((ABAPObject)o).GetABAPFiles())
            {
                foreach (var s in file.GetStatements())
                {
                    if (s.Get() is St.Include && s.FindDirectExpression<Ex.IncludeName>()?.GetFirstToken() is { } it && IsName(it.GetStr()))
                    {
                        if (!includes.TryGetValue(program, out var set))
                        {
                            includes[program] = set = new HashSet<string>(StringComparer.Ordinal);
                        }

                        set.Add(AbapSymbols.Upper(it.GetStr()));
                    }
                    else if (s.Get() is St.Report or St.Program or St.FunctionPool
                        && s.FindFirstExpression<Ex.MessageClass>() is { } mc && _files.TryGetValue(file.GetFilename(), out var fs))
                    {
                        messageIds.Add((fs, AbapSymbols.Upper(mc.ConcatTokens())));
                    }
                }
            }
        }

        foreach (var root in roots.OrderBy(r => r, StringComparer.Ordinal))
        {
            var seen = new HashSet<string>(StringComparer.Ordinal) { root };
            var stack = new Stack<string>([root]);
            while (stack.Count > 0)
            {
                foreach (var included in includes.GetValueOrDefault(stack.Pop()) ?? [])
                {
                    if (seen.Add(included))
                    {
                        if (!_mainsOfInclude.TryGetValue(included, out var mains))
                        {
                            _mainsOfInclude[included] = mains = [];
                        }

                        mains.Add(root);
                        stack.Push(included);
                    }
                }
            }
        }

        // MESSAGE-ID is read once the includes are known: a program's TOP include may declare it
        foreach (var (file, messageClass) in messageIds)
        {
            if (MainProgram(file) is { } program)
            {
                _programMessageClass.TryAdd(program, messageClass);
            }
        }
    }

    // ------------------------------------------------------------------ declarations
    /// <summary>The messages of the message classes (<c>MSAG/ZMSG#001.</c>), the screens of programs and function groups, and the packages.</summary>
    private void DeclareObjectContents(List<IObject> objects)
    {
        foreach (var o in objects)
        {
            if (o.GetXMLFile() is not { } xml || !_files.TryGetValue(xml.GetFilename(), out var f))
            {
                continue;
            }

            switch (o)
            {
                case MessageClass msag:
                    DeclareMessages(msag, f);
                    break;
                case Program or FunctionGroup:
                    DeclareScreens(AbapSymbols.Upper(ProgramName(o)), f);
                    break;
                case Class:
                    if (f.ElementValues("MSG_ID").FirstOrDefault() is { Value: { Length: > 0 } id })
                    {
                        _classMessageClass[AbapSymbols.Upper(o.GetName())] = AbapSymbols.Upper(id);
                    }

                    break;
            }
        }
    }

    private void DeclareMessages(MessageClass msag, FileState f)
    {
        var name = AbapSymbols.Upper(msag.GetName());
        var numbers = f.ElementValues("MSGNR").ToList();
        foreach (var m in msag.GetMessages())
        {
            var number = m.GetNumber();
            var symbol = MessageSymbol(name, number);
            Info(symbol, $"{name} {number}", Kind.Message, f, m.GetMessage(), $"MESSAGE e{number}({name.ToLowerInvariant()})");
            if (numbers.FirstOrDefault(n => n.Value == number) is { Value: not null } at)
            {
                f.Add([at.Row, at.Col, at.Col + number.Length], symbol, SymbolRole.Definition);
            }
        }
    }

    /// <summary>The dynpros of a program's XML: each screen, the screen that follows it, and the modules its flow logic calls.</summary>
    private void DeclareScreens(string program, FileState f)
    {
        string? screen = null;
        foreach (var (row, col, tag, value) in f.Elements())
        {
            switch (tag)
            {
                case "SCREEN" when IsScreenNumber(value):
                    screen = value;
                    var symbol = ScreenSymbol(program, value);
                    Info(symbol, $"{program} {value}", Kind.Object, f, null, $"screen {value} of {program}", fence: "text");
                    f.Add([row, col, col + value.Length], symbol, SymbolRole.Definition);
                    break;
                case "DESCRIPT" when screen != null && _symbolStates.TryGetValue(ScreenSymbol(program, screen), out var state) && state.Info.Documentation.Count == 1:
                    state.Info.Documentation.Add(Unescape(value));
                    break;
                case "NEXTSCREEN" when IsScreenNumber(value) && value != screen && value != "0000":
                    f.Add([row, col, col + value.Length], ScreenSymbol(program, value), SymbolRole.UnspecifiedSymbolRole);
                    break;
                case "LINE" when screen != null:
                    // flow logic: "MODULE x." / "FIELD f MODULE x ON REQUEST." — up to a comment
                    var code = value.Split('"')[0];
                    if (code.TrimStart().StartsWith('*'))
                    {
                        break;
                    }

                    foreach (Match m in FlowLogicModule().Matches(code))
                    {
                        var g = m.Groups[1];
                        f.Add([row, col + g.Index, col + g.Index + g.Length], ModuleSymbol(program, g.Value), SymbolRole.UnspecifiedSymbolRole);
                    }

                    break;
            }
        }

        static bool IsScreenNumber(string value) => value.Length == 4 && value.All(char.IsAsciiDigit);
    }

    [GeneratedRegex(@"\bMODULE\s+([A-Za-z_/][\w/]*)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex FlowLogicModule();

    private static string Unescape(string xml) => System.Net.WebUtility.HtmlDecode(xml);

    // ------------------------------------------------------------------ statements
    /// <summary>The state of a <c>CONSTANTS BEGIN OF … END OF</c> while its members are read: a T100 key names a message.</summary>
    private sealed class T100Key
    {
        public KnownName? MessageClass { get; set; }

        public KnownName? Number { get; set; }
    }

    private T100Key? _t100;

    /// <summary>The names of messages, screens, modules, transactions, authorization objects and transformations in one statement.</summary>
    private void ObjectOccurrences(FileState f, StatementNode s, ref StatementNode? module)
    {
        switch (s.Get())
        {
            case St.Report or St.Program or St.FunctionPool:
                if (s.FindFirstExpression<Ex.MessageClass>() is { } mc && mc.GetChildren().Count == 1)
                {
                    AddName(f, mc.GetFirstToken(), TypedObject("MSAG", mc.GetFirstToken().GetStr()), Kind.Namespace);
                }

                break;
            case St.Message or St.Raise:
                foreach (var source in s.FindAllExpressionsRecursive<Ex.MessageSource>())
                {
                    MessageOccurrence(
                        f,
                        source.FindDirectExpression<Ex.MessageTypeAndNumber>(),
                        source.FindDirectExpression<Ex.MessageClass>(),
                        source.FindExpressionAfterToken("ID"),
                        source.FindDirectExpression<Ex.MessageNumber>() ?? source.FindExpressionAfterToken("NUMBER"));
                }

                if (s.Get() is St.Raise)
                {
                    MessageOccurrence(f, null, null, s.FindExpressionAfterToken("ID"), s.FindDirectExpression<Ex.MessageNumber>() ?? s.FindExpressionAfterToken("NUMBER"));
                }

                break;
            case St.ConstantBegin:
                _t100 = new T100Key();
                break;
            case St.Constant when _t100 != null:
                var member = s.FindDirectExpression<Ex.DefinitionName>()?.ConcatTokens().ToUpperInvariant();
                var value = s.FindDirectExpression<Ex.Value>()?.FindDirectExpression<Ex.Constant>();
                if (member == "MSGID")
                {
                    _t100.MessageClass = Known(f, value);
                }
                else if (member == "MSGNO")
                {
                    _t100.Number = Known(f, value);
                }

                break;
            case St.ConstantEnd:
                if (_t100 is { MessageClass: { } cls, Number: { } nr })
                {
                    EmitMessage(f, cls, nr);
                }

                _t100 = null;
                break;
            case St.Module:
                if (s.FindDirectExpression<Ex.FormName>()?.GetFirstToken() is { } mt && mt.GetStart() is not VirtualPosition && MainProgram(f) is { } program)
                {
                    var symbol = ModuleSymbol(program, mt.GetStr());
                    Info(symbol, AbapSymbols.Upper(mt.GetStr()), Kind.Function, f, null, f.Documentation(mt));
                    f.Add(FileState.RangeOf(mt), symbol, SymbolRole.Definition);
                    module = s;
                }

                break;
            case St.EndModule:
                if (module?.FindDirectExpression<Ex.FormName>()?.GetFirstToken() is { } start && MainProgram(f) is { } owner)
                {
                    var from = module.GetStart();
                    var to = s.GetEnd();
                    f.SetEnclosing(FileState.RangeOf(start), ModuleSymbol(owner, start.GetStr()), [from.GetRow() - 1, from.GetCol() - 1, to.GetRow() - 1, to.GetCol() - 1]);
                }

                module = null;
                break;
            case St.CallScreen or St.SetScreen or St.Leave:
                if (s.FindExpressionAfterToken("SCREEN") is { } screen && MainProgram(f) is { } screenProgram)
                {
                    ScreenOccurrence(f, screen, screenProgram);
                }

                if (s.Get() is St.Leave && Known(f, s.FindExpressionAfterToken("TRANSACTION")) is { } leaveTo)
                {
                    EmitName(f, leaveTo, TypedObject("TRAN", leaveTo.Text), Kind.Function);
                }

                break;
            case St.CallTransaction:
                if (Known(f, s.FindExpressionAfterToken("TRANSACTION")) is { } tcode)
                {
                    EmitName(f, tcode, TypedObject("TRAN", tcode.Text), Kind.Function);
                }

                break;
            case St.AuthorityCheck:
                if (Known(f, s.FindExpressionAfterToken("OBJECT")) is { } authObject)
                {
                    EmitName(f, authObject, TypedObject("SUSO", authObject.Text), Kind.Type);
                }

                var children = s.GetChildren();
                for (var i = 0; i + 1 < children.Count; i++)
                {
                    if (children[i] is TokenNode { } id && id.GetFirstToken().GetStr().Equals("ID", StringComparison.OrdinalIgnoreCase)
                        && Known(f, children[i + 1]) is { } field)
                    {
                        EmitName(f, field, TypedObject("AUTH", field.Text), Kind.Field);
                    }
                }

                break;
            case St.CallTransformation:
                if (s.FindDirectExpression<Ex.NamespaceSimpleName>()?.GetFirstToken() is { } xslt && IsName(xslt.GetStr()))
                {
                    AddName(f, xslt, TypedObject("XSLT", xslt.GetStr()), Kind.Function);
                }
                else if (Known(f, s.FindDirectExpression<Ex.Dynamic>()) is { } dynamicXslt)
                {
                    EmitName(f, dynamicXslt, TypedObject("XSLT", dynamicXslt.Text), Kind.Function);
                }

                break;
        }
    }

    /// <summary><c>e001(zmsg)</c>, <c>e001</c> with the program's or class's message class, or <c>ID … TYPE … NUMBER …</c>.</summary>
    private void MessageOccurrence(FileState f, ExpressionNode? typeAndNumberNode, ExpressionNode? messageClassNode, ExpressionNode? idNode, ExpressionNode? numberNode)
    {
        if (typeAndNumberNode?.GetFirstToken() is { } typeAndNumber && typeAndNumber.GetStart() is not VirtualPosition)
        {
            var explicitClass = messageClassNode is { } mc && mc.GetChildren().Count == 1 ? mc.GetFirstToken() : null;
            var messageClass = explicitClass != null ? AbapSymbols.Upper(explicitClass.GetStr()) : DefaultMessageClass(f);
            if (messageClass == null)
            {
                return;
            }

            if (explicitClass != null)
            {
                AddName(f, explicitClass, TypedObject("MSAG", messageClass), Kind.Namespace);
            }

            var start = typeAndNumber.GetStart();
            var number = typeAndNumber.GetStr()[1..];
            var symbol = MessageSymbol(messageClass, number);
            EnsureExternal(symbol, Kind.Message);
            f.Add([start.GetRow() - 1, start.GetCol(), start.GetCol() + number.Length], symbol, SymbolRole.UnspecifiedSymbolRole);
            return;
        }

        if (Known(f, idNode) is not { } id)
        {
            return;
        }

        if (numberNode is { } literal && literal.Get() is Ex.MessageNumber && literal.GetFirstToken() is { } token && token.GetStart() is not VirtualPosition)
        {
            EmitMessage(f, id, new KnownName(token.GetStr(), token, -1));
        }
        else if (Known(f, numberNode) is { } number)
        {
            EmitMessage(f, id, number);
        }
        else
        {
            EmitName(f, id, TypedObject("MSAG", id.Text), Kind.Namespace);
        }
    }

    private void EmitMessage(FileState f, KnownName messageClass, KnownName number)
    {
        EmitName(f, messageClass, TypedObject("MSAG", messageClass.Text), Kind.Namespace);
        var nr = number.Text.Trim();
        if (nr.Length is > 0 and <= 3 && nr.All(char.IsAsciiDigit))
        {
            EmitName(f, number, MessageSymbol(messageClass.Text, nr.PadLeft(3, '0')), Kind.Message);
        }
    }

    private string? DefaultMessageClass(FileState f) =>
        f.Owner is Class c
            ? _classMessageClass.GetValueOrDefault(AbapSymbols.Upper(c.GetName()))
            : MainProgram(f) is { } program ? _programMessageClass.GetValueOrDefault(program) : null;

    /// <summary><c>CALL SCREEN 100</c>, <c>SET SCREEN '0200'</c>, <c>LEAVE TO SCREEN lc_screen</c>: a screen of the program, never 0 (back).</summary>
    private void ScreenOccurrence(FileState f, ExpressionNode screen, string program)
    {
        var tokens = screen.GetAllTokens();
        if (tokens.Count == 1 && tokens[0] is { } t && t.GetStart() is not VirtualPosition && t.GetStr().All(char.IsAsciiDigit) && t.GetStr().Length <= 4)
        {
            var number = t.GetStr().PadLeft(4, '0');
            if (number != "0000")
            {
                f.Add(FileState.RangeOf(t), ScreenSymbol(program, number), SymbolRole.UnspecifiedSymbolRole);
            }

            return;
        }

        if (Known(f, screen) is { } known && known.Text.Length <= 4 && known.Text.All(char.IsAsciiDigit) && known.Text.PadLeft(4, '0') != "0000")
        {
            EmitName(f, known, ScreenSymbol(program, known.Text.PadLeft(4, '0')), Kind.Object);
        }
    }

    /// <summary>A reference to <paramref name="symbol"/> at a name known statically (inside the quotes of a literal, or at the identifier).</summary>
    private void EmitName(FileState f, KnownName name, string symbol, Kind kind) =>
        Emit(f, name, complete: true, [new Hit(0, name.Text.Length, symbol, kind)]);

    private void AddName(FileState f, AbstractToken token, string symbol, Kind kind)
    {
        if (token.GetStart() is VirtualPosition || !IsName(token.GetStr()))
        {
            return;
        }

        EnsureExternal(symbol, kind);
        f.Add(FileState.RangeOf(token), symbol, SymbolRole.UnspecifiedSymbolRole);
    }

    // ------------------------------------------------------------------ names in XML
    private enum XmlTarget
    {
        /// <summary>A table, view, structure, data element or table type (<c>NAME#</c>), or a CDS entity.</summary>
        Ddic,
        Class,
        Program,
        FunctionModule,
        Domain,
        SearchHelp,
        Parameter,
        MessageClass,
        AuthorizationField,
        BadiDefinition,
        EnhancementSpot,
    }

    /// <summary>The elements of an object's abapGit XML that name another object, by object type.</summary>
    private static readonly Dictionary<string, (string Tag, XmlTarget Target)[]> XmlLinks = new(StringComparer.Ordinal)
    {
        ["DTEL"] = [("DOMNAME", XmlTarget.Domain), ("SHLPNAME", XmlTarget.SearchHelp), ("MEMORYID", XmlTarget.Parameter)],
        ["DOMA"] = [("ENTITYTAB", XmlTarget.Ddic)],
        ["TABL"] = [("ROLLNAME", XmlTarget.Ddic), ("PRECFIELD", XmlTarget.Ddic), ("CHECKTABLE", XmlTarget.Ddic), ("SHLPNAME", XmlTarget.SearchHelp)],
        ["VIEW"] = [("ROLLNAME", XmlTarget.Ddic), ("TABNAME", XmlTarget.Ddic), ("CHECKTABLE", XmlTarget.Ddic)],
        ["TTYP"] = [("ROWTYPE", XmlTarget.Ddic)],
        ["ENQU"] = [("ROOTTAB", XmlTarget.Ddic), ("TABNAME", XmlTarget.Ddic)],
        ["SHLP"] = [("SELMETHOD", XmlTarget.Ddic), ("TEXTTAB", XmlTarget.Ddic), ("ROLLNAME", XmlTarget.Ddic), ("SELMEXIT", XmlTarget.FunctionModule)],
        ["AUTH"] = [("ROLLNAME", XmlTarget.Ddic), ("CHECKTABLE", XmlTarget.Ddic)],
        ["SUSO"] = [.. Enumerable.Range(1, 10).Select(i => ($"FIEL{i}", XmlTarget.AuthorizationField))],
        ["CLAS"] = [("MSG_ID", XmlTarget.MessageClass)],
        ["TRAN"] = [("PGMNA", XmlTarget.Program)],
        ["SICF"] = [("ICFHANDLER", XmlTarget.Class)],
        ["SXCI"] = [("IMP_CLASS", XmlTarget.Class), ("EXIT_NAME", XmlTarget.BadiDefinition)],
        ["ENHO"] = [("IMPL_CLASS", XmlTarget.Class), ("SPOT_NAME", XmlTarget.EnhancementSpot)],
        ["NROB"] = [("DOMLEN", XmlTarget.Domain)],
    };

    /// <summary>Adds a reference at every element of an object's XML that names another object.</summary>
    private void XmlOccurrences(List<IObject> objects)
    {
        foreach (var o in objects)
        {
            if (!XmlLinks.TryGetValue(o.GetType(), out var links) || o.GetXMLFile() is not { } xml || !_files.TryGetValue(xml.GetFilename(), out var f))
            {
                continue;
            }

            var own = _objectSymbolByXml.GetValueOrDefault(f.Path);
            var tags = links.ToDictionary(l => l.Tag, l => l.Target, StringComparer.Ordinal);
            foreach (var (row, col, tag, value) in f.Elements())
            {
                if (!tags.TryGetValue(tag, out var target) || !IsName(value))
                {
                    continue;
                }

                // a data element names its domain, often of the same name; a view lists itself among its tables
                var (symbol, kind) = XmlTargetSymbol(target, AbapSymbols.Upper(value));
                if (symbol == own)
                {
                    continue;
                }

                EnsureExternal(symbol, kind);
                f.Add([row, col, col + value.Length], symbol, SymbolRole.UnspecifiedSymbolRole);
            }
        }
    }

    private (string Symbol, Kind Kind) XmlTargetSymbol(XmlTarget target, string name) => target switch
    {
        XmlTarget.Ddic => (_ddicByName.GetValueOrDefault(name) ?? _symbols.External(AbapSymbols.Type(name)), Kind.Type),
        XmlTarget.Class => (_globalOo.Contains(name) ? _symbols.Global(AbapSymbols.Type(name)) : _symbols.External(AbapSymbols.Type(name)), Kind.Class),
        XmlTarget.Program => (_programs.Contains(name) ? ObjectNamespace(name) : _symbols.External(AbapSymbols.Namespace(name)), Kind.Namespace),
        XmlTarget.FunctionModule => (_functionModules.Contains(name) ? _symbols.Global(AbapSymbols.Method(name)) : _symbols.External(AbapSymbols.Method(name)), Kind.Function),
        XmlTarget.Domain => (TypedObject("DOMA", name), Kind.Type),
        XmlTarget.SearchHelp => (TypedObject("SHLP", name), Kind.Type),
        XmlTarget.Parameter => (TypedObject("PARA", name), Kind.Variable),
        XmlTarget.MessageClass => (TypedObject("MSAG", name), Kind.Namespace),
        XmlTarget.AuthorizationField => (TypedObject("AUTH", name), Kind.Field),
        XmlTarget.BadiDefinition => (TypedObject("SXSD", name), Kind.Interface),
        XmlTarget.EnhancementSpot => (TypedObject("ENHS", name), Kind.Interface),
        _ => throw new ArgumentOutOfRangeException(nameof(target)),
    };

    private sealed partial class FileState
    {
        /// <summary>Every element of the XML that holds a value on one line, <c>&lt;TAG&gt;value&lt;/TAG&gt;</c>: where the value starts, the tag and the value.</summary>
        public IEnumerable<(int Row, int Col, string Tag, string Value)> Elements()
        {
            for (var i = 0; i < Rows.Length; i++)
            {
                foreach (Match m in XmlElement().Matches(Rows[i]))
                {
                    yield return (i, m.Groups[2].Index, m.Groups[1].Value, m.Groups[2].Value);
                }
            }
        }

        /// <summary>The values of the elements named <paramref name="tag"/>.</summary>
        public IEnumerable<(int Row, int Col, string Value)> ElementValues(string tag) =>
            Elements().Where(e => e.Tag == tag).Select(e => (e.Row, e.Col, e.Value));
    }

    [GeneratedRegex(@"<([A-Z_][A-Z0-9_]*)>([^<\r\n]*)</\1>", RegexOptions.CultureInvariant)]
    private static partial Regex XmlElement();
}
