#r "nuget: Not.A.Real.Package, 1.0.0"
#load "helpers.fsx"

open System
open Helpers

let target = "build"
printfn "%s" (greet target)
Console.WriteLine(Environment.ProcessorCount)
