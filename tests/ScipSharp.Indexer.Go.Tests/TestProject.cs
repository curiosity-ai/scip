using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Indexer.Go.Loading;
using ScipSharp.Indexer.Go.Syntax;
using ScipSharp.Indexer.Go.Types;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>A throw-away Go module on disk for tests.</summary>
internal sealed class TestProject : IDisposable
{
    public TestProject(Dictionary<string, string> files, string module = "example.com/m")
    {
        Root = Directory.CreateTempSubdirectory("scip-go-test").FullName;
        if (!files.ContainsKey("go.mod"))
        {
            File.WriteAllText(Path.Combine(Root, "go.mod"), $"module {module}\n\ngo 1.24\n");
        }

        foreach (var (name, content) in files)
        {
            var path = Path.Combine(Root, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
        }
    }

    public TestProject(string mainGo)
        : this(new Dictionary<string, string> { ["main.go"] = mainGo })
    {
    }

    public string Root { get; }

    public Loader Load(bool skipTests = false)
    {
        var loader = new Loader(new LoadOptions { ModuleRoot = Root, ModuleVersion = "v0", GoStdlibVersion = "go1.24", SkipTests = skipTests });
        loader.LoadProject();
        return loader;
    }

    public Index Index(bool skipTests = false, bool emitExternal = true, bool occurrenceRoles = true) => new GoProjectIndexer(new GoIndexOptions
    {
        OccurrenceRoles = occurrenceRoles,
        ModuleRoot = Root,
        ModuleVersion = "v0",
        GoStdlibVersion = "go1.24",
        SkipTests = skipTests,
        EmitExternalSymbols = emitExternal,
    }).Build();

    public void Dispose()
    {
        try
        {
            Directory.Delete(Root, recursive: true);
        }
        catch (IOException)
        {
        }
    }
}

/// <summary>Type-checks a single-file package and answers questions about identifiers in it.</summary>
internal sealed class Checked : IDisposable
{
    private readonly TestProject _project;

    public Checked(string src)
    {
        _project = new TestProject(src);
        Loader = _project.Load();
        Package = Loader.ProjectPackages.Single(p => !p.ImportPath.EndsWith("_test", StringComparison.Ordinal));
    }

    public Loader Loader { get; }

    public GoPackage Package { get; }

    public Info Info => Package.Info!;

    /// <summary>The <paramref name="nth"/> identifier named <paramref name="name"/> in source order.</summary>
    public Ident Ident(string name, int nth = 0)
    {
        var all = new List<Ident>();
        foreach (var f in Package.Files)
        {
            AstWalk.Inspect(f, n =>
            {
                if (n is Ident id && id.Name == name)
                {
                    all.Add(id);
                }

                return true;
            });
        }

        return all.OrderBy(i => i.Pos).ElementAt(nth);
    }

    public GoObject? ObjectOf(string name, int nth = 0)
    {
        var id = Ident(name, nth);
        if (Info.Defs.TryGetValue(id, out var d) && d is not null)
        {
            return d;
        }

        return Info.Uses.GetValueOrDefault(id);
    }

    public string TypeOf(string name, int nth = 0) => TypeString.Of(ObjectOf(name, nth)?.Type, p => p.Name);

    public void Dispose() => _project.Dispose();
}
