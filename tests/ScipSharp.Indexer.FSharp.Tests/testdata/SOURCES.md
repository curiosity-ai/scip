# Test data

| Path | Origin | Licence |
|---|---|---|
| `snapshots/input/solution` | Written for these tests: a `.slnx` with an F# library (signature file, records, unions, classes, interfaces, structs, enums, exceptions, units of measure, intrinsic and optional type extensions, a computation expression builder, active patterns, `[<CLIEvent>]`, an indexer) and a console app with a project reference to it, plus two scripts (`#load`, an unresolvable `#r "nuget:"`). | Same as this repository |
| `snapshots/input/loose` | Written for these tests: `.fs` files without a project. | Same as this repository |
| `snapshots/input/fsharp-umx` | [FSharp.UMX](https://github.com/fsprojects/FSharp.UMX) 1.1.0, commit `58ac32769f04fea87b466bd925d09a32f65407f5`: `FSharp.UMX.fs` and `FSharp.UMX.fsproj` unchanged, as shipped in the `fable/` folder of the `FSharp.UMX` 1.1.0 NuGet package (authors @alfonsogarciacaro, @eiriktsarpalis). | MIT (`PackageLicense` MIT in the project file; the repository is MIT licensed) |
| `crosscheck/csharp`, `crosscheck/fsharp` | Written for these tests: the same BCL calls in C# and in F#, for the cross-indexer symbol comparison. | Same as this repository |
| `Directory.Build.props` | Empty on purpose: stops the fixtures from inheriting the repository's `Directory.Build.props` (the indexer reads it as MSBuild would). | Same as this repository |

`snapshots/output` holds the golden snapshots; regenerate them with
`SCIP_UPDATE_SNAPSHOTS=1 dotnet test --project tests/ScipSharp.Indexer.FSharp.Tests`.
