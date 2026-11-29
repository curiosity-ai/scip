# ScipSharp.Indexer.Cap

Native C# SCIP indexer for the SAP Cloud Application Programming Model (CAP): CDS models written in CDL (`.cds`) and,
best effort, CSN (`.csn`, `csn.json`). Run it with `scip index cap`. There is no upstream `scip-*` project; nothing
from node, `@sap/cds`, `@sap/cds-compiler` or the CDS language server is used at runtime (or included in the source).

```bash
scip index cap --project-root <dir> --output index.scip
scip lint index.scip
```

| Option | Meaning |
|---|---|
| `--package-name=<name>` | package name of the project root in symbols (default: `package.json` name, else the directory name) |
| `--package-version=<v>` | package version of the project root (default: `package.json` version, else empty = `.`) |
| `--no-node-modules` | do not load models from `node_modules`; imported names become stand-ins in their package |
| `--no-i18n` | do not index `_i18n/*.properties` and `{i18n>key}` references |
| `--exclude-dir=<name>` | skip directories with this name (repeatable); `node_modules`, `gen`, `target`, `dist`, hidden directories, … are always skipped |
| `-h`, `--help` | usage |

## Scope

* **Model loading** (`Model/ModelLoader.cs`): every `.cds` file below the root (or every `.csn`/`csn.json` when the
  project has no `.cds`), plus everything reachable through `using … from`: relative files (`./x`, `./x.cds`,
  `./x.csn`, `./x.json`), directories (`index.cds`, `index.csn`, `csn.json`, else all `*.cds`), npm packages
  (workspaces of the project first — any `package.json` in the tree — then `node_modules` up the directory chain; a
  package root without `index.cds` loads its `db/`, `srv/`, `app/` folders), `package.json` `cds.requires.*.model`
  entries, and `@sap/cds/common` (the installed one, else a stand-in, see below). Cycles are harmless (each file is
  loaded once). Files outside the project (node_modules, built-ins) are resolved but not emitted as documents; the
  symbols the project uses from them become external symbols with kind, docs and signature.
* **Packages**: a file belongs to the nearest `package.json` (npm workspaces and `node_modules` packages keep their own
  name/version); SAP HANA deployer `package.json`s (`@sap/hdi-deploy`) are ignored.
* **Lexer** (`Lexing/`): `//`, `/* */` and `/** doc */` comments (attached to the next token), `'…'` strings with `''`,
  `x'…'`/`date'…'`/`time'…'`/`timestamp'…'` literals, backtick and triple-backtick strings, `![…]` (with `]]`) and
  `"…"` delimited identifiers, numbers, cardinality `..`.
* **Parser** (`Syntax/`): tolerant recursive descent for CDL (`namespace`, `using`, `context`, `service`, `entity`,
  `view`, `aspect`, `abstract entity`, `type`, `event`, `annotation`, bound/unbound `action`/`function` with
  parameters and `returns`, `extend` (includes, elements, `actions`, `columns`, `enum`, `service`/`context` definitions,
  `X:elem`), `annotate` (elements, nested elements, `actions` with parameters, parameters), `:` includes, parameterized
  entities (`(p : T)` and `with parameters`), elements with `key`/`virtual`/`masked`/`localized`, `many`/`array of`,
  inline structures, `Association to`/`Composition of` (cardinalities, `many`/`one`, managed with explicit foreign keys,
  unmanaged `on`, inline aspects, filters), `type of`, `enum`, `default`, calculated elements `= expr [stored]`,
  annotations with all value forms (`@(…)`, records, arrays with `...`, `#enum`, `#qualifiers`, `![@x]` keys, paths,
  `(expressions)`) and embedded CQL: `projection on`, `select from` (CDL and SQL-style column lists), joins, aliases,
  `mixin … into`, columns with `*`, `as`, `key`, casts `: Type`, `redirected to`, expand `path { … }`, inline
  `path.{ … }`/`path.*`, `excluding`, `where`/`group by`/`having`/`order by`/`limit`, `union`/`intersect`/`except`,
  and CXL expressions (paths with infix filters `a[b > 1].c`, `exists`, `case`, ternary `?:`, function calls, `cast`,
  `:param`, sub-queries). Expressions are kept flat (operands only), so long `a + b + …` chains are iterative.
  Every unexpected token skips to the end of the statement/element; nesting depth is bounded
  (`CdsParser.MaxDepth` and `RuntimeHelpers.TryEnsureSufficientExecutionStack`), and the CLI runs on a 256 MB stack.
* **CSN** (`Csn/`): a small offset-keeping JSON parser and a reader producing the same syntax tree (definitions,
  elements, includes, types, associations with `target`/`keys`/`on`, `projection`/`query.SELECT` with `from`/columns/
  `excluding`/`where`, actions, enums, `@annotations`, `doc`, `extensions` with `extend`/`annotate`).
* **Resolver** (`Semantics/CapModel*.cs`), two passes: (1) register every definition by fully qualified name
  (namespace / service / context prefixes, `extend service S { … }`), create members (elements, parameters, bound
  actions, enum values), apply `extend`s (elements, includes, actions, columns, enum values — also to elements such as
  `Orders:Items`), generate `E.texts` + `texts`/`localized` for entities with localized elements and `up_` for inline
  compositions, auto-expose composition targets (and `@cds.autoexpose` targets, e.g. code lists) in services;
  (2) resolve lazily with memoization and cycle/depth guards. Name lookup: enclosing service/context, `using` aliases
  (`as`, last segment, `.*`), the file namespace, absolute names, then built-in `cds.*` types; the longest known
  prefix is a definition, the rest navigates elements. Element lookup goes through includes, derived types, projections
  (`*`, explicit columns, `excluding`, extension columns; single-step columns re-export the source element; other
  columns define new elements of the projection), association/composition targets, structured types, `type of`,
  `redirected to`, and CAP's auto-redirection to the service's projection of a target. Generated foreign keys
  (`author_ID`) resolve to the association and the target key, `$self`/`$projection`/`_it`/`in`, `:param`, mixins,
  join aliases and correlated sub-queries are supported; annotation values resolve against the annotated entity
  (sub-element annotations first against the structure); `#enum` symbols resolve against the compared or defined
  element's enum (inline or through its enum type).
* **i18n** (`Semantics/I18n.cs`): `_i18n`/`i18n` folders (`.properties` with comments and continuation lines); a
  `{i18n>key}` in a string annotation is looked up next to the model file and up its directories (as CAP does), then
  in every bundle. Each `.properties` file is a document whose keys are definitions; the default bundle's text documents
  the key. `@title`/`@description`/`@Common.Label` texts (with i18n resolved) are added to definitions' documentation.
* **Output**: one document per project model file (language `CDS`, or `JSON` for CSN) and per i18n file
  (`Properties`), UTF-16 positions (`position_encoding` set on every document), definition occurrences with enclosing
  ranges, SymbolInformation (kind, display name, `/** */` docs, `@title`/`@description`, signature text, enclosing
  symbol) and relationships: include → aspect (`is_implementation`), projection → source entity and column → source
  element (`is_reference`), element/type → association target or named type, `redirected to` targets
  (`is_type_definition`). Symbols used but not defined in the project are emitted as external symbols.

## Symbol scheme

`scip-cap npm <package name> <package version> <descriptors>` (version `.` when unknown). Fully qualified names are
split at `.`: prefixes are namespaces (`/`) unless the prefix is itself a definition — services and contexts stay
namespaces (`/`), other definitions become types (`#`), e.g. generated `Books.texts` → `Books#texts#`.

| CDS | Symbol (descriptors) |
|---|---|
| `namespace sap.capire.bookshop` | `sap/capire/bookshop/` |
| entity / aspect / type / event / annotation | `sap/capire/bookshop/Books#` |
| service / context | `CatalogService/` (its entities: `CatalogService/Books#`) |
| element, nested element, projection column | `…/Books#title.`, `…/Books#office.floor.`, `CatalogService/Books#authorName.` |
| enum value (type or element enum) | `…/Status#open.`, `…/Books#status.open.` |
| unbound action / function, parameter, inline return element | `CatalogService/submitOrder().`, `…submitOrder().(book)`, `…submitOrder().id.` |
| bound action, parameter | `CatalogService/Books#addToCart().`, `…addToCart().(quantity)` |
| entity parameter | `…/AuthorsByYear#(year)` |
| generated | `…/Books#texts#`, `…/Books#texts.`, `…/Books#localized.`, `…/Orders#Items.up_.`, auto-exposed `Service/Items#` |
| built-in types | `scip-cap npm @sap/cds . cds/String#` |
| `@sap/cds/common` | `scip-cap npm @sap/cds . cuid#`, `… managed#createdAt.`, `… sap/common/Currencies#` |
| i18n key | `scip-cap npm <bundle package> <version> i18n:BookTitle.` |
| import from a package that is not installed | stand-in in that package: `scip-cap npm @capire/reviews . ReviewsService/Reviews#` (elements created on use) |

Elements inherited through includes or `*` keep the symbol of their declaration (`createdAt` of a projection on a
`managed` entity is `@sap/cds . managed#createdAt.`); elements added by `extend` are named after the extended
definition (`@capire/bookshop … Books#reviews.`) but documented in the extending file. When `@sap/cds` is not installed
the indexer uses a stand-in for `@sap/cds/common` with the documented public names and elements (`cuid`, `managed`,
`temporal`, `extensible`, `User`, `Language`, `Currency`, `Country`, `Timezone`, `sap.common.CodeList`/`Languages`/
`Countries`/`Currencies`/`Timezones`/`Locale`), written from the capire docs — no `@sap/cds` code is included.

## Tests

`tests/ScipSharp.Indexer.Cap.Tests`: lexer and parser unit tests, resolution tests (symbol scheme, using/aliases/
namespaces, service scope, includes and `@sap/cds/common`, projections/excluding, associations/`on`/foreign keys,
extend (elements, actions, includes, service definitions, projection columns), annotation paths and bound actions,
auto-exposure/redirection, generated `texts`/`up_`, parameters/mixins, stand-ins, node_modules and workspace packages,
i18n, docs/kinds/signatures, CSN), golden snapshots (`testdata/snapshots`: a feature fixture, a CSN-only project and
unmodified subsets of SAP-samples/cloud-cap-samples, SAP-samples/cap-sflight and cap-js/incidents-app), lint checks,
a robustness corpus (cap-js/cds-dbs test models) and pathological inputs (50k nested parentheses, 20k nested
structures, deeply nested annotation values, 100k-term expressions, 3k-long projection/include/type chains, cycles in
includes/projections/types/`using`, random token soup, truncated files, malformed CSN). An optional cross-check
compares definitions with `cds compile --to csn` when `cds` is on the PATH (skipped otherwise). See
`testdata/SOURCES.md` for origins and licences.

## Known gaps

* Enum symbols (`#Accepted`) resolve only against the element last compared with in the same expression
  (`code = #Accepted`) or the element being defined (`default #open`, calculated values); vocabulary enums in
  annotations (`#TextOnly`) and bare enum identifiers (`@Search.ranking: HIGH`) are not linked.
* Annotation names (`@UI.LineItem`) are not linked to vocabulary definitions; string paths inside annotations
  (`Target: '@UI.FieldGroup#General'`, `'texts/@UI.LineItem'`) are not parsed.
* Generated elements beyond `texts`/`localized`/`up_`/foreign keys (e.g. `ID_texts` of the texts aspect, draft
  elements such as `IsActiveEntity`/`DraftAdministrativeData`, plugin-generated elements like change-tracking's
  `changes`) are not modelled.
* One global model per project root: when several independent apps in one repository define the same fully
  qualified name, the first definition wins for resolution (all are still indexed).
* Types of expressions and calculated elements are not inferred (navigation through a calculated element or a
  non-path column is not possible); `select` sub-queries used as expressions resolve correlated paths but do not define
  elements.
* CSN: positions point into JSON strings; `$location`, `@`-annotation records with `$edmJson`, `SET` queries beyond
  their first branch's columns and CQN expressions other than `ref`/`xpr`/`func`/`list` are skipped.
* Auto-redirection only applies when the service has exactly one projection of the target (no explicit
  `@cds.redirection.target` handling).

## Research references

* CAP documentation (capire): CDL https://cap.cloud.sap/docs/cds/cdl, CSN https://cap.cloud.sap/docs/cds/csn,
  CQL https://cap.cloud.sap/docs/cds/cql, CXL https://cap.cloud.sap/docs/cds/cxl, common types
  https://cap.cloud.sap/docs/cds/common, annotations https://cap.cloud.sap/docs/advanced/odata, i18n
  https://cap.cloud.sap/docs/guides/i18n, models and reuse https://cap.cloud.sap/docs/guides/extensibility/composition.
* https://github.com/SAP/cds-textmate-grammar (Apache-2.0): keyword inventory of the TextMate grammar (read only).
* https://github.com/cap-js-community/tree-sitter-cds (Apache-2.0, commit `66bc383c`): its 60 corpus snippets were
  used to check the parser's coverage (all but one deliberately ambiguous snippet parse without diagnostics); its
  `stack-graphs/cds.tsg` name-binding rules were read for comparison. No code was ported.
* Samples (Apache-2.0): SAP-samples/cloud-cap-samples, SAP-samples/cap-sflight, cap-js/incidents-app,
  SAP-samples/cloud-cap-samples-java, SAP-samples/btp-cap-multitenant-saas, cap-js/cds-dbs, cap-js/attachments,
  cap-js/change-tracking, cap-js/audit-logging. `@sap/cds` and `@sap/cds-compiler` (SAP Developer License) were
  neither read nor used.
