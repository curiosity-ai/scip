// Ported from abaplint packages/core/src/cds/_cds_nodes.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Cds.Expressions;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;

namespace ScipSharp.Indexer.Abap.Cds;

public sealed class CDSParameterDeclaration
{
    public required string Name { get; init; }
    public required ExpressionNode NameNode { get; init; }
    /** as written in the source without spaces, eg. "abap.char(10)" or a data element name */
    public required string Type { get; init; }
    public required ExpressionNode TypeNode { get; init; }
    public required List<string> Annotations { get; init; }
}

/// <summary>
/// "entity": a CDS entity, table or view, with the names of the actual parameters passed (empty if none),
/// "path": a path expression like "I_FOO( p : 1 )._Assoc", name and parameters are those of its first entity, the entity
/// selected from is the target of the last association,
/// "function": a function call whose arguments are not CDS parameter passing, so no parameters are known
/// </summary>
public sealed class CDSSourceEntity
{
    public required string Kind { get; init; }
    /** as written, without spaces, eg. "/ABC/I_FOO" */
    public required string Name { get; init; }
    public required AbstractToken Token { get; init; }
    /** the CDSName node of the entity, null for a function */
    public ExpressionNode? NameNode { get; init; }
    public List<ExpressionNode> Parameters { get; init; } = new();
}

public static class CdsNodes
{
    /** the parameters of a CDSWithParameters node, annotations before the name or after the type with "@<" belong to them */
    public static List<CDSParameterDeclaration> ReadParameterDeclarations(ExpressionNode withParameters)
    {
        var ret = new List<CDSParameterDeclaration>();
        ExpressionNode? nameNode = null;
        ExpressionNode? typeNode = null;
        var annotations = new List<string>();
        void Add()
        {
            if (nameNode != null && typeNode != null)
            {
                ret.Add(new CDSParameterDeclaration { Name = nameNode.ConcatTokens(), NameNode = nameNode, Type = CompactName(typeNode), TypeNode = typeNode, Annotations = annotations });
            }
        }
        foreach (var c in withParameters.GetChildren())
        {
            if (c is TokenNode && c.GetFirstToken().GetStr() == ",")
            {
                Add();
                nameNode = null;
                typeNode = null;
                annotations = new List<string>();
            }
            else if (c.Get() is CDSAnnotation)
            {
                annotations.Add(((ExpressionNode)c).ConcatTokens());
            }
            else if (c is ExpressionNode e && e.Get() is CDSName && nameNode == null)
            {
                // a CDSName after the type is the EXTERNAL NAME
                nameNode = e;
            }
            else if (c is ExpressionNode t && t.Get() is CDSType)
            {
                typeNode = t;
            }
        }
        Add();
        return ret;
    }

    /** the entity of a CDSSource node and the parameters passed to it, null for a parenthesized join */
    public static CDSSourceEntity? ReadSourceEntity(ExpressionNode source)
    {
        var children = source.GetChildren();
        var first = children.Count > 0 ? children[0] : null;
        if (first is ExpressionNode fn && fn.Get() is CDSFunction)
        {
            // arguments which are not CDS parameter passing, eg. "=>" with "interval 1 day"
            return new CDSSourceEntity { Kind = "function", Name = fn.GetFirstToken().GetStr(), Token = fn.GetFirstToken() };
        }
        if (first is not ExpressionNode prefixed || prefixed.Get() is not CDSPrefixedName)
        {
            return null;
        }
        var prefixedChildren = prefixed.GetChildren();
        if (prefixedChildren.Count == 0 || prefixedChildren[0] is not ExpressionNode nameNode)
        {
            return null;
        }
        // the parameters of the first entity directly follow its name, later ones belong to path segments
        var list = prefixedChildren.Count > 1 ? prefixedChildren[1] : null;
        var parameters = list is ExpressionNode le && le.Get() is CDSParametersSelect ? FormalParameterNames(le) : new List<ExpressionNode>();
        var path = prefixedChildren.Any(c => c is TokenNode && c.GetFirstToken().GetStr() == ".");
        return new CDSSourceEntity { Kind = path ? "path" : "entity", Name = CompactName(nameNode), Token = nameNode.GetFirstToken(), NameNode = nameNode, Parameters = parameters };
    }

    /** the parameter named by "$parameters.name" or by the obsolete ":name", prefix and name as compact text, the prefix
     * empty for a name without prefix */
    public static string? ParameterReference(string prefix, string name)
    {
        if (JsString.ToUpper(prefix) == "$PARAMETERS")
        {
            return name;
        }
        else if (prefix == "" && name.StartsWith(':'))
        {
            return name.Substring(1);
        }
        return null;
    }

    /** the text of a node without spaces, eg. "/ABC/I_FOO" for a name */
    public static string CompactName(ExpressionNode node)
    {
        return node.ConcatTokens().Replace(" ", "", StringComparison.Ordinal);
    }

    /** in a parameter list, a name followed by ":" or "=>" is a formal parameter, other names are values */
    private static List<ExpressionNode> FormalParameterNames(ExpressionNode list)
    {
        var ret = new List<ExpressionNode>();
        var children = list.GetChildren();
        for (var i = 0; i < children.Count - 1; i++)
        {
            var c = children[i];
            var next = children[i + 1].GetFirstToken().GetStr();
            if (c is ExpressionNode e && e.Get() is CDSName && (next == ":" || next == "="))
            {
                ret.Add(e);
            }
        }
        return ret;
    }
}
