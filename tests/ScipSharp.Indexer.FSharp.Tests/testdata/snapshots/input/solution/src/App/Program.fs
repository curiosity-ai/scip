module Fixture.App.Program

open System
open System.Collections.Generic
open Fixture.Lib
open Fixture.Lib.Types
open Fixture.Lib.Types.Extensions
open Fixture.Lib.Patterns

[<EntryPoint>]
let main argv =
    let shape = Circle 2.0<cm>
    Console.WriteLine(Geometry.area shape)
    Console.WriteLine("hello".Shout())
    Console.WriteLine(42)
    let dog = new Dog("Rex")
    let greeter = dog :> IGreeter
    Console.WriteLine(greeter.Greet "you")
    let person = makePerson "Ada"
    person.Age <- 30
    let store = Store.Create()
    store[1] <- "one"
    store.Label <- "renamed"
    store.Changed.Add(fun _ -> Console.WriteLine "changed")
    let list = List<string>()
    list.Add(describe argv.Length)
    let joined = String.Join(", ", list)
    match bump () with
    | Even -> printfn "%s %b" joined person.IsAdult
    | Odd -> ()
    0
