namespace ScipSharp.Indexer.Ui5.Text;

/// <summary>A decoded string (XML attribute value or text, JSON string) that remembers where each character came from in the raw source.</summary>
internal class MappedText
{
    /// <summary>The value with character/entity references or escapes replaced.</summary>
    public required string Value { get; init; }

    /// <summary>Source offset of the first character of the raw value.</summary>
    public required int ValueStart { get; init; }

    /// <summary>Source offset just past the raw value.</summary>
    public required int ValueEnd { get; init; }

    /// <summary>Source offset of each decoded character; null when the value contains no references or escapes (offsets are then contiguous).</summary>
    public int[]? Map { get; init; }

    /// <summary>The source offset of decoded index <paramref name="index"/> (the end of the raw value for <c>index == Value.Length</c>).</summary>
    public int SourceOffset(int index)
    {
        if (index >= Value.Length)
        {
            return ValueEnd;
        }

        index = Math.Max(index, 0);
        return Map is null ? ValueStart + index : Map[index];
    }

    /// <summary>The source range of decoded characters [start, end).</summary>
    public (int Start, int End) SourceRange(int start, int end) =>
        end <= start ? (SourceOffset(start), SourceOffset(start)) : (SourceOffset(start), SourceOffset(end - 1) + RawLengthAt(end - 1));

    private int RawLengthAt(int index)
    {
        if (Map is null)
        {
            return 1;
        }

        var next = index + 1 < Map.Length ? Map[index + 1] : ValueEnd;
        // A character produced by an entity reference spans the whole reference; surrogate pairs share one reference.
        return Math.Max(1, next - Map[index]);
    }
}
