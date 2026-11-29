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
| `--exclude=<dir>` | also skip directories with this name (repeatable; `node_modules`, `dist`, `bin`, `obj`, `gen`, `resources`, hidden directories … are always skipped) |

## What is indexed

| File | Recognised by | Definitions | References |
|---|---|---|---|
| `manifest.json` | file name | component (`sap.app/id`), `dataSources`, `models`, routes, routing targets, `commands` | i18n texts `{{key}}`, data sources of models and `settings/annotations`, model/router classes, `dependencies/libs` and `components`, root view, target views (`viewPath`/`path` + `viewName`/`name`) or components (`type: "Component"`), target `parent`, `controlId` (an id of the root view), route targets, `sap.ui.controllerExtensions` (keys and `controllerName`); Fiori elements `options/settings`: `entitySet`/`contextPath` (OData entity set), `navigation` keys (navigation properties) and `detail/route`, `controlConfiguration` keys (`nav/@Term#Qualifier`); any string naming a view, fragment, controller or `module.function` of the project (e.g. FE `template`, handler `press` strings) |
| `*.view.xml`, `*.fragment.xml` (or root `mvc:View` / `core:FragmentDefinition`) | file name / root element | the view/fragment (on the root tag), element ids (`id="…"`) | control classes (XML namespace + element name), aggregations (lower-case child elements), properties/events/associations (attributes), `controllerName`, event handlers, `core:Fragment fragmentName`, `mvc:XMLView viewName`, `core:require` modules, binding paths, formatters/types/factories, `cmd:` commands |
| EDMX (`<edmx:Edmx>` root, any `*.xml`/`*.edmx`) | root element | schema types (entity, complex, enum, type definition), properties, navigation properties, enum members, V2 associations and their ends, entity containers, entity sets, singletons, association sets, function/action imports and parameters, actions/functions and parameters, terms, annotations (one symbol per annotated element + term + qualifier) | every `Type`/`BaseType`/`EntityType`/`ReturnType` (incl. `Collection(…)`, aliases and `Edm.*` primitives), keys (`PropertyRef`), `Partner`, referential constraints, `Relationship`/`FromRole`/`ToRole`, `NavigationPropertyBinding` `Path`/`Target`, association set ends, imports' `Function`/`Action`/`EntitySet`, annotation `Target`s, terms, record types, `PropertyValue Property`, `Path`/`PropertyPath`/`NavigationPropertyPath`/`AnnotationPath` (attribute and element forms, with type casts and `nav/@Term#Q` segments), `EnumMember`s, `DataFieldForAction` `Action` strings, value-list `CollectionPath`/`ValueListProperty` |
| `*.properties` | extension | i18n text keys (documented with text and translation comment) | — |
| `*.js`, `*.ts` below a component (not `test/`, `localService/`) | extension | controller/module (`.extend("name"`, `class X extends`, `sap.ui.define`), method-like members | `byId("id")` (ids of the views/fragments of that controller), `navTo`/`getRoute` (routes), `getTarget`/`display` (targets), `getModel` (models), `getText` (i18n keys), names of views/fragments/controllers, `sap/…` and app module paths |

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
| controller method / module function | `… my/app/controller/Main#onPress().` |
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

## Known gaps

* **No UI5 library metadata.** Without `api.json`/`.library` data, attributes are references to members of the
  concrete class used (`sap/m/Button#visible.` rather than `sap/ui/core/Control#visible.`); properties, events and
  associations are not distinguished; default aggregations are not named; unknown attributes are not flagged.
* **Controllers are only scanned.** Methods are found by a line scan (object-literal functions, class methods, arrow
  fields); symbols are this indexer's own (`my/app/controller/Main#onPress().`), not the TypeScript indexer's (which
  are npm/file based) — a consumer must join them by name. `byId`, `navTo`, `getText` … are matched only with a string
  literal first argument. `Fragment.load`/`loadFragment` link a fragment to a controller only when the controller file
  contains the fragment name as a string.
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
