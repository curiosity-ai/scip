import Basics.Shapes

/-! Name resolution: `open`, `export`, `_root_`, sections, `variable` and auto-bound names. -/

def top : Nat := 1

namespace Outer

def top : Nat := 2

def inner : Nat := top + _root_.top

namespace Inner

def deep : Nat := top

end Inner

end Outer

open Shapes in
def defaultShape : Shape := Shape.circle Origin 1

section Variables

variable {α : Type} (xs : List α)

def count : Nat := xs.length

end Variables

open Shapes (Point Origin)

def twice (p : Point) : Point := Point.add p p

def mapId (f : α → β) (a : α) : β := f a

def «weird name» : Nat := 3

def usesWeird : Nat := «weird name» + Outer.Inner.deep

def π₁ : Nat := 3

theorem π₁_pos : 0 < π₁ := by decide

def 𝔽two : Nat := 2

def use𝔽 : Nat := 𝔽two + π₁

export Shapes (HasArea)

def unknown : Nat := Mathlib.foo 3

local notation "‖" x "‖₂" => x * x

def sq (n : Nat) : Nat := ‖n‖₂

macro "twice!" e:term : term => `($e + $e)

syntax (name := shout) "shout " term : term
