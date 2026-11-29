using ScipSharp.Indexer.Cap.Syntax;

namespace ScipSharp.Indexer.Cap.Tests;

public class ParserTests
{
    private static CdsFile Parse(string text) => CdsParser.Parse(text);

    [Test]
    public async Task ParsesNamespaceAndUsings()
    {
        var f = Parse("""
            namespace my.bookshop;
            using { Currency, sap.common.Countries as C, sap.x.* } from '@sap/cds/common';
            using my.other.Thing as T from './other';
            using from './srv';
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        await Assert.That(f.Namespace!.Name.Text).IsEqualTo("my.bookshop");
        var usings = f.Usings.ToList();
        await Assert.That(usings.Count).IsEqualTo(3);
        await Assert.That(usings[0].Items.Select(i => (i.Name.Text, i.Alias?.Text, i.Wildcard)).ToArray())
            .IsEquivalentTo(new (string, string?, bool)[] { ("Currency", null, false), ("sap.common.Countries", "C", false), ("sap.x", null, true) });
        await Assert.That(usings[0].From).IsEqualTo("@sap/cds/common");
        await Assert.That(usings[1].Items[0].Alias!.Text).IsEqualTo("T");
        await Assert.That(usings[2].Items).IsEmpty();
        await Assert.That(usings[2].From).IsEqualTo("./srv");
    }

    [Test]
    public async Task ParsesEntityWithIncludesAndElements()
    {
        var f = Parse("""
            /** Books */
            @title: 'Books'
            entity Books : cuid, managed {
              key ID : Integer;
              title  : localized String(111) @mandatory;
              author : Association to Authors;
              books  : Association to many Books on books.author = $self;
              items  : Composition of many { key pos : Integer; };
              virtual flag : Boolean;
              calc   : Integer = stock * 2;
              office { floor : String; room : String; }
              last   : String
            }
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var e = (DefinitionStatement)f.Statements.Single();
        await Assert.That(e.Kind).IsEqualTo(DefinitionKind.Entity);
        await Assert.That(e.Doc).IsEqualTo("Books");
        await Assert.That(e.Annotations.Single().NameText).IsEqualTo("title");
        await Assert.That(e.Includes.Select(i => i.Text).ToArray()).IsEquivalentTo(new[] { "cuid", "managed" });
        var elements = e.Elements!;
        await Assert.That(elements.Select(x => x.Name.Text).ToArray()).IsEquivalentTo(new[] { "ID", "title", "author", "books", "items", "flag", "calc", "office", "last" });
        await Assert.That(elements[0].IsKey).IsTrue();
        await Assert.That(elements[1].IsLocalized).IsTrue();
        await Assert.That(elements[1].Annotations.Single().NameText).IsEqualTo("mandatory");
        await Assert.That(elements[3].Type is AssociationType { IsMany: true, On: not null }).IsTrue();
        await Assert.That(elements[4].StructElements!.Single().Name.Text).IsEqualTo("pos");
        await Assert.That(elements[5].IsVirtual).IsTrue();
        await Assert.That(elements[6].Value).IsNotNull();
        await Assert.That(elements[7].StructElements!.Count).IsEqualTo(2);
    }

    [Test]
    public async Task KeywordsAreValidNames()
    {
        var f = Parse("""
            entity aspect { key : String; type : String; entity : Association to aspect; order : Integer; }
            entity Order { key ID : Integer; }
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var e = (DefinitionStatement)f.Statements[0];
        await Assert.That(e.Name.Text).IsEqualTo("aspect");
        await Assert.That(e.Elements!.Select(x => x.Name.Text).ToArray()).IsEquivalentTo(new[] { "key", "type", "entity", "order" });
    }

    [Test]
    public async Task ParsesProjectionsWithColumns()
    {
        var f = Parse("""
            service S {
              entity Books as projection on my.Books { *, author.name as authorName, genre : redirected to Genres, author { name } }
                excluding { descr } where stock > 0 actions { action order(qty : Integer) returns Books; };
            }
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var svc = (DefinitionStatement)f.Statements.Single();
        var books = (DefinitionStatement)svc.Body!.Single();
        var q = (SelectQuery)books.Query!;
        await Assert.That(q.IsProjection).IsTrue();
        await Assert.That(q.Sources.Single().Entity!.Text).IsEqualTo("my.Books");
        await Assert.That(q.Columns!.Select(c => c.Kind).ToArray()).IsEquivalentTo(new[] { ColumnKind.Star, ColumnKind.Expression, ColumnKind.Expression, ColumnKind.Expand });
        await Assert.That(q.Columns![1].Alias!.Text).IsEqualTo("authorName");
        await Assert.That(q.Columns![2].RedirectedTo!.Text).IsEqualTo("Genres");
        await Assert.That(q.Excluding.Single().Text).IsEqualTo("descr");
        await Assert.That(q.Clauses.Count).IsEqualTo(1);
        await Assert.That(books.Actions.Single().Parameters.Single().Name.Text).IsEqualTo("qty");
    }

    [Test]
    public async Task ParsesSelectsWithJoinsAndSubqueries()
    {
        var f = Parse("""
            view V as select from Books as b left outer join Authors as a on b.author_ID = a.ID {
              key b.ID, a.name, (select count(*) from Pages where book = b.ID) as pages : Integer,
              case when b.stock > 10 then 'many' else 'few' end as amount
            } where exists b.pages[no > 1] group by b.ID, a.name having count(*) > 1 order by a.name desc limit 10 offset 5;
            entity U as select from A { x } union all select from B { x };
            entity Q as select a, b from T where c = 1;
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var v = (SelectQuery)((DefinitionStatement)f.Statements[0]).Query!;
        await Assert.That(v.Sources.Count).IsEqualTo(2);
        await Assert.That(v.Sources[1].On).IsNotNull();
        await Assert.That(v.Sources[1].Alias!.Text).IsEqualTo("a");
        await Assert.That(v.Columns!.Count).IsEqualTo(4);
        await Assert.That(v.Columns![0].IsKey).IsTrue();
        await Assert.That(((DefinitionStatement)f.Statements[1]).Query is SetQuery).IsTrue();
        var q = (SelectQuery)((DefinitionStatement)f.Statements[2]).Query!;
        await Assert.That(q.Columns!.Count).IsEqualTo(2);
        await Assert.That(q.Sources.Single().Entity!.Text).IsEqualTo("T");
    }

    [Test]
    public async Task ParsesTypesEventsActionsAndEnums()
    {
        var f = Parse("""
            type Price : Decimal(9,2);
            type Status : String enum { open = 'O'; closed = 'C'; unknown; }
            type Address { street : String; }
            type Derived : Address { city : String; }
            type Ref : type of Books:title;
            type Tags : many String;
            event Ordered : { book : Books:ID; }
            action submit(book : Books:ID, quantity : Integer not null default 1) returns { id : UUID };
            function list() returns many Books;
            annotation MyAnno : String;
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var defs = f.Statements.Cast<DefinitionStatement>().ToList();
        await Assert.That(defs.Select(d => d.Kind).ToArray()).IsEquivalentTo(new[]
        {
            DefinitionKind.Type, DefinitionKind.Type, DefinitionKind.Type, DefinitionKind.Type, DefinitionKind.Type, DefinitionKind.Type,
            DefinitionKind.Event, DefinitionKind.Action, DefinitionKind.Function, DefinitionKind.Annotation,
        });
        await Assert.That(defs[1].Enum!.Select(e => e.Name.Text).ToArray()).IsEquivalentTo(new[] { "open", "closed", "unknown" });
        await Assert.That(defs[2].Elements!.Count).IsEqualTo(1);
        await Assert.That(defs[3].Includes.Single().Text).IsEqualTo("Address");
        await Assert.That(defs[4].Type is NamedType { IsTypeOf: true }).IsTrue();
        await Assert.That(((NamedType)defs[4].Type!).Name.ElementPath.Single().Text).IsEqualTo("title");
        await Assert.That(defs[5].Type is Syntax.ArrayType).IsTrue();
        await Assert.That(defs[7].Action!.Parameters.Count).IsEqualTo(2);
        await Assert.That(defs[7].Action!.Returns is StructType).IsTrue();
        await Assert.That(defs[8].Action!.Returns is Syntax.ArrayType).IsTrue();
    }

    [Test]
    public async Task ParsesExtendAndAnnotate()
    {
        var f = Parse("""
            extend Books with cuid, managed;
            extend Books with { rating : Integer; }
            extend Orders:Items with { book : Association to Books; }
            extend service S with { entity X as projection on Y; }
            extend projection S.Books with columns { 1 as one : Integer }
            extend entity Books with actions { action promote(); }
            annotate S.Books with @(UI.LineItem: [{ Value: title }]) {
              title @Common.Label: 'Title';
              struct { sub @x; }
            } actions { promote @Core.OperationAvailable: ($self.stock > 0) (p @title: 'P'); };
            annotate Books:title with @title: 'T';
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var ext = f.Statements.OfType<ExtendStatement>().ToList();
        await Assert.That(ext.Count).IsEqualTo(6);
        await Assert.That(ext[0].Includes.Select(i => i.Text).ToArray()).IsEquivalentTo(new[] { "cuid", "managed" });
        await Assert.That(ext[1].Elements.Single().Name.Text).IsEqualTo("rating");
        await Assert.That(ext[2].Target.ElementPath.Single().Text).IsEqualTo("Items");
        await Assert.That(ext[3].Definitions.Count).IsEqualTo(1);
        await Assert.That(ext[4].Columns.Single().Alias!.Text).IsEqualTo("one");
        await Assert.That(ext[5].Actions.Single().Name.Text).IsEqualTo("promote");
        var ann = f.Statements.OfType<AnnotateStatement>().ToList();
        await Assert.That(ann[0].Annotations.Single().NameText).IsEqualTo("UI.LineItem");
        await Assert.That(ann[0].Elements.Select(e => e.Name.Text).ToArray()).IsEquivalentTo(new[] { "title", "struct" });
        await Assert.That(ann[0].Elements[1].Elements.Single().Name.Text).IsEqualTo("sub");
        await Assert.That(ann[0].Actions.Single().Parameters.Single().Name.Text).IsEqualTo("p");
        await Assert.That(ann[1].Target.ElementPath.Single().Text).IsEqualTo("title");
    }

    [Test]
    public async Task ParsesAnnotatedActionReturns()
    {
        var f = Parse("""
            annotate E actions { A returns { @anno field; }; }
            annotate F {} actions { B (p @x) returns { @anno field; }; }
            entity G {}
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        await Assert.That(f.Statements.OfType<AnnotateStatement>().SelectMany(a => a.Actions).Select(a => a.Name.Text).ToArray()).IsEquivalentTo(new[] { "A", "B" });
        await Assert.That(f.Statements.OfType<DefinitionStatement>().Single().Name.Text).IsEqualTo("G");
    }

    [Test]
    public async Task ParsesAnnotationValues()
    {
        var f = Parse("""
            @UI.LineItem #qualified : [ { $Type: 'UI.DataField', Value: author.name, ![@UI.Importance]: #High }, ... ]
            @assert.range: [1, -5]
            @Core.Computed
            @(restrict: [{ grant: 'READ', where: 'createdBy = $user' }], cds.persistence: { table, skip: false })
            @Common.FieldControl: (stock > 0 ? #ReadOnly : #Optional)
            entity X {}
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var e = (DefinitionStatement)f.Statements.Single();
        await Assert.That(e.Annotations.Select(a => a.NameText).ToArray())
            .IsEquivalentTo(new[] { "UI.LineItem.#qualified", "assert.range", "Core.Computed", "restrict", "cds.persistence", "Common.FieldControl" });
        var array = (ArrayValue)e.Annotations[0].Value!;
        var record = (RecordValue)array.Items.Single();
        await Assert.That(record.Entries.Count).IsEqualTo(3);
        await Assert.That(record.Entries[1].Value is ExpressionValue { Expression: PathExpr { Steps.Count: 2 } }).IsTrue();
        await Assert.That(e.Annotations[2].Value).IsNull();
        await Assert.That(e.Annotations[5].Value is ExpressionValue).IsTrue();
    }

    [Test]
    public async Task LeadingAnnotationsBelongToTheNextDefinition()
    {
        var f = Parse("""
            entity A { x : Integer; }
            @readonly entity B { y : Integer; }
            annotate A with { x @title: 'x'; }
            @title: 'C' entity C {}
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var defs = f.Statements.OfType<DefinitionStatement>().ToList();
        await Assert.That(defs[0].Annotations).IsEmpty();
        await Assert.That(defs[1].Annotations.Single().NameText).IsEqualTo("readonly");
        await Assert.That(defs[2].Annotations.Single().NameText).IsEqualTo("title");
    }

    [Test]
    public async Task ParameterizedEntities()
    {
        var f = Parse("""
            entity P(p1 : Integer, p2 : String(10)) as select from Books { ID } where stock > :p1;
            define view V with parameters x : Integer as select from Books { ID };
            """);
        await Assert.That(f.Diagnostics).IsEmpty();
        var defs = f.Statements.Cast<DefinitionStatement>().ToList();
        await Assert.That(defs[0].Parameters.Select(p => p.Name.Text).ToArray()).IsEquivalentTo(new[] { "p1", "p2" });
        await Assert.That(defs[1].Parameters.Single().Name.Text).IsEqualTo("x");
        await Assert.That(defs[1].Query).IsNotNull();
    }

    [Test]
    public async Task RecoversFromErrors()
    {
        var f = Parse("""
            entity A { x : ; y : Integer; ) }
            entity B { z : Integer; }
            garbage garbage;
            entity C { w : Integer }
            """);
        await Assert.That(f.Diagnostics).IsNotEmpty();
        var names = f.Statements.OfType<DefinitionStatement>().Select(d => d.Name.Text).ToArray();
        await Assert.That(names).Contains("B");
        await Assert.That(names).Contains("C");
    }
}
