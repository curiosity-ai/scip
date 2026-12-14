# ScipSharp.Indexer.FSharp

SCIP indexer for F#. Run with `scip index fsharp [options] [<solution|project|script|file|folder>...]`.

It is built on [FSharp.Compiler.Service](https://www.nuget.org/packages/FSharp.Compiler.Service) (FCS, MIT), the
F# compiler as a library, used in process, the way the .NET indexer uses Roslyn: no .NET SDK, `dotnet`, `fsc`,
`fsautocomplete` or MSBuild is run. Symbols follow **scip-dotnet's** scheme for the *compiled* assembly, so an F#
index and a C# index of code that uses the same types agree on their symbols (`System/String#`,
`System/Console#WriteLine(+7).`, and the members of an F# library as a C# project referencing it sees them).

```
scip index fsharp --project-root ./repo --output index.scip
scip index fsharp ./repo/MySolution.slnx ./repo/scripts/build.fsx
```

Options: `--allow-global-symbol-definitions` names the projects' own symbols with their assembly name and version
(like scip-dotnet's flag) instead of the index-local package `. .`. `SCIP_FSHARP_DEBUG=1` prints the type errors
and the symbols that could not be named.

## Inputs and project loading (no SDK needed)

- **Discovery**: without inputs, the `.sln`/`.slnx` files in the project root (else every `.fsproj` below it), plus
  every `.fsx` script below it; `.fs`/`.fsi` files are indexed as one loose compilation when there is no project.
  `bin`, `obj`, hidden and VCS folders are skipped.
- **`.fsproj`** files are read without MSBuild (`Projects/FsProjectFile.cs`): properties with `$(...)` expansion,
  `Directory.Build.props` above the project, conditions (`==`, `!=`, `and`, `or`, `!`, `Exists`), `Choose`/`When`.
  The **compilation order** is the order of the `Compile` items (`CompileBefore` first, `CompileAfter` last, globs
  sorted, `Remove` honoured): F# has no default compile glob and a file only sees the files above it.
  `ProjectReference`s to F# projects become in-memory FCS project references (checked once, shared); references to
  C#/VB projects use their built `bin/**/<name>.dll` if there is one.
- **Framework references**: the `Microsoft.NETCore.App.Ref` (and `Microsoft.AspNetCore.App.Ref` for web projects)
  targeting pack of the project's framework, from the .NET installation (`DOTNET_ROOT`, the running runtime's root,
  `PATH`, the usual install folders) or the NuGet cache; `NETStandard.Library.Ref`/`netstandard.library` and
  `microsoft.netframework.referenceassemblies.*` for .NET Standard and .NET Framework. When none is on disk the .NET 11
  reference assemblies bundled with the indexer (Basic.Reference.Assemblies.Net110, the same set the .NET indexer
  uses without an SDK) are written once to `$TMP/scipsharp-fsharp/` and used, with a warning. For several
  `TargetFrameworks`, the newest .NET one is indexed.
- **NuGet packages** come from the global packages folder (`NUGET_PACKAGES`, else `~/.nuget/packages`), read only:
  from `obj/project.assets.json` when the project was restored (exact compile assets, transitive), else by walking
  the packages' nuspec dependencies (best `ref/`/`lib/` folder for the framework; the requested version, else the
  lowest above it, else the newest present). Packages that are not there are reported and their types stay
  unresolved; nothing is downloaded. Central package management (`Directory.Packages.props`) is understood.
- **FSharp.Core**: the version the project asks for (`PackageReference`/`Update`/`FSharpCoreImplicitPackageVersion`)
  from the NuGet cache, else the FSharp.Core the indexer ships with.
- **Scripts** (`.fsx`): `#load` closures (depth first, each loaded file before the loader), `#r "path.dll"` (relative to
  the script and `#I` folders), `#r "nuget: Id, Version"` resolved from the NuGet cache when present (else reported as
  a gap). The directives are blanked out (same length, positions unchanged) in the text handed to FCS, so it never
  tries to restore packages. Scripts are checked with script rules and `INTERACTIVE`/`EDITING` defined.
- **Defines**: `DEBUG`, `TRACE`, the framework's (`NET`, `NET8_0`, `NET8_0_OR_GREATER`, ...), `DefineConstants`;
  `LangVersion`, `Nullable`, `OtherFlags` defines are passed on; the primary assembly (`--targetprofile`) follows the
  references.

## Symbols: F# construct → compiled member → SCIP symbol

scip-dotnet's rules, kept as they are (quirks included): `scip-dotnet nuget <assembly> <version>`, then **only the
innermost namespace segment** (`System.Collections.Generic.List` is `Generic/List#`), Roslyn's metadata names
(generic arity stripped, `.ctor`, `this[]` for indexers, events with a type suffix `#`), and `(+N)` for the N-th
earlier method of the same name in the type's metadata/declaration order. Namespaces always use the package `. .`
(Roslyn's merged namespaces have no assembly); symbols of the indexed projects use `. .` (or their assembly with
`--allow-global-symbol-definitions`). Compiled names (`[<CompiledName>]`, module suffixes) are used wherever they
differ from source names. Examples are from `testdata/snapshots/input/solution`, all verified against the
assembly FCS compiles from it, read back with Roslyn (`CompiledNameTests`).

| F# | Compiled as | Symbol |
|---|---|---|
| `namespace Fixture.Lib` | namespace | `scip-dotnet nuget . . Lib/` |
| `module Fixture.Lib.Types`, nested `module Extensions` | static class, nested static class | `. . Lib/Types#`, `Lib/Types#Extensions#` |
| module with `[<CompilationRepresentation(ModuleSuffix)>]` / same name as a type | `XModule` | `FSharp.Core 11.0.0.0 Core/OptionModule#` |
| record, class, struct, interface, enum, exception, `[<Measure>]` type | type | `Lib/Types#Person#`, `Lib/Types#ValidationError#`, `Lib/cm#` |
| record field, exception field | property | `Lib/Types#Person#Age.`, `Lib/Types#ValidationError#message.` |
| union | class | `Lib/Shape#` |
| union case with fields (reference union, several cases) | nested class | `Lib/Shape#Circle#`; its field `Lib/Shape#Circle#radius.` |
| union case without fields; cases of single-case, struct and null-represented (`option`) unions | static property/method of the union | `Lib/Shape#Point.`, `FSharp.Core 11.0.0.0 Core/FSharpOption#Some.` |
| `let` function in a module | static method (compiled name) | `Lib/Types#rename().`, `[<CompiledName("MakePerson")>] let makePerson` → `Lib/Types#MakePerson().` |
| `let` value, `let mutable`, `[<Literal>]` in a module | static property / const field | `Lib/Types#maybe.`, `Lib/Patterns#counter.`, `Lib/Types#DefaultAge.` |
| active pattern `(\|Even\|Odd\|)`, partial `(\|Positive\|_\|)` | method `\|Even\|Odd\|` | ``Lib/Patterns#`|Even|Odd|`().``; a case: ``Lib/Patterns#`|Even|Odd|`().Even.`` (cases are not in metadata) |
| member, overloads | methods | `Lib/Types#Dog#Fetch().`, `Lib/Types#Dog#Fetch(+1).` |
| primary / `new` constructors | `.ctor` | ``Lib/Types#Dog#`.ctor`().`` |
| property, `member val` auto-property (getter/setter reported as the property) | property | `Lib/Types#Store#Label.` |
| indexed property `Item` | indexer | ``Lib/Types#Store#`this[]`.`` |
| `[<CLIEvent>]` property (and its add/remove) | event | `Lib/Types#Store#Changed#` |
| `abstract` + `default` in one type | one virtual method | `Lib/Types#Animal#Sound().` (both definitions) |
| `override` | method; relationship to the slot | `Lib/Types#Dog#Sound().` → `Lib/Types#Animal#Sound().` |
| interface implementation | explicit implementation | ``Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().`` → `Lib/Types#IGreeter#Greet().` |
| intrinsic type extension (same file) | member of the type | `Lib/Types#Store#Count.` |
| optional type extension | static method of the module, `Type.Member` (`Type.get_Prop`) | ``Lib/Types#Extensions#`String.Shout`().``, ``Lib/Types#Extensions#`Person.get_IsAdult`().`` |
| computation expression builder | class | `Lib/Types#MaybeBuilder#Bind().` |
| parameter of a function, member or constructor | parameter | `Lib/Types#rename().(person)` |
| type abbreviation in the indexed sources | erased (not in metadata); own symbol so it can be navigated | `Lib/Types#Alias#` |
| FSharp.Core abbreviations (`string`, `int`, `float`, `list<'T>`) and measure-annotated types (`float<cm>`) | the .NET type | `System.Runtime 11.0.0.0 System/String#`, `System/Double#`, `FSharp.Core 11.0.0.0 Collections/FSharpList#` |
| generic parameters, `let` in functions, lambda and pattern variables, `this`/`_` self identifiers, anonymous record fields, active patterns local to a function | `local N` (per document) | `local 3` |
| a script's or an undeclared file's implicit module | static class named after the file | `. . Build#target.` |

## Occurrences and information

- **Definitions** from FCS's symbol uses (`IsFromDefinition`); a signature file's declarations are definitions too
  (each `.fsi` is indexed after its `.fs`: the SymbolInformation lives in the implementation file and takes the
  signature's `///` documentation when the implementation has none). `type Existing with` headers are references.
- **References**, with the range of the name itself (FCS reports `Console.WriteLine` as one range; the last part is
  kept). **Write access** for the target of `<-` (`x <- v`, `r.Field <- v`, `o.Prop <- v`), **read access** for a value
  use of a `let` value or parameter (see "Occurrence roles").
- **Enclosing ranges** of definitions from the parse tree's navigation items (types, members, `let` bindings).
- **SymbolInformation**: kind, display name, `signature_documentation` (the F# tooltip signature, e.g.
  `val area: shape: Shape -> float<cm ^ 2>`), the same as a ```` ```fsharp ```` documentation block (as scip-dotnet does),
  and the `///` XML documentation. **Relationships**: base types (up to, not including `System.Object`,
  `System.ValueType`, `System.Enum`, as scip-dotnet) and all interfaces of a type (`is_implementation`); for a member,
  the abstract slot or interface member it implements (`is_implementation`, `is_reference`). External symbols get
  their signature as hover documentation.
- **Positions**: FCS ranges are lines and UTF-16 columns, so documents declare
  `UTF16CodeUnitOffsetFromLineStart`. The text document encoding is UTF-8.

## Occurrence roles

Besides `Definition`, references carry the ScipSharp [`OccurrenceRole`](../../ScipSharp/OccurrenceRoleExtensions.cs)s in
`Occurrence.occurrence_roles` (see the [root README](../../../README.md#occurrence-roles-beyond-upstream-scip)), which upstream
consumers ignore, and the upstream `ReadAccess` / `WriteAccess`. They are added to the occurrences of FCS's symbol uses; no
occurrence is added for them. The parse tree says what the syntax does at a name (`SyntaxRoles.cs`, through `ParsedInput.fold`), the
symbol FCS resolved there says what it is (`DocumentIndexer.RolesOf` / `IsRead`).

| Role | On | From |
|---|---|---|
| `Call` | the function or method applied: `f x`, `x.M(a)`, `T.M()`, `M<int>()`, also `raise` | a non-infix application whose function is that name, resolved to a function, a method or a value of function type |
| `Instantiation` | the constructor, class, struct or F# exception of `X(…)`, `new X(…)`, `X(Prop = v)`, `MyError "x"` | an application or `new`, resolved to a constructor or such a type |
| `Raise` | what FSharp.Core's `raise` is given: `raise (X(…))`, `raise <\| X()`, `X() \|> raise`, `raise (new X())` (with `Instantiation`), `raise Stop` (an exception without fields) | the application of `raise` |
| `Catch` | the class of `:? X` (also `:? X as e`, `:? A \| :? B`) and the F# exception of `\| MyError e` in the `with` of a `try` | the handler's patterns, resolved to a class or an F# exception |
| `ReadAccess` | a `let` value (local or module) or parameter used as a value | the symbol use, outside patterns, `&x`, named arguments and attributes |
| `WriteAccess` | the target of `<-` | the source text after the name |

Not marked: declarations; a function passed or bound as a value (`List.map f`, `let g = f`), `x |> f` (an operator applies `f`, and
operators are not counted as calls), a property read (`x.Count`); `inherit X(…)` and object expressions (no new object of `X` of its
own); a raised value (`raise e`), `failwith` / `invalidArg` (no class named); a type test outside a `try` handler; active patterns
(`| Failure msg ->`). No access on: function values, members, properties and record fields (a property named in a constructor call
and a field in `{ X = v }` are set, not read, and FCS does not tell those uses apart), patterns, `&x`, the name of a named argument
and a mutable struct followed by a member (`s.X <- v` changes `s`). `Submit` and `Include` do not apply (`#load` is not
recorded as an occurrence).

## Robustness

Type errors do not stop anything: FCS keeps checking after an error and every symbol it resolved is indexed
(`done: ... (N type errors (indexed what resolved))`). Unreadable projects, missing files and project references are
reported and skipped. Indexing runs on a 256 MB stack (`LargeStackThread`); FCS guards its own recursion. Per-file
work is linear in the symbol uses: names, overload tables and enclosing ranges are cached or indexed by name.

## Known gaps

- Computation expression keywords (`let!`, `return`) are not linked to the builder's `Bind`/`Return`: FCS does not
  report them as symbol uses.
- The setter/getter parameters of an indexed property and patterns bound in `match` are locals, not parameters.
- An indexer use (`store[1]`) covers the whole expression, as FCS reports it.
- Type providers, `#r "nuget:"` packages and NuGet packages that are not in the local cache, conditions MSBuild can
  evaluate but this reader cannot (property functions, imports other than `Directory.Build.props`/`Directory.Packages.props`)
  are not supported; their types stay unresolved.
- Only the newest .NET framework of a multi-targeted project is indexed (as the .NET indexer does without MSBuild);
  a .NET Standard/Framework project with no reference pack on disk is checked against the bundled .NET 11 assemblies,
  so its BCL symbols carry `System.Runtime 11.0.0.0` rather than `netstandard 2.0.0.0`.
