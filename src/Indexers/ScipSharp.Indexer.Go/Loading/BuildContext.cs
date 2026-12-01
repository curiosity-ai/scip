using System.Text;

namespace ScipSharp.Indexer.Go.Loading;

/// <summary>
/// Evaluates build constraints (port of the relevant parts of <c>go/build</c> and <c>go/build/constraint</c>):
/// <c>//go:build</c> and <c>// +build</c> lines and <c>_GOOS</c>/<c>_GOARCH</c> file name suffixes.
/// </summary>
internal sealed class BuildContext
{
    private static readonly HashSet<string> KnownOS =
    [
        "aix", "android", "darwin", "dragonfly", "freebsd", "hurd", "illumos", "ios", "js", "linux", "nacl", "netbsd", "openbsd",
        "plan9", "solaris", "wasip1", "windows", "zos",
    ];

    private static readonly HashSet<string> UnixOS =
    [
        "aix", "android", "darwin", "dragonfly", "freebsd", "hurd", "illumos", "ios", "linux", "netbsd", "openbsd", "solaris",
    ];

    private static readonly HashSet<string> KnownArch =
    [
        "386", "amd64", "amd64p32", "arm", "armbe", "arm64", "arm64be", "loong64", "mips", "mipsle", "mips64", "mips64le",
        "mips64p32", "mips64p32le", "ppc", "ppc64", "ppc64le", "riscv", "riscv64", "s390", "s390x", "sparc", "sparc64", "wasm",
    ];

    public string GOOS { get; init; } = "linux";

    public string GOARCH { get; init; } = "amd64";

    public bool CgoEnabled { get; init; }

    /// <summary>Minor version of the Go release, e.g. 24 for go1.24 (go1.N tags with N &lt;= this hold).</summary>
    public int ReleaseMinor { get; init; } = 24;

    public HashSet<string> ExtraTags { get; init; } = [];

    /// <summary>Enabled <c>goexperiment.*</c> tags (default: the toolchain's baseline experiments, see <see cref="DefaultExperiments"/>).</summary>
    public HashSet<string>? Experiments { get; set; }

    /// <summary>
    /// Reads the baseline GOEXPERIMENT flags from GOROOT/src/internal/buildcfg/exp.go (e.g. <c>swissmap</c>,
    /// <c>synchashtriemap</c> in Go 1.24), which the go command enables by default.
    /// </summary>
    public static HashSet<string> DefaultExperiments(string? goRoot, string goarch)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        var regabi = goarch is "amd64" or "arm64" or "loong64" or "ppc64" or "ppc64le" or "riscv64";
        var xchg8 = goarch is "386" or "amd64" or "arm" or "arm64" or "ppc64" or "ppc64le" or "loong64" or "riscv64" or "s390x";
        var file = goRoot is null ? null : Path.Combine(goRoot, "src", "internal", "buildcfg", "exp.go");
        if (file is null || !File.Exists(file))
        {
            foreach (var e in new[] { "coverageredesign", "aliastypeparams", "swissmap", "synchashtriemap" })
            {
                result.Add("goexperiment." + e);
            }

            if (regabi)
            {
                result.Add("goexperiment.regabiwrappers");
                result.Add("goexperiment.regabiargs");
            }

            return result;
        }

        var inBlock = false;
        foreach (var raw in File.ReadLines(file))
        {
            var line = raw.Trim();
            if (line.StartsWith("baseline := goexperiment.Flags{", StringComparison.Ordinal))
            {
                inBlock = true;
                continue;
            }

            if (!inBlock)
            {
                continue;
            }

            if (line.StartsWith('}'))
            {
                break;
            }

            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon <= 0)
            {
                continue;
            }

            var name = line[..colon].Trim();
            var value = line[(colon + 1)..].Trim().TrimEnd(',');
            var on = value switch
            {
                "true" => true,
                "regabiSupported" => regabi,
                "haveXchg8" => xchg8,
                _ => false,
            };
            if (on)
            {
                result.Add("goexperiment." + name.ToLowerInvariant());
            }
        }

        return result;
    }

    public bool MatchTag(string tag)
    {
        if (tag == GOOS || tag == GOARCH || tag == "gc" || ExtraTags.Contains(tag))
        {
            return true;
        }

        if (tag.StartsWith("goexperiment.", StringComparison.Ordinal))
        {
            return Experiments?.Contains(tag) ?? false;
        }

        if (tag == "unix")
        {
            return UnixOS.Contains(GOOS);
        }

        if (tag == "cgo")
        {
            return CgoEnabled;
        }

        if (GOOS == "android" && tag == "linux")
        {
            return true;
        }

        if (GOOS is "illumos" && tag == "solaris")
        {
            return true;
        }

        if (GOOS is "ios" && tag == "darwin")
        {
            return true;
        }

        if (tag.StartsWith("go1.", StringComparison.Ordinal) && int.TryParse(tag.AsSpan(4), out var minor))
        {
            return minor <= ReleaseMinor;
        }

        return false;
    }

    /// <summary>Port of <c>goodOSArchFile</c>: checks the <c>_GOOS</c>, <c>_GOARCH</c> and <c>_test</c> suffixes of a file name.</summary>
    public bool GoodOSArchFile(string name)
    {
        var stem = name;
        var dot = stem.IndexOf('.', StringComparison.Ordinal);
        if (dot >= 0)
        {
            stem = stem[..dot];
        }

        var i = stem.IndexOf('_', StringComparison.Ordinal);
        if (i < 0)
        {
            return true;
        }

        stem = stem[i..];
        var l = stem.Split('_');
        var n = l.Length;
        if (n > 0 && l[n - 1] == "test")
        {
            n--;
        }

        if (n >= 2 && KnownOS.Contains(l[n - 2]) && KnownArch.Contains(l[n - 1]))
        {
            return MatchTag(l[n - 2]) && MatchTag(l[n - 1]);
        }

        if (n >= 1 && (KnownOS.Contains(l[n - 1]) || KnownArch.Contains(l[n - 1])))
        {
            return MatchTag(l[n - 1]);
        }

        return true;
    }

    /// <summary>Evaluates the build constraints in the header of a Go file (before the package clause).</summary>
    public bool ShouldBuild(byte[] content)
    {
        var header = Header(content);
        string? goBuild = null;
        var plusBuild = new List<string>();
        foreach (var line in header)
        {
            if (line.StartsWith("//go:build", StringComparison.Ordinal) && (line.Length == 10 || char.IsWhiteSpace(line[10])))
            {
                goBuild ??= line[10..].Trim();
            }
            else if (line.StartsWith("// +build", StringComparison.Ordinal) || line.StartsWith("//+build", StringComparison.Ordinal))
            {
                plusBuild.Add(line[(line.IndexOf("+build", StringComparison.Ordinal) + 6)..].Trim());
            }
        }

        if (goBuild is not null)
        {
            try
            {
                return new ExprParser(goBuild, this).Parse();
            }
            catch (FormatException)
            {
                return false;
            }
        }

        foreach (var pb in plusBuild)
        {
            // Space-separated options are ORed; comma-separated terms ANDed; all lines ANDed.
            var any = false;
            foreach (var opt in pb.Split(' ', '\t', StringSplitOptions.RemoveEmptyEntries))
            {
                var all = true;
                foreach (var term in opt.Split(','))
                {
                    var neg = term.StartsWith('!');
                    var t = neg ? term[1..] : term;
                    if (MatchTag(t) == neg)
                    {
                        all = false;
                    }
                }

                any |= all;
            }

            if (!any)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Comment lines before the package clause (only line comments, blank lines and block comments are skipped).</summary>
    private static List<string> Header(byte[] content)
    {
        var lines = new List<string>();
        var i = 0;
        var inBlock = false;
        while (i < content.Length)
        {
            var end = Array.IndexOf(content, (byte)'\n', i);
            if (end < 0)
            {
                end = content.Length;
            }

            var line = Encoding.UTF8.GetString(content, i, end - i).TrimEnd('\r').Trim();
            i = end + 1;
            if (inBlock)
            {
                var close = line.IndexOf("*/", StringComparison.Ordinal);
                if (close >= 0)
                {
                    inBlock = false;
                    line = line[(close + 2)..].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }
            }

            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("//", StringComparison.Ordinal))
            {
                lines.Add(line);
                continue;
            }

            if (line.StartsWith("/*", StringComparison.Ordinal))
            {
                var close = line.IndexOf("*/", 2, StringComparison.Ordinal);
                if (close < 0)
                {
                    inBlock = true;
                }

                continue;
            }

            break;
        }

        return lines;
    }

    private sealed class ExprParser(string s, BuildContext ctx)
    {
        private int _i;

        public bool Parse()
        {
            var v = Or();
            Skip();
            if (_i != s.Length)
            {
                throw new FormatException("unexpected token in build constraint");
            }

            return v;
        }

        private void Skip()
        {
            while (_i < s.Length && char.IsWhiteSpace(s[_i]))
            {
                _i++;
            }
        }

        private bool Or()
        {
            var v = And();
            while (true)
            {
                Skip();
                if (_i + 1 < s.Length && s[_i] == '|' && s[_i + 1] == '|')
                {
                    _i += 2;
                    var r = And();
                    v = v || r;
                }
                else
                {
                    return v;
                }
            }
        }

        private bool And()
        {
            var v = Not();
            while (true)
            {
                Skip();
                if (_i + 1 < s.Length && s[_i] == '&' && s[_i + 1] == '&')
                {
                    _i += 2;
                    var r = Not();
                    v = v && r;
                }
                else
                {
                    return v;
                }
            }
        }

        private bool Not()
        {
            Skip();
            if (_i < s.Length && s[_i] == '!')
            {
                _i++;
                return !Not();
            }

            if (_i < s.Length && s[_i] == '(')
            {
                _i++;
                var v = Or();
                Skip();
                if (_i >= s.Length || s[_i] != ')')
                {
                    throw new FormatException("missing )");
                }

                _i++;
                return v;
            }

            var start = _i;
            while (_i < s.Length && (char.IsLetterOrDigit(s[_i]) || s[_i] is '_' or '.'))
            {
                _i++;
            }

            if (start == _i)
            {
                throw new FormatException("expected tag");
            }

            return ctx.MatchTag(s[start.._i]);
        }
    }
}
