import Dep.Basic

open Dep

def p : Point := { x := 1, y := 2 }
def q : Nat := double p.x + Dep.hidden + Point.origin.y
def c : Color := Color.red
def h : Nat := hidden
