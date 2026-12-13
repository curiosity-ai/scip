# ScipSharp.Lean — compiling Lean in C# (in progress)

The goal ([plan](../../docs/LEAN-ELABORATOR-PLAN.md)) is to elaborate `.lean` files in C#, without a Lean toolchain:
run Lean's own frontend from its compiled IR on a C# implementation of the Lean runtime, with Tenet as the kernel.

| Project | What it is |
|---|---|
| `ScipSharp.Lean.Runtime` | Lean's runtime objects (`Value`, constructor objects, closures, arrays, UTF-8 strings, big naturals, thunks, refs), reference counting (kept exact, so `Array.push` and friends update in place; the GC frees memory), the compacted-region reader for `.olean`/`.ir` files, and the primitives (`lean_*` functions) registered with `[LeanExtern]`. |
| `ScipSharp.Lean.Interpreter` | The IR model (`Lean/Compiler/IR/Basic.lean`), the `.ir` decoder, `IrLibrary` (indexes every declaration of a `lib/lean`, decodes bodies lazily) and `IrInterpreter` (tier 0: tree-walking, tail calls as loops, closed terms cached as persistent objects, `lean_apply_n` semantics, erased arguments dropped for primitives as the C backend does). |

## Status: milestone M1 done

- All of Lean 4.36.0 core decodes: 2,588 modules, 419,741 function bodies, 1,029 extern declarations, in about 11 s.
- Pure `Init` functions run from their IR: `Nat.toDigits`, `List.range`, `List.foldl` with a closure of `Nat.add`,
  `Nat.reprFast` (closed terms, big numbers), `String.intercalate`, `Lean.Name.toString` (with «» escaping), `Name.mkStr`
  whose hash matches Tenet's port of `Name.hash`, and `Array.push` updating in place only when the array is exclusive.
- About 70 primitives (Nat, String, Array, fixed-width integers, hashing, names, panics). A primitive that is missing
  fails when it is called, naming its C symbol.

Next (M2): the rest of the runtime (Int, UInt*/Float, ByteArray, Thunk, ST/IO refs, IO files and processes) and a
single-threaded task manager; then module initialization and `importModules` (M3), and elaborating `def x := 1` (M4).

```bash
export LEAN_SYSROOT=~/.elan/toolchains/leanprover--lean4---v4.36.0   # any 4.35+ toolchain; tests skip without it
dotnet test --project tests/ScipSharp.Lean.Tests
LEAN_IR_FULL=1 dotnet test --project tests/ScipSharp.Lean.Tests     # also decode all of core
```

Reading a toolchain's `.ir`/`.olean` files is reading data, as the Lean indexer does with `.olean`: no Lean executable is
run (the CLAUDE.md "pure native" rule).
