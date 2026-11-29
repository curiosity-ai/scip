using System.Text;
using ScipSharp.Indexer.Ui5.Text;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Ui5.App;

/// <summary>A key of a <c>.properties</c> resource bundle with its source range, text and SAP translation comment.</summary>
internal sealed record PropertyEntry(string Key, int Start, int End, string Value, string? Comment);

/// <summary>
/// Parses Java-style <c>.properties</c> files (i18n resource bundles): <c>key=value</c>, <c>key: value</c>,
/// <c>key value</c>, <c>#</c>/<c>!</c> comments, backslash escapes and line continuations. Each key becomes a
/// definition of the bundle's text symbol, documented with its text and the preceding comment (e.g. <c>#XTIT: ...</c>).
/// </summary>
internal static class PropertiesIndexer
{
    public static List<PropertyEntry> Parse(string text)
    {
        var entries = new List<PropertyEntry>();
        string? comment = null;
        var i = 0;
        var n = text.Length;
        while (i < n)
        {
            while (i < n && text[i] is ' ' or '\t' or '\f')
            {
                i++;
            }

            if (i >= n)
            {
                break;
            }

            if (text[i] is '\n' or '\r')
            {
                comment = null;
                i++;
                continue;
            }

            if (text[i] is '#' or '!')
            {
                var eol = LineEnd(text, i);
                comment = text[(i + 1)..eol].Trim();
                i = eol;
                continue;
            }

            var keyStart = i;
            var key = new StringBuilder();
            while (i < n && text[i] is not ('=' or ':' or ' ' or '\t' or '\f' or '\n' or '\r'))
            {
                if (text[i] == '\\' && i + 1 < n && text[i + 1] is not ('\n' or '\r'))
                {
                    key.Append(text[i + 1]);
                    i += 2;
                    continue;
                }

                key.Append(text[i]);
                i++;
            }

            var keyEnd = i;
            while (i < n && text[i] is ' ' or '\t' or '\f')
            {
                i++;
            }

            if (i < n && text[i] is '=' or ':')
            {
                i++;
            }

            while (i < n && text[i] is ' ' or '\t' or '\f')
            {
                i++;
            }

            var value = new StringBuilder();
            while (i < n && text[i] is not ('\n' or '\r'))
            {
                if (text[i] == '\\' && i + 1 < n)
                {
                    if (text[i + 1] is '\n' or '\r')
                    {
                        // Line continuation: skip the line break and the next line's leading whitespace.
                        i += text[i + 1] == '\r' && i + 2 < n && text[i + 2] == '\n' ? 3 : 2;
                        while (i < n && text[i] is ' ' or '\t' or '\f')
                        {
                            i++;
                        }

                        continue;
                    }

                    value.Append(text[i + 1] switch { 'n' => '\n', 't' => '\t', var c => c });
                    i += 2;
                    continue;
                }

                value.Append(text[i]);
                i++;
            }

            if (keyEnd > keyStart)
            {
                entries.Add(new PropertyEntry(key.ToString(), keyStart, keyEnd, value.ToString(), comment));
            }

            comment = null;
        }

        return entries;
    }

    private static int LineEnd(string text, int i)
    {
        var nl = text.AsSpan(i).IndexOfAny('\n', '\r');
        return nl < 0 ? text.Length : i + nl;
    }

    public static void Emit(Ui5Project project, AppInfo app, string bundle, List<PropertyEntry> entries, DocumentBuilder b)
    {
        foreach (var entry in entries)
        {
            var documentation = new StringBuilder();
            documentation.Append("```\n").Append(entry.Value.Length > 500 ? entry.Value[..500] + "…" : entry.Value).Append("\n```");
            if (entry.Comment is { Length: > 0 } c)
            {
                documentation.Append("\n\n").Append(c);
            }

            b.Define(entry.Start, entry.End, project.I18nSymbol(bundle, entry.Key, app), Kind.Key, documentation.ToString());
        }
    }
}
