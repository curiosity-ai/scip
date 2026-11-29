using ScipSharp.Indexer.Sql.Lexing;
using ScipSharp.Indexer.Sql.Syntax;

namespace ScipSharp.Indexer.Sql.Hdi;

/// <summary>
/// Reads a calculation view (<c>.hdbcalculationview</c>, <c>Calculation:scenario</c> XML): its data sources, nodes
/// with their attributes, inputs and mappings, and the output (logical model) with its attributes and measures.
/// Both the HDI format (<c>resourceUri</c>, <c>input node="X"</c>) and the XS classic one (<c>columnObject</c>,
/// <c>input node="#X"</c>) are understood.
/// </summary>
internal static class CalcViewReader
{
    private static readonly System.Buffers.SearchValues<char> NotInParameter = System.Buffers.SearchValues.Create(" \t\r\n'\"&");

    public static List<Stmt> Read(string text)
    {
        if (MiniXml.Parse(text) is not { Name: "scenario" } root || root.Attr("id") is not { Value.Length: > 0 } id)
        {
            return [];
        }

        var cv = HdiArtifacts.At(new CalcViewStmt(HdiArtifacts.Ident(text, id)), text, root.Start, root.End);
        cv.Description = root.Child("descriptions")?.Attr("defaultDescription")?.Value ?? "";
        cv.DataCategory = root.Attr("dataCategory")?.Value ?? "";
        foreach (var variable in root.Child("localVariables")?.ChildrenNamed("variable") ?? [])
        {
            if (variable.Attr("id") is { Value.Length: > 0 } vid)
            {
                cv.Parameters.Add(HdiArtifacts.Ident(text, vid));
            }
        }

        foreach (var ds in root.Child("dataSources")?.ChildrenNamed("DataSource") ?? [])
        {
            if (ds.Attr("id") is not { Value.Length: > 0 } dsId)
            {
                continue;
            }

            QName? resource = null;
            if (ds.Child("resourceUri")?.Text(text) is { Text.Length: > 0 } uri)
            {
                resource = new QName([HdiArtifacts.Ident(text, uri.Start, uri.End, uri.Text)]);
            }
            else if (ds.Child("columnObject") is { } co && co.Attr("columnObjectName") is { Value.Length: > 0 } coName)
            {
                resource = co.Attr("schemaName") is { Value.Length: > 0 } coSchema
                    ? new QName([HdiArtifacts.Ident(text, coSchema), HdiArtifacts.Ident(text, coName)])
                    : new QName([HdiArtifacts.Ident(text, coName)]);
            }

            cv.DataSources.Add(HdiArtifacts.At(new CalcDataSource(HdiArtifacts.Ident(text, dsId), resource), text, ds.Start, ds.End));
        }

        foreach (var view in root.Child("calculationViews")?.ChildrenNamed("calculationView") ?? [])
        {
            if (view.Attr("id") is not { Value.Length: > 0 } nodeId)
            {
                continue;
            }

            var type = view.Attr("type")?.Value ?? "calculationView";
            var node = HdiArtifacts.At(new CalcNode(HdiArtifacts.Ident(text, nodeId), type[(type.IndexOf(':') + 1)..]), text, view.Start, view.End);
            foreach (var attr in view.Child("viewAttributes")?.ChildrenNamed("viewAttribute") ?? [])
            {
                if (attr.Attr("id") is { Value.Length: > 0 } aid)
                {
                    node.Columns.Add(new CalcColumn(HdiArtifacts.Ident(text, aid), "attribute"));
                }
            }

            foreach (var calc in view.Child("calculatedViewAttributes")?.ChildrenNamed("calculatedViewAttribute") ?? [])
            {
                if (calc.Attr("id") is { Value.Length: > 0 } cid)
                {
                    var col = new CalcColumn(HdiArtifacts.Ident(text, cid), "calculated attribute");
                    Formula(text, calc.Child("formula"), col.FormulaNames, col.ParameterUses);
                    node.Columns.Add(col);
                }
            }

            foreach (var input in view.ChildrenNamed("input"))
            {
                if (input.Attr("node") is not { Value.Length: > 0 } inputNode)
                {
                    continue;
                }

                var hash = inputNode.Value.StartsWith('#') ? 1 : 0;
                var calcInput = new CalcInput(HdiArtifacts.Ident(text, inputNode.Start + hash, inputNode.End, inputNode.Value[hash..]));
                foreach (var mapping in input.ChildrenNamed("mapping"))
                {
                    var target = mapping.Attr("target") is { Value.Length: > 0 } t ? HdiArtifacts.Ident(text, t) : null;
                    var source = mapping.Attr("source") is { Value.Length: > 0 } s ? HdiArtifacts.Ident(text, s) : null;
                    if (target is not null || source is not null)
                    {
                        calcInput.Mappings.Add((target, source));
                    }
                }

                node.Inputs.Add(calcInput);
            }

            Formula(text, view.Child("filter"), node.Uses, node.ParameterUses);
            foreach (var join in view.ChildrenNamed("joinAttribute"))
            {
                if (join.Attr("name") is { Value.Length: > 0 } jn)
                {
                    node.Uses.Add(HdiArtifacts.Ident(text, jn));
                }
            }

            cv.Nodes.Add(node);
        }

        if (root.Child("logicalModel") is { } model && model.Attr("id") is { Value.Length: > 0 } modelId)
        {
            var output = HdiArtifacts.At(new CalcNode(HdiArtifacts.Ident(text, modelId), "logicalModel"), text, model.Start, model.End);
            OutputColumns(text, model.Child("attributes"), "attribute", "keyMapping", output);
            OutputColumns(text, model.Child("calculatedAttributes"), "calculated attribute", null, output);
            OutputColumns(text, model.Child("baseMeasures"), "measure", "measureMapping", output);
            OutputColumns(text, model.Child("calculatedMeasures"), "calculated measure", null, output);
            OutputColumns(text, model.Child("restrictedMeasures"), "restricted measure", null, output);
            cv.Output = output;
        }

        return [cv];
    }

    private static void OutputColumns(string text, XmlElement? group, string role, string? mappingName, CalcNode output)
    {
        foreach (var e in group?.Children ?? [])
        {
            if (e.Attr("id") is not { Value.Length: > 0 } cid || cid.Value.EndsWith("$local", StringComparison.Ordinal))
            {
                continue;
            }

            var col = new CalcColumn(HdiArtifacts.Ident(text, cid), role)
            {
                Description = e.Child("descriptions")?.Attr("defaultDescription")?.Value ?? "",
            };
            if (mappingName is not null && e.Child(mappingName) is { } mapping
                && mapping.Attr("columnObjectName") is { Value.Length: > 0 } obj && mapping.Attr("columnName") is { Value.Length: > 0 } column)
            {
                col.Mapping = (HdiArtifacts.Ident(text, obj), HdiArtifacts.Ident(text, column));
            }

            Formula(text, e.Child("formula") ?? e.Child("keyCalculation")?.Child("formula"), col.FormulaNames, col.ParameterUses);
            if (e.Attr("baseMeasure") is { Value.Length: > 0 } baseMeasure)
            {
                col.FormulaNames.Add(HdiArtifacts.Ident(text, baseMeasure));
            }

            output.Columns.Add(col);
        }
    }

    /// <summary>
    /// Scans an expression (column-engine or SQL) in the raw XML text for column names: quoted <c>"NAME"</c> (also
    /// written <c>&amp;quot;NAME&amp;quot;</c>) with an exact key, and unquoted words with an upper-case key; and for
    /// <c>$$PARAM$$</c> parameter uses. String literals are skipped. Names that match no column are ignored later.
    /// </summary>
    internal static void Formula(string text, XmlElement? element, List<Ident> names, List<Ident> parameters)
    {
        if (element is null || element.InnerStart < 0 || element.InnerEnd <= element.InnerStart)
        {
            return;
        }

        var i = element.InnerStart;
        var end = element.InnerEnd;
        if (string.CompareOrdinal(text, i, "<![CDATA[", 0, 9) == 0)
        {
            i += 9;
        }

        while (i < end)
        {
            if (Quote(text, i, end, '"', "&quot;") is var dq and > 0)
            {
                var start = i + dq;
                var j = start;
                while (j < end && Quote(text, j, end, '"', "&quot;") == 0 && text[j] != '\n')
                {
                    j++;
                }

                if (j > start)
                {
                    names.Add(HdiArtifacts.Ident(text, start, j, MiniXml.Decode(text.AsSpan(start, j - start))));
                }

                i = j + Math.Max(1, Quote(text, j, end, '"', "&quot;"));
                continue;
            }

            if (Quote(text, i, end, '\'', "&apos;") is var sq and > 0)
            {
                var j = i + sq;
                while (j < end && Quote(text, j, end, '\'', "&apos;") == 0)
                {
                    if (string.CompareOrdinal(text, j, "$$", 0, 2) == 0)
                    {
                        j = Parameter(text, j, end, parameters);
                        continue;
                    }

                    j++;
                }

                i = j + Math.Max(1, Quote(text, j, end, '\'', "&apos;"));
                continue;
            }

            if (string.CompareOrdinal(text, i, "$$", 0, 2) == 0)
            {
                i = Parameter(text, i, end, parameters);
                continue;
            }

            if (text[i] == '&')
            {
                var semi = text.IndexOf(';', i, Math.Min(12, end - i));
                i = semi < 0 ? i + 1 : semi + 1;
                continue;
            }

            if (char.IsLetter(text[i]) || text[i] == '_')
            {
                var j = i;
                while (j < end && (char.IsLetterOrDigit(text[j]) || text[j] is '_' or '$' or '#'))
                {
                    j++;
                }

                var k = j;
                while (k < end && char.IsWhiteSpace(text[k]))
                {
                    k++;
                }

                if (k >= end || text[k] != '(')
                {
                    var word = text[i..j];
                    names.Add(new Ident(new Token(TokenKind.Word, i, j, word, word), word, word.ToUpperInvariant(), false));
                }

                i = j;
                continue;
            }

            i++;
        }
    }

    /// <summary>Length of the quote (<paramref name="quote"/> or its entity) at <paramref name="i"/>, or 0.</summary>
    private static int Quote(string text, int i, int end, char quote, string entity)
    {
        if (i >= end)
        {
            return 0;
        }

        if (text[i] == quote)
        {
            return 1;
        }

        return i + entity.Length <= end && string.CompareOrdinal(text, i, entity, 0, entity.Length) == 0 ? entity.Length : 0;
    }

    /// <summary>A <c>$$NAME$$</c> placeholder at <paramref name="i"/>; returns the offset after it.</summary>
    private static int Parameter(string text, int i, int end, List<Ident> parameters)
    {
        var start = i + 2;
        var close = start < end ? text.IndexOf("$$", start, Math.Min(end - start, 128), StringComparison.Ordinal) : -1;
        if (close <= start || text.AsSpan(start, close - start).ContainsAny(NotInParameter))
        {
            return i + 2;
        }

        parameters.Add(HdiArtifacts.Ident(text, start, close, text[start..close]));
        return close + 2;
    }
}
