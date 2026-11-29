using ScipSharp.Indexer.Ui5.OData;
using ScipSharp.Indexer.Ui5.Text;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Ui5.Views;

/// <summary>Resolves OData binding paths (<c>/Products(1)/to_Supplier/Name</c>, <c>to_Items</c>) against a service's metadata.</summary>
internal static class ODataPaths
{
    /// <summary>
    /// References every resolvable segment of <paramref name="path"/> (which starts at decoded index <paramref name="start"/>
    /// of <paramref name="text"/>). Absolute paths start at an entity set, singleton or function import of the service;
    /// relative ones at <paramref name="context"/>. Returns the structured type the path ends at (null for primitive
    /// properties or unresolved paths).
    /// </summary>
    public static EdmType? Resolve(EdmxDocument service, EdmRegistry registry, DocumentBuilder b, MappedText text, int start, string path, EdmType? context)
    {
        var i = 0;
        EdmType? type = context;
        if (path.StartsWith('/'))
        {
            i = 1;
            type = null;
            var (segEnd, name) = Segment(path, i);
            if (name.Length == 0)
            {
                return null;
            }

            if (service.FindEntitySet(registry, name) is { } found)
            {
                Ref(b, text, start + i, start + i + name.Length, ODataSymbols.Member(found.Container, name), Kind.Field);
                type = registry.Type(found.Set.EntityType);
            }
            else if (service.FindImport(registry, name) is { } import)
            {
                Ref(b, text, start + i, start + i + name.Length, ODataSymbols.Import(import.Container, name), Kind.Method);
                return null;
            }
            else
            {
                return null;
            }

            i = segEnd + 1;
        }

        while (i < path.Length && type is not null)
        {
            var (segEnd, name) = Segment(path, i);
            if (name.Length == 0 || name[0] is '@' or '$' or '#')
            {
                return null;
            }

            if (registry.FindProperty(type, name) is not { } p)
            {
                return null;
            }

            Ref(b, text, start + i, start + i + name.Length, ODataSymbols.Member(p.Declaring.Name, name), p.Property.IsNavigation ? Kind.Field : Kind.Property);
            type = registry.TargetType(p.Property);
            if (type is null)
            {
                return null;
            }

            i = segEnd + 1;
        }

        return i >= path.Length ? type : null;
    }

    /// <summary>The segment starting at <paramref name="i"/>: its end (the next <c>/</c> or the end) and its name without key predicate.</summary>
    private static (int End, string Name) Segment(string path, int i)
    {
        var slash = path.IndexOf('/', i);
        var end = slash < 0 ? path.Length : slash;
        var nameEnd = end;
        var paren = path.IndexOf('(', i, end - i);
        if (paren >= 0)
        {
            nameEnd = paren;
            // A key predicate can contain '/' inside quotes: skip to the closing parenthesis.
            var close = path.IndexOf(')', paren);
            if (close < 0)
            {
                // Unbalanced key predicate: nothing after it can be resolved.
                return (path.Length, path[i..nameEnd]);
            }

            if (close > end)
            {
                slash = path.IndexOf('/', close);
                end = slash < 0 ? path.Length : slash;
            }
        }

        var hash = path.IndexOf("##", i, nameEnd - i, StringComparison.Ordinal);
        if (hash >= 0)
        {
            nameEnd = hash;
            end = path.Length;
        }

        return (end, path[i..nameEnd]);
    }

    private static void Ref(DocumentBuilder b, MappedText text, int start, int end, string symbol, Kind kind)
    {
        var (s, e) = text.SourceRange(start, end);
        b.Reference(s, e, symbol, kind);
    }
}
