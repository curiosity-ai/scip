using ScipSharp.Lean.Runtime.Compacted;
using ScipSharp.Tenet.Kernel;

namespace ScipSharp.Lean.Interpreter.IR;

/// <summary>
/// Metadata read straight from a module's <c>.olean</c>/<c>.ir</c> files without materializing them: its imports and the
/// entries of environment extensions whose entries are pairs of names (attributes such as <c>export</c>, <c>init</c>).
/// Module data: objects <c>[imports, constNames, constants, extraConstNames, entries]</c>; <c>entries</c> is an array of
/// <c>(extension name, Array entry)</c>.
/// </summary>
public static class ModuleFiles
{
    /// <summary>The file of <paramref name="module"/> under <paramref name="libRoot"/> with <paramref name="extension"/> (<c>Init.Data.List</c> → <c>Init/Data/List.olean</c>).</summary>
    public static string PathOf(string libRoot, Name module, string extension) =>
        Path.Combine([libRoot, .. module.ToString().Split('.')]) + extension;

    /// <summary>A module's <c>.olean</c> and whichever of its <c>.server</c>/<c>.private</c> parts exist, in load order.</summary>
    public static List<string> OleanParts(string olean)
    {
        var parts = new List<string>();
        if (File.Exists(olean))
        {
            parts.Add(olean);
            foreach (string suffix in (string[])[".server", ".private"])
            {
                if (File.Exists(olean + suffix))
                {
                    parts.Add(olean + suffix);
                }
            }
        }
        return parts;
    }

    /// <summary>The modules <paramref name="olean"/> imports, in import order.</summary>
    public static List<Name> Imports(string olean)
    {
        using var region = new CompactedRegion([olean]);
        var decoder = new IrDecoder(region);
        ulong imports = region.Field(region.Root, 0);
        var result = new List<Name>();
        for (long i = 0; i < region.ArraySize(imports); i++)
        {
            result.Add(decoder.DecodeName(region.Field(region.ArrayElement(imports, i), 0)));
        }
        return result;
    }

    /// <summary>The <c>(Name × Name)</c> entries of <paramref name="extension"/> stored in every part of a module's <c>.olean</c>.</summary>
    public static List<(Name Key, Name Value)> NamePairEntries(string olean, Name extension) => NamePairEntries(olean, [extension])[0];

    /// <summary>
    /// The <c>(Name × Name)</c> entries of each of <paramref name="extensions"/> stored in every part of a module's
    /// <c>.olean</c>, the parts mapped once (each has its own root module data; a later part can point into earlier ones).
    /// </summary>
    public static List<(Name Key, Name Value)>[] NamePairEntries(string olean, Name[] extensions)
    {
        var result = new List<(Name, Name)>[extensions.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = [];
        }
        List<string> parts = OleanParts(olean);
        if (parts.Count == 0)
        {
            return result;
        }
        using var region = new CompactedRegion(parts);
        var decoder = new IrDecoder(region);
        foreach (ulong root in region.Roots)
        {
            Collect(region, decoder, root, extensions, result);
        }
        return result;
    }

    /// <summary>The <c>(Name × Name)</c> entries of <paramref name="extension"/> in a region whose root is module data.</summary>
    public static List<(Name Key, Name Value)> NamePairEntries(CompactedRegion region, Name extension)
    {
        List<(Name, Name)>[] result = [[]];
        Collect(region, new IrDecoder(region), region.Root, [extension], result);
        return result[0];
    }

    private static void Collect(CompactedRegion region, IrDecoder decoder, ulong root, Name[] extensions, List<(Name, Name)>[] result)
    {
        ulong entries = region.Field(root, 4);
        for (long i = 0; i < region.ArraySize(entries); i++)
        {
            ulong pair = region.ArrayElement(entries, i);
            int which = Array.IndexOf(extensions, decoder.DecodeName(region.Field(pair, 0)));
            if (which < 0)
            {
                continue;
            }
            ulong items = region.Field(pair, 1);
            for (long k = 0; k < region.ArraySize(items); k++)
            {
                ulong e = region.ArrayElement(items, k);
                result[which].Add((decoder.DecodeName(region.Field(e, 0)), decoder.DecodeName(region.Field(e, 1))));
            }
        }
    }
}
