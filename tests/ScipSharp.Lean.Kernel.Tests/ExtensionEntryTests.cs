using ScipSharp.Lean.Kernel;
using ScipSharp.Lean.Kernel.Olean;
using Xunit;

namespace ScipSharp.Lean.Kernel.Tests;

/// <summary>
/// <see cref="OleanModule.NameEntriesOf"/> and <see cref="OleanModule.NamePairEntriesOf"/> (added in ScipSharp; see
/// src/Lean/Kernel/UPSTREAM.md), on the committed <c>Init.Coe</c> module.
/// </summary>
public class ExtensionEntryTests
{
    private static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "fixtures", "olean", name);

    [Fact]
    public void TagExtensionsAreReadAsNamesNotAsTheirPrefixes()
    {
        using var m = new OleanModule(Fixture("Coe.olean"));
        var protectedNames = m.NameEntriesOf(Name.Parse("Lean.protectedExt"));
        Assert.NotEmpty(protectedNames);
        Assert.Contains(Name.Parse("Coe.recOn"), protectedNames);

        // every entry is a declaration of the module; reading the entries as (Name × α) pairs would give `Coe`, `CoeT`, …
        Assert.All(protectedNames, n => Assert.True(m.Contains(n), $"{n} is not a constant of Init.Coe"));
        Assert.DoesNotContain(Name.Parse("Coe"), protectedNames);
    }

    [Fact]
    public void PairEntriesSkipEntriesOfAnotherShape()
    {
        using var m = new OleanModule(Fixture("Coe.olean"));
        Assert.Empty(m.NamePairEntriesOf(Name.Parse("Lean.aliasExtension")));
        Assert.Empty(m.NamePairEntriesOf(Name.Parse("Lean.protectedExt")));
        Assert.Empty(m.NameEntriesOf(Name.Parse("No.such.extension")));
    }
}
