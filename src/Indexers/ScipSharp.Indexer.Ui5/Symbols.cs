using Suffix = ScipSharp.SymbolDescriptor.Types.Suffix;

namespace ScipSharp.Indexer.Ui5;

/// <summary>A SCIP package (scheme + manager + name + version).</summary>
internal sealed record ScipPackage(string Scheme, string Manager, string Name, string Version)
{
    public static ScipPackage Ui5(string name, string version = "") => new(Symbols.Ui5Scheme, Symbols.Ui5Manager, name, version);

    public static ScipPackage OData(string serviceNamespace) => new(Symbols.ODataScheme, Symbols.ODataManager, serviceNamespace, "");
}

/// <summary>
/// Builds the SCIP symbols of the UI5 indexer (see README.md, "Symbol scheme"). All symbols are produced through
/// <see cref="SymbolFormatter"/>, so they are canonical (names that are not simple identifiers get backticks).
/// </summary>
internal static class Symbols
{
    public const string Ui5Scheme = "scip-ui5";
    public const string Ui5Manager = "ui5";
    public const string ODataScheme = "scip-odata";
    public const string ODataManager = "odata";

    public static string Format(ScipPackage package, params ReadOnlySpan<(string Name, Suffix Suffix)> descriptors)
    {
        var symbol = new Symbol
        {
            Scheme = package.Scheme,
            Package = new Package { Manager = package.Manager, Name = package.Name, Version = package.Version },
        };
        foreach (var (name, suffix) in descriptors)
        {
            symbol.Descriptors.Add(new SymbolDescriptor { Name = name, Suffix = suffix });
        }

        return SymbolFormatter.Verbose.Format(symbol);
    }

    /// <summary>Descriptors of a UI5 module: <c>sap/m/Button</c> → <c>sap/ m/ Button#</c>; the last segment can get a suffix (<c>App.view</c>).</summary>
    public static List<(string, Suffix)> Module(string modulePath, string typeSuffix = "")
    {
        var parts = modulePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var result = new List<(string, Suffix)>(parts.Length + 2);
        for (var i = 0; i < parts.Length - 1; i++)
        {
            result.Add((parts[i], Suffix.Namespace));
        }

        if (parts.Length > 0)
        {
            result.Add((parts[^1] + typeSuffix, Suffix.Type));
        }

        return result;
    }

    public static string Format(ScipPackage package, List<(string, Suffix)> descriptors, params ReadOnlySpan<(string Name, Suffix Suffix)> more)
    {
        var all = new List<(string, Suffix)>(descriptors.Count + more.Length);
        all.AddRange(descriptors);
        foreach (var d in more)
        {
            all.Add(d);
        }

        return Format(package, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(all));
    }

    /// <summary>Appends descriptors to an existing (canonical) symbol string.</summary>
    public static string Append(string symbol, params ReadOnlySpan<(string Name, Suffix Suffix)> more)
    {
        var parsed = SymbolParser.Parse(symbol);
        foreach (var (name, suffix) in more)
        {
            parsed.Descriptors.Add(new SymbolDescriptor { Name = name, Suffix = suffix });
        }

        return SymbolFormatter.Verbose.Format(parsed);
    }

    /// <summary>Converts a dotted UI5 name (<c>sap.m.Button</c>) to a module path (<c>sap/m/Button</c>).</summary>
    public static string ToModulePath(string name) => name.Replace('.', '/');

    /// <summary>The last descriptor's name, for display.</summary>
    public static string DisplayName(string symbol)
    {
        if (!SymbolParser.TryParse(symbol, out var parsed, out _) || parsed.Descriptors.Count == 0)
        {
            return symbol;
        }

        return parsed.Descriptors[^1].Name;
    }

    public static bool IsValidName(string name) => name.Length > 0 && name.Length <= 512 && !name.Contains('\n', StringComparison.Ordinal) && !name.Contains('\r', StringComparison.Ordinal);
}
