//⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#
  module Fixture.Lib.Patterns
//       ^^^^^^^ reference scip-dotnet nuget . . Fixture/
//               ^^^ reference scip-dotnet nuget . . Lib/
//                   ^^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#
//                            kind Module
//                            display_name Patterns
//                            signature_documentation
//                            > module Patterns
//                            > 
//                            > from Fixture.Lib
//                            documentation
//                            > ```fsharp
//                            > module Patterns
//                            > 
//                            > from Fixture.Lib
//                            > ```
  
  /// A total active pattern.
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().
  let (|Even|Odd|) n = if n % 2 = 0 then Even else Odd
//     ^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().
//                kind Pattern
//                display_name (|Even|Odd|)
//                signature_documentation
//                > val (|Even|Odd|) : n: int -> Choice<unit,unit>
//                documentation
//                > ```fsharp
//                > val (|Even|Odd|) : n: int -> Choice<unit,unit>
//                > ```
//                documentation
//                > <summary>
//                >  A total active pattern.
//                > </summary>
//      ^^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Even.
//           kind Pattern
//           display_name Even
//           signature_documentation
//           > active pattern result Even: int -> Choice<unit,unit>
//           documentation
//           > ```fsharp
//           > active pattern result Even: int -> Choice<unit,unit>
//           > ```
//           ^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Odd.
//               kind Pattern
//               display_name Odd
//               signature_documentation
//               > active pattern result Odd: int -> Choice<unit,unit>
//               documentation
//               > ```fsharp
//               > active pattern result Odd: int -> Choice<unit,unit>
//               > ```
//                 ^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().(n)
//                   kind Parameter
//                   display_name n
//                   signature_documentation
//                   > val n: int
//                   documentation
//                   > ```fsharp
//                   > val n: int
//                   > ```
//                        ^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().(n)
//                          ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Modulus().
//                              ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Equality().
//                                       ^^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Even.
//                                            kind Pattern
//                                            display_name Even
//                                            signature_documentation
//                                            > active pattern result Even: int -> Choice<unit,unit>
//                                            documentation
//                                            > ```fsharp
//                                            > active pattern result Even: int -> Choice<unit,unit>
//                                            > ```
//                                                 ^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Odd.
//                                                     kind Pattern
//                                                     display_name Odd
//                                                     signature_documentation
//                                                     > active pattern result Odd: int -> Choice<unit,unit>
//                                                     documentation
//                                                     > ```fsharp
//                                                     > active pattern result Odd: int -> Choice<unit,unit>
//                                                     > ```
//                                                   ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().
  
  /// A partial active pattern.
//     ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().
  let (|Positive|_|) n = if n > 0 then Some n else None
//     ^^^^^^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().
//                  kind Pattern
//                  display_name (|Positive|_|)
//                  signature_documentation
//                  > val (|Positive|_|) : n: int -> int option
//                  documentation
//                  > ```fsharp
//                  > val (|Positive|_|) : n: int -> int option
//                  > ```
//                  documentation
//                  > <summary>
//                  >  A partial active pattern.
//                  > </summary>
//      ^^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().Positive.
//               kind Pattern
//               display_name Positive
//               signature_documentation
//               > active pattern result Positive: int -> int option
//               documentation
//               > ```fsharp
//               > active pattern result Positive: int -> int option
//               > ```
//                   ^ definition scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().(n)
//                     kind Parameter
//                     display_name n
//                     signature_documentation
//                     > val n: int
//                     documentation
//                     > ```fsharp
//                     > val n: int
//                     > ```
//                          ^ reference scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().(n)
//                            ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_GreaterThan().
//                                     ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/FSharpOption#Some.
//                                          ^ reference scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().(n)
//                                                 ^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/FSharpOption#None.
//                                                    ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#describe().
  let describe n =
//    ^^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#describe().
//             kind Function
//             display_name describe
//             signature_documentation
//             > val describe: n: int -> string
//             documentation
//             > ```fsharp
//             > val describe: n: int -> string
//             > ```
//             ^ definition scip-dotnet nuget . . Lib/Patterns#describe().(n)
//               kind Parameter
//               display_name n
//               signature_documentation
//               > val n: int
//               documentation
//               > ```fsharp
//               > val n: int
//               > ```
      match n with
//          ^ reference scip-dotnet nuget . . Lib/Patterns#describe().(n)
      | Positive p & Even -> sprintf "positive even %d" p
//      ^^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Positive|_|`().Positive.
//               ^ definition local 0
//                 kind Variable
//                 display_name p
//                 signature_documentation
//                 > val p: int
//                 documentation
//                 > ```fsharp
//                 > val p: int
//                 > ```
//                   ^^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Even.
//                           ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/ExtraTopLevelOperators#PrintFormatToString().
//                                                      ^ reference local 0
      | Even -> "even"
//      ^^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Even.
      | Odd -> "odd"
//      ^^^ reference scip-dotnet nuget . . Lib/Patterns#`|Even|Odd|`().Odd.
//                 ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#describe().
  
//            ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#counter.
  let mutable counter = 0
//            ^^^^^^^ definition scip-dotnet nuget . . Lib/Patterns#counter.
//                    kind Value
//                    display_name counter
//                    signature_documentation
//                    > val mutable counter: int
//                    documentation
//                    > ```fsharp
//                    > val mutable counter: int
//                    > ```
//                      ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#counter.
  
//    ⌄ enclosing_range_start scip-dotnet nuget . . Lib/Patterns#bump().
  let bump () =
//    ^^^^ definition scip-dotnet nuget . . Lib/Patterns#bump().
//         kind Function
//         display_name bump
//         signature_documentation
//         > val bump: unit -> int
//         documentation
//         > ```fsharp
//         > val bump: unit -> int
//         > ```
      counter <- counter + 1
//    ^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#counter.
//               ^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#counter.
//                       ^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/Operators#op_Addition().
      counter
//    ^^^^^^^ reference scip-dotnet nuget . . Lib/Patterns#counter.
//          ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#
//          ⌃ enclosing_range_end scip-dotnet nuget . . Lib/Patterns#bump().
  
