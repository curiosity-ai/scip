  #r "nuget: Not.A.Real.Package, 1.0.0"
  #load "helpers.fsx"
  
  open System
//     ^^^^^^ reference scip-dotnet nuget . . System/
  open Helpers
//     ^^^^^^^ reference scip-dotnet nuget . . Helpers#
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Build#target.
  let target = "build"
//    ^^^^^^ definition scip-dotnet nuget . . Build#target.
//           kind Value
//           display_name target
//           signature_documentation
//           > val target: string
//           documentation
//           > ```fsharp
//           > val target: string
//           > ```
//                   ⌃ enclosing_range_end scip-dotnet nuget . . Build#target.
  printfn "%s" (greet target)
//^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/ExtraTopLevelOperators#PrintFormatLine().
//              ^^^^^ reference scip-dotnet nuget . . Helpers#greet().
//                    ^^^^^^ reference scip-dotnet nuget . . Build#target.
  Console.WriteLine(Environment.ProcessorCount)
//^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//        ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+7).
//                  ^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Environment#
//                              ^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Environment#ProcessorCount.
  
