# `.olean` fixtures

`proj/.lake/packages/dep` is laid out the way Lake installs a git dependency. Its `.olean` files were compiled from the
sources next to them (`Dep.lean`, `Dep/Basic.lean`) by Lean 4.36.0 (`lake build`). The indexer skips `.lake/`, so those
sources are not indexed; only the `.olean` files are read. `Init` is deliberately absent: the tests run without a Lean
toolchain, so names from the core library stay unresolved here.

`pathdep` requires the same package as a Lake *path* dependency, found through its `lake-manifest.json`.

Rebuild after changing the sources: `cd proj/.lake/packages/dep && lake build`, then copy
`.lake/build/lib/lean/{Dep.olean,Dep/Basic.olean}` back (with a matching `lean-toolchain`).
