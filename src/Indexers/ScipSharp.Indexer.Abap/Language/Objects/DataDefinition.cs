// Ported from abaplint packages/core/src/objects/data_definition.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using System.Text.RegularExpressions;
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Cds.Expressions;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;
using ScipSharp.Indexer.Abap.Statements;
using ScipSharp.Indexer.Abap.Types.Basic;

namespace ScipSharp.Indexer.Abap.Objects;

public class ParsedDataDefinitionField
{
    public bool Key { get; set; }
    public string Name { get; set; }
    /// <summary>the name in the source, if aliased via "as"</summary>
    public string? NameInSource { get; set; }
    public string Prefix { get; set; }
    public List<string> Annotations { get; set; } = new();
}

public class ParsedDataDefinitionParameter
{
    public string Name { get; set; }
    /// <summary>type as written in the source without spaces, eg. "abap.char(10)" or a data element name</summary>
    public string Type { get; set; }
    public List<string> Annotations { get; set; } = new();
}

public class ParsedDataDefinition
{
    public string? SqlViewName { get; set; }
    public string? DefinitionName { get; set; }
    /// <summary>SOURCE_TYPE from the abapGit XML, eg. "W" view entity, "P" projection view, "V" DDIC-based view</summary>
    public string? SourceType { get; set; }
    public string? Description { get; set; }
    public List<ParsedDataDefinitionField> Fields { get; set; } = new();
    public List<ParsedDataDefinitionParameter> Parameters { get; set; } = new();
    public List<(string name, string? @as)> Sources { get; set; } = new();
    public List<(string name, string? @as)> Associations { get; set; } = new();
    public List<(string name, string? @as)> Relations { get; set; } = new();
    /// <summary>Not in abaplint: the entity of "as projection on", null for other definitions.</summary>
    public (string name, string? @as)? ProjectionBase { get; set; }
    public ExpressionNode? Tree { get; set; }
}

public class DataDefinition : AbstractObject, IParseTypeObject
{
    private bool? parserError = null;
    private ParsedDataDefinition? parsedData = null;
    private AbstractType? typeCache = null;
    private ParsedDataDefinition? typeCacheData = null;
    private bool typeInProgress = false;

    public DataDefinition(string name) : base(name)
    {
    }

    public override string GetType()
    {
        return "DDLS";
    }

    public override IAllowedNaming GetAllowedNaming()
    {
        return new IAllowedNaming { MaxLength = 40, AllowNamespace = true };
    }

    public string? GetSQLViewName()
    {
        this.Parse();
        return this.parsedData?.SqlViewName;
    }

    public string? GetDefinitionName()
    {
        this.Parse();
        return this.parsedData?.DefinitionName;
    }

    /** SOURCE_TYPE from the abapGit XML, eg. "W" view entity, "P" projection view, "V" DDIC-based view */
    public string? GetSourceType()
    {
        this.Parse();
        return this.parsedData?.SourceType;
    }

    public override string? GetDescription()
    {
        this.Parse();
        return this.parsedData?.Description;
    }

    public AbstractType ParseType(IRegistry reg)
    {
        this.Parse();
        if (this.typeCache == null || this.typeCacheData != this.parsedData)
        {
            // Not in abaplint: entities selecting from each other recursed until the stack ran out, a definition
            // reached again while its type is determined is void
            if (this.typeInProgress)
            {
                return VoidType.Get("DDLS:recursive:" + this.GetName());
            }
            this.typeInProgress = true;
            try
            {
                this.typeCacheData = this.parsedData;
                this.typeCache = new CDSDetermineTypes().ParseType(reg, this.parsedData!, this.GetName());
            }
            catch (Exception e) when (e is not InsufficientExecutionStackException)
            {
                // Not in abaplint: eg. a duplicate element name, StructureType throws
                this.typeCache = VoidType.Get("DDLS:error:" + this.GetName());
            }
            finally
            {
                this.typeInProgress = false;
            }
        }
        return this.typeCache;
    }

    public ParsedDataDefinition? GetParsedData()
    {
        return this.parsedData;
    }

    public List<(string name, string? @as)>? ListSources()
    {
        this.Parse();
        return this.parsedData?.Sources;
    }

    public override void SetDirty()
    {
        this.parsedData = null;
        this.typeCache = null;
        this.typeCacheData = null;
        this.parserError = null;
        base.SetDirty();
    }

    public IFile? FindSourceFile()
    {
        return this.GetFiles().FirstOrDefault(f => f.GetFilename().EndsWith(".asddls", StringComparison.Ordinal) || f.GetFilename().EndsWith(".acds", StringComparison.Ordinal));
    }

    public bool? HasParserError()
    {
        return this.parserError;
    }

    public List<string> ListKeys()
    {
        this.Parse();

        var ret = new List<string>();
        foreach (var field in this.parsedData?.Fields ?? new List<ParsedDataDefinitionField>())
        {
            if (field.Key == true)
            {
                ret.Add(field.Name);
            }
        }
        return ret;
    }

    public override IParseResult Parse(ABAPRelease? _release = null, IReadOnlyList<string>? _globalMacros = null, IRegistry? _reg = null, LanguageVersion? _languageVersion = null)
    {
        if (this.IsDirty() == false)
        {
            return new IParseResult { Updated = false, Runtime = 0 };
        }

        var start = Environment.TickCount64;

        var ddls = this.ParseRaw2()?["abapGit"]?["asx:abap"]?["asx:values"]?["DDLS"];
        var sourceType = ddls?["SOURCE_TYPE"]?.Text;
        this.parsedData = new ParsedDataDefinition
        {
            SqlViewName = null,
            DefinitionName = null,
            SourceType = sourceType?.Trim(),
            Description = null,
        };

        this.parsedData.Tree = new CDSParser().Parse(this.FindSourceFile());
        var leadingAnnotations = this.FindLeadingAnnotations(this.parsedData.Tree);
        this.FindSQLViewName(leadingAnnotations);
        this.parsedData.Description = this.FindDescription(leadingAnnotations, ddls?["DDTEXT"]?.Text);
        if (this.parsedData.Tree != null)
        {
            foreach (var c in this.parsedData.Tree.GetChildren())
            {
                if (c.Get() is CDSAnnotation)
                {
                    continue;
                }
                if (c is ExpressionNode e)
                {
                    this.parsedData.DefinitionName = e.FindFirstExpression<CDSName>()?.ConcatTokens().Replace(" ", "", StringComparison.Ordinal);
                    break;
                }
            }
            this.FindParameters(this.parsedData.Tree);
            this.FindSourcesAndRelations(this.parsedData.Tree);
            this.FindFieldNames(this.parsedData.Tree);
        }
        else
        {
            this.parserError = true;
        }

        this.dirty = false;
        return new IParseResult { Updated = true, Runtime = Environment.TickCount64 - start };
    }

    public ExpressionNode? GetTree()
    {
        return this.parsedData?.Tree;
    }

    //////////

    /** annotations before the entity definition, ie. not the ones on elements or parameters */
    private List<ExpressionNode> FindLeadingAnnotations(ExpressionNode? tree)
    {
        if (tree != null)
        {
            return tree.FindDirectExpressions<CDSAnnotation>();
        }
        var file = this.FindSourceFile();
        if (file == null)
        {
            return new List<ExpressionNode>();
        }
        // Keep header annotations available even when the definition body cannot be parsed.
        var tokens = CDSLexer.Run(file).Where(t => t is not Comment).ToList();
        if (tokens.Count > CDSParser.MaxTokens)
        {
            return new List<ExpressionNode>();
        }
        var leadingAnnotations = Combi.Seq(Combi.StarPrio(Combi.Expr<CDSAnnotation>()), Combi.StarPrio(Combi.Regex(@".*")));
        return Combi.Run(leadingAnnotations, tokens, Versions.DefaultRelease)
            ?.OfType<ExpressionNode>().Where(n => n.Get() is CDSAnnotation).ToList() ?? new List<ExpressionNode>();
    }

    /** values of the leading annotations with the given name, as written in the source */
    private List<string> FindLeadingAnnotationValues(List<ExpressionNode> annotations, string name)
    {
        var ret = new List<string>();
        foreach (var annotation in annotations)
        {
            var tokens = annotation.GetTokens().Select(t => t.GetStr()).ToList();
            var colon = tokens.IndexOf(":");
            if (colon >= 0 && string.Concat(tokens.Take(colon)) == name)
            {
                ret.Add(string.Join(" ", tokens.Skip(colon + 1)));
            }
        }
        return ret;
    }

    private void FindSQLViewName(List<ExpressionNode> annotations)
    {
        foreach (var value in this.FindLeadingAnnotationValues(annotations, "@AbapCatalog.sqlViewName"))
        {
            var match = Regex.Match(value, @"^'([\w/]+)'$", RegexOptions.ECMAScript);
            if (match.Success)
            {
                this.parsedData!.SqlViewName = JsString.ToUpper(match.Groups[1].Value);
                return;
            }
        }
    }

    /** entity level EndUserText.label annotation, with fallback to DDTEXT from the abapGit XML */
    private string? FindDescription(List<ExpressionNode> annotations, string? ddtext)
    {
        foreach (var value in this.FindLeadingAnnotationValues(annotations, "@EndUserText.label"))
        {
            var match = Regex.Match(value, @"^'([\s\S]*)'$", RegexOptions.ECMAScript);
            if (match.Success)
            {
                return Regex.Replace(match.Groups[1].Value, @"\\(['\\])", "$1");
            }
        }
        return ddtext != null && ddtext != "" ? ddtext : null;
    }

    private void FindFieldNames(ExpressionNode tree)
    {
        var expr = tree.FindFirstExpression<CDSSelect>();
        if (expr == null)
        {
            expr = tree.FindFirstExpression<CDSAnnotate>();
        }
        if (expr == null)
        {
            expr = tree.FindFirstExpression<CDSDefineProjection>();
        }

        foreach (var e in expr?.FindDirectExpressions<CDSElement>() ?? new List<ExpressionNode>())
        {
            var prefix = "";
            string? nameInSource = null;
            var found = e.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>();
            var list = e.FindDirectExpression<CDSPrefixedName>()?.FindAllExpressions<CDSName>();
            if (list != null)
            {
                var tokens = e.GetAllTokens().Select(t => t.GetUpperStr()).ToList();
                var redirected = tokens.Where((t, i) => t == "REDIRECTED" && i + 1 < tokens.Count && tokens[i + 1] == "TO").Any();
                if (list.Count > 1 && redirected == false)
                {
                    // "prefix.field" is looked up as "field" in "prefix", also when aliased via "as"
                    prefix = list[0].ConcatTokens();
                    nameInSource = list[list.Count - 1].ConcatTokens();
                }
                else if (list.Count == 1 && redirected == false)
                {
                    // unprefixed "field" is looked up in the sources, also when aliased via "as"
                    nameInSource = list[0].ConcatTokens();
                }
                if (found == null && list.Count > 0)
                {
                    found = redirected == true ? list[0] : list[list.Count - 1];
                }
            }
            if (found == null)
            {
                // typed virtual element: VIRTUAL <name> : <type>
                if (e.FindDirectTokenByText("VIRTUAL") != null)
                {
                    found = e.FindFirstExpression<CDSName>();
                }
            }
            if (found == null)
            {
                continue;
            }

            var name = found.ConcatTokens();
            var nameUpper = JsString.ToUpper(name);
            if (this.parsedData!.Associations.Any(a =>
                JsString.ToUpper(a.name) == nameUpper || JsUtils.ToUpper(a.@as) == nameUpper))
            {
                continue;
            }

            var annotations = new List<string>();
            foreach (var a in e.FindDirectExpressions<CDSAnnotation>())
            {
                annotations.Add(a.ConcatTokens());
            }

            this.parsedData!.Fields.Add(new ParsedDataDefinitionField
            {
                Name = name,
                NameInSource = nameInSource,
                Annotations = annotations,
                Prefix = prefix,
                Key = e.FindDirectTokenByText("KEY") != null,
            });
        }
    }

    private void FindParameters(ExpressionNode tree)
    {
        if (tree.Get() is CDSExtendView)
        {
            return;
        }
        var withParameters = tree.FindDirectExpression<CDSWithParameters>();
        if (withParameters == null)
        {
            return;
        }
        foreach (var p in CdsNodes.ReadParameterDeclarations(withParameters))
        {
            this.parsedData!.Parameters.Add(new ParsedDataDefinitionParameter { Name = p.Name, Type = p.Type, Annotations = p.Annotations });
        }
    }

    /** the name of the entity, a path expression as written, eg. "I_FOO._ASSOC", as its target is not resolved */
    private string SourceName(ExpressionNode source)
    {
        var entity = CdsNodes.ReadSourceEntity(source);
        if (entity != null && entity.Kind != "path")
        {
            return JsString.ToUpper(entity.Name);
        }
        var children = source.GetChildren();
        var first = children.Count > 0 ? children[0] as IExpressionOrTokenNode : null;
        var text = first == null ? "" : JsString.ToUpper(first.ConcatTokens()).Replace(" ", "", StringComparison.Ordinal);
        return text != "" ? text : "ERROR";
    }

    /** the tokens of a relation without its "as" part, for namespace-prefixed names like /PF1/C_VH_TRANSTYPE
     * getFirstToken() only yields "/" */
    private static string RelationName(ExpressionNode e)
    {
        var asNode = e.FindDirectExpression<CDSAs>();
        var asTokenSet = new HashSet<(int, int)>(
            asNode != null ? asNode.GetTokens().Select(t => (t.GetStart().GetRow(), t.GetStart().GetCol())) : []);
        var name = string.Concat(e.GetTokens()
            .Where(t => !asTokenSet.Contains((t.GetStart().GetRow(), t.GetStart().GetCol())))
            .Select(t => t.GetStr()));
        return name != "" ? name : "ERROR";
    }

    private void FindSourcesAndRelations(ExpressionNode tree)
    {
        foreach (var e in tree.FindAllExpressions<CDSSource>())
        {
            var name = this.SourceName(e);
            var @as = e.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()?.ConcatTokens();
            this.parsedData!.Sources.Add((name, @as == null ? null : JsString.ToUpper(@as)));
        }

        // Not in abaplint: the entity a projection is defined on, the types of its elements are looked up there
        if (tree.Get() is CDSDefineProjection)
        {
            var on = ProjectionBase(tree);
            if (on != null)
            {
                var @as = tree.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()?.ConcatTokens();
                this.parsedData!.ProjectionBase = (JsString.ToUpper(CdsNodes.CompactName(on)), @as == null ? null : JsString.ToUpper(@as));
            }
        }

        foreach (var e in tree.FindAllExpressions<CDSRelation>())
        {
            var name = RelationName(e);
            var @as = e.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()?.GetFirstToken().GetStr();
            this.parsedData!.Relations.Add((name, @as));
        }

        foreach (var e in tree.FindAllExpressions<CDSAssociation>())
        {
            var j = e.FindDirectExpression<CDSRelation>();
            if (j == null)
            {
                continue;
            }
            // CDSRelation: seq(opt(/NS/), entityName, opt(CDSAs))
            var name = RelationName(j);
            var @as = j.FindDirectExpression<CDSAs>()?.FindDirectExpression<CDSName>()?.GetFirstToken().GetStr();
            this.parsedData!.Associations.Add((name, @as));
        }
    }

    /// <summary>Not in abaplint: the CDSName after "AS PROJECTION ON" of a projection view.</summary>
    public static ExpressionNode? ProjectionBase(ExpressionNode projection)
    {
        var children = projection.GetChildren();
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TokenNode t && t.GetFirstToken().GetUpperStr() == "ON"
                && i + 1 < children.Count && children[i + 1] is ExpressionNode n && n.Get() is CDSName)
            {
                return n;
            }
        }
        return null;
    }
}
