using System.Diagnostics;
using System.Text.Json;
using ScipSharp.Indexer.Abap.Objects;
using ScipSharp.Indexer.Abap.Types.Basic;

namespace ScipSharp.Indexer.Abap.Tests;

/// <summary>
/// Optional cross-check against @abaplint/core under node: the CDS and BDEF sources of the RAP fixtures must parse (or
/// not) as upstream, and the elements of the entities must get the same names and types. Set ABAPLINT_CORE to the
/// directory of an installed @abaplint/core (eg. <c>node_modules/@abaplint/core</c>), or have it resolvable by node;
/// skipped otherwise.
/// </summary>
public class AbaplintCrossCheckTests
{
    private const string Script = """
        const path = require("path");
        const fs = require("fs");
        const core = require(process.argv[2]);
        const reg = new core.Registry();
        const walk = (d) => {
          for (const f of fs.readdirSync(d)) {
            const p = path.join(d, f);
            if (fs.statSync(p).isDirectory()) { walk(p); } else { reg.addFile(new core.MemoryFile(f, fs.readFileSync(p, "utf8"))); }
          }
        };
        walk(process.argv[3]);
        reg.parse();
        const out = [];
        for (const o of reg.getObjects()) {
          const type = o.getType();
          if (type === "DDLS") {
            const t = o.parseType(reg);
            out.push({type, name: o.getName(), error: o.hasParserError() === true, projection: o.getTree()?.get().constructor.name === "CDSDefineProjection",
              components: t.getComponents ? t.getComponents().map(c => c.name + ":" + c.type.constructor.name) : []});
          } else if (type === "BDEF" || type === "DDLX") {
            out.push({type, name: o.getName(), error: o.hasParserError() === true, projection: false, components: []});
          }
        }
        console.log(JSON.stringify(out));
        """;

    private sealed record Upstream(string type, string name, bool error, bool projection, List<string> components);

    private static string? FindCore()
    {
        if (Environment.GetEnvironmentVariable("ABAPLINT_CORE") is { Length: > 0 } configured && Directory.Exists(configured))
        {
            return Path.GetFullPath(configured);
        }

        var resolved = Run("node", ["-e", "console.log(require('path').dirname(require.resolve('@abaplint/core/package.json')))"]);
        return resolved is { Length: > 0 } dir && Directory.Exists(dir.Trim()) ? dir.Trim() : null;
    }

    private static string? Run(string file, IEnumerable<string> args)
    {
        try
        {
            var start = new ProcessStartInfo(file) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (var a in args)
            {
                start.ArgumentList.Add(a);
            }

            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEnd();
            process.StandardError.ReadToEnd();
            process.WaitForExit(120_000);
            return process.ExitCode == 0 ? output : null;
        }
#pragma warning disable CA1031 // node not installed
        catch (Exception)
#pragma warning restore CA1031
        {
            return null;
        }
    }

    public static IEnumerable<string> Fixtures() => ["rap", "rap100", "refscen-flight"];

    [Test]
    [MethodDataSource(nameof(Fixtures))]
    public async Task ParsesAndTypesAsAbaplint(string fixture)
    {
        var core = FindCore();
        if (core == null)
        {
            Skip.Test("node with @abaplint/core is not available (set ABAPLINT_CORE)");
        }

        var src = Path.Combine(AppContext.BaseDirectory, "testdata", fixture, "src");
        var script = Path.Combine(Path.GetTempPath(), $"scip-abap-crosscheck-{Guid.NewGuid():N}.js");
        await File.WriteAllTextAsync(script, Script);
        string? json;
        try
        {
            json = Run("node", [script, core!, src]);
        }
        finally
        {
            File.Delete(script);
        }

        if (json == null)
        {
            Skip.Test("@abaplint/core could not be run");
        }

        var upstream = JsonSerializer.Deserialize<List<Upstream>>(json!)!;
        var reg = new Registry();
        foreach (var file in Directory.EnumerateFiles(src, "*", SearchOption.AllDirectories))
        {
            reg.AddFile(new Files.MemoryFile(Path.GetFileName(file), await File.ReadAllTextAsync(file)));
        }

        reg.Parse();
        var differences = new List<string>();
        foreach (var u in upstream)
        {
            var o = reg.GetObject(u.type, u.name);
            var error = o switch
            {
                DataDefinition d => d.HasParserError() == true,
                BehaviorDefinition b => b.HasParserError(),
                CDSMetadataExtension x => x.HasParserError() == true,
                _ => true,
            };
            if (error != u.error)
            {
                differences.Add($"{u.type} {u.name}: parser error {error}, upstream {u.error}");
            }

            if (o is DataDefinition ddls)
            {
                var components = ddls.ParseType(reg) is StructureType s ? s.GetComponents().Select(c => c.Name + ":" + c.Type.GetType().Name).ToList() : [];
                // projections get the types of their base here, upstream leaves them void: only the names are compared
                var expected = u.projection ? u.components.Select(c => c.Split(':')[0]).ToList() : u.components;
                var actual = u.projection ? components.Select(c => c.Split(':')[0]).ToList() : components;
                if (!expected.SequenceEqual(actual))
                {
                    differences.Add($"DDLS {u.name}: {string.Join(",", actual)} upstream {string.Join(",", expected)}");
                }
            }
        }

        await Assert.That(upstream.Count).IsGreaterThan(0);
        await Assert.That(differences).IsEmpty();
    }
}
