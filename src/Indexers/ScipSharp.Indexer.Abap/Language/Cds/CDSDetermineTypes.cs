// Ported from abaplint packages/core/src/cds/cds_determine_types.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Types.Basic;

namespace ScipSharp.Indexer.Abap.Cds;

public class CDSDetermineTypes
{
    public AbstractType ParseType(IRegistry reg, ParsedDataDefinition parsedData, string ddlsName)
    {
        var ddic = new DDIC(reg);

        if (parsedData.Fields.Count == 0)
        {
            return VoidType.Get("DDLS:todo");
        }

        var components = new List<IStructureComponent>();
        foreach (var f in parsedData.Fields)
        {
            components.Add(new IStructureComponent
            {
                Name = f.Name,
                Type = this.FieldType(ddic, parsedData, f, ddlsName),
                Owner = parsedData.DefinitionName,
            });
        }
        return new StructureType(components, parsedData.DefinitionName, parsedData.DefinitionName, parsedData.Description);
    }

    private AbstractType FieldType(DDIC ddic, ParsedDataDefinition parsedData, ParsedDataDefinitionField f, string ddlsName)
    {
        var parameter = f.NameInSource == null ? null : CdsNodes.ParameterReference(f.Prefix, f.NameInSource.Replace(" ", "", StringComparison.Ordinal));
        if (parameter != null)
        {
            return this.ParameterType(ddic, parsedData, parameter, ddlsName);
        }
        else if (JsString.ToUpper(f.Prefix) == "$SESSION")
        {
            return CdsTypes.SessionVariableType(ddic, f.NameInSource ?? f.Name, ddlsName);
        }
        else if (f.Prefix == "")
        {
            return this.FindInSources(ddic, parsedData, f.NameInSource) ?? VoidType.Get("DDLS:fieldname:" + ddlsName);
        }
        return this.PrefixedType(ddic, parsedData, f, ddlsName);
    }

    /** "prefix.name", the prefix is a source, its alias or an association */
    private AbstractType PrefixedType(DDIC ddic, ParsedDataDefinition parsedData, ParsedDataDefinitionField f, string ddlsName)
    {
        var prefixUpper = JsString.ToUpper(f.Prefix);
        var sources = Sources(parsedData);
        var source = sources.FirstOrDefault(s => JsUtils.ToUpper(s.@as) == prefixUpper);
        if (source.name == null)
        {
            source = sources.FirstOrDefault(s => JsString.ToUpper(s.name) == prefixUpper);
        }
        if (source.name == null)
        {
            var association = parsedData.Associations.Any(a =>
                JsString.ToUpper(a.name) == prefixUpper || JsUtils.ToUpper(a.@as) == prefixUpper);
            if (association || prefixUpper.StartsWith('_'))
            {
                return VoidType.Get("DDLS:association");
            }
            return new UnknownType("CDS parser error, unknown source, " + f.Name + ", " + ddlsName);
        }

        var nameInSource = f.NameInSource ?? f.Name;
        var lookup = ddic.LookupTableOrView(source.name);
        if (lookup.Type is StructureType structure)
        {
            return structure.GetComponentByName(nameInSource)
                ?? new UnknownType(nameInSource + " not found in " + source.name + ", CDSDetermineTypes");
        }
        // its void or unknown, also when the source is not found
        return lookup.Type;
    }

    /// <summary>Not in abaplint: the base of a projection is a source for the types of its elements.</summary>
    private static List<(string name, string? @as)> Sources(ParsedDataDefinition parsedData)
    {
        if (parsedData.ProjectionBase is not { } projectionBase)
        {
            return parsedData.Sources;
        }
        return [.. parsedData.Sources, projectionBase];
    }

    /** an undeclared parameter is void, cds_check_syntax reports it */
    private AbstractType ParameterType(DDIC ddic, ParsedDataDefinition parsedData, string name, string ddlsName)
    {
        var upper = JsString.ToUpper(name);
        var found = parsedData.Parameters.FirstOrDefault(p => JsString.ToUpper(p.Name) == upper);
        if (found == null)
        {
            return VoidType.Get("DDLS:parameter:" + ddlsName);
        }
        return CdsTypes.ResolveCDSType(ddic, found.Type, ddlsName);
    }

    /** unprefixed field, take the type from the first source containing it, void or unknown sources are skipped */
    private AbstractType? FindInSources(DDIC ddic, ParsedDataDefinition parsedData, string? nameInSource)
    {
        if (nameInSource == null)
        {
            return null;
        }
        foreach (var source in Sources(parsedData))
        {
            var lookup = ddic.LookupTableOrView(source.name);
            if (lookup.Type is StructureType structure)
            {
                var type = structure.GetComponentByName(nameInSource);
                if (type != null)
                {
                    return type;
                }
            }
        }
        return null;
    }
}
