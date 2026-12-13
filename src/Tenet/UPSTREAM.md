# Tenet in ScipSharp

Imported from [`curiosity-ai/tenet`](https://github.com/curiosity-ai/tenet) at commit
`b35e92a31fd2988e8f0f6ded6f66a5248f7ad8d0` (26 November 2026, Tenet 0.11.5). Tenet is by Keith Adler and the Tenet
contributors, dual licensed MIT OR Apache-2.0 ([LICENSE-MIT](LICENSE-MIT), [LICENSE-APACHE](LICENSE-APACHE)); the
packages built here keep that license and authorship.

Unlike `.reference/`, this copy is **ours to change**: fix, adapt and extend it in place, and note notable departures
from upstream below so fixes can still be exchanged in both directions.

## Where things went

| Upstream | Here |
|---|---|
| `src/Tenet.Kernel`, `src/Tenet.Olean`, `src/Tenet.Export` (three packages) | `src/Tenet/ScipSharp.Tenet/{Kernel,Olean,Export}` — one package, `ScipSharp.Tenet` |
| `src/Tenet.Cli` (tool `tenet`) | `src/Tenet/ScipSharp.Tenet.Cli` — package `ScipSharp.Tenet.Cli`, tool command still `tenet` |
| `tests/Tenet.Tests`, `tests/fixtures` | `tests/ScipSharp.Tenet.Tests`, `tests/ScipSharp.Tenet.Tests/fixtures` |
| `tools/Tenet.DiffTest`, `tools/{bench,edgecases,leancheck,readercheck}` | `tools/tenet/…` (`ScipSharp.Tenet.DiffTest`) |
| `docs/*.md`, `README.md`, `CHANGELOG.md`, `SECURITY.md`, `completions/` | `src/Tenet/…` |
| `.editorconfig` (analyzer tuning) | `src/Tenet/.editorconfig`, `tests/ScipSharp.Tenet.Tests/.editorconfig`, `tools/tenet/.editorconfig` (without `root = true`) |

Not imported: `.github/` (workflows, issue templates; ScipSharp builds on Azure DevOps), `action.yml`, `Formula/`,
`packaging/arena`, `samples/Tenet.Explorer`, `global.json`, `Tenet.slnx`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`.

## Changes made in the move

- Namespaces `Tenet.Kernel/Olean/Export/Cli/Tests/DiffTest` → `ScipSharp.Tenet.…`. Type names are unchanged.
- Target `net11.0` only (upstream: `net8.0;net10.0`), from the repository's `Directory.Build.props`; build output goes to
  `artifacts/`. `src/Tenet/Directory.Build.props` keeps Tenet's pinned `AnalysisLevel` (`10.0-recommended`), its license,
  authors and tags; `src/Tenet/Directory.Build.targets` packs Tenet's README and license texts.
- Tests run on xUnit v3 under Microsoft.Testing.Platform (upstream: xUnit 2 on VSTest), so `dotnet test` runs them with
  the rest of the solution. The test code itself is unchanged apart from the paths below.
- Paths that walk up to the repository root: fixtures (`tests/ScipSharp.Tenet.Tests/fixtures`), the specification
  (`src/Tenet/docs/specification.md`), the kernel sources (`src/Tenet/ScipSharp.Tenet/Kernel`), the solution marker
  (`ScipSharp.slnx`) and `tools/tenet/edgecases`. Paths in the docs and scripts were rewritten the same way.
- `OleanModule.NameEntriesOf` and `OleanModule.NamePairEntriesOf` (new): read extensions whose entries are names (tag
  extensions such as `Lean.protectedExt`) or name pairs (`Lean.aliasExtension`). `KeysInExtension` reads a bare `Name`
  entry as a pair and returns its prefix. Tests: `ExtensionEntryTests`. Used by the Lean indexer.
- Upstream CI steps that are not tests (the negative corpus through the CLI, the arena build, the nightly Mathlib run)
  are not part of the ScipSharp pipeline; `NegativeCorpusTests` covers the negative corpus in process.
