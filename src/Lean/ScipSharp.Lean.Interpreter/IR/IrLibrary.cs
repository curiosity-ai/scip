using ScipSharp.Lean.Runtime.Compacted;
using ScipSharp.Tenet.Kernel;

namespace ScipSharp.Lean.Interpreter.IR;

/// <summary>
/// The compiled IR of a set of modules: every <c>.ir</c> file below the given directories is mapped and its declaration
/// names are indexed (from the <c>Lean.IR.declMapExt</c> entry of the module data); bodies are decoded on first use.
/// Lean's core alone has about 420,000 function bodies, so decoding them eagerly would cost seconds and gigabytes.
/// </summary>
public sealed class IrLibrary : IDisposable
{
    private static readonly Name DeclMapExt = Name.Of("Lean", "IR", "declMapExt");
    private static readonly Name ExportAttr = Name.Of("Lean", "exportAttr");

    private readonly List<IrDecoder> _modules = [];
    private readonly Dictionary<Name, (IrDecoder Module, ulong Addr)> _index = new();
    private readonly Dictionary<Name, Decl> _decoded = new();
    private readonly object _lock = new();
    private readonly List<string> _irPaths = [];
    private Dictionary<string, Name>? _exports;

    /// <summary>Index the <c>.ir</c> files under <paramref name="libRoot"/> (a toolchain's or package's <c>lib/lean</c>), optionally only below <paramref name="subdirs"/>.</summary>
    public IrLibrary(string libRoot, params string[] subdirs)
    {
        LibRoot = libRoot;
        IEnumerable<string> roots = subdirs.Length == 0 ? [libRoot] : subdirs.Select(s => Path.Combine(libRoot, s));
        foreach (string root in roots)
        {
            IEnumerable<string> files = Directory.Exists(root)
                ? Directory.EnumerateFiles(root, "*.ir", SearchOption.AllDirectories)
                : File.Exists(root + ".ir") ? [root + ".ir"] : [];
            foreach (string ir in files.Order(StringComparer.Ordinal))
            {
                AddModule(ir);
            }
        }
    }

    public string LibRoot { get; }

    public int ModuleCount => _modules.Count;

    public int DeclCount => _index.Count;

    public IEnumerable<Name> DeclNames => _index.Keys;

    public string LeanVersion => _modules.Count > 0 ? _modules[0].Region.LeanVersion : "";

    private void AddModule(string irPath)
    {
        string sig = irPath + ".sig";
        var region = new CompactedRegion(File.Exists(sig) ? [sig, irPath] : [irPath]);
        var decoder = new IrDecoder(region);
        _modules.Add(decoder);
        _irPaths.Add(irPath);
        ulong root = region.Root;
        ulong entries = region.Field(root, 4);
        for (long i = 0; i < region.ArraySize(entries); i++)
        {
            ulong pair = region.ArrayElement(entries, i);
            if (!decoder.DecodeName(region.Field(pair, 0)).Equals(DeclMapExt))
            {
                continue;
            }
            ulong decls = region.Field(pair, 1);
            for (long k = 0; k < region.ArraySize(decls); k++)
            {
                ulong d = region.ArrayElement(decls, k);
                _index.TryAdd(decoder.DeclName(d), (decoder, d));
            }
        }
    }

    public bool Contains(Name n) => _index.ContainsKey(n);

    /// <summary>
    /// The declaration that a Lean <c>@[export sym]</c> attribute names for the C symbol <paramref name="symbol"/>, or null.
    /// Some <c>@[extern]</c> declarations are implemented in Lean this way, in a later module (<c>lean_whnf</c> is
    /// <c>Lean.Meta.whnfImp</c>). The attribute is not in the <c>.ir</c> files but in each module's <c>.olean</c> parts
    /// (<c>Lean.exportAttr</c> entries, pairs of declaration and C name); they are read once, on first use, which for all
    /// of core is about half a second.
    /// </summary>
    public Name? ExportTarget(string symbol)
    {
        lock (_lock)
        {
            _exports ??= ReadExports();
            return _exports.GetValueOrDefault(symbol);
        }
    }

    private Dictionary<string, Name> ReadExports()
    {
        var map = new Dictionary<string, Name>(StringComparer.Ordinal);
        foreach (string ir in _irPaths)
        {
            string olean = Path.ChangeExtension(ir, ".olean");
            if (!File.Exists(olean))
            {
                continue;
            }
            // Each part has its own root module data; a later part can point into the earlier ones.
            var parts = new List<string> { olean };
            foreach (string suffix in (string[])[".server", ".private"])
            {
                if (File.Exists(olean + suffix))
                {
                    parts.Add(olean + suffix);
                }
            }
            for (int n = 1; n <= parts.Count; n++)
            {
                using var region = new CompactedRegion(parts.Take(n));
                var decoder = new IrDecoder(region);
                ulong entries = region.Field(region.Root, 4);
                for (long i = 0; i < region.ArraySize(entries); i++)
                {
                    ulong pair = region.ArrayElement(entries, i);
                    if (!decoder.DecodeName(region.Field(pair, 0)).Equals(ExportAttr))
                    {
                        continue;
                    }
                    ulong exports = region.Field(pair, 1);
                    for (long k = 0; k < region.ArraySize(exports); k++)
                    {
                        ulong e = region.ArrayElement(exports, k);
                        map.TryAdd(decoder.DecodeName(region.Field(e, 1)).ToString(), decoder.DecodeName(region.Field(e, 0)));
                    }
                }
            }
        }
        return map;
    }

    /// <summary>The declaration named <paramref name="n"/>, decoded on first use; null when no module has it.</summary>
    public Decl? Find(Name n)
    {
        lock (_lock)
        {
            if (_decoded.TryGetValue(n, out Decl? d))
            {
                return d;
            }
            if (!_index.TryGetValue(n, out var at))
            {
                return null;
            }
            d = at.Module.DecodeDecl(at.Addr);
            _decoded[n] = d;
            return d;
        }
    }

    /// <summary>Decode every declaration (for tests and statistics): returns the declarations, failing on the first that does not decode.</summary>
    public IEnumerable<Decl> DecodeAll()
    {
        foreach (Name n in _index.Keys)
        {
            yield return Find(n)!;
        }
    }

    public void Dispose()
    {
        foreach (IrDecoder m in _modules)
        {
            m.Region.Dispose();
        }
    }
}
