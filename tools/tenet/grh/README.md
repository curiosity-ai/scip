# GRH / RH proof subset for Tenet

[lsernau/grh-lean](https://github.com/lsernau/grh-lean) is a Lean 4 proof of the Riemann hypothesis and of the generalized
Riemann hypothesis for Dirichlet L-functions, on Mathlib (Lean v4.35.0). It is the heaviest public Lean development we
know of: the full build takes one to two hours on 12 cores with 24 GB, and replaying it in Comparator was reported to
need 64 GB and up, with other kernels needing far more.

`build-subset.sh` compiles thirteen of its modules: `Statements` (the five theorems in Mathlib's terms),
`Lib.General.LinearAlgebra.Base` (imported by every other file) and eleven modules directly on top of it. Every GRH
module imports all of Mathlib, so checking the subset with its imports is a check of all of Mathlib (10,976 modules,
780,567 declarations at the pinned commit) plus the GRH files, under whatever memory budget you set.

```bash
tools/tenet/grh/build-subset.sh /tmp/grh      # prints TENET_PROJECT_OLEANS and LEAN_SYSROOT
export TENET_PROJECT_OLEANS=…  LEAN_SYSROOT=…
export TENET_PROJECT_BUDGET_MB=2048           # optional; default 2048
export TENET_PROJECT_ALL=1                     # optional: also re-check every import (all of Mathlib)
export TENET_PROJECT_REPORT=grh-report.txt     # optional: append the summary (counts, peak memory) to a file
dotnet test --project tests/ScipSharp.Tenet.Tests -- --filter-class "*OleanProjectTests"
```

`OleanProjectTests` skips unless `TENET_PROJECT_OLEANS` is set, so it works for any built project (Mathlib itself:
`.lake/packages/mathlib/.lake/build/lib/lean/Mathlib.olean`).
