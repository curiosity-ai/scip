//⌄ enclosing_range_start scip-dotnet nuget . . Loose/B#
  module Loose.B
//       ^^^^^ reference scip-dotnet nuget . . Loose/
//             ^ definition scip-dotnet nuget . . Loose/B#
//               kind Module
//               display_name B
//               signature_documentation
//               > module B
//               > 
//               > from Loose
//               documentation
//               > ```fsharp
//               > module B
//               > 
//               > from Loose
//               > ```
  
  open Loose.A
//     ^^^^^ reference scip-dotnet nuget . . Loose/
//           ^ reference scip-dotnet nuget . . Loose/A#
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Loose/B#run().
  let run () =
//    ^^^ definition scip-dotnet nuget . . Loose/B#run().
//        kind Function
//        display_name run
//        signature_documentation
//        > val run: unit -> int
//        documentation
//        > ```fsharp
//        > val run: unit -> int
//        > ```
      let counter = Counter()
//        ^^^^^^^ definition local 0
//                kind Variable
//                display_name counter
//                signature_documentation
//                > val counter: Counter
//                documentation
//                > ```fsharp
//                > val counter: Counter
//                > ```
//                  ^^^^^^^ reference scip-dotnet nuget . . Loose/A#Counter#`.ctor`().
      counter.Increment()
//    ^^^^^^^ reference local 0
//            ^^^^^^^^^ reference scip-dotnet nuget . . Loose/A#Counter#Increment().
      twice (fun x -> x + 1) counter.Value
//    ^^^^^ reference scip-dotnet nuget . . Loose/A#twice().
//               ^ definition local 1
//                 kind Variable
//                 display_name x
//                 signature_documentation
//                 > val x: int
//                 documentation
//                 > ```fsharp
//                 > val x: int
//                 > ```
//                    ^ reference local 1
//                      ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                           ^^^^^^^ reference local 0
//                                   ^^^^^ reference scip-dotnet nuget . . Loose/A#Counter#Value.
//                                       ⌃ enclosing_range_end scip-dotnet nuget . . Loose/B#
//                                       ⌃ enclosing_range_end scip-dotnet nuget . . Loose/B#run().
  
