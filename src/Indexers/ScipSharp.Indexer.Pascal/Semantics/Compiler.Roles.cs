namespace ScipSharp.Indexer.Pascal.Semantics;

/// <summary>
/// Occurrence roles (<see cref="Occurrence.OccurrenceRoles"/>) and data access (<see cref="SymbolRole.ReadAccess"/> /
/// <see cref="SymbolRole.WriteAccess"/>) of the references an expression records. A data reference is recorded as read and the
/// statement it ends up in corrects that (an assignment target is written, an <c>@x</c> or a <c>var</c> argument has no access);
/// a routine named without an argument list is a call only where the context says so (see README, "Occurrence roles").
/// </summary>
internal sealed partial class Compiler
{
    private const int Read = (int)SymbolRole.ReadAccess;
    private const int Write = (int)SymbolRole.WriteAccess;

    /// <summary>Variables, fields, properties, parameters, constants and function results: what access roles are about.</summary>
    private static bool IsData(Sym? s) => s?.Kind is SymKind.Var or SymKind.Field or SymKind.Param or SymKind.Property or SymKind.Const or SymKind.Result;

    /// <summary>A type whose value is a reference: going through it (<c>.</c>, <c>[]</c>, <c>^</c>) reads it.</summary>
    private static bool IsReference(PType? t) =>
        t is not null && TypeSystem.Structural(t).Kind is TypeKind.Class or TypeKind.Interface or TypeKind.ClassRef or TypeKind.Pointer;

    private static void SetAccess(Occurrence? occ, int access)
    {
        if (occ is not null)
        {
            occ.SymbolRoles = (occ.SymbolRoles & ~(Read | Write)) | access;
        }
    }

    /// <summary>Gives the whole designator <paramref name="e"/> the access <paramref name="access"/> (0: none).</summary>
    private static void Access(ExprInfo e, int access)
    {
        if (IsData(e.Sym))
        {
            SetAccess(e.Occ, access);
        }

        foreach (var q in e.Shared ?? [])
        {
            SetAccess(q, access);
        }
    }

    /// <summary>The routine named without arguments by <paramref name="e"/> is called (and the class of a constructor created).</summary>
    private static void Called(ExprInfo e)
    {
        if (e.Bare)
        {
            e.Occ?.Add(OccurrenceRole.Call);
            e.Created?.Add(OccurrenceRole.Instantiation);
        }
    }

    /// <summary>
    /// The qualifiers whose access is that of a member of <paramref name="cur"/> (<c>rec</c> of <c>rec.f</c>, <c>a</c> of <c>a[i]</c>):
    /// a value of a known type, and an indexed property. A reference (<c>obj.f</c>, <c>p^</c>) is read and drops out; a qualifier of an
    /// unknown type gets no access.
    /// </summary>
    private static List<Occurrence>? Through(ExprInfo cur, bool deref = false, bool index = false)
    {
        Called(cur);
        var indexedProperty = index && cur.Sym?.Kind == SymKind.Property;
        if (deref || (IsReference(cur.Type) && !indexedProperty))
        {
            return null;
        }

        if (!indexedProperty && (cur.Type is null || TypeSystem.Structural(cur.Type).Kind is TypeKind.Unknown or TypeKind.TypeParam or TypeKind.Specialization))
        {
            Access(cur, 0);
            return null;
        }

        var shared = cur.Shared is null ? new List<Occurrence>() : [.. cur.Shared];
        if (IsData(cur.Sym) && cur.Occ is not null)
        {
            shared.Add(cur.Occ);
        }

        return shared.Count == 0 ? null : shared;
    }

    /// <summary>An assignment's right-hand side: a function named without arguments is called unless the target may hold a routine.</summary>
    private static void AssignedFrom(ExprInfo target, ExprInfo value)
    {
        if (target.Type is { } t && TypeSystem.Structural(t).Kind is not (TypeKind.Proc or TypeKind.Pointer or TypeKind.Unknown or TypeKind.TypeParam))
        {
            Called(value);
        }
    }

    /// <summary>A designator passed whole as argument <paramref name="index"/> of <paramref name="routine"/>.</summary>
    private static void Argument(Sym routine, int index, ExprInfo arg)
    {
        if (arg.Occ is null && arg.Shared is null)
        {
            return;
        }

        if (index == 0 && routine.External && routine.Owner?.Name == "System" && routine.Name.ToLowerInvariant() is "inc" or "dec" or "include" or "exclude")
        {
            Access(arg, Read | Write);
            return;
        }

        var parameters = routine.Routine?.Params.Where(static p => p.Kind == SymKind.Param).ToList();
        var modifier = parameters is not null && index < parameters.Count ? parameters[index].ParamModifier : null;
        switch (modifier)
        {
            case "" or "const" or "constref":
                return; // read, as recorded
            case "out":
                Access(arg, Write);
                return;
            default:
                Access(arg, 0); // var (read, written or both) or a routine without a known signature
                return;
        }
    }
}
