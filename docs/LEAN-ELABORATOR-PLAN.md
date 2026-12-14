# Plan: elaborating Lean 4 source in C# (Lean elaborator + interpreter)

Status: M1–M4 implemented (see `src/Lean/README.md`); M5–M7 open. Written 2026-12-13 against the Lean **4.36.0** toolchain (sources, `lib/lean`)
and the upstream C++ runtime at tag `v4.36.0`; Mathlib numbers are from the GRH project's prebuilt cache, which is on
**4.35.0** (`grh-compact/lean-toolchain`). Every number below was measured on those files; the method is given
next to it so it can be re-run.

Goal: go from `.lean` source to checked declarations (what `lean Foo.lean -o Foo.olean` does: parse,
macro-expand, elaborate, run tactics such as `simp`, `omega`, `aesop` and Mathlib's `ring`/`linarith`/`norm_num`,
send declarations to the kernel) without executing the Lean toolchain.

---

## 1. Recommendation in one paragraph

Do **not** hand-port the elaborator. Build **(B)**: a C# implementation of the Lean runtime (object model + the
`lean_*` primitives) and an executor for Lean's own compiled **λRC IR**, which every module-system build already
writes to disk as `.ir` files (an object graph of `Lean.IR.Decl` in the same compacted format as `.olean`). Then run
Lean's own frontend (`Lean.shellMain` / `Lean.Elab.runFrontend`) on it, and run Mathlib's tactics from Mathlib's
`.ir` files the same way. The kernel calls (`lean_add_decl`, `lean_kernel_*`) are served by **Tenet** through a
bridge, so the trusted kernel is ours. Start with a plain interpreter for correctness; add a per-function IR→CIL
compiler (DynamicMethod) once the frontend runs, because an interpreter alone is too slow for Mathlib (measured
37× slower than native for Lean's own C++ interpreter on a tight loop, §5.1).

---

## 2. What has to be executed: measurements

### 2.1 Size of the Lean code involved (strategy A's porting surface)

`find <dir> -name '*.lean' | xargs cat | wc -l` in `lean-4.36.0-linux/src/lean`:

| Directory | files | lines |
|---|---:|---:|
| `Lean/` total | 1,251 | 288,788 |
| `Lean/Elab` | 322 | 77,465 |
| `Lean/Elab/Tactic` (subset) | 146 | 25,572 |
| `Lean/Meta` | 493 | 103,555 |
| `Lean/Meta/Tactic` (subset, `simp`, `grind`, `omega`, …) | 297 | 58,081 |
| `Lean/Parser` | 17 | 7,986 |
| `Lean/PrettyPrinter` | 13 | 5,106 |
| `Lean/Compiler` (LCNF 21,029 + IR 4,060) | 118 | 27,129 |
| `Lean/Data` | 66 | 13,127 |
| `Lean/Server` | 44 | 13,242 |
| `Init/` | 667 | 216,481 |
| `Std/` | 498 | 198,208 |

And code that elaboration of a Mathlib file executes but which is not in Lean at all (GRH cache, `.lake/packages`):

| | files | lines |
|---|---:|---:|
| `Mathlib/Tactic` | 397 | 81,374 |
| all of `Mathlib` | 8,624 | 2,340,927 |
| `Aesop` | 137 | 17,489 |
| `Batteries` | 194 | 29,576 |

### 2.2 The compiled IR is on disk, for core *and* for Mathlib

`.ir` files are written by `Lean.writeModule` (`Lean/Environment.lean:2244-2258`) for every module-system module,
and completed by the `leanir` tool (`src/lean/LeanIR.lean`, `mkIRData`), via
`saveModuleDataParts (mainModule ++ `ir) #[(X.ir.sig, …), (X.ir, irData)]`. So:

- An `.ir` file is a **compacted region** exactly like `.olean` (header `olean`, format byte `2`, flags byte `1` = GMP
  big nats, version string `4.36.0`; checked on `Init/Prelude.ir`, and `4.35.0` on Mathlib's `Mathlib/Tactic/Ring.ir`).
  It must be read together with its `.ir.sig` part, which it may point into (parts share objects).
- The root object is a `ModuleData` (`Lean/Environment.lean:109`): fields `imports, constNames, constants,
  extraConstNames, entries` + scalar `isModule`. In `.ir`, `constants` is empty and `entries` holds
  `(Lean.IR.declMapExt, Array Decl)`, `(Lean.regularInitAttr, …)` and `(modPkgExt, …)`
  (`exportIREntries`, `Lean/Compiler/IR/CompilerM.lean:121-140`). Decls are sorted by `Name.quickLt` (`sortDecls`, line 76).
- In the *`.olean`* of a module-system module, IR bodies are replaced by `.extern … [.opaque]` stubs
  (`CompilerM.lean:89-111`): **the `.ir` file is the only full source of executable code.**
- The IR data types are `Lean/Compiler/IR/Basic.lean` (558 lines): `IRType`, `Arg`, `LitVal`, `CtorInfo`, `Expr`
  (13 ctors), `FnBody` (13 ctors), `Alt`, `Param`, `DeclInfo`, `Decl.fdecl | Decl.extern`. There is no `mdata`
  FnBody any more.

I wrote a 150-line Python decoder for this format (scratch, not committed; the M1 C# decoder will reproduce the numbers
in a test). Results:

| | Lean 4.36.0 core `lib/lean` | Mathlib+Aesop+Batteries+Qq (4.35.0 cache) |
|---|---:|---:|
| `.ir` files | 2,588 (391 MB) | 8,984 (Mathlib alone 8,643, 238 MB) |
| `fdecl` (function bodies) | **419,741** (Init 37,884; Std 38,685; Lean 315,240; Lake 26,856) | **385,842** (Mathlib 345,585; Aesop 20,908; Batteries 14,130; Qq 2,987) |
| `extern` decls | 1,029 (980 distinct C symbols) | **0** |
| nullary fdecls (CAFs / closed terms) | 187,369 | 175,136 |
| `[builtin_init]` entries (in `.olean`, `Lean.builtinInitAttr`) | 5,199 | 0 |
| `[init]` entries (`Lean.regularInitAttr`) | 6 | 394 |
| `IRType.struct/union` used | 0 | 0 |

IR instruction mix over all core fdecls (counts of nodes):
`vdecl` 2,242,072 · `dec` 970,978 · `inc` 755,974 · `ret` 579,245 · `jmp` 511,617 · `case` 411,027 ·
`jdecl` 248,592 · `set` 100,810 · `sset` 42,709 · `del` 31,753 · `setTag` 11,523 · `uset` 733 · `unreachable` 660;
Expr: `fap` 1,046,838 · `proj` 399,549 · `ctor` 315,789 · `lit` 190,385 (str 58,944) · `isShared` 101,619 ·
`unbox` 51,893 · `pap` 49,218 · `sproj` 30,667 · `ap` 28,006 · `box` 27,979 · `uproj` 129 · **`reset`/`reuse` 0**
(4.36's LCNF pipeline expands reset/reuse into `isShared` + `set`/`setTag`/`del` before the IR is stored).
Mathlib's mix is similar (1,474,034 vdecl, 751,725 fap, 57,350 pap, 43,591 ap).

**Key facts for the design:**
1. Mathlib, Aesop, Batteries and Qq contain **zero** extern declarations: everything they need from the runtime goes
   through core. Implementing core's primitives once is enough for Mathlib.
2. Mathlib's tactics already run *interpreted* in a normal `lake build` (Mathlib is not `precompileModules`); only
   core runs native there. Strategy B makes core interpreted too — that is the performance question (§5.1).

### 2.3 Primitives the frontend needs

Grep of the sources: `@[extern` occurs 639× in Init, 101× in Std, 262× in Lean (953 distinct C names);
`@[implemented_by` 39/2/143; `@[export` 64/0/148 (209 distinct export names). 65 extern names are themselves
implemented by a Lean `@[export]` (forward declarations across modules, e.g. `lean_whnf` → `Meta.whnfImp`).
`lean.h` (3,813 lines) has 599 `static inline` functions and 215 `LEAN_EXPORT` declarations; the C runtime is
`src/runtime` 18,061 lines (object.cpp 3,005; io.cpp 1,671; mpz.cpp 1,113; apply.cpp 797; compact.cpp 688;
process.cpp 593; sharecommon.cpp 478), the C++ kernel 7,556 lines, `src/library` 5,898 lines (incl.
`ir_interpreter.cpp` 1,245 and `instantiate_mvars.cpp` 884).

**Transitive closure over the IR** (call graph from `fap`/`pap` targets; roots = `Lean.Elab.runFrontend` + all 5,199
builtin initializers + all core CAFs, which is what `lean_initialize` + `runFrontend` touch, since builtin parsers,
elaborators and tactics are reached through tables filled by the initializers):

- 237,274 of the 419,741 core fdecls are reachable (from `runFrontend` alone only 7,742: the rest is reached through
  closures registered by initializers).
- **561 extern decls / 539 distinct C symbols** are reachable. 62 of those are Lean `@[export]`s (interpretable,
  just need the export-name → decl mapping), leaving **477 native primitives**:

| Category | # | Notes |
|---|---:|---|
| UInt8/16/32/64, Int8…64, USize/ISize, Bool ops | 198 | trivial, mechanical (can be generated from a table) |
| String / Substring / Slice | 36 | UTF-8 byte semantics, `String.Pos` is a byte offset |
| Array / ByteArray / FloatArray | 33 | must honour in-place update when exclusive |
| Float / Float32 + libm | 23 | `Math`/`MathF` |
| Nat (bignum) | 21 | small = boxed `ulong < 2^63`, big = `BigInteger` |
| Int (bignum) | 14 | |
| Expr/Level/Name C++ helpers + kernel | 32 | `lean_expr_instantiate*`, `abstract*`, `lift/lower_loose_bvars`, `has_loose_bvar`, `expr_mk_data`/`mk_app_data`/`level_mk_data` (hash+flags, must be bit-exact), `expr_eqv/equal/lt/quick_lt`, `find_expr`, `replace_expr`, `instantiate_expr_mvars`/`level_mvars` (884-line C++), `mk_cases_on`, `add_decl`, `elab_add_decl`, `kernel_check`, `get_structural_rec_arg_pos`, … |
| IO: files, handles, env, time, processes | 31 | |
| libuv (`Std.Internal.Async`) | 24 | stub until reached |
| Task / Promise / cancellation | 15 | `IO.Promise.new` panics without a task manager (`object.cpp:1305`) |
| CaDiCaL (`bv_decide`, in-process since 4.36) | 11 | defer; no SAT solver in C# yet |
| compacted regions / dynlib / init / eval | 8 | `lean_compacted_region_read/save`, `lean_run_init`, `lean_run_mod_init_core`, `lean_eval_const`, … |
| ST.Ref / IO.Ref | 5 | |
| Mutex / Condvar | 3 | |
| misc runtime (version, platform, sharecommon, ptr_addr, thunk, dbg, profiling) | 45 | |

Tiny examples (same tool, closure from one root): `Nat.toDigits` reaches 3 fdecls and 5 externs
(`lean_nat_add/dec_eq/div/mod/sub`); `Nat.reprFast` 17 fdecls / 15 externs (adds CAFs and arrays); `String.intercalate`
3 / 1; `List.toString` 8 / 2; `Lean.Name.toString` 61 fdecls / 34 distinct externs (string hashing, UTF-8 iteration,
`lean_panic_fn_borrowed`, `lean_name_eq`, `lean_uint64_mix_hash`).

### 2.4 How the kernel is called from the elaborator

- `Lean/Environment.lean:309` `@[extern "lean_add_decl"] Kernel.Environment.addDeclCore`, line 827
  `@[extern "lean_elab_add_decl"]`, line 3184 `@[extern "lean_kernel_check"]`; plus `lean_kernel_whnf`,
  `lean_kernel_is_def_eq` (`library/elab_environment.cpp:48-62`).
- The C++ kernel does not own the environment: it calls back into Lean through `@[export]`s —
  `lean_environment_find`, `lean_environment_add`, `lean_environment_mark_quot_init`, `lean_environment_quot_init`,
  `lean_kernel_record_unfold`, `lean_kernel_get_diag/set_diag/diag_is_enabled` (`kernel/environment.cpp:20-27`,
  defined at `Lean/Environment.lean:295-353`), and `lean_elab_environment_to_kernel_env` /
  `lean_elab_environment_update_base_after_kernel_add` (`Lean/Environment.lean:730, 2850`).
- Tenet's `Environment` already has the hook needed: `SetResolver(Func<Name, ConstantInfo?>)` and `CreateChild()`
  (`src/Lean/Kernel/ScipSharp.Lean.Kernel/Kernel/Environment.cs`). The bridge sets a resolver that calls the interpreted
  `lean_environment_find` and converts the returned `ConstantInfo` object to Tenet's type (cached per runtime object).

### 2.5 Module initialization (what `lean_initialize` does natively)

`EmitC.emitInitFn` (`Lean/Compiler/LCNF/EmitC.lean:1007`) generates per module: initialize imports, then for each
local decl in order: run `[builtin_init]`/`[init]` IO actions, store results of init-backed opaques, and evaluate
every other nullary decl (`_init_x`) — except closed terms. The interpreter must reproduce this for Init/Std/Lean:
5,199 builtin initializers (order = `builtinInitAttr` entries, which is `preserveOrder := true`, exported because
`filterExport` keeps `!runAfterImport` attributes: `Lean/Compiler/InitAttr.lean:50-80`). CAFs can be evaluated lazily
on first use and cached (that is what `ir_interpreter.cpp` does, `m_constant_cache`). For *imported* user modules,
Lean itself runs `[init]` decls through `lean_run_init` (`InitAttr.lean:44`), which we implement.

---

## 3. Strategy comparison

| | (A) hand-port elaborator to C# | (B) runtime + IR executor running Lean's own frontend |
|---|---|---|
| Code to write | ≥190k lines of Lean (Elab+Meta+Parser) into C#, plus the parts of Init/Std/Lean.Data they use, plus a re-implementation of every Mathlib/Aesop/Batteries tactic (~130k lines) — or an interpreter anyway | ~477 primitives, an IR decoder/executor (≈ the 1,245-line C++ interpreter), ≈3k lines of C++ Expr helpers, a compacted-region reader/writer (Tenet has the reader logic), a task manager, a Tenet bridge. Estimated 25–40k lines of C# |
| Mathlib tactics, `macro`/`elab`/`syntax` defined in user files, `#eval`, `deriving` handlers in libraries | impossible without an interpreter for Lean code: **user-level metaprograms are Lean code** | work by construction: they are IR in `.ir` files (Mathlib: 385,842 fdecls, 0 externs) |
| Fidelity (auto-generated names, instance/simp ordering, error messages — Mathlib proofs depend on all of it) | must be reproduced bit-for-bit by hand; any divergence breaks proofs | identical by construction, modulo primitive bugs (testable one primitive at a time) |
| Version drift (Lean releases monthly) | re-port each release | regenerate nothing; decoder and primitive set are version-gated. 4.35→4.36 changed 66 extern names (e.g. +CaDiCaL FFI, +`lean_byte_array_compare`) and `DeclInfo` gained `maxJp`/`maxVar` (`IR/Basic.lean:350`) |
| Performance | native C# speed | interpreter 10–40× slower than native core; with IR→CIL JIT plausibly 2–5× (§5.1) |
| Trust | C# kernel (Tenet) | same: kernel calls go to Tenet |

Hybrids considered: (B) plus C# *overrides* for hot Lean functions (any IR decl can be shadowed by a registered C#
implementation, just as the C++ interpreter prefers native symbols), and Tenet as the kernel. That is the
recommendation. Porting selected Lean modules by hand is only worth it for profiled hot spots, never as a strategy.

**Does (B) violate the "pure native port" rule?** No toolchain *executable* runs. (B) reads core's `.ir`/`.olean`
files as data — the same footing as the Lean indexer reading `.olean`s with Tenet today. They are needed by any
strategy, because `import Init` needs Init's `.olean`s. To ship without a toolchain later: package core's
`lib/lean` (Apache-2.0) as content, or self-host (run the frontend + `LeanIR.main` on Lean's own sources to
regenerate `.olean`/`.ir`). Toolchain executables are used only in differential tests that skip when absent.

---

## 4. Architecture

### 4.1 Projects (under `src/Lean/`, not packable until M4)

| Project | Contents | References |
|---|---|---|
| `ScipSharp.Lean.Runtime` | object model, RC, primitives (`lean_*`), compacted-region reader (and later writer), IO, task manager | `ScipSharp.Lean.Kernel` (for `LeanHash`, later `Name`) |
| `ScipSharp.Lean.Interpreter` | IR model, `.ir` decoder, IR library/index, executor, extern registry, module initialization, (later) IR→CIL compiler | Runtime |
| `ScipSharp.Lean.Kernel` (M4) | Tenet bridge: runtime `Expr`/`Level`/`Name`/`Declaration`/`ConstantInfo` objects ⇄ Tenet types; `lean_add_decl`, `lean_kernel_*`; C# ports of `instantiate.cpp`, `abstract.cpp`, `replace_fn.cpp`, `for_each_fn.cpp`, `expr.cpp` (data/hash), `instantiate_mvars.cpp`, `expr_lt.cpp`, `cases_on.cpp` operating on runtime objects | Interpreter, Tenet |
| `ScipSharp.Lean.Frontend` (M4) | host: search path, `lean_initialize` equivalent, `shellMain`/`runFrontend` driver, API `LeanCompiler.ElaborateAsync(path)` returning messages + new constants; later a CLI verb | Kernel |
| `tests/ScipSharp.Lean.Tests` | TUnit tests; toolchain-dependent tests skip without `LEAN_SYSROOT` | all of the above |

Per CLAUDE.md, the Lean indexer may later reference `ScipSharp.Lean.Frontend` (like its existing Tenet exception), so
SCIP indexing could use real elaboration info (info trees) instead of the hand-written resolver.

### 4.2 Object model

Lean objects are generic (constructor objects, closures, arrays, …), so the interpreter needs its own model; Tenet's
`Expr` is a kernel AST and cannot be the runtime representation (the elaborator pattern-matches on `Expr` ctor
objects, reads their cached `Expr.Data` scalar, mutates them destructively when unshared). Conversion happens only
at the kernel boundary.

```csharp
// A slot: unboxed scalar (UInt8..UInt64, USize, Float bits, boxed-scalar payload) or an object reference.
readonly struct Value { public readonly LeanObject? Obj; public readonly ulong Bits; }
//  lean_box(n)  ==> Value(Obj: null, Bits: n)   (no allocation; Nat < 2^63, Int small, enum tags)
abstract class LeanObject { public int Rc; /* 0 = persistent, >0 single-threaded, <0 multi-threaded */ }
sealed class CtorObject   : LeanObject { ushort Tag; Value[] Objs; byte[]? Scalars; } // usize words then scalar bytes
sealed class ClosureObject: LeanObject { FunctionRef Fn; ushort Arity; Value[] Fixed; }
sealed class ArrayObject  : LeanObject { Value[] Data; int Size; }
sealed class ByteArrayObject / FloatArrayObject (byte[] / double[] + size)
sealed class StringObject : LeanObject { byte[] Utf8; int ByteSize; int Length; }   // UTF-8: String.Pos is a byte offset
sealed class MpzObject    : LeanObject { BigInteger Value; }                         // big Nat and big Int
sealed class ThunkObject, TaskObject, PromiseObject, RefObject, ExternalObject(object Payload)
```

- `sset x i off y` / `sproj n off x`: C computes `8*i + off` from the start of the fields, with `i` = #object fields
  + #usize fields; in C# the scalar area starts at word `#objs`, so byte index = `8*(i - #objs) + off`.
- `case` on an object uses `lean_obj_tag` (boxed scalar → its value, ctor → tag); on scalar types the value.
- **Reference counts are kept, GC frees memory.** IR's `inc`/`dec`/`isShared`/`del` and the array/string
  primitives' `lean_is_exclusive` checks are what make `Array.push`, `Array.set!`, `String.push` O(1); dropping RC would
  make them copy (quadratic elaboration). So `Rc` is maintained exactly by IR instructions; `dec` to 0 does nothing
  (GC reclaims). The invariant to protect: **RC may over-approximate (only costs copies) but must never
  under-approximate (would corrupt shared data)**. C# primitives follow Lean's ownership convention
  (owned vs `@&` borrowed args) — required exactly for array/string primitives, conservative elsewhere.
- Persistent objects (from `.olean`/`.ir`, CAF results after `lean_mark_persistent`) have `Rc = 0`: inc/dec are no-ops
  and they are never exclusive. Multi-threaded objects (when tasks run on real threads, M7) use `Interlocked`.
- `ptrAddrUnsafe` (`lean_ptr_addr`): a lazily-assigned 64-bit id per object (pointer identity is only used for
  hashing/ordering/fast paths, `ReferenceEquals` for `ptrEq`). `unsafeCast` is the identity (IR is type-erased).
  `lean_sharecommon_*` (478 lines C++) is ported over runtime objects.
- `.olean` objects: materialized lazily from the mmap'd region (address → object cache per region), never mutated.
  Core `.olean` is 347 MB (+33 MB `.server`; `.private` 1,396 MB only for `import all`); Mathlib 1,818 MB `.olean`
  (+3,704 MB `.private`, 105 MB `.server`). Eager materialization is affordable for Init (94 MB) in M3 but not for
  Mathlib, so the lazy view (a `CtorObject` whose fields are decoded on first `proj`) is the M6 design.

### 4.3 IR model and executor

C# records mirror `Lean/Compiler/IR/Basic.lean`: `IRType` (enum for scalars/object/tobject/tagged/irrelevant/void +
`Struct`/`Union` records, unused today), `Arg` (`Var(int)` | `Irrelevant`), `LitVal` (`Num(BigInteger)` | `Str`),
`CtorInfo(Name, Cidx, Size, USize, SSize)`, `IrExpr` (13 cases), `FnBody` (13 cases), `Alt`, `Param(X, Borrow, Ty)`,
`Decl` (`FDecl(Name, Params, Type, Body, MaxVar, MaxJp)` | `ExternDecl(Name, Params, Type, Entries)`).

Decoder (from compacted objects, mirroring the tags in declaration order):
`FnBody`: vdecl 0, jdecl 1, set 2, setTag 3, uset 4, sset 5, inc 6, dec 7, del 8, case 9, ret 10, jmp 11,
unreachable = boxed scalar 12. `Expr`: ctor 0, reset 1, reuse 2, proj 3, uproj 4, sproj 5, fap 6, pap 7, ap 8,
box 9, unbox 10, lit 11, isShared 12. Single-field structures are unboxed by Lean's compiler (`VarId`,
`JoinPointId`, `ExternAttrData` are stored as their field), `Param` stores `x, ty` as objects and `borrow` as a scalar
byte. `DeclInfo` has `sorryDep?, maxJp, maxVar` in 4.36 but only `sorryDep?` in 4.35 (compute frame sizes by a scan
there). Version-gate on the header's version string.

Library: index every `.ir` of the module closure by decl name → (region, address) without decoding bodies;
decode a body on first call (420k core decls, 7M+ nodes: eager decode would cost seconds and GBs).

Executor (tier 0): frames are `Value[maxVar+1]`; join points are pre-resolved to body references so `jmp` assigns the
params and continues in a loop (no recursion); `fap` calls `FDecl` (recursion on the C# stack with an explicit depth
guard and a dedicated big-stack thread, as Tenet does) or an extern delegate; nullary decls are CAFs (evaluate once,
mark persistent, cache); `pap` builds a `ClosureObject`; `ap` implements `lean_apply_n` semantics from
`runtime/apply.cpp` (under-, exact and over-application, closures of externs via their `_boxed` decls); `box`/`unbox`
convert by `IRType`; `isShared` = `Rc != 1`.

Externs: `delegate Value Extern(ReadOnlySpan<Value> args)` registered by C symbol name (taken from the
`ExternDecl`'s `standard`/`inline` entry for backend `all`/`c`) via `[LeanExtern("lean_nat_add")]` on static methods
(reflection or a source generator). An extern whose C name is a Lean `@[export]` resolves to that fdecl (export
names come from `Lean.exportAttr` entries in `.olean`, or the `@[export]` → `extern … standard all s` rewriting in
`CompilerM.lean:105-107`). Missing externs fail **at call time** with the symbol name, so partial coverage is usable.
Any fdecl can be overridden by a C# implementation (hot-path escape hatch, e.g. `Lean.Name.hash`, `importModules`'
finalize loop).

Tier 1 (M5): compile hot `FDecl`s to CIL with `DynamicMethod` (the IR is already first-order, ANF, with explicit RC
and join points = labels: a direct mapping), optionally persisted with `PersistedAssemblyBuilder` keyed by toolchain
hash.

### 4.4 Tasks and threads

`IO.Promise.new` requires a task manager (`object.cpp:1305`), and the frontend creates promises/cancel tokens (14
`IO.Promise.new`/`CancelToken.new` sites in `Language/Lean.lean` + `Elab/Frontend.lean`; 21 Lean files spawn tasks).
Phase 1: a deterministic single-threaded task manager — `Task.spawn` enqueues, `Task.get`/`IO.wait` runs pending
work on the current thread until the task resolves, promise resolution schedules dependents; deadlock (waiting on a
promise with an empty queue) is reported, not hung. Run with `Elab.async := false` (`Lean/CoreM.lean:35`). Phase 2
(M7): real threads, MT reference counts with `Interlocked`.

### 4.5 Kernel bridge

`lean_add_decl(env, maxHeartbeat, maxRecDepth, decl, cancelTk?)`: convert the `Declaration` object to a Tenet
`Declaration` (Names/Levels/Exprs converted with per-object caches; `.olean` objects can use Tenet's own
`OleanModule` decoding), check in a `CreateChild()` of a Tenet environment whose resolver calls the interpreted
`lean_environment_find`, then build the resulting `ConstantInfo` objects (incl. recursors etc. Tenet generated for
inductives) as runtime objects and call `lean_environment_add`. Errors map to `Kernel.Exception` ctor objects. Tenet's
`FVarId` is a `ulong` whereas Lean's is a `Name`, so `lean_kernel_whnf/is_def_eq` with a local context need a
name ↔ id map. Option `-Dtrust`/`addDeclWithoutChecking` paths skip Tenet. Bit-exact ports needed: `Expr.Data`
hash/flags (`lean_expr_mk_data`, stored inside `.olean` Exprs; newly built Exprs must hash identically), `Name.hash`
(`LeanHash.Name`, already verified against 4.36 in Tenet's tests), `String.hash` (MurmurHash64A seed 11).

---

## 5. Risks

### 5.1 Performance

Measured on this machine (loaded by a background build, so ratios only): a Collatz/Array.push loop
(`m = 300000`) took **10,031 ms** under `lean --run` (Lean's C++ IR interpreter, core native) and **270 ms**
compiled with `lean -c` + `leanc -O3`: **37×**. That is a worst case (tight arithmetic); elaboration spends much
of its time in hash maps, allocation and `Expr` traversal, where the gap is smaller, and the C++-implemented
`Expr` primitives stay native C# in (B). Expect a tier-0 C# interpreter to be 10–40× slower than native `lean`
on core-heavy work. Consequences: tier 0 is fine through M4 (Init-only files, seconds); Mathlib files need tier 1
(CIL) plus overrides; start-up (`lean_initialize`: 5,199 builtin inits, parser tables) and `import Mathlib`
(constant-map construction over ~10^6 constants) are the first things to profile and override in C#.

### 5.2 Other risks

| Risk | Mitigation |
|---|---|
| RC under-approximation in a C# primitive → silent corruption of shared data | ownership table per extern from the IR `Param.borrow` flags; debug mode that copies instead of mutating and compares; differential tests |
| Stack depth (deep recursion in Meta, `whnf`) | big-stack execution thread (Tenet already does this), depth guard → Lean "maximum recursion depth" error |
| `Task`/promise semantics, cancellation, heartbeats (`lean_io_get_num_heartbeats` / `maxHeartbeats`) | deterministic scheduler first; heartbeats counted on allocation in the runtime like C |
| C FFI: CaDiCaL (11 externs, `bv_decide`), libuv (24), process spawn, dynlib plugins, LLVM | stub with clear "unsupported primitive" errors; `bv_decide` out of scope until a C# SAT solver exists (note: 4.35 spawned a `cadical` process instead) |
| Version skew: Mathlib cache is 4.35.0, toolchain here 4.36.0 | load the core `.ir`/`.olean` of the *same* version as the project (`lean-toolchain`); version-gated decoder; extern registry tolerant of missing symbols |
| Memory: 2 GB+ of mapped Mathlib data plus managed objects | lazy views over mmap; persistent objects never copied |
| Fidelity of `Float` printing, `String` UTF-8 edge cases, `Nat` bit ops on negatives/bigs | port the exact algorithms from `lean.h`/`object.cpp`; differential property tests |
| Writing `.olean` (needed to compile *libraries*, not single files) | port `compact.cpp` (688 lines) in M6; validate with Tenet and by importing the output with real `lean` in a test |

---

## 6. Roadmap

Effort is rough agent/person time for one developer.

### M1 — decode `.ir` and interpret pure Init functions (next; ~3–5 days)

Deliverable: `ScipSharp.Lean.Runtime` + `ScipSharp.Lean.Interpreter` + `tests/ScipSharp.Lean.Tests`; decode all
core `.ir` files and run pure functions from Init via the IR with ~40 externs.

Files to create:

```
src/Lean/ScipSharp.Lean.Runtime/ScipSharp.Lean.Runtime.csproj      (AllowUnsafeBlocks, IsPackable=false, refs ScipSharp.Lean.Kernel)
src/Lean/ScipSharp.Lean.Runtime/Value.cs                            Value struct, Box/Unbox, IsScalar
src/Lean/ScipSharp.Lean.Runtime/Objects.cs                          LeanObject, CtorObject, ClosureObject, ArrayObject,
                                                                    StringObject (UTF-8), MpzObject, ThunkObject, RefObject
src/Lean/ScipSharp.Lean.Runtime/Rc.cs                               Inc/Dec/IsExclusive/MarkPersistent
src/Lean/ScipSharp.Lean.Runtime/Compacted/CompactedRegion.cs        mmap a list of parts (.ir.sig, .ir) / (.olean, .server, .private);
                                                                    header v1–v4 as in Tenet's Region; raw accessors (Tag, NumObjs,
                                                                    Field, ScalarU8/U32/U64, Array, String, Nat incl. GMP limbs)
src/Lean/ScipSharp.Lean.Runtime/Primitives/NatPrims.cs              lean_nat_add/sub/mul/div/mod/pow/dec_eq/dec_lt/dec_le,
                                                                    lean_usize_of_nat
src/Lean/ScipSharp.Lean.Runtime/Primitives/StringPrims.cs           lean_string_append/push/mk/of_usize/utf8_byte_size/
                                                                    utf8_get_fast/utf8_next/utf8_next_fast/get_byte_fast/
                                                                    is_valid_pos/memcmp/contains/dec_eq/hash
src/Lean/ScipSharp.Lean.Runtime/Primitives/ArrayPrims.cs            lean_array_mk/get_size/fget_borrowed/push/fset
src/Lean/ScipSharp.Lean.Runtime/Primitives/MiscPrims.cs             lean_uint8/uint32 dec_eq/dec_le, lean_uint64_mix_hash,
                                                                    lean_name_eq, lean_system_platform_nbits, lean_panic_fn_borrowed
src/Lean/ScipSharp.Lean.Interpreter/ScipSharp.Lean.Interpreter.csproj
src/Lean/ScipSharp.Lean.Interpreter/IR/IrTypes.cs                   IRType, Arg, LitVal, CtorInfo, IrExpr, FnBody, Alt, Param, Decl
src/Lean/ScipSharp.Lean.Interpreter/IR/IrDecoder.cs                 compacted objects → IR records (4.35 + 4.36 DeclInfo)
src/Lean/ScipSharp.Lean.Interpreter/IR/IrLibrary.cs                 index a lib/lean dir: decl name → (region, addr); lazy decode
src/Lean/ScipSharp.Lean.Interpreter/IR/IrPrinter.cs                 Lean.IR.Format-compatible text (for debugging and tests)
src/Lean/ScipSharp.Lean.Interpreter/Externs.cs                      [LeanExtern] attribute, registry by C name
src/Lean/ScipSharp.Lean.Interpreter/Interpreter.cs                  executor (all FnBody/Expr cases except uset/uproj optional), CAF cache
src/Lean/ScipSharp.Lean.Interpreter/Apply.cs                        lean_apply_n semantics for ap/pap
src/Lean/ScipSharp.Lean.Interpreter/Marshal.cs                      C# ⇄ runtime helpers: Nat, String, List, Name (with hash) for tests
tests/ScipSharp.Lean.Tests/ScipSharp.Lean.Tests.csproj              TUnit
tests/ScipSharp.Lean.Tests/LeanToolchain.cs                         locate lib/lean from LEAN_SYSROOT (same variable as the Lean indexer tests); skip otherwise
tests/ScipSharp.Lean.Tests/IrDecoderTests.cs
tests/ScipSharp.Lean.Tests/InterpreterTests.cs
```

Add the three projects to `ScipSharp.slnx` (not to `ScipSharp.Packages.slnx`).

Tests (all skip when `LEAN_SYSROOT` is unset or not 4.36.0):
1. `Init/Prelude.ir` decodes to **1,165 fdecls + 67 extern decls**; all of `lib/lean` decodes without exception to
   **419,741 fdecls / 1,029 extern decls** (numbers from §2.2 — the C# decoder must agree with the Python one);
   instruction-mix totals match §2.2.
2. Interpret, with expected values written down from Lean semantics:
   - `Nat.toDigits 10 12345` → `['1','2','3','4','5']` (3 fdecls, 5 externs)
   - `List.range 10` → `[0..9]`; `List.foldl` with a `pap` of `Nat.add` over it → 45 (exercises `pap`/`ap`)
   - `Nat.reprFast 7`, `Nat.reprFast 300`, `Nat.reprFast (2^70)` → `"7"`, `"300"`, `"1180591620717411303424"`
     (CAFs `_closed_*`, `reprArray`, `USize.repr`, big-Nat path)
   - `String.intercalate ", " ["a","b","c"]` → `"a, b, c"`; `String.join`
   - `Lean.Name.toString` of `` `Lean.Elab.Frontend `` → `"Lean.Elab.Frontend"`, and of a name needing «» escaping
   - `Lean.Name.hash` interpreted equals Tenet's `LeanHash.Name` (cross-check of `lean_string_hash`/`mix_hash`)
   - destructive update: interpreting a loop of `Array.push` on an exclusive array does not copy (assert identity of
     the underlying `Value[]` grows in place), and on a shared one does copy
3. Optional differential test: run `lean --run` on a 10-line script printing the same expressions and compare
   (skips without the `lean` binary).

### M2 — runtime breadth and IO (~2–3 weeks)

All pure primitives of §2.3 (fixed-width ints generated from a table; Int; Float + exact `Float.toString`; full
String/Substring/Slice; ByteArray/FloatArray; Thunk; ST/IO refs; sharecommon), complete `apply` semantics, IO
basics (stdout/stderr handles, files, `monoMsNow`, env vars, `IO.Process.exit`), `panic`, `dbg_trace`, deterministic
task manager. Test: run `Std.HashMap`/`Std.TreeMap` workloads, `Lean.Json.parse`/`compress` round trips,
`String.splitOn`, `Nat.gcd`, `Float` printing; differential property tests against `lean --run` on random inputs.
Milestone check: the 237,274-decl / 539-extern closure has no missing primitive except libuv/CaDiCaL/LLVM/dynlib.

### M3 — module initialization, `.olean` import, parser (~3–5 weeks)

Run `lean_initialize` for Init/Std/Lean in C# (imports first, then each module's builtin initializers in
`builtinInitAttr` order; CAFs lazy; `IO.initializing` true). Materialize `.olean` regions as runtime objects
(`lean_compacted_region_read`). Tests: (a) `Lean.Parser.parseHeader` + `parseCommand` over a small file, Syntax
printed with `Syntax.reprint` equals the input; (b) `importModules #[`Init]` yields an `Environment` whose constant
count equals Tenet's count for the same `.olean`s; (c) start-up time recorded.

### M4 — elaborate `def x := 1` (~4–6 weeks)

`ScipSharp.Lean.Kernel` (Expr helpers ≈2.9k lines of C++ ported: instantiate 250, abstract 73, replace_fn 155,
for_each_fn 225, expr.cpp data part, level data, instantiate_mvars 884, expr_lt 82, cases_on 188; Tenet bridge for
`lean_add_decl`/`lean_elab_add_decl`/`lean_kernel_*`) and `ScipSharp.Lean.Frontend` (call
`Lean.Elab.runFrontend` with `Elab.async=false`, collect messages and new constants). Tests: elaborate a set of
Init-only files (definitions, structures, inductives, `theorem … := by simp`, `omega`, `decide`, `deriving Repr`,
`#eval`), compare messages with `lean` output and constants with the `.olean` real `lean` writes (structural
comparison through Tenet's decoder), skipping without the toolchain.

### M5 — performance tier (~4–8 weeks)

Profile; C# overrides for hot Lean functions (startup, `importModules` finalize, `Name`/`Expr` hashing, `PersistentHashMap`
hot paths if needed); IR→CIL compilation per hot function (DynamicMethod), optionally persisted. Target: Init/Std-only
files within 5× of native `lean`.

Status: tier 1 done (`src/Lean/ScipSharp.Lean.Interpreter/Compiler`). Functions are compiled after 500 calls to
`DynamicMethod`s with typed entries, stub delegates swapped on compilation, intrinsics for hot primitives. The
`tests/elab` batch without `import Lean` runs in 4.4× `lean`'s total time (interpreted: 12×), all outputs identical.
Next: inline constructor fields, compiling session code, import speed.

### M6 — Mathlib (~8+ weeks)

Use the 4.35.0 core `.ir`/`.olean` to match the GRH cache. Lazy `.olean` views; `import Mathlib` (8,643 modules);
regular `[init]` of 394 Mathlib/Aesop/Batteries decls via `lean_run_init`; `lean_eval_const` serves tactics from
Mathlib's `.ir`. Port `compact.cpp` to write `.olean`/`.ir`. Tests: re-elaborate selected Mathlib and GRH files and
compare constants (Tenet) and messages against the `lake build` artefacts.

### M7 — threads and polish

Real task manager + MT RC; `bv_decide` (C# SAT solver) if wanted; CLI verb in `scip` (e.g. `scip lean compile`);
optionally self-hosting core `.olean`/`.ir` regeneration.

---

## 7. Testing against the real toolchain

- **Gate**: `LEAN_SYSROOT` (already used by `tests/ScipSharp.Indexer.Lean.Tests`) points at a toolchain root;
  tests check `lib/lean/Init/Prelude.ir` exists and the header version matches what the test expects, and
  `Skip.Test(...)` otherwise. A second variable (e.g. `LEAN_PROJECT_ROOT`) for Mathlib-scale tests (M6), like
  `LEAN_KERNEL_PROJECT_OLEANS`.
- **Static agreement** (no `lean` execution): decoder counts vs. the numbers in this document; `IrPrinter` output vs.
  `lean`'s `set_option trace.compiler.ir.result true` for a few declarations (when the binary is present).
- **Primitive differential tests**: for each extern, generate inputs (edge cases: `2^63-1`, `2^64`, negative Ints,
  invalid UTF-8 positions, empty arrays), evaluate through the interpreter and through a generated `lean --run` script
  printing the same results; compare text. One `lean` process per batch, run only when the binary exists.
- **Elaboration differential tests** (M4+): elaborate a corpus file with ScipSharp and with `lean -o`; compare
  (1) message list (severity, position, text), (2) constant names, types and values decoded by Tenet from both
  outputs, (3) that Tenet accepts every produced declaration (it is also the kernel, so add an independent replay of
  the produced `.olean` with `OleanChecker`).
- **Performance tracking**: record wall time vs. `lean` for the corpus in the test log (not asserted).

---

## 8. Facts not established

- Real elaboration slowdown of an interpreted core (only a 37× tight-loop ratio for Lean's C++ interpreter was
  measured; running `lean` on heavy files was off-limits during this survey).
- Whether the frontend's promise/task graph completes under a single-threaded deterministic scheduler without
  re-entrancy problems (the runtime's own `!g_task_manager` mode panics on `IO.Promise.new`).
- Exact per-module order of builtin initializers vs. CAF evaluation that native code uses, and whether any builtin
  initializer depends on a CAF having *eagerly* run (native init evaluates CAFs eagerly, in decl order).
- How many of the 62 reachable `@[export]`-backed externs and 477 primitives are hit by elaborating an ordinary file
  (the closure is an over-approximation; dynamic coverage comes in M3/M4).
- `.ir` details for 4.35 beyond `DeclInfo` (only `IR/Basic.lean` was diffed; the Python decoder ran on the 4.35
  Mathlib files with the 4.36 tag layout without errors).
