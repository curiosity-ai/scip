// Port of a selection of abaplint packages/core/test/objects/data_definition.ts, cds_metadata_extension.ts and
// test/objects/behavior_definition.ts (MIT, see THIRD-PARTY-NOTICES.md of the indexer).
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Types.Basic;

namespace ScipSharp.Indexer.Abap.Tests;

public class DataDefinitionTests
{
    private static (DataDefinition Ddls, Registry Reg) Parse(string filename, string source, params MemoryFile[] extra)
    {
        var reg = new Registry();
        reg.AddFile(new MemoryFile(filename, source));
        foreach (var f in extra)
        {
            reg.AddFile(f);
        }

        reg.Parse();
        return ((DataDefinition)reg.GetFirstObject()!, reg);
    }

    private const string TableXml = """
        <?xml version="1.0" encoding="utf-8"?>
        <abapGit version="v1.0.0" serializer="LCL_OBJECT_TABL" serializer_version="v1.0.0">
         <asx:abap xmlns:asx="http://www.sap.com/abapxml" version="1.0">
          <asx:values>
           <DD02V>
            <TABNAME>ZAG_NO_DTEL</TABNAME>
            <DDLANGUAGE>E</DDLANGUAGE>
            <TABCLASS>TRANSP</TABCLASS>
            <DDTEXT>test</DDTEXT>
           </DD02V>
           <DD03P_TABLE>
            <DD03P>
             <FIELDNAME>FIELD1</FIELDNAME>
             <KEYFLAG>X</KEYFLAG>
             <INTTYPE>C</INTTYPE>
             <DATATYPE>CHAR</DATATYPE>
             <LENG>000002</LENG>
             <DDTEXT>hello</DDTEXT>
            </DD03P>
            <DD03P>
             <FIELDNAME>FIELD2</FIELDNAME>
             <INTTYPE>C</INTTYPE>
             <DATATYPE>CHAR</DATATYPE>
             <LENG>000002</LENG>
             <DDTEXT>world</DDTEXT>
            </DD03P>
           </DD03P_TABLE>
          </asx:values>
         </asx:abap>
        </abapGit>
        """;

    [Test]
    public async Task GetViewName()
    {
        var (ddls, reg) = Parse("zag_unit_test.ddls.asddls", """
            @AbapCatalog.sqlViewName: 'ZAG_UNIT_TEST_V'
            @AbapCatalog.compiler.compareFilter: true
            @AccessControl.authorizationCheck: #CHECK
            @EndUserText.label: 'Hello World,.:'
            define view ZAG_UNIT_TEST
              as select from tadir
            {
              pgmid,
              object,
              obj_name
            }
            """);
        await Assert.That(ddls.GetSQLViewName()).IsEqualTo("ZAG_UNIT_TEST_V");
        var type = ddls.ParseType(reg);
        await Assert.That(type is StructureType s && s.GetComponents().Count == 3).IsTrue();
        await Assert.That(ddls.GetDescription()).IsEqualTo("Hello World,.:");
    }

    [Test]
    [Arguments("// @AbapCatalog.sqlViewName: 'ZBAD'\n@AbapCatalog.sqlViewName: 'ZGOOD'", "ZGOOD")]
    [Arguments("/* @AbapCatalog.sqlViewName: 'ZBAD' */\n@AbapCatalog.sqlViewName: 'ZGOOD'", "ZGOOD")]
    [Arguments("// @AbapCatalog.sqlViewName: 'ZBAD'", null)]
    [Arguments("-- @AbapCatalog.sqlViewName: 'ZBAD'\n@AbapCatalog.sqlViewName: 'ZGOOD'", "ZGOOD")]
    [Arguments("@EndUserText.label: '@AbapCatalog.sqlViewName: ''ZBAD'''", null)]
    [Arguments("@AbapCatalog.sqlViewName: 'ZFIRST'\n@AbapCatalog.sqlViewName: 'ZSECOND'", "ZFIRST")]
    [Arguments("", null)]
    [Arguments("@AbapCatalog.sqlViewName:'ZGOOD'", "ZGOOD")]
    [Arguments("@AbapCatalog.sqlViewName \t:\n  'ZGOOD'", "ZGOOD")]
    [Arguments("@AbapCatalog.sqlViewName: /* name */ 'ZGOOD'", "ZGOOD")]
    [Arguments("@AbapCatalog.sqlViewName: '/foo/bar'", "/FOO/BAR")]
    [Arguments("@Other.sqlViewName: 'ZBAD'", null)]
    [Arguments("@AbapCatalog.sqlViewName.extra: 'ZBAD'", null)]
    public async Task SqlViewNameAnnotations(string annotations, string? expected)
    {
        var (ddls, _) = Parse("ztest.ddls.asddls", annotations + "\ndefine view ZTEST as select from tadir { key pgmid }");
        await Assert.That(ddls.HasParserError()).IsNotEqualTo(true);
        await Assert.That(ddls.GetSQLViewName()).IsEqualTo(expected);
    }

    [Test]
    public async Task KeepsSqlViewLookupWhenTheBodyDoesNotParse()
    {
        var (ddls, reg) = Parse("ztest.ddls.asddls", "// @AbapCatalog.sqlViewName: 'ZBAD'\n@AbapCatalog.sqlViewName: 'ZGOOD'\ndefine view ZTEST as select from");
        await Assert.That(ddls.HasParserError()).IsTrue();
        await Assert.That(ddls.GetSQLViewName()).IsEqualTo("ZGOOD");
        var lookup = new DDIC(reg).LookupDDLS("ZGOOD");
        await Assert.That(lookup?.@object).IsEqualTo(ddls);
        await Assert.That(lookup?.type is VoidType).IsTrue();
        await Assert.That(new DDIC(reg).LookupDDLS("ZBAD")).IsNull();
    }

    [Test]
    public async Task AssociationsAreNotFields()
    {
        var (ddls, reg) = Parse("zag_unit_test.ddls.asddls", """
            @AbapCatalog.sqlViewName: '/FOO/BAR'
            define view ZAG_UNIT_TEST
              as select from tadir
              association [0..*] to zsdfdsfds as _assoc on _User.BusinessRoleUUID = $projection.BusinessRoleUUID
            {
              tadir.pgmid,
              tadir.object,
              tadir.obj_name,
              _assoc
            }
            """);
        await Assert.That(((StructureType)ddls.ParseType(reg)).GetComponents().Count).IsEqualTo(3);
        await Assert.That(ddls.GetSQLViewName()).IsEqualTo("/FOO/BAR");
    }

    [Test]
    public async Task FieldNames()
    {
        var (ddls, reg) = Parse("zag_unit_test.ddls.asddls", """
            define view C_FooBar as select from I_Bar {
                @Search.defaultSearchElement : true
                @ObjectModel.text.element: ['DateFunctionName']
                key DateFunction,
                @Search.defaultSearchElement : true
                _Datefunction._DateFunctionText[1: Language = $session.system_language].DateFunctionName,
                @Search.defaultSearchElement : true
                _Datefunction._DateFunctionText[1: Language = $session.system_language].DateFunctionDescription,
                DateFunctionStartDate,
                DateFunctionEndDate
            }
            """);
        var parsed = ddls.GetParsedData()!;
        await Assert.That(parsed.Fields.Count).IsEqualTo(5);
        await Assert.That(parsed.Fields[0].Annotations.Count).IsEqualTo(2);
        await Assert.That(parsed.Fields[0].Key).IsTrue();
        await Assert.That(parsed.Fields[1].Key).IsFalse();
        var components = ((StructureType)ddls.ParseType(reg)).GetComponents();
        await Assert.That(components[0].Name).IsEqualTo("DateFunction");
        await Assert.That(components[1].Name).IsEqualTo("DateFunctionName");
        await Assert.That(ddls.GetDefinitionName()).IsEqualTo("C_FooBar");
    }

    [Test]
    public async Task NamespacedName()
    {
        var (ddls, _) = Parse("#foo#bar.ddls.asddls", "define view /foo/bar as select from t006b\n{\n  key Language,\n  UnitOfMeasure\n}");
        await Assert.That(ddls.GetDefinitionName()).IsEqualTo("/foo/bar");
    }

    [Test]
    public async Task RedirectedAssociationWithoutBlank()
    {
        var (ddls, reg) = Parse("i_foo1.ddls.asddls", "define view entity I_foo1 as projection on I_foo2\n{\n  key Field1,\n  _Foo:redirected to I_sdfsd\n}");
        var fields = ddls.GetParsedData()!.Fields.Select(f => (f.Name, f.NameInSource)).ToList();
        await Assert.That(fields).IsEquivalentTo([("Field1", (string?)"Field1"), ("_Foo", (string?)null)]);
        ddls.ParseType(reg);
    }

    [Test]
    public async Task UnionAndProjectionTypes()
    {
        var (union, reg) = Parse("zcds_union.ddls.asddls", "define view entity ZCDS_union as select from ztopfoo {\n    field1 as something\n} union select from ztopfoo {\n    field1 as something\n}");
        await Assert.That(((StructureType)union.ParseType(reg)).GetComponents().Count).IsEqualTo(1);

        // a projection on itself: the recursion guard gives void elements
        var (projection, reg2) = Parse("#foo#b_ar001.ddls.asddls", "define root view entity /foo/b_ar001 as projection on /foo/b_ar001 {\n    key blah,\n    field1,\n    field2\n}");
        await Assert.That(((StructureType)projection.ParseType(reg2)).GetComponents().Count).IsEqualTo(3);
    }

    [Test]
    public async Task Sources()
    {
        var (ddls, _) = Parse("#foo#gl_bar.ddls.asddls", "define view /FOO/GL_BAR\n  as select from /foo/gl_foo\n{\n  key bukrs      as CompanyCode\n}");
        await Assert.That(ddls.ListSources()!.Count).IsEqualTo(1);
        await Assert.That(ddls.ListSources()![0]).IsEqualTo(("/FOO/GL_FOO", (string?)null));

        var (aliased, reg) = Parse("zag_unit_test.ddls.asddls", "define view ZAG_UNIT_TEST as select from ZAG_NO_DTEL as a{\n  a.field1,\n  a.field2\n}", new MemoryFile("zag_no_dtel.tabl.xml", TableXml));
        await Assert.That(aliased.ListSources()![0]).IsEqualTo(("ZAG_NO_DTEL", (string?)"A"));
        var type = (StructureType)aliased.ParseType(reg);
        await Assert.That(type.GetComponentByName("FIELD1")?.GetDescription()).IsEqualTo("hello");
        await Assert.That(type.GetComponentByName("FIELD2")).IsNotNull();

        var (path, _) = Parse("zi_params.ddls.asddls", "define view entity zi_params as select from zi_head._assoc as o { key o.matnr }");
        await Assert.That(path.ListSources()![0]).IsEqualTo(("ZI_HEAD._ASSOC", (string?)"O"));
        var (function, _) = Parse("zi_params.ddls.asddls", "define view entity zi_params with parameters p_from : abap.dats\n  as select from series_generate_date( date_start => :p_from, increment => interval 1 day ) as s { key s.element as date_val }");
        await Assert.That(function.ListSources()![0]).IsEqualTo(("SERIES_GENERATE_DATE", (string?)"S"));
    }

    [Test]
    public async Task UnprefixedFieldsTakeTheirTypeFromTheSource()
    {
        var (ddls, reg) = Parse("zag_unit_test.ddls.asddls", "define view entity ZAG_UNIT_TEST as select from ZAG_NO_DTEL {\n  key field1 as Renamed,\n  field2\n}", new MemoryFile("zag_no_dtel.tabl.xml", TableXml));
        var type = (StructureType)ddls.ParseType(reg);
        await Assert.That(type.GetComponentByName("Renamed") is CharacterType).IsTrue();
        await Assert.That(type.GetComponentByName("field2") is CharacterType).IsTrue();
        await Assert.That(ddls.ListKeys()).IsEquivalentTo(["Renamed"]);
    }

    [Test]
    public async Task Parameters()
    {
        var (ddls, reg) = Parse("zi_params.ddls.asddls", """
            @AbapCatalog.sqlViewName: 'ZVPARAMS'
            define view zi_params
              with parameters
                @Environment.systemField: #SYSTEM_LANGUAGE
                p_language : spras,
                p_text     : abap.char( 10 ) @<EndUserText.label: 'Text',
                p_amount   : abap.dec(10,2)
              as select from t000 { key mandt, $parameters.p_text as text, :p_amount as amount }
            """);
        var parameters = ddls.GetParsedData()!.Parameters;
        await Assert.That(parameters.Select(p => p.Name).ToList()).IsEquivalentTo(["p_language", "p_text", "p_amount"]);
        await Assert.That(parameters[1].Type).IsEqualTo("abap.char(10)");
        await Assert.That(parameters[0].Annotations).IsEquivalentTo(["@Environment.systemField: #SYSTEM_LANGUAGE"]);
        await Assert.That(parameters[1].Annotations).IsEquivalentTo(["@<EndUserText.label: 'Text'"]);
        var type = (StructureType)ddls.ParseType(reg);
        await Assert.That(type.GetComponentByName("text") is CharacterType c && c.GetLength() == 10).IsTrue();
        await Assert.That(type.GetComponentByName("amount") is PackedType).IsTrue();
    }

    [Test]
    public async Task ExtensionParametersAreNotItsOwn()
    {
        var (ddls, _) = Parse("zi_params.ddls.asddls", "extend abstract entity zi_params with parameters p_extra : abap.char(1) with {\n  extra_field : abap.char(1);\n}");
        await Assert.That(ddls.GetParsedData()!.Parameters).IsEmpty();
    }

    [Test]
    [Arguments("@EndUserText.label: 'From source'\ndefine view entity ZI_TEST as select from tadir { key pgmid }", "From XML", "From source", false)]
    [Arguments("define view entity ZI_TEST as select from tadir { key pgmid }", "From XML", "From XML", false)]
    [Arguments("@EndUserText.label: 'Kunde\\'s Bestellung / Übersicht'\ndefine view entity ZI_TEST as select from tadir { key pgmid }", "From XML", "Kunde's Bestellung / Übersicht", false)]
    [Arguments("define view entity ZI_TEST as select from tadir {\n  key pgmid,\n  @EndUserText.label: 'Amount'\n  object\n}", "From XML", "From XML", false)]
    [Arguments("define view entity ZI_TEST as select from tadir {\n  @EndUserText.label: 'Amount'\n  key pgmid\n}", null, null, false)]
    [Arguments("@EndUserText.label: 'From source'\ndefine view entity ZI_TEST as select from tadir { key pgmid, this is not CDS }", "From XML", "From source", true)]
    [Arguments("define view entity ZI_TEST as select from tadir { key pgmid, this is not CDS }", "From XML", "From XML", true)]
    public async Task Description(string source, string? ddtext, string? expected, bool parserError)
    {
        var xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<abapGit version=\"v1.0.0\" serializer=\"LCL_OBJECT_DDLS\" serializer_version=\"v1.0.0\">\n <asx:abap xmlns:asx=\"http://www.sap.com/abapxml\" version=\"1.0\">\n  <asx:values>\n   <DDLS>\n    <DDLNAME>ZI_TEST</DDLNAME>\n    <DDLANGUAGE>E</DDLANGUAGE>"
                  + (ddtext == null ? "" : $"\n    <DDTEXT>{ddtext}</DDTEXT>")
                  + "\n    <SOURCE_TYPE>W</SOURCE_TYPE>\n   </DDLS>\n  </asx:values>\n </asx:abap>\n</abapGit>";
        var (ddls, _) = Parse("zi_test.ddls.asddls", source, new MemoryFile("zi_test.ddls.xml", xml));
        await Assert.That(ddls.HasParserError() == true).IsEqualTo(parserError);
        await Assert.That(ddls.GetDescription()).IsEqualTo(expected);
        await Assert.That(ddls.GetSourceType()).IsEqualTo("W");
    }

    [Test]
    public async Task MetadataExtensionParserErrorIsResetWhenFixed()
    {
        const string filename = "zacb_c_label_s.ddlx.asddlxs";
        var reg = new Registry();
        reg.AddFile(new MemoryFile(filename, "parser error"));
        reg.Parse();
        var ddlx = (CDSMetadataExtension)reg.GetFirstObject()!;
        await Assert.That(ddlx.HasParserError()).IsTrue();

        reg.UpdateFile(new MemoryFile(filename, "annotate view ZACB_C_Label_S with\n{\n  SingletonID;\n}"));
        reg.Parse();
        await Assert.That(ddlx.HasParserError()).IsNotEqualTo(true);
    }

    [Test]
    public async Task BehaviorDefinitionEntitiesAndAliases()
    {
        var reg = new Registry();
        reg.AddFile(new MemoryFile("zi_travel.bdef.asbdef", """
            managed implementation in class zbp_travel unique;
            define behavior for ZI_Travel alias Travel
            {
            }
            define behavior for ZI_Booking //alias Booking
            {
            }
            """));
        reg.Parse();
        var bdef = (BehaviorDefinition)reg.GetFirstObject()!;
        await Assert.That(bdef.HasParserError()).IsFalse();
        await Assert.That(bdef.ListEntities()).IsEquivalentTo([("ZI_Travel", (string?)"Travel"), ("ZI_Booking", (string?)null)]);
        await Assert.That(bdef.FindEntityNameByAlias("TRAVEL")).IsEqualTo("ZI_Travel");

        // the fallback reads the entities of a source that does not parse
        reg.UpdateFile(new MemoryFile("zi_travel.bdef.asbdef", "managed;\ndefine behavior for ZI_Travel alias Travel\n{ this is not a bdef }"));
        reg.Parse();
        await Assert.That(bdef.HasParserError()).IsTrue();
        await Assert.That(bdef.FindEntityNameByAlias("Travel")).IsEqualTo("ZI_Travel");
    }
}
