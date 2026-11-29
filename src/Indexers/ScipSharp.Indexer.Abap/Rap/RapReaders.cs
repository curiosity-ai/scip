using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Lexer.Tokens;

namespace ScipSharp.Indexer.Abap.Rap;

internal sealed record ServiceExposure(CdsTokenName Entity, CdsTokenName? Alias);

internal sealed record ServiceDefinitionModel(
    CdsTokenName Name,
    string? Label,
    List<ServiceExposure> Exposures,
    List<(AbstractToken Token, string Entity)> EntityAnnotations);

/// <summary>
/// Reads a service definition (<c>.srvd.srvdsrv</c>): <c>define service NAME { expose X as Y; }</c>. abaplint has no parser for
/// it; the tokens are those of the CDS lexer.
/// </summary>
internal static class ServiceDefinitionReader
{
    public static ServiceDefinitionModel? Read(string source)
    {
        var tokens = CDSLexer.Run(source).Where(t => t is not Comment).ToList();
        string? label = null;
        var entityAnnotations = new List<(AbstractToken, string)>();
        CdsTokenName? name = null;
        var exposures = new List<ServiceExposure>();
        var i = 0;
        while (i < tokens.Count)
        {
            var t = tokens[i];
            if (t.GetStr().StartsWith('@'))
            {
                var end = CdsTokens.SkipAnnotation(tokens, i);
                var annotation = string.Concat(tokens.Skip(i).Take(end - i).TakeWhile(x => x.GetStr() != ":").Select(x => x.GetStr())).TrimStart('@');
                var value = end - 1 > i && CdsTokens.IsString(tokens[end - 1]) ? tokens[end - 1] : null;
                if (value != null && annotation.Equals("EndUserText.label", StringComparison.OrdinalIgnoreCase))
                {
                    label ??= value.GetStr()[1..^1].Replace("''", "'", StringComparison.Ordinal);
                }
                else if (value != null && annotation.EndsWith(".name", StringComparison.OrdinalIgnoreCase) && annotation.Contains("Entity", StringComparison.OrdinalIgnoreCase))
                {
                    entityAnnotations.Add((value, value.GetStr()[1..^1]));
                }

                i = Math.Max(end, i + 1);
                continue;
            }

            var upper = t.GetUpperStr();
            if (name == null && upper == "SERVICE" && i > 0 && tokens[i - 1].GetUpperStr() is "DEFINE" or "EXTEND")
            {
                i++;
                name = CdsTokens.ReadName(tokens, ref i);
                continue;
            }

            if (name != null && upper == "EXPOSE")
            {
                i++;
                var entity = CdsTokens.ReadName(tokens, ref i);
                CdsTokenName? alias = null;
                if (i < tokens.Count && tokens[i].GetUpperStr() == "AS")
                {
                    i++;
                    alias = CdsTokens.ReadName(tokens, ref i);
                }

                if (entity is { } e)
                {
                    exposures.Add(new ServiceExposure(e, alias));
                }

                continue;
            }

            i++;
        }

        return name is { } n ? new ServiceDefinitionModel(n, label, exposures, entityAnnotations) : null;
    }
}

internal sealed record ServiceBindingModel(string? Description, string? Type, string? Version, List<string> ServiceDefinitions);

/// <summary>Reads the abapGit XML of a service binding (<c>.srvb.xml</c>): its type and the service definitions it binds.</summary>
internal static class ServiceBindingReader
{
    public static ServiceBindingModel? Read(string xml)
    {
        var root = XmlUtils.Parse(xml);
        var srvb = root?["abapGit"]?["asx:abap"]?["asx:values"]?["SRVB"];
        if (srvb == null)
        {
            return null;
        }

        var content = srvb["CONTENT"];
        var definitions = new List<string>();
        foreach (var service in content?["SERVICES"]?.All("item") ?? [])
        {
            foreach (var version in service["SERVICE_CONTENT"]?.All("item") ?? [])
            {
                if (version["SRVD_REF"]?["NAME"]?.Text is { Length: > 0 } name && !definitions.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    definitions.Add(name);
                }
            }
        }

        return new ServiceBindingModel(
            srvb["METADATA"]?["DESCRIPTION"]?.Text,
            content?["BIND_TYPE"]?.Text,
            content?["BIND_TYPE_VERSION"]?.Text,
            definitions);
    }
}

internal sealed record AccessGrant(CdsTokenName Entity, List<CdsTokenName> Entities, List<List<CdsTokenName>> Paths);

internal sealed record AccessControlModel(CdsTokenName Name, string? Label, List<AccessGrant> Grants);

/// <summary>
/// Reads an access control (<c>.dcls.asdcls</c>): <c>define role NAME { grant select on X where ...; }</c>. abaplint has no parser
/// for it. The names in the conditions are read as paths of the entity; <c>aspect pfcg_auth( ... )</c>, strings and
/// keywords are skipped, entities after <c>inheriting conditions from entity</c> are entities.
/// </summary>
internal static class AccessControlReader
{
    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "AND", "OR", "NOT", "IS", "NULL", "INITIAL", "LIKE", "BETWEEN", "IN", "TRUE", "FALSE", "ASPECT", "INHERITING", "CONDITIONS",
        "FROM", "ENTITY", "ROOT", "REPLACING", "WITH", "ELEMENT", "PFCG_AUTH", "USER", "BYPASS", "WHEN", "VOID", "UNKNOWN",
        "IF", "DEFAULT", "FILTER", "BY", "CONSTRAINT", "ID", "PRIVILEGED", "ONLY", "ESCAPE", "ALL", "ANY", "WHERE", "SELECT",
        "GRANT", "ON", "AS", "PROJECTION", "COMBINATION", "MODE", "REDEFINITION", "SUPER", "ASPECTS", "FIELD", "PARAMETER",
    };

    public static AccessControlModel? Read(string source)
    {
        var tokens = CDSLexer.Run(source).Where(t => t is not Comment).ToList();
        string? label = null;
        CdsTokenName? name = null;
        var grants = new List<AccessGrant>();
        var i = 0;
        while (i < tokens.Count)
        {
            var t = tokens[i];
            if (t.GetStr().StartsWith('@'))
            {
                var end = CdsTokens.SkipAnnotation(tokens, i);
                var annotation = string.Concat(tokens.Skip(i).Take(end - i).TakeWhile(x => x.GetStr() != ":").Select(x => x.GetStr())).TrimStart('@');
                if (annotation.Equals("EndUserText.label", StringComparison.OrdinalIgnoreCase) && end - 1 > i && CdsTokens.IsString(tokens[end - 1]))
                {
                    label ??= tokens[end - 1].GetStr()[1..^1].Replace("''", "'", StringComparison.Ordinal);
                }

                i = Math.Max(end, i + 1);
                continue;
            }

            var upper = t.GetUpperStr();
            if (name == null && upper == "ROLE" && i > 0 && tokens[i - 1].GetUpperStr() is "DEFINE" or "EXTEND")
            {
                i++;
                name = CdsTokens.ReadName(tokens, ref i);
                continue;
            }

            if (upper == "GRANT")
            {
                i = ReadGrant(tokens, i + 1, grants);
                continue;
            }

            i++;
        }

        return name is { } n ? new AccessControlModel(n, label, grants) : null;
    }

    /// <summary><c>grant select on X [where condition];</c>, returns the index after its semicolon.</summary>
    private static int ReadGrant(List<AbstractToken> tokens, int i, List<AccessGrant> grants)
    {
        while (i < tokens.Count && tokens[i].GetUpperStr() != "ON" && tokens[i].GetStr() != ";")
        {
            i++;
        }

        if (i >= tokens.Count || tokens[i].GetStr() == ";")
        {
            return i + 1;
        }

        i++;
        if (CdsTokens.ReadName(tokens, ref i) is not { } entity)
        {
            return i;
        }

        var entities = new List<CdsTokenName>();
        var paths = new List<List<CdsTokenName>>();
        var depth = 0;
        while (i < tokens.Count && !(depth == 0 && tokens[i].GetStr() == ";"))
        {
            var t = tokens[i];
            var upper = t.GetUpperStr();
            switch (t.GetStr())
            {
                case "(" or "[" or "{":
                    depth++;
                    i++;
                    continue;
                case ")" or "]" or "}":
                    depth--;
                    if (depth < 0)
                    {
                        return i;
                    }

                    i++;
                    continue;
            }

            if (upper == "ASPECT")
            {
                // aspect pfcg_auth( object, field, actvt = '03' ), aspect user: not names of the entity
                i++;
                if (i < tokens.Count && CdsTokens.IsWord(tokens[i]))
                {
                    i++;
                }

                if (i < tokens.Count && tokens[i].GetStr() == "(")
                {
                    i = CdsTokens.SkipGroup(tokens, i);
                }

                continue;
            }

            if (upper == "ENTITY" && i > 0 && tokens[i - 1].GetUpperStr() is "FROM" or "ROOT")
            {
                i++;
                if (CdsTokens.ReadName(tokens, ref i) is { } inherited)
                {
                    entities.Add(inherited);
                }

                continue;
            }

            if (upper == "REPLACING" && i + 1 < tokens.Count && tokens[i + 1].GetStr() == "{")
            {
                i = CdsTokens.SkipGroup(tokens, i + 1);
                continue;
            }

            if (CdsTokens.IsString(t) || Keywords.Contains(upper) || t.GetStr().StartsWith('$') || t.GetStr().All(char.IsAsciiDigit))
            {
                i++;
                continue;
            }

            var start = i;
            if (CdsTokens.ReadName(tokens, ref i) is { } first)
            {
                var path = new List<CdsTokenName> { first };
                while (i + 1 < tokens.Count && tokens[i].GetStr() == ".")
                {
                    var j = i + 1;
                    if (CdsTokens.ReadName(tokens, ref j) is not { } next)
                    {
                        break;
                    }

                    path.Add(next);
                    i = j;
                }

                paths.Add(path);
                continue;
            }

            i = start + 1;
        }

        grants.Add(new AccessGrant(entity, entities, paths));
        return i + 1;
    }
}
