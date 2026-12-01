namespace ScipSharp.Indexer.Sql.Tests;

/// <summary>T-SQL <c>sp_rename</c>, Oracle <c>CREATE TYPE BODY</c> and compound triggers.</summary>
public class RenameAndPlSqlObjectTests
{
    private static async Task AssertLintClean(Index index) => await Assert.That(TestSupport.Lint(index)).IsEmpty();

    [Test]
    public async Task TsqlSpRenameRenamesColumnsAndTables()
    {
        var sql = """
            CREATE TABLE dbo.Orders (Id INT, Qty INT);
            GO
            EXEC sp_rename 'dbo.Orders.Qty', 'Quantity', 'COLUMN';
            GO
            sp_rename N'[dbo].[Orders]', 'Purchases';
            GO
            SELECT Quantity, Id FROM dbo.Purchases;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.TSql);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Qty")).IsEquivalentTo(["dbo/orders#qty."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Quantity", definitions: true)).IsEquivalentTo(["dbo/orders#quantity."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Quantity")).IsEquivalentTo(["dbo/orders#quantity."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Purchases", definitions: true)).IsEquivalentTo(["dbo/purchases#"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Purchases")).IsEquivalentTo(["dbo/purchases#"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "[Orders]")).IsEquivalentTo(["dbo/orders#"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "Id")).IsEquivalentTo(["dbo/orders#id."]);
        await AssertLintClean(index);
    }

    [Test]
    public async Task OracleTypeBodyMethodsAreMembersOfTheType()
    {
        var sql = """
            CREATE TYPE addr_t AS OBJECT (
              street VARCHAR2(40),
              city VARCHAR2(30),
              MEMBER FUNCTION label RETURN VARCHAR2,
              CONSTRUCTOR FUNCTION addr_t(c VARCHAR2) RETURN SELF AS RESULT
            );
            /
            CREATE TYPE BODY addr_t AS
              MEMBER FUNCTION label RETURN VARCHAR2 IS
              BEGIN
                RETURN street || ', ' || SELF.city;
              END label;
              CONSTRUCTOR FUNCTION addr_t(c VARCHAR2) RETURN SELF AS RESULT IS
              BEGIN
                SELF.city := c;
                RETURN;
              END;
            END;
            /
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.PlSql);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "label", definitions: true)).IsEquivalentTo(["default/ADDR_T#LABEL()."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "street")).IsEquivalentTo(["default/ADDR_T#STREET."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "city")).IsEquivalentTo(["default/ADDR_T#CITY.", "default/ADDR_T#CITY."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "RESULT", definitions: true)).IsEmpty();
        await AssertLintClean(index);
    }

    [Test]
    public async Task OracleCompoundTriggerTimingPointsAreBound()
    {
        var sql = """
            CREATE TABLE audit_log (id NUMBER, msg VARCHAR2(100));
            CREATE TABLE emp (id NUMBER, sal NUMBER);
            CREATE OR REPLACE TRIGGER emp_ct
            FOR UPDATE OF sal ON emp
            COMPOUND TRIGGER
              g_count PLS_INTEGER := 0;
              BEFORE STATEMENT IS
              BEGIN
                g_count := 0;
              END BEFORE STATEMENT;
              AFTER EACH ROW IS
              BEGIN
                g_count := g_count + 1;
                INSERT INTO audit_log (id, msg) VALUES (:NEW.id, 'sal ' || :OLD.sal);
              END AFTER EACH ROW;
            END emp_ct;
            /
            SELECT msg FROM audit_log;
            """;
        var index = TestSupport.IndexSql(sql, SqlDialect.PlSql);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "g_count").Distinct().ToList()).IsEquivalentTo(["local"]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "g_count").Count).IsEqualTo(3);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "sal")).IsEquivalentTo(["default/EMP#SAL.", "default/EMP#SAL."]);
        await Assert.That(TestSupport.SymbolsAt(index, sql, "msg")).IsEquivalentTo(["default/AUDIT_LOG#MSG.", "default/AUDIT_LOG#MSG."]);
        await AssertLintClean(index);
    }
}
