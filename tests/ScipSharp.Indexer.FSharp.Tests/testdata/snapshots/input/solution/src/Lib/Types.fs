module Fixture.Lib.Types

open System
open System.Collections.Generic

/// A person.
type Person =
    { Name: string
      mutable Age: int }

    member this.Greeting = "Hello, " + this.Name

/// Something that can greet.
type IGreeter =
    abstract Greet: name: string -> string

[<AbstractClass>]
type Animal(name: string) =
    member _.Name = name
    abstract Sound: unit -> string
    default _.Sound() = "..."

type Dog(name: string) =
    inherit Animal(name)
    let mutable barks = 0
    override _.Sound() =
        barks <- barks + 1
        "Woof"

    member _.Barks = barks

    member _.Fetch(item: string) = item
    member _.Fetch(item: string, times: int) = String.replicate times item

    interface IGreeter with
        member this.Greet name = this.Sound() + " " + name

    interface IDisposable with
        member _.Dispose() = ()

[<Struct>]
type Point2D = { X: float; Y: float }

type Color =
    | Red = 1
    | Green = 2

exception ValidationError of message: string * code: int

type Alias = Dictionary<string, Person>

/// A store with an indexer and an event.
type Store() =
    let items = Dictionary<int, string>()
    let changed = Event<EventHandler, EventArgs>()

    member _.Item
        with get (key: int) = items[key]
        and set (key: int) (value: string) =
            items[key] <- value
            changed.Trigger(null, EventArgs.Empty)

    [<CLIEvent>]
    member _.Changed = changed.Publish

    member val Label = "store" with get, set

    static member Create() = Store()

/// An intrinsic extension: compiled into Store itself.
type Store with
    member this.Count = 0

/// Optional extensions: compiled as static methods of this module.
module Extensions =
    type String with
        member s.Shout() = s.ToUpperInvariant() + "!"

    type Person with
        member p.IsAdult = p.Age >= 18

/// A computation expression builder.
type MaybeBuilder() =
    member _.Bind(value, binder) = Option.bind binder value
    member _.Return value = Some value
    member _.ReturnFrom value = value

let maybe = MaybeBuilder()

[<Literal>]
let DefaultAge = 42

[<CompiledName("MakePerson")>]
let makePerson name = { Name = name; Age = DefaultAge }

let rename (person: Person) newName =
    person.Age <- person.Age + 1
    { person with Name = newName }

let tryAge (person: Person option) =
    maybe {
        let! p = person
        let doubled = p.Age * 2
        return doubled
    }

let generic<'T when 'T: comparison> (items: 'T list) =
    items |> List.sortWith (fun a b -> compare b a)
