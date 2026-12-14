using static ScipSharp.Indexer.Cap.Tests.TestSupport;

namespace ScipSharp.Indexer.Cap.Tests;

/// <summary>
/// The roles the indexer adds to references: <see cref="SymbolRole.ReadAccess"/> on the entity a query or projection reads.
/// Each test looks at the references spanning exactly one name and checks their roles, and that other uses carry none.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;

    private const string Model = """
        namespace my;
        entity Authors { key ID : Integer; name : String; }
        entity Books { key ID : Integer; title : String; author : Association to Authors; }
        entity Orders { key ID : Integer; book : Association to Books; }
        entity BookTitles as select from Books { ID, title } where exists (select from Orders where book.ID = Books.ID);
        entity WithAuthor as select from Books as B left join Authors as A on A.ID = B.author.ID { B.ID, A.name };
        entity BookAuthors as select from Books:author { name };
        entity Report as select from BookTitles { title } union select from Authors { name as title };
        type Title : type of Books:title;
        service Catalog {
          entity Books as projection on my.Books;
          @readonly entity Writers as projection on my.Authors excluding { name };
        }
        annotate Catalog.Books with @title: 'Books';
        """;

    [Test]
    public async Task TheModelIsClean() => await Assert.That(Lint(IndexCds(Model))).IsEmpty();

    [Test]
    public async Task SelectFromReadsItsEntities()
    {
        // select from Books, from Orders in the sub-query, from Books … join Authors, the second query of a union
        await Assert.That(RolesOf("select from Orders", "Orders")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("select from Books { ID", "Books")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("select from Books as B", "Books")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("join Authors", "Authors")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("select from BookTitles", "BookTitles")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("union select from Authors", "Authors")).IsEquivalentTo(new[] { Read });
    }

    [Test]
    public async Task ProjectionsReadTheirEntity()
    {
        await Assert.That(RolesOf("projection on my.Books", "Books")).IsEquivalentTo(new[] { Read });
        await Assert.That(RolesOf("projection on my.Authors", "Authors")).IsEquivalentTo(new[] { Read });
        // the namespace qualifier is not read
        await Assert.That(RolesOf("projection on my.Books", "my")).IsEquivalentTo(new[] { 0 });
    }

    [Test]
    public async Task OtherUsesHaveNoAccess()
    {
        // an association target, a type of, an alias, a path in an expression, an annotate target, an association path source
        await Assert.That(RolesOf("Association to Authors", "Authors").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("Association to Books", "Books").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("type of Books:title", "Books").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("= Books.ID", "Books").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("as B left", "B").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("annotate Catalog.Books", "Books").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("from Books:author", "Books").All(r => r == 0)).IsTrue();
        await Assert.That(RolesOf("from Books:author", "author").All(r => r == 0)).IsTrue();
    }

    /// <summary>The roles of the references spanning <paramref name="name"/> inside the first occurrence of <paramref name="context"/>.</summary>
    private static List<int> RolesOf(string context, string name)
    {
        var at = Model.IndexOf(context, StringComparison.Ordinal);
        var offset = at + context.IndexOf(name, StringComparison.Ordinal);
        var index = IndexCds(Model);
        var line = Model[..offset].Count(c => c == '\n');
        var col = offset - (Model.LastIndexOf('\n', offset - 1) + 1);
        return [.. index.Documents.Single().Occurrences
            .Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0 && o.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col && r.EndCharacter == col + name.Length)
            .Select(o => o.SymbolRoles)];
    }
}
