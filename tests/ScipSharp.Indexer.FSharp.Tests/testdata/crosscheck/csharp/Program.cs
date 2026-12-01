using System;
using System.Collections.Generic;
using System.Text;

namespace Cross;

// The same BCL members as ../fsharp/Program.fs, for the cross-indexer symbol comparison.
public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(42);
        Console.WriteLine("text");
        Console.WriteLine(1.5);
        Console.WriteLine();
        Console.Write('c');
        var list = new List<string>();
        list.Add("a");
        var dictionary = new Dictionary<string, int>();
        dictionary["a"] = 1;
        var joined = string.Join(", ", list);
        var upper = joined.ToUpperInvariant();
        var builder = new StringBuilder();
        builder.Append(upper).Append(args.Length);
        var pi = Math.PI;
        var max = Math.Max(1, 2);
        var now = DateTime.Now;
        var count = Environment.ProcessorCount;
        var isEmpty = string.IsNullOrEmpty(upper);
        var parsed = int.Parse("3");
        Console.WriteLine(builder.ToString() + pi + max + now + count + isEmpty + parsed + dictionary.Count);
    }
}
