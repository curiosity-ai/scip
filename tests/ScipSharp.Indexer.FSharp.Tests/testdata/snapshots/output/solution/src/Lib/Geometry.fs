  namespace Fixture.Lib
//          ^^^^^^^ definition scip-dotnet nuget . . Fixture/
//                  kind Namespace
//                  display_name Fixture
//                  signature_documentation
//                  > namespace Fixture
//                  documentation
//                  > ```fsharp
//                  > namespace Fixture
//                  > ```
//                  ^^^ definition scip-dotnet nuget . . Lib/
//                      kind Namespace
//                      display_name Lib
//                      signature_documentation
//                      > namespace Fixture.Lib
//                      documentation
//                      > ```fsharp
//                      > namespace Fixture.Lib
//                      > ```
  
  [<Measure>]
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
  type cm
//     ^^ definition scip-dotnet nuget . . Lib/cm#
//        kind Type
//        display_name cm
//        signature_documentation
//        > [<Measure>]
//        > type cm
//        documentation
//        > ```fsharp
//        > [<Measure>]
//        > type cm
//        > ```
//        documentation
//        > <summary>
//        >  A length in centimetres.
//        > </summary>
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Shape#
  type Shape =
//     ^^^^^ definition scip-dotnet nuget . . Lib/Shape#
//           kind Union
//           display_name Shape
//           signature_documentation
//           > type Shape =
//           >   | Circle of radius: float<cm>
//           >   | Rectangle of width: float<cm> * height: float<cm>
//           >   | Point
//           documentation
//           > ```fsharp
//           > type Shape =
//           >   | Circle of radius: float<cm>
//           >   | Rectangle of width: float<cm> * height: float<cm>
//           >   | Point
//           > ```
//           documentation
//           > <summary>
//           >  A plane shape.
//           > </summary>
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralComparable# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IStructuralEquatable# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Shape#Circle#
      | Circle of radius: float<cm>
//      ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Circle#
//             kind EnumMember
//             display_name Circle
//             signature_documentation
//             > union case Shape.Circle: radius: float<cm> -> Shape
//             documentation
//             > ```fsharp
//             > union case Shape.Circle: radius: float<cm> -> Shape
//             > ```
//                ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Circle#radius.
//                       kind Field
//                       display_name radius
//                       signature_documentation
//                       > argument radius: float<cm>
//                       documentation
//                       > ```fsharp
//                       > argument radius: float<cm>
//                       > ```
//                        ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                              ^^ reference scip-dotnet nuget . . Lib/cm#
//                                ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Shape#Circle#
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Shape#Rectangle#
      | Rectangle of width: float<cm> * height: float<cm>
//      ^^^^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#
//                kind EnumMember
//                display_name Rectangle
//                signature_documentation
//                > union case Shape.Rectangle: width: float<cm> * height: float<cm> -> Shape
//                documentation
//                > ```fsharp
//                > union case Shape.Rectangle: width: float<cm> * height: float<cm> -> Shape
//                > ```
//                   ^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#width.
//                         kind Field
//                         display_name width
//                         signature_documentation
//                         > argument width: float<cm>
//                         documentation
//                         > ```fsharp
//                         > argument width: float<cm>
//                         > ```
//                          ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                ^^ reference scip-dotnet nuget . . Lib/cm#
//                                      ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#height.
//                                             kind Field
//                                             display_name height
//                                             signature_documentation
//                                             > argument height: float<cm>
//                                             documentation
//                                             > ```fsharp
//                                             > argument height: float<cm>
//                                             > ```
//                                              ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                    ^^ reference scip-dotnet nuget . . Lib/cm#
//                                                      ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Shape#Rectangle#
//      ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Shape#Point.
      | Point
//      ^^^^^ definition scip-dotnet nuget . . Lib/Shape#Point.
//            kind EnumMember
//            display_name Point
//            signature_documentation
//            > union case Shape.Point: Shape
//            documentation
//            > ```fsharp
//            > union case Shape.Point: Shape
//            > ```
//          ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Shape#
//          ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Shape#Point.
  
//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Geometry#
  module Geometry =
//       ^^^^^^^^ definition scip-dotnet nuget . . Lib/Geometry#
//                kind Module
//                display_name Geometry
//                signature_documentation
//                > module Geometry
//                > 
//                > from Fixture.Lib
//                documentation
//                > ```fsharp
//                > module Geometry
//                > 
//                > from Fixture.Lib
//                > ```
//        ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Geometry#area().
      let area shape =
//        ^^^^ definition scip-dotnet nuget . . Lib/Geometry#area().
//             kind Function
//             display_name area
//             signature_documentation
//             > val area: shape: Shape -> float<cm ^ 2>
//             documentation
//             > ```fsharp
//             > val area: shape: Shape -> float<cm ^ 2>
//             > ```
//             documentation
//             > <summary>
//             >  The area of a shape.
//             > </summary>
//             ^^^^^ definition scip-dotnet nuget . . Lib/Geometry#area().(shape)
//                   kind Parameter
//                   display_name shape
//                   signature_documentation
//                   > val shape: Shape
//                   documentation
//                   > ```fsharp
//                   > val shape: Shape
//                   > ```
          match shape with
//              ^^^^^ reference scip-dotnet nuget . . Lib/Geometry#area().(shape)
          | Circle r -> System.Math.PI * r * r
//          ^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Circle#
//                 ^ definition local 0
//                   kind Variable
//                   display_name r
//                   signature_documentation
//                   > val r: float<cm>
//                   documentation
//                   > ```fsharp
//                   > val r: float<cm>
//                   > ```
//                      ^^^^^^ reference scip-dotnet nuget . . System/
//                             ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Math#
//                                  ^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Math#PI.
//                                     ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                       ^ reference local 0
//                                         ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                           ^ reference local 0
          | Rectangle (w, h) -> w * h
//          ^^^^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Rectangle#
//                     ^ definition local 1
//                       kind Variable
//                       display_name w
//                       signature_documentation
//                       > val w: float<cm>
//                       documentation
//                       > ```fsharp
//                       > val w: float<cm>
//                       > ```
//                        ^ definition local 2
//                          kind Variable
//                          display_name h
//                          signature_documentation
//                          > val h: float<cm>
//                          documentation
//                          > ```fsharp
//                          > val h: float<cm>
//                          > ```
//                              ^ reference local 1
//                                ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                  ^ reference local 2
          | Point -> 0.0<cm^2>
//          ^^^^^ reference scip-dotnet nuget . . Lib/Shape#Point.
//                       ^^ reference scip-dotnet nuget . . Lib/cm#
//                           ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Geometry#area().
  
//        ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Geometry#scale().
      let scale factor shape =
//        ^^^^^ definition scip-dotnet nuget . . Lib/Geometry#scale().
//              kind Function
//              display_name scale
//              signature_documentation
//              > val scale: factor: float -> shape: Shape -> Shape
//              documentation
//              > ```fsharp
//              > val scale: factor: float -> shape: Shape -> Shape
//              > ```
//              documentation
//              > <summary>
//              >  Scales every dimension of a shape.
//              > </summary>
//              ^^^^^^ definition scip-dotnet nuget . . Lib/Geometry#scale().(factor)
//                     kind Parameter
//                     display_name factor
//                     signature_documentation
//                     > val factor: float
//                     documentation
//                     > ```fsharp
//                     > val factor: float
//                     > ```
//                     ^^^^^ definition scip-dotnet nuget . . Lib/Geometry#scale().(shape)
//                           kind Parameter
//                           display_name shape
//                           signature_documentation
//                           > val shape: Shape
//                           documentation
//                           > ```fsharp
//                           > val shape: Shape
//                           > ```
          match shape with
//              ^^^^^ reference scip-dotnet nuget . . Lib/Geometry#scale().(shape)
          | Circle r -> Circle (r * factor)
//          ^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Circle#
//                 ^ definition local 3
//                   kind Variable
//                   display_name r
//                   signature_documentation
//                   > val r: float<cm>
//                   documentation
//                   > ```fsharp
//                   > val r: float<cm>
//                   > ```
//                      ^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Circle#
//                              ^ reference local 3
//                                ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                  ^^^^^^ reference scip-dotnet nuget . . Lib/Geometry#scale().(factor)
          | Rectangle (w, h) -> Rectangle (w * factor, h * factor)
//          ^^^^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Rectangle#
//                     ^ definition local 4
//                       kind Variable
//                       display_name w
//                       signature_documentation
//                       > val w: float<cm>
//                       documentation
//                       > ```fsharp
//                       > val w: float<cm>
//                       > ```
//                        ^ definition local 5
//                          kind Variable
//                          display_name h
//                          signature_documentation
//                          > val h: float<cm>
//                          documentation
//                          > ```fsharp
//                          > val h: float<cm>
//                          > ```
//                              ^^^^^^^^^ reference scip-dotnet nuget . . Lib/Shape#Rectangle#
//                                         ^ reference local 4
//                                           ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                             ^^^^^^ reference scip-dotnet nuget . . Lib/Geometry#scale().(factor)
//                                                     ^ reference local 5
//                                                       ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Multiply().
//                                                         ^^^^^^ reference scip-dotnet nuget . . Lib/Geometry#scale().(factor)
          | Point -> Point
//          ^^^^^ reference scip-dotnet nuget . . Lib/Shape#Point.
//                   ^^^^^ reference scip-dotnet nuget . . Lib/Shape#Point.
//                       ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Geometry#
//                       ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Geometry#scale().
  
