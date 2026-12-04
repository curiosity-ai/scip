/-! Declarations of every kind, in nested namespaces. -/

namespace Shapes

/-- A point in the plane. -/
structure Point where
  x : Nat
  y : Nat := 0
  deriving Repr

/-- Shapes, by constructor. -/
inductive Shape where
  | circle (center : Point) (radius : Nat)
  | rect (a b : Point)

/-- Things with an area. -/
class HasArea (α : Type) where
  area : α → Nat

/-- The area of a shape, roughly. -/
def Shape.area : Shape → Nat
  | .circle _ r => 3 * r * r
  | .rect a b => (b.x - a.x) * (b.y - a.y)

instance : HasArea Shape where
  area := Shape.area

instance instHasAreaPoint : HasArea Point := ⟨fun _ => 0⟩

theorem area_circle (p : Point) (r : Nat) : (Shape.circle p r).area = 3 * r * r := rfl

lemma area_rect_self (p : Point) : (Shape.rect p p).area = 0 := by
  simp [Shape.area]

abbrev Origin : Point := { x := 0, y := 0 }

axiom choice_point : Point

opaque secret : Nat

protected def Point.add (p q : Point) : Point := ⟨p.x + q.x, p.y + q.y⟩

private def helper (n : Nat) : Nat := n + 1

def usesHelper : Nat := helper 41

example : Origin.x = 0 := rfl

end Shapes
