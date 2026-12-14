# GRH / RH proof subset for ScipSharp.Lean.Kernel

[lsernau/grh-lean](https://github.com/lsernau/grh-lean) is a Lean 4 proof of the Riemann hypothesis and of the generalized
Riemann hypothesis for Dirichlet L-functions, on Mathlib (Lean v4.35.0). It is the heaviest public Lean development we
know of: the full build takes one to two hours on 12 cores with 24 GB, and replaying it in Comparator was reported to
need 64 GB and up, with other kernels needing far more.

`build-subset.sh` compiles thirteen of its modules: `Statements` (the five theorems in Mathlib's terms),
`Lib.General.LinearAlgebra.Base` (imported by every other file) and eleven modules directly on top of it. Every GRH
module imports all of Mathlib, so checking the subset with its imports is a check of all of Mathlib (10,976 modules,
780,567 declarations at the pinned commit) plus the GRH files, under whatever memory budget you set.

```bash
tools/lean-kernel/grh/build-subset.sh /tmp/grh      # prints LEAN_KERNEL_PROJECT_OLEANS and LEAN_SYSROOT
export LEAN_KERNEL_PROJECT_OLEANS=…  LEAN_SYSROOT=…
export LEAN_KERNEL_PROJECT_BUDGET_MB=2048           # optional; default 2048
export LEAN_KERNEL_PROJECT_ALL=1                     # optional: also re-check every import (all of Mathlib)
export LEAN_KERNEL_PROJECT_REPORT=grh-report.txt     # optional: append the summary (counts, peak memory) to a file
dotnet test --project tests/ScipSharp.Lean.Kernel.Tests -- --filter-class "*OleanProjectTests"
```

`OleanProjectTests` skips unless `LEAN_KERNEL_PROJECT_OLEANS` is set, so it works for any built project (Mathlib itself:
`.lake/packages/mathlib/.lake/build/lib/lean/Mathlib.olean`).

## Results (4 cores, 15 GB, Lean v4.35.0, Mathlib 56a00585, grh-lean 72fead10)

| Run | Declarations | Modules checked | Failed | Time | Budget | Peak GC committed | Peak live |
|---|---|---|---|---|---|---|---|
| GRH subset only (Mathlib decoded on demand) | 1,222 | 13 | 0 | 13 s | 1 GB | 854 MB | 691 MB |
| GRH subset with every import (`LEAN_KERNEL_PROJECT_ALL=1`) | 781,789 | 10,989 | 0 | 2,389 s¹ | 2 GB | 1,720 MB | 1,535 MB |

¹ the test project's Debug build; the Release build checks all of Mathlib in about 880 s under the same budget.
Building the subset took 95 s after `lake exe cache get`.

### The whole proof

The full build (`lake build` of `Lib`, `New` and `Main`, 794 modules on top of the Mathlib cache) took 7,373 s on the
4 cores and about 4 GB of memory. The kernel then checked every declaration of the 794 modules (Mathlib trusted, decoded on
demand), Release build, 4 workers, an 8 GB hard budget:

| Declarations | Failed | Time | Peak GC committed | Peak live | Compactions / sheds / throttles |
|---|---|---|---|---|---|
| 51,767 | 2 | 3,270 s (kernel 4,877 s summed) | 6,554 MB | 6,260 MB | 48 / 27 / 0 |

Both failures are the kernel's own per-declaration limit (`TypeChecker.MaxUnfolds`, 100,000,000 definition unfoldings,
`LEAN_KERNEL_MAX_UNFOLDS` to raise it), not rejections: `TorsionCoeff.mulClass_naturality` (887 s before the limit hit) and
`hasLineFormula_tiltTheory` (721 s), both in `Lib.Cohomology.ProjectiveLine`. Lean's kernel accepts them; ours
lazy delta reduction unfolds far more on these two than Lean's does. The next slowest took 75 s.

`riemannHypothesis` (`Main.lean`) depends on 207,754 constants and on the axioms `propext`, `Classical.choice` and
`Quot.sound` only (`OleanChecker.AxiomsOf`, 78 s, 2 GB GC heap). An earlier run that computed the axioms right after the
check, with the decode caches still full and under the same hard limit, ran out of memory; the check now drops its
caches when it returns and `AxiomsOf` trims them as it walks.

