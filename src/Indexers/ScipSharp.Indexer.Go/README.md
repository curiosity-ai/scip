# ScipSharp.Indexer.Go

Native C# port of [scip-go](https://github.com/sourcegraph/scip-go) (`.reference/scip-go` @ `e44a76b2`, v0.2.10): a SCIP
indexer for Go modules.

**Pure managed code.** The indexer never runs `go`, `git`, a GOPACKAGESDRIVER or any other process. It parses and
type-checks Go itself and only *reads files*: the module's sources, `go.mod`/`go.work`/`vendor/modules.txt`, the standard
library under `$GOROOT/src` and dependencies under `$GOMODCACHE` when they are on disk. (Tests may optionally run the Go
toolchain to cross-check against `go/types` and `gofmt`; they skip when it is absent.)

```
scip index go --project-root <dir> --output index.scip [options] [package patterns]
```

| Option | Meaning |
|---|---|
| `--module-root=<dir>` | directory containing `go.mod` (default: the project root; parent directories are searched like the go command) |
| `--module-path=<path>` (`--module-name`) | overrides the module path of `go.mod` |
| `--module-version=<v>` | version of the indexed module (default: tag or 12-character commit of `HEAD`, read from `.git` files; else `.`) |
| `--go-version=go1.X` | version given to standard library symbols (default: `go` + the `go` directive of `go.mod`, like upstream) |
| `--goroot=<dir>` | Go installation providing `src/` (default: `$GOROOT`, `/usr/local/go`, `/usr/lib/go`) |
| `--gomodcache=<dir>` | module cache (default: `$GOMODCACHE`, `$GOPATH/pkg/mod`, `~/go/pkg/mod`) |
| `--goos`, `--goarch`, `--tags=a,b`, `--cgo` | build context (default `linux`/`amd64`, no extra tags, cgo off) |
| `--skip-tests`, `--skip-implementations` | as upstream |
| `--upstream-compat` | emit exactly what scip-go emits (see *Divergences*) |
| `-q`, `-V`, `--repository-remote` | accepted; `-V` prints unresolved imports |

Package patterns: `./...` (default), `./dir/...`, `./dir`.

## Architecture

| Upstream dependency | Native replacement |
|---|---|
| `go/scanner`, `go/parser`, `go/ast` | `Syntax/`: UTF-8 byte-based scanner (automatic semicolons, raw strings, runes, imaginary literals, comments), a port of the recursive-descent parser with generics (type parameter vs. array ambiguity, `F[int]` instantiation vs. index, composite literal vs. block), comment groups / doc comments (`CommentGroup.Text`, directives), `ast.Walk` child order. Nesting that would exhaust the stack aborts the file like go/parser's nesting limit. |
| `go/types` | `Types/`: universe, scopes with position-aware lookup, objects, constants (`BigInteger` integers, `double` floats, `go/constant` printing), all type kinds incl. aliases (materialized, `gotypesalias=1`), generic named types/aliases/functions, type sets, identity, field/method lookup with embedding, method sets, `Implements`, instantiation/substitution, type argument inference (function arguments, core types, untyped defaults), statements, type switches (one implicit object per clause), labels, `unsafe` sizes. Package-level objects are resolved **lazily**, so dependencies cost only what is used; project packages are fully checked and record `Defs`/`Uses`/`Implicits`/`Types` like `types.Info`. |
| `go/packages` + the go command | `Loading/`: `go.mod`/`go.work` parsing, package discovery (`./...` rules: no `testdata`, `vendor`, `_`/`.` dirs, nested modules), build constraints (`//go:build`, `// +build`, `_GOOS`/`_GOARCH` suffixes, `go1.N`, `unix`, `goexperiment.*` read from `$GOROOT/src/internal/buildcfg/exp.go`), import resolution (standard library incl. `GOROOT/src/vendor`, main module, local `replace`s and workspace modules, `vendor/`, module cache with `!`-escaping and non-local replaces, simplified MVS over dependency `go.mod` files), test variants (`p` for importers, `p [p.test]` for indexing and the `p_test` package). Unresolvable packages become placeholders whose members are invented on use. |
| `go/format` (hover text) | `Indexing/GoFormat.cs`: prints struct/interface types the way gofmt formats `type _ T` (one-line rules of `go/printer`, `text/tabwriter` alignment). |
| scip-go `internal/*` | `Indexing/`: `SyntaxVisitors` (type/var/func visitors, `$anon_` keys, `inline-L-C` scopes), `FileVisitor` (occurrences, locals, enclosing ranges, deprecation diagnostics, Test role), `DocumentBuilder` (hover docs, signatures), `Symbols` (composer, package/global lookups), `Implementations`, `GoProjectIndexer` (pipeline, package docs). |

Symbols follow upstream exactly: `scip-go gomod <module> <version> <descriptors>`, e.g.
``scip-go gomod github.com/golang/go/src go1.22 `net/http`/Handler#ServeHTTP.`` (interface methods are terms,
methods `M().`, functions `F().`, fields/vars/consts `X.`, nested anonymous struct fields
`` `pkg`/T#$anon_<sha256>#f.``, var-initializer scopes `pkg/v:f.`, function-result interfaces `pkg/func:F:M().`, locals
`local N`). The standard library is module `github.com/golang/go/src` with the `--go-version`; pseudo-versions become
their 12-character revision; local replacements take the replacement's `go.mod` module path and the indexed module's
version. Positions are UTF-8 byte offsets (`UTF8CodeUnitOffsetFromLineStart`); `//line` directives are ignored like
upstream (unadjusted positions).

## Results

* **Upstream snapshot suite: 27/27 cases byte-for-byte identical** (`SnapshotTests`, all of scip-go's
  `internal/testdata/snapshots`, including `pr198`'s `external_symbols.txt`). The goldens were generated on macOS, so the
  harness uses `GOOS=darwin GOARCH=arm64`.
* **`go/types` cross-check: 100%** of the 855,842 facts `go/types` records for the whole standard library (object of
  every definition and use, kind/package/name/declaration position, plus the type of every variable and constant)
  agree (`GoTypesCrossCheckTests`; 28 packages by default, all with `GO_CROSSCHECK_ALL=1`).
* **gofmt cross-check**: all 834 struct/interface types of nine large standard library packages format identically.
* **Real scip-go comparison** (scip-go v0.2.10 built with Go 1.26, `--upstream-compat`, snapshots diffed): identical
  for spf13/cobra, samber/lo, go-chi/chi, go.uber.org/zap, stretchr/testify, prometheus/client_golang and
  golang.org/x/tools (729 documents); gin-gonic/gin differs only in two external symbols (see below). chi is kept as a
  test corpus with scip-go's index (`CorpusTests`).
* Standard library: all 6,035 non-testdata files parse without errors; indexing `GOROOT/src` (module `std`, 484
  packages with tests) takes ~12 s; the default output is `scip lint`-clean.
* Performance (4 cores): golang.org/x/tools (216k lines incl. tests and dependencies from the module cache) 5.7 s and
  550 MB peak RSS vs. 15 s for upstream (cold); gin 2.8 s vs. 8.4 s; cobra 1.2 s vs. 2.7 s.

## Divergences from scip-go

1. **External symbols (default output).** scip-go only emits external symbols for remote types that implement local
   interfaces, so its indexes reference dependency symbols without `SymbolInformation` and fail `scip lint`. By default
   this port emits `SymbolInformation` (kind, display name, signature) for every referenced symbol no document defines
   and drops relationships from external symbols to document symbols (lint forbids them), making the index lint-clean.
   `--upstream-compat` restores upstream's output exactly (the snapshot and corpus tests use it).
2. **Remote declarations visible to implementation search.** scip-go loads dependencies from compiler export data, so
   only declarations reachable from the *direct* imports' export data take part. This is approximated: direct imports
   expose their exported API, indirect packages only the types reachable from it (fields, methods, signatures).
   Export data also contains inlined function bodies, which are not modelled; e.g. for gin, scip-go (Go 1.26) also
   relates `internal/trace/tracev2.GoStatus`/`ProcStatus` to a local interface.
3. **Build context** is fixed (`--goos/--goarch/--tags`, default linux/amd64, cgo off) instead of the host's `go env`.
   With `--cgo`, files importing `"C"` are indexed and `C.x` references stay unresolved.
4. **Module resolution without the go command**: versions come from `go.mod` requirements (plus dependencies' `go.mod`
   files, highest version wins) rather than full MVS with `go.sum`; `hasSameRepoRoot` (a network VCS lookup) is not
   performed, so sibling modules outside the module root get version `.` unless they are local replacements or
   workspace modules. `GOPACKAGESDRIVER` is not supported (it requires running a process).
5. Float constants use `double` precision (`go/constant` is exact); only hover text of extreme constants can differ.
6. `scip-go packages` / `scip-go missing` subcommands are not ported.

## Known gaps

* No diagnostics/type errors are reported; erroneous code is checked best-effort with go/types' invalid-operand
  propagation.
* `go.work` support covers `use` directives only; `replace` in `go.work` and `toolchain` handling are ignored.
* Inline-body effects on export data (divergence 2) and exotic `GOEXPERIMENT` combinations are approximations.

## Tests (`tests/ScipSharp.Indexer.Go.Tests`)

`SnapshotTests` (upstream suite), `CorpusTests` (chi vs. scip-go), `GoTypesCrossCheckTests` (optional, needs `go`),
`StdlibRobustnessTests` (parse all of GOROOT, type-check the standard library, resolution coverage), `FormatTests`
(constants, gofmt layout, optional gofmt cross-check), `ParserTests`/`ScannerTests`, `CheckerTests` (constants/iota,
inference, generics, embedding, method sets, type switches, scopes, aliases, range-over-func), `IndexerTests` (ported
`TestIndexTestPackages`/`TestTestRole`, lint-clean output for every snapshot case, CLI, module cache/replace/vendor/build
constraints, missing dependencies, no GOROOT), `PathologicalInputTests` (deep nesting, huge literals, recursive types
and generics, garbage input, import cycles). Run with `dotnet test --project tests/ScipSharp.Indexer.Go.Tests`.
