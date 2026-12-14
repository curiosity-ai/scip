namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>
/// The roles the indexer adds to references: <see cref="SymbolRole.ReadAccess"/> / <see cref="SymbolRole.WriteAccess"/> on the
/// tables and columns DML reads and writes, <see cref="OccurrenceRole.Call"/> on the routines it calls. Each test looks at the references spanning exactly one name and checks their roles,
/// and that declarations and other uses carry none.
/// </summary>
public class OccurrenceRoleTests
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    private const string Schema = "CREATE TABLE src (id int, v int);\nCREATE TABLE dst (id int, v int);\nCREATE TABLE aux (id int);\n";

    /// <summary>The roles of the references (not definitions) spanning each occurrence of <paramref name="text"/>, in source order.</summary>
    private static List<int> Roles(string sql, string text, SqlDialect dialect = SqlDialect.Postgres)
    {
        var index = TestSupport.IndexSql(sql, dialect);
        var doc = index.Documents.Single();
        var source = new Lexing.SourceText(sql);
        var result = new List<int>();
        var from = 0;
        while ((from = sql.IndexOf(text, from, StringComparison.Ordinal)) >= 0)
        {
            var (line, col) = source.Position(from);
            foreach (var occ in doc.Occurrences)
            {
                if ((occ.SymbolRoles & (int)SymbolRole.Definition) == 0 && occ.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col
                    && r.EndCharacter == col + text.Length)
                {
                    result.Add(occ.SymbolRoles);
                }
            }

            from += text.Length;
        }

        return result;
    }

    /// <summary>The <see cref="Occurrence.OccurrenceRoles"/> of the references spanning each occurrence of <paramref name="text"/>.</summary>
    private static List<int> Does(string sql, string text, SqlDialect dialect = SqlDialect.Postgres)
    {
        var index = TestSupport.IndexSql(sql, dialect);
        var source = new Lexing.SourceText(sql);
        var result = new List<int>();
        var from = 0;
        while ((from = sql.IndexOf(text, from, StringComparison.Ordinal)) >= 0)
        {
            var (line, col) = source.Position(from);
            result.AddRange(index.Documents.Single().Occurrences
                .Where(o => (o.SymbolRoles & (int)SymbolRole.Definition) == 0 && o.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col
                            && r.EndCharacter == col + text.Length)
                .Select(o => o.OccurrenceRoles));
            from += text.Length;
        }

        return result;
    }

    private const int Call = (int)OccurrenceRole.Call;

    [Test]
    public async Task FunctionCallsAndCallStatementsCall()
    {
        const string sql = Schema + """
            CREATE FUNCTION fx(a int) RETURNS int AS $$ SELECT a $$ LANGUAGE sql;
            CREATE FUNCTION rows_of() RETURNS SETOF src AS $$ SELECT * FROM src $$ LANGUAGE sql;
            CREATE PROCEDURE px() AS $$ BEGIN NULL; END $$ LANGUAGE plpgsql;
            CREATE FUNCTION trg() RETURNS trigger AS $$ BEGIN RETURN NEW; END $$ LANGUAGE plpgsql;
            SELECT fx(id) FROM src WHERE fx(v) > 0;
            SELECT * FROM rows_of();
            CALL px();
            CREATE TRIGGER t1 BEFORE INSERT ON dst FOR EACH ROW EXECUTE FUNCTION trg();
            COMMENT ON FUNCTION fx IS 'x';
            DROP PROCEDURE px;
            """;
        await Assert.That(Does(sql, "fx")).IsEquivalentTo(new[] { Call, Call, 0 });
        await Assert.That(Does(sql, "rows_of")).IsEquivalentTo(new[] { Call });
        await Assert.That(Does(sql, "px")).IsEquivalentTo(new[] { Call, 0 });
        // a trigger registers its function, it does not call it
        await Assert.That(Does(sql, "trg")).IsEquivalentTo(new[] { 0 });
        // tables and columns are not called
        await Assert.That(Does(sql, "src").All(r => r == 0)).IsTrue();
    }

    [Test]
    public async Task TsqlExecCalls()
    {
        const string sql = "CREATE PROCEDURE dbo.p_run @n int AS SELECT @n\nGO\nEXEC dbo.p_run @n = 1\nGO\nEXECUTE p_run 2";
        await Assert.That(Does(sql, "p_run", SqlDialect.TSql)).IsEquivalentTo(new[] { Call, Call });
        await Assert.That(Does(sql, "dbo", SqlDialect.TSql).All(r => r == 0)).IsTrue();
    }

    [Test]
    public async Task QueriesReadTheirTables()
    {
        const string sql = Schema + "WITH c AS (SELECT id FROM src) SELECT * FROM c JOIN aux ON aux.id = c.id WHERE EXISTS (SELECT 1 FROM dst);";
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        await Assert.That(Roles(sql, "dst")).IsEquivalentTo(new[] { Read });
        // JOIN aux reads it; the qualifier aux.id names the table without an access of its own
        await Assert.That(Roles(sql, "aux")).IsEquivalentTo(new[] { Read, 0 });
    }

    [Test]
    public async Task InsertWritesItsTargetAndReadsItsSource()
    {
        const string sql = Schema + "INSERT INTO dst (id, v) SELECT id, v FROM src;";
        await Assert.That(Roles(sql, "dst")).IsEquivalentTo(new[] { Write });
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        // the column list is written, the selected columns are not marked
        const string cols = "CREATE TABLE dst (k int, w int);\nCREATE TABLE src (k int, w int);\nINSERT INTO dst (k, w) SELECT k, w FROM src;";
        await Assert.That(Roles(cols, "w")).IsEquivalentTo(new[] { Write, 0 });
    }

    [Test]
    public async Task UpdateWritesItsTargetAndTheColumnsItSets()
    {
        const string sql = "CREATE TABLE dst (id int, qty int);\nCREATE TABLE src (id int);\n"
            + "UPDATE dst SET qty = qty + 1 WHERE id IN (SELECT id FROM src);";
        await Assert.That(Roles(sql, "dst")).IsEquivalentTo(new[] { Write });
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        // SET qty = …: the target is written, the value is not marked
        await Assert.That(Roles(sql, "qty")).IsEquivalentTo(new[] { Write, 0 });
    }

    [Test]
    public async Task TsqlUpdateFromWritesTheTargetAndReadsTheJoinedTables()
    {
        const string sql = "CREATE TABLE dst (id int, qty int)\nCREATE TABLE src (id int)\nGO\n"
            + "UPDATE dst SET qty = 1 FROM dst JOIN src ON src.id = dst.id";
        // UPDATE dst (written), FROM dst (read), dst.id (qualifier, none)
        await Assert.That(Roles(sql, "dst", SqlDialect.TSql)).IsEquivalentTo(new[] { Write, Read, 0 });
        await Assert.That(Roles(sql, "src", SqlDialect.TSql)).IsEquivalentTo(new[] { Read, 0 });
    }

    [Test]
    public async Task DeleteWritesItsTableAndReadsUsing()
    {
        await Assert.That(Roles(Schema + "DELETE FROM dst USING src WHERE src.id = dst.id;", "dst")).IsEquivalentTo(new[] { Write, 0 });
        await Assert.That(Roles(Schema + "DELETE FROM dst USING src WHERE src.id = dst.id;", "src")).IsEquivalentTo(new[] { Read, 0 });
        await Assert.That(Roles(Schema + "DELETE FROM dst WHERE id IN (SELECT id FROM src);", "src")).IsEquivalentTo(new[] { Read });
        const string mysql = Schema + "DELETE dst FROM dst JOIN src ON src.id = dst.id;";
        await Assert.That(Roles(mysql, "dst", SqlDialect.MySql)).IsEquivalentTo(new[] { Write, Read, 0 });
    }

    [Test]
    public async Task MergeWritesItsTargetAndReadsItsSource()
    {
        const string sql = "CREATE TABLE dst (dk int, dv int);\nCREATE TABLE src (sk int, sv int);\n"
            + "MERGE INTO dst USING src ON sk = dk WHEN MATCHED THEN UPDATE SET dv = sv WHEN NOT MATCHED THEN INSERT (dk) VALUES (sk);";
        await Assert.That(Roles(sql, "dst")).IsEquivalentTo(new[] { Write });
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        // the columns UPDATE SET and INSERT (…) name are written; those in conditions and values are not marked
        await Assert.That(Roles(sql, "dv")).IsEquivalentTo(new[] { Write });
        await Assert.That(Roles(sql, "dk")).IsEquivalentTo(new[] { 0, Write });
        await Assert.That(Roles(sql, "sv")).IsEquivalentTo(new[] { 0 });
    }

    [Test]
    public async Task ViewsReadTheTablesOfTheirQuery()
    {
        const string sql = Schema + "CREATE VIEW vw AS SELECT id FROM src;\nSELECT * FROM vw;";
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        await Assert.That(Roles(sql, "vw")).IsEquivalentTo(new[] { Read });
    }

    [Test]
    public async Task CursorsAndSubqueriesInProceduresRead()
    {
        const string sql = Schema + """
            CREATE FUNCTION f() RETURNS void AS $$
            DECLARE
              c CURSOR FOR SELECT id FROM src;
            BEGIN
              INSERT INTO dst SELECT * FROM aux;
            END;
            $$ LANGUAGE plpgsql;
            """;
        await Assert.That(Roles(sql, "src")).IsEquivalentTo(new[] { Read });
        await Assert.That(Roles(sql, "dst")).IsEquivalentTo(new[] { Write });
        await Assert.That(Roles(sql, "aux")).IsEquivalentTo(new[] { Read });
    }

    [Test]
    public async Task DdlAndTypeUsesHaveNoAccess()
    {
        const string sql = Schema + """
            CREATE TABLE child (id int REFERENCES src (id));
            CREATE INDEX ix ON dst (v);
            ALTER TABLE aux ADD COLUMN w int;
            COMMENT ON TABLE dst IS 'x';
            DROP TABLE aux;
            TRUNCATE src;
            """;
        foreach (var name in new[] { "src", "dst", "aux" })
        {
            await Assert.That(Roles(sql, name).All(r => (r & (Read | Write)) == 0)).IsTrue();
        }

        // the column list of an index and of a foreign key is not an access either
        await Assert.That(Roles(sql, "(v)").Count).IsEqualTo(0);
        await Assert.That(Roles(sql, "v)").All(r => r == 0)).IsTrue();
    }
}
