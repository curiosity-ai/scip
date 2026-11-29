// Ported from abaplint packages/core/src/cds/_cds_types.ts and packages/core/src/cds/_session.ts (MIT, see
// THIRD-PARTY-NOTICES.md in this project)
using System.Text.RegularExpressions;
using ScipSharp.Indexer.Abap.Types.Basic;

namespace ScipSharp.Indexer.Abap.Cds;

public static class CdsTypes
{
    /** built-in types whose CDS name differs from the ABAP Dictionary name, or whose fixed length can be left out in CDS */
    private static readonly Dictionary<string, (string text, string length)> BUILT_IN = new()
    {
        ["D16N"] = ("DECFLOAT16", "16"),
        ["D34N"] = ("DECFLOAT34", "34"),
        ["FLTP"] = ("FLTP", "16"),
    };

    private static readonly Regex BuiltInRegex = new(@"^abap\.(\w+)(?:\((\d+)(?:,(\d+))?\))?$", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);

    /** the type of a CDS type reference as written without spaces, a built-in type like "abap.char(10)" or a data element */
    public static AbstractType ResolveCDSType(DDIC ddic, string type, string infoText)
    {
        var builtIn = BuiltInRegex.Match(type);
        if (!builtIn.Success)
        {
            return ddic.LookupDataElement(type).Type;
        }
        var name = JsString.ToUpper(builtIn.Groups[1].Value);
        var found = BUILT_IN.TryGetValue(name, out var known);
        return ddic.TextToType((
            found ? known.text : name,
            builtIn.Groups[2].Success ? builtIn.Groups[2].Value : found ? known.length : null,
            builtIn.Groups[3].Success ? builtIn.Groups[3].Value : null,
            infoText,
            null,
            null,
            null,
            null));
    }

    private sealed record SessionValue(string? SystemField, string? VariableName, string? VariableType);

    /** in ABAP SQL a parameter annotated with a system field is passed the value of the session variable,
     * #SYSTEM_TIME has no session variable, application session variables have no system field */
    private static readonly SessionValue[] SESSION_VALUES =
    [
        new("#CLIENT", "CLIENT", "abap.clnt"),
        new("#SYSTEM_DATE", "SYSTEM_DATE", "abap.dats"),
        new("#SYSTEM_TIME", null, null),
        new("#SYSTEM_LANGUAGE", "SYSTEM_LANGUAGE", "abap.lang"),
        new("#USER", "USER", "abap.char(12)"),
        new("#USER_DATE", "USER_DATE", "abap.dats"),
        new("#USER_TIMEZONE", "USER_TIMEZONE", "abap.char(6)"),
        new(null, "BS_INSTANCE_ID", "abap.sstring"),
        new(null, "BS_ZONE_ID", "abap.sstring"),
    ];

    /** a known value of @Environment.systemField, upper case, eg. "#CLIENT" */
    public static bool IsSystemField(string value) => SESSION_VALUES.Any(v => v.SystemField == value);

    /** the type of "$session.name", names are not case sensitive */
    public static AbstractType SessionVariableType(DDIC ddic, string name, string infoText)
    {
        var upper = JsString.ToUpper(name);
        var variable = SESSION_VALUES.FirstOrDefault(v => v.VariableName == upper);
        if (variable == null)
        {
            return new UnknownType("CDS session variable " + name + " not found, " + infoText);
        }
        return ResolveCDSType(ddic, variable.VariableType!, infoText);
    }
}
