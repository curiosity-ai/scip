using ScipSharp.Indexer.Ui5.Scripts;

namespace ScipSharp.Indexer.Ui5.Tests;

/// <summary>The lexer and the structural reading of controller/module scripts (containers, members, counters, imports, metadata).</summary>
public class ScriptStructureTests
{
    private static string Members(ScriptStructure s) => string.Join(" ", s.Members.Select(m => $"{m.RawName}:{m.Shape}:{m.Counter}{(m.IsFunction ? "f" : "")}"));

    [Test]
    public async Task LexerSplitsTemplatesAndRecognisesRegularExpressions()
    {
        const string text = "a = `x${ {b: 1} }y${c}z` / 2; r = /}{/g; s = '}'; // }\n/* { */ t";
        var tokens = JsLexer.Tokenize(text);
        var kinds = tokens.Select(t => (t.Kind, text[t.Start..t.End])).ToList();
        await Assert.That(kinds).Contains((TokenKind.TemplateHead, "`x${"));
        await Assert.That(kinds).Contains((TokenKind.TemplateHead, "}y${"));
        await Assert.That(kinds).Contains((TokenKind.Template, "}z`"));
        await Assert.That(kinds).Contains((TokenKind.Punctuator, "/"));
        await Assert.That(kinds).Contains((TokenKind.Regex, "/}{/g"));
        await Assert.That(kinds).Contains((TokenKind.String, "'}'"));
        await Assert.That(tokens[^1].NewLineBefore).IsTrue();
    }

    [Test]
    public async Task ExtendObjectIsTheContainerOfJavaScriptControllers()
    {
        var s = ScriptStructure.Analyze("""
            sap.ui.define(["sap/ui/core/mvc/Controller", "sap/m/MessageToast"], function (Controller, MessageToast) {
              var other = { onPress: 1 };
              return Controller.extend("my.app.controller.Main", {
                onInit: function () { this.x = { onPress: 2 }; },
                onPress: function () {},
                onArrow: (e) => e,
                onShort() {},
                get value() { return 1; },
                "quoted": async function () {},
                formatter: other,
                shorthand,
                ...spread
              });
            });
            """, isTypeScript: false);
        await Assert.That(s.ExtendName).IsEqualTo("my.app.controller.Main");
        await Assert.That(s.BaseClassName()).IsEqualTo("sap.ui.core.mvc.Controller");
        await Assert.That(s.Imports["MessageToast"]).IsEqualTo("sap/m/MessageToast");
        await Assert.That(Members(s)).IsEqualTo("onInit:Property:0f onPress:Property:2f onArrow:Property:0f onShort:ObjectMethod:-1f value:ObjectMethod:-1f \"quoted\":Property:0f formatter:Property:0 shorthand:Property:0");
    }

    [Test]
    public async Task PatternsAndTypesAreNotObjectLiterals()
    {
        var s = ScriptStructure.Analyze("""
            const { onPress: a } = x;
            let [{ onPress: b }] = y;
            const f = ({ onPress }) => onPress;
            function g({ onPress }) {}
            type T = { onPress: number };
            interface I { onPress: string }
            const t = cond ? { onPress: 1 } : { onPress: 2 };
            switch (k) { case 1: { onPress: 3; } }
            export default { onPress: function () {} };
            """, isTypeScript: true);
        // Counted: the two ternary branches, then the exported object (the `case` block is a block with a label).
        await Assert.That(Members(s)).IsEqualTo("onPress:Property:2f");
    }

    [Test]
    public async Task TopLevelClassMembers()
    {
        var s = ScriptStructure.Analyze("""
            import Controller from "sap/ui/core/mvc/Controller";
            import type Event from "sap/ui/base/Event";
            /** @namespace my.app.controller */
            export default class Main extends Controller {
              private count = 0;
              private readonly map: Map<string, { a: number }> = new Map();
              public static readonly metadata = { properties: { text: "string", size: { type: "int" } }, events: { go: {} }, defaultAggregation: "items", aggregations: { items: {} } };
              onInit(): void { const o = { onInit: 1 }; }
              public async onLoad(e: Event): Promise<void> {}
              onArrow = (e: Event): void => {};
              protected onOverload(a: string): void;
              protected onOverload(a: unknown): void {}
              get value(): number { return 1; }
              static helper<T>(x: T): T { return x; }
              constructor() { super(); }
            }
            """, isTypeScript: true);
        await Assert.That(s.ClassName).IsEqualTo("Main");
        await Assert.That(s.BaseClassName()).IsEqualTo("sap.ui.core.mvc.Controller");
        await Assert.That(Members(s)).IsEqualTo(
            "count:ClassField:-1 map:ClassField:-1 metadata:ClassField:-1 onInit:ClassMethod:-1f onLoad:ClassMethod:-1f onArrow:ClassField:-1f onOverload:ClassMethod:-1f onOverload:ClassMethod:-1f helper:ClassMethod:-1f");
        await Assert.That(s.Metadata).IsNotNull();
        await Assert.That(string.Join(" ", s.Metadata!.Members.Select(m => $"{m.Section}.{m.Name}:{m.Type}"))).IsEqualTo("properties.text:string properties.size:int events.go: aggregations.items:sap.ui.core.Control");
        await Assert.That(s.Metadata.DefaultAggregation).IsEqualTo("items");
    }

    [Test]
    public async Task ReturnedObjectIsTheContainerOfModules()
    {
        var s = ScriptStructure.Analyze("""
            sap.ui.define([], () => {
              const helper = () => ({ statusText: 0 });
              return {
                statusText: function (s) { return s; },
                icon(s) { return s; }
              };
            });
            """, isTypeScript: false);
        await Assert.That(Members(s)).IsEqualTo("statusText:Property:1f icon:ObjectMethod:-1f");
    }

    [Test]
    public async Task HostileInputIsLinear()
    {
        var deep = new string('{', 50_000) + new string('(', 50_000) + "`${`${" + new string('[', 50_000);
        var s = ScriptStructure.Analyze(deep, isTypeScript: true);
        await Assert.That(s.Members).IsEmpty();
        var wide = string.Concat(Enumerable.Repeat("x = { a: 1, b: `${ {c: 2} }`, d: /x/ };\n", 20_000));
        var sw = System.Diagnostics.Stopwatch.StartNew();
        ScriptStructure.Analyze(wide, isTypeScript: false);
        await Assert.That(sw.Elapsed).IsLessThan(TimeSpan.FromSeconds(10));
    }
}
