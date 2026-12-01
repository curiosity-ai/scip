namespace ScipSharp.Indexer.Ui5.Scripts;

/// <summary>How a member of a controller/module container is written.</summary>
internal enum MemberShape
{
    /// <summary>A class method (<c>onPress(): void {}</c>).</summary>
    ClassMethod,

    /// <summary>A class field (<c>onPress = () =&gt; {}</c>, <c>static metadata = {…}</c>).</summary>
    ClassField,

    /// <summary>An object-literal property assignment (<c>onPress: function () {}</c>) or shorthand property (<c>{ formatter }</c>).</summary>
    Property,

    /// <summary>An object-literal method (<c>onPress() {}</c>, <c>get x() {}</c>): no global symbol in the TypeScript indexer.</summary>
    ObjectMethod,
}

/// <summary>
/// A member of the module's main container. <see cref="Counter"/> is, for <see cref="MemberShape.Property"/> members with
/// an identifier name, the number of earlier object-literal properties of the same name in the file (the TypeScript
/// indexer names them <c>name&lt;counter&gt;:</c>); -1 otherwise.
/// </summary>
internal sealed record ScriptMember(string Name, int Start, int End, MemberShape Shape, bool IsFunction)
{
    public int Counter { get; set; } = -1;

    /// <summary>The property name as written (quotes included for string keys), which the TypeScript indexer uses.</summary>
    public string RawName { get; init; } = Name;
}

/// <summary>A member declared in a custom control's <c>metadata</c> (<c>properties</c>, <c>events</c>, <c>aggregations</c>, <c>associations</c>).</summary>
internal readonly record struct MetadataMember(string Section, string Name, int Start, int End, string Type, bool Multiple, bool Deprecated);

/// <summary>The <c>metadata</c> of a custom control/element class.</summary>
internal sealed record CustomMetadata(string DefaultAggregation, List<MetadataMember> Members);

/// <summary>
/// A light, linear structural reading of a JavaScript/TypeScript module on top of <see cref="JsLexer"/> — no parser. It
/// finds the module's main container (a top-level <c>class X</c>, the object literal of <c>X.extend("name", {…})</c>,
/// or the object returned from a <c>sap.ui.define</c> factory / exported by default) and its members, counts
/// object-literal properties the way the TypeScript indexer numbers them, maps imports and <c>sap.ui.define</c>
/// dependencies to module paths, and reads a custom control's <c>metadata</c>. Braces are classified (object
/// literal, block, class body, type, binding pattern) from the preceding token; nesting lives on an explicit stack.
/// </summary>
internal sealed class ScriptStructure
{
    private enum FrameKind
    {
        Object,
        Block,
        Class,
        Type,
        Pattern,
        Paren,
        Params,
        Bracket,
        PatternBracket,
    }

    private sealed class Frame(FrameKind kind, int open)
    {
        public FrameKind Kind { get; } = kind;

        public int Open { get; } = open;

        public int Ternary { get; set; }

        public bool CaseLabel { get; set; }

        /// <summary>Index into the property list when the frame was opened (arrow parameter patterns retract later ones).</summary>
        public int PropertyMark { get; set; }

        /// <summary>Container candidate id (-1: not a candidate).</summary>
        public int Candidate { get; set; } = -1;

        /// <summary>For a paren: the <c>extend("name"</c> call it belongs to.</summary>
        public bool IsExtendCall { get; set; }
    }

    private sealed record Container(string Kind, int Depth, string? Name, int NameStart, int NameEnd, string? Base)
    {
        public List<ScriptMember> Members { get; } = [];
    }

    private static readonly HashSet<string> ClassModifiers = new(StringComparer.Ordinal)
    {
        "public", "private", "protected", "static", "readonly", "async", "override", "abstract", "declare", "accessor",
    };

    private static readonly HashSet<string> ObjectAfterKeywords = new(StringComparer.Ordinal)
    {
        "return", "yield", "await", "throw", "typeof", "in", "of", "case", "new", "delete", "instanceof",
    };

    private readonly string _text;
    private readonly bool _isTypeScript;
    private readonly List<JsToken> _t;
    private readonly int[] _match;
    private readonly List<(string Name, ScriptMember? Member, bool Valid)> _properties = [];
    private readonly List<Container> _containers = [];

    /// <summary>Container id → token of the <c>{</c> of its <c>static metadata = {…}</c>.</summary>
    private readonly Dictionary<int, int> _metadataBraces = [];

    private ScriptStructure(string text, bool isTypeScript)
    {
        _text = text;
        _isTypeScript = isTypeScript;
        _t = JsLexer.Tokenize(text);
        _match = MatchBrackets(_t, text);
        Scan();
        ReadDefine();
        Choose();
    }

    /// <summary>Name of the main top-level class (<c>export default class Main extends Controller</c>), if that is the container.</summary>
    public string? ClassName { get; private set; }

    public (int Start, int End)? ClassNameRange { get; private set; }

    /// <summary>The <c>"name"</c> of <c>X.extend("name", {…})</c> when that object is the container, with its range (inside the quotes).</summary>
    public string? ExtendName { get; private set; }

    public (int Start, int End)? ExtendNameRange { get; private set; }

    /// <summary>The base class expression (<c>Controller</c>, <c>sap.ui.core.Control</c>) of the container class or extend call.</summary>
    public string? BaseExpression { get; private set; }

    public List<ScriptMember> Members { get; private set; } = [];

    /// <summary>Local identifier → module path, from ES imports and <c>sap.ui.define</c>/<c>sap.ui.require</c> dependency lists.</summary>
    public Dictionary<string, string> Imports { get; } = new(StringComparer.Ordinal);

    public CustomMetadata? Metadata { get; private set; }

    public static ScriptStructure Analyze(string text, bool isTypeScript) => new(text, isTypeScript);

    /// <summary>The base class as a dotted UI5 name, resolving an imported identifier through <see cref="Imports"/>.</summary>
    public string? BaseClassName()
    {
        if (BaseExpression is not { Length: > 0 } b)
        {
            return null;
        }

        var dot = b.IndexOf('.', StringComparison.Ordinal);
        var head = dot < 0 ? b : b[..dot];
        if (Imports.TryGetValue(head, out var module))
        {
            return (module.Replace('/', '.') + (dot < 0 ? "" : b[dot..])).Trim('.');
        }

        return dot < 0 ? null : b;
    }

    private string Text(int k) => _text[_t[k].Start.._t[k].End];

    private string Text(JsToken t) => _text[t.Start..t.End];

    private bool Is(int k, string s) => k >= 0 && k < _t.Count && _t[k].End - _t[k].Start == s.Length && string.CompareOrdinal(_text, _t[k].Start, s, 0, s.Length) == 0
        && _t[k].Kind is TokenKind.Punctuator or TokenKind.Identifier;

    private bool IsKind(int k, TokenKind kind) => k >= 0 && k < _t.Count && _t[k].Kind == kind;

    private string StringValue(int k)
    {
        var s = Text(k);
        return s.Length >= 2 ? s[1..^1] : "";
    }

    private static int[] MatchBrackets(List<JsToken> tokens, string text)
    {
        var match = new int[tokens.Count];
        Array.Fill(match, -1);
        var stack = new Stack<int>();
        for (var k = 0; k < tokens.Count; k++)
        {
            if (tokens[k].Kind != TokenKind.Punctuator || tokens[k].End - tokens[k].Start != 1)
            {
                continue;
            }

            var c = text[tokens[k].Start];
            if (c is '{' or '(' or '[')
            {
                stack.Push(k);
            }
            else if (c is '}' or ')' or ']')
            {
                // Unbalanced input: pop to the matching kind (or nothing).
                var open = c == '}' ? '{' : c == ')' ? '(' : '[';
                while (stack.Count > 0)
                {
                    var o = stack.Pop();
                    if (text[tokens[o].Start] == open)
                    {
                        match[o] = k;
                        match[k] = o;
                        break;
                    }
                }
            }
        }

        return match;
    }

    /// <summary>Skips one bracketed group starting at <paramref name="k"/> (or one token).</summary>
    private int Skip(int k) => _match[k] > k ? _match[k] + 1 : k + 1;

    private void Scan()
    {
        var frames = new List<Frame> { new(FrameKind.Block, -1) }; // the root frame is never popped
        var pendingClass = false;
        var pendingClassTopLevel = false;
        var classNameToken = -1;
        var classBaseStart = -1;
        var classBaseEnd = -1;
        var pendingTypeBrace = false;
        var prevColonTernary = false;
        var prevColonCase = false;
        for (var k = 0; k < _t.Count; k++)
        {
            var tok = _t[k];
            Frame? top = frames[^1];

            if (top is { Kind: FrameKind.Object } && (k == top.Open + 1 || Is(k - 1, ",")))
            {
                ObjectMember(k, top);
            }
            else if (top is { Kind: FrameKind.Class } && ClassMemberStart(k, top))
            {
                ClassMember(k, top);
            }

            if (tok.Kind == TokenKind.Identifier)
            {
                var word = Text(tok);
                var afterDot = Is(k - 1, ".") || Is(k - 1, "?.");
                if (!afterDot && word == "class" && !Is(k + 1, ":") && !Is(k + 1, "("))
                {
                    pendingClass = true;
                    pendingClassTopLevel = frames.Count == 1;
                    classNameToken = IsKind(k + 1, TokenKind.Identifier) && !Is(k + 1, "extends") && !Is(k + 1, "implements") ? k + 1 : -1;
                    classBaseStart = classBaseEnd = -1;
                }
                else if (pendingClass && word == "extends")
                {
                    classBaseStart = k + 1;
                    var j = k + 1;
                    while (j + 1 < _t.Count && IsKind(j, TokenKind.Identifier) && Is(j + 1, ".") && IsKind(j + 2, TokenKind.Identifier))
                    {
                        j += 2;
                    }

                    classBaseEnd = IsKind(j, TokenKind.Identifier) ? j : -1;
                }
                else if (!afterDot && _isTypeScript && word is "interface" or "enum" && IsKind(k + 1, TokenKind.Identifier) && !Is(k + 1, "extends"))
                {
                    pendingTypeBrace = true;
                }
                else if (!afterDot && _isTypeScript && word == "type" && IsKind(k + 1, TokenKind.Identifier) && (Is(k + 2, "=") || Is(k + 2, "<")))
                {
                    pendingTypeBrace = true;
                }
                else if (!afterDot && word is "case" || (word == "default" && !Is(k - 1, "export")))
                {
                    if (top is not null)
                    {
                        top.CaseLabel = true;
                    }
                }

                continue;
            }

            if (tok.Kind != TokenKind.Punctuator)
            {
                continue;
            }

            var p = Text(tok);
            switch (p)
            {
                case "?":
                    if (top is not null)
                    {
                        top.Ternary++;
                    }

                    break;
                case ":":
                    prevColonTernary = top is { Ternary: > 0 };
                    prevColonCase = top is { CaseLabel: true };
                    if (top is not null)
                    {
                        if (top.Ternary > 0)
                        {
                            top.Ternary--;
                        }

                        top.CaseLabel = false;
                    }

                    break;
                case ";":
                    pendingTypeBrace = false;
                    break;
                case "{":
                {
                    FrameKind kind;
                    if (pendingClass)
                    {
                        kind = FrameKind.Class;
                    }
                    else if (pendingTypeBrace)
                    {
                        kind = FrameKind.Type;
                        pendingTypeBrace = false;
                    }
                    else
                    {
                        kind = Classify(k, top, prevColonTernary, prevColonCase);
                    }

                    var frame = new Frame(kind, k) { PropertyMark = _properties.Count };
                    if (kind == FrameKind.Class)
                    {
                        pendingClass = false;
                        if (pendingClassTopLevel && classNameToken >= 0)
                        {
                            var name = _t[classNameToken];
                            var baseText = classBaseStart >= 0 && classBaseEnd >= classBaseStart ? _text[_t[classBaseStart].Start.._t[classBaseEnd].End] : null;
                            frame.Candidate = AddContainer(new Container("class", 0, Text(name), name.Start, name.End, baseText));
                        }
                    }
                    else if (kind == FrameKind.Object)
                    {
                        frame.Candidate = ObjectCandidate(k, frames);
                    }

                    frames.Add(frame);
                    break;
                }

                case "(":
                {
                    var kind = IsParams(k, top) ? FrameKind.Params : FrameKind.Paren;
                    var frame = new Frame(kind, k) { PropertyMark = _properties.Count };
                    frame.IsExtendCall = Is(k - 1, "extend") && Is(k - 2, ".") && IsKind(k + 1, TokenKind.String) && Is(k + 2, ",");
                    frames.Add(frame);
                    break;
                }

                case "[":
                    frames.Add(new Frame(Is(k - 1, "const") || Is(k - 1, "let") || Is(k - 1, "var") || top is { Kind: FrameKind.Pattern or FrameKind.PatternBracket or FrameKind.Params } ? FrameKind.PatternBracket : FrameKind.Bracket, k));
                    break;
                case "}" or ")" or "]":
                {
                    var open = p == "}" ? "{" : p == ")" ? "(" : "[";
                    while (frames.Count > 1)
                    {
                        var f = frames[^1];
                        frames.RemoveAt(frames.Count - 1);
                        if (Text(f.Open) == open)
                        {
                            if (f.Kind == FrameKind.Paren && Is(k + 1, "=>"))
                            {
                                // `({ a, b }) =>`: the braces were a parameter pattern, not object literals.
                                for (var i = f.PropertyMark; i < _properties.Count; i++)
                                {
                                    _properties[i] = _properties[i] with { Valid = false };
                                }
                            }

                            break;
                        }
                    }

                    break;
                }
            }

            if (p != ":")
            {
                prevColonTernary = false;
                prevColonCase = false;
            }
        }
    }

    private int AddContainer(Container c)
    {
        _containers.Add(c);
        return _containers.Count - 1;
    }

    /// <summary>Object literals that can be a module's main container: <c>extend("name", {…})</c>, <c>return {…}</c>, <c>export default {…}</c>.</summary>
    private int ObjectCandidate(int k, List<Frame> frames)
    {
        if (Is(k - 1, ",") && frames.Count > 0 && frames[^1] is { Kind: FrameKind.Paren, IsExtendCall: true } call && call.Open == k - 3)
        {
            var nameToken = k - 2;
            var receiverEnd = call.Open - 3; // the token before `.extend(`
            var receiverStart = receiverEnd;
            while (receiverStart - 2 >= 0 && Is(receiverStart - 1, ".") && IsKind(receiverStart - 2, TokenKind.Identifier))
            {
                receiverStart -= 2;
            }

            var receiver = IsKind(receiverEnd, TokenKind.Identifier) ? _text[_t[receiverStart].Start.._t[receiverEnd].End] : null;
            return AddContainer(new Container("extend", frames.Count, StringValue(nameToken), _t[nameToken].Start + 1, _t[nameToken].End - 1, receiver));
        }

        if (Is(k - 1, "return") || (Is(k - 1, "default") && Is(k - 2, "export")) || (Is(k - 1, "=") && Is(k - 2, "exports") && Is(k - 3, ".") && Is(k - 4, "module")))
        {
            return AddContainer(new Container("object", frames.Count, null, -1, -1, null));
        }

        return -1;
    }

    private bool IsParams(int k, Frame? top)
    {
        if (Is(k - 1, "function") || Is(k - 1, "catch") || (IsKind(k - 1, TokenKind.Identifier) && (Is(k - 2, "function") || Is(k - 2, "*"))))
        {
            return true;
        }

        // Method parameters: `name(` at a member start of an object literal or class body.
        if (top is { Kind: FrameKind.Object or FrameKind.Class } && IsKind(k - 1, TokenKind.Identifier))
        {
            var j = k - 1;
            while (j - 1 > top.Open && IsKind(j - 1, TokenKind.Identifier) && (ClassModifiers.Contains(Text(j - 1)) || Text(j - 1) is "get" or "set"))
            {
                j--;
            }

            if (Is(j - 1, "*"))
            {
                j--;
            }

            return j - 1 == top.Open || Is(j - 1, ",") || Is(j - 1, ";") || Is(j - 1, "}") || _t[j].NewLineBefore;
        }

        return false;
    }

    private FrameKind Classify(int k, Frame? top, bool prevColonTernary, bool prevColonCase)
    {
        if (top is { Kind: FrameKind.Type })
        {
            return FrameKind.Type;
        }

        if (top is { Kind: FrameKind.Pattern or FrameKind.PatternBracket })
        {
            return Is(k - 1, "=") ? FrameKind.Object : FrameKind.Pattern;
        }

        if (k == 0)
        {
            return FrameKind.Block;
        }

        var prev = _t[k - 1];
        var s = Text(prev);
        switch (prev.Kind)
        {
            case TokenKind.Punctuator:
                switch (s)
                {
                    case "=>" or ")" or "}" or ";" or "{":
                        return FrameKind.Block;
                    case ":":
                        if (top is { Kind: FrameKind.Object } || prevColonTernary)
                        {
                            return FrameKind.Object;
                        }

                        if (prevColonCase)
                        {
                            return FrameKind.Block;
                        }

                        return top is { Kind: FrameKind.Class } || _isTypeScript ? FrameKind.Type : FrameKind.Object;
                    case "(" or ",":
                        return top is { Kind: FrameKind.Params or FrameKind.PatternBracket } ? FrameKind.Pattern : FrameKind.Object;
                    case "|" or "&" or "<":
                        return _isTypeScript ? FrameKind.Type : FrameKind.Object;
                    default:
                        return FrameKind.Object;
                }

            case TokenKind.Identifier:
                if (ObjectAfterKeywords.Contains(s))
                {
                    return FrameKind.Object;
                }

                return s switch
                {
                    "default" when Is(k - 2, "export") => FrameKind.Object,
                    "const" or "let" or "var" or "import" or "export" => FrameKind.Pattern,
                    _ => FrameKind.Block,
                };
            case TokenKind.TemplateHead:
                return FrameKind.Object;
            default:
                return FrameKind.Block;
        }
    }

    /// <summary>A member of an object literal starting at token <paramref name="k"/>.</summary>
    private void ObjectMember(int k, Frame frame)
    {
        if (Is(k, "..."))
        {
            return;
        }

        var j = k;
        var method = false;
        if (Is(j, "*"))
        {
            method = true;
            j++;
        }
        else if (IsKind(j, TokenKind.Identifier) && Text(j) is "get" or "set" or "async" && j + 1 < _t.Count
            && _t[j + 1].Kind is TokenKind.Identifier or TokenKind.String or TokenKind.Number or TokenKind.PrivateName)
        {
            method = true;
            j++;
            if (Is(j, "*"))
            {
                j++;
            }
        }

        if (j >= _t.Count || _t[j].Kind is not (TokenKind.Identifier or TokenKind.String or TokenKind.Number))
        {
            return;
        }

        var nameTok = _t[j];
        var name = Text(nameTok);
        var isIdent = nameTok.Kind == TokenKind.Identifier;
        ScriptMember? member = null;
        if (method || Is(j + 1, "(") || Is(j + 1, "<"))
        {
            member = new ScriptMember(Unquote(name, nameTok), nameTok.Start, nameTok.End, MemberShape.ObjectMethod, true);
        }
        else if (Is(j + 1, ":"))
        {
            // The range of a string key includes its quotes, as in the TypeScript indexer.
            member = new ScriptMember(Unquote(name, nameTok), nameTok.Start, nameTok.End, MemberShape.Property, IsFunctionValue(j + 2)) { RawName = name };
            _properties.Add((name, member, true));
        }
        else if (isIdent && (Is(j + 1, ",") || Is(j + 1, "}") || Is(j + 1, "=")))
        {
            member = new ScriptMember(name, nameTok.Start, nameTok.End, MemberShape.Property, false);
            _properties.Add((name, member, true));
        }

        if (member is not null && frame.Candidate >= 0)
        {
            _containers[frame.Candidate].Members.Add(member);
        }
    }

    private static string Unquote(string name, JsToken tok) => tok.Kind == TokenKind.String && name.Length >= 2 ? name[1..^1] : name;

    /// <summary>Whether a value starting at <paramref name="k"/> is a function (<c>function</c>, <c>async</c>, arrow).</summary>
    private bool IsFunctionValue(int k)
    {
        if (Is(k, "function") || Is(k, "async"))
        {
            return true;
        }

        if (Is(k, "("))
        {
            var close = _match[k];
            return close > k && (Is(close + 1, "=>") || Is(close + 1, ":"));
        }

        return IsKind(k, TokenKind.Identifier) && Is(k + 1, "=>");
    }

    private bool ClassMemberStart(int k, Frame frame)
    {
        if (_t[k].Kind is not (TokenKind.Identifier or TokenKind.String or TokenKind.PrivateName or TokenKind.Number) && !Is(k, "*"))
        {
            return false;
        }

        if (k == frame.Open + 1)
        {
            return true;
        }

        var prev = _t[k - 1];
        if (prev.Kind == TokenKind.Punctuator)
        {
            var s = Text(prev);
            if (s is ";" or "}")
            {
                return true;
            }

            return _t[k].NewLineBefore && s is ")" or "]";
        }

        // Modifiers are handled when the member starts at the first of them.
        if (prev.Kind == TokenKind.Identifier && ClassModifiers.Contains(Text(prev)))
        {
            return false;
        }

        return _t[k].NewLineBefore;
    }

    private void ClassMember(int k, Frame frame)
    {
        var j = k;
        while (j + 1 < _t.Count && IsKind(j, TokenKind.Identifier) && ClassModifiers.Contains(Text(j))
            && _t[j + 1].Kind is TokenKind.Identifier or TokenKind.String or TokenKind.PrivateName or TokenKind.Number || (j + 1 < _t.Count && Is(j + 1, "*") && Is(j, "async")))
        {
            j++;
        }

        if (Is(j, "*"))
        {
            j++;
        }

        if (IsKind(j, TokenKind.Identifier) && Text(j) is "get" or "set" && j + 1 < _t.Count && _t[j + 1].Kind is TokenKind.Identifier or TokenKind.String or TokenKind.PrivateName)
        {
            return; // accessor
        }

        if (j >= _t.Count || _t[j].Kind is not (TokenKind.Identifier or TokenKind.String or TokenKind.Number) || Text(j) == "constructor")
        {
            return;
        }

        var nameTok = _t[j];
        var next = j + 1;
        if (Is(next, "?") || Is(next, "!"))
        {
            next++;
        }

        ScriptMember member;
        if (Is(next, "(") || Is(next, "<"))
        {
            member = new ScriptMember(Unquote(Text(j), nameTok), nameTok.Start, nameTok.End, MemberShape.ClassMethod, true);
        }
        else if (Is(next, "=") || Is(next, ":") || Is(next, ";") || Is(next, "}") || (next < _t.Count && _t[next].NewLineBefore))
        {
            var isFunction = false;
            var metadataBrace = -1;
            // Find the initializer: skip a type annotation up to `=` at this level.
            var m = next;
            for (var steps = 0; m < _t.Count && steps < 400 && !Is(m, ";") && !Is(m, "}"); steps++)
            {
                if (Is(m, "="))
                {
                    isFunction = IsFunctionValue(m + 1);
                    if (Is(m + 1, "{"))
                    {
                        metadataBrace = m + 1;
                    }

                    break;
                }

                if (m > next && _t[m].NewLineBefore && !Is(m - 1, ":") && !Is(m - 1, "|") && !Is(m - 1, "&") && !Is(m - 1, "<") && !Is(m - 1, ","))
                {
                    break;
                }

                m = Is(m, "{") || Is(m, "(") || Is(m, "[") ? Skip(m) : m + 1;
            }

            member = new ScriptMember(Unquote(Text(j), nameTok), nameTok.Start, nameTok.End, MemberShape.ClassField, isFunction);
            if (member.Name == "metadata" && metadataBrace >= 0 && frame.Candidate >= 0 && IsStaticMember(k, j))
            {
                _metadataBraces[frame.Candidate] = metadataBrace;
            }
        }
        else
        {
            return;
        }

        if (frame.Candidate >= 0)
        {
            _containers[frame.Candidate].Members.Add(member);
        }
    }

    private bool IsStaticMember(int from, int nameToken)
    {
        for (var i = from; i < nameToken; i++)
        {
            if (Is(i, "static"))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Maps the factory parameters of <c>sap.ui.define([deps], function (A, B) {…})</c> and ES default imports to module paths.</summary>
    private void ReadDefine()
    {
        for (var k = 0; k + 6 < _t.Count; k++)
        {
            if (Is(k, "import") && !Is(k - 1, ".") && IsKind(k + 1, TokenKind.Identifier) && !Is(k + 1, "type"))
            {
                // import X from "m"; import X, { … } from "m"; import X = require("m")
                var local = Text(k + 1);
                var j = k + 2;
                if (Is(j, ","))
                {
                    j = Skip(j + 1);
                }

                if (Is(j, "from") && IsKind(j + 1, TokenKind.String))
                {
                    Imports[local] = StringValue(j + 1);
                }
                else if (Is(j, "=") && Is(j + 1, "require") && Is(j + 2, "(") && IsKind(j + 3, TokenKind.String))
                {
                    Imports[local] = StringValue(j + 3);
                }

                continue;
            }

            if (!(Is(k, "sap") && Is(k + 1, ".") && Is(k + 2, "ui") && Is(k + 3, ".") && (Is(k + 4, "define") || Is(k + 4, "require")) && Is(k + 5, "(")))
            {
                continue;
            }

            var i = k + 6;
            if (IsKind(i, TokenKind.String) && Is(i + 1, ","))
            {
                i += 2;
            }

            if (!Is(i, "[") || _match[i] < 0)
            {
                continue;
            }

            var deps = new List<string>();
            for (var d = i + 1; d < _match[i]; d++)
            {
                if (IsKind(d, TokenKind.String))
                {
                    deps.Add(StringValue(d));
                }
            }

            i = _match[i] + 1;
            if (!Is(i, ","))
            {
                continue;
            }

            i++;
            if (Is(i, "async"))
            {
                i++;
            }

            if (Is(i, "function"))
            {
                i++;
                if (IsKind(i, TokenKind.Identifier))
                {
                    i++;
                }
            }

            if (!Is(i, "(") || _match[i] < 0)
            {
                continue;
            }

            var index = 0;
            for (var p = i + 1; p < _match[i] && index < deps.Count; p++)
            {
                if (IsKind(p, TokenKind.Identifier) && (Is(p + 1, ",") || p + 1 == _match[i] || Is(p + 1, ":")))
                {
                    Imports.TryAdd(Text(p), deps[index]);
                    index++;
                }
            }
        }
    }

    /// <summary>Picks the main container: a top-level class, else the extend object (named like nothing in particular: the first), else the shallowest returned/exported object.</summary>
    private void Choose()
    {
        // Counters of object-literal properties, in source order, among valid (non-pattern) ones.
        var counters = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (name, member, valid) in _properties)
        {
            if (!valid || name.Length == 0)
            {
                continue;
            }

            counters.TryGetValue(name, out var c);
            counters[name] = c + 1;
            if (member is not null)
            {
                member.Counter = c;
            }
        }

        var index = _containers.FindIndex(c => c.Kind == "class");
        if (index < 0)
        {
            index = _containers.FindIndex(c => c.Kind == "extend");
        }

        if (index < 0)
        {
            var best = -1;
            for (var i = 0; i < _containers.Count; i++)
            {
                if (_containers[i].Kind == "object" && (best < 0 || _containers[i].Depth < _containers[best].Depth))
                {
                    best = i;
                }
            }

            index = best;
        }

        if (index < 0)
        {
            return;
        }

        var chosen = _containers[index];
        Members = chosen.Members;
        BaseExpression = chosen.Base;
        if (chosen.Kind == "class")
        {
            ClassName = chosen.Name;
            ClassNameRange = (chosen.NameStart, chosen.NameEnd);
        }
        else if (chosen.Kind == "extend")
        {
            ExtendName = chosen.Name;
            ExtendNameRange = (chosen.NameStart, chosen.NameEnd);
        }

        var metadataBrace = _metadataBraces.GetValueOrDefault(index, -1);
        if (metadataBrace < 0 && chosen.Kind != "class")
        {
            // `metadata: {` property of the object container.
            foreach (var m in chosen.Members)
            {
                if (m.Name == "metadata" && m.Shape == MemberShape.Property)
                {
                    var k = TokenAt(m.Start);
                    if (k >= 0 && Is(k + 1, ":") && Is(k + 2, "{"))
                    {
                        metadataBrace = k + 2;
                    }

                    break;
                }
            }
        }

        if (metadataBrace >= 0)
        {
            Metadata = ReadMetadata(metadataBrace);
        }
    }

    private int TokenAt(int offset)
    {
        int lo = 0, hi = _t.Count - 1;
        while (lo <= hi)
        {
            var mid = (lo + hi) / 2;
            if (_t[mid].Start == offset)
            {
                return mid;
            }

            if (_t[mid].Start < offset)
            {
                lo = mid + 1;
            }
            else
            {
                hi = mid - 1;
            }
        }

        return -1;
    }

    /// <summary>The members of an object literal at <paramref name="open"/>: key token, value start token.</summary>
    private IEnumerable<(int Key, int Value)> ObjectEntries(int open)
    {
        var close = _match[open];
        if (close < 0)
        {
            yield break;
        }

        var k = open + 1;
        while (k < close)
        {
            if (Is(k, ","))
            {
                k++;
                continue;
            }

            var key = k;
            if (_t[k].Kind is TokenKind.Identifier or TokenKind.String && Is(k + 1, ":"))
            {
                yield return (key, k + 2);
                k += 2;
            }

            // Skip the value (or garbage) to the next comma at this level.
            while (k < close && !Is(k, ","))
            {
                k = Skip(k);
            }
        }
    }

    private string KeyName(int k) => _t[k].Kind == TokenKind.String ? StringValue(k) : Text(k);

    private CustomMetadata ReadMetadata(int open)
    {
        var defaultAggregation = "";
        var members = new List<MetadataMember>();
        foreach (var (key, value) in ObjectEntries(open))
        {
            var section = KeyName(key);
            if (section == "defaultAggregation" && IsKind(value, TokenKind.String))
            {
                defaultAggregation = StringValue(value);
                continue;
            }

            if (section is not ("properties" or "events" or "aggregations" or "associations") || !Is(value, "{"))
            {
                continue;
            }

            foreach (var (memberKey, memberValue) in ObjectEntries(value))
            {
                var name = KeyName(memberKey);
                if (name.Length == 0)
                {
                    continue;
                }

                var type = section switch
                {
                    "properties" => "string",
                    "aggregations" => "sap.ui.core.Control",
                    "associations" => "sap.ui.core.Control",
                    _ => "",
                };
                var multiple = section == "aggregations";
                var deprecated = false;
                if (IsKind(memberValue, TokenKind.String))
                {
                    type = StringValue(memberValue);
                }
                else if (Is(memberValue, "{"))
                {
                    foreach (var (settingKey, settingValue) in ObjectEntries(memberValue))
                    {
                        switch (KeyName(settingKey))
                        {
                            case "type" when IsKind(settingValue, TokenKind.String):
                                type = StringValue(settingValue);
                                break;
                            case "multiple":
                                multiple = Is(settingValue, "true");
                                break;
                            case "deprecated":
                                deprecated = Is(settingValue, "true");
                                break;
                        }
                    }
                }

                var start = _t[memberKey].Start + (_t[memberKey].Kind == TokenKind.String ? 1 : 0);
                members.Add(new MetadataMember(section, name, start, start + name.Length, type, multiple, deprecated));
            }
        }

        return new CustomMetadata(defaultAggregation, members);
    }
}
