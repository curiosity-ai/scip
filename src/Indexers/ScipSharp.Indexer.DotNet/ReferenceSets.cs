using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace ScipSharp.Indexer.DotNet;

/// <summary>
/// What a project compiles against when it is loaded without MSBuild: one of the reference-assembly sets bundled with the
/// indexer, picked by the target framework, and the preprocessor symbols the SDK defines for that framework.
/// </summary>
/// <remarks>
/// .NET 8, 9, 10 and 11 have a set each, so the package version in an external symbol (<c>System.Runtime 8.0.0.0</c>) is the
/// one MSBuild would write; older modern targets use .NET 8's, newer ones .NET 11's, which define everything they can use.
/// .NET Framework (4.7.2), .NET Standard (2.0) and ASP.NET Core (10) have one set each.
/// </remarks>
internal static partial class ReferenceSets
{
    private static readonly string[] NetCoreAppVersions = ["1_0", "1_1", "2_0", "2_1", "2_2", "3_0", "3_1"];

    private static readonly Version[] NetStandardVersions = [new(1, 0), new(1, 1), new(1, 2), new(1, 3), new(1, 4), new(1, 5), new(1, 6), new(2, 0), new(2, 1)];

    private static readonly string[] NetFrameworkVersions = ["20", "35", "40", "45", "451", "452", "46", "461", "462", "47", "471", "472", "48", "481"];

    public static IEnumerable<MetadataReference> For(string targetFramework, bool aspNetCore)
    {
        var framework = targetFramework.ToLowerInvariant();

        if (framework.StartsWith("netstandard", StringComparison.Ordinal)) return Basic.Reference.Assemblies.NetStandard20.References.All;

        if (IsNetFramework(framework)) return Basic.Reference.Assemblies.Net472.References.All;

        // The ASP.NET Core set holds the core one as well.
        if (aspNetCore) return Basic.Reference.Assemblies.AspNet100.References.All;

        return FrameworkVersion(framework).Major switch
        {
            10          => Basic.Reference.Assemblies.Net100.References.All,
            9           => Basic.Reference.Assemblies.Net90.References.All,
            > 0 and < 9 => Basic.Reference.Assemblies.Net80.References.All,
            _           => Basic.Reference.Assemblies.Net110.References.All,
        };
    }

    /// <summary><c>net5.0</c> and later, with or without a platform suffix (<c>net8.0-windows</c>).</summary>
    public static bool IsModernNet(string targetFramework) => ModernNetRegex().IsMatch(targetFramework);

    /// <summary>.NET Framework: <c>net48</c>, <c>net472</c>, <c>net35</c> (no dot), as opposed to <c>net8.0</c>.</summary>
    public static bool IsNetFramework(string targetFramework) => NetFrameworkRegex().IsMatch(targetFramework);

    public static Version FrameworkVersion(string targetFramework)
    {
        var match = ModernNetRegex().Match(targetFramework);

        return match.Success ? new Version(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value)) : new Version(0, 0);
    }

    /// <summary>The symbols the SDK defines for a target framework (<c>NET</c>, <c>NET8_0</c>, <c>NET8_0_OR_GREATER</c>, …).</summary>
    public static IEnumerable<string> FrameworkSymbols(string targetFramework)
    {
        var framework = targetFramework.ToLowerInvariant();
        var modern = ModernNetRegex().Match(framework);

        if (modern.Success)
        {
            var major = int.Parse(modern.Groups[1].Value);
            var minor = int.Parse(modern.Groups[2].Value);

            yield return "NET";
            yield return "NETCOREAPP";
            yield return $"NET{major}_{minor}";

            for (var v = 5; v <= major; v++) yield return $"NET{v}_0_OR_GREATER";

            foreach (var core in NetCoreAppVersions) yield return $"NETCOREAPP{core}_OR_GREATER";

            yield break;
        }

        var standard = NetStandardRegex().Match(framework);

        if (standard.Success)
        {
            var version = new Version(int.Parse(standard.Groups[1].Value), int.Parse(standard.Groups[2].Value));

            yield return "NETSTANDARD";
            yield return $"NETSTANDARD{version.Major}_{version.Minor}";

            foreach (var v in NetStandardVersions.Where(v => v <= version))
            {
                yield return $"NETSTANDARD{v.Major}_{v.Minor}_OR_GREATER";
            }

            yield break;
        }

        var netFramework = NetFrameworkRegex().Match(framework);

        if (netFramework.Success)
        {
            var digits = netFramework.Groups[1].Value;

            yield return "NETFRAMEWORK";
            yield return "NET" + digits;

            foreach (var v in NetFrameworkVersions.Where(v => string.CompareOrdinal(v.PadRight(3, '0'), digits.PadRight(3, '0')) <= 0))
            {
                yield return $"NET{v}_OR_GREATER";
            }
        }
    }

    [GeneratedRegex(@"^net(\d+)\.(\d+)(-.*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex ModernNetRegex();

    [GeneratedRegex(@"^netstandard(\d+)\.(\d+)$", RegexOptions.IgnoreCase)]
    private static partial Regex NetStandardRegex();

    [GeneratedRegex(@"^net(\d{2,3})$", RegexOptions.IgnoreCase)]
    private static partial Regex NetFrameworkRegex();
}
