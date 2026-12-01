  /// Loaded by build.fsx.
//    ⌄ enclosing_range_start scip-dotnet nuget . . Helpers#greet().
  let greet name = sprintf "Hello, %s" name
//    ^^^^^ definition scip-dotnet nuget . . Helpers#greet().
//          kind Function
//          display_name greet
//          signature_documentation
//          > val greet: name: string -> string
//          documentation
//          > ```fsharp
//          > val greet: name: string -> string
//          > ```
//          documentation
//          > <summary>
//          >  Loaded by build.fsx.
//          > </summary>
//          ^^^^ definition scip-dotnet nuget . . Helpers#greet().(name)
//               kind Parameter
//               display_name name
//               signature_documentation
//               > val name: string
//               documentation
//               > ```fsharp
//               > val name: string
//               > ```
//                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/ExtraTopLevelOperators#PrintFormatToString().
//                                     ^^^^ reference scip-dotnet nuget . . Helpers#greet().(name)
//                                        ⌃ enclosing_range_end scip-dotnet nuget . . Helpers#greet().
  
