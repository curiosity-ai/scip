using System.Numerics;
using ScipSharp.Tenet.Kernel;

namespace ScipSharp.Lean.Interpreter.IR;

// C# mirror of Lean/Compiler/IR/Basic.lean (Lean 4.35/4.36). Variables and join points are their indices; an argument
// is a variable index, or -1 for `Arg.erased` (passed as lean_box(0)).

/// <summary><c>IRType</c>, in constructor order (the order is the stored tag).</summary>
public enum IrType : byte
{
    Float, UInt8, UInt16, UInt32, UInt64, USize, Erased, Object, TObject, Float32, Struct, Union, Tagged, Void,
}

public static class IrTypeExtensions
{
    public static bool IsScalar(this IrType t) => t is IrType.Float or IrType.Float32 or IrType.UInt8 or IrType.UInt16 or IrType.UInt32 or IrType.UInt64 or IrType.USize;

    /// <summary>Bytes a scalar of this type occupies in a constructor's scalar area.</summary>
    public static int ScalarSize(this IrType t) => t switch
    {
        IrType.UInt8 => 1,
        IrType.UInt16 => 2,
        IrType.UInt32 or IrType.Float32 => 4,
        _ => 8,
    };
}

public sealed record CtorInfo(Name Name, int Cidx, int Size, int USize, int SSize)
{
    /// <summary>No fields at all: the constructor is the boxed scalar <see cref="Cidx"/>.</summary>
    public bool IsScalar => Size == 0 && USize == 0 && SSize == 0;
}

public sealed record Param(int X, bool Borrow, IrType Ty);

public abstract record LitVal;
public sealed record NumLit(BigInteger Value) : LitVal;
public sealed record StrLit(string Value, byte[] Utf8) : LitVal;

public abstract class IrExpr;
public sealed class CtorExpr(CtorInfo info, int[] args) : IrExpr { public readonly CtorInfo Info = info; public readonly int[] Args = args; }
public sealed class ResetExpr(int n, int x) : IrExpr { public readonly int N = n; public readonly int X = x; }
public sealed class ReuseExpr(int x, CtorInfo info, bool updtHeader, int[] args) : IrExpr { public readonly int X = x; public readonly CtorInfo Info = info; public readonly bool UpdtHeader = updtHeader; public readonly int[] Args = args; }
public sealed class ProjExpr(int i, int x) : IrExpr { public readonly int I = i; public readonly int X = x; }
public sealed class UProjExpr(int i, int x) : IrExpr { public readonly int I = i; public readonly int X = x; }
public sealed class SProjExpr(int n, int offset, int x) : IrExpr { public readonly int N = n; public readonly int Offset = offset; public readonly int X = x; }

/// <summary>Full application of a function; <see cref="Target"/> caches what it resolved to.</summary>
public sealed class FapExpr(Name fn, int[] args) : IrExpr { public readonly Name Fn = fn; public readonly int[] Args = args; public object? Target; public object? Owner; public int Epoch; public object? Resolved; }

/// <summary>Partial application: a closure of <see cref="Fn"/> with these arguments.</summary>
public sealed class PapExpr(Name fn, int[] args) : IrExpr { public readonly Name Fn = fn; public readonly int[] Args = args; public object? Target; }

public sealed class ApExpr(int x, int[] args) : IrExpr { public readonly int X = x; public readonly int[] Args = args; }
public sealed class BoxExpr(IrType ty, int x) : IrExpr { public readonly IrType Ty = ty; public readonly int X = x; }
public sealed class UnboxExpr(int x) : IrExpr { public readonly int X = x; }
public sealed class LitExpr(LitVal value) : IrExpr { public readonly LitVal Value = value; }
public sealed class IsSharedExpr(int x) : IrExpr { public readonly int X = x; }

public abstract class FnBody;
public sealed class VDecl(int x, IrType ty, IrExpr e, FnBody b) : FnBody { public readonly int X = x; public readonly IrType Ty = ty; public readonly IrExpr E = e; public readonly FnBody B = b; }
public sealed class JDecl(int j, Param[] xs, FnBody v, FnBody b) : FnBody { public readonly int J = j; public readonly Param[] Xs = xs; public readonly FnBody V = v; public readonly FnBody B = b; }
public sealed class SetBody(int x, int i, int y, FnBody b) : FnBody { public readonly int X = x; public readonly int I = i; public readonly int Y = y; public readonly FnBody B = b; }
public sealed class SetTagBody(int x, int cidx, FnBody b) : FnBody { public readonly int X = x; public readonly int Cidx = cidx; public readonly FnBody B = b; }
public sealed class USetBody(int x, int i, int y, FnBody b) : FnBody { public readonly int X = x; public readonly int I = i; public readonly int Y = y; public readonly FnBody B = b; }
public sealed class SSetBody(int x, int i, int offset, int y, IrType ty, FnBody b) : FnBody { public readonly int X = x; public readonly int I = i; public readonly int Offset = offset; public readonly int Y = y; public readonly IrType Ty = ty; public readonly FnBody B = b; }
public sealed class IncBody(int x, int n, bool checkRef, bool persistent, FnBody b) : FnBody { public readonly int X = x; public readonly int N = n; public readonly bool CheckRef = checkRef; public readonly bool Persistent = persistent; public readonly FnBody B = b; }
public sealed class DecBody(int x, int n, bool checkRef, bool persistent, FnBody b) : FnBody { public readonly int X = x; public readonly int N = n; public readonly bool CheckRef = checkRef; public readonly bool Persistent = persistent; public readonly FnBody B = b; }
public sealed class DelBody(int x, FnBody b) : FnBody { public readonly int X = x; public readonly FnBody B = b; }
public sealed class CaseBody(Name tid, int x, IrType xType, Alt[] alts) : FnBody { public readonly Name Tid = tid; public readonly int X = x; public readonly IrType XType = xType; public readonly Alt[] Alts = alts; }
public sealed class RetBody(int x) : FnBody { public readonly int X = x; }
public sealed class JmpBody(int j, int[] args) : FnBody { public readonly int J = j; public readonly int[] Args = args; }
public sealed class UnreachableBody : FnBody { public static readonly UnreachableBody Instance = new(); }

/// <summary>A <c>case</c> alternative; <see cref="Info"/> is null for the default.</summary>
public sealed record Alt(CtorInfo? Info, FnBody Body);

public abstract record Decl(Name Name, Param[] Params, IrType Type);

/// <summary>A function with a body. Frame sizes are computed from the body (4.35 stores no <c>maxVar</c>).</summary>
public sealed record FDecl(Name Name, Param[] Params, IrType Type, FnBody Body, int MaxVar, int MaxJp) : Decl(Name, Params, Type)
{
    /// <summary>For a declaration compiled during the session: the environment its IR was found in (its callees are looked up there).</summary>
    public object? Origin { get; set; }
}

/// <summary>An <c>@[extern]</c> declaration: its C implementation is a runtime primitive.</summary>
public sealed record ExternDecl(Name Name, Param[] Params, IrType Type, IReadOnlyList<ExternEntry> Entries) : Decl(Name, Params, Type)
{
    /// <summary>The C symbol for the C backend (<c>standard</c>, or the head of an <c>inline</c> pattern), if any.</summary>
    public string? CSymbol
    {
        get
        {
            foreach (ExternEntry e in Entries)
            {
                if (e.Backend is not ("all" or "c") || e.Text is null)
                {
                    continue;
                }
                if (e.Kind == ExternEntryKind.Standard)
                {
                    return e.Text;
                }
                if (e.Kind == ExternEntryKind.Inline)
                {
                    // `lean_nat_add(#1, #2)` → lean_nat_add; an expression such as `#1 + #2` has no symbol
                    int k = 0;
                    while (k < e.Text.Length && (char.IsAsciiLetterOrDigit(e.Text[k]) || e.Text[k] == '_'))
                    {
                        k++;
                    }
                    if (k > 0 && (k == e.Text.Length || e.Text[k] == '('))
                    {
                        return e.Text[..k];
                    }
                }
            }
            return null;
        }
    }
}

public enum ExternEntryKind { Adhoc, Inline, Standard, Foreign }

public sealed record ExternEntry(ExternEntryKind Kind, string Backend, string? Text);
