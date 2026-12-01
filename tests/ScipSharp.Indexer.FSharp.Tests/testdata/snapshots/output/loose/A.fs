//⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#
  module Loose.A
//       ^^^^^ definition scip-dotnet nuget . . Loose/
//             kind Namespace
//             display_name Loose
//             signature_documentation
//             > namespace Loose
//             documentation
//             > ```fsharp
//             > namespace Loose
//             > ```
//             ^ definition scip-dotnet nuget . . Loose/A#
//               kind Module
//               display_name A
//               signature_documentation
//               > module A
//               > 
//               > from Loose
//               documentation
//               > ```fsharp
//               > module A
//               > 
//               > from Loose
//               > ```
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#Counter#
//     ⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#Counter#`.ctor`().
  type Counter() =
//     ^^^^^^^ definition scip-dotnet nuget . . Loose/A#Counter#
//             kind Class
//             display_name Counter
//             signature_documentation
//             > type Counter =
//             >   new: unit -> Counter
//             >   member Increment: unit -> unit
//             >   member Value: int
//             documentation
//             > ```fsharp
//             > type Counter =
//             >   new: unit -> Counter
//             >   member Increment: unit -> unit
//             >   member Value: int
//             > ```
//     ^^^^^^^ definition scip-dotnet nuget . . Loose/A#Counter#`.ctor`().
//             kind Constructor
//             display_name Counter
//             signature_documentation
//             > new: unit -> Counter
//             documentation
//             > ```fsharp
//             > new: unit -> Counter
//             > ```
      let mutable count = 0
//                ^^^^^ definition local 0
//                      kind Variable
//                      display_name count
//                      signature_documentation
//                      > val mutable count: int
//                      documentation
//                      > ```fsharp
//                      > val mutable count: int
//                      > ```
//             ⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#Counter#Increment().
      member _.Increment() = count <- count + 1
//           ^ definition local 1
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Counter
//             documentation
//             > ```fsharp
//             > val _: Counter
//             > ```
//             ^^^^^^^^^ definition scip-dotnet nuget . . Loose/A#Counter#Increment().
//                       kind Method
//                       display_name Increment
//                       signature_documentation
//                       > member Counter.Increment: unit -> unit
//                       documentation
//                       > ```fsharp
//                       > member Counter.Increment: unit -> unit
//                       > ```
//                           ^^^^^ reference local 0
//                                    ^^^^^ reference local 0
//                                          ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                                            ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#Counter#Increment().
//             ⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#Counter#Value.
      member _.Value = count
//           ^ definition local 2
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Counter
//             documentation
//             > ```fsharp
//             > val _: Counter
//             > ```
//             ^^^^^ definition scip-dotnet nuget . . Loose/A#Counter#Value.
//                   kind Property
//                   display_name Value
//                   signature_documentation
//                   > member Counter.Value: int
//                   documentation
//                   > ```fsharp
//                   > member Counter.Value: int
//                   > ```
//                     ^^^^^ reference local 0
//                         ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#Counter#
//                         ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#Counter#`.ctor`().
//                         ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#Counter#Value.
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Loose/A#twice().
  let twice f x = f (f x)
//    ^^^^^ definition scip-dotnet nuget . . Loose/A#twice().
//          kind Function
//          display_name twice
//          signature_documentation
//          > val twice: f: ('a -> 'a) -> x: 'a -> 'a
//          documentation
//          > ```fsharp
//          > val twice: f: ('a -> 'a) -> x: 'a -> 'a
//          > ```
//          ^ definition scip-dotnet nuget . . Loose/A#twice().(f)
//            kind Parameter
//            display_name f
//            signature_documentation
//            > val f: ('a -> 'a)
//            documentation
//            > ```fsharp
//            > val f: ('a -> 'a)
//            > ```
//            ^ definition scip-dotnet nuget . . Loose/A#twice().(x)
//              kind Parameter
//              display_name x
//              signature_documentation
//              > val x: 'a
//              documentation
//              > ```fsharp
//              > val x: 'a
//              > ```
//                ^ reference scip-dotnet nuget . . Loose/A#twice().(f)
//                   ^ reference scip-dotnet nuget . . Loose/A#twice().(f)
//                     ^ reference scip-dotnet nuget . . Loose/A#twice().(x)
//                      ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#
//                      ⌃ enclosing_range_end scip-dotnet nuget . . Loose/A#twice().
  
