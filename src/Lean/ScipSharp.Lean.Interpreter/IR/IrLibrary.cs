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

    private readonly List<IrDecoder> _modules = [];
    private readonly Dictionary<Name, (IrDecoder Module, ulong Addr)> _index = new();
    private readonly Dictionary<Name, Decl> _decoded = new();
    private readonly object _lock = new();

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
