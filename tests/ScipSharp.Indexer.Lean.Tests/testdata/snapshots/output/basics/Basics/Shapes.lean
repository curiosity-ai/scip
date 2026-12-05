--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/
  /-! Declarations of every kind, in nested namespaces. -/
--^ definition scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/
--  kind Module
--  display_name Basics.Shapes
  
  namespace Shapes
--          ^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/
--                 kind Namespace
--                 display_name Shapes
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Point#
  /-- A point in the plane. -/
  structure Point where
--          ^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Point#
--                kind Struct
--                display_name Point
--                signature_documentation
--                > structure Point
--                documentation
--                > A point in the plane.
--  ⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Point#x.
    x : Nat
--  ^ definition scip-lean lake basics 0.1.0 Shapes/Point#x.
--    kind Field
--    display_name x
--    signature_documentation
--    > Shapes.Point.x : Nat
--    enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Point#
--      ^^^ reference scip-lean . . . Nat.
--        ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Point#x.
--  ⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Point#y.
    y : Nat := 0
--  ^ definition scip-lean lake basics 0.1.0 Shapes/Point#y.
--    kind Field
--    display_name y
--    signature_documentation
--    > Shapes.Point.y : Nat := 0
--    enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Point#
--      ^^^ reference scip-lean . . . Nat.
--             ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Point#y.
    deriving Repr
--           ^^^^ reference scip-lean . . . Repr.
--              ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Point#
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Shape#
  /-- Shapes, by constructor. -/
  inductive Shape where
--          ^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Shape#
--                kind Type
--                display_name Shape
--                signature_documentation
--                > inductive Shape
--                documentation
--                > Shapes, by constructor.
--  ⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Shape#circle.
    | circle (center : Point) (radius : Nat)
--    ^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--           kind Constructor
--           display_name circle
--           signature_documentation
--           > Shapes.Shape.circle (center : Point) (radius : Nat)
--           enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#
--            ^^^^^^ definition local 0
--                   kind Parameter
--                   display_name center
--                   enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--                     ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                             ^^^^^^ definition local 1
--                                    kind Parameter
--                                    display_name radius
--                                    enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--                                      ^^^ reference scip-lean . . . Nat.
--                                         ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--  ⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Shape#rect.
    | rect (a b : Point)
--    ^^^^ definition scip-lean lake basics 0.1.0 Shapes/Shape#rect.
--         kind Constructor
--         display_name rect
--         signature_documentation
--         > Shapes.Shape.rect (a b : Point)
--         enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#
--          ^ definition local 2
--            kind Parameter
--            display_name a
--            enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#rect.
--            ^ definition local 3
--              kind Parameter
--              display_name b
--              enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#rect.
--                ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                     ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Shape#
--                     ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Shape#rect.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/HasArea#
  /-- Things with an area. -/
  class HasArea (α : Type) where
--      ^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/HasArea#
--              kind TypeClass
--              display_name HasArea
--              signature_documentation
--              > class HasArea (α : Type)
--              documentation
--              > Things with an area.
--               ^ definition local 4
--                 kind Parameter
--                 display_name α
--                 enclosing_symbol scip-lean lake basics 0.1.0 Shapes/HasArea#
--  ⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/HasArea#area.
    area : α → Nat
--  ^^^^ definition scip-lean lake basics 0.1.0 Shapes/HasArea#area.
--       kind TypeClassMethod
--       display_name area
--       signature_documentation
--       > Shapes.HasArea.area : α → Nat
--       enclosing_symbol scip-lean lake basics 0.1.0 Shapes/HasArea#
--         ^ reference local 4
--             ^^^ reference scip-lean . . . Nat.
--               ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/HasArea#
--               ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/HasArea#area.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Shape#area.
  /-- The area of a shape, roughly. -/
  def Shape.area : Shape → Nat
--    ^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Shape#area.
--               kind Function
--               display_name area
--               signature_documentation
--               > def Shape.area : Shape → Nat
--               documentation
--               > The area of a shape, roughly.
--                 ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#
--                         ^^^ reference scip-lean . . . Nat.
    | .circle _ r => 3 * r * r
--              ^ definition local 5
--                kind Variable
--                display_name r
--                enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#area.
--                       ^ reference local 5
--                           ^ reference local 5
    | .rect a b => (b.x - a.x) * (b.y - a.y)
--          ^ definition local 6
--            kind Variable
--            display_name a
--            enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#area.
--            ^ definition local 7
--              kind Variable
--              display_name b
--              enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Shape#area.
--                  ^ reference local 7
--                        ^ reference local 6
--                                ^ reference local 7
--                                      ^ reference local 6
--                                         ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Shape#area.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/instHasAreaShape.
  instance : HasArea Shape where
--^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/instHasAreaShape.
--         kind Instance
--         display_name instHasAreaShape
--         signature_documentation
--         > instance : HasArea Shape
--         relationship scip-lean lake basics 0.1.0 Shapes/HasArea# implementation
--           ^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/HasArea#
--                   ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#
    area := Shape.area
--  ^^^^ reference scip-lean lake basics 0.1.0 Shapes/HasArea#area.
--          ^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#area.
--                   ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/instHasAreaShape.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/instHasAreaPoint.
  instance instHasAreaPoint : HasArea Point := ⟨fun _ => 0⟩
--         ^^^^^^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/instHasAreaPoint.
--                          kind Instance
--                          display_name instHasAreaPoint
--                          signature_documentation
--                          > instance instHasAreaPoint : HasArea Point
--                          relationship scip-lean lake basics 0.1.0 Shapes/HasArea# implementation
--                            ^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/HasArea#
--                                    ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                                        ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/instHasAreaPoint.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/area_circle.
  theorem area_circle (p : Point) (r : Nat) : (Shape.circle p r).area = 3 * r * r := rfl
--        ^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/area_circle.
--                    kind Theorem
--                    display_name area_circle
--                    signature_documentation
--                    > theorem area_circle (p : Point) (r : Nat) : (Shape.circle p r).area = 3 * r * r
--                     ^ definition local 8
--                       kind Parameter
--                       display_name p
--                       enclosing_symbol scip-lean lake basics 0.1.0 Shapes/area_circle.
--                         ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                 ^ definition local 9
--                                   kind Parameter
--                                   display_name r
--                                   enclosing_symbol scip-lean lake basics 0.1.0 Shapes/area_circle.
--                                     ^^^ reference scip-lean . . . Nat.
--                                             ^^^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#circle.
--                                                          ^ reference local 8
--                                                            ^ reference local 9
--                                                                          ^ reference local 9
--                                                                              ^ reference local 9
--                                                                                     ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/area_circle.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/area_rect_self.
  lemma area_rect_self (p : Point) : (Shape.rect p p).area = 0 := by
--      ^^^^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/area_rect_self.
--                     kind Lemma
--                     display_name area_rect_self
--                     signature_documentation
--                     > lemma area_rect_self (p : Point) : (Shape.rect p p).area = 0
--                      ^ definition local 10
--                        kind Parameter
--                        display_name p
--                        enclosing_symbol scip-lean lake basics 0.1.0 Shapes/area_rect_self.
--                          ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                    ^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#rect.
--                                               ^ reference local 10
--                                                 ^ reference local 10
    simp [Shape.area]
--        ^^^^^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Shape#area.
--                  ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/area_rect_self.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Origin.
  abbrev Origin : Point := { x := 0, y := 0 }
--       ^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Origin.
--              kind Function
--              display_name Origin
--              signature_documentation
--              > abbrev Origin : Point
--                ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                          ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Origin.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/choice_point.
  axiom choice_point : Point
--      ^^^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/choice_point.
--                   kind Axiom
--                   display_name choice_point
--                   signature_documentation
--                   > axiom choice_point : Point
--                     ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                         ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/choice_point.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/secret.
  opaque secret : Nat
--       ^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/secret.
--              kind Constant
--              display_name secret
--              signature_documentation
--              > opaque secret : Nat
--                ^^^ reference scip-lean . . . Nat.
--                  ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/secret.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/Point#add.
  protected def Point.add (p q : Point) : Point := ⟨p.x + q.x, p.y + q.y⟩
--              ^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/Point#add.
--                        kind Function
--                        display_name add
--                        signature_documentation
--                        > protected def Point.add (p q : Point) : Point
--                         ^ definition local 11
--                           kind Parameter
--                           display_name p
--                           enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Point#add.
--                           ^ definition local 12
--                             kind Parameter
--                             display_name q
--                             enclosing_symbol scip-lean lake basics 0.1.0 Shapes/Point#add.
--                               ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                        ^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Point#
--                                                  ^ reference local 11
--                                                        ^ reference local 12
--                                                             ^ reference local 11
--                                                                   ^ reference local 12
--                                                                      ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/Point#add.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/Shapes/helper.
  private def helper (n : Nat) : Nat := n + 1
--            ^^^^^^ definition scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/Shapes/helper.
--                   kind Function
--                   display_name helper
--                   signature_documentation
--                   > private def helper (n : Nat) : Nat
--                    ^ definition local 13
--                      kind Parameter
--                      display_name n
--                      enclosing_symbol scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/Shapes/helper.
--                        ^^^ reference scip-lean . . . Nat.
--                               ^^^ reference scip-lean . . . Nat.
--                                      ^ reference local 13
--                                          ⌃ enclosing_range_end scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/Shapes/helper.
  
--⌄ enclosing_range_start scip-lean lake basics 0.1.0 Shapes/usesHelper.
  def usesHelper : Nat := helper 41
--    ^^^^^^^^^^ definition scip-lean lake basics 0.1.0 Shapes/usesHelper.
--               kind Function
--               display_name usesHelper
--               signature_documentation
--               > def usesHelper : Nat
--                 ^^^ reference scip-lean . . . Nat.
--                        ^^^^^^ reference scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/Shapes/helper.
--                                ⌃ enclosing_range_end scip-lean lake basics 0.1.0 Shapes/usesHelper.
  
  example : Origin.x = 0 := rfl
--          ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/Origin.
  
  end Shapes
--    ^^^^^^ reference scip-lean lake basics 0.1.0 Shapes/
  
--⌃ enclosing_range_end scip-lean lake basics 0.1.0 `Basics/Shapes.lean`/
