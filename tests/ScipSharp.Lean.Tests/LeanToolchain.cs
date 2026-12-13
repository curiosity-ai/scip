namespace ScipSharp.Lean.Tests;

/// <summary>The Lean toolchain the tests read compiled IR from: <c>LEAN_SYSROOT</c> (as the Lean indexer tests use). Tests skip without it.</summary>
internal static class LeanToolchain
{
    /// <summary>Interpreters install themselves in the static <c>Host</c>: test classes that run one share this key so they never overlap.</summary>
    public const string Serial = "lean-interpreter";

    public static string? Lib
    {
        get
        {
            string? sysroot = Environment.GetEnvironmentVariable("LEAN_SYSROOT");
            string? lib = string.IsNullOrEmpty(sysroot) ? null : Path.Combine(sysroot, "lib", "lean");
            return lib is not null && File.Exists(Path.Combine(lib, "Init", "Prelude.ir")) ? lib : null;
        }
    }

    /// <summary>The toolchain's lib/lean, or skip the test.</summary>
    public static string RequireLib(string? version = null)
    {
        string? lib = Lib;
        if (lib is null)
        {
            Skip.Test("no Lean toolchain with .ir files (set LEAN_SYSROOT to a Lean ≥ 4.35 toolchain)");
            return "";
        }
        if (version is not null)
        {
            using var probe = new ScipSharp.Lean.Interpreter.IR.IrLibrary(lib, "Init/Prelude");
            if (probe.LeanVersion != version)
            {
                Skip.Test($"the expected counts are for Lean {version}; LEAN_SYSROOT is {probe.LeanVersion}");
            }
        }
        return lib;
    }

    /// <summary>Run on a thread with a large stack: IR bodies nest deeply, and so does interpreted recursion.</summary>
    public static T OnBigStack<T>(Func<T> f)
    {
        T result = default!;
        Exception? error = null;
        var t = new Thread(() =>
        {
            try
            {
                result = f();
            }
            catch (Exception e)
            {
                error = e;
            }
        }, 256 * 1024 * 1024);
        t.Start();
        t.Join();
        if (error is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        }
        return result;
    }
}
