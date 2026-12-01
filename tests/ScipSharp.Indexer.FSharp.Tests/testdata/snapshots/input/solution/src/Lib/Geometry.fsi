namespace Fixture.Lib

/// A length in centimetres.
[<Measure>]
type cm

/// A plane shape.
type Shape =
    | Circle of radius: float<cm>
    | Rectangle of width: float<cm> * height: float<cm>
    | Point

module Geometry =
    /// The area of a shape.
    val area: shape: Shape -> float<cm^2>

    /// Scales every dimension of a shape.
    val scale: factor: float -> shape: Shape -> Shape
