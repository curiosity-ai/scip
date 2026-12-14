# Tenet in ScipSharp (now `ScipSharp.Lean.Kernel`)

Imported from [`curiosity-ai/tenet`](https://github.com/curiosity-ai/tenet) at commit
`b35e92a31fd2988e8f0f6ded6f66a5248f7ad8d0` (26 November 2026, Tenet 0.11.5). Tenet is by Keith Adler and the Tenet
contributors, dual licensed MIT OR Apache-2.0 ([LICENSE-MIT](LICENSE-MIT), [LICENSE-APACHE](LICENSE-APACHE)); the
packages built here keep that license and authorship.

Unlike `.reference/`, this copy is **ours to change**: fix, adapt and extend it in place, and note notable departures
from upstream below so fixes can still be exchanged in both directions.

## Where things went

| Upstream | Here |
|---|---|
| `src/Tenet.Kernel`, `src/Tenet.Olean`, `src/Tenet.Export` (three packages) | `src/Lean/Kernel/ScipSharp.Lean.Kernel/{Kernel,Olean,Export}` — one package, `ScipSharp.Lean.Kernel` |
| `tests/Tenet.Tests`, `tests/fixtures` | `tests/ScipSharp.Lean.Kernel.Tests`, `tests/ScipSharp.Lean.Kernel.Tests/fixtures` |
| `tools/edgecases` | `tools/lean-kernel/edgecases` |
| `docs/*.md`, `README.md`, `CHANGELOG.md`, `SECURITY.md` | `src/Lean/Kernel/…` |
| `.editorconfig` (analyzer tuning) | `src/Lean/Kernel/.editorconfig`, `tests/ScipSharp.Lean.Kernel.Tests/.editorconfig`, `tools/lean-kernel/.editorconfig` (without `root = true`) |

Not imported: `.github/` (workflows, issue templates; ScipSharp builds on Azure DevOps), `action.yml`, `Formula/`,
`packaging/arena`, `samples/Tenet.Explorer`, `global.json`, `Tenet.slnx`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`.

Removed after the import, because ScipSharp uses Tenet as a library only: the command-line tool `src/Tenet.Cli` (all of
its checking is `OleanChecker`/`ExportChecker`, its `axioms`/`audit` walk is `Replay.AxiomsOf`), and what only drove
that binary: `completions/`, `tools/Tenet.DiffTest` with its `tools/leancheck` oracle, `tools/bench`,
`tools/readercheck` and `tests/fixtures/axioms/compare.sh`. The docs still describe `tenet …` commands as upstream has
them.

## Rename to ScipSharp.Lean.Kernel

After the import the package was renamed from `ScipSharp.Tenet` to **`ScipSharp.Lean.Kernel`**, so it sits with the rest of
the Lean work: sources `src/Tenet` → `src/Lean/Kernel`, tests `tests/ScipSharp.Tenet.Tests` →
`tests/ScipSharp.Lean.Kernel.Tests`, tools `tools/tenet` → `tools/lean-kernel`. Namespaces: `ScipSharp.Tenet.Kernel` →
`ScipSharp.Lean.Kernel`, `ScipSharp.Tenet.Olean` → `ScipSharp.Lean.Kernel.Olean`, `ScipSharp.Tenet.Export` →
`ScipSharp.Lean.Kernel.Export`; environment variables `TENET_*` → `LEAN_KERNEL_*`; worker thread names `tenet-*` →
`lean-kernel-*`. Type names are unchanged, so upstream patches still apply after rewriting namespaces and paths. The
kernel's own docs and changelog keep the name Tenet where they describe its history.

## Changes made in the move

- Namespaces `Tenet.Kernel/Olean/Export/Cli/Tests/DiffTest` → `ScipSharp.Tenet.…` (since renamed, see above). Type names are unchanged.
- Target `net11.0` only (upstream: `net8.0;net10.0`), from the repository's `Directory.Build.props`; build output goes to
  `artifacts/`. `src/Lean/Kernel/Directory.Build.props` keeps Tenet's pinned `AnalysisLevel` (`10.0-recommended`), its license,
  authors and tags; `src/Lean/Kernel/Directory.Build.targets` packs Tenet's README and license texts.
- Tests run on xUnit v3 under Microsoft.Testing.Platform (upstream: xUnit 2 on VSTest), so `dotnet test` runs them with
  the rest of the solution. The test code itself is unchanged apart from the paths below.
- Paths that walk up to the repository root: fixtures (`tests/ScipSharp.Lean.Kernel.Tests/fixtures`), the specification
  (`src/Lean/Kernel/docs/specification.md`), the kernel sources (`src/Lean/Kernel/ScipSharp.Lean.Kernel/Kernel`), the solution marker
  (`ScipSharp.slnx`) and `tools/lean-kernel/edgecases`. Paths in the docs and scripts were rewritten the same way.
- `OleanModule.NameEntriesOf` and `OleanModule.NamePairEntriesOf` (new): read extensions whose entries are names (tag
  extensions such as `Lean.protectedExt`) or name pairs (`Lean.aliasExtension`). `KeysInExtension` reads a bare `Name`
  entry as a pair and returns its prefix. Tests: `ExtensionEntryTests`. Used by the Lean indexer.
- **Memory.** `OleanCheckOptions.MemoryBudget` / `MemoryBudgetTrimAt` / `MemoryBudgetHardLimit` and the matching result
  fields, enforced by `Olean/MemoryGovernor.cs`; `Kernel/MemoryPressure.cs` lets type checkers drop their memo tables
  (`TypeChecker.ShedCaches`). Allocation cuts that change no behaviour: `ExprOps` substitutions run as struct visitors
  (`Replace<T>`/`ForEach<T>` with `allows ref struct`, spans instead of `ToArray`, pooled visited sets), application
  arguments come from `ArrayPool` (`Expr.GetAppArgsPooled`, `AppArgs`), recursor-reduction delegates are made once per
  checker, `InstantiateLevelParams` allocates only on change, and the decode caches are lock-striped dictionaries
  (`Olean/AddressCache.cs`) instead of `ConcurrentDictionary`. `OleanChecker` no longer caches a `HashSet<Name>` import
  closure per checked module (gigabytes on Mathlib): the scope closure is a bit set, computed on the first ambiguous
  lookup. Tests: `MemoryBudgetTests`.
  Measured on 4 cores, 15 GB (`OleanChecker`, all imports checked, 4 jobs):

  | Workload | Version | Time | Allocated | Peak GC committed | Peak live |
  |---|---|---|---|---|---|
  | Lean 4.36 `Init` (668 modules, 64,828 decls) | upstream | ~34 s | 29.6 GB | 1,042 MB | 350 MB |
  | | ScipSharp | ~27 s | 15.6 GB | 826 MB | 203 MB |
  | | ScipSharp, 128 MB budget | ~29 s | 15.8 GB | 177 MB | 105 MB |
  | Mathlib (10,976 modules, 780,567 decls, 0 failures) | upstream | 1,250 s¹ | 912 GB | 5,094 MB | 4,401 MB |
  | | ScipSharp | 858 s | 502 GB | 3,045 MB | 2,916 MB |
  | | ScipSharp, 2 GB budget | 880 s | 509 GB | 2,016 MB | 1,535 MB |

  ¹ partly run alongside other work. Working set additionally holds the mapped `.olean` pages (file-backed).
- **Exporter.** `Export/LeanExporter.cs` and `Export/LeanHash.cs`: a port of Lean 4.36's `LeanExport/Basic.lean`
  (lean4export, merged into core in 4.35) that writes the NDJSON format from `.olean` files; `LeanHash` ports Lean's
  `String.hash`/`Name.hash`/`Name.quickCmp`, which decide recursor order. Tests: `LeanExporterTests` (byte-identical with
  `leanexport` when `LEAN_KERNEL_LEAN_LIB` names a toolchain that has it).
- **Primitive shortcuts by name, per environment.** `Environment.TrustPrimitiveNames` (inherited by children) takes
  every `Nat`/`String` primitive shortcut on the name alone, as Lean's kernel does, without the global
  `Primitives.Validate` switch. The Lean frontend's kernel bridge (`src/Lean`) sets it: the sampled checks of the
  well-founded bitwise operations could fail there and `Nat.land`/`Nat.shiftRight` were unfolded, so `decide` proofs Lean
  accepts were rejected.
- **Options instead of environment variables.** Upstream reads `TENET_MAX_UNFOLDS`, `TENET_NO_FAILURE_CACHE`,
  `TENET_NO_PRIMITIVE_CHECK`, `TENET_COMPLETE_LEVELS` and `TENET_DEBUG_THROW` into process-wide statics
  (`TypeChecker.MaxUnfolds`, `TypeChecker.CacheFailures`, `Primitives.Validate`, `Level.CompleteEquality`,
  `KernelException.CaptureStacks`). Here they are `KernelOptions` (`MaxUnfolds`, `CacheFailures`,
  `ValidatePrimitives`, `CompleteLevelEquality`, `CaptureErrorStacks`), carried per environment
  (`Environment.Options`, inherited by children; `OleanCheckOptions.Kernel`, `CheckOptions.Kernel`), and nothing is read
  from the process environment. `Level.IsEquiv` takes the complete flag as a parameter; `TrustPrimitiveNames` is
  `!Options.ValidatePrimitives`. `LeanSearchPath.AddToolchainFor` no longer reads `LEAN_SYSROOT`: set
  `LeanSearchPath.Sysroot`. (`LeanSearchPath.AddFromEnvironment` still reads `LEAN_PATH`, but only when called.)
- **Failure cache split.** `TypeChecker` kept Lean's `m_failure` (lazy delta: the arguments of `f a⃗ =?= f b⃗` did not
  match) and Tenet's own not-definitionally-equal cache (`CacheFailures`) in one set, so `IsDefEq` answered "not equal"
  for pairs lazy delta had just proved equal by unfolding. Never unsound (it only rejects more, and a rejection is
  re-checked faithfully), but it sent checks down far longer routes: 100M+ unfoldings on two GRH theorems Lean checks with
  656K. Now `_failure` and `_notDefEq`; the latter is not used in eager-reduce mode. Worth sending upstream.
- **Structured kernel errors.** `KernelException.Error` (`KernelError`: kind, declaration name, terms, local context)
  is set where Tenet's errors correspond to Lean's `Kernel.Exception` constructors (unknown constant, already
  declared, declaration type mismatch, free variables, function/type expected, let/application type mismatch, invalid
  projection, theorem type not a proposition); `LocalContext.Decls` lists a context's declarations in order. The Lean
  frontend's kernel bridge turns these into Lean's constructors, so Lean prints kernel errors itself.
- Upstream CI steps that are not tests (the negative corpus through the CLI, the arena build, the nightly Mathlib run)
  are not part of the ScipSharp pipeline; `NegativeCorpusTests` covers the negative corpus in process.
