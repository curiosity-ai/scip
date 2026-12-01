using ScipSharp.Indexer.Ui5.Controls;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>The embedded OpenUI5 control metadata and its use in views (inheritance, member kinds, default aggregations, custom controls).</summary>
public class ControlMetadataTests
{
    private static Ui5ClassRegistry Registry => new(Ui5Metadata.Default);

    [Test]
    public async Task EmbeddedMetadataCoversTheMainLibraries()
    {
        var metadata = Ui5Metadata.Default;
        await Assert.That(metadata.Version).StartsWith("OpenUI5 1.");
        await Assert.That(metadata.ClassCount).IsGreaterThan(800);
        foreach (var name in new[] { "sap.m.Button", "sap.f.DynamicPage", "sap.ui.layout.form.SimpleForm", "sap.ui.table.Table", "sap.uxap.ObjectPageLayout", "sap.tnt.SideNavigation", "sap.ui.unified.Calendar", "sap.ui.core.mvc.XMLView" })
        {
            await Assert.That(metadata.Class(name)).IsNotNull().Because(name);
        }

        await Assert.That(metadata.Class("sap.m.Button")!.Library).IsEqualTo("sap.m");
        await Assert.That(metadata.Class("sap.m.Button")!.BaseClass).IsEqualTo("sap.ui.core.Control");
    }

    [Test]
    public async Task MembersResolveToTheirDeclaringClass()
    {
        var r = Registry;
        await Assert.That(r.Member("sap.m.Button", "text")!.Owner.Name).IsEqualTo("sap.m.Button");
        await Assert.That(r.Member("sap.m.Button", "visible")!.Owner.Name).IsEqualTo("sap.ui.core.Control");
        await Assert.That(r.Member("sap.m.Button", "busy")!.Owner.Name).IsEqualTo("sap.ui.core.Control");
        await Assert.That(r.Member("sap.m.Button", "tooltip")!.Owner.Name).IsEqualTo("sap.ui.core.Element");
        await Assert.That(r.Member("sap.m.Button", "id")!.Owner.Name).IsEqualTo("sap.ui.base.ManagedObject");
        await Assert.That(r.Member("sap.m.Table", "items")!.Owner.Name).IsEqualTo("sap.m.ListBase");
        await Assert.That(r.Member("sap.m.Button", "nope")).IsNull();
        await Assert.That(r.IsComplete("sap.m.Button")).IsTrue();
        await Assert.That(r.IsComplete("sap.ui.comp.smarttable.SmartTable")).IsFalse();
    }

    [Test]
    public async Task MemberKindsAndFlags()
    {
        var r = Registry;
        await Assert.That(r.Member("sap.m.Button", "text")!.Kind).IsEqualTo(MemberKind.Property);
        await Assert.That(r.Member("sap.m.Button", "press")!.Kind).IsEqualTo(MemberKind.Event);
        await Assert.That(r.Member("sap.m.Page", "content")!.Kind).IsEqualTo(MemberKind.Aggregation);
        await Assert.That(r.Member("sap.m.Page", "content")!.Multiple).IsTrue();
        await Assert.That(r.Member("sap.m.Button", "ariaLabelledBy")!.Kind).IsEqualTo(MemberKind.Association);
        await Assert.That(r.Member("sap.ui.core.mvc.XMLView", "controllerName")!.Kind).IsEqualTo(MemberKind.Special);
        await Assert.That(r.Member("sap.m.Button", "tap")!.Deprecated).IsTrue();
        await Assert.That(r.Member("sap.m.Button", "text")!.Documentation).Contains("(property) sap.m.Button#text: string");
    }

    [Test]
    public async Task DefaultAggregationsAreInherited()
    {
        var r = Registry;
        await Assert.That(r.DefaultAggregation("sap.m.Page")!.Name).IsEqualTo("content");
        await Assert.That(r.DefaultAggregation("sap.ui.core.mvc.XMLView")!.Owner.Name).IsEqualTo("sap.ui.core.mvc.View");
        await Assert.That(r.DefaultAggregation("sap.m.ColumnListItem")!.Name).IsEqualTo("cells");
        await Assert.That(r.DefaultAggregation("sap.m.Button")).IsNull();
    }

    [Test]
    public async Task ParsesTheGeneratedFormatAndSurvivesCycles()
    {
        var metadata = new Ui5Metadata();
        metadata.Parse(new StringReader("""
            #ui5-metadata	test
            L	lib
            C	lib.A	lib.B	items		A class
            a	items	lib.A	m	Items
            C	lib.B	lib.A			cycle
            p	text	string	d	Text
            garbage line
            """.Replace("            ", "")));
        var r = new Ui5ClassRegistry(metadata);
        await Assert.That(r.Member("lib.A", "text")!.Deprecated).IsTrue();
        await Assert.That(r.IsComplete("lib.A")).IsFalse();
        await Assert.That(r.Chain("lib.A").Count()).IsEqualTo(2);
    }

    private static readonly Dictionary<string, string> Files = new()
    {
        ["webapp/manifest.json"] = """{ "sap.app": { "id": "my.app" } }""",
        ["webapp/view/Main.view.xml"] = """
            <mvc:View controllerName="my.app.controller.Main" xmlns="sap.m" xmlns:mvc="sap.ui.core.mvc" xmlns:c="my.app.control" xmlns:x="other.lib">
              <Page title="T" showNavButton="true" busy="true" tooltip="tip" ariaLabelledBy="t" navButtonPress=".onBack" colour="red">
                <Button text="B" tap=".onBack"/>
                <content><Text text="t"/></content>
                <c:Stars value="3" visible="true" rated=".onRated" bogus="1"><Text/></c:Stars>
                <c:Badge label="L" press=".onBack"/>
                <x:Thing anything="1"/>
              </Page>
            </mvc:View>
            """,
        ["webapp/controller/Main.controller.js"] = """
            sap.ui.define(["sap/ui/core/mvc/Controller"], function (Controller) {
              return Controller.extend("my.app.controller.Main", { onBack: function () {}, onRated: function () {} });
            });
            """,
        ["webapp/control/Stars.js"] = """
            sap.ui.define(["sap/ui/core/Control"], function (Control) {
              return Control.extend("my.app.control.Stars", {
                metadata: {
                  // comments and trailing commas are fine
                  properties: { value: { type: "int", defaultValue: 0 }, },
                  events: { rated: {} },
                  aggregations: { parts: { type: "sap.ui.core.Control", multiple: true } },
                  defaultAggregation: "parts",
                },
                renderer: function () {}
              });
            });
            """,
        ["webapp/control/Badge.ts"] = """
            import Button from "sap/m/Button";
            /** @namespace my.app.control */
            export default class Badge extends Button {
              static readonly metadata = { properties: { label: "string" } };
            }
            """,
    };

    private static List<string> At(Index index, string text, bool definitions = false, string path = "webapp/view/Main.view.xml") =>
        TestSupport.SymbolsAt(index, path, Files[path], text, definitions);

    private static List<Diagnostic> DiagnosticsAt(Index index, string text, string path = "webapp/view/Main.view.xml")
    {
        var source = Files[path];
        var offset = source.IndexOf(text, StringComparison.Ordinal);
        var line = source[..offset].Count(c => c == '\n');
        var col = offset - (source.LastIndexOf('\n', offset) + 1);
        return [.. index.Documents.Single(d => d.RelativePath == path).Occurrences
            .Where(o => o.SingleLineRange is { } r && r.Line == line && r.StartCharacter == col)
            .SelectMany(o => o.Diagnostics)];
    }

    [Test]
    public async Task ViewsReferenceDeclaringClassesAndFlagUnknownMembers()
    {
        var index = TestSupport.IndexFiles(Files);
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
        await Assert.That(At(index, "title")).IsEquivalentTo(new[] { "sap.m sap/m/Page#title." });
        await Assert.That(At(index, "busy")).IsEquivalentTo(new[] { "sap.ui.core sap/ui/core/Control#busy." });
        await Assert.That(At(index, "tooltip")).IsEquivalentTo(new[] { "sap.ui.core sap/ui/core/Element#tooltip." });
        await Assert.That(At(index, "ariaLabelledBy")).IsEquivalentTo(new[] { "sap.m sap/m/Page#ariaLabelledBy." });
        await Assert.That(At(index, "controllerName")).IsEquivalentTo(new[] { "sap.ui.core sap/ui/core/mvc/View#controllerName." });
        // Explicit and default aggregations.
        await Assert.That(At(index, "content")).IsEquivalentTo(new[] { "sap.m sap/m/Page#content." });
        await Assert.That(At(index, "Button")).IsEquivalentTo(new[] { "sap.m sap/m/Button#", "sap.m sap/m/Page#content." });
        await Assert.That(At(index, "Page")).IsEquivalentTo(new[] { "sap.m sap/m/Page#", "sap.ui.core sap/ui/core/mvc/View#content." });
        // Unknown attributes of a fully known class get a warning; deprecated members an information.
        await Assert.That(At(index, "colour")).IsEquivalentTo(new[] { "sap.m sap/m/Page#colour." });
        await Assert.That(DiagnosticsAt(index, "colour").Select(d => d.Severity)).IsEquivalentTo(new[] { Severity.Warning });
        await Assert.That(DiagnosticsAt(index, "tap").Select(d => d.Code)).IsEquivalentTo(new[] { "DEPRECATED" });
        await Assert.That(DiagnosticsAt(index, "title")).IsEmpty();
        // Classes outside the metadata: members of the class used, no diagnostics.
        await Assert.That(At(index, "anything")).IsEquivalentTo(new[] { "other.lib other/lib/Thing#anything." });
        await Assert.That(DiagnosticsAt(index, "anything")).IsEmpty();
    }

    [Test]
    public async Task CustomControlsDeclareMembersAndInherit()
    {
        var index = TestSupport.IndexFiles(Files);
        await Assert.That(At(index, "value")).IsEquivalentTo(new[] { "my.app my/app/control/Stars#value." });
        await Assert.That(At(index, "rated")).IsEquivalentTo(new[] { "my.app my/app/control/Stars#rated." });
        await Assert.That(At(index, "visible")).IsEquivalentTo(new[] { "sap.ui.core sap/ui/core/Control#visible." });
        await Assert.That(DiagnosticsAt(index, "bogus").Select(d => d.Severity)).IsEquivalentTo(new[] { Severity.Warning });
        // `rated` is an event of the custom control, so its value is a handler.
        await Assert.That(At(index, "onRated")).IsEquivalentTo(new[] { ". webapp/controller/`Main.controller.js`/onRated0:" });
        // Default aggregation of the custom control.
        await Assert.That(At(index, "<Text/>".Trim('<', '/', '>'))).Contains("my.app my/app/control/Stars#parts.");
        // TypeScript class with static metadata, extending sap.m.Button.
        await Assert.That(At(index, "label")).IsEquivalentTo(new[] { "my.app my/app/control/Badge#label." });
        await Assert.That(At(index, "press")).IsEquivalentTo(new[] { "sap.m sap/m/Button#press." });
        // Definitions in the control scripts.
        const string stars = "webapp/control/Stars.js";
        await Assert.That(At(index, "value", definitions: true, path: stars)).IsEquivalentTo(new[] { "my.app my/app/control/Stars#value." });
        await Assert.That(At(index, "parts", definitions: true, path: stars)).IsEquivalentTo(new[] { "my.app my/app/control/Stars#parts." });
        await Assert.That(At(index, "label", definitions: true, path: "webapp/control/Badge.ts")).IsEquivalentTo(new[] { "my.app my/app/control/Badge#label." });
    }
}
