using ScipSharp.Indexer.Go.Indexing;
using ScipSharp.Testing;

namespace ScipSharp.Indexer.Go.Tests;

/// <summary>Port of scip-go's <c>TestSnapshots</c> harness (internal/index/scip_test.go).</summary>
internal static class SnapshotHarness
{
    public static string SnapshotRoot => Path.Combine(AppContext.BaseDirectory, "testdata", "internal", "testdata", "snapshots");

    public static string InputDir => Path.Combine(SnapshotRoot, "input");

    public static string OutputDir => Path.Combine(SnapshotRoot, "output");

    public static IEnumerable<string> Cases() =>
        Directory.GetDirectories(InputDir).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal);

    public static readonly SymbolFormatter Formatter = new()
    {
        IncludeScheme = static scheme => scheme == "local",
        IncludePackageManager = static _ => false,
        IncludePackageName = static name => !name.StartsWith("sg/", StringComparison.Ordinal),
        IncludePackageVersion = static _ => true,
    };

    /// <summary>
    /// The upstream goldens were generated on macOS: e.g. testdata/conflicting_test_symbols includes a file constrained to
    /// <c>!linux &amp;&amp; !windows &amp;&amp; !freebsd</c>. The harness therefore targets darwin/arm64.
    /// </summary>
    public static Loading.BuildContext Darwin => new()
    {
        GOOS = "darwin",
        GOARCH = "arm64",
        ReleaseMinor = Loading.Loader.GoRootReleaseMinor(Loading.Loader.FindGoRoot(null)) ?? 24,
    };

    public static Index IndexCase(string name)
    {
        var inputDirectory = Path.Combine(InputDir, name);
        var uniform = File.Exists(Path.Combine(inputDirectory, "driver", "main.go"));
        var index = new GoProjectIndexer(new GoIndexOptions
        {
            ModuleRoot = inputDirectory,
            ModuleVersion = "0.1.test",
            ModulePath = "sg/" + name,
            GoStdlibVersion = "go1.22",
            UniformModule = uniform,
            EmitExternalSymbols = false,
            Build = Darwin,
        }).Build();

        // Index nested modules (e.g. local replace targets) on their own, with paths relative to the case root.
        foreach (var gomod in Directory.EnumerateFiles(inputDirectory, "go.mod", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            var dir = Path.GetDirectoryName(gomod)!;
            if (dir == inputDirectory)
            {
                continue;
            }

            var rel = Path.GetRelativePath(inputDirectory, dir).Replace('\\', '/');
            if (rel == "driver")
            {
                continue;
            }

            var modulePath = Loading.GoMod.Parse(File.ReadAllText(gomod)).Module;
            var nested = new GoProjectIndexer(new GoIndexOptions
            {
                ModuleRoot = dir,
                ModuleVersion = "0.1.test",
                ModulePath = modulePath,
                GoStdlibVersion = "go1.22",
                Build = Darwin,
                EmitExternalSymbols = false,
            }).Build();
            foreach (var doc in nested.Documents)
            {
                doc.RelativePath = rel + "/" + doc.RelativePath;
                index.Documents.Add(doc);
            }
        }

        var filtered = index.Documents.Where(d => !d.RelativePath.StartsWith("..", StringComparison.Ordinal)).ToList();
        index.Documents.Clear();
        index.Documents.AddRange(filtered);
        return index;
    }

    /// <summary>Formats the snapshot files of a case, keyed by relative path.</summary>
    public static Dictionary<string, string> Format(string name, Index index)
    {
        var (files, errors) = SnapshotFormatter.FormatSnapshots(index, "//", Formatter, Path.Combine(InputDir, name));
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join("\n", errors.Select(e => e.Message)));
        }

        return files.ToDictionary(f => f.RelativePath.Replace('\\', '/'), f => f.Text, StringComparer.Ordinal);
    }

    public static Dictionary<string, string> Expected(string name)
    {
        var dir = Path.Combine(OutputDir, name);
        if (!Directory.Exists(dir))
        {
            return [];
        }

        return Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(dir, f).Replace('\\', '/'), File.ReadAllText, StringComparer.Ordinal);
    }

    /// <summary>Returns the per-file mismatches (diffs) of a case.</summary>
    public static List<(string File, string Diff)> Compare(string name)
    {
        var actual = Format(name, IndexCase(name));
        var expected = Expected(name);
        var result = new List<(string, string)>();
        foreach (var file in expected.Keys.Union(actual.Keys).Order(StringComparer.Ordinal))
        {
            var e = expected.GetValueOrDefault(file, "");
            var a = actual.GetValueOrDefault(file, "");
            if (e != a)
            {
                result.Add((file, SnapshotTesting.UnifiedDiff(file + " (expected)", file + " (actual)", e, a)));
            }
        }

        return result;
    }
}
