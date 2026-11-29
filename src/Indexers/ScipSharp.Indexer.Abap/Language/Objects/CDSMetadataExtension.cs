// Ported from abaplint packages/core/src/objects/cds_metadata_extension.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Nodes;

namespace ScipSharp.Indexer.Abap.Objects;

public class ParsedMetadataExtension
{
    public ExpressionNode? Tree { get; set; }
}

public class CDSMetadataExtension : AbstractObject
{
    private bool? parserError = null;
    private ParsedMetadataExtension? parsedData = null;

    public CDSMetadataExtension(string name)
        : base(name)
    {
    }

    public override string GetType()
    {
        return "DDLX";
    }

    public override IAllowedNaming GetAllowedNaming()
    {
        return new IAllowedNaming { MaxLength = 40, AllowNamespace = true };
    }

    public override void SetDirty()
    {
        this.parsedData = null;
        this.parserError = null;
        base.SetDirty();
    }

    public bool? HasParserError()
    {
        return this.parserError;
    }

    public override IParseResult Parse(ABAPRelease? _release = null, IReadOnlyList<string>? _globalMacros = null, IRegistry? _reg = null, LanguageVersion? _languageVersion = null)
    {
        if (this.IsDirty() == false)
        {
            return new IParseResult { Updated = false, Runtime = 0 };
        }

        var start = Environment.TickCount64;

        this.parsedData = new ParsedMetadataExtension();

        this.parsedData.Tree = new CDSParser().Parse(this.FindSourceFile());
        if (this.parsedData.Tree == null)
        {
            this.parserError = true;
        }

        this.dirty = false;
        return new IParseResult { Updated = true, Runtime = Environment.TickCount64 - start };
    }

    /// <summary>Not in abaplint (the parsed data is private upstream): the parse tree, null if it does not parse.</summary>
    public ExpressionNode? GetTree()
    {
        this.Parse();
        return this.parsedData?.Tree;
    }

    public IFile? FindSourceFile()
    {
        return this.GetFiles().FirstOrDefault(f => f.GetFilename().EndsWith(".asddlxs", StringComparison.Ordinal) || f.GetFilename().EndsWith(".acds", StringComparison.Ordinal));
    }
}
