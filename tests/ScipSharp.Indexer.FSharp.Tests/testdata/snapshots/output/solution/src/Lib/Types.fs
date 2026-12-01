//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#
  module Fixture.Lib.Types
//       ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//               ^^^ reference scip-dotnet nuget . . Lib/
//                   ^^^^^ definition scip-dotnet nuget . . Lib/Types#
//                         kind Module
//                         display_name Types
//                         signature_documentation
//                         > module Types
//                         > 
//                         > from Fixture.Lib
//                         documentation
//                         > ```fsharp
//                         > module Types
//                         > 
//                         > from Fixture.Lib
//                         > ```
  
  open System
//     ^^^^^^ reference scip-dotnet nuget . . System/
  open System.Collections.Generic
//     ^^^^^^ reference scip-dotnet nuget . . System/
//            ^^^^^^^^^^^ reference scip-dotnet nuget . . Collections/
//                        ^^^^^^^ reference scip-dotnet nuget . . Generic/
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Person#
  /// A person.
  type Person =
//     ^^^^^^ definition scip-dotnet nuget . . Lib/Types#Person#
//            kind Class
//            display_name Person
//            signature_documentation
//            > type Person =
//            >   {
//            >     Name: string
//            >     mutable Age: int
//            >   }
//            >   member Greeting: string
//            documentation
//            > ```fsharp
//            > type Person =
//            >   {
//            >     Name: string
//            >     mutable Age: int
//            >   }
//            >   member Greeting: string
//            > ```
//            documentation
//            > <summary>
//            >  A person.
//            > </summary>
//            relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralComparable# implementation
//            relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralEquatable# implementation
//            relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//            relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Person#Name.
      { Name: string
//      ^^^^ definition scip-dotnet nuget . . Lib/Types#Person#Name.
//           kind Property
//           display_name Name
//           signature_documentation
//           > Person.Name: string
//           documentation
//           > ```fsharp
//           > Person.Name: string
//           > ```
//            ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                 ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Person#Name.
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Person#Age.
        mutable Age: int }
//              ^^^ definition scip-dotnet nuget . . Lib/Types#Person#Age.
//                  kind Property
//                  display_name Age
//                  signature_documentation
//                  > Person.Age: int
//                  documentation
//                  > ```fsharp
//                  > Person.Age: int
//                  > ```
//                   ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                     ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Person#Age.
  
//                ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Person#Greeting.
      member this.Greeting = "Hello, " + this.Name
//           ^^^^ definition local 0
//                kind Variable
//                display_name this
//                signature_documentation
//                > val this: Person
//                documentation
//                > ```fsharp
//                > val this: Person
//                > ```
//                ^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Person#Greeting.
//                         kind Property
//                         display_name Greeting
//                         signature_documentation
//                         > member Person.Greeting: string
//                         documentation
//                         > ```fsharp
//                         > member Person.Greeting: string
//                         > ```
//                                     ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                                       ^^^^ reference local 0
//                                            ^^^^ reference scip-dotnet nuget . . Lib/Types#Person#Name.
//                                               ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Person#
//                                               ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Person#Greeting.
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#IGreeter#
  /// Something that can greet.
  type IGreeter =
//     ^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#IGreeter#
//              kind Interface
//              display_name IGreeter
//              signature_documentation
//              > type IGreeter =
//              >   abstract Greet: name: string -> string
//              documentation
//              > ```fsharp
//              > type IGreeter =
//              >   abstract Greet: name: string -> string
//              > ```
//              documentation
//              > <summary>
//              >  Something that can greet.
//              > </summary>
      abstract Greet: name: string -> string
//             ^^^^^ definition scip-dotnet nuget . . Lib/Types#IGreeter#Greet().
//                   kind AbstractMethod
//                   display_name Greet
//                   signature_documentation
//                   > abstract IGreeter.Greet: name: string -> string
//                   documentation
//                   > ```fsharp
//                   > abstract IGreeter.Greet: name: string -> string
//                   > ```
//                          ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                    ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                         ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#IGreeter#
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Animal#
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().
  [<AbstractClass>]
//  ^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/AbstractClassAttribute#
//  ^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/AbstractClassAttribute#`.ctor`().
  type Animal(name: string) =
//     ^^^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#
//            kind Class
//            display_name Animal
//            signature_documentation
//            > type Animal =
//            >   new: name: string -> Animal
//            >   override Sound: unit -> string + 1 overload
//            >   member Name: string
//            documentation
//            > ```fsharp
//            > type Animal =
//            >   new: name: string -> Animal
//            >   override Sound: unit -> string + 1 overload
//            >   member Name: string
//            > ```
//     ^^^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().
//            kind Constructor
//            display_name Animal
//            signature_documentation
//            > new: name: string -> Animal
//            documentation
//            > ```fsharp
//            > new: name: string -> Animal
//            > ```
//            ^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().(name)
//                 kind Parameter
//                 display_name name
//                 signature_documentation
//                 > val name: string
//                 documentation
//                 > ```fsharp
//                 > val name: string
//                 > ```
//                  ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Animal#Name.
      member _.Name = name
//           ^ definition local 1
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Animal
//             documentation
//             > ```fsharp
//             > val _: Animal
//             > ```
//             ^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#Name.
//                  kind Property
//                  display_name Name
//                  signature_documentation
//                  > member Animal.Name: string
//                  documentation
//                  > ```fsharp
//                  > member Animal.Name: string
//                  > ```
//                    ^^^^ reference scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().(name)
//                       ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Animal#Name.
      abstract Sound: unit -> string
//             ^^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#Sound().
//                   kind AbstractMethod
//                   display_name Sound
//                   signature_documentation
//                   > abstract Animal.Sound: unit -> string
//                   documentation
//                   > ```fsharp
//                   > abstract Animal.Sound: unit -> string
//                   > ```
//                    ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Unit#
//                            ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//              ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Animal#Sound().
      default _.Sound() = "..."
//            ^ definition local 2
//              kind Variable
//              display_name _
//              signature_documentation
//              > val _: Animal
//              documentation
//              > ```fsharp
//              > val _: Animal
//              > ```
//              ^^^^^ definition scip-dotnet nuget . . Lib/Types#Animal#Sound().
//                    kind AbstractMethod
//                    display_name Sound
//                    signature_documentation
//                    > abstract Animal.Sound: unit -> string
//                    documentation
//                    > ```fsharp
//                    > abstract Animal.Sound: unit -> string
//                    > ```
//                            ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Animal#
//                            ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().
//                            ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Animal#Sound().
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().
  type Dog(name: string) =
//     ^^^ definition scip-dotnet nuget . . Lib/Types#Dog#
//         kind Class
//         display_name Dog
//         signature_documentation
//         > type Dog =
//         >   inherit Animal
//         >   interface IDisposable
//         >   interface IGreeter
//         >   new: name: string -> Dog
//         >   member Fetch: item: string * times: int -> string + 1 overload
//         >   override Sound: unit -> string
//         >   member Barks: int
//         documentation
//         > ```fsharp
//         > type Dog =
//         >   inherit Animal
//         >   interface IDisposable
//         >   interface IGreeter
//         >   new: name: string -> Dog
//         >   member Fetch: item: string * times: int -> string + 1 overload
//         >   override Sound: unit -> string
//         >   member Barks: int
//         > ```
//         relationship scip-dotnet nuget . . Lib/Types#Animal# implementation
//         relationship scip-dotnet nuget . . Lib/Types#IGreeter# implementation
//         relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IDisposable# implementation
//     ^^^ definition scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().
//         kind Constructor
//         display_name Dog
//         signature_documentation
//         > new: name: string -> Dog
//         documentation
//         > ```fsharp
//         > new: name: string -> Dog
//         > ```
//         ^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().(name)
//              kind Parameter
//              display_name name
//              signature_documentation
//              > val name: string
//              documentation
//              > ```fsharp
//              > val name: string
//              > ```
//               ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
      inherit Animal(name)
//            ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Animal#
//            ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Animal#`.ctor`().
//                   ^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().(name)
      let mutable barks = 0
//                ^^^^^ definition local 3
//                      kind Variable
//                      display_name barks
//                      signature_documentation
//                      > val mutable barks: int
//                      documentation
//                      > ```fsharp
//                      > val mutable barks: int
//                      > ```
//               ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#Sound().
      override _.Sound() =
//             ^ definition local 4
//               kind Variable
//               display_name _
//               signature_documentation
//               > val _: Dog
//               documentation
//               > ```fsharp
//               > val _: Dog
//               > ```
//               ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Sound().
//                     kind Method
//                     display_name Sound
//                     signature_documentation
//                     > override Dog.Sound: unit -> string
//                     documentation
//                     > ```fsharp
//                     > override Dog.Sound: unit -> string
//                     > ```
//                     relationship scip-dotnet nuget . . Lib/Types#Animal#Sound(). implementation reference
          barks <- barks + 1
//        ^^^^^ reference local 3
//                 ^^^^^ reference local 3
//                       ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
          "Woof"
//             ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#Sound().
  
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#Barks.
      member _.Barks = barks
//           ^ definition local 5
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Dog
//             documentation
//             > ```fsharp
//             > val _: Dog
//             > ```
//             ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Barks.
//                   kind Property
//                   display_name Barks
//                   signature_documentation
//                   > member Dog.Barks: int
//                   documentation
//                   > ```fsharp
//                   > member Dog.Barks: int
//                   > ```
//                     ^^^^^ reference local 3
//                         ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#Barks.
  
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#Fetch().
      member _.Fetch(item: string) = item
//           ^ definition local 6
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Dog
//             documentation
//             > ```fsharp
//             > val _: Dog
//             > ```
//             ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Fetch().
//                   kind Method
//                   display_name Fetch
//                   signature_documentation
//                   > member Dog.Fetch: item: string -> string
//                   documentation
//                   > ```fsharp
//                   > member Dog.Fetch: item: string -> string
//                   > ```
//                   ^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Fetch().(item)
//                        kind Parameter
//                        display_name item
//                        signature_documentation
//                        > val item: string
//                        documentation
//                        > ```fsharp
//                        > val item: string
//                        > ```
//                         ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                   ^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#Fetch().(item)
//                                      ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#Fetch().
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).
      member _.Fetch(item: string, times: int) = String.replicate times item
//           ^ definition local 7
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Dog
//             documentation
//             > ```fsharp
//             > val _: Dog
//             > ```
//             ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).
//                   kind Method
//                   display_name Fetch
//                   signature_documentation
//                   > member Dog.Fetch: item: string * times: int -> string
//                   documentation
//                   > ```fsharp
//                   > member Dog.Fetch: item: string * times: int -> string
//                   > ```
//                   ^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).(item)
//                        kind Variable
//                        display_name item
//                        signature_documentation
//                        > val item: string
//                        documentation
//                        > ```fsharp
//                        > val item: string
//                        > ```
//                         ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                 ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).(times)
//                                       kind Variable
//                                       display_name times
//                                       signature_documentation
//                                       > val times: int
//                                       documentation
//                                       > ```fsharp
//                                       > val times: int
//                                       > ```
//                                        ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                               ^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/StringModule#
//                                                      ^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/StringModule#Replicate().
//                                                                ^^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).(times)
//                                                                      ^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).(item)
//                                                                         ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#Fetch(+1).
  
      interface IGreeter with
//              ^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#IGreeter#
//                    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().
          member this.Greet name = this.Sound() + " " + name
//               ^^^^ definition local 8
//                    kind Variable
//                    display_name this
//                    signature_documentation
//                    > val this: Dog
//                    documentation
//                    > ```fsharp
//                    > val this: Dog
//                    > ```
//                    ^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().
//                          kind Method
//                          display_name Greet
//                          signature_documentation
//                          > override Dog.Greet: name: string -> string
//                          documentation
//                          > ```fsharp
//                          > override Dog.Greet: name: string -> string
//                          > ```
//                          relationship scip-dotnet nuget . . Lib/Types#IGreeter#Greet(). implementation reference
//                          ^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().(name)
//                               kind Parameter
//                               display_name name
//                               signature_documentation
//                               > val name: string
//                               documentation
//                               > ```fsharp
//                               > val name: string
//                               > ```
//                                 ^^^^ reference local 8
//                                      ^^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#Sound().
//                                              ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                                                    ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                                                      ^^^^ reference scip-dotnet nuget . . Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().(name)
//                                                         ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#`Fixture.Lib.Types.IGreeter.Greet`().
  
      interface IDisposable with
//              ^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/IDisposable#
//                 ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Dog#`System.IDisposable.Dispose`().
          member _.Dispose() = ()
//               ^ definition local 9
//                 kind Variable
//                 display_name _
//                 signature_documentation
//                 > val _: Dog
//                 documentation
//                 > ```fsharp
//                 > val _: Dog
//                 > ```
//                 ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Dog#`System.IDisposable.Dispose`().
//                         kind Method
//                         display_name Dispose
//                         signature_documentation
//                         > override Dog.Dispose: unit -> unit
//                         documentation
//                         > ```fsharp
//                         > override Dog.Dispose: unit -> unit
//                         > ```
//                         relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IDisposable#Dispose(). implementation reference
//                              ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#
//                              ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#`.ctor`().
//                              ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Dog#`System.IDisposable.Dispose`().
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Point2D#
  [<Struct>]
//  ^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/StructAttribute#
//  ^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/StructAttribute#`.ctor`().
//                 ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Point2D#X.
//                           ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Point2D#Y.
  type Point2D = { X: float; Y: float }
//     ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Point2D#
//             kind Struct
//             display_name Point2D
//             signature_documentation
//             > [<Struct>]
//             > type Point2D =
//             >   {
//             >     X: float
//             >     Y: float
//             >   }
//             documentation
//             > ```fsharp
//             > [<Struct>]
//             > type Point2D =
//             >   {
//             >     X: float
//             >     Y: float
//             >   }
//             > ```
//             relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralComparable# implementation
//             relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralEquatable# implementation
//             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                 ^ definition scip-dotnet nuget . . Lib/Types#Point2D#X.
//                   kind Property
//                   display_name X
//                   signature_documentation
//                   > Point2D.X: float
//                   documentation
//                   > ```fsharp
//                   > Point2D.X: float
//                   > ```
//                    ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                           ^ definition scip-dotnet nuget . . Lib/Types#Point2D#Y.
//                             kind Property
//                             display_name Y
//                             signature_documentation
//                             > Point2D.Y: float
//                             documentation
//                             > ```fsharp
//                             > Point2D.Y: float
//                             > ```
//                              ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                        ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Point2D#X.
//                                  ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Point2D#Y.
//                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Point2D#
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Color#
  type Color =
//     ^^^^^ definition scip-dotnet nuget . . Lib/Types#Color#
//           kind Enum
//           display_name Color
//           signature_documentation
//           > [<Struct>]
//           > type Color =
//           >   | Red = 1
//           >   | Green = 2
//           documentation
//           > ```fsharp
//           > [<Struct>]
//           > type Color =
//           >   | Red = 1
//           >   | Green = 2
//           > ```
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Color#Red.
      | Red = 1
//      ^^^ definition scip-dotnet nuget . . Lib/Types#Color#Red.
//          kind Constant
//          display_name Red
//          signature_documentation
//          > Color.Red: Color = 1
//          documentation
//          > ```fsharp
//          > Color.Red: Color = 1
//          > ```
//            ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Color#Red.
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Color#Green.
      | Green = 2
//      ^^^^^ definition scip-dotnet nuget . . Lib/Types#Color#Green.
//            kind Constant
//            display_name Green
//            signature_documentation
//            > Color.Green: Color = 2
//            documentation
//            > ```fsharp
//            > Color.Green: Color = 2
//            > ```
//              ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Color#
//              ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Color#Green.
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#ValidationError#
  exception ValidationError of message: string * code: int
//          ^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#ValidationError#
//                          kind Class
//                          display_name ValidationError
//                          signature_documentation
//                          > exception ValidationError of message: string * code: int
//                          documentation
//                          > ```fsharp
//                          > exception ValidationError of message: string * code: int
//                          > ```
//                          relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralEquatable# implementation
//                          relationship scip-dotnet nuget System.Runtime 11.0.0.0 Serialization/ISerializable# implementation
//                          relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/Exception# implementation
//                             ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#ValidationError#message.
//                                     kind Property
//                                     display_name message
//                                     signature_documentation
//                                     > argument message: string
//                                     documentation
//                                     > ```fsharp
//                                     > argument message: string
//                                     > ```
//                                      ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                               ^^^^ definition scip-dotnet nuget . . Lib/Types#ValidationError#code.
//                                                    kind Property
//                                                    display_name code
//                                                    signature_documentation
//                                                    > argument code: int
//                                                    documentation
//                                                    > ```fsharp
//                                                    > argument code: int
//                                                    > ```
//                                                     ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                       ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#ValidationError#
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Alias#
  type Alias = Dictionary<string, Person>
//     ^^^^^ definition scip-dotnet nuget . . Lib/Types#Alias#
//           kind TypeAlias
//           display_name Alias
//           signature_documentation
//           > type Alias = Dictionary<string,Person>
//           documentation
//           > ```fsharp
//           > type Alias = Dictionary<string,Person>
//           > ```
//             ^^^^^^^^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/Dictionary#
//                        ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Person#
//                                      ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Alias#
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#`.ctor`().
  /// A store with an indexer and an event.
  type Store() =
//     ^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#
//           kind Class
//           display_name Store
//           signature_documentation
//           > type Store =
//           >   new: unit -> Store
//           >   member add_Changed: EventHandler -> unit
//           >   member remove_Changed: EventHandler -> unit
//           >   static member Create: unit -> Store
//           >   member Changed: IEvent<EventHandler,EventArgs>
//           >   member Count: int
//           >   member Item: key: int -> string with get
//           >   member Item: key: int -> string with set
//           >   member Label: string with get, set
//           documentation
//           > ```fsharp
//           > type Store =
//           >   new: unit -> Store
//           >   member add_Changed: EventHandler -> unit
//           >   member remove_Changed: EventHandler -> unit
//           >   static member Create: unit -> Store
//           >   member Changed: IEvent<EventHandler,EventArgs>
//           >   member Count: int
//           >   member Item: key: int -> string with get
//           >   member Item: key: int -> string with set
//           >   member Label: string with get, set
//           > ```
//           documentation
//           > <summary>
//           >  A store with an indexer and an event.
//           > </summary>
//     ^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#`.ctor`().
//           kind Constructor
//           display_name Store
//           signature_documentation
//           > new: unit -> Store
//           documentation
//           > ```fsharp
//           > new: unit -> Store
//           > ```
      let items = Dictionary<int, string>()
//        ^^^^^ definition local 10
//              kind Variable
//              display_name items
//              signature_documentation
//              > val items: Dictionary<int,string>
//              documentation
//              > ```fsharp
//              > val items: Dictionary<int,string>
//              > ```
//                ^^^^^^^^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/Dictionary#`.ctor`().
//                           ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
      let changed = Event<EventHandler, EventArgs>()
//        ^^^^^^^ definition local 11
//                kind Variable
//                display_name changed
//                signature_documentation
//                > val changed: Event<EventHandler,EventArgs>
//                documentation
//                > ```fsharp
//                > val changed: Event<EventHandler,EventArgs>
//                > ```
//                  ^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Control/FSharpEvent#`.ctor`().
//                        ^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventHandler#
//                                      ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#
  
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#`this[]`.
      member _.Item
//           ^ definition local 12
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Store
//             documentation
//             > ```fsharp
//             > val _: Store
//             > ```
//             ^^^^ definition scip-dotnet nuget . . Lib/Types#Store#`this[]`.
//                  kind Property
//                  display_name Item
//                  signature_documentation
//                  > member Store.Item: key: int -> string with get
//                  documentation
//                  > ```fsharp
//                  > member Store.Item: key: int -> string with get
//                  > ```
          with get (key: int) = items[key]
//                  ^^^ definition local 13
//                      kind Variable
//                      display_name key
//                      signature_documentation
//                      > val key: int
//                      documentation
//                      > ```fsharp
//                      > val key: int
//                      > ```
//                       ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                              ^^^^^ reference local 10
//                              ^^^^^^^^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/Dictionary#`this[]`.
//                                    ^^^ reference local 13
//                                       ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#`this[]`.
          and set (key: int) (value: string) =
//                 ^^^ definition local 15
//                     kind Variable
//                     display_name key
//                     signature_documentation
//                     > val key: int
//                     documentation
//                     > ```fsharp
//                     > val key: int
//                     > ```
//                      ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                            ^^^^^ definition local 14
//                                  kind Variable
//                                  display_name value
//                                  signature_documentation
//                                  > val value: string
//                                  documentation
//                                  > ```fsharp
//                                  > val value: string
//                                  > ```
//                                   ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
              items[key] <- value
//            ^^^^^ reference local 10
//            ^^^^^^^^^^ reference scip-dotnet nuget System.Collections 11.0.0.0 Generic/Dictionary#`this[]`.
//                  ^^^ reference local 15
//                          ^^^^^ reference local 14
              changed.Trigger(null, EventArgs.Empty)
//            ^^^^^^^ reference local 11
//                    ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Control/FSharpEvent#Trigger().
//                                  ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#
//                                            ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#Empty.
  
      [<CLIEvent>]
//      ^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/CLIEventAttribute#
//      ^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/CLIEventAttribute#`.ctor`().
      member _.Changed = changed.Publish
//           ^ definition local 16
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: Store
//             documentation
//             > ```fsharp
//             > val _: Store
//             > ```
//             ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#Changed#
//                     kind Event
//                     display_name Changed
//                     signature_documentation
//                     > member Store.add_Changed: EventHandler -> unit
//                     documentation
//                     > ```fsharp
//                     > member Store.add_Changed: EventHandler -> unit
//                     > ```
//                       ^^^^^^^ reference local 11
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Control/FSharpEvent#Publish.
  
//               ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#Label.
      member val Label = "store" with get, set
//               ^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#Label.
//                     kind Property
//                     display_name Label
//                     signature_documentation
//                     > member Store.Label: string
//                     documentation
//                     > ```fsharp
//                     > member Store.Label: string
//                     > ```
//                   ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#Label.
  
//                  ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#Create().
      static member Create() = Store()
//                  ^^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#Create().
//                         kind StaticMethod
//                         display_name Create
//                         signature_documentation
//                         > static member Store.Create: unit -> Store
//                         documentation
//                         > ```fsharp
//                         > static member Store.Create: unit -> Store
//                         > ```
//                             ^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#`.ctor`().
//                                   ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#
//                                   ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#`.ctor`().
//                                   ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#Create().
  
  /// An intrinsic extension: compiled into Store itself.
  type Store with
//     ^^^^^ reference scip-dotnet nuget . . Lib/Types#Store#
//                ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Store#Count.
      member this.Count = 0
//           ^^^^ definition local 17
//                kind Variable
//                display_name this
//                signature_documentation
//                > val this: Store
//                documentation
//                > ```fsharp
//                > val this: Store
//                > ```
//                ^^^^^ definition scip-dotnet nuget . . Lib/Types#Store#Count.
//                      kind Property
//                      display_name Count
//                      signature_documentation
//                      > member Store.Count: int
//                      documentation
//                      > ```fsharp
//                      > member Store.Count: int
//                      > ```
//                        ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Store#Count.
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Extensions#
  /// Optional extensions: compiled as static methods of this module.
  module Extensions =
//       ^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Extensions#
//                  kind Module
//                  display_name Extensions
//                  signature_documentation
//                  > module Extensions
//                  > 
//                  > from Fixture.Lib.Types
//                  documentation
//                  > ```fsharp
//                  > module Extensions
//                  > 
//                  > from Fixture.Lib.Types
//                  > ```
//                  documentation
//                  > <summary>
//                  >  Optional extensions: compiled as static methods of this module.
//                  > </summary>
      type String with
//         ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                 ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Extensions#`String.Shout`().
          member s.Shout() = s.ToUpperInvariant() + "!"
//               ^ definition local 18
//                 kind Variable
//                 display_name s
//                 signature_documentation
//                 > val s: String
//                 documentation
//                 > ```fsharp
//                 > val s: String
//                 > ```
//                 ^^^^^ definition scip-dotnet nuget . . Lib/Types#Extensions#`String.Shout`().
//                       kind Method
//                       display_name Shout
//                       signature_documentation
//                       > member String.Shout: unit -> string
//                       documentation
//                       > ```fsharp
//                       > member String.Shout: unit -> string
//                       > ```
//                           ^ reference local 18
//                             ^^^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#ToUpperInvariant().
//                                                ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
//                                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Extensions#`String.Shout`().
  
      type Person with
//         ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Person#
//                 ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#Extensions#`Person.get_IsAdult`().
          member p.IsAdult = p.Age >= 18
//               ^ definition local 19
//                 kind Variable
//                 display_name p
//                 signature_documentation
//                 > val p: Person
//                 documentation
//                 > ```fsharp
//                 > val p: Person
//                 > ```
//                 ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#Extensions#`Person.get_IsAdult`().
//                         kind Method
//                         display_name IsAdult
//                         signature_documentation
//                         > member Person.IsAdult: bool
//                         documentation
//                         > ```fsharp
//                         > member Person.IsAdult: bool
//                         > ```
//                           ^ reference local 19
//                             ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
//                                 ^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_GreaterThanOrEqual().
//                                     ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Extensions#
//                                     ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#Extensions#`Person.get_IsAdult`().
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MaybeBuilder#
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MaybeBuilder#`.ctor`().
  /// A computation expression builder.
  type MaybeBuilder() =
//     ^^^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#
//                  kind Class
//                  display_name MaybeBuilder
//                  signature_documentation
//                  > type MaybeBuilder =
//                  >   new: unit -> MaybeBuilder
//                  >   member Bind: value: 'c option * binder: ('c -> 'd option) -> 'd option
//                  >   member Return: value: 'b -> 'b option
//                  >   member ReturnFrom: value: 'a -> 'a
//                  documentation
//                  > ```fsharp
//                  > type MaybeBuilder =
//                  >   new: unit -> MaybeBuilder
//                  >   member Bind: value: 'c option * binder: ('c -> 'd option) -> 'd option
//                  >   member Return: value: 'b -> 'b option
//                  >   member ReturnFrom: value: 'a -> 'a
//                  > ```
//                  documentation
//                  > <summary>
//                  >  A computation expression builder.
//                  > </summary>
//     ^^^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#`.ctor`().
//                  kind Constructor
//                  display_name MaybeBuilder
//                  signature_documentation
//                  > new: unit -> MaybeBuilder
//                  documentation
//                  > ```fsharp
//                  > new: unit -> MaybeBuilder
//                  > ```
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().
      member _.Bind(value, binder) = Option.bind binder value
//           ^ definition local 20
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: MaybeBuilder
//             documentation
//             > ```fsharp
//             > val _: MaybeBuilder
//             > ```
//             ^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().
//                  kind Method
//                  display_name Bind
//                  signature_documentation
//                  > member MaybeBuilder.Bind: value: 'c option * binder: ('c -> 'd option) -> 'd option
//                  documentation
//                  > ```fsharp
//                  > member MaybeBuilder.Bind: value: 'c option * binder: ('c -> 'd option) -> 'd option
//                  > ```
//                  ^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().(value)
//                        kind Parameter
//                        display_name value
//                        signature_documentation
//                        > val value: 'c option
//                        documentation
//                        > ```fsharp
//                        > val value: 'c option
//                        > ```
//                         ^^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().(binder)
//                                kind Parameter
//                                display_name binder
//                                signature_documentation
//                                > val binder: ('c -> 'd option)
//                                documentation
//                                > ```fsharp
//                                > val binder: ('c -> 'd option)
//                                > ```
//                                   ^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/OptionModule#
//                                          ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/OptionModule#Bind().
//                                               ^^^^^^ reference scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().(binder)
//                                                      ^^^^^ reference scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().(value)
//                                                          ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MaybeBuilder#Bind().
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MaybeBuilder#Return().
      member _.Return value = Some value
//           ^ definition local 21
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: MaybeBuilder
//             documentation
//             > ```fsharp
//             > val _: MaybeBuilder
//             > ```
//             ^^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#Return().
//                    kind Method
//                    display_name Return
//                    signature_documentation
//                    > member MaybeBuilder.Return: value: 'b -> 'b option
//                    documentation
//                    > ```fsharp
//                    > member MaybeBuilder.Return: value: 'b -> 'b option
//                    > ```
//                    ^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#Return().(value)
//                          kind Parameter
//                          display_name value
//                          signature_documentation
//                          > val value: 'b
//                          documentation
//                          > ```fsharp
//                          > val value: 'b
//                          > ```
//                            ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/FSharpOption#Some.
//                                 ^^^^^ reference scip-dotnet nuget . . Lib/Types#MaybeBuilder#Return().(value)
//                                     ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MaybeBuilder#Return().
//             ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MaybeBuilder#ReturnFrom().
      member _.ReturnFrom value = value
//           ^ definition local 22
//             kind Variable
//             display_name _
//             signature_documentation
//             > val _: MaybeBuilder
//             documentation
//             > ```fsharp
//             > val _: MaybeBuilder
//             > ```
//             ^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#ReturnFrom().
//                        kind Method
//                        display_name ReturnFrom
//                        signature_documentation
//                        > member MaybeBuilder.ReturnFrom: value: 'a -> 'a
//                        documentation
//                        > ```fsharp
//                        > member MaybeBuilder.ReturnFrom: value: 'a -> 'a
//                        > ```
//                        ^^^^^ definition scip-dotnet nuget . . Lib/Types#MaybeBuilder#ReturnFrom().(value)
//                              kind Parameter
//                              display_name value
//                              signature_documentation
//                              > val value: 'a
//                              documentation
//                              > ```fsharp
//                              > val value: 'a
//                              > ```
//                                ^^^^^ reference scip-dotnet nuget . . Lib/Types#MaybeBuilder#ReturnFrom().(value)
//                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MaybeBuilder#
//                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MaybeBuilder#`.ctor`().
//                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MaybeBuilder#ReturnFrom().
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#maybe.
  let maybe = MaybeBuilder()
//    ^^^^^ definition scip-dotnet nuget . . Lib/Types#maybe.
//          kind Value
//          display_name maybe
//          signature_documentation
//          > val maybe: MaybeBuilder
//          documentation
//          > ```fsharp
//          > val maybe: MaybeBuilder
//          > ```
//            ^^^^^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#MaybeBuilder#`.ctor`().
//                         ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#maybe.
  
  [<Literal>]
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/LiteralAttribute#
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/LiteralAttribute#`.ctor`().
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#DefaultAge.
  let DefaultAge = 42
//    ^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#DefaultAge.
//               kind Constant
//               display_name DefaultAge
//               signature_documentation
//               > [<Literal>]
//               > val DefaultAge: int = 42
//               documentation
//               > ```fsharp
//               > [<Literal>]
//               > val DefaultAge: int = 42
//               > ```
//                  ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#DefaultAge.
  
  [<CompiledName("MakePerson")>]
//  ^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/CompiledNameAttribute#
//  ^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/CompiledNameAttribute#`.ctor`().
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#MakePerson().
  let makePerson name = { Name = name; Age = DefaultAge }
//    ^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Types#MakePerson().
//               kind Function
//               display_name makePerson
//               signature_documentation
//               > val makePerson: name: string -> Person
//               documentation
//               > ```fsharp
//               > val makePerson: name: string -> Person
//               > ```
//               ^^^^ definition scip-dotnet nuget . . Lib/Types#MakePerson().(name)
//                    kind Parameter
//                    display_name name
//                    signature_documentation
//                    > val name: string
//                    documentation
//                    > ```fsharp
//                    > val name: string
//                    > ```
//                        ^^^^ reference scip-dotnet nuget . . Lib/Types#Person#Name.
//                               ^^^^ reference scip-dotnet nuget . . Lib/Types#MakePerson().(name)
//                                     ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
//                                           ^^^^^^^^^^ reference scip-dotnet nuget . . Lib/Types#DefaultAge.
//                                                      ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#MakePerson().
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#rename().
  let rename (person: Person) newName =
//    ^^^^^^ definition scip-dotnet nuget . . Lib/Types#rename().
//           kind Function
//           display_name rename
//           signature_documentation
//           > val rename: person: Person -> newName: string -> Person
//           documentation
//           > ```fsharp
//           > val rename: person: Person -> newName: string -> Person
//           > ```
//            ^^^^^^ definition scip-dotnet nuget . . Lib/Types#rename().(person)
//                   kind Parameter
//                   display_name person
//                   signature_documentation
//                   > val person: Person
//                   documentation
//                   > ```fsharp
//                   > val person: Person
//                   > ```
//                    ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Person#
//                            ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#rename().(newName)
//                                    kind Parameter
//                                    display_name newName
//                                    signature_documentation
//                                    > val newName: string
//                                    documentation
//                                    > ```fsharp
//                                    > val newName: string
//                                    > ```
      person.Age <- person.Age + 1
//    ^^^^^^ reference scip-dotnet nuget . . Lib/Types#rename().(person)
//           ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
//                  ^^^^^^ reference scip-dotnet nuget . . Lib/Types#rename().(person)
//                         ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
//                             ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
      { person with Name = newName }
//      ^^^^^^ reference scip-dotnet nuget . . Lib/Types#rename().(person)
//                  ^^^^ reference scip-dotnet nuget . . Lib/Types#Person#Name.
//                         ^^^^^^^ reference scip-dotnet nuget . . Lib/Types#rename().(newName)
//                                 ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#rename().
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#tryAge().
  let tryAge (person: Person option) =
//    ^^^^^^ definition scip-dotnet nuget . . Lib/Types#tryAge().
//           kind Function
//           display_name tryAge
//           signature_documentation
//           > val tryAge: person: Person option -> int option
//           documentation
//           > ```fsharp
//           > val tryAge: person: Person option -> int option
//           > ```
//            ^^^^^^ definition scip-dotnet nuget . . Lib/Types#tryAge().(person)
//                   kind Parameter
//                   display_name person
//                   signature_documentation
//                   > val person: Person option
//                   documentation
//                   > ```fsharp
//                   > val person: Person option
//                   > ```
//                    ^^^^^^ reference scip-dotnet nuget . . Lib/Types#Person#
//                           ^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/FSharpOption#
      maybe {
//    ^^^^^ reference scip-dotnet nuget . . Lib/Types#maybe.
          let! p = person
//             ^ definition local 23
//               kind Variable
//               display_name p
//               signature_documentation
//               > val p: Person
//               documentation
//               > ```fsharp
//               > val p: Person
//               > ```
//                 ^^^^^^ reference scip-dotnet nuget . . Lib/Types#tryAge().(person)
          let doubled = p.Age * 2
//            ^^^^^^^ definition local 24
//                    kind Variable
//                    display_name doubled
//                    signature_documentation
//                    > val doubled: int
//                    documentation
//                    > ```fsharp
//                    > val doubled: int
//                    > ```
//                      ^ reference local 23
//                        ^^^ reference scip-dotnet nuget . . Lib/Types#Person#Age.
//                            ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
          return doubled
//               ^^^^^^^ reference local 24
      }
//    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#tryAge().
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Types#generic().
  let generic<'T when 'T: comparison> (items: 'T list) =
//    ^^^^^^^ definition scip-dotnet nuget . . Lib/Types#generic().
//            kind Function
//            display_name generic
//            signature_documentation
//            > val generic: items: 'T list -> 'T list (requires comparison)
//            documentation
//            > ```fsharp
//            > val generic: items: 'T list -> 'T list (requires comparison)
//            > ```
//            ^^ reference local 25
//                    ^^ reference local 25
//                                     ^^^^^ definition scip-dotnet nuget . . Lib/Types#generic().(items)
//                                           kind Parameter
//                                           display_name items
//                                           signature_documentation
//                                           > val items: 'T list (requires comparison)
//                                           documentation
//                                           > ```fsharp
//                                           > val items: 'T list (requires comparison)
//                                           > ```
//                                            ^^ reference local 25
//                                               ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Collections/FSharpList#
      items |> List.sortWith (fun a b -> compare b a)
//    ^^^^^ reference scip-dotnet nuget . . Lib/Types#generic().(items)
//          ^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_PipeRight().
//             ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Collections/ListModule#
//                  ^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Collections/ListModule#SortWith().
//                                ^ definition local 26
//                                  kind Variable
//                                  display_name a
//                                  signature_documentation
//                                  > val a: 'T (requires comparison)
//                                  documentation
//                                  > ```fsharp
//                                  > val a: 'T (requires comparison)
//                                  > ```
//                                  ^ definition local 27
//                                    kind Variable
//                                    display_name b
//                                    signature_documentation
//                                    > val b: 'T (requires comparison)
//                                    documentation
//                                    > ```fsharp
//                                    > val b: 'T (requires comparison)
//                                    > ```
//                                       ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#Compare().
//                                               ^ reference local 27
//                                                 ^ reference local 26
//                                                  ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#
//                                                  ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Types#generic().
  
