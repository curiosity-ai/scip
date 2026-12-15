# Porting notes

## Source map

| Upstream (`.reference/…`) | C# destination | Status |
|---|---|---|
| `scip/scip.proto` | `src/ScipSharp/Protos/scip.proto` (via `tools/sync-proto.sh`) | done |
| `scip/bindings/go/scip` | `src/ScipSharp` | symbols + index writer done |
| `scip/cmd/scip` | `src/ScipSharp.Cli` | done |
| `scip/reprolang` | (planned) `src/ScipSharp.Reprolang` | done |
| `scip-dotnet` | `src/Indexers/ScipSharp.Indexer.DotNet` | ported (see TODO.md for gaps) |
| `scip-typescript` | `src/Indexers/ScipSharp.Indexer.TypeScript` | ported (see TODO.md for gaps) |
| `scip-java` | `src/Indexers/ScipSharp.Indexer.Java` | ported (see TODO.md for gaps) |
| `rust-analyzer` (SCIP emitter only) | `src/Indexers/ScipSharp.Indexer.Rust` | ported (see TODO.md for gaps) |
| `scip-clang` | `src/Indexers/ScipSharp.Indexer.Clang` | ported (see TODO.md for gaps) |
| `scip-ruby` | `src/Indexers/ScipSharp.Indexer.Ruby` | ported (see TODO.md for gaps) |
| `scip-python` | `src/Indexers/ScipSharp.Indexer.Python` | ported (see TODO.md for gaps) |
| `scip-dart` | `src/Indexers/ScipSharp.Indexer.Dart` | ported (see TODO.md for gaps) |
| `scip-php` | `src/Indexers/ScipSharp.Indexer.Php` | ported (see TODO.md for gaps) |
| `scip-go` | `src/Indexers/ScipSharp.Indexer.Go` | ported (27/27 upstream snapshots exact; see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Cobol` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Vb6` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Pli` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Fortran` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Delphi` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Pascal` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Sql` | new indexer (see TODO.md for gaps) |
| (none — native; follows `lean4` v4.36.0 `Lean.Parser` / `Lean.ResolveName`) | `src/Indexers/ScipSharp.Indexer.Lean` | new indexer (see its README) |
| abaplint (`packages/core`, via an existing C# port; no upstream SCIP indexer) | `src/Indexers/ScipSharp.Indexer.Abap` | new indexer (see its README) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Cap` | new indexer (see TODO.md for gaps) |
| (none — native) | `src/Indexers/ScipSharp.Indexer.Ui5` | new indexer (see TODO.md for gaps) |
| (none — FSharp.Compiler.Service) | `src/Indexers/ScipSharp.Indexer.FSharp` | new indexer (see TODO.md for gaps) |

## Key differences from the Go implementation

- Go's `beaut.UTF8String` validation has no .NET counterpart; .NET strings are UTF-16. The symbol grammar is
  ASCII-delimited so parsing works on UTF-16 directly. Lone surrogates are not yet rejected (see TODO).
- The Go parser is written to avoid heap allocation (`RecordOutput == nil` = validate-only). The C# port exposes
  `SymbolParser.Validate` for the same use and otherwise allocates normally; benchmark before optimising.
- Errors are returned as strings from the internal reader and surfaced via `TryParse`/`Parse`
  (`SymbolParseException`), instead of Go error types.

## Per-language design decisions

_Record the semantic-analysis strategy for each indexer here as you decide it (Roslyn, tree-sitter, LSP, shelling out)._

### C# and Visual Basic (`ScipSharp.Indexer.DotNet`)

Semantics come from Roslyn, as in `scip-dotnet`. Roslyn is a library; only loading the projects needs anything outside the
indexer, so there are two loaders:

- **MSBuild** (default when a .NET SDK is installed): `MSBuildWorkspace` evaluates the projects, after a `dotnet restore`.
  NuGet packages, source generators and every MSBuild feature resolve.
- **Project files** (`--without-msbuild`, and automatically when `MSBuildLocator` finds no SDK): `ProjectFileWorkspace`
  reads `.sln`/`.slnx`/`.csproj`/`.vbproj` itself (properties, a subset of conditions, `Directory.Build.props`, `.projitems`,
  the SDK's default globs, implicit usings and Visual Basic imports) and compiles against reference assemblies bundled with
  the indexer (`Basic.Reference.Assemblies`: .NET 8 to 11, ASP.NET Core, .NET Standard 2.0, .NET Framework 4.7.2). Nothing
  is restored, so types from NuGet packages stay unresolved. This keeps the indexer within the no-toolchain rule.

The snapshot fixtures run through both loaders and must produce the same output, except for the references to NuGet types.

**XAML.** XAML files of the indexed projects (Page/ApplicationDefinition/MauiXaml/AvaloniaXaml/None/Content items and
`**/*.xaml`/`**/*.axaml`) are parsed by a hand-written, position-preserving, iterative tokenizer and markup-extension
parser, then resolved against the project's Roslyn compilation, so every symbol is the C# indexer's own. XAML namespaces
resolve through `clr-namespace:`/`using:` and the `XmlnsDefinitionAttribute`s of the references; WinUI/UWP and
unreferenced frameworks use built-in tables, giving best-effort external symbols. The members the XAML build tasks
generate (`x:Name` fields, `InitializeComponent`) are added to the compilation as one synthetic, never-emitted source
document when missing, so code-behind binds to `Ns/MainWindow#okButton.`, which the XAML document defines. Resource keys
are per-file symbols resolved via merged dictionaries and `App.xaml`.

**Occurrence roles.** Besides `Definition`, C# references carry the ScipSharp
[`OccurrenceRole`](../src/ScipSharp/OccurrenceRoleExtensions.cs)s in `Occurrence.occurrence_roles` (see the
[root README](../README.md#occurrence-roles-beyond-upstream-scip)) and the upstream `ReadAccess` / `WriteAccess`, from the
semantic model and the `IOperation` tree (`CSharpOccurrenceRoles.cs`). They are added to the occurrences the walker records at
an identifier; no occurrence is added for them. When a file is compiled by several projects or frameworks, the roles of its
merged occurrences are OR-ed.

| Role | On | From |
|---|---|---|
| `Call` | the method of `M()`, `x.M()`, `x?.M()`, `T.M()`, also an extension method called on an instance | the invocation, when it binds to that method |
| `Instantiate` | the class or struct of `new X(...)`, `new A.X(...)`, `new X { ... }` (the occurrence of the type, or of the constructor when the name binds to it) | the object creation |
| `Raise` | the class of `throw new X(...)` and of the throw expression `?? throw new X(...)` (also `Instantiate`) | the throw |
| `Catch` | the class of `catch (X)` / `catch (X e)` | the catch declaration |
| `ReadAccess` | a field, property, local or parameter used as a value; also an `in` argument and the reference-type receiver of a member access | the operation |
| `WriteAccess` | the target of `=`, of a deconstruction `(a, b) = …`, of an object-initializer member `new X { P = 1 }` and an `out` argument; with `ReadAccess` the target of `+=`-style and `??=` assignments, `++`/`--` and a `ref` argument | the operation |

Not marked: declarations; a method used as a value (`Action a = x.M;`, `nameof(M)`), an event subscription (`E += h`), a
delegate invoked (`handler()` is a read of `handler`); the type a static member is called on, a base type, `typeof(X)`;
`throw e;` (an object raised again: `e` is a read); `Submit` and `Include` (C# has neither). No access on: `nameof(x)`, a named
argument's parameter, `ref x` outside an argument and `&x` (aliases, not accesses), an event, an indexer, and a struct receiver
that may change (`s.X = 1` and `s.Mutate()` leave `s` unmarked; `s.X` read or a `readonly` method keeps `ReadAccess`). Nothing
inside an attribute is marked. Generic names (`M<T>()`, `new List<int>()`) and `new()` have no occurrence to mark. Visual Basic
references are not marked yet.

### F# (`ScipSharp.Indexer.FSharp`)

No upstream. Built on FSharp.Compiler.Service, the F# compiler as a library, used in process the way the .NET indexer uses
Roslyn; nothing external is run. `.fsproj` files are read without MSBuild (compile order, conditions,
`Directory.Build.props`, central package versions). References come from the targeting pack on disk (else the bundled .NET
11 reference assemblies), from the NuGet cache via `project.assets.json` or a nuspec walk, and FSharp.Core from the cache or
the indexer's own copy. Script `#r`/`#load` directives are resolved by the indexer and blanked out before FCS sees the
script. Symbols use scip-dotnet's scheme for the compiled assembly (modules are static classes, union cases nested classes
or properties, optional extensions `Type.Member` methods, `[<CLIEvent>]` members events; compiled names and metadata-order
overload numbers), verified by compiling the fixture with FCS and reading it back with Roslyn, and by comparing BCL symbols
with the .NET indexer. It is a separate package so that the FCS dependency (about 11 MB compressed) stays out of
`ScipSharp.Indexer.DotNet`; in mixed solutions C# references to F# types still need the built F# assembly.

### Go (`ScipSharp.Indexer.Go`)

Native port of scip-go with no Go toolchain at runtime. `Syntax/` ports go/scanner and go/parser (generics included),
`Types/` is a lazily resolving port of go/types, and `Loading/` replaces go/packages: go.mod/go.work/vendor, build
constraints (goexperiment tags read from GOROOT), the standard library from `$GOROOT/src`, dependencies from
`$GOMODCACHE`, and test variants (`p` vs `p [p.test]`, as go/packages does). Placeholder packages give best-effort symbols
when sources are missing. scip-go's visitors, symbol composer, documentation and implementations are ported file for
file; hover type layout emulates gofmt with a go/printer + text/tabwriter port. Verified by the upstream snapshot suite
(27/27 exact; the goldens were generated on macOS, so that suite indexes as darwin/arm64), a test-only go/types
cross-check (100% agreement over the standard library), a gofmt cross-check, and comparison with the real scip-go on
go-chi/chi (kept as a corpus). The default output adds SymbolInformation for dependency symbols and drops relationships
from external symbols to document symbols so that it is lint-clean; `--upstream-compat` reproduces scip-go exactly. The
default build context is linux/amd64 with cgo off (`--goos`/`--goarch`/`--tags`/`--cgo`).

### Indexers without an upstream SCIP project

COBOL, Visual Basic 6, PL/I, Fortran, Delphi, Pascal and SQL have no `scip-*` indexer to port, so these are original
implementations. Each one reports `UpstreamProject` as `(none: native implementation)`, follows the same pure-native rule
(no compiler or toolchain at runtime), and documents its symbol scheme, options, research sources and gaps in its own
`README.md`. Test corpora are permissively licensed copies recorded in each test project's `testdata/SOURCES.md`.

- **COBOL** (`cobol`): a reference-format-aware lexer (fixed/free/variable, indicator column, continuation,
  `>>SOURCE`/`$SET`), a text-manipulation phase (recursive `COPY … REPLACING` incl. IBM partial-word `:TAG:`/`(PFX)`
  replacement, `REPLACE`, `EXEC SQL INCLUDE`) that keeps each token's copybook position, a tolerant structural parser
  (programs/nesting, data hierarchy 01–49/66/77/78/88, files, sections/paragraphs) and a name-based resolver (OF/IN
  qualification, GLOBAL scoping, PERFORM/GO TO/ALTER targets, CALL/CICS program targets across the project). There is no
  full statement grammar. Definitions written in a copybook are named under the copybook (`` `cpy/X.cpy`/REC.FIELD. ``)
  so copybook fields are one symbol across programs.
- **Visual Basic 6** (`vb6`): a hand-written lexer/preprocessor/declaration parser plus a scoped, best-effort typed
  resolver; no VB6/VBA/COM dependency and no type-library reading. `#If` is evaluated with VB6 compiler constants, `.vbp`
  `CondComp` and `--define`; designer blocks give form/control symbols; event handlers and `Implements` methods are bound
  by VB's `X_Y` naming rule, with relationships. Sources decode as UTF-8 when valid, else as the ANSI code page (default
  1252). Symbols are `scip-vb6 vbp <vbp Name> <Major.Minor.Revision> Module#Member…`; a file listed by several projects is
  indexed once, under the first.
- **PL/I** (`pli`): PL/I reserves no keywords, so instead of a full grammar the token stream is split into statements and
  each is classified by context (assignment detection first, then leading and option keywords at paren depth 0). Source
  margins (default 2,72, or `*PROCESS MARGINS`) are applied by blanking, so positions keep original columns. A first pass
  builds the block tree and declarations (which apply to their whole block); a second resolves names, including partially
  qualified structure references and LIKE/TYPE templates. External procedures/entries are top-level descriptors linked
  across files; `%INCLUDE` members are separate documents; unresolved names fall back to built-ins, external entries, then
  implicit locals.
- **Fortran** (`fortran`): a source reader for fixed and free form plus best-effort cpp (all `#if` branches by default,
  evaluated with `-D`) that splices `INCLUDE`/`#include` into the includer's scope. A keyword-agnostic statement
  classifier feeds two passes: pass 1 collects scopes and declarations for every file (modules, submodules, external
  procedures, COMMON blocks program-wide); pass 2 resolves through use/host association, `IMPORT`, implicit typing and `%`
  component chains. Symbols are `scip-fortran <fpm|.> <pkg> <ver>` with lower-cased names; metadata from `fpm.toml`.
- **Delphi** (`delphi`): lexer plus `{$…}` preprocessor (defines, `{$IF}` expressions, includes with their own file id),
  an error-tolerant recursive-descent parser keeping statement blocks as token ranges, and a two-pass binder/walker with
  lightweight type flow (aliases, generic substitution, default array properties, helpers, `with`, `inherited`). RTL/VCL/
  FMX symbols come from embedded declaration-only stub units parsed by the same parser. Unprefixed `uses` are mapped
  through `DCC_Namespace` and the default unit scope names so Delphi 7 and Delphi 12 code share symbols; dotted unit names
  are one namespace descriptor per segment (`System/SysUtils/`).
- **Pascal** (`pascal`, ISO/Extended, Turbo, Free Pascal, Lazarus): a mode-aware lexer and preprocessor (modes, `{$IF}`
  evaluation, includes, cpp lines) feeding a one-pass parser that binds as it goes, like Wirth-style compilers. Units
  compile in two phases on demand so circular implementation `uses` work; expression types are tracked along designators
  for members, `with`, ancestors, helpers and generics. External units resolve against a hand-written RTL/LCL summary
  table. Lazarus `.lpi`/`.lpk` give package names, versions, search paths and modes; `.lfm` forms are indexed. Kept
  separate from the Delphi indexer because indexer projects may only reference `ScipSharp.Indexing`.
- **SQL** (`sql`, ANSI/PostgreSQL/T-SQL/MySQL/SQLite/PL/SQL + dbt): a dialect-aware lexer (quoted identifiers, `$tag$`,
  nested comments, `GO`/`/`/`DELIMITER`, Jinja) and a tolerant recursive-descent parser that never throws and keeps only
  name-bearing structure in a flat AST. A directory of `.sql` files is one catalog: files are replayed in natural sort
  order in two passes, so migrations, renames and drops apply in sequence while `pg_dump`-style forward references still
  resolve. Column resolution follows sqlglot's scope model (FROM scopes, aliases, CTEs, sole-source attribution, star
  expansion). Symbols are `scip-sql . <pkg> <ver> [db/]schema/table#column.`; constraints, indexes and triggers are
  `table#name:`, routines `schema/f(normalized types).`, PL/SQL packages namespaces; identifiers are case-folded per
  dialect; unknown objects become external symbols. Not built on ScriptDom or libpg_query (dialect-limited, non-native).
  - **SAP HANA / HDI.** `--dialect=hana` (auto-detected from `.hdb*` artefacts and SQLScript syntax) folds unquoted
    names to upper case and keeps `"ns::object"` names exact. SQLScript is parsed natively: table variables are declared by
    their first `lt = SELECT …`, `:var` references, table-typed parameters, `DECLARE` (tables, `LIKE`, cursors, handlers),
    `DO` blocks, libraries and `CE_*` functions resolve. HDI artefacts feed the same catalog: SQL-like
    `.hdbtable`/`.hdbprocedure`/… are parsed with an implied `CREATE`; `.hdbsynonym`/`.hdbrole`/`.hdbgrants`/
    `.hdbtabledata` (JSON) and `.hdbcalculationview`/`.hdbanalyticprivilege` (XML) are read with small position-keeping
    scanners, so occurrences point into the JSON/XML text; legacy `.hdbcds` is best effort; `.hdinamespace` gives CDS
    namespaces. Container objects have no design-time schema and are placed in the default schema.
  - **Dialect families.** Beyond the core dialects, every other dialect (Snowflake, BigQuery, Redshift,
    Databricks/Spark/Hive, Trino, DuckDB, ClickHouse, Db2, Teradata, MariaDB, Greenplum, Vertica, Exasol, StarRocks,
    Materialize, Flink, Firebird, Informix) maps to a core family whose parser and binder it reuses. Lexical and naming
    rules (case folding following sqlglot's normalization strategies, quotes, strings, comments, default schema, file
    extensions) come from a per-dialect `DialectRules` table, and syntax only one dialect has is gated on that dialect.
    A test checks that no detection signal changes the dialect chosen for any core-dialect corpus file.
### ABAP (`ScipSharp.Indexer.Abap`)

There is no upstream SCIP indexer for ABAP. The indexer is built on a C# port of the abaplint parser and syntax check
(`packages/core` of https://github.com/abaplint/abaplint, MIT), copied into `src/Indexers/ScipSharp.Indexer.Abap/Language`
with its namespaces renamed to `ScipSharp.Indexer.Abap.*`. That port was verified token-for-token, statement-for-statement
and issue-for-issue against `@abaplint/core` 2.120.80 on a corpus of 360 abapGit repositories. Its upstream statement and
structure test suites run in `tests/ScipSharp.Indexer.Abap.Tests`.

- Input: a folder of abapGit files (`*.abap` + `*.xml`); an `abaplint.json` in the root is honoured (`--config`, `--release`).
- Semantics: abaplint's syntax check per object (spaghetti scopes with declarations and resolved references).
  Declarations are keyed by file + position + name; every abaplint reference is mapped through that table.
  Unresolved (void) names — SAP standard objects that are not in the sources — become external symbols.
- abaplint records no reference for `CALL FUNCTION 'X'`, `INCLUDE`, `SUBMIT`, `CLASS … IMPLEMENTATION` or dictionary types and
  tables; those are added from the statement trees.
- See `src/Indexers/ScipSharp.Indexer.Abap/README.md` for the symbol layout and the known gaps.
- **CDS and RAP.** The CDS lexer and combinator grammar (`packages/core/src/cds`), the BDEF parser (`src/bdef`) and the
  DDLS, DDLX, BDEF, SRVD and SRVB objects are ported from abaplint 2.120.126 into `Language/Cds` and `Language/Bdef`
  (all 347 CDS and 19 BDEF parser cases of abaplint pass). `CDSDetermineTypes` gives CDS entities structure types for the
  ABAP syntax check (an optional node test compares them with `@abaplint/core`). abaplint has no parser for access
  controls (DCLS) or service definitions (SRVD); these use hand-written token readers over the CDS lexer, and SRVB is read
  from its abapGit XML. The SCIP mapping (CDS declarations, path resolution through sources and associations, BDEF
  members, EML and derived types in ABAP, handler-method relationships) lives in `Rap/`.

### SAP CAP CDS (`ScipSharp.Indexer.Cap`)

Native, no upstream; `@sap/cds`, `@sap/cds-compiler` and cds-lsp (SAP Developer License) are neither used nor read. A CDL
lexer, a tolerant recursive-descent parser for CDL with embedded CQL/CXL, and a CSN reader produce one syntax tree. Model
loading follows `using … from` into relative files, npm workspaces, `node_modules` and `@sap/cds/common` (a stand-in
written from the public capire docs when `@sap/cds` is not installed). A two-pass resolver handles aliases and namespaces,
includes, projections, associations, `extend`/`annotate`, auto-exposure and auto-redirection, generated
`texts`/`up_`/foreign keys, `#enum` values and i18n bundles. Symbols are `scip-cap npm <package> <version>` with dotted
names split into namespaces and types.

### SAP UI5 / Fiori (`ScipSharp.Indexer.Ui5`)

Native, no upstream. UI5/Fiori semantics come from the app's own artefacts: a tolerant, position-preserving XML parser
(attribute values keep a decoded-index→offset map, so binding and annotation paths inside them get exact ranges; checked
against `XmlReader`), a position-preserving JSON parser for `manifest.json`, a UI5 binding-syntax parser, and an OData EDM
registry built from every EDMX document (V2 associations, V4 aliases, annotation documents). Names resolve through the
descriptor: model → dataSource → local metadata, routing targets → views, `sap.app.id` → module namespace. OData symbols
(`scip-odata odata <namespace> . Entity#prop.`) use only CSDL names so that a CAP or RAP index could match them later.
UI5 library metadata (`api.json`) is not loaded, and controller JS/TS gets only a cheap line and string-literal scan;
full script semantics stay with the TypeScript indexer, whose symbols differ.


### Lean 4 (`ScipSharp.Indexer.Lean`)

Native, no upstream; targets the latest stable Lean, **v4.36.0**. Lean 3 is out of scope. Options evaluated:

- **Lean's own parser and elaborator** (`lean --server`, `lean --json`, `.ilean` files, or LeanInk/Alectryon-style
  output). These give exact semantics, but they need the Lean toolchain and a fully built project, Mathlib included:
  hours of compilation and gigabytes of `.olean`s. That breaks the pure-native rule and makes indexing depend on a build.
  Not used at runtime. Its sources at v4.36.0 (`.reference/lean4`: `Lean/Parser`, `Init/Meta/Defs.lean`,
  `Lean/ResolveName.lean`, `Lean/Elab/{Declaration,DeclModifiers,DeclNameGen,Structure,Inductive,AutoBound,Open,...}`)
  are the specification the C# code follows. They define the identifier character classes, the command and modifier
  grammar, the `resolveGlobalName` algorithm, anonymous-instance naming, and the auto-bound rule.
- **Existing indexers for Lean**: no SCIP or LSIF indexer was found. The Lean server's `.ilean` reference files are the
  closest thing, but they need a build.
- **tree-sitter-lean** (`Julian/tree-sitter-lean`, `.reference/tree-sitter-lean`): a partial Lean 4 grammar with no name
  resolution. Loading it would mean a native parser library. Used only as a cross-reference while writing the command
  splitter; the generated `parser.c` was not kept.

So the indexer is a hand-written lexer (Lean's `isIdFirst`/`isIdRest`/`isLetterLike`/`isSubScriptAlnum`, «» escapes,
nested comments, name literals, and a token table that grows with the project's notation atoms) plus a command splitter
over line-initial command keywords and modifier chains. Pass 1 collects every declaration of every file; pass 2 walks
headers, bodies and tactic blocks with a scope stack (binders, `let`/`have`, match alternatives, binding tactics) and
resolves names with a C# port of `resolveGlobalName`. Lean resolves against the environment of everything imported;
the indexer only knows the project, so a name it cannot resolve becomes an external symbol written as in the source
rather than a guess. The auto-bound rule is always the strict one for the same reason. Symbols are
`scip-lean <lake|.> <package> <version>` with one descriptor per name component. See the project README for the scheme and
gaps; the test corpus is a slice of the simplified Lean proof of the generalized Riemann hypothesis (lsernau/grh-lean).

**Dependencies from `.olean` files (optional, on by default).** When the dependencies have been built (`lake build`,
or `lake exe cache get` for Mathlib), their compiled `.olean` files are read in managed code with the `.olean` reader of
the vendored Tenet kernel (`src/Tenet`, `ScipSharp.Lean.Kernel.Olean`): nothing is run, so the pure-native rule holds, and a
project that has not been built is indexed as before. Search roots: `--olean-path`, the project's
`.lake/build/lib/lean`, `.lake/packages/*/.lake/build/lib/lean`, the path dependencies of `lake-manifest.json`, then the
elan toolchain named by `lean-toolchain`. The import closure of the project's imports gives the resolver the full
names of external constants, `protected` (`Lean.protectedExt`), `export` aliases (`Lean.aliasExtension`), which constants
are inductive types (they have a `.rec`), the package of each module, and docstrings (read lazily, only for referenced
constants). External symbols then carry the dependency's coordinates as the indexer names that package when indexing it
(lakefile `name`/`version`; Lean's own libraries are `. lean4 <toolchain version>`), so cross-repository links line up.
One environment serves the whole project (Lean uses each file's own import closure).
