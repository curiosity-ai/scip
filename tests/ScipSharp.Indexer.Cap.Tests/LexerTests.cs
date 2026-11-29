using ScipSharp.Indexer.Cap.Lexing;

namespace ScipSharp.Indexer.Cap.Tests;

public class LexerTests
{
    private static List<Token> Lex(string text) => CdsLexer.Tokenize(text);

    [Test]
    public async Task SkipsCommentsAndKeepsDocComments()
    {
        var tokens = Lex("""
            // line comment
            /* block */ /** The doc
              * of Books. */
            entity Books {}
            """);
        await Assert.That(tokens[0].Value).IsEqualTo("entity");
        await Assert.That(tokens[0].Doc).IsEqualTo("The doc\nof Books.");
        await Assert.That(tokens[1].Doc).IsNull();
    }

    [Test]
    public async Task EmptyDocCommentIsIgnored()
    {
        var tokens = Lex("/**/ entity X");
        await Assert.That(tokens[0].Doc).IsNull();
    }

    [Test]
    public async Task ReadsStringsWithDoubledQuotes()
    {
        var tokens = Lex("'it''s' x'0A' date'2024-01-01'");
        await Assert.That(tokens.Take(3).Select(t => t.Kind)).IsEquivalentTo([TokenKind.String, TokenKind.String, TokenKind.String]);
        await Assert.That(tokens[0].Value).IsEqualTo("it's");
        await Assert.That(tokens[2].Value).IsEqualTo("2024-01-01");
    }

    [Test]
    public async Task ReadsBacktickStrings()
    {
        var tokens = Lex("`a\\`b` ```multi\nline```");
        await Assert.That(tokens[0].Value).IsEqualTo("a`b");
        await Assert.That(tokens[1].Value).IsEqualTo("multi\nline");
        await Assert.That(tokens[2].IsEof).IsTrue();
    }

    [Test]
    public async Task ReadsDelimitedIdentifiers()
    {
        var tokens = Lex("![select] ![a]]b] \"old style\"");
        await Assert.That(tokens.Take(3).All(t => t.Kind == TokenKind.DelimitedIdentifier)).IsTrue();
        await Assert.That(tokens[0].Value).IsEqualTo("select");
        await Assert.That(tokens[1].Value).IsEqualTo("a]b");
        await Assert.That(tokens[2].Value).IsEqualTo("old style");
        await Assert.That(tokens[0].Start).IsEqualTo(0);
        await Assert.That(tokens[0].End).IsEqualTo(9);
    }

    [Test]
    public async Task ReadsNumbersAndCardinalities()
    {
        var tokens = Lex("1.5e3 [0..1] 42");
        await Assert.That(tokens.Select(t => t.Value).ToArray()).IsEquivalentTo(new[] { "1.5e3", "[", "0", "..", "1", "]", "42", "" });
    }

    [Test]
    public async Task ReadsIdentifiersWithDollarAndUnicode()
    {
        var tokens = Lex("$self $user.id Bücher");
        await Assert.That(tokens[0].Value).IsEqualTo("$self");
        await Assert.That(tokens[1].Value).IsEqualTo("$user");
        await Assert.That(tokens[4].Value).IsEqualTo("Bücher");
    }

    [Test]
    public async Task MultiCharacterPunctuation()
    {
        var tokens = Lex("a || b <= c != d ... e");
        await Assert.That(tokens.Where(t => t.Kind == TokenKind.Punctuation).Select(t => t.Value).ToArray()).IsEquivalentTo(new[] { "||", "<=", "!=", "..." });
    }

    [Test]
    public async Task UnterminatedConstructsDoNotThrow()
    {
        foreach (var text in new[] { "'abc", "/* never closed", "![abc", "`abc", "\"abc", "/**" })
        {
            var tokens = Lex(text);
            await Assert.That(tokens[^1].IsEof).IsTrue();
        }
    }
}
