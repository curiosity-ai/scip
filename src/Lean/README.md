# ScipSharp.Lean — compiling Lean in C# (in progress)

The goal ([plan](../../docs/LEAN-ELABORATOR-PLAN.md)) is to elaborate `.lean` files in C#, without a Lean toolchain:
run Lean's own frontend from its compiled IR on a C# implementation of the Lean runtime, with Tenet as the kernel.

| Project | What it is |
|---|---|
| `ScipSharp.Lean.Runtime` | Lean's runtime objects (`Value`, constructor objects, closures, arrays, UTF-8 strings, big naturals, thunks, refs), reference counting (kept exact, so `Array.push` and friends update in place; the GC frees memory), the compacted-region reader for `.olean`/`.ir` files, and the primitives (`lean_*` functions) registered with `[LeanExtern]`. |
| `ScipSharp.Lean.Interpreter` | The IR model (`Lean/Compiler/IR/Basic.lean`), the `.ir` decoder, `IrLibrary` (indexes every declaration of a `lib/lean`, decodes bodies lazily) and `IrInterpreter` (tier 0: tree-walking, tail calls as loops, closed terms cached as persistent objects, `lean_apply_n` semantics, erased arguments dropped for primitives as the C backend does). |

## Status: milestones M1 and M2 done

- All of Lean 4.36.0 core decodes: 2,588 modules, 419,741 function bodies, 1,029 extern declarations, in about 11 s.
- M1: pure `Init` functions run from their IR (`Nat.toDigits`, `Nat.reprFast`, `String.intercalate`,
  `Lean.Name.toString`, `Array.push` updating in place only when exclusive, …).
- M2: the runtime's breadth. Of core's 980 distinct extern symbols, 701 run: C# primitives for Nat/Int (big numbers),
  every fixed-width integer type (from a table), Float/Float32 with libm and Lean's exact `Float.toString`,
  String/Substring/Slice, Array/ByteArray/FloatArray, thunks, ST/IO refs, a deterministic single-threaded task manager
  with promises, mutexes and condition variables (on that scheduler), IO (std streams built by `IO.FS.Stream.ofHandle`
  as the C runtime does, files, directories, metadata, environment, time, random bytes, heartbeats), platform and
  version constants, `ShareCommon`; plus the 62 externs that Lean implements itself with `@[export]` (`lean_whnf` is
  `Lean.Meta.whnfImp`), found from each module's `.olean` (`IrLibrary.ExportTarget`). Real library code runs:
  `Std.HashMap`, `Lean.Json.parse`/`compress`, `String.splitOn`, `IO.println`, `IO.FS.writeFile`/`readFile`/`lines`,
  `readDir`, `removeDirAll`.
- Not implemented: 207 symbols that stay out of scope (libuv, CaDiCaL, LLVM), and 72 for later milestones: the
  Expr/Level helpers and kernel bridge (M4), compacted regions and module initialization (M3), process spawning,
  `Std.Time`. `PrimitiveCoverageTests` (opt-in, all of core) fails on any other gap.
- Host settings (`Host`): stdout/stderr/stdin writers, `AppPath` (what `IO.appPath` answers, from which the frontend
  finds `lib/lean`), heartbeats, the Lean version. One interpreter is installed at a time.

Next (M3): module initialization and `importModules`, then elaborating `def x := 1` (M4).

```bash
export LEAN_SYSROOT=~/.elan/toolchains/leanprover--lean4---v4.36.0   # any 4.35+ toolchain; tests skip without it
dotnet test --project tests/ScipSharp.Lean.Tests
LEAN_IR_FULL=1 dotnet test --project tests/ScipSharp.Lean.Tests     # also decode all of core and check primitive coverage
```

Reading a toolchain's `.ir`/`.olean` files is reading data, as the Lean indexer does with `.olean`: no Lean executable is
run (the CLAUDE.md "pure native" rule).
