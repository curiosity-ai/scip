using System.Collections.Concurrent;
using System.Diagnostics;
using System.Numerics;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// Child processes (<c>IO.Process.spawn</c> and <c>Child.wait</c>/<c>tryWait</c>/<c>kill</c>/<c>pid</c>/<c>takeStdin</c>) and the
/// clocks <c>Std.Time</c> and <c>Std.Internal.UV</c> read, as process.cpp, io.cpp and uv/system.cpp implement them.
/// <para>
/// Layouts (Init/System/IO.lean, process.cpp): <c>SpawnArgs</c> is <c>[StdioConfig, cmd, args, cwd?, env]</c> with the bytes
/// <c>inheritEnv</c>, <c>setsid</c>; <c>StdioConfig</c> is three bytes (<c>Stdio</c>: piped 0, inherit 1, null 2); a <c>Child</c> is
/// <c>[stdin, stdout, stderr]</c> (a handle for a piped stream, else unit) with the pid (4 bytes) and <c>setsid</c>.
/// </para>
/// </summary>
internal static class ProcessPrims
{
    /// <summary>Children by pid, for <c>wait</c> and <c>kill</c> (the C runtime uses <c>waitpid</c> on the pid alone).</summary>
    private static readonly ConcurrentDictionary<int, Process> s_children = new();

    private const int Piped = 0, Inherit = 1, Null = 2;

    [LeanExtern("lean_io_process_spawn")]
    private static Value Spawn(ReadOnlySpan<Value> a)
    {
        var args = a[0].As<CtorObject>();
        byte[] stdio = args.Objs[0].Obj is CtorObject cfg ? cfg.Scalars! : [(byte)args.Objs[0].Bits, 0, 0];
        int stdin = stdio[0], stdout = stdio[1], stderr = stdio[2];
        string cmd = args.Objs[1].As<StringObject>().ToString();
        var start = new ProcessStartInfo(cmd)
        {
            UseShellExecute = false,
            RedirectStandardInput = stdin != Inherit,
            RedirectStandardOutput = stdout != Inherit,
            RedirectStandardError = stderr != Inherit,
        };
        foreach (Value arg in args.Objs[2].As<ArrayObject>().Items)
        {
            start.ArgumentList.Add(arg.As<StringObject>().ToString());
        }
        if (args.Objs[3].Obj is CtorObject { Tag: 1 } cwd)
        {
            start.WorkingDirectory = cwd.Objs[0].As<StringObject>().ToString();
        }
        else
        {
            start.WorkingDirectory = System.Environment.CurrentDirectory;
        }
        bool inheritEnv = args.Scalars![0] != 0, setsid = args.Scalars[1] != 0;
        if (!inheritEnv)
        {
            start.Environment.Clear();
        }
        foreach (Value pair in args.Objs[4].As<ArrayObject>().Items)
        {
            var p = pair.As<CtorObject>();
            string key = p.Objs[0].As<StringObject>().ToString();
            if (p.Objs[1].Obj is CtorObject { Tag: 1 } some)
            {
                start.Environment[key] = some.Objs[0].As<StringObject>().ToString();
            }
            else
            {
                start.Environment.Remove(key);
            }
        }
        if (stdin == Inherit)
        {
            Host.Stdout.Flush(); // as spawn flushes std::cout before the child shares it
        }
        Process process;
        try
        {
            process = Process.Start(start) ?? throw new IOException($"could not execute external process '{cmd}'");
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // as with fork + a failing execvp: the child reports on its stderr and exits with 255
            return FailedChild(cmd, stdin, stdout, stderr, setsid);
        }
        s_children[process.Id] = process;
        Value childStdin = Value.Box(0), childStdout = Value.Box(0), childStderr = Value.Box(0);
        if (stdin == Piped)
        {
            childStdin = Handle(process.StandardInput.BaseStream);
        }
        else if (stdin == Null)
        {
            process.StandardInput.Close();
        }
        if (stdout == Piped)
        {
            childStdout = Handle(process.StandardOutput.BaseStream);
        }
        else if (stdout == Null)
        {
            _ = process.StandardOutput.BaseStream.CopyToAsync(Stream.Null);
        }
        if (stderr == Piped)
        {
            childStderr = Handle(process.StandardError.BaseStream);
        }
        else if (stderr == Null)
        {
            _ = process.StandardError.BaseStream.CopyToAsync(Stream.Null);
        }
        var scalars = new byte[8];
        BitConverter.TryWriteBytes(scalars.AsSpan(0, 4), (uint)process.Id);
        scalars[4] = (byte)(setsid ? 1 : 0);
        return IoPrims.Ok(Value.Of(new CtorObject(0, [childStdin, childStdout, childStderr], scalars)));
    }

    private static Value Handle(Stream s) => Value.Of(new ExternalObject(new IoPrims.HandleData(null, s)));

    /// <summary>Children whose program could not be started, by their (made-up) pid: they have exited with 255.</summary>
    private static readonly ConcurrentDictionary<int, uint> s_failed = new();
    private static int s_fakePid = 0x7F000000;

    private static Value FailedChild(string cmd, int stdin, int stdout, int stderr, bool setsid)
    {
        int pid = Interlocked.Increment(ref s_fakePid);
        s_failed[pid] = 255;
        string message = $"could not execute external process '{cmd}'\n";
        Value childStderr = Value.Box(0);
        if (stderr == Piped)
        {
            childStderr = Handle(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(message), writable: false));
        }
        else if (stderr == Inherit)
        {
            Host.Stderr.Write(message);
        }
        Value childStdin = stdin == Piped ? Handle(Stream.Null) : Value.Box(0);
        Value childStdout = stdout == Piped ? Handle(new MemoryStream([], writable: false)) : Value.Box(0);
        var scalars = new byte[8];
        BitConverter.TryWriteBytes(scalars.AsSpan(0, 4), (uint)pid);
        scalars[4] = (byte)(setsid ? 1 : 0);
        return IoPrims.Ok(Value.Of(new CtorObject(0, [childStdin, childStdout, childStderr], scalars)));
    }

    private static int Pid(Value child) => (int)BitConverter.ToUInt32(child.As<CtorObject>().Scalars!, 0);

    /// <summary>The exit status, or 128 + the signal for a killed child (bash's convention, which .NET follows on Unix too).</summary>
    private static uint ExitCode(Process p) => (uint)p.ExitCode;

    [LeanExtern("lean_io_process_child_wait")]
    private static Value Wait(ReadOnlySpan<Value> a)
    {
        if (s_failed.TryGetValue(Pid(a[1]), out uint failed))
        {
            return IoPrims.Ok(Value.Box(failed));
        }
        if (!s_children.TryGetValue(Pid(a[1]), out Process? p))
        {
            return IoPrims.UserError("no child process with that id");
        }
        p.WaitForExit();
        return IoPrims.Ok(Value.Box(ExitCode(p)));
    }

    [LeanExtern("lean_io_process_child_try_wait")]
    private static Value TryWait(ReadOnlySpan<Value> a)
    {
        if (s_failed.TryGetValue(Pid(a[1]), out uint failed))
        {
            return IoPrims.Ok(Value.Of(new CtorObject(1, [Value.Box(failed)])));
        }
        if (!s_children.TryGetValue(Pid(a[1]), out Process? p))
        {
            return IoPrims.UserError("no child process with that id");
        }
        return IoPrims.Ok(p.HasExited ? Value.Of(new CtorObject(1, [Value.Box(ExitCode(p))])) : Value.Box(0));
    }

    [LeanExtern("lean_io_process_child_kill")]
    private static Value Kill(ReadOnlySpan<Value> a)
    {
        if (s_children.TryGetValue(Pid(a[1]), out Process? p))
        {
            bool setsid = a[1].As<CtorObject>().Scalars![4] != 0;
            try
            {
                p.Kill(entireProcessTree: setsid);
            }
            catch (InvalidOperationException)
            {
                // already exited
            }
        }
        return IoPrims.Ok(Value.Unit);
    }

    [LeanExtern("lean_io_process_child_pid")]
    private static Value ChildPid(ReadOnlySpan<Value> a) => Value.Box((uint)Pid(a[1]));

    /// <summary><c>Child.takeStdin</c>: the stdin handle and the child without it (the child is consumed).</summary>
    [LeanExtern("lean_io_process_child_take_stdin")]
    private static Value TakeStdin(ReadOnlySpan<Value> a)
    {
        var child = a[1].As<CtorObject>();
        Value stdin = child.Objs[0];
        Rc.Inc(stdin);
        Rc.Inc(child.Objs[1]);
        Rc.Inc(child.Objs[2]);
        var rest = new CtorObject(0, [Value.Box(0), child.Objs[1], child.Objs[2]], (byte[])child.Scalars!.Clone());
        Rc.Dec(a[1]);
        return IoPrims.Ok(Value.Of(new CtorObject(0, [stdin, Value.Of(rest)])));
    }

    // ---- clocks

    /// <summary><c>Std.Time.Timestamp.now</c>: seconds and nanoseconds since the epoch, as two <c>Int</c>s (io.cpp).</summary>
    [LeanExtern("lean_get_current_time")]
    private static Value CurrentTime(ReadOnlySpan<Value> a)
    {
        long ns = (DateTime.UtcNow - DateTime.UnixEpoch).Ticks * 100;
        return IoPrims.Ok(Value.Of(new CtorObject(0, [IntPrims.Make(new BigInteger(ns / 1_000_000_000)), IntPrims.Make(new BigInteger(ns % 1_000_000_000))])));
    }

    /// <summary><c>uv_hrtime</c>: a monotonic clock in nanoseconds.</summary>
    [LeanExtern("lean_uv_hrtime")]
    private static Value HrTime(ReadOnlySpan<Value> a) =>
        IoPrims.Ok(Value.Box((ulong)(Stopwatch.GetTimestamp() * (1_000_000_000.0 / Stopwatch.Frequency))));

    /// <summary><c>uv_uptime</c>: seconds since the system started.</summary>
    [LeanExtern("lean_uv_uptime")]
    private static Value Uptime(ReadOnlySpan<Value> a) => IoPrims.Ok(Value.Box((ulong)(System.Environment.TickCount64 / 1000)));

    /// <summary>The Windows time-zone database (ICU) is not used on other systems; Lean reads tzdata files there.</summary>
    [LeanExtern("lean_windows_get_next_transition")]
    [LeanExtern("lean_get_windows_local_timezone_id_at")]
    private static Value WindowsTimeZone(ReadOnlySpan<Value> a) => IoPrims.UserError("the Windows time zone database is only available on Windows");
}
