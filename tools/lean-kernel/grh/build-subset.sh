#!/usr/bin/env bash
# Builds a subset of the Lean proof of the (generalized) Riemann hypothesis, compact edition
# (lsernau/grh-lean, grh-compact), for checking with ScipSharp.Lean.Kernel. The whole proof needs one to two hours on
# 12 cores and 24 GB of memory to compile, and its Comparator replay was run with 64 GB and more; this
# subset compiles in minutes on a laptop and still exercises the real thing: every GRH module imports all
# of Mathlib, so checking one with its imports re-checks Mathlib's 10,976 modules as well.
#
#   tools/lean-kernel/grh/build-subset.sh [work-dir]
#
# Needs git, curl and elan or a Lean v4.35.0 toolchain on PATH (`lean-toolchain` pins it). Prints the
# environment variables for `OleanProjectTests`.
set -euo pipefail
work=${1:-$PWD/grh-work}
commit=72fead102f663d5c7a407964a13dc0cf9d977207   # lsernau/grh-lean main, December 2026
modules=(
  Statements                                   # RH and GRH stated in Mathlib's terms (imports only Mathlib)
  Lib.General.LinearAlgebra.Base                # the settings every other file imports (imports only Mathlib)
  Lib.General.Analysis.ZpowSum
  Lib.General.Analysis.OstrowskiTaussky
  Lib.General.Groups.ValuationPair
  Lib.General.LinearAlgebra.PartialDerivComm
  Lib.General.LinearAlgebra.SubmersionZero
  Lib.General.Algebra.AdicRingHomExt
  Lib.General.Geometry.ReducedClosure
  Lib.Cohomology.Etale.Defs
  Lib.ClassField.Places.GaloisDefs
  Lib.ClassField.GaloisCohomology.ContinuousCocycles
  Lib.Adelic.Adeles.CoprimeValuation
)

mkdir -p "$work"
if [ ! -d "$work/grh-lean" ]; then
  git clone --quiet https://github.com/lsernau/grh-lean "$work/grh-lean"
fi
git -C "$work/grh-lean" checkout --quiet "$commit"
cd "$work/grh-lean/grh-compact"
lake exe cache get                 # Mathlib's prebuilt .olean files (about 7 GB with its dependencies)
lake build "${modules[@]}"         # one Lean process per file; each loads Mathlib, so allow ~4 GB per job

lib=$PWD/.lake/build/lib/lean
echo
echo "export LEAN_KERNEL_PROJECT_OLEANS=$(printf "$lib/%s.olean:" "${modules[@]//.//}" | sed 's/:$//')"
echo "export LEAN_SYSROOT=$(lean --print-prefix)"
