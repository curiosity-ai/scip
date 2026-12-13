using System.Runtime.CompilerServices;
using ScipSharp.Lean.Runtime.Compacted;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// <c>Lean.CompactedRegion.read</c>/<c>free</c>: how <c>importModules</c> loads <c>.olean</c> files. A read maps the file,
/// materializes its root as persistent runtime objects, and returns it with a <c>CompactedRegion</c> structure:
/// objects <c>[filePath, root]</c>, then the <c>USize</c> fields <c>size</c>, <c>baseAddr</c>, <c>bufferOffset</c>, then
/// the <c>Bool</c> <c>isMemoryMapped</c> (Lean/CompactedRegion.lean, laid out as Lean's compiler does).
/// </summary>
internal static class CompactedRegionPrims
{
    /// <summary>The mapped region behind each <c>CompactedRegion</c> structure, keyed by its root object.</summary>
    private static readonly ConditionalWeakTable<LeanObject, CompactedRegion> s_regions = new();

    /// <summary><c>CompactedRegion.read fname depRegions</c>: <c>IO (α × CompactedRegion)</c>.</summary>
    [LeanExtern("lean_compacted_region_read")]
    private static Value Read(ReadOnlySpan<Value> a)
    {
        string path = a[^3].As<StringObject>().ToString();
        var deps = new List<CompactedRegion>();
        foreach (Value d in a[^2].As<ArrayObject>().Items)
        {
            Value root = d.As<CtorObject>().Objs[1];
            if (root.Obj is { } r && s_regions.TryGetValue(r, out CompactedRegion? dep))
            {
                deps.Add(dep);
            }
        }
        CompactedRegion read;
        try
        {
            read = new CompactedRegion(path, deps);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return IoPrims.IoError(e, path);
        }
        catch (CompactedFormatException e)
        {
            return IoPrims.UserError($"failed to read file '{path}', invalid header: {e.Message}");
        }
        Value data = read.Materialize(read.Root);
        if (data.Obj is { } obj)
        {
            s_regions.AddOrUpdate(obj, read);
        }
        var scalars = new byte[32];
        BitConverter.TryWriteBytes(scalars.AsSpan(0), (ulong)read.Length);
        BitConverter.TryWriteBytes(scalars.AsSpan(8), read.BaseAddress);
        BitConverter.TryWriteBytes(scalars.AsSpan(16), read.Root - read.BaseAddress);
        scalars[24] = 1;
        Rc.Inc(a[^3]);
        var region = Value.Of(new CtorObject(0, [a[^3], data], scalars));
        return IoPrims.Ok(Value.Of(new CtorObject(0, [data, region])));
    }

    /// <summary>Freeing leaves the objects to the GC: materialized objects never point back into the mapping.</summary>
    [LeanExtern("lean_compacted_region_free")]
    private static Value Free(ReadOnlySpan<Value> a) => IoPrims.Ok(Value.Unit);
}
