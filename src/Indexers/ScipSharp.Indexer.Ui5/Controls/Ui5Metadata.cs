using System.IO.Compression;
using System.Text;

namespace ScipSharp.Indexer.Ui5.Controls;

/// <summary>What a member of a UI5 managed object is.</summary>
internal enum MemberKind
{
    Property,
    Event,
    Aggregation,
    Association,

    /// <summary>A special setting (<c>id</c>, <c>controllerName</c>, <c>fragmentName</c>, <c>models</c> ...).</summary>
    Special,
}

/// <summary>A property, event, aggregation, association or special setting declared by <see cref="Owner"/>.</summary>
/// <param name="Start">For members of project (custom) controls: offset of the declaration in the script, else -1.</param>
internal sealed record Ui5Member(string Name, MemberKind Kind, string Type, bool Multiple, bool Deprecated, string Description, Ui5Class Owner, int Start = -1)
{
    public string KindName => Kind switch
    {
        MemberKind.Property => "property",
        MemberKind.Event => "event",
        MemberKind.Aggregation => "aggregation",
        MemberKind.Association => "association",
        _ => "special setting",
    };

    /// <summary>Hover text: <c>(property) sap.m.Button#text: string</c> and the short description.</summary>
    public string Documentation
    {
        get
        {
            var sb = new StringBuilder();
            sb.Append("```\n(").Append(KindName).Append(") ").Append(Owner.Name).Append('#').Append(Name);
            if (Type.Length > 0)
            {
                sb.Append(": ").Append(Type);
                if (Multiple)
                {
                    sb.Append("[]");
                }
            }

            sb.Append("\n```");
            if (Deprecated)
            {
                sb.Append("\n\n**Deprecated.**");
            }

            if (Description.Length > 0)
            {
                sb.Append("\n\n").Append(Description);
            }

            return sb.ToString();
        }
    }
}

/// <summary>A UI5 managed-object class (control, element, component ...) with the members it declares itself.</summary>
internal sealed class Ui5Class(string name, string library, string baseClass, string defaultAggregation, bool deprecated, string description)
{
    public string Name { get; } = name;

    public string Library { get; } = library;

    public string BaseClass { get; set; } = baseClass;

    public string DefaultAggregation { get; set; } = defaultAggregation;

    public bool Deprecated { get; } = deprecated;

    public string Description { get; } = description;

    public Dictionary<string, Ui5Member> Members { get; } = new(StringComparer.Ordinal);

    public string Documentation
    {
        get
        {
            var sb = new StringBuilder("UI5 class ").Append(Name);
            if (BaseClass.Length > 0)
            {
                sb.Append(" extends ").Append(BaseClass);
            }

            if (Deprecated)
            {
                sb.Append("\n\n**Deprecated.**");
            }

            if (Description.Length > 0)
            {
                sb.Append("\n\n").Append(Description);
            }

            return sb.ToString();
        }
    }
}

/// <summary>
/// The control metadata of the main OpenUI5 libraries (class → base class, properties, events, aggregations, associations,
/// special settings, default aggregation, deprecation, short description), embedded as <c>ui5-metadata.tsv.gz</c>. The
/// file is generated from the OpenUI5 SDK's <c>api.json</c> files by <c>tools/generate-ui5-metadata.py</c> (see its
/// header for the format and <c>THIRD-PARTY-NOTICES.md</c> for the licence).
/// </summary>
internal sealed class Ui5Metadata
{
    /// <summary>Root of every managed-object class hierarchy; a chain that reaches it is complete.</summary>
    public const string ManagedObject = "sap.ui.base.ManagedObject";

    private static readonly Lazy<Ui5Metadata> Embedded = new(Load);

    private readonly Dictionary<string, Ui5Class> _classes = new(StringComparer.Ordinal);

    public static Ui5Metadata Default => Embedded.Value;

    /// <summary>E.g. <c>OpenUI5 1.136.22</c>.</summary>
    public string Version { get; private set; } = "";

    public int ClassCount => _classes.Count;

    public Ui5Class? Class(string name) => _classes.GetValueOrDefault(name);

    private static Ui5Metadata Load()
    {
        var metadata = new Ui5Metadata();
        using var stream = typeof(Ui5Metadata).Assembly.GetManifestResourceStream("ui5-metadata.tsv.gz");
        if (stream is null)
        {
            return metadata;
        }

        using var gzip = new GZipStream(stream, CompressionMode.Decompress);
        using var reader = new StreamReader(gzip, Encoding.UTF8);
        metadata.Parse(reader);
        return metadata;
    }

    internal void Parse(TextReader reader)
    {
        var library = "";
        Ui5Class? current = null;
        while (reader.ReadLine() is { } line)
        {
            var f = line.Split('\t');
            switch (f[0])
            {
                case "#ui5-metadata" when f.Length > 1:
                    Version = f[1];
                    break;
                case "L" when f.Length > 1:
                    library = f[1];
                    break;
                case "C" when f.Length > 5:
                    current = new Ui5Class(f[1], library, f[2], f[3], f[4].Contains('d', StringComparison.Ordinal), f[5]);
                    _classes[current.Name] = current;
                    break;
                case "p" or "e" or "a" or "s" or "x" when current is not null && f.Length > 4:
                    var kind = f[0] switch
                    {
                        "p" => MemberKind.Property,
                        "e" => MemberKind.Event,
                        "a" => MemberKind.Aggregation,
                        "s" => MemberKind.Association,
                        _ => MemberKind.Special,
                    };
                    current.Members.TryAdd(f[1], new Ui5Member(f[1], kind, f[2], f[3].Contains('m', StringComparison.Ordinal), f[3].Contains('d', StringComparison.Ordinal), f[4], current));
                    break;
            }
        }
    }
}

/// <summary>
/// The embedded library metadata plus the custom controls of the project (<c>Control.extend("my.Ctrl", {metadata: …})</c>,
/// TypeScript classes with <c>static metadata</c>). Lookups walk the base class chain (bounded, cycle-safe).
/// </summary>
internal sealed class Ui5ClassRegistry(Ui5Metadata library)
{
    private const int MaxChain = 64;

    private readonly Dictionary<string, Ui5Class> _custom = new(StringComparer.Ordinal);

    public Ui5Metadata Library { get; } = library;

    public void AddCustom(Ui5Class c) => _custom.TryAdd(c.Name, c);

    public bool IsCustom(string name) => _custom.ContainsKey(name);

    public Ui5Class? Class(string name) => _custom.GetValueOrDefault(name) ?? Library.Class(name);

    /// <summary>The class and its known ancestors, most derived first.</summary>
    public IEnumerable<Ui5Class> Chain(string name)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var c = Class(name); c is not null && seen.Count < MaxChain && seen.Add(c.Name); c = c.BaseClass.Length > 0 ? Class(c.BaseClass) : null)
        {
            yield return c;
        }
    }

    /// <summary>Whether the whole base class chain of <paramref name="name"/> is known (it reaches <c>sap.ui.base.ManagedObject</c>).</summary>
    public bool IsComplete(string name) => Chain(name).Any(c => c.Name == Ui5Metadata.ManagedObject);

    /// <summary>The member named <paramref name="member"/> declared by <paramref name="className"/> or one of its ancestors.</summary>
    public Ui5Member? Member(string className, string member)
    {
        foreach (var c in Chain(className))
        {
            if (c.Members.TryGetValue(member, out var m))
            {
                return m;
            }
        }

        return null;
    }

    /// <summary>The default aggregation of <paramref name="className"/> (inherited if not declared), resolved to its declaration.</summary>
    public Ui5Member? DefaultAggregation(string className)
    {
        foreach (var c in Chain(className))
        {
            if (c.DefaultAggregation.Length > 0)
            {
                return Member(c.Name, c.DefaultAggregation);
            }
        }

        return null;
    }
}
