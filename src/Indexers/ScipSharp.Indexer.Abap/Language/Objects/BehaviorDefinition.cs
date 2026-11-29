// Ported from abaplint packages/core/src/objects/behavior_definition.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using System.Text.RegularExpressions;
using ScipSharp.Indexer.Abap.Bdef;
using ScipSharp.Indexer.Abap.Bdef.Expressions;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Nodes;

namespace ScipSharp.Indexer.Abap.Objects;

public class ParsedBehaviorDefinition
{
    /// <summary>entities defined in the behavior definition, alias is null if not specified</summary>
    public List<(string name, string? alias)> Entities { get; set; } = new();
    public ExpressionNode? Tree { get; set; }
}

public class BehaviorDefinition : AbstractObject
{
    private ParsedBehaviorDefinition? parsedData = null;

    public BehaviorDefinition(string name)
        : base(name)
    {
    }

    public override string GetType()
    {
        return "BDEF";
    }

    public override IAllowedNaming GetAllowedNaming()
    {
        // todo, verify
        return new IAllowedNaming { MaxLength = 30, AllowNamespace = true };
    }

    public override void SetDirty()
    {
        this.parsedData = null;
        base.SetDirty();
    }

    public IFile? FindSourceFile()
    {
        return this.GetFiles().FirstOrDefault(f => f.GetFilename().EndsWith(".asbdef", StringComparison.Ordinal));
    }

    public override IParseResult Parse(ABAPRelease? _release = null, IReadOnlyList<string>? _globalMacros = null, IRegistry? _reg = null, LanguageVersion? _languageVersion = null)
    {
        if (this.IsDirty() == false && this.parsedData != null)
        {
            return new IParseResult { Updated = false, Runtime = 0 };
        }

        var start = Environment.TickCount64;
        var tree = new BDEFParser().Parse(this.FindSourceFile());
        this.parsedData = new ParsedBehaviorDefinition
        {
            Entities = tree != null ? this.FindEntities(tree) : this.FindEntitiesFallback(),
            Tree = tree,
        };

        this.dirty = false;
        return new IParseResult { Updated = true, Runtime = Environment.TickCount64 - start };
    }

    public ExpressionNode? GetTree()
    {
        this.Parse();
        return this.parsedData?.Tree;
    }

    public bool HasParserError()
    {
        return this.FindSourceFile() != null && this.GetTree() == null;
    }

    public List<(string name, string? alias)> ListEntities()
    {
        this.Parse();
        return this.parsedData!.Entities;
    }

    /// <summary>finds the entity name for a given alias, null if the alias is not defined</summary>
    public string? FindEntityNameByAlias(string alias)
    {
        var upper = JsString.ToUpper(alias);
        foreach (var entity in this.ListEntities())
        {
            if (JsUtils.ToUpper(entity.alias) == upper)
            {
                return entity.name;
            }
        }
        return null;
    }

    /////////////////////////

    private List<(string name, string? alias)> FindEntities(ExpressionNode tree)
    {
        var ret = new List<(string name, string? alias)>();
        foreach (var define in tree.FindDirectExpressions<BDEFDefineBehavior>())
        {
            var name = define.FindDirectExpression<BDEFName>();
            if (name == null)
            {
                continue;
            }
            var alias = define.FindDirectExpression<BDEFAlias>()?.FindDirectExpression<BDEFName>();
            ret.Add((name.ConcatTokens().Replace(" ", "", StringComparison.Ordinal), alias?.ConcatTokens().Replace(" ", "", StringComparison.Ordinal)));
        }
        return ret;
    }

    /// <summary>used if the source cannot be parsed</summary>
    private List<(string name, string? alias)> FindEntitiesFallback()
    {
        var ret = new List<(string name, string? alias)>();
        var raw = this.FindSourceFile()?.GetRaw();
        if (raw == null)
        {
            return ret;
        }

        // BDEF uses "//" for line comments
        var stripped = JsUtils.RegexReplace(raw, @"\/\/.*$", "", RegexOptions.ECMAScript | RegexOptions.Multiline);
        // eg. "define behavior for ZI_Booking alias Booking", also "define abstract behavior for ..."
        var regex = new Regex(@"\bdefine\s+(?:\w+\s+)*?behavior\s+for\s+([\w/]+)(?:\s+alias\s+(\w+))?", RegexOptions.ECMAScript | RegexOptions.IgnoreCase);
        foreach (Match match in regex.Matches(stripped))
        {
            ret.Add((match.Groups[1].Value, match.Groups[2].Success ? match.Groups[2].Value : null));
        }

        return ret;
    }
}
