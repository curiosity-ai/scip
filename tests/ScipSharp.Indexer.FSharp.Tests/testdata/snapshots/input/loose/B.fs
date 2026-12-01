module Loose.B

open Loose.A

let run () =
    let counter = Counter()
    counter.Increment()
    twice (fun x -> x + 1) counter.Value
