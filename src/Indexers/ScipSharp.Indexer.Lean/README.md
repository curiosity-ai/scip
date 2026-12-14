# ScipSharp.Indexer.Lean

Native C# SCIP indexer for **Lean 4**, following the syntax and name-resolution rules of the latest stable release,
**Lean v4.36.0** (16 November 2026). Lean 3 is not supported. Run it with `scip index lean`.

There is no upstream SCIP, LSIF or ctags indexer for Lean, so this is an original implementation. It never runs `lean`,
`lake`, elan or a language server. Lexing, command splitting, scoping and resolution are all C#, modelled on Lean's own
`Lean.Parser`, `Lean.Elab` and `Lean.ResolveName` sources at v4.36.0 (`.reference/lean4`). tree-sitter-lean
(`.reference/tree-sitter-lean`) was used only as a cross-reference for the grammar. See `docs/PORTING.md` for why.

```bash
scip index lean --project-root path/to/lake/project --output index.scip
scip lint index.scip
```

## Options

| Option | Meaning |
|---|---|
| `--package-name=<name>` | package name in symbols (default: the lakefile's `name`, else the directory name) |
| `--package-version=<v>` | package version (default: the lakefile's `version`, else `.`) |
| `--package-manager=<m>` | package manager (default: `lake` when there is a lakefile, else `.`) |
| `--auto-implicit=<bool>` | override the lakefile's `autoImplicit` option |
| `--exclude=<path>` | directory name or project-relative path to skip (repeatable) |

The indexer reads every `.lean` file below the root. It skips `.lake/`, `lake-packages/`, `build/` and hidden
directories, so dependencies such as Mathlib are not indexed.

Package metadata comes from the nearest `lakefile.toml` or `lakefile.lean`: `name`, `version`, `srcDir`, the `srcDir` of
each `[[lean_lib]]`, and `autoImplicit` / `relaxedAutoImplicit` from `[leanOptions]`. A module's name is its path below
the deepest source directory that holds it, so `src/Foo/Bar.lean` with `srcDir = "src"` is `Foo.Bar`.

## Symbols

```
scip-lean <lake|.> <package> <version|.> <descriptors>
```

| Lean | Symbol |
|---|---|
| `def`, `theorem`, `lemma`, `abbrev`, `axiom`, `opaque`, `instance` `Foo.bar` | `Foo/bar.` |
| `structure`, `class`, `inductive` `Foo.T` | `Foo/T#` |
| a field, constructor or member of a project type | `Foo/T#x.` (`T#mk.` for the default constructor) |
| `notation`, `infix…`, `prefix`, `postfix`, `macro`, `syntax`, `elab` | `Foo/name!` (the `(name := …)` or Lean's generated `term…` name) |
| `namespace Foo.Bar` | `Foo/Bar/` (or `Foo#` when `Foo` is a project type) |
| `private def p` in `A/B.lean` | `` `A/B.lean`/p. `` |
| a module (file) | `` `A/B.lean`/ `` |
| a `where` declaration of `f` | `f/aux.` |
| binders, `variable`s, universes, `let`/`have`/`fun`/match/tactic names | `local N` |

Each name component is one descriptor, so `Nat.succ_le` is `Nat/succ_le.`. Names that are not plain SCIP identifiers
(Unicode, `'`, `!`, `?`, «guillemet» names) are back-quoted: `` `π₁`. ``, `` `my name`. ``.

A name the indexer cannot resolve in the project is an **external symbol with an empty package**, written exactly as in
the source: `scip-lean . . . Nat/succ.`. Mathlib, Batteries and core are never read, so the indexer does not try to guess
which namespace an `open`ed external name lives in. `open Nat` followed by `succ` gives `succ.`, not `Nat/succ.`.
Imports of modules outside the project are external module symbols (`` scip-lean . . . `Mathlib/Tactic.lean`/ ``).

## What is indexed

- **Documents**: one per `.lean` file. Its module symbol is defined at the start of the file, and `import`s are
  references with the `Import` role. Positions use UTF-16 code units (`position_encoding` is set on every document);
  identifiers outside the BMP, such as `𝔽`, count as two.
- **Declarations**: `def`, `theorem`, `lemma` (Mathlib), `abbrev`, `instance` (named, and anonymous named the way Lean's
  `NameGen` does it, e.g. `instHasAreaShape`), `axiom`, `opaque`, `irreducible_def`, `structure` and `class` with their
  fields and `extends`, `inductive`/`class inductive`/`coinductive` with their constructors, `mutual … end`, `where`
  declarations, and `example`, whose body is walked but which gets no symbol. Each definition carries its enclosing range,
  modifiers and doc comment included.
- **Notations**: `notation`, `notation3`, `infix`/`infixl`/`infixr`, `prefix`, `postfix`, `macro`, `syntax` and `elab` are
  definitions. Their atoms join the token table, as they do in Lean (`local`/`scoped` ones only in their own file), and
  each use of an atom references the notation. Head variables are locals of the notation, and `$x` antiquotations in a
  macro's quotation refer to them.
- **Scoping**: `namespace`/`section`/`end`, `open` (plain, `(x y)`, `hiding`, `renaming`, `scoped`, `open … in`),
  `export` (aliases), Mathlib's `alias` and `scoped[NS]`, `variable` (shared by the declarations of its section),
  `universe`, `set_option autoImplicit …` (also `… in`), `private`/`protected`, `def Foo.bar` (the body sees `Foo`'s
  namespace), and `_root_`.
- **Resolution** follows `Lean.ResolveName.resolveGlobalName`: locals first, then every namespace prefix from innermost
  out (a `protected` name never by its last component alone), the exact name, private names of the same module, simple
  and explicit `open`s, `export` aliases, and dotted names whose tail is a projection (`p.x.succ` references `p`, or the
  longest prefix that is a project declaration).
- **Auto-bound implicits**: with `autoImplicit` on (Lean's default) an unbound name in a declaration header becomes a
  local type parameter if it passes Lean's strict rule: one letter followed by digits, subscripts, `_` or `'` (`α`,
  `β₁`, `M'`). The indexer applies the strict rule even when `relaxedAutoImplicit` is on. Without Lean's environment, a
  longer unbound name such as `Finset` is far more likely to be a dependency's declaration. With `autoImplicit = false`
  (lakefile, `--auto-implicit`, `set_option`) such a name is an external.
- **Terms and tactics**: `fun`/`λ`, `∀`/`∃`/`Π`/`Σ` and Mathlib's binder predicates, `let`/`have`/`show … from`,
  `match` with its alternatives, structure-instance fields (`{ x := … }`, `where` blocks in instances), and binding tactics
  (`intro`, `rintro`, `obtain`, `rcases`, `cases … with`, `induction … with`, `case`, `ext`, `choose`, `set`,
  `by_cases`, `by_contra`, `generalize`, `lift`, `wlog`, …) introduce locals.
- **Hovers**: `signature_documentation` holds the declaration head up to `:=`/`where`/`|`, with whitespace collapsed
  (language `lean`). `documentation` holds the `/-- … -/` doc comment. Fields and constructors get `T.x : type`.
- **Relationships**: an instance `implementation` → its class; a structure → each parent in `extends`.

## Occurrence roles

The indexer sets none of the ScipSharp [`OccurrenceRole`](../../ScipSharp/OccurrenceRoleExtensions.cs)s
(`Occurrence.occurrence_roles`, see the [root README](../../../README.md#occurrence-roles-beyond-upstream-scip)), and no
`ReadAccess` / `WriteAccess`: a reference has role 0, an import `Import`, a declaration `Definition`.

| Role | Why not |
|---|---|
| `Call` | Resolution works on identifier tokens; there is no term tree and no elaborator. Application is juxtaposition, so `f x` reads the same in a body, a type (`List α`), a proposition, a proof term (`foo h`) and a tactic argument (`rw [foo]`, `apply foo`), and a resolved `def` may be a constant, a theorem or a type family. Nothing tells a call from a reference with certainty. |
| `Instantiation` | There is no construction syntax naming a class: `{ x := … }` and `⟨a, b⟩` name no type, and `T.mk a b` reads the same as the pattern `| T.mk a b => …`. |
| `Raise` / `Catch` | `throw e` / `try … catch e => …` take a value, not a class. |
| `ReadAccess` / `WriteAccess` | Lean is pure; the only reassignable variables are `let mut` locals in `do` blocks, which are locals. |
| `Submit` / `Include` | No counterpart; `import` is a module import (`Import`). |

## Not supported yet

- Names that only make sense with Lean's environment: projections on externals (`h.symm` on an unknown `h`, or
  `Nat.succ.inj` read as one name), hypotheses that exist only in a goal's context (`?_` bodies, `intro` without names,
  `this` from an anonymous `have`, `case` tags), and names brought in by `open`ing an external namespace. These stay
  externals as written, or get no occurrence (`this`).
- Notations, macros and syntax from dependencies (e.g. Mathlib's `ℤ_[p]`, `∑ x ∈ s, f x`): their atoms are not in the
  token table, so their pieces lex as ordinary identifiers and symbols.
- `macro_rules`, `elab_rules`, `declare_syntax_cat` and custom syntax categories are skipped. Quotations other than a
  macro's `$x` are not walked.
- Generated declarations other than a structure's `mk`: `toParent` projections, recursors, `.eq_1`, `deriving` handlers,
  `to_additive` names and `@[simps]` lemmas.
- No type information: overloads, dot notation on terms (`x.foo` where `x : T`), coercions and instance resolution are
  not resolved.
- `lakefile.lean` is read with regular expressions, not elaborated. Lake workspaces with several packages use the
  nearest lakefile per file.
- There is no cross-check against a real Lean toolchain in the tests.
