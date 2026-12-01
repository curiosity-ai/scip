  namespace FSharp.UMX
//          ^^^^^^ reference scip-dotnet nuget . . FSharp/
//                 ^^^ definition scip-dotnet nuget . . UMX/
//                     kind Namespace
//                     display_name UMX
//                     signature_documentation
//                     > namespace FSharp.UMX
//                     documentation
//                     > ```fsharp
//                     > namespace FSharp.UMX
//                     > ```
  
  // Units of Measure extensions
  // Provides a mechanism for extending units of measure to non-numeric primitives
  
  #nowarn "42"
  
  open System
//     ^^^^^^ reference scip-dotnet nuget . . System/
  
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/bool#
  [<MeasureAnnotatedAbbreviation>] type bool<[<Measure>] 'm> = bool
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^ definition scip-dotnet nuget . . UMX/bool#
//                                           kind Class
//                                           display_name bool
//                                           signature_documentation
//                                           > type bool<'m> =
//                                           >   bool
//                                           documentation
//                                           > ```fsharp
//                                           > type bool<'m> =
//                                           >   bool
//                                           > ```
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                       ^^ reference local 0
//                                                             ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Boolean#
//                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/bool#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/byte#
  [<MeasureAnnotatedAbbreviation>] type byte<[<Measure>] 'm> = byte
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^ definition scip-dotnet nuget . . UMX/byte#
//                                           kind Class
//                                           display_name byte
//                                           signature_documentation
//                                           > type byte<'m> =
//                                           >   byte
//                                           documentation
//                                           > ```fsharp
//                                           > type byte<'m> =
//                                           >   byte
//                                           > ```
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanParsable# implementation
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                       ^^ reference local 1
//                                                             ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Byte#
//                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/byte#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/uint64#
  [<MeasureAnnotatedAbbreviation>] type uint64<[<Measure>] 'm> = uint64
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^^^ definition scip-dotnet nuget . . UMX/uint64#
//                                             kind Class
//                                             display_name uint64
//                                             signature_documentation
//                                             > type uint64<'m> =
//                                             >   uint64
//                                             documentation
//                                             > ```fsharp
//                                             > type uint64<'m> =
//                                             >   uint64
//                                             > ```
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanParsable# implementation
//                                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^ reference local 2
//                                                               ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/UInt64#
//                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/uint64#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/Guid#
  [<MeasureAnnotatedAbbreviation>] type Guid<[<Measure>] 'm> = Guid
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^ definition scip-dotnet nuget . . UMX/Guid#
//                                           kind Class
//                                           display_name Guid
//                                           signature_documentation
//                                           > type Guid<'m> =
//                                           >   Guid
//                                           documentation
//                                           > ```fsharp
//                                           > type Guid<'m> =
//                                           >   Guid
//                                           > ```
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                           relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanParsable# implementation
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                             ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                       ^^ reference local 3
//                                                             ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Guid#
//                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Guid#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/string#
  [<MeasureAnnotatedAbbreviation>] type string<[<Measure>] 'm> = string
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^^^ definition scip-dotnet nuget . . UMX/string#
//                                             kind Class
//                                             display_name string
//                                             signature_documentation
//                                             > type string<'m> =
//                                             >   string
//                                             documentation
//                                             > ```fsharp
//                                             > type string<'m> =
//                                             >   string
//                                             > ```
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 Collections/IEnumerable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 Generic/IEnumerable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ICloneable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                             relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^ reference local 4
//                                                               ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/string#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/TimeSpan#
  [<MeasureAnnotatedAbbreviation>] type TimeSpan<[<Measure>] 'm> = TimeSpan
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^^^^^ definition scip-dotnet nuget . . UMX/TimeSpan#
//                                               kind Class
//                                               display_name TimeSpan
//                                               signature_documentation
//                                               > type TimeSpan<'m> =
//                                               >   TimeSpan
//                                               documentation
//                                               > ```fsharp
//                                               > type TimeSpan<'m> =
//                                               >   TimeSpan
//                                               > ```
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                           ^^ reference local 5
//                                                                 ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/TimeSpan#
//                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/TimeSpan#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/DateTime#
  [<MeasureAnnotatedAbbreviation>] type DateTime<[<Measure>] 'm> = DateTime
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^^^^^ definition scip-dotnet nuget . . UMX/DateTime#
//                                               kind Class
//                                               display_name DateTime
//                                               signature_documentation
//                                               > type DateTime<'m> =
//                                               >   DateTime
//                                               documentation
//                                               > ```fsharp
//                                               > type DateTime<'m> =
//                                               >   DateTime
//                                               > ```
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 Serialization/ISerializable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IConvertible# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                               relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                           ^^ reference local 6
//                                                                 ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTime#
//                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/DateTime#
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/DateTimeOffset#
  [<MeasureAnnotatedAbbreviation>] type DateTimeOffset<[<Measure>] 'm> = DateTimeOffset
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAnnotatedAbbreviationAttribute#`.ctor`().
//                                      ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . UMX/DateTimeOffset#
//                                                     kind Class
//                                                     display_name DateTimeOffset
//                                                     signature_documentation
//                                                     > type DateTimeOffset<'m> =
//                                                     >   DateTimeOffset
//                                                     documentation
//                                                     > ```fsharp
//                                                     > type DateTimeOffset<'m> =
//                                                     >   DateTimeOffset
//                                                     > ```
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 Serialization/IDeserializationCallback# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 Serialization/ISerializable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IComparable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IEquatable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IFormattable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IParsable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanFormattable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/ISpanParsable# implementation
//                                                     relationship scip-dotnet nuget System.Runtime 11.0.0.0 System/IUtf8SpanFormattable# implementation
//                                                       ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                       ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                                 ^^ reference local 7
//                                                                       ^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTimeOffset#
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/DateTimeOffset#
  
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/Unsafe#
  module private Unsafe =
//               ^^^^^^ definition scip-dotnet nuget . . UMX/Unsafe#
//                      kind Module
//                      display_name Unsafe
//                      signature_documentation
//                      > module Unsafe
//                      > 
//                      > from FSharp.UMX
//                      documentation
//                      > ```fsharp
//                      > module Unsafe
//                      > 
//                      > from FSharp.UMX
//                      > ```
//               ⌄ enclosing_range_start scip-dotnet nuget . . UMX/Unsafe#cast().
      let inline cast<'a, 'b> (a : 'a) : 'b =
//               ^^^^ definition scip-dotnet nuget . . UMX/Unsafe#cast().
//                    kind Function
//                    display_name cast
//                    signature_documentation
//                    > val private cast: a: 'a -> 'b
//                    documentation
//                    > ```fsharp
//                    > val private cast: a: 'a -> 'b
//                    > ```
//                    ^^ reference local 8
//                        ^^ reference local 9
//                             ^ definition scip-dotnet nuget . . UMX/Unsafe#cast().(a)
//                               kind Parameter
//                               display_name a
//                               signature_documentation
//                               > val a: 'a
//                               documentation
//                               > ```fsharp
//                               > val a: 'a
//                               > ```
//                                 ^^ reference local 8
//                                       ^^ reference local 9
  #if !FABLE_COMPILER
          (# "" a : 'b #)
//              ^ reference scip-dotnet nuget . . UMX/Unsafe#cast().(a)
//                  ^^ reference local 9
//                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Unsafe#
//                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Unsafe#cast().
  #else
          unbox<'b> a
  #endif
  
//     ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#
  type UMX =
//     ^^^ definition scip-dotnet nuget . . UMX/UMX#
//         kind Class
//         display_name UMX
//         signature_documentation
//         > type UMX =
//         >   static member cast: x: DateTimeOffset<'m1> -> DateTimeOffset<'m2> + 13 overloads
//         >   static member tag: x: DateTimeOffset -> DateTimeOffset<'m> + 13 overloads
//         >   static member untag: x: DateTimeOffset<'m> -> DateTimeOffset + 13 overloads
//         documentation
//         > ```fsharp
//         > type UMX =
//         >   static member cast: x: DateTimeOffset<'m1> -> DateTimeOffset<'m2> + 13 overloads
//         >   static member tag: x: DateTimeOffset -> DateTimeOffset<'m> + 13 overloads
//         >   static member untag: x: DateTimeOffset<'m> -> DateTimeOffset + 13 overloads
//         > ```
  
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag().
      static member inline tag<[<Measure>]'m> (x : bool) : bool<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag().
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: bool -> bool<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: bool -> bool<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 10
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag().(x)
//                                               kind Parameter
//                                               display_name x
//                                               signature_documentation
//                                               > val x: bool
//                                               documentation
//                                               > ```fsharp
//                                               > val x: bool
//                                               > ```
//                                                 ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Boolean#
//                                                         ^^^^ reference scip-dotnet nuget . . UMX/bool#
//                                                              ^^ reference local 10
//                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#tag().(x)
//                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag().
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+1).
      static member inline tag<[<Measure>]'m> (x : byte) : byte<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+1).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: byte -> byte<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: byte -> byte<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 11
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+1).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: byte
//                                               documentation
//                                               > ```fsharp
//                                               > val x: byte
//                                               > ```
//                                                 ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Byte#
//                                                         ^^^^ reference scip-dotnet nuget . . UMX/byte#
//                                                              ^^ reference local 11
//                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#tag(+1).(x)
//                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+1).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+2).
      static member inline tag<[<Measure>]'m> (x : int) : int<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+2).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: int -> int<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: int -> int<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 12
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+2).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: int
//                                               documentation
//                                               > ```fsharp
//                                               > val x: int
//                                               > ```
//                                                 ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                        ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                            ^^ reference local 12
//                                                                  ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                         ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                              ^ reference scip-dotnet nuget . . UMX/UMX#tag(+2).(x)
//                                                                              ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+2).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+3).
      static member inline tag<[<Measure>]'m> (x : int16) : int16<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+3).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: int16 -> int16<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: int16 -> int16<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 13
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+3).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: int16
//                                               documentation
//                                               > ```fsharp
//                                               > val x: int16
//                                               > ```
//                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                          ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                                ^^ reference local 13
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#tag(+3).(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+3).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+4).
      static member inline tag<[<Measure>]'m> (x : int64) : int64<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+4).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: int64 -> int64<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: int64 -> int64<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 14
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+4).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: int64
//                                               documentation
//                                               > ```fsharp
//                                               > val x: int64
//                                               > ```
//                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                          ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                                ^^ reference local 14
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#tag(+4).(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+4).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+5).
      static member inline tag<[<Measure>]'m> (x : uint64) : uint64<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+5).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: uint64 -> uint64<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: uint64 -> uint64<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 15
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+5).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: uint64
//                                               documentation
//                                               > ```fsharp
//                                               > val x: uint64
//                                               > ```
//                                                 ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/UInt64#
//                                                           ^^^^^^ reference scip-dotnet nuget . . UMX/uint64#
//                                                                  ^^ reference local 15
//                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#tag(+5).(x)
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+5).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+6).
      static member inline tag<[<Measure>]'m> (x : float32) : float32<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+6).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: float32 -> float32<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: float32 -> float32<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 16
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+6).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: float32
//                                               documentation
//                                               > ```fsharp
//                                               > val x: float32
//                                               > ```
//                                                 ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                            ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                                    ^^ reference local 16
//                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#tag(+6).(x)
//                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+6).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+7).
      static member inline tag<[<Measure>]'m> (x : float) : float<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+7).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: float -> float<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: float -> float<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 17
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+7).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: float
//                                               documentation
//                                               > ```fsharp
//                                               > val x: float
//                                               > ```
//                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                          ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                                ^^ reference local 17
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#tag(+7).(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+7).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+8).
      static member inline tag<[<Measure>]'m> (x : decimal) : decimal<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+8).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: decimal -> decimal<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: decimal -> decimal<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 18
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+8).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: decimal
//                                               documentation
//                                               > ```fsharp
//                                               > val x: decimal
//                                               > ```
//                                                 ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                            ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                                    ^^ reference local 18
//                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#tag(+8).(x)
//                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+8).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+9).
      static member inline tag<[<Measure>]'m> (x : Guid) : Guid<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+9).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: Guid -> Guid<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: Guid -> Guid<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 19
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+9).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: Guid
//                                               documentation
//                                               > ```fsharp
//                                               > val x: Guid
//                                               > ```
//                                                 ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Guid#
//                                                         ^^^^ reference scip-dotnet nuget . . UMX/Guid#
//                                                              ^^ reference local 19
//                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#tag(+9).(x)
//                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+9).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+10).
      static member inline tag<[<Measure>]'m> (x : string) : string<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+10).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: string -> string<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: string -> string<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 20
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+10).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: string
//                                               documentation
//                                               > ```fsharp
//                                               > val x: string
//                                               > ```
//                                                 ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                                           ^^^^^^ reference scip-dotnet nuget . . UMX/string#
//                                                                  ^^ reference local 20
//                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#tag(+10).(x)
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+10).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+11).
      static member inline tag<[<Measure>]'m> (x : TimeSpan) : TimeSpan<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+11).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: TimeSpan -> TimeSpan<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: TimeSpan -> TimeSpan<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 21
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+11).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: TimeSpan
//                                               documentation
//                                               > ```fsharp
//                                               > val x: TimeSpan
//                                               > ```
//                                                 ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/TimeSpan#
//                                                             ^^^^^^^^ reference scip-dotnet nuget . . UMX/TimeSpan#
//                                                                      ^^ reference local 21
//                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#tag(+11).(x)
//                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+11).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+12).
      static member inline tag<[<Measure>]'m> (x : DateTime) : DateTime<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+12).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: DateTime -> DateTime<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: DateTime -> DateTime<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 22
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+12).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: DateTime
//                                               documentation
//                                               > ```fsharp
//                                               > val x: DateTime
//                                               > ```
//                                                 ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTime#
//                                                             ^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTime#
//                                                                      ^^ reference local 22
//                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#tag(+12).(x)
//                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+12).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#tag(+13).
      static member inline tag<[<Measure>]'m> (x : DateTimeOffset) : DateTimeOffset<'m> = Unsafe.cast x
//                         ^^^ definition scip-dotnet nuget . . UMX/UMX#tag(+13).
//                             kind StaticMethod
//                             display_name tag
//                             signature_documentation
//                             > static member UMX.tag: x: DateTimeOffset -> DateTimeOffset<'m>
//                             documentation
//                             > ```fsharp
//                             > static member UMX.tag: x: DateTimeOffset -> DateTimeOffset<'m>
//                             > ```
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                               ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                        ^^ reference local 23
//                                             ^ definition scip-dotnet nuget . . UMX/UMX#tag(+13).(x)
//                                               kind Variable
//                                               display_name x
//                                               signature_documentation
//                                               > val x: DateTimeOffset
//                                               documentation
//                                               > ```fsharp
//                                               > val x: DateTimeOffset
//                                               > ```
//                                                 ^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTimeOffset#
//                                                                   ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTimeOffset#
//                                                                                  ^^ reference local 23
//                                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#tag(+13).(x)
//                                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#tag(+13).
  
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag().
      static member inline untag<[<Measure>]'m> (x : bool<'m>) : bool = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag().
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: bool<'m> -> bool
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: bool<'m> -> bool
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 24
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag().(x)
//                                                 kind Parameter
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: bool<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: bool<'m>
//                                                 > ```
//                                                   ^^^^ reference scip-dotnet nuget . . UMX/bool#
//                                                        ^^ reference local 24
//                                                               ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Boolean#
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#untag().(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag().
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+1).
      static member inline untag<[<Measure>]'m> (x : byte<'m>) : byte = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+1).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: byte<'m> -> byte
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: byte<'m> -> byte
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 25
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+1).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: byte<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: byte<'m>
//                                                 > ```
//                                                   ^^^^ reference scip-dotnet nuget . . UMX/byte#
//                                                        ^^ reference local 25
//                                                               ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Byte#
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#untag(+1).(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+1).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+2).
      static member inline untag<[<Measure>]'m> (x : int<'m>) : int = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+2).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: int<'m> -> int
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: int<'m> -> int
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 26
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+2).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: int<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: int<'m>
//                                                 > ```
//                                                   ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                       ^^ reference local 26
//                                                              ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#untag(+2).(x)
//                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+2).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+3).
      static member inline untag<[<Measure>]'m> (x : int16<'m>) : int16 = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+3).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: int16<'m> -> int16
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: int16<'m> -> int16
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 27
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+3).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: int16<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: int16<'m>
//                                                 > ```
//                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                         ^^ reference local 27
//                                                                ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#untag(+3).(x)
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+3).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+4).
      static member inline untag<[<Measure>]'m> (x : int64<'m>) : int64 = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+4).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: int64<'m> -> int64
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: int64<'m> -> int64
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 28
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+4).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: int64<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: int64<'m>
//                                                 > ```
//                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                         ^^ reference local 28
//                                                                ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#untag(+4).(x)
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+4).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+5).
      static member inline untag<[<Measure>]'m> (x : uint64<'m>) : uint64 = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+5).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: uint64<'m> -> uint64
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: uint64<'m> -> uint64
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 29
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+5).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: uint64<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: uint64<'m>
//                                                 > ```
//                                                   ^^^^^^ reference scip-dotnet nuget . . UMX/uint64#
//                                                          ^^ reference local 29
//                                                                 ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/UInt64#
//                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#untag(+5).(x)
//                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+5).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+6).
      static member inline untag<[<Measure>]'m> (x : float32<'m>) : float32 = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+6).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: float32<'m> -> float32
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: float32<'m> -> float32
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 30
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+6).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: float32<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: float32<'m>
//                                                 > ```
//                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                           ^^ reference local 30
//                                                                  ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#untag(+6).(x)
//                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+6).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+7).
      static member inline untag<[<Measure>]'m> (x : float<'m>) : float = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+7).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: float<'m> -> float
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: float<'m> -> float
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 31
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+7).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: float<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: float<'m>
//                                                 > ```
//                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                         ^^ reference local 31
//                                                                ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                                        ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                               ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                    ^ reference scip-dotnet nuget . . UMX/UMX#untag(+7).(x)
//                                                                                    ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+7).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+8).
      static member inline untag<[<Measure>]'m> (x : decimal<'m>) : decimal = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+8).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: decimal<'m> -> decimal
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: decimal<'m> -> decimal
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 32
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+8).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: decimal<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: decimal<'m>
//                                                 > ```
//                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                           ^^ reference local 32
//                                                                  ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#untag(+8).(x)
//                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+8).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+9).
      static member inline untag<[<Measure>]'m> (x : Guid<'m>) : Guid = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+9).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: Guid<'m> -> Guid
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: Guid<'m> -> Guid
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 33
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+9).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: Guid<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: Guid<'m>
//                                                 > ```
//                                                   ^^^^ reference scip-dotnet nuget . . UMX/Guid#
//                                                        ^^ reference local 33
//                                                               ^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Guid#
//                                                                      ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                             ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                  ^ reference scip-dotnet nuget . . UMX/UMX#untag(+9).(x)
//                                                                                  ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+9).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+10).
      static member inline untag<[<Measure>]'m> (x : string<'m>) : string = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+10).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: string<'m> -> string
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: string<'m> -> string
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 34
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+10).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: string<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: string<'m>
//                                                 > ```
//                                                   ^^^^^^ reference scip-dotnet nuget . . UMX/string#
//                                                          ^^ reference local 34
//                                                                 ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#
//                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#untag(+10).(x)
//                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+10).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+11).
      static member inline untag<[<Measure>]'m> (x : TimeSpan<'m>) : TimeSpan = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+11).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: TimeSpan<'m> -> TimeSpan
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: TimeSpan<'m> -> TimeSpan
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 35
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+11).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: TimeSpan<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: TimeSpan<'m>
//                                                 > ```
//                                                   ^^^^^^^^ reference scip-dotnet nuget . . UMX/TimeSpan#
//                                                            ^^ reference local 35
//                                                                   ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/TimeSpan#
//                                                                              ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                     ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                          ^ reference scip-dotnet nuget . . UMX/UMX#untag(+11).(x)
//                                                                                          ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+11).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+12).
      static member inline untag<[<Measure>]'m> (x : DateTime<'m>) : DateTime = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+12).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: DateTime<'m> -> DateTime
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: DateTime<'m> -> DateTime
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 36
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+12).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: DateTime<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: DateTime<'m>
//                                                 > ```
//                                                   ^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTime#
//                                                            ^^ reference local 36
//                                                                   ^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTime#
//                                                                              ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                     ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                          ^ reference scip-dotnet nuget . . UMX/UMX#untag(+12).(x)
//                                                                                          ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+12).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#untag(+13).
      static member inline untag<[<Measure>]'m> (x : DateTimeOffset<'m>) : DateTimeOffset = Unsafe.cast x
//                         ^^^^^ definition scip-dotnet nuget . . UMX/UMX#untag(+13).
//                               kind StaticMethod
//                               display_name untag
//                               signature_documentation
//                               > static member UMX.untag: x: DateTimeOffset<'m> -> DateTimeOffset
//                               documentation
//                               > ```fsharp
//                               > static member UMX.untag: x: DateTimeOffset<'m> -> DateTimeOffset
//                               > ```
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                 ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                          ^^ reference local 37
//                                               ^ definition scip-dotnet nuget . . UMX/UMX#untag(+13).(x)
//                                                 kind Variable
//                                                 display_name x
//                                                 signature_documentation
//                                                 > val x: DateTimeOffset<'m>
//                                                 documentation
//                                                 > ```fsharp
//                                                 > val x: DateTimeOffset<'m>
//                                                 > ```
//                                                   ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTimeOffset#
//                                                                  ^^ reference local 37
//                                                                         ^^^^^^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/DateTimeOffset#
//                                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#untag(+13).(x)
//                                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#untag(+13).
  
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast().
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : bool<'m1>) : bool<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast().
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: bool<'m1> -> bool<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: bool<'m1> -> bool<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 38
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 39
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast().(x)
//                                                                 kind Parameter
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: bool<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: bool<'m1>
//                                                                 > ```
//                                                                   ^^^^ reference scip-dotnet nuget . . UMX/bool#
//                                                                        ^^^ reference local 38
//                                                                                ^^^^ reference scip-dotnet nuget . . UMX/bool#
//                                                                                     ^^^ reference local 39
//                                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#cast().(x)
//                                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast().
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+1).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : byte<'m1>) : byte<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+1).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: byte<'m1> -> byte<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: byte<'m1> -> byte<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 40
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 41
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+1).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: byte<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: byte<'m1>
//                                                                 > ```
//                                                                   ^^^^ reference scip-dotnet nuget . . UMX/byte#
//                                                                        ^^^ reference local 40
//                                                                                ^^^^ reference scip-dotnet nuget . . UMX/byte#
//                                                                                     ^^^ reference local 41
//                                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#cast(+1).(x)
//                                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+1).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+2).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : int<'m1>) : int<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+2).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: int<'m1> -> int<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: int<'m1> -> int<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 42
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 43
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+2).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: int<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: int<'m1>
//                                                                 > ```
//                                                                   ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                                       ^^^ reference local 42
//                                                                               ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int32#
//                                                                                   ^^^ reference local 43
//                                                                                          ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                 ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                      ^ reference scip-dotnet nuget . . UMX/UMX#cast(+2).(x)
//                                                                                                      ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+2).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+3).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : int16<'m1>) : int16<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+3).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: int16<'m1> -> int16<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: int16<'m1> -> int16<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 44
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 45
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+3).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: int16<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: int16<'m1>
//                                                                 > ```
//                                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                                         ^^^ reference local 44
//                                                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int16#
//                                                                                       ^^^ reference local 45
//                                                                                              ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                     ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                          ^ reference scip-dotnet nuget . . UMX/UMX#cast(+3).(x)
//                                                                                                          ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+3).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+4).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : int64<'m1>) : int64<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+4).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: int64<'m1> -> int64<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: int64<'m1> -> int64<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 46
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 47
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+4).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: int64<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: int64<'m1>
//                                                                 > ```
//                                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                                         ^^^ reference local 46
//                                                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Int64#
//                                                                                       ^^^ reference local 47
//                                                                                              ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                     ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                          ^ reference scip-dotnet nuget . . UMX/UMX#cast(+4).(x)
//                                                                                                          ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+4).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+5).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : uint64<'m1>) : uint64<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+5).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: uint64<'m1> -> uint64<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: uint64<'m1> -> uint64<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 48
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 49
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+5).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: uint64<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: uint64<'m1>
//                                                                 > ```
//                                                                   ^^^^^^ reference scip-dotnet nuget . . UMX/uint64#
//                                                                          ^^^ reference local 48
//                                                                                  ^^^^^^ reference scip-dotnet nuget . . UMX/uint64#
//                                                                                         ^^^ reference local 49
//                                                                                                ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                       ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                            ^ reference scip-dotnet nuget . . UMX/UMX#cast(+5).(x)
//                                                                                                            ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+5).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+6).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : float<'m1>) : float<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+6).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: float<'m1> -> float<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: float<'m1> -> float<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 50
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 51
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+6).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: float<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: float<'m1>
//                                                                 > ```
//                                                                   ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                                         ^^^ reference local 50
//                                                                                 ^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Double#
//                                                                                       ^^^ reference local 51
//                                                                                              ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                     ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                          ^ reference scip-dotnet nuget . . UMX/UMX#cast(+6).(x)
//                                                                                                          ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+6).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+7).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : float32<'m1>) : float32<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+7).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: float32<'m1> -> float32<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: float32<'m1> -> float32<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 52
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 53
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+7).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: float32<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: float32<'m1>
//                                                                 > ```
//                                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                                           ^^^ reference local 52
//                                                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Single#
//                                                                                           ^^^ reference local 53
//                                                                                                  ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                         ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                              ^ reference scip-dotnet nuget . . UMX/UMX#cast(+7).(x)
//                                                                                                              ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+7).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+8).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : decimal<'m1>) : decimal<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+8).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: decimal<'m1> -> decimal<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: decimal<'m1> -> decimal<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 54
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 55
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+8).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: decimal<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: decimal<'m1>
//                                                                 > ```
//                                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                                           ^^^ reference local 54
//                                                                                   ^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/Decimal#
//                                                                                           ^^^ reference local 55
//                                                                                                  ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                         ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                              ^ reference scip-dotnet nuget . . UMX/UMX#cast(+8).(x)
//                                                                                                              ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+8).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+9).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : Guid<'m1>) : Guid<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+9).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: Guid<'m1> -> Guid<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: Guid<'m1> -> Guid<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 56
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 57
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+9).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: Guid<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: Guid<'m1>
//                                                                 > ```
//                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Guid#
//                                                                        ^^^ reference local 56
//                                                                                ^^^^ reference scip-dotnet nuget . . UMX/Guid#
//                                                                                     ^^^ reference local 57
//                                                                                            ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                   ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                        ^ reference scip-dotnet nuget . . UMX/UMX#cast(+9).(x)
//                                                                                                        ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+9).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+10).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : string<'m1>) : string<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+10).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: string<'m1> -> string<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: string<'m1> -> string<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 58
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 59
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+10).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: string<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: string<'m1>
//                                                                 > ```
//                                                                   ^^^^^^ reference scip-dotnet nuget . . UMX/string#
//                                                                          ^^^ reference local 58
//                                                                                  ^^^^^^ reference scip-dotnet nuget . . UMX/string#
//                                                                                         ^^^ reference local 59
//                                                                                                ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                       ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                            ^ reference scip-dotnet nuget . . UMX/UMX#cast(+10).(x)
//                                                                                                            ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+10).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+11).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : TimeSpan<'m1>) : TimeSpan<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+11).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: TimeSpan<'m1> -> TimeSpan<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: TimeSpan<'m1> -> TimeSpan<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 60
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 61
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+11).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: TimeSpan<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: TimeSpan<'m1>
//                                                                 > ```
//                                                                   ^^^^^^^^ reference scip-dotnet nuget . . UMX/TimeSpan#
//                                                                            ^^^ reference local 60
//                                                                                    ^^^^^^^^ reference scip-dotnet nuget . . UMX/TimeSpan#
//                                                                                             ^^^ reference local 61
//                                                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#cast(+11).(x)
//                                                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+11).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+12).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : DateTime<'m1>) : DateTime<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+12).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: DateTime<'m1> -> DateTime<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: DateTime<'m1> -> DateTime<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 62
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 63
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+12).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: DateTime<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: DateTime<'m1>
//                                                                 > ```
//                                                                   ^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTime#
//                                                                            ^^^ reference local 62
//                                                                                    ^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTime#
//                                                                                             ^^^ reference local 63
//                                                                                                    ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                           ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                                ^ reference scip-dotnet nuget . . UMX/UMX#cast(+12).(x)
//                                                                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+12).
//                         ⌄ enclosing_range_start scip-dotnet nuget . . UMX/UMX#cast(+13).
      static member inline cast<[<Measure>]'m1, [<Measure>]'m2> (x : DateTimeOffset<'m1>) : DateTimeOffset<'m2> = Unsafe.cast x
//                         ^^^^ definition scip-dotnet nuget . . UMX/UMX#cast(+13).
//                              kind StaticMethod
//                              display_name cast
//                              signature_documentation
//                              > static member UMX.cast: x: DateTimeOffset<'m1> -> DateTimeOffset<'m2>
//                              documentation
//                              > ```fsharp
//                              > static member UMX.cast: x: DateTimeOffset<'m1> -> DateTimeOffset<'m2>
//                              > ```
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                         ^^^ reference local 64
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#
//                                                ^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/MeasureAttribute#`.ctor`().
//                                                         ^^^ reference local 65
//                                                               ^ definition scip-dotnet nuget . . UMX/UMX#cast(+13).(x)
//                                                                 kind Variable
//                                                                 display_name x
//                                                                 signature_documentation
//                                                                 > val x: DateTimeOffset<'m1>
//                                                                 documentation
//                                                                 > ```fsharp
//                                                                 > val x: DateTimeOffset<'m1>
//                                                                 > ```
//                                                                   ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTimeOffset#
//                                                                                  ^^^ reference local 64
//                                                                                          ^^^^^^^^^^^^^^ reference scip-dotnet nuget . . UMX/DateTimeOffset#
//                                                                                                         ^^^ reference local 65
//                                                                                                                ^^^^^^ reference scip-dotnet nuget . . UMX/Unsafe#
//                                                                                                                       ^^^^ reference scip-dotnet nuget . . UMX/Unsafe#cast().
//                                                                                                                            ^ reference scip-dotnet nuget . . UMX/UMX#cast(+13).(x)
//                                                                                                                            ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#
//                                                                                                                            ⌃ enclosing_range_end scip-dotnet nuget . . UMX/UMX#cast(+13).
  
  
//⌄ enclosing_range_start scip-dotnet nuget . . UMX/Operators#
  [<AutoOpen>]
//  ^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/AutoOpenAttribute#
//  ^^^^^^^^ reference scip-dotnet nuget FSharp.Core 11.0.0.0 Core/AutoOpenAttribute#`.ctor`(+1).
  module Operators =
//       ^^^^^^^^^ definition scip-dotnet nuget . . UMX/Operators#
//                 kind Module
//                 display_name Operators
//                 signature_documentation
//                 > module Operators
//                 > 
//                 > from FSharp.UMX
//                 documentation
//                 > ```fsharp
//                 > module Operators
//                 > 
//                 > from FSharp.UMX
//                 > ```
  
//                     ⌄ enclosing_range_start scip-dotnet nuget . . UMX/Operators#_cast().
    let inline private _cast< ^TC, ^xm, ^xn when (^TC or ^xm or ^xn) : (static member cast : ^xm -> ^xn)> (x : ^xm) =
//                     ^^^^^ definition scip-dotnet nuget . . UMX/Operators#_cast().
//                           kind Function
//                           display_name _cast
//                           signature_documentation
//                           > val private _cast: x: 'xm -> 'xn (requires member cast)
//                           documentation
//                           > ```fsharp
//                           > val private _cast: x: 'xm -> 'xn (requires member cast)
//                           > ```
//                            ^^^ reference local 66
//                                 ^^^ reference local 67
//                                      ^^^ reference local 68
//                                                ^^^ reference local 66
//                                                       ^^^ reference local 67
//                                                              ^^^ reference local 68
//                                                                                           ^^^ reference local 67
//                                                                                                  ^^^ reference local 68
//                                                                                                         ^ definition scip-dotnet nuget . . UMX/Operators#_cast().(x)
//                                                                                                           kind Parameter
//                                                                                                           display_name x
//                                                                                                           signature_documentation
//                                                                                                           > val x: 'xm (requires member cast)
//                                                                                                           documentation
//                                                                                                           > ```fsharp
//                                                                                                           > val x: 'xm (requires member cast)
//                                                                                                           > ```
//                                                                                                             ^^^ reference local 67
        ((^TC or ^xm or ^xn) : (static member cast : ^xm -> ^xn) x)
//        ^^^ reference local 66
//               ^^^ reference local 67
//                      ^^^ reference local 68
//                                                   ^^^ reference local 67
//                                                          ^^^ reference local 68
//                                                               ^ reference scip-dotnet nuget . . UMX/Operators#_cast().(x)
//                                                                ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Operators#_cast().
  
    // NB the particular infix operator shadows the rarely used quotation splicing operator
    /// Infix operator used for tagging, untagging, or casting units of measure
//              ⌄ enclosing_range_start scip-dotnet nuget . . UMX/Operators#op_Splice().
    let inline (~%) (x : ^xm) : ^xn = _cast<UMX, ^xm, ^xn> x
//              ^^ definition scip-dotnet nuget . . UMX/Operators#op_Splice().
//                 kind Function
//                 display_name (~%)
//                 signature_documentation
//                 > val (~%) : x: 'xm -> 'xn (requires member cast)
//                 documentation
//                 > ```fsharp
//                 > val (~%) : x: 'xm -> 'xn (requires member cast)
//                 > ```
//                 documentation
//                 > <summary>
//                 >  Infix operator used for tagging, untagging, or casting units of measure
//                 > </summary>
//                   ^ definition scip-dotnet nuget . . UMX/Operators#op_Splice().(x)
//                     kind Parameter
//                     display_name x
//                     signature_documentation
//                     > val x: 'xm (requires member cast)
//                     documentation
//                     > ```fsharp
//                     > val x: 'xm (requires member cast)
//                     > ```
//                       ^^^ reference local 69
//                              ^^^ reference local 70
//                                    ^^^^^ reference scip-dotnet nuget . . UMX/Operators#_cast().
//                                          ^^^ reference scip-dotnet nuget . . UMX/UMX#
//                                               ^^^ reference local 69
//                                                    ^^^ reference local 70
//                                                         ^ reference scip-dotnet nuget . . UMX/Operators#op_Splice().(x)
//                                                         ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Operators#
//                                                         ⌃ enclosing_range_end scip-dotnet nuget . . UMX/Operators#op_Splice().
  
