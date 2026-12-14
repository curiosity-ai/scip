# SCIP for .NET

A C# / .NET 11 port of [SCIP](https://github.com/scip-code/scip), the Code Intelligence Protocol — the protocol
library, the `scip` CLI, and the per-language indexers
(Java, TypeScript, Go, Rust, C/C++, Ruby, Python, C#/VB incl. XAML, Dart, PHP, ABAP incl. CDS/RAP), plus native indexers for languages without an
upstream SCIP indexer (COBOL, Visual Basic 6, PL/I, Fortran, Delphi, Pascal, SQL in 25+ dialects incl. SAP HANA, Snowflake and BigQuery, SAP CAP CDS, SAP UI5/Fiori, F#, Lean 4).

> **Status: working port, partial fidelity.** The core library, the `scip` CLI commands and all twenty-one indexers are implemented
> and tested: ten pure-C# ports of the upstream `scip-*` indexers, an ABAP indexer built on a C# port of abaplint, and ten
> original indexers (F# on FSharp.Compiler.Service), all of varying completeness. See [TODO.md](TODO.md) for the roadmap.

## Layout

```
src/ScipSharp              core library (protobuf types, symbols, index writer)
src/ScipSharp.Indexing     indexer abstractions
src/Indexers/*        one project per language indexer
src/ScipSharp.Cli          the `scip` dotnet tool
tests/ScipSharp.Tests      TUnit tests
.reference/           upstream Go SCIP and the language indexers being ported (read-only)
```

## Install

```bash
dotnet tool install -g ScipSharp.Cli  # the `scip` command
scip index python --project-root .   # also: dotnet, java, typescript, go, rust, clang, ruby, dart, php, abap,
                                     #       cobol, vb6, pli, fortran, delphi, pascal, sql, cap, ui5, fsharp
scip print index.scip
```

NuGet packages (all published from `main` by `.azure-devops/build-nuget.yml`):

| Package | Contents |
|---|---|
| `ScipSharp.Cli` | the `scip` .NET tool, bundling every indexer |
| `ScipSharp` | core library: protobuf types, symbols, positions, index writer (namespace `ScipSharp`) |
| `ScipSharp.Indexing` | indexer abstractions (`IIndexer`) |
| `ScipSharp.Indexer.DotNet` / `.Java` / `.TypeScript` / `.Go` / `.Python` / `.Ruby` / `.Rust` / `.Clang` / `.Dart` / `.Php` / `.Abap` | one package per language indexer |
| `ScipSharp.Indexer.Cobol` / `.Vb6` / `.Pli` / `.Fortran` / `.Delphi` / `.Pascal` / `.Sql` / `.Cap` / `.Ui5` / `.FSharp` / `.Lean` | one package per native language indexer |

## Build & test

Requires the .NET 11 SDK.

```bash
dotnet build
dotnet test
dotnet run --project src/ScipSharp.Cli -- --help
dotnet pack ScipSharp.slnx -c Release /p:Version=1.0.0   # packages land in artifacts/package/release
```

## Library example

```csharp
using ScipSharp;

Symbol symbol = SymbolParser.Parse("lsif-java maven package 1.0.0 java/io/File#Entry.method(+1).");
string text = SymbolFormatter.Verbose.Format(symbol);
```

## Occurrence roles beyond upstream SCIP

`ScipSharp.OccurrenceRoles` is a ScipSharp extension of the `SymbolRole` bit set that tells what a reference does. Its bits sit
above the ones upstream defines (`0x1`…`0x40`) in the same `Occurrence.symbol_roles` int, so `scip.proto` is unchanged and a
consumer that does not know them (upstream `scip`, Sourcegraph, …) ignores them; an occurrence with one is still a reference or a
definition as upstream defines it, and `ReadAccess` / `WriteAccess` keep their meaning.

| Name | Value | Set on the occurrence of … |
|---|---|---|
| `Call` | `1 << 16` | the callee at a call site: a method, function module, form or macro (never its declaration or implementation) |
| `Instantiation` | `1 << 17` | the class an object is created of (`NEW zcl( )`, `CREATE OBJECT … TYPE zcl`) |
| `Raise` | `1 << 18` | the exception class raised (`RAISE EXCEPTION TYPE zcx`, `RAISE EXCEPTION NEW zcx( )`); not a `RAISING` clause |
| `Catch` | `1 << 19` | an exception class caught (`CATCH zcx_a zcx_b`) |
| `Submit` | `1 << 20` | the program started (`SUBMIT prog`) |
| `Include` | `1 << 21` | the include inserted (`INCLUDE zinc`) |

`OccurrenceRoles.Mask` holds all six; `OccurrenceRoles.Has(roles, OccurrenceRoles.Call)` (or `occurrence.Has(…)`) tests one.
Today only the ABAP indexer sets them, see [its README](src/Indexers/ScipSharp.Indexer.Abap/README.md#occurrence-roles).

## Upstream

The original Go implementation, schema and docs live in [`.reference/scip`](.reference/scip); the original README is
at [`.reference/scip/README.md`](.reference/scip/README.md). See [CLAUDE.md](CLAUDE.md) for contributor guidance and
[docs/PORTING.md](docs/PORTING.md) for the source map.

Licensed under Apache-2.0 (see [`.reference/scip/LICENSE`](.reference/scip/LICENSE); the root `LICENSE` file mirrors it).
