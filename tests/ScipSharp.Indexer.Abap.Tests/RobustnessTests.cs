using System.Text;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Inputs that made the indexer hang (exponential or quadratic work) or crash (stack overflow). Each test indexes a
/// generated project and must finish quickly; the stack tests run on a small stack, as a library caller's thread may
/// have, so that the guards and not the CLI's large stack are what is tested.
/// </summary>
public class RobustnessTests
{
    private const string ProgXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_PROG" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values><PROGDIR><NAME>$NAME</NAME><SUBC>$SUBC</SUBC></PROGDIR></asx:values></asx:abap></abapGit>
        """;

    internal static string NewProject()
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-robustness-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        return root;
    }

    internal static void AddProgram(string root, string name, string source, bool include = false)
    {
        File.WriteAllText(Path.Combine(root, "src", name + ".prog.abap"), source);
        File.WriteAllText(Path.Combine(root, "src", name + ".prog.xml"), ProgXml.Replace("$NAME", name.ToUpperInvariant()).Replace("$SUBC", include ? "I" : "1"));
    }

    /// <summary>Indexes the project on a thread with the given stack, failing if that takes longer than the limit.</summary>
    internal static Index IndexWithin(string root, TimeSpan limit, int stackSize = 1024 * 1024)
    {
        Index? index = null;
        Exception? error = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    index = IndexerTests.Build(root);
                }
#pragma warning disable CA1031
                catch (Exception e)
#pragma warning restore CA1031
                {
                    error = e;
                }
            },
            stackSize)
        { IsBackground = true };
        thread.Start();
        try
        {
            if (!thread.Join(limit))
            {
                throw new TimeoutException($"indexing took longer than {limit}");
            }
            if (error != null)
            {
                throw new InvalidOperationException("indexing failed", error);
            }
            return index!;
        }
        finally
        {
            if (!thread.IsAlive)
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    private static int Occurrences(Index index, string file) =>
        index.Documents.Single(d => d.RelativePath == "src/" + file).Occurrences.Count;

    /// <summary>A sort direction could also be read as a column name, which multiplied the work with every column.</summary>
    [Test]
    public async Task ManyOrderByColumnsWithADirectionParseInLinearTime()
    {
        var columns = string.Join(" ", Enumerable.Range(1, 40).Select(i => $"field{i} {(i % 2 == 0 ? "ASCENDING" : "DESCENDING")}"));
        var root = NewProject();
        AddProgram(root, "zorder", $"REPORT zorder.\nDATA lt_tab TYPE STANDARD TABLE OF t000.\nSELECT * FROM t000 INTO TABLE lt_tab ORDER BY {columns}.\nCLEAR lt_tab.\n");
        var index = IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(Occurrences(index, "zorder.prog.abap")).IsGreaterThan(0);
    }

    [Test]
    public async Task IncludesIncludingTheSameIncludesAreNotWalkedPerPath()
    {
        // zmain includes zi0a and zi0b, each of zi<n>a and zi<n>b includes zi<n+1>a and zi<n+1>b: 2^30 paths
        var root = NewProject();
        const int depth = 30;
        AddProgram(root, "zmain", "REPORT zmain.\nINCLUDE zi0a.\nINCLUDE zi0b.\n");
        for (var i = 0; i < depth; i++)
        {
            foreach (var side in "ab")
            {
                var next = i + 1 < depth ? $"INCLUDE zi{i + 1}a.\nINCLUDE zi{i + 1}b.\n" : "";
                AddProgram(root, $"zi{i}{side}", $"DATA v{i}{side} TYPE i.\n" + next, include: true);
            }
        }

        var index = IndexWithin(root, TimeSpan.FromSeconds(30), stackSize: 16 * 1024 * 1024);
        await Assert.That(Occurrences(index, $"zi{depth - 1}b.prog.abap")).IsGreaterThan(0);
    }

    [Test]
    public async Task UnknownStatementOverManyLinesIsNotReparsedPerLine()
    {
        var root = NewProject();
        var source = new StringBuilder("REPORT zstress.\n");
        for (var i = 0; i < 4000; i++)
        {
            source.Append("foo bar").Append(i).Append(" baz ( qux\n");
        }
        AddProgram(root, "zstress", source.Append(".\n").ToString());

        var index = IndexWithin(root, TimeSpan.FromSeconds(30), stackSize: 16 * 1024 * 1024);
        await Assert.That(index.Documents.Count).IsGreaterThan(0);
    }

    [Test]
    [Arguments("arith")]
    [Arguments("calls")]
    [Arguments("cond")]
    [Arguments("parens")]
    [Arguments("chain")]
    [Arguments("value")]
    [Arguments("template")]
    [Arguments("strings")]
    public async Task VeryLongOrDeepStatementDoesNotOverflowTheStack(string shape)
    {
        const int n = 20000;
        var expression = shape switch
        {
            // shorter: matching a chain of calls is quadratic in its length (every prefix is a match that is wrapped
            // into a node), harmless at real lengths but slow at 20000
            "chain" => "cl_x=>m( )" + string.Concat(Enumerable.Repeat("->m( )", 3000)) + "->a",
            "value" => string.Concat(Enumerable.Repeat("VALUE #( ( ", n)) + "1" + string.Concat(Enumerable.Repeat(" ) )", n)),
            "template" => string.Concat(Enumerable.Repeat("|{ ", n)) + "b" + string.Concat(Enumerable.Repeat(" }|", n)),
            "strings" => string.Join(" && ", Enumerable.Range(0, n).Select(i => $"'x{i}'")),
            "arith" => string.Join(" + ", Enumerable.Range(0, n).Select(i => $"b * {i}")),
            "calls" => string.Concat(Enumerable.Repeat("cl_x=>m( ", n)) + "b" + string.Concat(Enumerable.Repeat(" )", n)),
            "cond" => string.Concat(Enumerable.Repeat("COND #( WHEN a = 1 THEN ", n)) + "1" + string.Concat(Enumerable.Repeat(" ELSE 2 )", n)),
            _ => string.Concat(Enumerable.Repeat("( ", n)) + "b" + string.Concat(Enumerable.Repeat(" )", n)),
        };
        var root = NewProject();
        AddProgram(root, "zstress", $"REPORT zstress.\nDATA: a TYPE i, b TYPE i.\na = {expression}.\na = b.\n");

        // the statement is too deep for a 1 MB stack and is left unparsed; the rest of the program is indexed
        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(Occurrences(index, "zstress.prog.abap")).IsGreaterThanOrEqualTo(4);
    }

    [Test]
    [Arguments("if")]
    [Arguments("where")]
    public async Task VeryLongConditionDoesNotOverflowTheStack(string shape)
    {
        const int n = 20000;
        var conditions = string.Join(" AND ", Enumerable.Range(0, n).Select(i => i % 2 == 0 ? $"a = {i}" : $"( b = {i} OR a <> b )"));
        var statement = shape == "if"
            ? $"IF {conditions}.\n  a = 1.\nENDIF.\n"
            : $"SELECT * FROM t000 INTO TABLE @DATA(r) WHERE {conditions.Replace("a ", "mandt ", StringComparison.Ordinal)}.\n";
        var root = NewProject();
        AddProgram(root, "zstress", $"REPORT zstress.\nDATA: a TYPE i, b TYPE i.\n{statement}a = b.\n");

        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(Occurrences(index, "zstress.prog.abap")).IsGreaterThanOrEqualTo(4);
    }

    [Test]
    public async Task DeeplyNestedBlocksDoNotOverflowTheStack()
    {
        const int n = 3000;
        var root = NewProject();
        AddProgram(root, "zstress", "REPORT zstress.\nDATA a TYPE i.\n"
            + string.Concat(Enumerable.Repeat("IF a = 1.\n", n)) + "a = 2.\n" + string.Concat(Enumerable.Repeat("ENDIF.\n", n)));

        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(index.Documents.Count).IsGreaterThan(0);
    }

    [Test]
    public async Task ManyFormsAndDeclarationsAreIndexedInLinearTime()
    {
        // 20000 FORMs each calling the previous one took ~50 s (lookups by scanning all FORMs and all statements)
        const int n = 20000;
        var root = NewProject();
        var source = new StringBuilder("REPORT zstress.\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"FORM f{i}.\n  DATA v{i} TYPE i.\n  PERFORM f{Math.Max(0, i - 1)}.\nENDFORM.\n");
        }
        AddProgram(root, "zstress", source.ToString());

        var index = IndexWithin(root, TimeSpan.FromSeconds(30), stackSize: 16 * 1024 * 1024);
        await Assert.That(Occurrences(index, "zstress.prog.abap")).IsGreaterThanOrEqualTo(3 * n);
    }

    [Test]
    public async Task SharedNestedDictionaryTypesAreComparedInLinearTime()
    {
        // Generated dictionary types (an XML schema mapped to DDIC) share their sub-types: here level i is a structure of
        // two tables of level i - 1, 41 distinct types expanding to 2^40 nodes as a tree. Walking that tree never finished,
        // in the global definitions (counting untyped components of a method parameter) and in the syntax check
        // (comparing argument and parameter types of a CALL METHOD).
        const int depth = 40;
        var root = NewProject();
        var src = Path.Combine(root, "src");
        File.WriteAllText(Path.Combine(src, "zs_dag0.tabl.xml"), Structure("ZS_DAG0", """
            <DD03P><FIELDNAME>VALUE</FIELDNAME><ADMINFIELD>0</ADMINFIELD><INTTYPE>C</INTTYPE><INTLEN>000002</INTLEN><DATATYPE>CHAR</DATATYPE><LENG>000001</LENG><MASK>  CHAR</MASK></DD03P>
            """));
        File.WriteAllText(Path.Combine(src, "zt_dag0.ttyp.xml"), TableTypeOf("ZT_DAG0", "ZS_DAG0"));
        for (var i = 1; i <= depth; i++)
        {
            var below = $"ZT_DAG{i - 1}";
            var fields = $"""
                <DD03P><FIELDNAME>LEFT</FIELDNAME><ROLLNAME>{below}</ROLLNAME><ADMINFIELD>0</ADMINFIELD><DATATYPE>TTYP</DATATYPE><MASK>  TTYPL</MASK><COMPTYPE>L</COMPTYPE></DD03P>
                <DD03P><FIELDNAME>RIGHT</FIELDNAME><ROLLNAME>{below}</ROLLNAME><ADMINFIELD>0</ADMINFIELD><DATATYPE>TTYP</DATATYPE><MASK>  TTYPL</MASK><COMPTYPE>L</COMPTYPE></DD03P>
                """;
            File.WriteAllText(Path.Combine(src, $"zs_dag{i}.tabl.xml"), Structure($"ZS_DAG{i}", fields));
            File.WriteAllText(Path.Combine(src, $"zt_dag{i}.ttyp.xml"), TableTypeOf($"ZT_DAG{i}", $"ZS_DAG{i}"));
        }

        File.WriteAllText(Path.Combine(src, "zcl_dag.clas.xml"), """
            <?xml version="1.0" encoding="utf-8"?>
            <abapGit version="v1.0.0" serializer="LCL_OBJECT_CLAS" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values><VSEOCLASS><CLSNAME>ZCL_DAG</CLSNAME><LANGU>E</LANGU><STATE>1</STATE><CLSCCINCL>X</CLSCCINCL><FIXPT>X</FIXPT><UNICODE>X</UNICODE></VSEOCLASS></asx:values></asx:abap></abapGit>
            """);
        File.WriteAllText(Path.Combine(src, "zcl_dag.clas.abap"), $"""
            CLASS zcl_dag DEFINITION PUBLIC CREATE PUBLIC.
              PUBLIC SECTION.
                METHODS copy IMPORTING it_in TYPE zt_dag{depth} EXPORTING et_out TYPE zt_dag{depth}.
            ENDCLASS.

            CLASS zcl_dag IMPLEMENTATION.
              METHOD copy.
                DATA lt_copy TYPE zt_dag{depth}.
                CALL METHOD copy
                  EXPORTING
                    it_in  = it_in
                  IMPORTING
                    et_out = lt_copy.
                et_out = lt_copy.
              ENDMETHOD.
            ENDCLASS.
            """);

        var index = IndexWithin(root, TimeSpan.FromSeconds(30));
        await Assert.That(Occurrences(index, "zcl_dag.clas.abap")).IsGreaterThan(0);

        static string Structure(string name, string fields) => $"""
            <?xml version="1.0" encoding="utf-8"?>
            <abapGit version="v1.0.0" serializer="LCL_OBJECT_TABL" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values>
            <DD02V><TABNAME>{name}</TABNAME><DDLANGUAGE>E</DDLANGUAGE><TABCLASS>INTTAB</TABCLASS><EXCLASS>4</EXCLASS></DD02V>
            <DD03P_TABLE>{fields}</DD03P_TABLE>
            </asx:values></asx:abap></abapGit>
            """;

        static string TableTypeOf(string name, string row) => $"""
            <?xml version="1.0" encoding="utf-8"?>
            <abapGit version="v1.0.0" serializer="LCL_OBJECT_TTYP" serializer_version="v1.0.0"><asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0"><asx:values>
            <DD40V><TYPENAME>{name}</TYPENAME><DDLANGUAGE>E</DDLANGUAGE><ROWTYPE>{row}</ROWTYPE><ROWKIND>S</ROWKIND><DATATYPE>STRU</DATATYPE><ACCESSMODE>T</ACCESSMODE><KEYDEF>D</KEYDEF><KEYKIND>N</KEYKIND></DD40V>
            </asx:values></asx:abap></abapGit>
            """;
    }

    [Test]
    public async Task ManyComponentsAreLinkedInLinearTime()
    {
        // a structure of 3000 components, each read and written once, and a table of it read with 3000 keys
        const int n = 3000;
        var root = NewProject();
        var source = new StringBuilder("REPORT zstress.\nTYPES: BEGIN OF ty_row,\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"  f{i} TYPE i,\n");
        }

        source.Append("END OF ty_row.\nDATA ls TYPE ty_row.\nDATA lt TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY.\nSTART-OF-SELECTION.\n");
        for (var i = 0; i < n; i++)
        {
            source.Append($"  ls-f{i} = ls-f{(i + 1) % n}.\n");
        }

        source.Append("  READ TABLE lt INTO ls WITH KEY ").Append(string.Join(" ", Enumerable.Range(0, n).Select(i => $"f{i} = {i}"))).Append(".\n");
        AddProgram(root, "zstress", source.ToString());

        var index = IndexWithin(root, TimeSpan.FromSeconds(60), stackSize: 16 * 1024 * 1024);
        await Assert.That(Occurrences(index, "zstress.prog.abap")).IsGreaterThanOrEqualTo(4 * n);
    }

    [Test]
    public async Task LongComponentChainsAndNestedValuesDoNotOverflowTheStack()
    {
        // a chain of 3000 components through references (far beyond the cap on a chain), and VALUE #( ) nested 1000 deep
        const int n = 3000;
        var root = NewProject();
        var chain = string.Concat(Enumerable.Repeat("->next", n));
        var value = string.Concat(Enumerable.Repeat("VALUE #( next = ", 1000)) + "lr" + string.Concat(Enumerable.Repeat(" )", 1000));
        AddProgram(root, "zstress", $"""
            REPORT zstress.
            TYPES: BEGIN OF ty_node,
                     value TYPE i,
                     next  TYPE REF TO data,
                   END OF ty_node.
            DATA ls TYPE ty_node.
            DATA lr TYPE REF TO ty_node.
            START-OF-SELECTION.
              lr{chain}->value = 1.
              ls = {value}.
              ls-value = 2.
            """);

        var index = IndexWithin(root, TimeSpan.FromSeconds(60));
        await Assert.That(Occurrences(index, "zstress.prog.abap")).IsGreaterThanOrEqualTo(4);
    }
}
