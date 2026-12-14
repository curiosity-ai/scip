namespace Dep

/-- A point in the plane. -/
structure Point where
  x : Nat
  y : Nat

/-- Twice a number. -/
def double (n : Nat) : Nat := 2 * n

/-- Only reachable as `Dep.hidden`. -/
protected def hidden : Nat := 7

inductive Color where
  | red | green

end Dep

namespace Dep.Point
def origin : Point := ⟨0, 0⟩
end Dep.Point

export Dep (double)
