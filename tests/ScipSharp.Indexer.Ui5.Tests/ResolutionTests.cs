namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>Name resolution across manifest, views, fragments, scripts, metadata and annotations (small in-memory projects).</summary>
public class ResolutionTests
{
    private const string Manifest = """
        {
          "sap.app": {
            "id": "my.app",
            "applicationVersion": { "version": "1.0.0" },
            "dataSources": {
              "main": { "uri": "/sap/opu/odata/sap/ZSRV/", "type": "OData", "settings": { "odataVersion": "2.0" } }
            }
          },
          "sap.ui5": {
            "models": {
              "": { "dataSource": "main" },
              "@i18n": { "type": "sap.ui.model.resource.ResourceModel", "uri": "i18n/i18n.properties" }
            },
            "routing": {
              "routes": [ { "name": "main", "pattern": "", "target": "ListTarget" } ],
              "targets": {
                "ListTarget": {
                  "type": "Component",
                  "name": "sap.fe.templates.ListReport",
                  "options": {
                    "settings": {
                      "entitySet": "Orders",
                      "navigation": { "Items": { "detail": { "route": "main" } } },
                      "controlConfiguration": { "Items/@com.sap.vocabularies.UI.v1.LineItem#Q": {} }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    // V2 metadata in localService/main/metadata.xml (found by the data source name).
    private const string MetadataV2 = """
        <edmx:Edmx Version="1.0" xmlns:edmx="http://schemas.microsoft.com/ado/2007/06/edmx">
          <edmx:DataServices xmlns:m="http://schemas.microsoft.com/ado/2007/08/dataservices/metadata">
            <Schema Namespace="ZSRV" xmlns="http://schemas.microsoft.com/ado/2008/09/edm">
              <EntityType Name="Order">
                <Key><PropertyRef Name="Id"/></Key>
                <Property Name="Id" Type="Edm.String"/>
                <NavigationProperty Name="Items" Relationship="ZSRV.OrderItems" FromRole="FromRole_Order" ToRole="ToRole_Item"/>
              </EntityType>
              <EntityType Name="Item" BaseType="ZSRV.Base">
                <Property Name="Qty" Type="Edm.Int32"/>
              </EntityType>
              <EntityType Name="Base">
                <Property Name="Text" Type="Edm.String"/>
              </EntityType>
              <Association Name="OrderItems">
                <End Type="ZSRV.Order" Multiplicity="1" Role="FromRole_Order"/>
                <End Type="ZSRV.Item" Multiplicity="*" Role="ToRole_Item"/>
                <ReferentialConstraint>
                  <Principal Role="FromRole_Order"><PropertyRef Name="Id"/></Principal>
                  <Dependent Role="ToRole_Item"><PropertyRef Name="Qty"/></Dependent>
                </ReferentialConstraint>
              </Association>
              <EntityContainer Name="ZSRV_Entities" m:IsDefaultEntityContainer="true">
                <EntitySet Name="Orders" EntityType="ZSRV.Order"/>
                <EntitySet Name="Items" EntityType="ZSRV.Item"/>
                <AssociationSet Name="OrderItemsSet" Association="ZSRV.OrderItems">
                  <End EntitySet="Orders" Role="FromRole_Order"/>
                  <End EntitySet="Items" Role="ToRole_Item"/>
                </AssociationSet>
                <FunctionImport Name="Release" ReturnType="ZSRV.Order" EntitySet="Orders" m:HttpMethod="POST">
                  <Parameter Name="Id" Type="Edm.String" Mode="In"/>
                </FunctionImport>
              </EntityContainer>
            </Schema>
          </edmx:DataServices>
        </edmx:Edmx>
        """;

    private const string View = """
        <mvc:View controllerName="my.app.controller.Main" xmlns="sap.m" xmlns:mvc="sap.ui.core.mvc" xmlns:form="sap.ui.layout.form"
            xmlns:core="sap.ui.core" xmlns:c="my.app.control">
          <Page title="{@i18n>title}">
            <form:SimpleForm/>
            <c:Rating/>
            <Table items="{/Orders}">
              <ColumnListItem press="onItem">
                <Text text="{Id}"/>
                <List items="{path: 'Items', sorter: {path: 'Qty'}}">
                  <StandardListItem title="{Text}" info="{Qty}"/>
                </List>
              </ColumnListItem>
            </Table>
            <Button press=".onA" core:require="{H: 'my/app/util/Handler'}"/>
            <Button press="H.go" core:require="{H: 'my/app/util/Handler'}"/>
            <Button press="$controller.onB; .onC($event)"/>
            <Button press=".extension.my.app.ext.Ext.onD"/>
            <Button press="my.app.util.Handler.run"/>
            <Button text="plainText" tooltip="notAHandler"/>
            <core:Fragment fragmentName="my.app.view.Outer" type="XML"/>
          </Page>
        </mvc:View>
        """;

    private static Dictionary<string, string> Files() => new()
    {
        ["webapp/manifest.json"] = Manifest,
        ["webapp/localService/main/metadata.xml"] = MetadataV2,
        ["webapp/view/Main.view.xml"] = View,
        ["webapp/view/Outer.fragment.xml"] = """
            <core:FragmentDefinition xmlns="sap.m" xmlns:core="sap.ui.core">
              <Button press=".onOuter"/>
              <core:Fragment fragmentName="my.app.view.Inner" type="XML"/>
            </core:FragmentDefinition>
            """,
        ["webapp/view/Inner.fragment.xml"] = """<Button xmlns="sap.m" press=".onInner"/>""",
        ["webapp/view/Loaded.fragment.xml"] = """<core:FragmentDefinition xmlns="sap.m" xmlns:core="sap.ui.core"><Button id="b" press=".onLoaded"/></core:FragmentDefinition>""",
        ["webapp/controller/Other.controller.js"] = """
            sap.ui.define(["sap/ui/core/mvc/Controller"], function (Controller) {
              return Controller.extend("my.app.controller.Other", {
                open: function () { return this.loadFragment({ name: "my.app.view.Loaded" }); },
                onLoaded: function () { this.byId("b"); }
              });
            });
            """,
        ["webapp/i18n/i18n.properties"] = "title=Title\n",
    };

    private static (Index Index, Dictionary<string, string> Files) Build()
    {
        var files = Files();
        var warnings = new List<string>();
        var index = TestSupport.IndexFiles(files, warnings);
        return (index, files);
    }

    private static List<string> At(string path, string text, bool definitions = false)
    {
        var (index, files) = Build();
        return TestSupport.SymbolsAt(index, path, files[path], text, definitions);
    }

    [Test]
    public async Task IndexIsLintClean()
    {
        var (index, _) = Build();
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    [Test]
    public async Task NamespacesMapToControlClassesOfTheirLibrary()
    {
        const string v = "webapp/view/Main.view.xml";
        await Assert.That(At(v, "Page")).Contains("sap.m sap/m/Page#");
        await Assert.That(At(v, "SimpleForm")).Contains("sap.ui.layout sap/ui/layout/form/SimpleForm#");
        await Assert.That(At(v, "View")).Contains("sap.ui.core sap/ui/core/mvc/View#");
        await Assert.That(At(v, "Rating")).Contains("my.app my/app/control/Rating#");
        await Assert.That(At(v, "View", definitions: true)).IsEquivalentTo(new[] { "my.app my/app/view/`Main.view`#" });
    }

    [Test]
    public async Task EventHandlerForms()
    {
        const string v = "webapp/view/Main.view.xml";
        await Assert.That(At(v, "onItem")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onItem()." });
        await Assert.That(At(v, "onA")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onA()." });
        await Assert.That(At(v, "go")).IsEquivalentTo(new[] { "my.app my/app/util/Handler#go()." });
        await Assert.That(At(v, "onB")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onB()." });
        await Assert.That(At(v, "onC")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onC()." });
        await Assert.That(At(v, "my.app.ext.Ext")).IsEquivalentTo(new[] { "my.app my/app/ext/Ext#" });
        await Assert.That(At(v, "onD")).IsEquivalentTo(new[] { "my.app my/app/ext/Ext#onD()." });
        await Assert.That(At(v, "run")).IsEquivalentTo(new[] { "my.app my/app/util/Handler#run()." });
        await Assert.That(At(v, "notAHandler")).IsEmpty();
        await Assert.That(At(v, "plainText")).IsEmpty();
    }

    [Test]
    public async Task FragmentHandlersResolveToTheControllersThatUseThem()
    {
        await Assert.That(At("webapp/view/Outer.fragment.xml", "onOuter")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onOuter()." });
        await Assert.That(At("webapp/view/Inner.fragment.xml", "onInner")).IsEquivalentTo(new[] { "my.app my/app/controller/Main#onInner()." });
        // `onLoaded: function` is an object-literal property: linked to the TypeScript indexer's symbol (no package.json: `. .`).
        await Assert.That(At("webapp/view/Loaded.fragment.xml", "onLoaded")).IsEquivalentTo(new[] { ". webapp/controller/`Other.controller.js`/onLoaded0:" });
        // byId in the controller finds the id defined in the fragment it loads.
        await Assert.That(At("webapp/controller/Other.controller.js", "\"b\"".Trim('"'))).Contains("my.app my/app/view/`Loaded.fragment`#b.");
        await Assert.That(At("webapp/controller/Other.controller.js", "onLoaded", definitions: true)).IsEquivalentTo(new[] { ". webapp/controller/`Other.controller.js`/onLoaded0:" });
    }

    [Test]
    public async Task BindingContextsFlowThroughAggregationsAndV2Associations()
    {
        const string v = "webapp/view/Main.view.xml";
        await Assert.That(At(v, "/Orders")).IsEmpty();
        await Assert.That(At(v, "Orders")).Contains("ZSRV ZSRV_Entities#Orders.");
        await Assert.That(At(v, "Id")).Contains("ZSRV Order#Id.");
        await Assert.That(At(v, "'Items'".Trim('\''))).Contains("ZSRV Order#Items.");
        await Assert.That(At(v, "Qty")).IsEquivalentTo(new[] { "ZSRV Item#Qty.", "ZSRV Item#Qty." });
        // Inherited property: attributed to the declaring base type.
        await Assert.That(At(v, "Text")).Contains("ZSRV Base#Text.");
        await Assert.That(At(v, "title")).Contains("my.app my/app/i18n/i18n#title.");
    }

    [Test]
    public async Task V2MetadataDefinitionsAndReferences()
    {
        const string m = "webapp/localService/main/metadata.xml";
        await Assert.That(At(m, "OrderItems", definitions: true)).IsEquivalentTo(new[] { "ZSRV OrderItems#" });
        await Assert.That(At(m, "FromRole_Order", definitions: true)).IsEquivalentTo(new[] { "ZSRV OrderItems#FromRole_Order." });
        await Assert.That(At(m, "ZSRV.OrderItems")).IsEquivalentTo(new[] { "ZSRV OrderItems#", "ZSRV OrderItems#" });
        await Assert.That(At(m, "Release", definitions: true)).IsEquivalentTo(new[] { "ZSRV ZSRV_Entities#Release()." });
        await Assert.That(At(m, "ZSRV.Base")).IsEquivalentTo(new[] { "ZSRV Base#" });
        await Assert.That(At(m, "Edm.Int32")).IsEquivalentTo(new[] { "Edm Int32#" });
    }

    [Test]
    public async Task FioriElementsSettingsInTheManifest()
    {
        const string p = "webapp/manifest.json";
        await Assert.That(At(p, "Orders")).IsEquivalentTo(new[] { "ZSRV ZSRV_Entities#Orders." });
        await Assert.That(At(p, "Items")).Contains("ZSRV Order#Items.");
        await Assert.That(At(p, "com.sap.vocabularies.UI.v1.LineItem")).IsEquivalentTo(new[] { "com.sap.vocabularies.UI.v1 LineItem." });
        await Assert.That(At(p, "@com.sap.vocabularies.UI.v1.LineItem#Q")).IsEquivalentTo(new[] { "ZSRV Item#`@com.sap.vocabularies.UI.v1.LineItem#Q`." });
        await Assert.That(At(p, "sap.fe.templates.ListReport")).IsEquivalentTo(new[] { "sap.fe.templates sap/fe/templates/ListReport/Component#" });
        await Assert.That(At(p, "main", definitions: true)).IsEquivalentTo(new[] { "my.app my/app/Component#dataSources.main.", "my.app my/app/Component#routes.main." });
    }

    [Test]
    public async Task UndefinedSymbolsBecomeExternal()
    {
        var (index, _) = Build();
        var external = index.ExternalSymbols.Select(s => TestSupport.Short(s.Symbol)).ToList();
        await Assert.That(external).Contains("sap.m sap/m/Page#");
        await Assert.That(external).Contains("sap.m sap/m/Page#title.");
        // Everything of the service is defined by its metadata, except annotations that no annotation document defines.
        await Assert.That(external.Where(s => s.StartsWith("ZSRV ", StringComparison.Ordinal)).ToArray()).IsEquivalentTo(new[] { "ZSRV Item#`@com.sap.vocabularies.UI.v1.LineItem#Q`." });
        await Assert.That(external).DoesNotContain(". webapp/controller/`Other.controller.js`/onLoaded0:");
    }
}
