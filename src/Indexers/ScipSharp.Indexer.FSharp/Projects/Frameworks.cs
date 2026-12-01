using System.Globalization;
using System.Text.RegularExpressions;

namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>Target framework monikers: versions, preprocessor symbols and NuGet folder compatibility.</summary>
internal static partial class Frameworks
{
    /// <summary>The default framework of scripts and loose files: the one the indexer runs on.</summary>
    public static string Default => $"net{Environment.Version.Major}.0";

    /// <summary>The version of a .NET (Core) moniker (<c>net8.0</c>, <c>net8.0-windows</c>, <c>netcoreapp3.1</c>), else null.</summary>
    public static Version? ModernVersion(string tfm)
    {
        var match = ModernRegex().Match(tfm.ToLowerInvariant());
        return match.Success && Version.TryParse(match.Groups[1].Value, out var v) && (v.Major >= 5 || tfm.StartsWith("netcoreapp", StringComparison.OrdinalIgnoreCase)) ? v : null;
    }

    [GeneratedRegex(@"^(?:net|netcoreapp)(\d+\.\d+)(?:-.*)?$")]
    private static partial Regex ModernRegex();

    [GeneratedRegex(@"^netstandard(\d+\.\d+)$")]
    private static partial Regex StandardRegex();

    [GeneratedRegex(@"^net(\d)(\d)(\d?)$")]
    private static partial Regex FrameworkRegex();

    public static Version? StandardVersion(string tfm)
    {
        var match = StandardRegex().Match(tfm.ToLowerInvariant());
        return match.Success && Version.TryParse(match.Groups[1].Value, out var v) ? v : null;
    }

    /// <summary>.NET Framework <c>net472</c> as 4.7.2.</summary>
    public static Version? FrameworkVersion(string tfm)
    {
        var match = FrameworkRegex().Match(tfm.ToLowerInvariant());
        if (!match.Success) return null;
        var third = match.Groups[3].Value.Length > 0 ? int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture) : 0;
        return new Version(int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture), third);
    }

    /// <summary>The preprocessor symbols the SDK defines for a target framework (NET, NET8_0, NET8_0_OR_GREATER, ...).</summary>
    public static IEnumerable<string> Symbols(string tfm)
    {
        if (ModernVersion(tfm) is { } modern)
        {
            var isNet = modern.Major >= 5;
            yield return isNet ? "NET" : "NETCOREAPP";
            if (isNet) yield return "NETCOREAPP";
            yield return $"{(isNet ? "NET" : "NETCOREAPP")}{modern.Major}_{modern.Minor}";
            foreach (var v in new[] { "1_0", "1_1", "2_0", "2_1", "2_2", "3_0", "3_1" })
            {
                yield return $"NETCOREAPP{v}_OR_GREATER";
            }

            for (var major = 5; major <= modern.Major; major++) yield return $"NET{major}_0_OR_GREATER";
        }
        else if (StandardVersion(tfm) is { } standard)
        {
            yield return "NETSTANDARD";
            yield return $"NETSTANDARD{standard.Major}_{standard.Minor}";
        }
        else if (FrameworkVersion(tfm) is not null)
        {
            yield return "NETFRAMEWORK";
            yield return tfm.ToUpperInvariant();
        }
    }

    /// <summary>
    /// How well a NuGet <c>lib/&lt;folder&gt;</c> (or dependency group) suits a project's framework: higher is better,
    /// negative is incompatible. Exact or nearest-lower .NET versions win over .NET Standard, which wins over nothing.
    /// </summary>
    public static int Compatibility(string projectTfm, string folder)
    {
        folder = NormalizeFolder(folder);
        if (folder.Length == 0 || folder == "any") return 1;

        var project = ModernVersion(projectTfm);
        if (ModernVersion(folder) is { } f && project is not null)
        {
            return f <= project ? 1000 + (f.Major * 10) + f.Minor : -1;
        }

        if (StandardVersion(folder) is { } s)
        {
            var max = project is not null ? new Version(2, 1)
                : FrameworkVersion(projectTfm) is { } fx ? (fx >= new Version(4, 6, 1) ? new Version(2, 0) : new Version(1, 6))
                : StandardVersion(projectTfm) ?? new Version(2, 1);
            return s <= max ? 500 + (s.Major * 10) + s.Minor : -1;
        }

        if (FrameworkVersion(folder) is { } framework && FrameworkVersion(projectTfm) is { } projectFramework)
        {
            return framework <= projectFramework ? 800 + (framework.Major * 100) + (framework.Minor * 10) + framework.Build : -1;
        }

        return -1;
    }

    /// <summary>NuGet folder or nuspec group name to a short moniker: <c>.NETStandard2.0</c> → <c>netstandard2.0</c>.</summary>
    private static string NormalizeFolder(string folder)
    {
        var f = folder.ToLowerInvariant();
        if (f.StartsWith(".netstandard", StringComparison.Ordinal)) return "netstandard" + f[".netstandard".Length..];
        if (f.StartsWith(".netcoreapp", StringComparison.Ordinal))
        {
            var version = f[".netcoreapp".Length..];
            return Version.TryParse(version, out var v) && v.Major >= 5 ? "net" + version : "netcoreapp" + version;
        }

        if (f.StartsWith("net") && f.Length > 3 && f.Contains('.', StringComparison.Ordinal) && Version.TryParse(f[3..].Split('-')[0], out _)) return f;
        if (f.StartsWith(".netframework", StringComparison.Ordinal)) return "net" + f[".netframework".Length..].Replace(".", "", StringComparison.Ordinal);
        return f;
    }
}
