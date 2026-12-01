//⌄ enclosing_range_start scip-dotnet nuget . . App/Program#
  module Fixture.App.Program
//       ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//               ^^^ definition scip-dotnet nuget . . App/
//                   kind Namespace
//                   display_name App
//                   signature_documentation
//                   > namespace Fixture.App
//                   documentation
//                   > ```fsharp
//                   > namespace Fixture.App
//                   > ```
//                   ^^^^^^^ definition scip-dotnet nuget . . App/Program#
//                           kind Module
//                           display_name Program
//                           signature_documentation
//                           > module Program
//                           > 
//                           > from Fixture.App
//                           documentation
//                           > ```fsharp
//                           > module Program
//                           > 
//                           > from Fixture.App
//                           > ```
  
  open System
//     ^^^^^^ reference scip-dotnet nuget . . System/
  open System.Collections.Generic
//     ^^^^^^ reference scip-dotnet nuget . . System/
//            ^^^^^^^^^^^ reference scip-dotnet nuget . . Collections/
//                        ^^^^^^^ reference scip-dotnet nuget . . Generic/
  open Fixture.Lib
//     ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//             ^^^ reference scip-dotnet nuget . . Lib/
  open Fixture.Lib.Types
//     ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//             ^^^ reference scip-dotnet nuget . . Lib/
//                 ^^^^^ reference scip-dotnet nuget . . Lib/Types#
  open Fixture.Lib.Types.Extensions
//     ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//             ^^^ reference scip-dotnet nuget . . Lib/
//                 ^^^^^ reference scip-dotnet nuget . . Lib/Types#
//                       ^^^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#Extensions#
  open Fixture.Lib.Patterns
//     ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//             ^^^ reference scip-dotnet nuget . . Lib/
//                 ^^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#
  
  [<EntryPoint>]
//  ^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/EntryPointAttribute#
//  ^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/EntryPointAttribute#`.ctor`().
//    ⌄ enclosing_range_start scip-dotnet nuget . . App/Program#main().
  let main argv =
//    ^^^^ definition scip-dotnet nuget . . App/Program#main().
//         kind Function
//         display_name main
//         signature_documentation
//         > val main: argv: string array -> int
//         documentation
//         > ```fsharp
//         > val main: argv: string array -> int
//         > ```
//         ^^^^ definition scip-dotnet nuget . . App/Program#main().(argv)
//              kind Parameter
//              display_name argv
//              signature_documentation
//              > val argv: string array
//              documentation
//              > ```fsharp
//              > val argv: string array
//              > ```
      let shape = Circle 2.0<cm>
//        ^^^^^ definition local 0
//              kind Variable
//              display_name shape
//              signature_documentation
//              > val shape: Shape
//              documentation
//              > ```fsharp
//              > val shape: Shape
//              > ```
//                ^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Circle#
//                           ^^ reference scip-dotnet nuget . . Lib/cm#
      Console.WriteLine(Geometry.area shape)
//    ^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//            ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+9).
//                      ^^^^^^^^ reference scip-dotnet nuget . . Lib/Geometry#
//                               ^^^^ reference scip-dotnet nuget . . Lib/Geometry#area().
//                                    ^^^^^ reference local 0
      Console.WriteLine("hello".Shout())
//    ^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//            ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+11).
//                              ^^^^^ reference scip-dotnet nuget . . Lib/Types#Extensions#`String.Shout`().
      Console.WriteLine(42)
//    ^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//            ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+7).
      let dog = new Dog("Rex")
//        ^^^ definition local 1
//            kind Variable
//            display_name dog
//            signature_documentation
//            > val dog: Dog
//            documentation
//            > ```fsharp
//            > val dog: Dog
//            > ```
//                  ^^^ reference scip-dotnet nuget . . Lib/Types#Dog#
//                  ^^^ reference scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().
      let greeter = dog :> IGreeter
//        ^^^^^^^ definition local 2
//                kind Variable
//                display_name greeter
//                signature_documentation
//                > val greeter: IGreeter
//                documentation
//                > ```fsharp
//                > val greeter: IGreeter
//                > ```
//                  ^^^ reference local 1
//                         ^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#IGreeter#
      Console.WriteLine(greeter.Greet "you")
//    ^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//            ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+11).
//                      ^^^^^^^ reference local 2
//                              ^^^^^ reference scip-dotnet nuget . . Lib/Types#IGreeter#Greet().
      let person = makePerson "Ada"
//        ^^^^^^ definition local 3
//               kind Variable
//               display_name person
//               signature_documentation
//               > val person: Person
//               documentation
//               > ```fsharp
//               > val person: Person
//               > ```
//                 ^^^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#MakePerson().
      person.Age <- 30
//    ^^^^^^ reference local 3
//           ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
      let store = Store.Create()
//        ^^^^^ definition local 4
//              kind Variable
//              display_name store
//              signature_documentation
//              > val store: Store
//              documentation
//              > ```fsharp
//              > val store: Store
//              > ```
//                ^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#
//                      ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#Create().
      store[1] <- "one"
//    ^^^^^ reference local 4
//    ^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#`this[]`.
      store.Label <- "renamed"
//    ^^^^^ reference local 4
//          ^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#Label.
      store.Changed.Add(fun _ -> Console.WriteLine "changed")
//    ^^^^^ reference local 4
//          ^^^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#Changed#
//                  ^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Control/CommonExtensions#AddToObservable().
//                               ^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#
//                                       ^^^^^^^^^ reference scip-dotnet nuget System.Console 11.0.0.0 System/Console#WriteLine(+11).
      let list = List<string>()
//        ^^^^ definition local 5
//             kind Variable
//             display_name list
//             signature_documentation
//             > val list: List<string>
//             documentation
//             > ```fsharp
//             > val list: List<string>
//             > ```
//               ^^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/List#`.ctor`().
//                    ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
      list.Add(describe argv.Length)
//    ^^^^ reference local 5
//         ^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/List#Add().
//             ^^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#describe().
//                      ^^^^ reference scip-dotnet nuget . . App/Program#main().(argv)
//                           ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Array#Length.
      let joined = String.Join(", ", list)
//        ^^^^^^ definition local 6
//               kind Variable
//               display_name joined
//               signature_documentation
//               > val joined: string
//               documentation
//               > ```fsharp
//               > val joined: string
//               > ```
//                 ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                        ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#Join(+5).
//                                   ^^^^ reference local 5
      match bump () with
//          ^^^^ reference scip-dotnet nuget . . Lib/Patterns#bump().
      | Even -> printfn "%s %b" joined person.IsAdult
//      ^^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Even.
//              ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/ExtraTopLevelOperators#PrintFormatLine().
//                              ^^^^^^ reference local 6
//                                     ^^^^^^ reference local 3
//                                            ^^^^^^^ reference scip-dotnet nuget . . Lib/Types#Extensions#`Person.get_IsAdult`().
      | Odd -> ()
//      ^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Odd.
      0
//    ⌃ enclosing_range_end scip-dotnet nuget . . App/Program#
//    ⌃ enclosing_range_end scip-dotnet nuget . . App/Program#main().
  
