using ScipSharp.Indexer.Sql.Lexing;
using ScipSharp.Indexer.Sql.Syntax;

namespace ScipSharp.Indexer.Sql.Hdi;

/// <summary>How an SAP HANA HDI design-time artefact is read.</summary>
internal enum HdiKind
{
    /// <summary>Not an HDI artefact (a plain SQL script).</summary>
    None,

    /// <summary>One SQL <c>CREATE</c> statement written without the keyword (<c>.hdbtable</c>, <c>.hdbprocedure</c>, ...).</summary>
    Sql,
    Synonym,
    SynonymConfig,
    Role,
    Grants,
    TableData,
    CalculationView,
    AnalyticPrivilege,
    Cds,
}

/// <summary>Readers for SAP HANA Deployment Infrastructure (HDI) design-time artefacts.</summary>
internal static class HdiArtifacts
{
    private static readonly Dictionary<string, HdiKind> Kinds = new(StringComparer.OrdinalIgnoreCase)
    {
        [".hdbtable"] = HdiKind.Sql,
        [".hdbdropcreatetable"] = HdiKind.Sql,
        [".hdbview"] = HdiKind.Sql,
        [".hdbprojectionview"] = HdiKind.Sql,
        [".hdbprocedure"] = HdiKind.Sql,
        [".hdbfunction"] = HdiKind.Sql,
        [".hdbtabletype"] = HdiKind.Sql,
        [".hdbsequence"] = HdiKind.Sql,
        [".hdbindex"] = HdiKind.Sql,
        [".hdbfulltextindex"] = HdiKind.Sql,
        [".hdbconstraint"] = HdiKind.Sql,
        [".hdbtrigger"] = HdiKind.Sql,
        [".hdblibrary"] = HdiKind.Sql,
        [".hdbvirtualtable"] = HdiKind.Sql,
        [".hdbstructuredprivilege"] = HdiKind.Sql,
        [".hdbsynonym"] = HdiKind.Synonym,
        [".hdbsynonymconfig"] = HdiKind.SynonymConfig,
        [".hdbrole"] = HdiKind.Role,
        [".hdbgrants"] = HdiKind.Grants,
        [".hdbtabledata"] = HdiKind.TableData,
        [".hdbcalculationview"] = HdiKind.CalculationView,
        [".hdbanalyticprivilege"] = HdiKind.AnalyticPrivilege,
        [".hdbcds"] = HdiKind.Cds,
        [".hdbdd"] = HdiKind.Cds,
    };

    public static IEnumerable<string> Extensions => Kinds.Keys;

    public static HdiKind KindOf(string path) => Kinds.GetValueOrDefault(Path.GetExtension(path));

    /// <summary>The SCIP document language of an artefact.</summary>
    public static string Language(HdiKind kind) => kind switch
    {
        HdiKind.Synonym or HdiKind.SynonymConfig or HdiKind.Role or HdiKind.Grants or HdiKind.TableData => "JSON",
        HdiKind.CalculationView or HdiKind.AnalyticPrivilege => "XML",
        HdiKind.Cds => "CDS",
        _ => "SQL",
    };

    /// <summary>Reads a non-SQL artefact as a script of synthetic statements (offsets point into <paramref name="text"/>).</summary>
    public static ParsedScript Read(HdiKind kind, string text, SqlDialect dialect, string folderNamespace, IReadOnlySet<string> cdsNames)
    {
        if (kind == HdiKind.Cds)
        {
            return CdsReader.Read(text, dialect, folderNamespace, cdsNames);
        }

        var statements = kind switch
        {
            HdiKind.Synonym => ReadSynonyms(text, isConfig: false),
            HdiKind.SynonymConfig => ReadSynonyms(text, isConfig: true),
            HdiKind.Role => ReadRole(text),
            HdiKind.Grants => ReadGrants(text),
            HdiKind.TableData => ReadTableData(text),
            HdiKind.CalculationView => CalcViewReader.Read(text),
            HdiKind.AnalyticPrivilege => ReadAnalyticPrivilege(text),
            _ => [],
        };
        var eof = new Token(TokenKind.EndOfFile, text.Length, text.Length, "", "");
        return new ParsedScript(new SourceText(text), new LexResult([eof], []), [], statements);
    }

    /// <summary>An identifier for an exact (case-sensitive) name at <c>text[start..end)</c>.</summary>
    public static Ident Ident(string text, int start, int end, string value) =>
        new(new Token(TokenKind.QuotedIdent, start, end, text[start..end], value), value, value, true);

    public static Ident Ident(string text, JsonString s) => Ident(text, s.Start, s.End, s.Value);

    public static Ident Ident(string text, XmlAttr a) => Ident(text, a.Start, a.End, a.Value);

    /// <summary>Gives a synthetic statement the source range <c>[start, end)</c>.</summary>
    public static T At<T>(T stmt, string text, int start, int end)
        where T : Stmt
    {
        end = Math.Max(start, Math.Min(end, text.Length));
        stmt.First = new Token(TokenKind.Word, start, start, "", "");
        stmt.Last = new Token(TokenKind.Word, end, end, "", "");
        return stmt;
    }

    // ------------------------------------------------------------ JSON artefacts

    /// <summary>
    /// <c>.hdbsynonym</c>: <c>{ "SYN": { "target": { "object": "T", "schema": "S", "database": "D" } } }</c>. A
    /// <c>.hdbsynonymconfig</c> has the same shape and re-targets synonyms defined elsewhere.
    /// </summary>
    private static List<Stmt> ReadSynonyms(string text, bool isConfig)
    {
        var result = new List<Stmt>();
        if (MiniJson.Parse(text) is not JsonObject root)
        {
            return result;
        }

        foreach (var (key, value) in root.Members)
        {
            if (key.Value.Length == 0)
            {
                continue;
            }

            QName? target = null;
            if (value is JsonObject entry && entry.Get("target") is JsonObject t && t.Str("object") is { Value.Length: > 0 } obj)
            {
                var parts = new List<Ident>();
                if (t.Str("database") is { Value.Length: > 0 } db)
                {
                    parts.Add(Ident(text, db));
                }

                if (t.Str("schema") is { Value.Length: > 0 } schema)
                {
                    parts.Add(Ident(text, schema));
                }

                parts.Add(Ident(text, obj));
                target = new QName(parts);
            }

            if (isConfig && target is null)
            {
                continue;
            }

            result.Add(At(new CreateSynonymStmt(new QName([Ident(text, key)]), target) { Config = isConfig }, text, key.Start - 1, value.End));
        }

        return result;
    }

    /// <summary><c>.hdbrole</c>: object privileges (container objects) and schema privileges of a role.</summary>
    private static List<Stmt> ReadRole(string text)
    {
        if (MiniJson.Parse(text) is not JsonObject root || root.Get("role") is not JsonObject role)
        {
            return [];
        }

        var refs = At(new HdiObjectRefsStmt(), text, role.Start, role.End);
        AddPrivileges(text, role, refs);
        return [refs];
    }

    /// <summary><c>.hdbgrants</c>: per service, privileges granted to the object owner and the application user.</summary>
    private static List<Stmt> ReadGrants(string text)
    {
        if (MiniJson.Parse(text) is not JsonObject root)
        {
            return [];
        }

        var result = new List<Stmt>();
        foreach (var (_, service) in root.Members)
        {
            if (service is not JsonObject s)
            {
                continue;
            }

            foreach (var (_, grantee) in s.Members)
            {
                if (grantee is JsonObject g)
                {
                    var refs = At(new HdiObjectRefsStmt(), text, g.Start, g.End);
                    AddPrivileges(text, g, refs);
                    result.Add(refs);
                }
            }
        }

        return result;
    }

    private static void AddPrivileges(string text, JsonObject holder, HdiObjectRefsStmt refs)
    {
        foreach (var key in (string[])["object_privileges", "object_privileges_with_grant_option"])
        {
            foreach (var p in holder.Objects(key))
            {
                if (p.Str("name") is not { Value.Length: > 0 } name)
                {
                    continue;
                }

                var parts = new List<Ident>();
                if (p.Str("schema") is { Value.Length: > 0 } schema)
                {
                    parts.Add(Ident(text, schema));
                }

                parts.Add(Ident(text, name));
                refs.Objects.Add((new QName(parts), p.Str("type")?.Value.ToUpperInvariant() ?? ""));
            }
        }

        foreach (var key in (string[])["schema_privileges", "schema_privileges_with_grant_option", "schema_roles", "schema_roles_with_admin_option"])
        {
            foreach (var p in holder.Objects(key))
            {
                if (p.Str("schema") is { Value.Length: > 0 } schema)
                {
                    refs.Schemas.Add(Ident(text, schema));
                }
            }
        }
    }

    /// <summary><c>.hdbtabledata</c>: CSV imports into container tables (target table and imported columns).</summary>
    private static List<Stmt> ReadTableData(string text)
    {
        if (MiniJson.Parse(text) is not JsonObject root)
        {
            return [];
        }

        var refs = At(new TableRefsStmt(), text, root.Start, root.End);
        foreach (var import in root.Objects("imports"))
        {
            if (import.Str("target_table") is not { Value.Length: > 0 } table)
            {
                continue;
            }

            var columns = new List<Ident>();
            if (import.Get("import_settings") is JsonObject settings && settings.Get("import_columns") is JsonArray cols)
            {
                columns.AddRange(cols.Items.OfType<JsonString>().Where(c => c.Value.Length > 0).Select(c => Ident(text, c)));
            }

            if (import.Get("column_mappings") is JsonObject mappings)
            {
                columns.AddRange(mappings.Members.Where(m => m.Key.Value.Length > 0).Select(m => Ident(text, m.Key)));
            }

            refs.Tables.Add(new QName([Ident(text, table)]));
            refs.Columns.Add(columns);
        }

        return refs.Tables.Count > 0 ? [refs] : [];
    }

    /// <summary><c>.hdbanalyticprivilege</c> (XML): the secured calculation views.</summary>
    private static List<Stmt> ReadAnalyticPrivilege(string text)
    {
        if (MiniXml.Parse(text) is not { } root)
        {
            return [];
        }

        var refs = At(new HdiObjectRefsStmt(), text, root.Start, root.End);
        foreach (var model in root.Child("securedModels")?.ChildrenNamed("modelUri") ?? [])
        {
            if (model.Text(text) is { Text.Length: > 0 } uri)
            {
                refs.Objects.Add((new QName([Ident(text, uri.Start, uri.End, uri.Text)]), "VIEW"));
            }
        }

        return refs.Objects.Count > 0 ? [refs] : [];
    }

    // ------------------------------------------------------------ namespaces

    /// <summary>
    /// Reads a <c>.hdinamespace</c> file: <c>{ "name": "com.acme", "subfolder": "append" | "ignore" }</c>.
    /// </summary>
    public static (string Name, bool Append)? ReadNamespace(string text)
    {
        if (MiniJson.Parse(text) is not JsonObject root || root.Str("name") is not { } name)
        {
            return null;
        }

        return (name.Value, root.Str("subfolder")?.Value.Equals("append", StringComparison.OrdinalIgnoreCase) == true);
    }
}
