using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>Indexes the abapGit fixture under testdata/basic and checks the output against golden snapshots.</summary>
public class IndexerTests
{
    private const string Package = "scip-abap abap basic . ";

    private static string Project => Path.Combine(AppContext.BaseDirectory, "testdata", "basic");

    /// <summary>The goldens live in the source tree; set UPDATE_SNAPSHOTS=1 to rewrite them there.</summary>
    private static string SourceGoldens([System.Runtime.CompilerServices.CallerFilePath] string path = "") =>
        Path.Combine(Path.GetDirectoryName(path)!, "testdata", "basic-snapshots");

    private static readonly Lazy<Index> Built = new(() => Build(Project));

    internal static Index Build(string root, AbapIndexerSettings? settings = null)
    {
        var indexer = new AbapProjectIndexer(root, settings ?? new AbapIndexerSettings(), _ => { });
        var index = new Index { Metadata = indexer.CreateMetadata() };
        index.ExternalSymbols.AddRange(indexer.Run(index.Documents.Add));
        return index;
    }

    /// <summary>The documents with a golden snapshot (XML files without occurrences are not emitted).</summary>
    public static IEnumerable<string> Documents() =>
        Directory.EnumerateFiles(Path.Combine(Project + "-snapshots", "src")).Select(f => "src/" + Path.GetFileName(f)).Order(StringComparer.Ordinal);

    [Test]
    [MethodDataSource(nameof(Documents))]
    public async Task MatchesGoldenSnapshot(string relativePath)
    {
        var doc = Built.Value.Documents.Single(d => d.RelativePath == relativePath).Clone();
        var actual = SnapshotFormatter.FormatSnapshot(doc, "*", SymbolFormatter.Verbose, Path.Combine(Project, relativePath));
        await Assert.That(actual.Errors).IsEmpty();
        var golden = Path.Combine(SourceGoldens(), relativePath);
        if (Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(golden)!);
            await File.WriteAllTextAsync(golden, actual.Text);
        }

        var expected = await File.ReadAllTextAsync(Path.Combine(Project + "-snapshots", relativePath));
        await Assert.That(actual.Text).IsEqualTo(expected);
    }

    [Test]
    public async Task ResolvesReferencesAcrossObjects()
    {
        var occurrences = Built.Value.Documents.SelectMany(d => d.Occurrences.Select(o => (d.RelativePath, o.Symbol, o.SymbolRoles))).ToList();
        var calls = Built.Value.Documents.SelectMany(d => d.Occurrences.Where(o => o.Has(OccurrenceRole.Call)).Select(o => (d.RelativePath, o.Symbol))).ToList();

        // a form defined in an include, called from the report (a call: OccurrenceRole.Call)
        await Assert.That(calls).Contains(("src/zshapes.prog.abap", Package + "ZSHAPES_FORMS/PRINT()."));

        // an inherited attribute, written in the subclass
        await Assert.That(occurrences.Any(o => o.RelativePath == "src/zcl_circle.clas.abap" && o.Symbol == Package + "ZCL_BASE#MV_NAME."
            && (o.SymbolRoles & (int)SymbolRole.WriteAccess) != 0)).IsTrue();

        // a function module called by name, and its parameter used in its body
        await Assert.That(calls).Contains(("src/zshapes.prog.abap", Package + "Z_SHAPE_LOG()."));
        await Assert.That(occurrences.Any(o => o.Symbol == Package + "Z_SHAPE_LOG().(IV_TEXT)")).IsTrue();

        // the function group's global data belongs to its main program SAPLZSHAPES, not to the report ZSHAPES
        await Assert.That(occurrences).Contains(("src/zshapes.fugr.z_shape_log.abap", Package + "SAPLZSHAPES/GT_LOG.", (int)SymbolRole.WriteAccess));

        // a dictionary structure used as a type
        await Assert.That(occurrences).Contains(("src/zshapes.prog.abap", Package + "ZSHAPE_ROW#", 0));
    }

    private static (Occurrence Occurrence, ScipSharp.Range Enclosing) EnclosedDefinition(string relativePath, string symbol)
    {
        var document = Built.Value.Documents.Single(d => d.RelativePath == relativePath);
        var occurrence = document.Occurrences.Single(o => o.Symbol == Package + symbol && o.TryGetEnclosingSourceRange(out _));
        occurrence.TryGetEnclosingSourceRange(out var enclosing);
        return (occurrence, enclosing);
    }

    [Test]
    public async Task AMethodImplementationIsADefinitionEnclosingItsBody()
    {
        // METHOD constructor. ... ENDMETHOD. on lines 12 to 16 of zcl_circle: the declaration on line 5 stays the other definition
        var (occurrence, enclosing) = EnclosedDefinition("src/zcl_circle.clas.abap", "ZCL_CIRCLE#CONSTRUCTOR().");
        await Assert.That((occurrence.SymbolRoles & (int)SymbolRole.Definition) != 0).IsTrue();
        await Assert.That(occurrence.GetSourceRange()!.Value.Start.Line).IsEqualTo(11);
        await Assert.That(enclosing.Start.Line).IsEqualTo(11);
        await Assert.That(enclosing.End.Line).IsEqualTo(15);

        var occurrences = Built.Value.Documents.Single(d => d.RelativePath == "src/zcl_circle.clas.abap").Occurrences.Where(o => o.Symbol == Package + "ZCL_CIRCLE#CONSTRUCTOR().").ToList();
        await Assert.That(occurrences.Count).IsEqualTo(2);
        await Assert.That(occurrences.Count(o => !o.TryGetEnclosingSourceRange(out _) && (o.SymbolRoles & (int)SymbolRole.Definition) != 0)).IsEqualTo(1);
    }

    [Test]
    public async Task CallsInsideAMethodBodyFallInsideItsEnclosingRange()
    {
        var (_, enclosing) = EnclosedDefinition("src/zcl_circle.clas.abap", "ZCL_CIRCLE#CONSTRUCTOR().");
        var document = Built.Value.Documents.Single(d => d.RelativePath == "src/zcl_circle.clas.abap");

        // the read of iv_radius into mv_radius on line 14 and the write of mv_name on line 15 are inside, the next method's body is not
        var inside = document.Occurrences.Where(o => o.TryGetSourceRange(out var r) && r.Start >= enclosing.Start && r.Start < enclosing.End).Select(o => o.Symbol).ToList();
        await Assert.That(inside).Contains(Package + "ZCL_CIRCLE#MV_RADIUS.");
        await Assert.That(inside).Contains(Package + "ZCL_BASE#MV_NAME.");
        await Assert.That(inside).DoesNotContain(Package + "ZCL_BASE#C_PI.");
    }

    private static List<string> SymbolsInside(string relativePath, string symbol)
    {
        var (_, enclosing) = EnclosedDefinition(relativePath, symbol);
        return Built.Value.Documents.Single(d => d.RelativePath == relativePath).Occurrences
            .Where(o => o.TryGetSourceRange(out var r) && r.Start >= enclosing.Start && r.Start < enclosing.End)
            .Select(o => o.Symbol)
            .ToList();
    }

    [Test]
    public async Task ClassesImplementingOneInterfaceMethodGetASymbolEachAndTheirOwnCalls()
    {
        const string circle = "ZCL_CIRCLE#`ZIF_SHAPE~AREA`().";
        const string square = "ZCL_SQUARE#`ZIF_SHAPE~AREA`().";
        var symbols = Built.Value.Documents.SelectMany(d => d.Symbols).ToDictionary(s => s.Symbol, StringComparer.Ordinal);

        // both are definitions enclosing their METHOD .. ENDMETHOD, and neither is the interface's method
        var (circleDef, circleRange) = EnclosedDefinition("src/zcl_circle.clas.abap", circle);
        var (squareDef, squareRange) = EnclosedDefinition("src/zcl_square.clas.abap", square);
        await Assert.That((circleDef.SymbolRoles & (int)SymbolRole.Definition) != 0).IsTrue();
        await Assert.That((squareDef.SymbolRoles & (int)SymbolRole.Definition) != 0).IsTrue();
        await Assert.That(circleRange.Start.Line).IsEqualTo(17);
        await Assert.That(circleRange.End.Line).IsEqualTo(20);
        await Assert.That(squareRange.Start.Line).IsEqualTo(15);
        await Assert.That(squareRange.End.Line).IsEqualTo(17);
        await Assert.That(circleDef.GetSourceRange()!.Value.Start.Character).IsEqualTo(19);

        // each implements the interface's method
        foreach (var impl in new[] { circle, square })
        {
            var info = symbols[Package + impl];
            await Assert.That(info.Kind).IsEqualTo(SymbolInformation.Types.Kind.Method);
            await Assert.That(info.Relationships.Any(r => r.Symbol == Package + "ZIF_SHAPE#AREA()." && r.IsImplementation)).IsTrue();
        }

        // the calls and reads inside a body are that class's: no mixing
        var inCircle = SymbolsInside("src/zcl_circle.clas.abap", circle);
        var inSquare = SymbolsInside("src/zcl_square.clas.abap", square);
        await Assert.That(inCircle).Contains(Package + "ZCL_BASE#C_PI.");
        await Assert.That(inCircle).DoesNotContain(Package + "ZCL_SQUARE#SIDE_SQUARED().");
        await Assert.That(inSquare).Contains(Package + "ZCL_SQUARE#SIDE_SQUARED().");
        await Assert.That(inSquare).DoesNotContain(Package + "ZCL_BASE#C_PI.");
    }

    [Test]
    public async Task ARedefinitionsBodyDefinesTheRedefinitionNotTheInheritedMethod()
    {
        // METHOD describe. in zcl_ring redefines zcl_base's: the syntax check resolves the name to zcl_base's declaration
        var (definition, enclosing) = EnclosedDefinition("src/zcl_ring.clas.abap", "ZCL_RING#DESCRIBE().");
        await Assert.That((definition.SymbolRoles & (int)SymbolRole.Definition) != 0).IsTrue();
        await Assert.That(enclosing.Start.Line).IsEqualTo(7);
        await Assert.That(enclosing.End.Line).IsEqualTo(9);

        // the call inside the body is the redefinition's
        await Assert.That(SymbolsInside("src/zcl_ring.clas.abap", "ZCL_RING#DESCRIBE().")).Contains(Package + "ZCL_RING#WIDTH().");

        // the inherited method is defined only in zcl_base, and the redefinition is related to it
        var inherited = Built.Value.Documents.SelectMany(d => d.Occurrences.Select(o => (d.RelativePath, Occurrence: o)))
            .Where(o => o.Occurrence.Symbol == Package + "ZCL_BASE#DESCRIBE()." && (o.Occurrence.SymbolRoles & (int)SymbolRole.Definition) != 0)
            .Select(o => o.RelativePath).Distinct().ToList();
        await Assert.That(inherited).IsEquivalentTo(["src/zcl_base.clas.abap"]);
        var symbols = Built.Value.Documents.SelectMany(d => d.Symbols).ToDictionary(s => s.Symbol, StringComparer.Ordinal);
        await Assert.That(symbols[Package + "ZCL_RING#DESCRIBE()."].Relationships.Any(r => r.Symbol == Package + "ZCL_BASE#DESCRIBE()." && r.IsImplementation)).IsTrue();
    }

    [Test]
    public async Task TheInterfaceMethodKeepsItsReferencesAndIsNoLongerDefinedByImplementers()
    {
        var interfaceMethod = Package + "ZIF_SHAPE#AREA().";
        var occurrences = Built.Value.Documents.SelectMany(d => d.Occurrences.Select(o => (d.RelativePath, Occurrence: o))).Where(o => o.Occurrence.Symbol == interfaceMethod).ToList();

        // the calls through the interface, in the base class and in a consumer that only knows the interface or an alias of it
        await Assert.That(occurrences.Any(o => o.RelativePath == "src/zcl_base.clas.abap" && (o.Occurrence.SymbolRoles & (int)SymbolRole.Definition) == 0)).IsTrue();
        await Assert.That(occurrences.Any(o => o.RelativePath == "src/zcl_shape_user.clas.abap" && (o.Occurrence.SymbolRoles & (int)SymbolRole.Definition) == 0)).IsTrue();

        // the only definition is the interface's own declaration
        await Assert.That(occurrences.Where(o => (o.Occurrence.SymbolRoles & (int)SymbolRole.Definition) != 0).Select(o => o.RelativePath)).IsEquivalentTo(["src/zif_shape.intf.abap"]);
    }

    [Test]
    public async Task AnAliasOfAnInterfaceMethodRefersToTheClassesImplementation()
    {
        var symbols = Built.Value.Documents.SelectMany(d => d.Symbols).ToDictionary(s => s.Symbol, StringComparer.Ordinal);
        var alias = symbols[Package + "ZCL_SQUARE#GET_AREA."];
        await Assert.That(alias.Relationships.Any(r => r.Symbol == Package + "ZCL_SQUARE#`ZIF_SHAPE~AREA`()." && r.IsReference)).IsTrue();
        await Assert.That(symbols[Package + "ZCL_SQUARE#"].Relationships.Any(r => r.Symbol == Package + "ZIF_SHAPE#" && r.IsImplementation)).IsTrue();
    }

    [Test]
    public async Task AFormAndAFunctionModuleEncloseTheirBodies()
    {
        var (_, form) = EnclosedDefinition("src/zshapes_forms.prog.abap", "ZSHAPES_FORMS/PRINT().");
        await Assert.That(form.Start.Line).IsEqualTo(0);
        await Assert.That(form.End.Line).IsEqualTo(5);

        var (_, module) = EnclosedDefinition("src/zshapes.fugr.z_shape_log.abap", "Z_SHAPE_LOG().");
        await Assert.That(module.End.Line).IsGreaterThan(module.Start.Line);
    }

    [Test]
    public async Task DescribesInheritanceAndRedefinitions()
    {
        var symbols = Built.Value.Documents.SelectMany(d => d.Symbols).ToDictionary(s => s.Symbol, StringComparer.Ordinal);
        var circle = symbols[Package + "ZCL_CIRCLE#"];
        await Assert.That(circle.Kind).IsEqualTo(SymbolInformation.Types.Kind.Class);
        await Assert.That(circle.Relationships.Select(r => r.Symbol)).Contains(Package + "ZCL_BASE#");
        await Assert.That(symbols[Package + "ZCL_BASE#"].Relationships.Select(r => r.Symbol)).Contains(Package + "ZIF_SHAPE#");
        await Assert.That(symbols[Package + "ZCL_CIRCLE#CONSTRUCTOR()."].Documentation[0]).Contains("\"! Creates a circle");
    }

    [Test]
    public async Task VoidReferencesBecomeExternalSymbols()
    {
        var external = Built.Value.ExternalSymbols.Select(s => s.Symbol).ToList();
        await Assert.That(external).Contains("scip-abap abap . . CL_SALV_TABLE#");
        await Assert.That(external.All(s => s.StartsWith("scip-abap abap . . ", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task MetadataAndDocuments()
    {
        var index = Built.Value;
        await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-abap");
        await Assert.That(index.Metadata.ProjectRoot).StartsWith("file://");
        foreach (var d in index.Documents)
        {
            await Assert.That(d.PositionEncoding).IsEqualTo(PositionEncoding.Utf16CodeUnitOffsetFromLineStart);
            await Assert.That(d.Language).IsEqualTo(d.RelativePath.EndsWith(".xml", StringComparison.Ordinal) ? "xml" : "abap");
        }
    }

    [Test]
    public async Task PackageNameAndVersionCanBeSet()
    {
        var index = Build(Project, new AbapIndexerSettings(PackageName: "shapes", PackageVersion: "1.0"));
        await Assert.That(index.Documents.SelectMany(d => d.Symbols).Any(s => s.Symbol == "scip-abap abap shapes 1.0 ZCL_CIRCLE#")).IsTrue();
    }

    [Test]
    public async Task UnknownReleaseIsAnError()
    {
        await Assert.That(() => Build(Project, new AbapIndexerSettings(Release: "v999"))).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task IndexerWritesAParsableScipFile()
    {
        var output = Path.Combine(Path.GetTempPath(), $"scip-abap-{Guid.NewGuid():N}.scip");
        try
        {
            var code = await new AbapIndexer().IndexAsync(new IndexerOptions(Project, output, ["--release=v740sp08"]), CancellationToken.None);
            await Assert.That(code).IsEqualTo(0);
            var parsed = Index.Parser.ParseFrom(await File.ReadAllBytesAsync(output));
            await Assert.That(parsed.Documents.Count).IsEqualTo(Built.Value.Documents.Count);
            await Assert.That(parsed.Metadata.ToolInfo.Arguments).Contains("--release=v740sp08");
        }
        finally
        {
            File.Delete(output);
        }
    }
}
