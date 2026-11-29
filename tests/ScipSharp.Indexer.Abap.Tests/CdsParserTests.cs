// Port of abaplint packages/core/test/cds/cds_lexer.ts, test/cds/cds_parser.ts and test/bdef/bdef_parser.ts (MIT, see
// THIRD-PARTY-NOTICES.md of the indexer). The parser cases are extracted into Data/cds-parser-tests.json and
// Data/bdef-parser-tests.json: the source of each case and whether it parses, which @abaplint/core 2.120.126 confirms.
using System.Text.Json;
using ScipSharp.Indexer.Abap.Bdef;
using ScipSharp.Indexer.Abap.Cds;
using ScipSharp.Indexer.Abap.Cds.Expressions;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Nodes;

namespace ScipSharp.Indexer.Abap.Tests;

public class CdsParserTests
{
    private sealed class Case
    {
        public string name { get; set; } = "";
        public string? cds { get; set; }
        public string? bdef { get; set; }
        public bool valid { get; set; }
    }

    private static List<Case> Load(string file) =>
        JsonSerializer.Deserialize<List<Case>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", file)))!;

    private static List<AbstractToken> Lex(string cds) => CDSLexer.Run(new MemoryFile("foobar.ddls.asddls", cds));

    private static ExpressionNode? Parse(string cds, string filename = "v.ddls.asddls") => new CDSParser().Parse(new MemoryFile(filename, cds));

    [Test]
    public async Task ParserSuite()
    {
        var cases = Load("cds-parser-tests.json");
        var failures = new List<string>();
        foreach (var c in cases)
        {
            var parsed = Parse(c.cds!);
            if ((parsed != null) != c.valid)
            {
                failures.Add($"{c.name}: expected {(c.valid ? "a tree" : "no tree")}");
            }
        }

        await Assert.That(cases.Count).IsGreaterThan(300);
        await Assert.That(failures).IsEmpty().Because(string.Join("\n", failures));
    }

    [Test]
    public async Task BdefParserSuite()
    {
        var cases = Load("bdef-parser-tests.json");
        var failures = new List<string>();
        foreach (var c in cases)
        {
            var parsed = new BDEFParser().Parse(new MemoryFile("zfoo.bdef.asbdef", c.bdef!));
            if ((parsed != null) != c.valid)
            {
                failures.Add($"{c.name}: expected {(c.valid ? "a tree" : "no tree")}");
            }
        }

        await Assert.That(cases.Count).IsGreaterThan(15);
        await Assert.That(failures).IsEmpty().Because(string.Join("\n", failures));
    }

    // CDS Parser — data sources: [source, parsed as an entity path, parameters directly after the first name]
    public static IEnumerable<(string Source, bool IsEntity, bool HasParameters)> DataSources() =>
    [
        ("zsource", true, false),
        ("zsource( p_key : 'A' )", true, true),
        ("zi_source( p_key : 'A' )", true, true),
        ("zi_source( p_key => 'A' )", true, true),
        ("/abc/i_foo( p_key : $session.user )", true, true),
        ("series_generate_date( step: 30, from_value: abap.datn'20200101', to_value: abap.datn'20220102' )", true, true),
        ("zi_source( p_key : 'A' )[ field = 'B' ]", true, true),
        ("zsource( p_key : 'A' )[1: field = 'B']", true, true),
        ("zi_source( p_key : 'A' )[1: field = 'B']", true, true),
        ("zsource( p_key : 'A' )._assoc", true, true),
        ("zi_source( p_key : 'A' )._assoc", true, true),
        ("zsource._assoc", true, false),
        ("zsource._assoc( p_key : 'A' )", true, false),
        ("zi_source( p_key => interval 1 day )", false, false),
        ("series_generate_date( date_start => :p_from, increment => interval 1 day )", false, false),
    ];

    [Test]
    [MethodDataSource(nameof(DataSources))]
    public async Task DataSource(string source, bool isEntity, bool hasParameters)
    {
        var parsed = Parse($"define view entity zi_bar as select from {source} as s {{ key s.field }}", "zi_bar.ddls.asddls");
        await Assert.That(parsed).IsNotNull();
        var first = (ExpressionNode)parsed!.FindFirstExpression<CDSSource>()!.GetChildren()[0];
        await Assert.That(first.Get().GetType()).IsEqualTo(isEntity ? typeof(CDSPrefixedName) : typeof(CDSFunction));
        var second = first.GetChildren().Count > 1 ? first.GetChildren()[1] : null;
        await Assert.That(second?.Get() is CDSParametersSelect).IsEqualTo(hasParameters);
    }

    [Test]
    public async Task FromAliasTokenIsKept()
    {
        var parsed = Parse("""define view v as select from t as "=A0" { key t.id }""");
        var sources = parsed!.FindAllExpressionsRecursive<CDSSource>();
        await Assert.That(sources.Count).IsEqualTo(1);
        var alias = sources[0].FindDirectExpression<CDSAs>()!.FindDirectExpression<CDSName>()!;
        await Assert.That(alias.GetFirstToken().GetStr()).IsEqualTo("\"=A0\"");
    }

    [Test]
    public async Task TableEntityFields()
    {
        var parsed = Parse("""
            define table entity T {
              key id : abap.int4 not null;
              @Semantics.text: true
              _rel : association to O on _rel.id = T.id;
            }
            """);
        var fields = parsed!.FindAllExpressionsRecursive<CDSTableField>();
        await Assert.That(fields.Count).IsEqualTo(2);
        await Assert.That(fields.Count(f => f.FindAllExpressionsRecursive<CDSAnnotation>().Count > 0)).IsEqualTo(1);
    }

    // ------------------------------------------------------------------ lexer
    [Test]
    public async Task LexerBasic1()
    {
        var result = Lex("define view zhvamfoocust as select from zhvam_cust {\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(11);
        await Assert.That(result[7].GetStr()).IsEqualTo("{");
        await Assert.That(result[7].GetRow()).IsEqualTo(1);
    }

    [Test]
    public async Task LexerBasic2()
    {
        var result = Lex("define view zhvamfoocust as select from zhvam_cust\n{\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(11);
        await Assert.That(result[7].GetRow()).IsEqualTo(2);
    }

    [Test]
    public async Task LexerBasic3()
    {
        var result = Lex("@VDM.viewType: #BASIC\n\ndefine view zhvamfoocust as select from zhvam_cust\n{\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(16);
        await Assert.That(result[12].GetStr()).IsEqualTo("{");
        await Assert.That(result[12].GetRow()).IsEqualTo(4);
    }

    [Test]
    public async Task LexerSingleLineComment()
    {
        var result = Lex("@VDM.viewType: #BASIC // comment\n\ndefine view zhvamfoocust as select from zhvam_cust\n{\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(17);
        await Assert.That(result[13].GetStr()).IsEqualTo("{");
        await Assert.That(result[13].GetRow()).IsEqualTo(4);
    }

    [Test]
    public async Task LexerMultiLineComment()
    {
        var result = Lex("@VDM.viewType: #BASIC /* comment\nsdfsd\nsdfsd */\n\ndefine view zhvamfoocust as select from zhvam_cust\n{\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(16);
        await Assert.That(result[12].GetStr()).IsEqualTo("{");
        await Assert.That(result[12].GetRow()).IsEqualTo(6);
    }

    [Test]
    public async Task LexerDashComment()
    {
        var result = Lex("@VDM.viewType: #BASIC -- comment\n\ndefine view zhvamfoocust as select from zhvam_cust\n{\n  key foo\n}");
        await Assert.That(result.Count).IsEqualTo(17);
        await Assert.That(result[13].GetRow()).IsEqualTo(4);
        await Assert.That(result[5] is Comment).IsTrue();
        await Assert.That(result[5].GetCol()).IsEqualTo(23);
    }

    [Test]
    [Arguments("=")]
    [Arguments("<")]
    [Arguments(">")]
    public async Task LexerOperatorWithoutSpaces(string op)
    {
        var result = Lex($"when I_asdfsd.Name{op}'' then 2");
        await Assert.That(result.Count).IsEqualTo(8);
        await Assert.That(result[4].GetStr()).IsEqualTo(op);
    }

    [Test]
    public async Task LexerDashDashWithoutWhitespace()
    {
        var result = Lex("foo--comment");
        await Assert.That(result.Count).IsEqualTo(2);
        await Assert.That(result[0] is Identifier).IsTrue();
        await Assert.That(result[1] is Comment).IsTrue();
    }

    [Test]
    [Arguments("'hello'")]
    [Arguments("'he''llo'")]
    public async Task LexerStrings(string cds)
    {
        var result = Lex(cds);
        await Assert.That(result.Count).IsEqualTo(1);
        await Assert.That(result[0] is Identifier).IsTrue();
        await Assert.That(result[0].GetStr()).IsEqualTo(cds);
    }

    [Test]
    public async Task LexerPositionsAreFirstCharacter()
    {
        const string cds = "define view entity zi_foo with parameters p : abap.char(4)\n  /* multi\n     line */ as select from 'str' \"quoted\" // comment\n@Anno: #X -- dashes\nend";
        var lines = cds.Split('\n');
        var result = Lex(cds);
        await Assert.That(result.Count).IsEqualTo(25);
        foreach (var token in result)
        {
            await Assert.That(lines[token.GetRow() - 1].Substring(token.GetCol() - 1, token.GetStr().Length)).IsEqualTo(token.GetStr());
        }
    }

    [Test]
    public async Task LexerStringSpanningLines()
    {
        var result = Lex("a 'b\nc' d");
        await Assert.That(result.Select(t => t.GetStr()).ToList()).IsEquivalentTo(["a", "'b\nc'", "d"]);
        await Assert.That(result[2].GetRow()).IsEqualTo(2);
        await Assert.That(result[2].GetCol()).IsEqualTo(4);
    }
}
