using System.Numerics;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Primitives;

namespace ScipSharp.Lean.Interpreter;

/// <summary>Converting between C# values and Lean runtime values (for hosts and tests).</summary>
public static class Marshal
{
    public static Value Nat(BigInteger n) => Value.Nat(n);

    public static Value Str(string s) => Value.Of(StringObject.From(s));

    public static string ToStr(Value v) => v.As<StringObject>().ToString();

    /// <summary>A <c>List α</c>: <c>nil</c> is the scalar 0, <c>cons hd tl</c> a constructor with tag 1.</summary>
    public static Value List(IEnumerable<Value> items)
    {
        var all = items.ToList();
        Value l = Value.Box(0);
        for (int i = all.Count - 1; i >= 0; i--)
        {
            l = Value.Of(new CtorObject(1, [all[i], l]));
        }
        return l;
    }

    public static List<Value> FromList(Value l)
    {
        var r = new List<Value>();
        for (; l.Obj is CtorObject cons; l = cons.Objs[1])
        {
            r.Add(cons.Objs[0]);
        }
        return r;
    }

    public static Value Name(string dotted) => Names.Parse(dotted);
}
