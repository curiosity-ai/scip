using ScipSharp.Cli.Linting;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Indexes the RAP fixtures (CDS views, projections, metadata extensions, access controls, behavior definitions, service
/// definitions and bindings, behavior pools and EML) and checks them against golden snapshots and the SCIP linter.
/// testdata/rap is a travel app written for these tests; testdata/rap100 and testdata/refscen-flight are Apache-2.0
/// samples of SAP (see testdata/SOURCES.md).
/// </summary>
public class RapIndexerTests
{
    private static readonly string[] Fixtures = ["rap", "rap100", "refscen-flight"];

    private static string Project(string fixture) => Path.Combine(AppContext.BaseDirectory, "testdata", fixture);

    /// <summary>The goldens live in the source tree; set UPDATE_SNAPSHOTS=1 to rewrite them there.</summary>
    private static string SourceGoldens(string fixture, [System.Runtime.CompilerServices.CallerFilePath] string path = "") =>
        Path.Combine(Path.GetDirectoryName(path)!, "testdata", fixture + "-snapshots");

    private static readonly Dictionary<string, Lazy<Index>> Built = Fixtures.ToDictionary(f => f, f => new Lazy<Index>(() => IndexerTests.Build(Project(f))));

    private static Index Rap => Built["rap"].Value;

    private const string Package = "scip-abap abap rap . ";

    public static IEnumerable<(string Fixture, string RelativePath)> Documents() =>
        Fixtures.SelectMany(f => Directory.EnumerateFiles(Path.Combine(Project(f), "src"), "*", SearchOption.AllDirectories)
            .Select(p => (f, Path.GetRelativePath(Project(f), p).Replace(Path.DirectorySeparatorChar, '/'))))
            .OrderBy(d => d.f, StringComparer.Ordinal).ThenBy(d => d.Item2, StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Documents))]
    public async Task MatchesGoldenSnapshot(string fixture, string relativePath)
    {
        var golden = Path.Combine(SourceGoldens(fixture), relativePath);
        var doc = Built[fixture].Value.Documents.SingleOrDefault(d => d.RelativePath == relativePath)?.Clone();
        var update = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";
        if (doc == null)
        {
            if (update && File.Exists(golden))
            {
                File.Delete(golden);
            }

            await Assert.That(File.Exists(Path.Combine(Project(fixture) + "-snapshots", relativePath))).IsFalse();
            return;
        }

        var actual = SnapshotFormatter.FormatSnapshot(doc, "*", SymbolFormatter.Verbose, Path.Combine(Project(fixture), relativePath));
        await Assert.That(actual.Errors).IsEmpty();
        if (update)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(golden)!);
            await File.WriteAllTextAsync(golden, actual.Text);
        }

        var expected = await File.ReadAllTextAsync(Path.Combine(Project(fixture) + "-snapshots", relativePath));
        await Assert.That(actual.Text).IsEqualTo(expected);
    }

    public static IEnumerable<string> AllFixtures() => Fixtures;

    [Test]
    [MethodDataSource(nameof(AllFixtures))]
    public async Task IsLintClean(string fixture)
    {
        var diagnostics = IndexLinter.Lint(Built[fixture].Value);
        await Assert.That(diagnostics.Select(d => d.ToString()).ToList()).IsEmpty();
    }

    private static List<(string Path, string Symbol, int Roles)> Occurrences(Index index) =>
        index.Documents.SelectMany(d => d.Occurrences.Select(o => (d.RelativePath, o.Symbol, o.SymbolRoles))).ToList();

    private static Dictionary<string, SymbolInformation> Symbols(Index index) =>
        index.Documents.SelectMany(d => d.Symbols).ToDictionary(s => s.Symbol, StringComparer.Ordinal);

    private static bool Has(Index index, string path, string symbol, int roles = 0) =>
        Occurrences(index).Any(o => o.Path == path && o.Symbol == symbol && o.Roles == roles);

    private static ScipSharp.Range Enclosing(Index index, string path, string symbol)
    {
        var occurrence = index.Documents.Single(d => d.RelativePath == path).Occurrences.Single(o => o.Symbol == Package + symbol && (o.SymbolRoles & (int)SymbolRole.Definition) != 0);
        occurrence.TryGetEnclosingSourceRange(out var enclosing);
        return enclosing;
    }

    [Test]
    public async Task EntitiesBehaviorsAndServicesEncloseTheirDefinitions()
    {
        // define root view entity ... ; the sources, associations and elements inside are what the entity uses
        var entity = Enclosing(Rap, "src/zi_rap_travel.ddls.asddls", "ZI_RAP_TRAVEL#");
        await Assert.That(entity.Start.Line).IsEqualTo(0);
        await Assert.That(entity.End.Line).IsGreaterThan(20);

        // the lines of an action of a behavior definition
        var action = Enclosing(Rap, "src/zc_rap_travel.bdef.asbdef", "ZC_RAP_TRAVEL#ACCEPTTRAVEL().");
        await Assert.That(action.Start.Line).IsEqualTo(action.End.Line);

        // define service ... { expose ...; }: the exposed entities fall inside
        var service = Enclosing(Rap, "src/zui_rap_travel.srvd.srvdsrv", "SRVD/ZUI_RAP_TRAVEL#");
        var exposed = Rap.Documents.Single(d => d.RelativePath == "src/zui_rap_travel.srvd.srvdsrv").Occurrences
            .Where(o => o.Symbol == Package + "ZC_RAP_TRAVEL#" && o.TryGetSourceRange(out var r) && r.Start >= service.Start && r.Start < service.End).ToList();
        await Assert.That(exposed).IsNotEmpty();
    }

    [Test]
    public async Task HandlerMethodImplementationsEncloseTheirBodies()
    {
        // METHOD x. ... ENDMETHOD. of a behavior handler: a definition of the method declared in the handler class
        var document = Rap.Documents.Single(d => d.RelativePath == "src/zbp_i_rap_travel.clas.locals_imp.abap");
        var enclosed = document.Occurrences.Where(o => o.TryGetEnclosingSourceRange(out _) && (o.SymbolRoles & (int)SymbolRole.Definition) != 0).ToList();
        await Assert.That(enclosed).IsNotEmpty();

        foreach (var occurrence in enclosed)
        {
            occurrence.TryGetSourceRange(out var name);
            occurrence.TryGetEnclosingSourceRange(out var body);
            await Assert.That(body.Start <= name.Start && name.End <= body.End).IsTrue();
            await Assert.That(body.End.Line).IsGreaterThan(body.Start.Line);
        }
    }

    [Test]
    public async Task CdsEntitiesElementsAndAssociations()
    {
        var symbols = Symbols(Rap);
        var travel = symbols[Package + "ZI_RAP_TRAVEL#"];
        await Assert.That(travel.Kind).IsEqualTo(SymbolInformation.Types.Kind.Struct);
        await Assert.That(travel.DisplayName).IsEqualTo("ZI_RAP_Travel");
        await Assert.That(travel.Documentation[0]).Contains("define root view entity ZI_RAP_Travel");
        await Assert.That(travel.Documentation[1]).IsEqualTo("Travel");

        // elements are case-insensitive: upper-case symbols, the display name as written
        var travelId = symbols[Package + "ZI_RAP_TRAVEL#TRAVELID."];
        await Assert.That(travelId.DisplayName).IsEqualTo("TravelID");
        await Assert.That(travelId.Documentation[0]).Contains("key travel_id as TravelID");
        await Assert.That(symbols[Package + "ZI_RAP_TRAVEL#DESCRIPTION."].Documentation.Any(d => d.Contains("Travel description", StringComparison.Ordinal))).IsTrue();
        await Assert.That(symbols[Package + "ZI_RAP_TRAVEL#_BOOKING."].Kind).IsEqualTo(SymbolInformation.Types.Kind.Property);

        const string ddls = "src/zi_rap_travel.ddls.asddls";
        // data source and the table fields an element selects
        await Assert.That(Has(Rap, ddls, Package + "ZRAP_ATRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, ddls, Package + "ZRAP_ATRAVEL#TRAVEL_ID.")).IsTrue();
        // composition and association targets, $projection in the ON condition
        await Assert.That(Has(Rap, ddls, Package + "ZI_RAP_BOOKING#")).IsTrue();
        await Assert.That(Has(Rap, ddls, Package + "ZI_RAP_AGENCY#AGENCYID.")).IsTrue();
        await Assert.That(Has(Rap, ddls, "scip-abap abap . . I_CURRENCY#")).IsTrue();
        // annotation value naming an element
        await Assert.That(Has(Rap, ddls, Package + "ZI_RAP_TRAVEL#CURRENCYCODE.")).IsTrue();
        // the element passes on the table field
        await Assert.That(travelId.Relationships.Select(r => r.Symbol)).Contains(Package + "ZRAP_ATRAVEL#TRAVEL_ID.");
        // the field of the table is declared in its XML
        await Assert.That(symbols[Package + "ZRAP_ATRAVEL#TRAVEL_ID."].Kind).IsEqualTo(SymbolInformation.Types.Kind.Field);
    }

    [Test]
    public async Task ProjectionsAndParameters()
    {
        var symbols = Symbols(Rap);
        const string projection = "src/zc_rap_travel.ddls.asddls";
        await Assert.That(Has(Rap, projection, Package + "ZI_RAP_TRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, projection, Package + "ZI_RAP_TRAVEL#TRAVELID.")).IsTrue();
        await Assert.That(symbols[Package + "ZC_RAP_TRAVEL#TRAVELID."].Relationships.Select(r => r.Symbol)).Contains(Package + "ZI_RAP_TRAVEL#TRAVELID.");
        // _Agency.Name: the association of the base and the element of its target
        await Assert.That(Has(Rap, projection, Package + "ZI_RAP_TRAVEL#_AGENCY.")).IsTrue();
        await Assert.That(Has(Rap, projection, Package + "ZI_RAP_AGENCY#NAME.")).IsTrue();
        // redirected composition, value help annotation
        await Assert.That(Has(Rap, projection, Package + "ZC_RAP_BOOKING#")).IsTrue();
        await Assert.That(symbols[Package + "ZC_RAP_TRAVEL#_BOOKING."].Kind).IsEqualTo(SymbolInformation.Types.Kind.Property);
        await Assert.That(Has(Rap, projection, Package + "ZC_RAP_TRAVEL#AGENCYNAME.")).IsTrue();

        const string byDate = "src/zi_rap_travel_by_date.ddls.asddls";
        await Assert.That(symbols[Package + "ZI_RAP_TRAVEL_BY_DATE#(P_DATE)"].Kind).IsEqualTo(SymbolInformation.Types.Kind.Parameter);
        await Assert.That(Has(Rap, byDate, Package + "ZI_RAP_TRAVEL_BY_DATE#(P_DATE)")).IsTrue();
        await Assert.That(Has(Rap, byDate, Package + "ZI_RAP_TRAVEL#BEGINDATE.")).IsTrue();
        await Assert.That(Has(Rap, byDate, Package + "ZI_RAP_AGENCY#NAME.")).IsTrue();
    }

    [Test]
    public async Task MetadataExtensionsAccessControlsAndExtensions()
    {
        await Assert.That(Has(Rap, "src/zc_rap_travel.ddlx.asddlxs", Package + "ZC_RAP_TRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, "src/zc_rap_travel.ddlx.asddlxs", Package + "ZC_RAP_TRAVEL#AGENCYID.")).IsTrue();

        const string dcls = "src/zi_rap_travel.dcls.asdcls";
        await Assert.That(Has(Rap, dcls, Package + "DCLS/ZI_RAP_TRAVEL_ROLE#", (int)SymbolRole.Definition)).IsTrue();
        await Assert.That(Has(Rap, dcls, Package + "ZI_RAP_TRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, dcls, Package + "ZI_RAP_TRAVEL#AGENCYID.")).IsTrue();
        await Assert.That(Has(Rap, dcls, Package + "ZI_RAP_AGENCY#NAME.")).IsTrue();

        // an extension adds elements to the extended entity
        await Assert.That(Has(Rap, "src/zx_rap_travel_ext.ddls.asddls", Package + "ZI_RAP_TRAVEL#EXTDESCRIPTION.", (int)SymbolRole.Definition)).IsTrue();
    }

    [Test]
    public async Task BehaviorDefinitions()
    {
        var symbols = Symbols(Rap);
        const string bdef = "src/zi_rap_travel.bdef.asbdef";
        var accept = symbols[Package + "ZI_RAP_TRAVEL#ACCEPTTRAVEL()."];
        await Assert.That(accept.Kind).IsEqualTo(SymbolInformation.Types.Kind.Method);
        await Assert.That(accept.DisplayName).IsEqualTo("acceptTravel");
        await Assert.That(symbols.ContainsKey(Package + "ZI_RAP_TRAVEL#VALIDATEDATES().")).IsTrue();
        // implementation class, tables, fields, mapping
        await Assert.That(Has(Rap, bdef, Package + "ZBP_I_RAP_TRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZRAP_ATRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZRAP_ATRAVEL#TRAVEL_ID.")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZI_RAP_TRAVEL#BEGINDATE.")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZI_RAP_TRAVEL#LASTCHANGEDAT.")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZI_RAP_BOOKING#_TRAVEL.")).IsTrue();
        await Assert.That(Has(Rap, bdef, Package + "ZA_RAP_DISCOUNT#")).IsTrue();

        // a projection's "use action" is the action of the base
        var used = symbols[Package + "ZC_RAP_TRAVEL#ACCEPTTRAVEL()."];
        await Assert.That(used.Relationships.Select(r => r.Symbol)).Contains(Package + "ZI_RAP_TRAVEL#ACCEPTTRAVEL().");
    }

    [Test]
    public async Task BehaviorPoolsAndEml()
    {
        var symbols = Symbols(Rap);
        const string pool = "src/zbp_i_rap_travel.clas.locals_imp.abap";
        // the handler method implements the action
        var handler = symbols[Package + "ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL()."];
        await Assert.That(handler.Relationships.Any(r => r.Symbol == Package + "ZI_RAP_TRAVEL#ACCEPTTRAVEL()." && r.IsImplementation)).IsTrue();
        await Assert.That(symbols[Package + "ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES()."].Relationships.Select(r => r.Symbol)).Contains(Package + "ZI_RAP_TRAVEL#VALIDATEDATES().");
        // aliases of the behavior definition, associations, FIELDS
        await Assert.That(Has(Rap, pool, Package + "ZI_RAP_TRAVEL#")).IsTrue();
        await Assert.That(Has(Rap, pool, Package + "ZI_RAP_TRAVEL#_BOOKING.")).IsTrue();
        await Assert.That(Has(Rap, pool, Package + "ZI_RAP_TRAVEL#OVERALLSTATUS.")).IsTrue();
        await Assert.That(Has(Rap, pool, Package + "ZI_RAP_BOOKING#BOOKINGDATE.")).IsTrue();
        await Assert.That(Has(Rap, "src/zbp_i_rap_travel.clas.abap", Package + "ZI_RAP_TRAVEL#")).IsTrue();

        const string consumer = "src/zcl_rap_travel_consumer.clas.abap";
        await Assert.That(Has(Rap, consumer, Package + "ZI_RAP_TRAVEL#ACCEPTTRAVEL().")).IsTrue();
        await Assert.That(Has(Rap, consumer, Package + "ZI_RAP_TRAVEL#")).IsTrue();
        // SELECT from the SQL view of a DDIC-based view
        await Assert.That(Has(Rap, consumer, Package + "ZI_RAP_AGENCY#")).IsTrue();
        // field names in ABAP SQL: elements of the entity, fields of the table (also "alias~field")
        await Assert.That(Has(Rap, consumer, Package + "ZI_RAP_TRAVEL#AGENCYID.")).IsTrue();
        await Assert.That(Has(Rap, consumer, Package + "ZI_RAP_TRAVEL#OVERALLSTATUS.")).IsTrue();
        await Assert.That(Has(Rap, consumer, Package + "ZRAP_ATRAVEL#TRAVEL_ID.")).IsTrue();
    }

    [Test]
    public async Task ServicesAndBindings()
    {
        var symbols = Symbols(Rap);
        const string srvd = "src/zui_rap_travel.srvd.srvdsrv";
        await Assert.That(symbols[Package + "SRVD/ZUI_RAP_TRAVEL#"].Kind).IsEqualTo(SymbolInformation.Types.Kind.Interface);
        var exposed = symbols[Package + "SRVD/ZUI_RAP_TRAVEL#TRAVEL."];
        await Assert.That(exposed.Relationships.Any(r => r.Symbol == Package + "ZC_RAP_TRAVEL#" && r.IsTypeDefinition)).IsTrue();
        await Assert.That(Has(Rap, srvd, Package + "ZC_RAP_TRAVEL#")).IsTrue();
        await Assert.That(symbols.ContainsKey(Package + "SRVD/ZUI_RAP_TRAVEL#ZI_RAP_AGENCY.")).IsTrue();

        var binding = symbols[Package + "SRVB/ZUI_RAP_TRAVEL_O4#"];
        await Assert.That(binding.Documentation.Any(d => d.Contains("ODATA V4", StringComparison.Ordinal))).IsTrue();
        await Assert.That(Has(Rap, "src/zui_rap_travel_o4.srvb.xml", Package + "SRVD/ZUI_RAP_TRAVEL#")).IsTrue();
    }

    [Test]
    public async Task HierarchiesTableFunctionsAndCustomEntities()
    {
        var root = Path.Combine(Path.GetTempPath(), "scip-abap-cds-kinds-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(root, "src"));
        try
        {
            File.WriteAllText(Path.Combine(root, "src", "zi_orgunit.ddls.asddls"), """
                define view entity ZI_OrgUnit as select from zorgunit
                  association to ZI_OrgUnit as _Parent on $projection.ParentID = _Parent.NodeID
                { key node_id as NodeID, parent_id as ParentID, name as Name, _Parent }
                """);
            File.WriteAllText(Path.Combine(root, "src", "zi_orgunit_h.ddls.asddls"), """
                define hierarchy ZI_OrgUnit_H
                  as parent child hierarchy (
                    source ZI_OrgUnit
                    child to parent association _Parent
                    siblings order by Name ascending
                  )
                { key NodeID, ParentID as Parent }
                """);
            File.WriteAllText(Path.Combine(root, "src", "zi_amdp.ddls.asddls"), """
                define table function ZI_Amdp
                  with parameters p_client : abap.clnt
                  returns { key client : abap.clnt; total : abap.int4; }
                  implemented by method zcl_amdp=>get_totals;
                """);
            File.WriteAllText(Path.Combine(root, "src", "zcl_amdp.clas.abap"), """
                CLASS zcl_amdp DEFINITION PUBLIC.
                  PUBLIC SECTION.
                    INTERFACES if_amdp_marker_hdb.
                    CLASS-METHODS get_totals FOR TABLE FUNCTION zi_amdp.
                ENDCLASS.
                CLASS zcl_amdp IMPLEMENTATION.
                  METHOD get_totals BY DATABASE FUNCTION FOR HDB LANGUAGE SQLSCRIPT.
                    RETURN SELECT 1 AS client, 2 AS total FROM dummy;
                  ENDMETHOD.
                ENDCLASS.
                """);

            var index = IndexerTests.Build(root);
            var package = $"scip-abap abap {Path.GetFileName(root)} . ";
            var symbols = Symbols(index);
            await Assert.That(symbols.ContainsKey(package + "ZI_ORGUNIT_H#PARENT.")).IsTrue();
            await Assert.That(Has(index, "src/zi_orgunit_h.ddls.asddls", package + "ZI_ORGUNIT#")).IsTrue();
            await Assert.That(Has(index, "src/zi_orgunit_h.ddls.asddls", package + "ZI_ORGUNIT#_PARENT.")).IsTrue();
            await Assert.That(Has(index, "src/zi_orgunit_h.ddls.asddls", package + "ZI_ORGUNIT#PARENTID.")).IsTrue();
            await Assert.That(symbols.ContainsKey(package + "ZI_AMDP#TOTAL.")).IsTrue();
            await Assert.That(symbols.ContainsKey(package + "ZI_AMDP#(P_CLIENT)")).IsTrue();
            await Assert.That(Has(index, "src/zi_amdp.ddls.asddls", package + "ZCL_AMDP#GET_TOTALS().")).IsTrue();
            await Assert.That(IndexLinter.Lint(index).Select(d => d.ToString()).ToList()).IsEmpty();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task AbapUsesCdsTypes()
    {
        // the CDS entity is a structure for the syntax check: "zi_rap_travel-travelid" is not void
        var reg = new Registry();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(Project("rap"), "src")))
        {
            reg.AddFile(new Files.MemoryFile(Path.GetFileName(file), await File.ReadAllTextAsync(file)));
        }

        reg.Parse();
        var ddls = (Objects.DataDefinition)reg.GetObject("DDLS", "ZI_RAP_TRAVEL")!;
        var type = ddls.ParseType(reg);
        await Assert.That(type is Types.Basic.StructureType).IsTrue();
        var structure = (Types.Basic.StructureType)type;
        await Assert.That(structure.GetComponentByName("TravelID") is Types.Basic.NumericType).IsTrue();
        await Assert.That(structure.GetComponentByName("BeginDate") is Types.Basic.DateType).IsTrue();

        // projections take the types of their base
        var projection = (Types.Basic.StructureType)((Objects.DataDefinition)reg.GetObject("DDLS", "ZC_RAP_TRAVEL")!).ParseType(reg);
        await Assert.That(projection.GetComponentByName("EndDate") is Types.Basic.DateType).IsTrue();

        // the ABAP using it has no syntax errors, as with @abaplint/core
        var consumer = (Objects.Class)reg.GetObject("CLAS", "ZCL_RAP_TRAVEL_CONSUMER")!;
        var result = new Syntax.SyntaxLogic(reg, consumer).Run();
        await Assert.That(result.Issues.Select(i => i.GetMessage()).ToList()).IsEmpty();
    }

    [Test]
    public async Task BehaviorHandlerMethodsKeepTheirPlainSymbolsAndAreNotInterfaceImplementations()
    {
        var document = Rap.Documents.Single(d => d.RelativePath == "src/zbp_i_rap_travel.clas.locals_imp.abap");
        var handler = document.Symbols.Where(s => s.Symbol.StartsWith(Package + "ZBP_I_RAP_TRAVEL/LHC_TRAVEL#", StringComparison.Ordinal) && s.Symbol.EndsWith("().", StringComparison.Ordinal)).ToList();
        await Assert.That(handler.Select(s => s.DisplayName)).Contains("acceptTravel");
        await Assert.That(handler.Any(s => s.Symbol.Contains('`', StringComparison.Ordinal) || s.DisplayName.Contains('~', StringComparison.Ordinal))).IsFalse();
        await Assert.That(document.Occurrences.Any(o => o.Symbol == Package + "ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL()." && o.TryGetEnclosingSourceRange(out _))).IsTrue();
    }

    /// <summary>The roles of the occurrences of <paramref name="symbol"/> spanning <paramref name="text"/> on the first line of the rap fixture's file starting with <paramref name="line"/>.</summary>
    private static List<int> RapRoles(string file, string line, string text, string symbol, int skip = 0)
    {
        var path = "src/" + file;
        var rows = File.ReadAllLines(Path.Combine(Project("rap"), path));
        var row = Array.FindIndex(rows, r => r.TrimStart().StartsWith(line, StringComparison.Ordinal));
        var column = row < 0 ? -1 : rows[row].IndexOf(text, StringComparison.Ordinal);
        if (column >= 0)
        {
            column += skip;
            text = text[skip..];
        }

        if (column < 0)
        {
            throw new InvalidOperationException($"no '{text}' on a line starting with '{line}'");
        }

        return [.. Rap.Documents.Single(d => d.RelativePath == path).Occurrences
            .Where(o => o.Symbol == Package + symbol && o.TryGetSourceRange(out var r) && r.Start.Line == row && r.Start.Character == column && r.End.Character == column + text.Length)
            .Select(o => o.SymbolRoles)];
    }

    private const int Access = (int)(SymbolRole.ReadAccess | SymbolRole.WriteAccess);

    [Test]
    public async Task EmlWritesAndReadsTheEntityNamedAfterEntity()
    {
        const string pool = "zbp_i_rap_travel.clas.locals_imp.abap";
        const string consumer = "zcl_rap_travel_consumer.clas.abap";
        // the first "ENTITY Travel" of the pool is READ ENTITIES OF … IN LOCAL MODE in get_instance_features
        await Assert.That(RapRoles(pool, "ENTITY Travel", "Travel", "ZI_RAP_TRAVEL#").Select(r => r & Access)).IsEquivalentTo([(int)SymbolRole.ReadAccess]);
        await Assert.That(RapRoles(pool, "ENTITY Travel ALL FIELDS", "Travel", "ZI_RAP_TRAVEL#").Select(r => r & Access)).IsEquivalentTo([(int)SymbolRole.ReadAccess]);
        await Assert.That(RapRoles(pool, "ENTITY Travel FIELDS ( BeginDate", "Travel", "ZI_RAP_TRAVEL#").Select(r => r & Access)).IsEquivalentTo([(int)SymbolRole.ReadAccess]);
        await Assert.That(RapRoles(consumer, "ENTITY Travel", "Travel", "ZI_RAP_TRAVEL#").Select(r => r & Access)).IsEquivalentTo([(int)SymbolRole.WriteAccess]);
        // the root after ENTITIES OF names the behavior definition: no access
        await Assert.That(RapRoles(consumer, "MODIFY ENTITIES OF zi_rap_travel", "zi_rap_travel", "ZI_RAP_TRAVEL#").All(r => (r & Access) == 0)).IsTrue();
    }

    [Test]
    public async Task OpenSqlReadsACdsEntityButATypeDoesNot()
    {
        const string consumer = "zcl_rap_travel_consumer.clas.abap";
        await Assert.That(RapRoles(consumer, "SELECT * FROM zi_rap_travel", "zi_rap_travel", "ZI_RAP_TRAVEL#").Select(r => r & Access)).IsEquivalentTo([(int)SymbolRole.ReadAccess]);
        await Assert.That(RapRoles(consumer, "TYPES tt_create TYPE TABLE FOR CREATE zi_rap_travel.", "zi_rap_travel", "ZI_RAP_TRAVEL#").All(r => (r & Access) == 0)).IsTrue();
        await Assert.That(RapRoles(consumer, "TYPES tt_travels TYPE STANDARD TABLE OF zi_rap_travel", "zi_rap_travel", "ZI_RAP_TRAVEL#").All(r => (r & Access) == 0)).IsTrue();
    }

    [Test]
    public async Task ResponseComponentsLinkTheEntityWithoutAccess()
    {
        const string pool = "zbp_i_rap_travel.clas.locals_imp.abap";
        const string consumer = "zcl_rap_travel_consumer.clas.abap";
        foreach (var (file, line, text, symbol) in new[]
                 {
                     (pool, "APPEND VALUE #( %cid = travel-%cid", "mapped-travel", "ZI_RAP_TRAVEL#"),
                     (pool, "APPEND VALUE #( %tky = <travel>-%tky ) TO failed-travel.", "failed-travel", "ZI_RAP_TRAVEL#"),
                     (pool, "%element-BeginDate = if_abap_behv=>mk-on ) TO reported-travel.", "reported-travel", "ZI_RAP_TRAVEL#"),
                     (pool, "BookingID = booking-BookingID ) TO mapped-booking.", "mapped-booking", "ZI_RAP_BOOKING#"),
                     (consumer, "IF failed-travel IS NOT INITIAL.", "failed-travel", "ZI_RAP_TRAVEL#"),
                 })
        {
            var roles = RapRoles(file, line, text, symbol, text.IndexOf('-', StringComparison.Ordinal) + 1);
            await Assert.That(roles).IsNotEmpty();
            await Assert.That(roles.All(r => (r & Access) == 0)).IsTrue();
        }
    }
}
