module Fixture.Lib.Patterns

/// A total active pattern.
let (|Even|Odd|) n = if n % 2 = 0 then Even else Odd

/// A partial active pattern.
let (|Positive|_|) n = if n > 0 then Some n else None

let describe n =
    match n with
    | Positive p & Even -> sprintf "positive even %d" p
    | Even -> "even"
    | Odd -> "odd"

let mutable counter = 0

let bump () =
    counter <- counter + 1
    counter
