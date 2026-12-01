namespace ScipSharp.Indexer.Go.Indexing;

using System.Text;
using ScipSharp.Indexer.Go.Types;

/// <summary>
/// Formats a type the way <c>gofmt</c> formats <c>type _ T</c> where <c>T</c> is its one-line <c>types.TypeString</c>
/// (what scip-go's <c>expandTypeExpr</c> does via <c>go/format</c>): struct and interface field lists follow
/// <c>go/printer</c>'s one-line/multi-line rules and columns are aligned with a port of <c>text/tabwriter</c>.
/// </summary>
internal static class GoFormat
{
    private const char HTab = '\t';
    private const char VTab = '\v';
    private const char FormFeed = '\f';
    private const int MaxOneLineSize = 30;

    /// <summary>Formats <paramref name="t"/>, replacing indentation tabs with four spaces like scip-go.</summary>
    public static string ExpandType(GoType t, Func<Package, string>? qf)
    {
        var p = new Printer(qf);
        p.Type(t);
        var formatted = TabWriter.Process(p.ToString());
        return formatted.Replace("\t", "    ", StringComparison.Ordinal);
    }

    private sealed class Printer(Func<Package, string>? qf)
    {
        private readonly StringBuilder _b = new();
        private int _indent;
        private int _depth;

        /// <summary>When positive, printing stops once the output exceeds this many characters (for size probes).</summary>
        private int _limit;

        /// <summary>Memoized one-line sizes (like go/printer's nodeSizes), shared with probe printers.</summary>
        private Dictionary<(GoType, bool), int> _sizes = new();

        private bool Exceeded => _limit > 0 && _b.Length > _limit;

        public override string ToString() => _b.ToString();

        private void Linebreak(bool formfeed)
        {
            _b.Append(formfeed ? FormFeed : '\n');
            _b.Append(HTab, _indent);
        }

        /// <summary>Prints <paramref name="t"/> in raw mode on its own and returns its single-line size, or int.MaxValue.</summary>
        private int RawSize(GoType t, bool asFunc = false)
        {
            if (_sizes.TryGetValue((t, asFunc), out var known))
            {
                return known;
            }

            _sizes[(t, asFunc)] = int.MaxValue;
            var size = ComputeRawSize(t, asFunc);
            _sizes[(t, asFunc)] = size;
            return size;
        }

        private int ComputeRawSize(GoType t, bool asFunc)
        {
            // Like go/printer's nodeSize, only whether the type fits matters: stop printing once it is too long, which
            // keeps deeply nested anonymous types linear instead of exponential.
            var p = new Printer(qf) { _depth = _depth, _limit = MaxOneLineSize * 4, _sizes = _sizes };
            if (asFunc && t is Signature s)
            {
                p._b.Append("func");
                p.Signature(s);
            }
            else
            {
                p.Type(t);
            }

            var text = p.ToString();
            if (p.Exceeded || text.Contains('\n', StringComparison.Ordinal) || text.Contains(FormFeed, StringComparison.Ordinal))
            {
                return int.MaxValue;
            }

            return CountRunes(text);
        }

        private static int CountRunes(string s)
        {
            var n = 0;
            foreach (var _ in s.EnumerateRunes())
            {
                n++;
            }

            return n;
        }

        public void Type(GoType? t)
        {
            if (t is null)
            {
                _b.Append("<nil>");
                return;
            }

            if (Exceeded)
            {
                return;
            }

            if (++_depth > 100)
            {
                _b.Append("...");
                _depth--;
                return;
            }

            try
            {
                switch (t)
                {
                    case Struct st:
                        StructType(st);
                        break;
                    case Interface it:
                        InterfaceType(it);
                        break;
                    case Pointer p:
                        _b.Append('*');
                        Type(p.Elem);
                        break;
                    case Slice s:
                        _b.Append("[]");
                        Type(s.Elem);
                        break;
                    case ArrayT a:
                        _b.Append('[').Append(a.Len < 0 ? "?" : a.Len.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(']');
                        Type(a.Elem);
                        break;
                    case MapT m:
                        _b.Append("map[");
                        Type(m.Key);
                        _b.Append(']');
                        Type(m.Elem);
                        break;
                    case ChanT c:
                        {
                            var parens = false;
                            switch (c.Dir)
                            {
                                case ChanDirection.SendRecv:
                                    _b.Append("chan ");
                                    parens = c.Elem is ChanT { Dir: ChanDirection.RecvOnly };
                                    break;
                                case ChanDirection.SendOnly:
                                    _b.Append("chan<- ");
                                    break;
                                default:
                                    _b.Append("<-chan ");
                                    break;
                            }

                            if (parens)
                            {
                                _b.Append('(');
                            }

                            Type(c.Elem);
                            if (parens)
                            {
                                _b.Append(')');
                            }

                            break;
                        }

                    case Signature sig:
                        _b.Append("func");
                        Signature(sig);
                        break;
                    case Union u:
                        for (var i = 0; i < u.Terms.Count; i++)
                        {
                            if (i > 0)
                            {
                                _b.Append(" | ");
                            }

                            if (u.Terms[i].Tilde)
                            {
                                _b.Append('~');
                            }

                            Type(u.Terms[i].Type);
                        }

                        break;
                    case Tuple tup:
                        Tuple(tup, false);
                        break;
                    default:
                        // Named types, aliases, type parameters and basic types print as in types.TypeString.
                        _b.Append(TypeString.Of(t, qf));
                        break;
                }
            }
            finally
            {
                _depth--;
            }
        }

        private void Tuple(Tuple tup, bool variadic)
        {
            _b.Append('(');
            for (var i = 0; i < tup.Vars.Count; i++)
            {
                if (i > 0)
                {
                    _b.Append(", ");
                }

                var v = tup.Vars[i];
                if (v.Name.Length > 0)
                {
                    _b.Append(v.Name).Append(' ');
                }

                var typ = v.Type;
                if (variadic && i == tup.Vars.Count - 1)
                {
                    if (typ is Slice s)
                    {
                        _b.Append("...");
                        typ = s.Elem;
                    }
                    else
                    {
                        Type(typ);
                        _b.Append("...");
                        continue;
                    }
                }

                Type(typ);
            }

            _b.Append(')');
        }

        private void Signature(Signature sig)
        {
            if (sig.TypeParams.Count > 0)
            {
                var w = new TypeString.Writer(_b, qf);
                w.TParamList(sig.TypeParams);
            }

            Tuple(sig.Params, sig.Variadic);
            var n = sig.Results.Len;
            if (n == 0)
            {
                return;
            }

            _b.Append(' ');
            if (n == 1 && sig.Results[0].Name.Length == 0)
            {
                Type(sig.Results[0].Type);
                return;
            }

            Tuple(sig.Results, false);
        }

        private void StructType(Struct st)
        {
            if (st.Fields.Count == 0)
            {
                _b.Append("struct{}");
                return;
            }

            if (st.Fields.Count == 1 && st.Tag(0).Length == 0)
            {
                var f = st.Fields[0];
                var size = RawSize(f.Type);
                var namesSize = f.Embedded ? 0 : 1;
                if (size != int.MaxValue && namesSize + size <= MaxOneLineSize)
                {
                    _b.Append("struct{ ");
                    if (!f.Embedded)
                    {
                        _b.Append(f.Name).Append(' ');
                    }

                    Type(f.Type);
                    _b.Append(" }");
                    return;
                }
            }

            _b.Append("struct {");
            _indent++;
            Linebreak(formfeed: true);
            var sep = st.Fields.Count == 1 ? ' ' : VTab;
            var prevMulti = false;
            for (var i = 0; i < st.Fields.Count; i++)
            {
                var f = st.Fields[i];
                if (i > 0)
                {
                    Linebreak(formfeed: prevMulti);
                }

                var start = _b.Length;
                if (!f.Embedded)
                {
                    _b.Append(f.Name).Append(sep);
                }

                Type(f.Type);
                var tag = st.Tag(i);
                if (tag.Length > 0)
                {
                    if (!f.Embedded && sep == VTab)
                    {
                        _b.Append(sep);
                    }

                    _b.Append(sep).Append(ConstValue.Quote(tag));
                }

                prevMulti = HasNewline(start);
            }

            _indent--;
            Linebreak(formfeed: true);
            _b.Append('}');
        }

        private bool HasNewline(int from)
        {
            for (var i = from; i < _b.Length; i++)
            {
                if (_b[i] is '\n' or FormFeed)
                {
                    return true;
                }
            }

            return false;
        }

        private void InterfaceType(Interface it)
        {
            if (ReferenceEquals(it, Universe.EmptyInterface))
            {
                _b.Append("any");
                return;
            }

            if (ReferenceEquals(it, Universe.ComparableType.Underlying))
            {
                _b.Append("interface{comparable}");
                return;
            }

            if (it.Implicit && it.Methods.Count == 0 && it.Embeddeds.Count == 1)
            {
                Type(it.Embeddeds[0]);
                return;
            }

            var count = it.Methods.Count + it.Embeddeds.Count;
            if (count == 0)
            {
                _b.Append("interface{}");
                return;
            }

            if (count == 1)
            {
                int size;
                if (it.Methods.Count == 1)
                {
                    size = it.Methods[0].Type is Signature ms ? RawSize(ms, asFunc: true) : int.MaxValue;
                    size = size == int.MaxValue ? size : size + 1;
                }
                else
                {
                    size = RawSize(it.Embeddeds[0]);
                }

                if (size <= MaxOneLineSize)
                {
                    _b.Append("interface{ ");
                    Element(it, 0);
                    _b.Append(" }");
                    return;
                }
            }

            _b.Append("interface {");
            _indent++;
            Linebreak(formfeed: true);
            var prevMulti = false;
            for (var i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    Linebreak(formfeed: prevMulti);
                }

                var start = _b.Length;
                Element(it, i);
                prevMulti = HasNewline(start);
            }

            _indent--;
            Linebreak(formfeed: true);
            _b.Append('}');
        }

        private void Element(Interface it, int i)
        {
            if (i < it.Methods.Count)
            {
                var m = it.Methods[i];
                _b.Append(m.Name);
                if (m.Type is Signature s)
                {
                    Signature(s);
                }
            }
            else
            {
                Type(it.Embeddeds[i - it.Methods.Count]);
            }
        }
    }

    /// <summary>A port of <c>text/tabwriter</c> with gofmt's settings (minwidth 0, tabwidth 8, padding 1, spaces, TabIndent, DiscardEmptyColumns).</summary>
    internal static class TabWriter
    {
        private const int TabWidth = 8;
        private const int Padding = 1;

        private sealed record Cell(string Text, int Width, bool HTab);

        public static string Process(string input)
        {
            var output = new StringBuilder();
            var lines = new List<List<Cell>>();
            var cells = new List<Cell>();
            var cell = new StringBuilder();
            foreach (var ch in input)
            {
                switch (ch)
                {
                    case HTab or VTab:
                        cells.Add(new Cell(cell.ToString(), Width(cell), ch == HTab));
                        cell.Clear();
                        break;
                    case '\n' or FormFeed:
                        {
                            cells.Add(new Cell(cell.ToString(), Width(cell), false));
                            cell.Clear();
                            var ncells = cells.Count;
                            lines.Add(cells);
                            cells = [];
                            if (ch == FormFeed || ncells == 1)
                            {
                                Flush(output, lines, terminated: true);
                                lines.Clear();
                            }

                            break;
                        }

                    default:
                        cell.Append(ch);
                        break;
                }
            }

            cells.Add(new Cell(cell.ToString(), Width(cell), false));
            lines.Add(cells);
            Flush(output, lines, terminated: false);
            return output.ToString();
        }

        private static int Width(StringBuilder sb)
        {
            var n = 0;
            foreach (var _ in sb.ToString().EnumerateRunes())
            {
                n++;
            }

            return n;
        }

        private static void Flush(StringBuilder output, List<List<Cell>> lines, bool terminated)
        {
            var widths = new List<int>();
            Format(output, lines, widths, 0, lines.Count, terminated);
        }

        private static void Format(StringBuilder output, List<List<Cell>> lines, List<int> widths, int line0, int line1, bool terminated)
        {
            var column = widths.Count;
            for (var cur = line0; cur < line1; cur++)
            {
                if (column >= lines[cur].Count - 1)
                {
                    continue;
                }

                WriteLines(output, lines, widths, line0, cur, terminated);
                line0 = cur;
                var width = 0;
                var discardable = true;
                for (; cur < line1; cur++)
                {
                    var line = lines[cur];
                    if (column >= line.Count - 1)
                    {
                        break;
                    }

                    var c = line[column];
                    width = Math.Max(width, c.Width + Padding);
                    if (c.Width > 0 || c.HTab)
                    {
                        discardable = false;
                    }
                }

                if (discardable)
                {
                    width = 0;
                }

                widths.Add(width);
                Format(output, lines, widths, line0, cur, terminated);
                widths.RemoveAt(widths.Count - 1);
                line0 = cur;
                cur--;
            }

            WriteLines(output, lines, widths, line0, line1, terminated);
        }

        private static void WriteLines(StringBuilder output, List<List<Cell>> lines, List<int> widths, int line0, int line1, bool terminated)
        {
            for (var i = line0; i < line1; i++)
            {
                var line = lines[i];
                var useTabs = true;
                for (var j = 0; j < line.Count; j++)
                {
                    var c = line[j];
                    var isLast = j == line.Count - 1;
                    if (c.Text.Length == 0)
                    {
                        if (j < widths.Count && !isLast)
                        {
                            WritePadding(output, c.Width, widths[j], useTabs);
                        }
                    }
                    else
                    {
                        useTabs = false;
                        output.Append(c.Text);
                        if (j < widths.Count && !isLast)
                        {
                            WritePadding(output, c.Width, widths[j], false);
                        }
                    }
                }

                if (i + 1 < lines.Count || terminated)
                {
                    output.Append('\n');
                }
            }
        }

        private static void WritePadding(StringBuilder output, int textw, int cellw, bool useTabs)
        {
            if (useTabs)
            {
                cellw = (cellw + TabWidth - 1) / TabWidth * TabWidth;
                var n = cellw - textw;
                output.Append('\t', (n + TabWidth - 1) / TabWidth);
                return;
            }

            output.Append(' ', Math.Max(0, cellw - textw));
        }
    }
}
