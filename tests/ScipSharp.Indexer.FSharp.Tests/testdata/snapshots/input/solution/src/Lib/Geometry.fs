namespace Fixture.Lib

[<Measure>]
type cm

type Shape =
    | Circle of radius: float<cm>
    | Rectangle of width: float<cm> * height: float<cm>
    | Point

module Geometry =
    let area shape =
        match shape with
        | Circle r -> System.Math.PI * r * r
        | Rectangle (w, h) -> w * h
        | Point -> 0.0<cm^2>

    let scale factor shape =
        match shape with
        | Circle r -> Circle (r * factor)
        | Rectangle (w, h) -> Rectangle (w * factor, h * factor)
        | Point -> Point
