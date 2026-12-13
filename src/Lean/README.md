# ScipSharp.Lean — compiling Lean in C# (in progress)

The goal ([plan](../../docs/LEAN-ELABORATOR-PLAN.md)) is to elaborate `.lean` files in C#, without a Lean toolchain:
run Lean's own frontend from its compiled IR on a C# implementation of the Lean runtime, with Tenet as the kernel.

| Project | What it is |
|---|---|
| `ScipSharp.Lean.Runtime` | Lean's runtime objects (`Value`, constructor objects, closures, arrays, UTF-8 strings, big naturals, thunks, refs), reference counting (kept exact, so `Array.push` and friends update in place; the GC frees memory), the compacted-region reader for `.olean`/`.ir` files, and the primitives (`lean_*` functions) registered with `[LeanExtern]`. |
| `ScipSharp.Lean.Interpreter` | The IR model (`Lean/Compiler/IR/Basic.lean`), the `.ir` decoder, `IrLibrary` (indexes every declaration of a `lib/lean`, decodes bodies lazily) and `IrInterpreter` (tier 0: tree-walking, tail calls as loops, closed terms cached as persistent objects, `lean_apply_n` semantics, erased arguments dropped for primitives as the C backend does). |

## Status: milestones M1, M2 and M3 done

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

- M3: Lean's frontend comes up. `ModuleInitializer` runs every builtin initializer of core as `lean_initialize` does
  (2,419 modules in import order, 5,173 `[builtin_init]`/`[init]` entries, about 5 s); `.olean` files are read by
  `lean_compacted_region_read` into persistent runtime objects; `importModules #[`Init]` (with environment extensions:
  notations, attributes, parser tables) builds an environment with exactly the 66,150 distinct constants Tenet reads
  from the same files (about 30 s, 2 GB); `Lean.Parser.testParseModule` parses a file that `Syntax.reprint` prints back
  byte for byte. `LeanSession` packages this (`Start`, `ImportModules`, `ParseModule`, `ParseCategory`, `Reprint`).
  Needed on the way: `lean_eval_const`, `lean_run_init`, the first C++ `Expr` helpers (`mkAppData`, checked against every
  application in core's `.olean` files; `Expr.eqv`/`equal`; `Level` data and equality) and the shell's build constants.
- Errors carry the Lean call stack (`IrInterpreter.LeanStackOf(exception)`).

Next (M4): the rest of the `Expr` helpers (instantiate, abstract, loose bound variables, `instantiateMVars`), the
Tenet kernel bridge (`lean_add_decl`), then elaborating `def x := 1`.

```bash
export LEAN_SYSROOT=~/.elan/toolchains/leanprover--lean4---v4.36.0   # any 4.35+ toolchain; tests skip without it
dotnet test --project tests/ScipSharp.Lean.Tests
LEAN_IR_FULL=1 dotnet test --project tests/ScipSharp.Lean.Tests     # also decode all of core and check primitive coverage
```

Reading a toolchain's `.ir`/`.olean` files is reading data, as the Lean indexer does with `.olean`: no Lean executable is
run (the CLAUDE.md "pure native" rule).
