using System.Diagnostics;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Cap.Tests;

public class IndexerTests
{
    [Test]
    public async Task HasCliName()
    {
        await Assert.That(new CapIndexer().Name).IsEqualTo("cap");
        await Assert.That(new CapIndexer().UpstreamProject).StartsWith("(none");
    }

    [Test]
    public async Task WritesAParsableScipFile()
    {
        var output = Path.Combine(Path.GetTempPath(), $"scip-cap-{Guid.NewGuid():N}.scip");
        try
        {
            var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "features");
            var code = await new CapIndexer().IndexAsync(new IndexerOptions(root, output, ["--package-version=9.9.9"]), CancellationToken.None);
            await Assert.That(code).IsEqualTo(0);
            var index = Index.Parser.ParseFrom(File.ReadAllBytes(output));
            await Assert.That(index.Metadata.ToolInfo.Name).IsEqualTo("scip-cap");
            await Assert.That(index.Metadata.TextDocumentEncoding).IsEqualTo(TextEncoding.Utf8);
            await Assert.That(index.Documents.Select(d => d.RelativePath)).Contains("db/schema.cds");
            await Assert.That(index.Documents.Single(d => d.RelativePath == "db/schema.cds").Symbols.Select(s => s.Symbol))
                .Contains("scip-cap npm @test/features 9.9.9 test/library/Books#");
            await Assert.That(TestSupport.Lint(index)).IsEmpty();
        }
        finally
        {
            File.Delete(output);
        }
    }

    [Test]
    public async Task OptionsAreValidated()
    {
        var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "csn-only");
        var output = Path.Combine(Path.GetTempPath(), $"scip-cap-{Guid.NewGuid():N}.scip");
        try
        {
            await Assert.That(await new CapIndexer().IndexAsync(new IndexerOptions(root, output, ["--help"]), CancellationToken.None)).IsEqualTo(0);
            await Assert.That(await new CapIndexer().IndexAsync(new IndexerOptions(root, output, ["--bogus"]), CancellationToken.None)).IsEqualTo(1);
            await Assert.That(await new CapIndexer().IndexAsync(new IndexerOptions(root + "-missing", output, []), CancellationToken.None)).IsEqualTo(1);
            await Assert.That(await new CapIndexer().IndexAsync(new IndexerOptions(root, output, ["--no-node-modules", "--no-i18n", "--exclude-dir=x"]), CancellationToken.None)).IsEqualTo(0);
        }
        finally
        {
            File.Delete(output);
        }
    }

    [Test]
    public async Task NoI18nSkipsPropertiesFiles()
    {
        var index = new CapProjectIndexer(Path.Combine(TestSupport.TestData, "snapshots", "input", "features"), new CapIndexerOptions { IndexI18n = false }).Build();
        await Assert.That(index.Documents.Any(d => d.RelativePath.EndsWith(".properties", StringComparison.Ordinal))).IsFalse();
        await Assert.That(TestSupport.Lint(index)).IsEmpty();
    }

    /// <summary>
    /// Optional cross-check with the CDS compiler: when <c>cds</c> is on the PATH, every definition it compiles from the
    /// features fixture must also be defined by this indexer. Skipped when <c>cds</c> is not installed.
    /// </summary>
    [Test]
    public async Task DefinitionsMatchCdsCompilerWhenAvailable()
    {
        var root = Path.Combine(TestSupport.TestData, "snapshots", "input", "incidents-app");
        string csn;
        try
        {
            var psi = new ProcessStartInfo("cds", ["compile", "db", "srv", "--to", "csn"])
            {
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using var process = Process.Start(psi);
            if (process is null)
            {
                Skip.Test("cds could not be started");
                return;
            }

            csn = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();
            if (process.ExitCode != 0)
            {
                Skip.Test("cds compile failed (missing node modules?)");
                return;
            }
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Skip.Test("cds is not installed");
            return;
        }

        using var json = System.Text.Json.JsonDocument.Parse(csn);
        var names = json.RootElement.GetProperty("definitions").EnumerateObject()
            .Where(p => p.Value.TryGetProperty("kind", out var k) && k.GetString() is "entity" or "type" or "aspect" or "service")
            .Select(p => p.Name)
            .Where(n => !n.StartsWith("sap.common", StringComparison.Ordinal) && !n.Contains(".texts", StringComparison.Ordinal))
            .ToList();
        var index = new CapProjectIndexer(root, new CapIndexerOptions()).Build();
        var defined = index.Documents.SelectMany(d => d.Symbols).Select(s => s.DisplayName).ToHashSet(StringComparer.Ordinal);
        foreach (var name in names)
        {
            await Assert.That(defined).Contains(name[(name.LastIndexOf('.') + 1)..]);
        }
    }
}
