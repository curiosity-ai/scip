import Dep.Basic

-- `export Dep (double)` in Dep.Basic: an alias at the root, no `open` needed
def d : Nat := double 2
def e : Dep.Point := Dep.Point.origin

open Dep (Color) in
def f : Color := Color.green
