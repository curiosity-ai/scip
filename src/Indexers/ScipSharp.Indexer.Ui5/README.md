# ScipSharp.Indexer.Ui5

Native C# SCIP indexer for **SAP UI5 / Fiori** apps (`scip index ui5`). It focuses on the SAP-specific XML/JSON
artefacts of an app — XML views and fragments, the `manifest.json` app descriptor, OData V2/V4 metadata (EDMX/CSDL)
and OData annotation documents — plus i18n `.properties` bundles and a deliberately cheap scan of controller scripts.
No node, UI5 tooling, OpenUI5 runtime or other external tool is used; there is no upstream `scip-*` project.

```bash
dotnet run --project src/ScipSharp.Cli -- index ui5 --project-root path/to/app --output index.scip
dotnet run --project src/ScipSharp.Cli -- lint index.scip
```

## Options

| Option | Meaning |
|---|---|
| `-h`, `--help` | usage |
| `--package-name=<name>` | package of files that no `manifest.json` covers (default: project directory name) |
| `--package-version=<v>` | version of components whose manifest has no `sap.app/applicationVersion/version` (default: empty) |
| `--no-scripts` | do not emit documents for controller/module scripts (`.js`/`.ts`) |
| `--no-typescript-links` | name controller/module members with this indexer's symbols instead of the TypeScript indexer's (see "Linking with the TypeScript indexer") |
| `--exclude=<dir>` | also skip directories with this name (repeatable; `node_modules`, `dist`, `bin`, `obj`, `gen`, `resources`, hidden directories … are always skipped) |

## What is indexed

| File | Recognised by | Definitions | References |
|---|---|---|---|
| `manifest.json` | file name | component (`sap.app/id`), `dataSources`, `models`, routes, routing targets, `commands` | i18n texts `{{key}}`, data sources of models and `settings/annotations`, model/router classes, `dependencies/libs` and `components`, root view, target views (`viewPath`/`path` + `viewName`/`name`) or components (`type: "Component"`), target `parent`, `controlId` (an id of the root view), route targets, `sap.ui.controllerExtensions` (keys and `controllerName`); Fiori elements `options/settings`: `entitySet`/`contextPath` (OData entity set), `navigation` keys (navigation properties) and `detail/route`, `controlConfiguration` keys (`nav/@Term#Qualifier`); any string naming a view, fragment, controller or `module.function` of the project (e.g. FE `template`, handler `press` strings) |
| `*.view.xml`, `*.fragment.xml` (or root `mvc:View` / `core:FragmentDefinition`) | file name / root element | the view/fragment (on the root tag), element ids (`id="…"`) | control classes (XML namespace + element name), aggregations (lower-case child elements, and the default aggregation of controls placed directly in a control), properties/events/associations/aggregations/special settings (attributes) resolved to the declaring class, `controllerName`, event handlers, `core:Fragment fragmentName`, `mvc:XMLView viewName`, `core:require` modules, binding paths, formatters/types/factories, `cmd:` commands |
| EDMX (`<edmx:Edmx>` root, any `*.xml`/`*.edmx`) | root element | schema types (entity, complex, enum, type definition), properties, navigation properties, enum members, V2 associations and their ends, entity containers, entity sets, singletons, association sets, function/action imports and parameters, actions/functions and parameters, terms, annotations (one symbol per annotated element + term + qualifier) | every `Type`/`BaseType`/`EntityType`/`ReturnType` (incl. `Collection(…)`, aliases and `Edm.*` primitives), keys (`PropertyRef`), `Partner`, referential constraints, `Relationship`/`FromRole`/`ToRole`, `NavigationPropertyBinding` `Path`/`Target`, association set ends, imports' `Function`/`Action`/`EntitySet`, annotation `Target`s, terms, record types, `PropertyValue Property`, `Path`/`PropertyPath`/`NavigationPropertyPath`/`AnnotationPath` (attribute and element forms, with type casts and `nav/@Term#Q` segments), `EnumMember`s, `DataFieldForAction` `Action` strings, value-list `CollectionPath`/`ValueListProperty` |
| `*.properties` | extension | i18n text keys (documented with text and translation comment) | — |
| `*.js`, `*.ts` below a component (not `test/`, `localService/`) | extension | controller/module (`.extend("name"`, `class X extends`, `sap.ui.define`), the members of its main container (top-level class, `extend` object, returned/exported object; the TypeScript indexer's symbols where predictable), custom control `metadata` members | `byId("id")` (ids of the views/fragments of that controller), `navTo`/`getRoute` (routes), `getTarget`/`display` (targets), `getModel` (models), `getText` (i18n keys), names of views/fragments/controllers, `sap/…` and app module paths |

### Binding syntax

`{/abs/path}`, `{rel}`, `{model>path}`, binding infos (`path`, `model`, `parts` (strings or objects), `formatter`,
`factory`, `groupHeaderFactory`, `type`, `events`, `sorter`, `filters` (nested), `parameters` `expand`/`$expand`/
`select`/`$select`), expression bindings `{= …}`/`{:= …}` with `${…}`/`%{…}` (simple or object form) and
`Alias.fn(…)` calls, composite strings (`Hello {/name}`), `\{` escapes. Positions are exact: attribute values keep
a decoded-index → source-offset map (entity references such as `&gt;` and `&quot;` included).

Resolution: the model name (default `""`) is looked up in `sap.ui5/models`. Resource models (`ResourceModel` type,
`bundleName`, `bundleUrl`/`uri` ending in `.properties`; `i18n` defaults to `sap.app/i18n`) make the path an i18n key.
OData models lead through `dataSource` → `sap.app/dataSources` → `settings/localUri` (or `localService/<name>/metadata.xml`,
`localService/metadata.xml`) to the metadata document. Absolute paths start at an entity set, singleton or import of the
service's containers (key predicates `(…)` skipped); relative paths start at the binding context, which flows from a
control's aggregation or element binding (`items="{/Products}"`, `binding="{/Products(1)}"`) to its descendants.
Properties inherited from a base type are attributed to the declaring type; V2 navigation goes through the association
end. Sorter/filter/expand/select paths are relative to the entity type their binding resolves to.

### UI5 library metadata

`Controls/ui5-metadata.tsv.gz` (≈125 KB, embedded) summarises the `api.json` of the OpenUI5 **1.136.22** (LTS) libraries
`sap.ui.core`, `sap.m`, `sap.f`, `sap.ui.layout`, `sap.ui.table`, `sap.ui.unified`, `sap.uxap`, `sap.tnt`, `sap.ui.mdc`,
`sap.ui.integration`, `sap.ui.codeeditor`, `sap.ui.fl`, `sap.ui.commons`, `sap.ui.ux3`, `sap.ui.suite` (≈980 managed-object
classes): base class, properties, events, aggregations (type, cardinality), associations, special settings (`id`,
`controllerName`, `fragmentName`, …), default aggregation, deprecation and the first sentence of each description
(hover text). Apache-2.0, see `THIRD-PARTY-NOTICES.md`; regenerate with `tools/generate-ui5-metadata.py`. SAPUI5-only
libraries (`sap.ui.comp`, `sap.fe.*`, `sap.suite.*`, …) are not covered: their controls keep the metadata-less behaviour.

* Attributes and aggregation elements reference the member of the **declaring** class: `<Button text visible tooltip>` →
  `sap/m/Button#text.`, `sap/ui/core/Control#visible.`, `sap/ui/core/Element#tooltip.`; `<Table items>` → `sap/m/ListBase#items.`.
  Kinds: property → `Property`, event → `Event`, aggregation/association → `Field`.
* A control placed directly inside a control also references the parent's default aggregation at its tag name
  (`<Page><Button/>` → `sap/m/Page#content.`; `<mvc:View>` children → `sap/ui/core/mvc/View#content.`).
* Event attributes (by metadata, else the built-in list of common event names) make their value a handler.
* Diagnostics on the occurrence: `DEPRECATED` (information, deprecated tag) for deprecated classes/members;
  `UNKNOWN_MEMBER` (warning) for an attribute/aggregation that no class of a *fully known* hierarchy (one reaching
  `sap.ui.base.ManagedObject`) declares. Unknown classes (SAPUI5-only, third-party) get no warnings.
* **Custom controls** of the project (best effort, from the script scan): `X.extend("my.Ctrl", { metadata: {…} })` and
  TypeScript classes with `static [readonly] metadata = {…}`. Their `properties`/`events`/`aggregations`/`associations`
  keys are defined as `my/app/control/Ctrl#name.`, `defaultAggregation` is honoured, and the base class is resolved
  through `sap.ui.define` dependencies or ES imports, so inherited members resolve into the library metadata.

### Linking with the TypeScript indexer

Controller and module members are named exactly like `scip index typescript` (the native scip-typescript port) names
them when run on the **same project root**, so a view's `press=".onPress"` points into the TypeScript index:

| Script | TypeScript indexer symbol (also emitted here) |
|---|---|
| `webapp/controller/Main.controller.ts`: `export default class Main extends Controller { onPress(): void {} }` | `scip-typescript npm <package.json name> <version> webapp/controller/`Main.controller.ts`/Main#onPress().` |
| class field `onPress = () => {}` | `…/Main#onPress.` |
| `Controller.extend("my.app.controller.Main", { onPress: function () {} })` (`.js`) | `…/`Main.controller.js`/onPress0:` (`<name><n>:` where n counts the object-literal properties of that name before it in the file) |
| `sap.ui.define([], function () { return { statusText: function () {} }; })` | `…/`formatter.js`/statusText0:` |

The package is the `name`/`version` of the nearest `package.json` (version `HEAD` when missing); without one up to the
project root it is `. .` and the path is relative to the project root — the TypeScript indexer's `Packages` rules.

Decision: for members with a predictable TypeScript symbol the UI5 symbol is **dropped** — the script document defines
the TypeScript symbol at the member name (same range as the TypeScript index), and views/fragments, `core:require`d
modules and `my.app.Module.fn` handlers reference it. The index stays self-contained (the symbol is defined here too)
and merges with the TypeScript index without a join. The controller class keeps its UI5 symbol (`my/app/controller/Main#`,
referenced by `controllerName`); for a TypeScript class it is also defined as the TypeScript class symbol with a
`reference`/`definition` relationship to it. Members without a stable TypeScript symbol keep this indexer's symbols:
object-literal methods (`onPress() {}` in an `extend` object — `local N` in the TypeScript index), accessors, members of
classes nested in a `sap.ui.define` factory. `--no-typescript-links` restores the UI5 symbols for everything.
`CrossIndexerTests` indexes the snapshot project, the corpora and `testdata/linking/tricky` with both indexers and checks
that every linked symbol is defined by the TypeScript index at the same document and range.

### Event handlers

`.onPress` / `$controller.onPress` → method of the view's controller (`controllerName`); for fragments, of the
controllers of every view that includes the fragment (`core:Fragment`, transitively through fragments) or whose script
names it (`loadFragment({name: …})`, `Fragment.load`). `.member.fn` → controller member `member`. `.extension.my.ext.Ctrl.fn`
→ controller extension method. `Alias.fn` with `core:require` alias → module function. `my.app.Module.fn` → module
function. Plain `onPress` → controller method when the attribute is a known event name. `cmd:Save` → manifest command.
Arguments (`.onPress($event, ${ID})`) are parsed for bindings. Several handlers can be separated by `;`.

## Symbol scheme

| Artefact | Symbol |
|---|---|
| UI5 class (control, type, model, router …) | `scip-ui5 ui5 <library> . sap/m/Button#` |
| control member (property, event, association, aggregation) | `scip-ui5 ui5 <library> . sap/m/Button#press.` |
| UI5 library | `scip-ui5 ui5 sap.m . sap/m/library#` |
| component | `scip-ui5 ui5 <sap.app/id> <version> my/app/Component#` |
| route / target / model / data source / command | `… my/app/Component#routes.detail.`, `#targets.list.`, `#models.i18n.`, `#dataSources.main.`, `#commands.Save.` |
| view / fragment | `… my/app/view/`App.view`#`, `… my/app/view/`Dialog.fragment`#` |
| element id | `… my/app/view/`App.view`#saveButton.` |
| controller / JS module | `… my/app/controller/Main#`, `… my/app/model/formatter#` |
| controller method / module function | the TypeScript indexer's symbol when predictable (`scip-typescript npm <pkg> <ver> webapp/controller/`Main.controller.ts`/Main#onPress().`, `…/`Main.controller.js`/onPress0:`), else `… my/app/controller/Main#onPress().` |
| member of a library control (declaring class) | `scip-ui5 ui5 sap.ui.core . sap/ui/core/Control#visible.` |
| member of a custom control | `… my/app/control/Rating#value.` |
| i18n text | `… my/app/i18n/i18n#appTitle.` (bundle module name; locale files `i18n_de.properties` map to the base bundle) |
| OData type / container / association | `scip-odata odata <schema namespace> . Products#` |
| property, navigation property, enum member, entity set, singleton, association set/end | `scip-odata odata CatalogService . Products#price.`, `… EntityContainer#Products.` |
| function/action import | `scip-odata odata <ns> . EntityContainer#resetStock().` |
| action/function (all overloads) and parameters | `scip-odata odata <ns> . addReview().`, `… addReview().(rating)` |
| vocabulary term / type / property | `scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.`, `… DataField#Value.` |
| applied annotation | `scip-odata odata <ns> . Products#`@com.sap.vocabularies.UI.v1.FieldGroup#Stock`.` (owner symbol + term + qualifier) |

* Packages: the component whose `sap.app/id` prefixes a dotted name owns it; `sap.*` names belong to their UI5 library
  (longest known library prefix — the OpenUI5/SAPUI5 list plus `dependencies/libs`; other `sap.ui.*`/`sap.base.*` →
  `sap.ui.core`); library versions are left empty so that symbols are stable across UI5 versions.
* OData symbols use only CSDL names (schema namespace, type, container, set, property) and an empty version, so that a
  CAP indexer (service name = schema namespace, entity names = entity types/sets) or a RAP/ABAP indexer (service
  definition namespace) can emit matching symbols. Aliases are always resolved to namespaces.
* Everything referenced but not defined in the project gets an external `SymbolInformation` (UI5 classes and members,
  vocabularies, services whose metadata is not in the project).

## Occurrence roles

None are set: no occurrence carries upstream's `ReadAccess` / `WriteAccess` or a ScipSharp
[`OccurrenceRole`](../../ScipSharp/OccurrenceRoleExtensions.cs) (`Occurrence.occurrence_roles`, see the
[root README](../../../README.md#occurrence-roles-beyond-upstream-scip)).

| Role | On | From |
|---|---|---|
| — | — | — |

Not marked: an event handler in a view or fragment (`press=".onPress"`, `Alias.fn`, `cmd:Save`) is registered, not called, so
it has no `Call`; the controller scripts are scanned for string arguments and member definitions only (`byId("id")`,
`navTo("route")`, …), so a call `this.onSave()` or a construction `new Button(…)` has no occurrence to mark (the TypeScript
indexer's index of the same project has them). Binding paths name OData properties without saying whether a control reads or
writes them (`value="{/name}"` is two-way by default), so they carry no access role.

## Known gaps

* **Library metadata is OpenUI5 1.136 only.** SAPUI5-only libraries (`sap.ui.comp`, `sap.fe.macros`, `sap.suite.*` …)
  have no metadata (members of the concrete class, no diagnostics); controls/members added after 1.136 are unknown
  (an `UNKNOWN_MEMBER` warning is possible for newer members); alternative types (`tooltip` as string) and binding
  validity are not checked. Custom control metadata is read only from literal objects in the main container.
* **Controllers are only scanned** (lexer + brace classification, no parser). TypeScript-symbol prediction assumes
  the TypeScript indexer runs on the same project root and that the controller's object literal is not contextually
  typed (the TypeScript indexer does not number properties of contextually typed literals; heuristic brace
  classification can miscount in exotic code — generics containing object types, labelled blocks). `byId`, `navTo`,
  `getText` … are matched only with a string literal first argument. `Fragment.load`/`loadFragment` link a fragment to
  a controller only when the controller file contains the fragment name as a string.
* **Binding contexts** come only from bindings in the view; contexts set in controllers (`bindElement` on route match),
  by the router, by Fiori elements templates or by `template:with` are unknown, so relative paths in such views stay
  unresolved. JSON/XML models are not resolved (only model names). `{meta>…}`/`##` metamodel paths are not resolved.
* **XML templating** (`template:if`/`with`/`repeat` of `sap.ui.core.util.XMLPreprocessor`) is skipped; Fiori elements
  building blocks (`macros:Field metaPath=…`) are treated as plain controls.
* **Vocabularies are not loaded:** term/record types are external; untyped records get their type from a small table of
  common terms (`UI.HeaderInfo`, `UI.FieldGroup`, `Common.ValueList`, `Capabilities.*Restrictions` …), otherwise
  `PropertyValue Property` is not referenced. Annotation paths in V2-style `sap:` attributes are not indexed.
* **Services outside the project:** CAP apps (`cap-sflight`) get their metadata from CDS at runtime; without a
  `localService` copy, OData paths stay unresolved (the CAP indexer could provide the matching `scip-odata` symbols).
  Annotation documents that target a service resolve against any metadata in the project with that namespace.
* Element ids are definitions per view/fragment; ids prefixed by the owner component/view at runtime are not modelled.
  UI5 library projects (`.library`, `src/sap/m/...`), `ui5.yaml`, `Component.js` metadata, `.cds` and HTML bootstrap
  files are not indexed.

## Implementation notes

* `Xml/XmlParser` — a tolerant, non-recursive, linear XML parser that keeps the offset of every name and of every
  decoded character of attribute values and text (`Text/MappedText`). `XmlReader` was not used because it does not
  expose attribute *value* positions and stops at the first error. The parser is cross-checked against `XmlReader` on
  all test data (`XmlCrossCheckTests`).
* `Json/JsonParser` — position-preserving, lenient (comments, trailing commas), non-recursive.
* `Controls/` — embedded OpenUI5 metadata (`Ui5Metadata`) and the class registry with custom controls
  (`Ui5ClassRegistry`: bounded, cycle-safe base-class walks); `tools/generate-ui5-metadata.py` builds the resource.
* `Scripts/JsLexer` (linear tokenizer, template substitutions on an explicit stack), `Scripts/ScriptStructure` (main
  container, members, object-literal property counters, imports/`sap.ui.define` dependencies, custom control
  metadata), `Scripts/TypeScriptSymbols` (the TypeScript indexer's package/file/member symbols).
* `Binding/` — binding syntax (`BindingParser`) on top of a bounded object-literal parser (`JsLiteral`, depth ≤ 64).
* `OData/` — EDM model registry (`EdmModel`), EDMX collection and emission (`EdmxDocument`), symbols (`ODataSymbols`).
* `App/` — manifest model (`AppInfo`), project-wide name resolution (`Ui5Project`, `Ui5Libraries`), manifest and
  properties emission. `Views/` — XML view/fragment emission and OData binding path resolution. `Scripts/` — the
  controller scan.
* Robustness: no recursion proportional to the input (deep XML/JSON nest on the heap), brace matching and handler
  splitting are linear, unbalanced key predicates and braces end the scan, inheritance walks are bounded, regular
  expressions use `RegexOptions.NonBacktracking`, lines over 4000 characters are not scanned for methods.

## Research references

* OpenUI5 (Apache-2.0) documentation of XML views, binding syntax, expression binding, `core:require`, routing and the
  descriptor (`manifest.json`) — https://github.com/SAP/openui5, https://ui5.sap.com/#/topic
* SAP/ui5-language-assistant (Apache-2.0): XML view semantic model and validations (namespaces → classes, aggregations,
  event handler resolution) — https://github.com/SAP/ui5-language-assistant
* SAP/ui5-linter (Apache-2.0), SAP/open-ux-tools (Apache-2.0: annotation and manifest tooling,
  `@sap-ux/odata-annotation-core`, `@sap-ux/project-access`) — https://github.com/SAP/ui5-linter, https://github.com/SAP/open-ux-tools
* OData CSDL XML 4.01 (OASIS), OData V2 CSDL (MC-CSDL), SAP vocabularies (Apache-2.0) — https://github.com/SAP/odata-vocabularies
* Samples used as test corpora are listed in `tests/ScipSharp.Indexer.Ui5.Tests/testdata/SOURCES.md`.
