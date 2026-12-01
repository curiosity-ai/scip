module Cross.Program

open System
open System.Collections.Generic
open System.Text

// The same BCL members as ../csharp/Program.cs, for the cross-indexer symbol comparison.
[<EntryPoint>]
let main (args: string[]) =
    Console.WriteLine(42)
    Console.WriteLine("text")
    Console.WriteLine(1.5)
    Console.WriteLine()
    Console.Write('c')
    let list = List<string>()
    list.Add("a")
    let dictionary = Dictionary<string, int>()
    dictionary["a"] <- 1
    let joined = String.Join(", ", list)
    let upper = joined.ToUpperInvariant()
    let builder = StringBuilder()
    builder.Append(upper).Append(args.Length) |> ignore
    let pi = Math.PI
    let max = Math.Max(1, 2)
    let now = DateTime.Now
    let count = Environment.ProcessorCount
    let isEmpty = String.IsNullOrEmpty(upper)
    let parsed = Int32.Parse("3")
    Console.WriteLine(builder.ToString() + string pi + string max + string now + string count + string isEmpty + string parsed + string dictionary.Count)
    0
