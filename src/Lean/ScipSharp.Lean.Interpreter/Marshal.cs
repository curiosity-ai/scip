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

    /// <summary>A runtime <c>Lean.Name</c> object as a kernel name (<c>str</c> is tag 1, <c>num</c> tag 2, anonymous the scalar 0).</summary>
    public static ScipSharp.Tenet.Kernel.Name ToName(Value n)
    {
        var parts = new Stack<CtorObject>();
        for (Value v = n; v.Obj is CtorObject c; v = c.Objs[0])
        {
            parts.Push(c);
        }
        ScipSharp.Tenet.Kernel.Name r = ScipSharp.Tenet.Kernel.Name.Anonymous;
        foreach (CtorObject c in parts)
        {
            r = c.Tag == 1 ? r.Str(c.Objs[1].As<StringObject>().ToString()) : r.Num((ulong)c.Objs[1].AsNat);
        }
        return r;
    }

    /// <summary>A kernel name as a runtime <c>Lean.Name</c> object (with its stored hash).</summary>
    public static Value FromName(ScipSharp.Tenet.Kernel.Name n)
    {
        if (n.IsAnonymous)
        {
            return Value.Box(0);
        }
        Value pre = FromName(n.Prefix);
        return n.LastString is { } str ? Names.Str(pre, str) : Names.Num(pre, n.LastNum!.Value);
    }
}
