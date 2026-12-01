  namespace Fixture.Lib
//          ^^^^^^^ definition scip-dotnet nuget . . Fixture/
//                  ^^^ definition scip-dotnet nuget . . Lib/
  
  /// A length in centimetres.
  [<Measure>]
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//  ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
  type cm
//     ^^ definition scip-dotnet nuget . . Lib/cm#
  
  /// A plane shape.
  type Shape =
//     ^^^^^ definition scip-dotnet nuget . . Lib/Shape#
      | Circle of radius: float<cm>
//      ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Circle#
//                ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Circle#radius.
//                        ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                              ^^ reference scip-dotnet nuget . . Lib/cm#
      | Rectangle of width: float<cm> * height: float<cm>
//      ^^^^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#
//                   ^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#width.
//                          ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                ^^ reference scip-dotnet nuget . . Lib/cm#
//                                      ^^^^^^ definition scip-dotnet nuget . . Lib/Shape#Rectangle#height.
//                                              ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                    ^^ reference scip-dotnet nuget . . Lib/cm#
      | Point
//      ^^^^^ definition scip-dotnet nuget . . Lib/Shape#Point.
  
  module Geometry =
//       ^^^^^^^^ definition scip-dotnet nuget . . Lib/Geometry#
      /// The area of a shape.
      val area: shape: Shape -> float<cm^2>
//        ^^^^ definition scip-dotnet nuget . . Lib/Geometry#area().
//                     ^^^^^ reference scip-dotnet nuget . . Lib/Shape#
//                              ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                    ^^ reference scip-dotnet nuget . . Lib/cm#
  
      /// Scales every dimension of a shape.
      val scale: factor: float -> shape: Shape -> Shape
//        ^^^^^ definition scip-dotnet nuget . . Lib/Geometry#scale().
//                       ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                       ^^^^^ reference scip-dotnet nuget . . Lib/Shape#
//                                                ^^^^^ reference scip-dotnet nuget . . Lib/Shape#
  
