namespace ScipSharp.Indexer.Ui5.Binding;

/// <summary>What a binding path is used for.</summary>
internal enum PathRole
{
    /// <summary>The path of a property, aggregation or element binding (or of one of its <c>parts</c>).</summary>
    Value,

    /// <summary>A <c>sorter</c> path, relative to the entity type the owning binding resolves to.</summary>
    Sorter,

    /// <summary>A <c>filters</c> path, relative to the entity type the owning binding resolves to.</summary>
    Filter,

    /// <summary>A navigation property in <c>parameters.expand</c>/<c>$expand</c>, relative to the owning binding.</summary>
    Expand,

    /// <summary>A property in <c>parameters.select</c>/<c>$select</c>, relative to the owning binding.</summary>
    Select,
}

/// <summary>
/// One binding path. <see cref="Start"/> is the index of the path in the parsed text; the model name, if given with
/// <c>model&gt;path</c> or <c>model: 'name'</c>, starts at <see cref="ModelStart"/> (-1 when it is not in the text).
/// <see cref="Group"/> links sorter/filter paths to the main path of the same binding info. <see cref="Main"/> is true
/// for the path of a binding info that has no <c>parts</c> (so that it can set the binding context of child controls).
/// </summary>
internal sealed record BindingPath(string? Model, int ModelStart, string Path, int Start, int Group, PathRole Role, bool Main);

internal enum FunctionRole
{
    Formatter,
    Factory,
    EventHandler,
    Type,

    /// <summary><c>Alias.member(...)</c> inside an expression binding (typically a <c>core:require</c>d module).</summary>
    ExpressionCall,
}

/// <summary>A function or class named by a string in a binding info (<c>formatter: '.format'</c>, <c>type: 'sap.ui.model.type.Date'</c>).</summary>
internal sealed record BindingFunction(string Name, int Start, FunctionRole Role);

/// <summary>The bindings found in one property value.</summary>
internal sealed record BindingResult(List<BindingPath> Paths, List<BindingFunction> Functions, int BindingCount)
{
    public static readonly BindingResult None = new([], [], 0);
}

/// <summary>
/// Parses UI5 binding syntax in control property values: simple bindings (<c>{/path}</c>, <c>{model>path}</c>),
/// binding infos (<c>{path: '...', formatter: '...', type: '...', parts: [...], sorter: {...}, filters: [...],
/// events: {...}, parameters: {...}}</c>), expression bindings (<c>{= ${path} > 1 }</c>, <c>{:= ...}</c>, with
/// <c>${...}</c>/<c>%{...}</c> embedded bindings) and composite strings (<c>Hello {/name}</c>). <c>\{</c> escapes a brace.
/// Linear time: each binding is delimited by brace matching once and parsed once; an unbalanced brace ends the scan.
/// </summary>
internal static class BindingParser
{
    public static bool LooksLikeBinding(string value) => value.Contains('{', StringComparison.Ordinal);

    public static BindingResult Parse(string text)
    {
        if (!LooksLikeBinding(text))
        {
            return BindingResult.None;
        }

        var paths = new List<BindingPath>();
        var functions = new List<BindingFunction>();
        var group = 0;
        var count = 0;
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (c == '\\')
            {
                i += 2;
                continue;
            }

            if (c != '{')
            {
                i++;
                continue;
            }

            var end = MatchBrace(text, i);
            if (end < 0)
            {
                break;
            }

            count++;
            ParseBinding(text, i, end, paths, functions, ref group);
            i = end + 1;
        }

        return new BindingResult(paths, functions, count);
    }

    /// <summary>Index of the <c>}</c> closing the <c>{</c> at <paramref name="open"/> (quotes respected), or -1.</summary>
    internal static int MatchBrace(string text, int open)
    {
        var depth = 0;
        char quote = '\0';
        var objectLike = IsInsideObject(text, open);
        for (var i = open; i < text.Length; i++)
        {
            var c = text[i];
            if (quote != '\0')
            {
                if (c == '\\')
                {
                    i++;
                }
                else if (c == quote)
                {
                    quote = '\0';
                }

                continue;
            }

            switch (c)
            {
                case '\\':
                    i++;
                    break;
                case '\'' or '"' when depth > 1 || objectLike:
                    quote = c;
                    break;
                case '{':
                    depth++;
                    break;
                case '}':
                    depth--;
                    if (depth == 0)
                    {
                        return i;
                    }

                    break;
            }
        }

        return -1;
    }

    // In a simple binding `{i18n>it's}` quotes are not string delimiters; in binding infos and expressions they are.
    private static bool IsInsideObject(string text, int open)
    {
        var k = open + 1;
        JsLiteral.SkipWs(text, ref k, text.Length);
        return k < text.Length && (text[k] == '=' || text[k] == ':' || IsObjectStart(text, k));
    }

    private static bool IsObjectStart(string text, int k)
    {
        if (k >= text.Length)
        {
            return false;
        }

        if (text[k] is '\'' or '"')
        {
            var q = text[k];
            var close = text.IndexOf(q, k + 1);
            if (close < 0)
            {
                return false;
            }

            k = close + 1;
        }
        else if (JsLiteral.IsIdentStart(text[k]))
        {
            while (k < text.Length && JsLiteral.IsIdentPart(text[k]))
            {
                k++;
            }
        }
        else
        {
            return false;
        }

        JsLiteral.SkipWs(text, ref k, text.Length);
        return k < text.Length && text[k] == ':';
    }

    private static void ParseBinding(string text, int open, int close, List<BindingPath> paths, List<BindingFunction> functions, ref int group)
    {
        var k = open + 1;
        JsLiteral.SkipWs(text, ref k, close);
        if (k < close && (text[k] == '=' || (text[k] == ':' && k + 1 < close && text[k + 1] == '=')))
        {
            ParseExpression(text, text[k] == '=' ? k + 1 : k + 2, close, paths, functions, ref group);
            return;
        }

        if (IsObjectStart(text, k))
        {
            var i = open;
            if (JsLiteral.Parse(text, ref i, close + 1) is JsObject o)
            {
                Interpret(o, paths, functions, ref group);
            }

            return;
        }

        SimplePath(text, open + 1, close, paths, ref group, main: true);
    }

    /// <summary>A simple binding <c>model&gt;path</c> between <paramref name="start"/> and <paramref name="end"/>.</summary>
    private static void SimplePath(string text, int start, int end, List<BindingPath> paths, ref int group, bool main)
    {
        while (start < end && char.IsWhiteSpace(text[start]))
        {
            start++;
        }

        while (end > start && char.IsWhiteSpace(text[end - 1]))
        {
            end--;
        }

        if (end <= start)
        {
            return;
        }

        var gt = text.IndexOf('>', start, end - start);
        group++;
        if (gt >= 0)
        {
            paths.Add(new BindingPath(text[start..gt], start, text[(gt + 1)..end], gt + 1, group, PathRole.Value, main));
        }
        else
        {
            paths.Add(new BindingPath(null, -1, text[start..end], start, group, PathRole.Value, main));
        }
    }

    /// <summary>Adds the path of a string that may be <c>model&gt;path</c> (a <c>parts</c> entry or a <c>path</c> value).</summary>
    private static void AddPathString(JsString s, string? model, int modelStart, int grp, PathRole role, bool main, List<BindingPath> paths)
    {
        var value = s.Value;
        var gt = value.IndexOf('>', StringComparison.Ordinal);
        if (gt >= 0)
        {
            paths.Add(new BindingPath(value[..gt], s.Offset(0), value[(gt + 1)..], s.Offset(gt + 1), grp, role, main));
        }
        else if (value.Length > 0)
        {
            paths.Add(new BindingPath(model, modelStart, value, s.Offset(0), grp, role, main));
        }
    }

    private static void Interpret(JsObject o, List<BindingPath> paths, List<BindingFunction> functions, ref int group, bool nested = false)
    {
        var grp = ++group;
        string? model = null;
        var modelStart = -1;
        if (o["model"] is JsString m)
        {
            model = m.Value;
            modelStart = m.Offset(0);
        }

        var hasParts = o["parts"] is JsArray;
        if (o["path"] is JsString p)
        {
            AddPathString(p, model, modelStart, grp, PathRole.Value, !hasParts && !nested, paths);
        }

        foreach (var member in o.Members)
        {
            switch (member.Key, member.Value)
            {
                case ("parts", JsArray parts):
                    foreach (var part in parts.Items)
                    {
                        if (part is JsString ps)
                        {
                            AddPathString(ps, model, modelStart, ++group, PathRole.Value, false, paths);
                        }
                        else if (part is JsObject po)
                        {
                            Interpret(po, paths, functions, ref group, nested: true);
                        }
                    }

                    break;
                case ("formatter", JsString f):
                    AddFunction(f, FunctionRole.Formatter, functions);
                    break;
                case ("factory" or "groupHeaderFactory", JsString f):
                    AddFunction(f, FunctionRole.Factory, functions);
                    break;
                case ("type", JsString t):
                    AddFunction(t, FunctionRole.Type, functions);
                    break;
                case ("events", JsObject events):
                    foreach (var e in events.Members)
                    {
                        if (e.Value is JsString h)
                        {
                            AddFunction(h, FunctionRole.EventHandler, functions);
                        }
                    }

                    break;
                case ("sorter", var sorter):
                    RelativePaths(sorter, grp, PathRole.Sorter, paths);
                    break;
                case ("filters", var filters):
                    RelativePaths(filters, grp, PathRole.Filter, paths);
                    break;
                case ("parameters", JsObject parameters):
                    foreach (var param in parameters.Members)
                    {
                        if (param.Value is JsString list && param.Key is "expand" or "$expand" or "select" or "$select")
                        {
                            AddList(list, grp, param.Key.EndsWith("expand", StringComparison.Ordinal) ? PathRole.Expand : PathRole.Select, paths);
                        }
                    }

                    break;
            }
        }
    }

    private static void AddFunction(JsString s, FunctionRole role, List<BindingFunction> functions)
    {
        if (s.Value.Length > 0)
        {
            functions.Add(new BindingFunction(s.Value, s.Offset(0), role));
        }
    }

    /// <summary>Paths of sorters/filters (an object or an array of objects, filters possibly nested one level).</summary>
    private static void RelativePaths(JsValue value, int grp, PathRole role, List<BindingPath> paths)
    {
        var pending = new Stack<(JsValue Value, int Depth)>();
        pending.Push((value, 0));
        while (pending.Count > 0)
        {
            var (v, depth) = pending.Pop();
            if (depth > 4)
            {
                continue;
            }

            if (v is JsArray a)
            {
                for (var i = a.Items.Count - 1; i >= 0; i--)
                {
                    pending.Push((a.Items[i], depth + 1));
                }
            }
            else if (v is JsObject o)
            {
                if (o["path"] is JsString p && p.Value.Length > 0)
                {
                    paths.Add(new BindingPath(null, -1, p.Value, p.Offset(0), grp, role, false));
                }

                if (o["filters"] is { } nested)
                {
                    pending.Push((nested, depth + 1));
                }
            }
        }
    }

    /// <summary>A comma-separated <c>expand</c>/<c>select</c> list.</summary>
    private static void AddList(JsString s, int grp, PathRole role, List<BindingPath> paths)
    {
        var v = s.Value;
        var i = 0;
        while (i < v.Length)
        {
            // An item ends at a comma outside parentheses (V4 $expand items can carry options: Nav($select=a,b)).
            var depth = 0;
            var itemEnd = i;
            var pathEnd = -1;
            for (; itemEnd < v.Length; itemEnd++)
            {
                var c = v[itemEnd];
                if (c == '(')
                {
                    if (depth++ == 0 && pathEnd < 0)
                    {
                        pathEnd = itemEnd;
                    }
                }
                else if (c == ')')
                {
                    depth = Math.Max(0, depth - 1);
                }
                else if (c == ',' && depth == 0)
                {
                    break;
                }
            }

            var a = i;
            var b = pathEnd >= 0 ? pathEnd : itemEnd;
            while (a < b && char.IsWhiteSpace(v[a]))
            {
                a++;
            }

            while (b > a && char.IsWhiteSpace(v[b - 1]))
            {
                b--;
            }

            if (b > a)
            {
                paths.Add(new BindingPath(null, -1, v[a..b], s.Offset(a), grp, role, false));
            }

            i = itemEnd + 1;
        }
    }

    /// <summary>Embedded bindings (<c>${...}</c>, <c>%{...}</c>) and <c>Alias.member(</c> calls of an expression binding.</summary>
    private static void ParseExpression(string text, int start, int end, List<BindingPath> paths, List<BindingFunction> functions, ref int group)
    {
        var i = start;
        while (i < end)
        {
            var c = text[i];
            if (c is '\'' or '"')
            {
                var close = text.IndexOf(c, i + 1, end - i - 1);
                i = close < 0 ? end : close + 1;
                continue;
            }

            if ((c == '$' || c == '%') && i + 1 < end && text[i + 1] == '{')
            {
                var close = MatchBrace(text, i + 1);
                if (close < 0 || close > end)
                {
                    return;
                }

                var k = i + 2;
                JsLiteral.SkipWs(text, ref k, close);
                if (IsObjectStart(text, k))
                {
                    var j = i + 1;
                    if (JsLiteral.Parse(text, ref j, close + 1) is JsObject o)
                    {
                        Interpret(o, paths, functions, ref group, nested: true);
                    }
                }
                else
                {
                    SimplePath(text, i + 2, close, paths, ref group, main: false);
                }

                i = close + 1;
                continue;
            }

            if (JsLiteral.IsIdentStart(c) && (i == start || !JsLiteral.IsIdentPart(text[i - 1]) && text[i - 1] != '.'))
            {
                var s = i;
                while (i < end && (JsLiteral.IsIdentPart(text[i]) || text[i] == '.'))
                {
                    i++;
                }

                var name = text[s..i];
                var k = i;
                JsLiteral.SkipWs(text, ref k, end);
                if (k < end && text[k] == '(' && name.Contains('.', StringComparison.Ordinal) && !IsExpressionGlobal(name))
                {
                    functions.Add(new BindingFunction(name, s, FunctionRole.ExpressionCall));
                }

                continue;
            }

            i++;
        }
    }

    /// <summary>Globals available in expression bindings (<c>odata.*</c>, <c>Math</c>, ...), which are not app code.</summary>
    private static bool IsExpressionGlobal(string name)
    {
        var dot = name.IndexOf('.', StringComparison.Ordinal);
        var head = dot < 0 ? name : name[..dot];
        return head is "odata" or "Math" or "RegExp" or "Date" or "JSON" or "Number" or "String" or "Boolean" or "Array" or "Object" or "Symbol" or "encodeURIComponent" or "isFinite" or "isNaN" or "parseFloat" or "parseInt";
    }
}
