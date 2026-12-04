--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `Basics/Scoping.lean`/
  import Basics.Shapes
--^ definition scip-lean lake basics 0.1.0 `Basics/Scoping.lean`/
--  kind Module
--  display_name Basics.Scoping
--       ^^^^^^^^^^^^^ reference scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/
  
  /-! Name resolution: `open`, `export`, `_root_`, sections, `variable` and auto-bound names. -/
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 top.
  def top : Nat := 1
--    ^^^ definition scip-lean lake basics 0.1.0 top.
--        kind Function
--        display_name top
--        signature_documentation
--        > def top : Nat
--          ^^^ reference scip-lean . . . Nat.
--                 ⌃ enclosing_range_end scip-lean lake basics 0.1.0 top.
  
  namespace Outer
--          ^^^^^ definition scip-lean lake basics 0.1.0 Outer/
--                kind Namespace
--                display_name Outer
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Outer/top.
  def top : Nat := 2
--    ^^^ definition scip-lean lake basics 0.1.0 Outer/top.
--        kind Function
--        display_name top
--        signature_documentation
--        > def top : Nat
--          ^^^ reference scip-lean . . . Nat.
--                 ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Outer/top.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Outer/inner.
  def inner : Nat := top + _root_.top
--    ^^^^^ definition scip-lean lake basics 0.1.0 Outer/inner.
--          kind Function
--          display_name inner
--          signature_documentation
--          > def inner : Nat
--            ^^^ reference scip-lean . . . Nat.
--                   ^^^ reference scip-lean lake basics 0.1.0 Outer/top.
--                         ^^^^^^^^^^ reference scip-lean lake basics 0.1.0 top.
--                                  ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Outer/inner.
  
  namespace Inner
--          ^^^^^ definition scip-lean lake basics 0.1.0 Outer/Inner/
--                kind Namespace
--                display_name Outer.Inner
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Outer/Inner/deep.
  def deep : Nat := top
--    ^^^^ definition scip-lean lake basics 0.1.0 Outer/Inner/deep.
--         kind Function
--         display_name deep
--         signature_documentation
--         > def deep : Nat
--           ^^^ reference scip-lean . . . Nat.
--                  ^^^ reference scip-lean lake basics 0.1.0 Outer/top.
--                    ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Outer/Inner/deep.
  
  end Inner
--    ^^^^^ reference scip-lean lake basics 0.1.0 Outer/Inner/
  
  end Outer
--    ^^^^^ reference scip-lean lake basics 0.1.0 Outer/
  
  open Shapes in
--     ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 defaultShape.
  def defaultShape : Shape := Shape.circle Origin 1
--    ^^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 defaultShape.
--                 kind Function
--                 display_name defaultShape
--                 signature_documentation
--                 > def defaultShape : Shape
--                   ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#
--                            ^^^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--                                         ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Origin.
--                                                ⌃ enclosing_range_end scip-lean lake basics 0.1.0 defaultShape.
  
  section Variables
  
  variable {α : Type} (xs : List α)
--          ^ definition local 0
--            kind Variable
--            display_name α
--                     ^^ definition local 1
--                        kind Variable
--                        display_name xs
--                          ^^^^ reference scip-lean . . . List.
--                               ^ reference local 0
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 count.
  def count : Nat := xs.length
--    ^^^^^ definition scip-lean lake basics 0.1.0 count.
--          kind Function
--          display_name count
--          signature_documentation
--          > def count : Nat
--            ^^^ reference scip-lean . . . Nat.
--                   ^^ reference local 1
--                           ⌃ enclosing_range_end scip-lean lake basics 0.1.0 count.
  
  end Variables
  
  open Shapes (Point Origin)
--     ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/
--             ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                   ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Origin.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 twice.
  def twice (p : Point) : Point := Point.add p p
--    ^^^^^ definition scip-lean lake basics 0.1.0 twice.
--          kind Function
--          display_name twice
--          signature_documentation
--          > def twice (p : Point) : Point
--           ^ definition local 2
--             kind Parameter
--             display_name p
--             enclosing_symbol scip-lean lake basics 0.1.0 twice.
--               ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                        ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                 ^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#add.
--                                           ^ reference local 2
--                                             ^ reference local 2
--                                             ⌃ enclosing_range_end scip-lean lake basics 0.1.0 twice.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 mapId.
  def mapId (f : α → β) (a : α) : β := f a
--    ^^^^^ definition scip-lean lake basics 0.1.0 mapId.
--          kind Function
--          display_name mapId
--          signature_documentation
--          > def mapId (f : α → β) (a : α) : β
--           ^ definition local 3
--             kind Parameter
--             display_name f
--             enclosing_symbol scip-lean lake basics 0.1.0 mapId.
--               ^ definition local 4
--                 kind TypeParameter
--                 display_name α
--                 enclosing_symbol scip-lean lake basics 0.1.0 mapId.
--                   ^ definition local 5
--                     kind TypeParameter
--                     display_name β
--                     enclosing_symbol scip-lean lake basics 0.1.0 mapId.
--                       ^ definition local 6
--                         kind Parameter
--                         display_name a
--                         enclosing_symbol scip-lean lake basics 0.1.0 mapId.
--                           ^ reference local 4
--                                ^ reference local 5
--                                     ^ reference local 3
--                                       ^ reference local 6
--                                       ⌃ enclosing_range_end scip-lean lake basics 0.1.0 mapId.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `weird name`.
  def «weird name» : Nat := 3
--    ^^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 `weird name`.
--                 kind Function
--                 display_name weird name
--                 signature_documentation
--                 > def «weird name» : Nat
--                   ^^^ reference scip-lean . . . Nat.
--                          ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `weird name`.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 usesWeird.
  def usesWeird : Nat := «weird name» + Outer.Inner.deep
--    ^^^^^^^^^ definition scip-lean lake basics 0.1.0 usesWeird.
--              kind Function
--              display_name usesWeird
--              signature_documentation
--              > def usesWeird : Nat
--                ^^^ reference scip-lean . . . Nat.
--                       ^^^^^^^^^^^^ reference scip-lean lake basics 0.1.0 `weird name`.
--                                      ^^^^^^^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Outer/Inner/deep.
--                                                     ⌃ enclosing_range_end scip-lean lake basics 0.1.0 usesWeird.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `π₁`.
  def π₁ : Nat := 3
--    ^^ definition scip-lean lake basics 0.1.0 `π₁`.
--       kind Function
--       display_name π₁
--       signature_documentation
--       > def π₁ : Nat
--         ^^^ reference scip-lean . . . Nat.
--                ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `π₁`.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `π₁_pos`.
  theorem π₁_pos : 0 < π₁ := by decide
--        ^^^^^^ definition scip-lean lake basics 0.1.0 `π₁_pos`.
--               kind Theorem
--               display_name π₁_pos
--               signature_documentation
--               > theorem π₁_pos : 0 < π₁
--                     ^^ reference scip-lean lake basics 0.1.0 `π₁`.
--                                   ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `π₁_pos`.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `𝔽two`.
  def 𝔽two : Nat := 2
--    ^^^^^ definition scip-lean lake basics 0.1.0 `𝔽two`.
--          kind Function
--          display_name 𝔽two
--          signature_documentation
--          > def 𝔽two : Nat
--            ^^^ reference scip-lean . . . Nat.
--                   ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `𝔽two`.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `use𝔽`.
  def use𝔽 : Nat := 𝔽two + π₁
--    ^^^^^ definition scip-lean lake basics 0.1.0 `use𝔽`.
--          kind Function
--          display_name use𝔽
--          signature_documentation
--          > def use𝔽 : Nat
--            ^^^ reference scip-lean . . . Nat.
--                   ^^^^^ reference scip-lean lake basics 0.1.0 `𝔽two`.
--                           ^^ reference scip-lean lake basics 0.1.0 `π₁`.
--                            ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `use𝔽`.
  
  export Shapes (HasArea)
--       ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/
--               ^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/HasArea#
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 unknown.
  def unknown : Nat := Mathlib.foo 3
--    ^^^^^^^ definition scip-lean lake basics 0.1.0 unknown.
--            kind Function
--            display_name unknown
--            signature_documentation
--            > def unknown : Nat
--              ^^^ reference scip-lean . . . Nat.
--                     ^^^^^^^^^^^ reference scip-lean . . . Mathlib/foo.
--                                 ⌃ enclosing_range_end scip-lean lake basics 0.1.0 unknown.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `term‖_‖₂`!
  local notation "‖" x "‖₂" => x * x
--               ^^^ definition scip-lean lake basics 0.1.0 `term‖_‖₂`!
--                   kind Macro
--                   display_name term‖_‖₂
--                   signature_documentation
--                   > notation "‖" x "‖₂"
--                   ^ definition local 7
--                     kind Parameter
--                     display_name x
--                     enclosing_symbol scip-lean lake basics 0.1.0 `term‖_‖₂`!
--                             ^ reference local 7
--                                 ^ reference local 7
--                                 ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `term‖_‖₂`!
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 sq.
  def sq (n : Nat) : Nat := ‖n‖₂
--    ^^ definition scip-lean lake basics 0.1.0 sq.
--       kind Function
--       display_name sq
--       signature_documentation
--       > def sq (n : Nat) : Nat
--        ^ definition local 8
--          kind Parameter
--          display_name n
--          enclosing_symbol scip-lean lake basics 0.1.0 sq.
--            ^^^ reference scip-lean . . . Nat.
--                   ^^^ reference scip-lean . . . Nat.
--                          ^ reference scip-lean lake basics 0.1.0 `term‖_‖₂`!
--                           ^ reference local 8
--                            ^^ reference scip-lean lake basics 0.1.0 `term‖_‖₂`!
--                             ⌃ enclosing_range_end scip-lean lake basics 0.1.0 sq.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `termtwice!_`!
  macro "twice!" e:term : term => `($e + $e)
--      ^^^^^^^^ definition scip-lean lake basics 0.1.0 `termtwice!_`!
--               kind Macro
--               display_name termtwice!_
--               signature_documentation
--               > macro "twice!" e:term : term
--               ^ definition local 9
--                 kind Parameter
--                 display_name e
--                 enclosing_symbol scip-lean lake basics 0.1.0 `termtwice!_`!
--                                   ^ reference local 9
--                                        ^ reference local 9
--                                         ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `termtwice!_`!
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 shout!
  syntax (name := shout) "shout " term : term
--                ^^^^^ definition scip-lean lake basics 0.1.0 shout!
--                      kind Macro
--                      display_name shout
--                      signature_documentation
--                      > syntax (name := shout) "shout " term : term
--                                          ⌃ enclosing_range_end scip-lean lake basics 0.1.0 shout!
  
--⌃ enclosing_range_end scip-lean lake basics 0.1.0 `Basics/Scoping.lean`/
