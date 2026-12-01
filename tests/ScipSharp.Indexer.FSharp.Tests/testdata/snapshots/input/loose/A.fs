module Loose.A

type Counter() =
    let mutable count = 0
    member _.Increment() = count <- count + 1
    member _.Value = count

let twice f x = f (f x)
