# ScipSharp.Lean — compiling Lean in C# (in progress)

The goal ([plan](../../docs/LEAN-ELABORATOR-PLAN.md)) is to elaborate `.lean` files in C#, without a Lean toolchain:
run Lean's own frontend from its compiled IR on a C# implementation of the Lean runtime, with Tenet as the kernel.

| Project | What it is |
|---|---|
| `ScipSharp.Lean.Runtime` | Lean's runtime objects (`Value`, constructor objects, closures, arrays, UTF-8 strings, big naturals, thunks, refs), reference counting (kept exact, so `Array.push` and friends update in place; the GC frees memory), the compacted-region reader for `.olean`/`.ir` files, and the primitives (`lean_*` functions) registered with `[LeanExtern]`. |
| `ScipSharp.Lean.Interpreter` | The IR model (`Lean/Compiler/IR/Basic.lean`), the `.ir` decoder, `IrLibrary` (indexes every declaration of a `lib/lean`, decodes bodies lazily) and `IrInterpreter` (tier 0: tree-walking, tail calls as loops, closed terms cached as persistent objects, `lean_apply_n` semantics, erased arguments dropped for primitives as the C backend does) with tier 1, `Compiler/` (hot functions compiled to CIL). |

## Status: milestones M1–M4 done, M5 (compiler) tier 1 done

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
- Not implemented (after M4: 756 of the 980 symbols run): 213 that stay out of scope (libuv, CaDiCaL, LLVM), and 11
  for later: writing `.olean` (`lean_compacted_region_save`), `lean_eval_main`, process spawning, `Std.Time`. `PrimitiveCoverageTests` (opt-in, all of core) fails on any other gap.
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

- M4: whole files elaborate. `LeanSession.RunFrontend(source, fileName)` runs `Lean.Elab.runFrontend` as
  `lean file.lean` does (header, imports, every command, `Elab.async` on, messages printed by Lean's own reporter) and
  returns what `lean` would print plus the final environment; `ElaborateFile` and `Elaborate` give messages and
  environment without the printing. Behind it:
  - the C++ `Expr` helpers ported to C# (`Exprs` factory with cached data, `instantiate*`, `abstract*`, loose bound
    variables, `replace`/`find`, `Expr.lt`, `instantiateMVars` with delayed assignments);
  - the kernel bridge (`Kernel/KernelBridge.cs`): `lean_add_decl`, `lean_elab_add_decl`, `lean_kernel_whnf`/`is_def_eq`/
    `check` are answered by **Tenet**, converting terms between runtime objects and Tenet's; `casesOn` is built by a
    C# port of `mkCasesOn` (`Kernel/CasesOn.cs`);
  - IR for declarations compiled during the session (`Lean.IR.findEnvDecl`), so `#eval` runs what the file defines;
  - green-thread tasks: Lean's tasks and promises run on their own threads, one at a time, handing over at waits;
    promises nothing references are dropped (Lean frees them; the GC finds them) so waiting snapshots resolve;
  - per-thread std streams (`IO.setStdout` captures in one task don't leak into others), as the C runtime keeps them;
  - reference counts that match Lean's, including freeing a dead object's fields: arrays and hash maps update in
    place, which made importing `Init` 2× and tactic-heavy files up to 9× faster;
  - lazy `.olean` data: every constant's type, definition bodies, theorem proofs and environment extension entries with
    two or more object fields (the compiler's per-module declaration tables, declaration ranges, the specialization
    cache) stay in the mapped file until first read (`DeferredObject`); names are shared process-wide, as each file
    repeats its own copy of every prefix. `import Lean` materializes 4.6M objects instead of 11.9M (first versions: 8 GB
    of heap and 52 s; now about 2.9 GB and 10 s once a session is started, about 4.5 s of it reading files), and a
    second import in the same process reuses everything (0.1 s);
  - kernel errors returned as Lean's `Kernel.Exception` constructors, so Lean prints them itself;
  - imports from a user's packages (`LeanSession.Start(sysroot, searchPath)` / `SetSearchPath`, as `LEAN_PATH`): their
    macros, elaborators and `initialize` run from the IR their `.olean` files carry;
  - child processes (`IO.Process`), clocks (`Std.Time`), file locks with `flock` semantics, `Std.Net` addresses.
- Checked against the real `lean` 4.36.0: the output of 585 `tests/elab` files is byte-identical
  (`FilesElaborateAsLeanDoes`, opt-in with `LEAN_DIFF_DIR`); see "Differential results" below.

### Differential results

Two random samples of Lean 4.36's `tests/elab`, minus files needing what is out of scope (`bv_decide` needs the CaDiCaL
SAT solver; `Std.Internal.UV`/`IO.sleep`-based async needs libuv), and for the second batch minus files whose `lean`
output differs between two runs. Each batch runs one file after another in one `LeanSession` (as a language server
would, which also exercises isolation between files); output is compared byte for byte with `lean file.lean`:

| Batch | Files | identical | differ | crash | `lean` total / median / p90 / slowest | `RunFrontend` total / median / p90 / slowest |
|---|---|---|---|---|---|---|
| 1 (no `import Lean`) | 285 | **285** | 0 | 0 | 82 s / 0.23 s / 0.42 s / 4.3 s | 990 s / 1.2 s / 7.7 s / 187 s (`cbv_annotations3`) |
| 2 (69 files `import Lean`) | 300 | **300** | 0 | 0 | 151 s / 0.26 s / 0.82 s / 12 s | 2,684 s / 1.9 s / 17 s / 340 s (`grind_lint_std_treemap`) |

Times include importing (`Init` about 10 s, `Lean` about 27 s, each once per session; batch 2's times were taken
alongside other work). Tactic-heavy files (`cbv`, `grind`) are the slowest, 30–50× native; the interpreter is a
tree-walker; compiled code (below) brings the totals down 2.7× and 3.4×.

### Compiler (M5, tier 1)

Hot functions are compiled from IR to CIL (`Compiler/IrCompiler.cs`, `DynamicMethod`), so the tree-walker only runs
cold code:
- a function is compiled after `CompileThreshold` calls or loop iterations (default 500; `SCIP_LEAN_JIT_THRESHOLD`,
  `SCIP_LEAN_JIT=0` keeps everything interpreted, as do `SCIP_PROFILE` and `SCIP_DEBUG_FRAMES`); code compiled during the
  session (`#eval`, macros) and functions replaced by C# overrides stay interpreted;
- compiled code has typed entries (`LeanFn1`…`LeanFn16`, one `Value` parameter each) and calls other functions through a
  per-function `FuncStub` whose delegate interprets until its target is compiled, then is swapped for the compiled one;
- self tail calls are loops; join points are labels; `case` is a branch chain on the tag;
- primitives are called with their arguments on the stack (`Arity.CallN`, an inline buffer, no array), and the hottest
  ones (`Nat`/fixed-width arithmetic and comparisons, `Array` size/get, `mixHash`, `ptrAddr`) are C# methods the JIT can
  inline (`Compiler/Intrinsics.cs`);
- closure application with up to four arguments gathers them on the stack (`IrInterpreter.Apply1`…`Apply4`), and a
  closure over a compiled function enters it through its typed entry;
- call sites cache what they resolved, invalidated when an override or a session constant changes it.

Each compiled node does exactly what the interpreter does for it (`Compiler/CompiledOps.cs`), so the differential
results are unchanged (`CompiledCodeElaboratesAsLeanPrintsIt` compiles everything from the first call).

| Batch | `lean` total | interpreted total / median / p90 / slowest | compiled total / median / p90 / slowest |
|---|---|---|---|
| 1 | 82 s | 990 s / 1.2 s / 7.7 s / 187 s | **364 s / 0.60 s / 2.8 s / 44 s** (285/285 identical) |
| 2 | 151 s | 2,684 s / 1.9 s / 17 s / 340 s | **785 s / 0.80 s / 4.9 s / 76 s** (300/300 identical) |

Both batches ran with the server GC; times include importing once per session.

A `cbv` file in steady state (after warm-up in the same session) went from 13.2 s interpreted to 4.6 s compiled, with
99% of calls compiled. It allocates about 850 MB per run (58% `Value[]`: constructor fields, interpreted frames of
cold functions, primitives' results); with the workstation GC that costs about 0.8 s of pauses per run, with the server
GC about 0.2 s, so hosts should set `<ServerGarbageCollection>true</ServerGarbageCollection>` (or `DOTNET_gcServer=1`).

### Mathlib (M6, first steps)

With Lean 4.35.0 (the toolchain Mathlib's prebuilt cache is built with) and Mathlib's build directories on the search
path (`LeanSession.Start(sysroot, searchPath)`), files importing parts of Mathlib elaborate exactly as `lean` prints
them (`ProjectFilesElaborateAsLeanDoes`, opt-in with `LEAN_PROJECT_DIFF_DIR` and `LEAN_PROJECT_PATH`):

| File imports | Uses | `lean` 4.35 | `RunFrontend` (first version) | `RunFrontend` now | heap |
|---|---|---|---|---|---|
| `Mathlib.Logic.Function.Basic` | `#check`, a term proof, `simp`, `#print axioms` | 5.2 s | 8.1 s | 5.9 s | 1.3 GB |
| `Mathlib.Data.Nat.Basic` | `simp`, `omega` | 1.0 s | 3.2 s | 2.8 s | 1.3 GB |
| `Mathlib.Data.Real.Basic` + `Linarith`, `Ring`, `NormNum`, `Positivity` | each tactic once | 4.5 s | 16.7 s | 6.8 s | 2.5 GB |

(Run one after another in one session, after a 3.7 s start.) The one difference between 4.35 and 4.36 the kernel bridge
met so far is a signature (`updateBaseAfterKernelAdd` takes the declaration in 4.35).

`import Mathlib` as a whole (8,643 modules) works too, and so do files of the Riemann-hypothesis proof
(`lsernau/grh-lean`, built with `tools/tenet/grh/build-subset.sh`; the lakefile's options prepended as `set_option`s),
each printing what `lean` 4.35 prints, with Tenet as the kernel for every declaration:

| File | `lean` 4.35 (files cached) | `RunFrontend` (first version) | `RunFrontend` now | heap after |
|---|---|---|---|---|
| `import Mathlib` + `linarith` (first file) | 4.4–6 s (63 s cold) | 88 s | 23 s | 4.8 GB |
| GRH `Statements.lean` (the theorems stated in Mathlib's terms) | 11 s | 42 s | 27 s | 4.8 GB |
| GRH `Lib/General/Algebra/DisjointUnions.lean` (Ext groups, category theory), after the above | 7.2 s | 36 s | 27 s (10 s warm) | 6.2 GB |
| GRH `Lib/General/Algebra/FaithfulChar.lean` (Witt vectors, Teichmüller lift), after the above | 12 s | 51 s | 38 s | 7.4 GB |

`DOTNET_GCHeapHardLimit` caps the heap (12 GB here). Importing Mathlib materializes 14M objects; most of what remains of
its cost is garbage collection of that long-lived graph (marking and promoting it), see "Performance work" below.

### Performance work

What made the difference, measured with `perf` (`DOTNET_PerfMapEnabled=1`, `DOTNET_EnableWriteXorExecute=0`, and
`libcoreclr` symbols from `dotnet-symbol`) and Memory.Introspect's allocation reports:
- imports: names interned across modules, constant types and two-field extension entries deferred, the reader's
  tables freed after use, imported modules read ahead on the other cores (`ImportPrefetch`), `Init` read while a session
  starts, no exception per missing path in the module search;
- one .NET object per constructor (`CtorObject` keeps up to 3 fields and 16 scalar bytes inline; `Objs`/`Scalars` are
  spans), built by fixed-arity helpers from compiled code; small field copies done one by one (the runtime's GC-safe
  memmove helper was 8% of a proof's elaboration);
- `Value.As<T>` inlined (the generic cast helper was 5%), constants cached on their function, `instantiate`'s cache
  keyed by the expression's own hash and pooled per thread, intrinsics for array get/push/set, scalar fields read by
  width;
- a reference-count bug fixed on the way: C# expression builders reused subterms without counting the new reference.

The `tests/elab` batches went from 990 s and 2,684 s interpreted, to 364 s and 785 s with the first compiler, to about
315–340 s and 700 s now (`lean`: 82 s and 151 s).

Bugs the differential run found, each with a regression test (`ReferenceCountTests`, `ElaborationTests`):
- `ptrAddrUnsafe` answered hash codes, which collide; `Expr.update*` then kept stale subterms. Objects now have unique
  addresses.
- A dead object did not release its fields, so arrays stayed shared and every `Array.set` copied (357M elements copied
  while importing `Init`; now 0.27M; `Init` import 24 s → 14 s, a `cbv` file 139 s → 15 s).
- `IO.setStdout` was global instead of per thread, so one task's output capture swallowed every later message.
- Session-compiled code (macros, `#eval`) was looked up in whichever environment the last `evalConst` saw, across task
  threads; now per environment.
- Tenet unfolded `Nat.land`/`Nat.shiftRight` where Lean's kernel computes them (`decide` proofs rejected).
- A failed file left blocked tasks behind and every later file deadlocked; promises freed unresolved were only found by
  forced garbage collections (88 in one file).
- `IO.Ref.ptrEq` compared contents instead of cells; `FVarId` hashes missed the derived instance's constructor mix.
- Second batch: `import Lean` ran out of memory (now lazy `.olean` data); `Expr.dbgToString` was not the C++ printer;
  `Expr.eqv` ignored a `let`'s `nonDep`; `instantiateMVars` left a beta-redex for delayed assignments with extra
  arguments; `dbg_trace` bypassed `#eval`'s capture; kernel errors were plain text; file locks were per process;
  processes, `Std.Time` and `Std.Net` address primitives were missing.

```bash
export LEAN_SYSROOT=~/.elan/toolchains/leanprover--lean4---v4.36.0   # any 4.35+ toolchain; tests skip without it
dotnet test --project tests/ScipSharp.Lean.Tests
LEAN_IR_FULL=1 dotnet test --project tests/ScipSharp.Lean.Tests     # also decode all of core and check primitive coverage
```

Reading a toolchain's `.ir`/`.olean` files is reading data, as the Lean indexer does with `.olean`: no Lean executable is
run (the CLAUDE.md "pure native" rule).
