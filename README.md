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
src/Lean/Kernel            ScipSharp.Lean.Kernel: an independent Lean 4 kernel and .olean reader (from Tenet; see src/Lean/Kernel/UPSTREAM.md)
tests/ScipSharp.Tests      TUnit tests
.reference/           upstream Go SCIP and the language indexers being ported (read-only)
```

## Install

```bash
dotnet tool install -g ScipSharp.Cli  # the `scip` command
scip index python --project-root .   # also: dotnet, java, typescript, go, rust, clang, ruby, dart, php, abap,
                                     #       cobol, vb6, pli, fortran, delphi, pascal, sql, cap, ui5, fsharp, lean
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
| `ScipSharp.Lean.Kernel` | [Lean kernel](src/Lean/Kernel/README.md) (derived from Tenet), as a library: an independent Lean 4 kernel, `.olean` reader and lean4export reader (MIT OR Apache-2.0) |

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

## Upstream

The original Go implementation, schema and docs live in [`.reference/scip`](.reference/scip); the original README is
at [`.reference/scip/README.md`](.reference/scip/README.md). See [CLAUDE.md](CLAUDE.md) for contributor guidance and
[docs/PORTING.md](docs/PORTING.md) for the source map.

Licensed under Apache-2.0 (see [`.reference/scip/LICENSE`](.reference/scip/LICENSE); the root `LICENSE` file mirrors it).
