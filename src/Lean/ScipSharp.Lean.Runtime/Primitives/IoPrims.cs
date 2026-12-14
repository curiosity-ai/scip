using System.Text;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// IO basics. A fallible IO action returns <c>EStateM</c>-free results since Lean 4.33: <c>ok a</c> (tag 0) or
/// <c>error e</c> (tag 1), one field each (<c>lean_io_result_mk_ok</c>). Handles wrap .NET writers/readers.
/// </summary>
internal static class IoPrims
{
    /// <summary>A handle: a std stream (following <see cref="Host"/>'s writers) or a file.</summary>
    internal sealed class HandleData(string? std, Stream? file) : IDisposable
    {
        public void Dispose()
        {
            ReleaseLock(this); // closing a handle releases its lock, as for flock
            File?.Dispose();
        }

        public string? Std { get; } = std;

        public Stream? File { get; set; } = file; // a file, or a pipe to a child process

        /// <summary>The lock this handle holds: null none, true exclusive, false shared.</summary>
        public bool? Lock { get; set; }
    }

    internal static Value Ok(Value v) => Value.Of(new CtorObject(0, [v]));

    internal static Value Error(Value ioError) => Value.Of(new CtorObject(1, [ioError]));

    /// <summary><c>IO.Error.userError msg</c>: constructor 18 of <c>IO.Error</c> in Lean 4.36 (Init/System/IOError.lean).</summary>
    internal static Value UserError(string msg) => Error(Value.Of(new CtorObject(18, [Value.Of(StringObject.From(msg))])));

    /// <summary>
    /// An <c>IO.Error</c> for a .NET exception, as <c>lean_decode_io_error</c> maps errno values. Constructors (4.36):
    /// alreadyExists 0 (filename? osCode details), otherError 1, noFileOrDirectory 11 (filename osCode details),
    /// invalidArgument 12, permissionDenied 13, inappropriateType 15; <c>osCode : UInt32</c> is a 4-byte scalar field.
    /// </summary>
    internal static Value IoError(Exception e, string? path)
    {
        static Value Str(string s) => Value.Of(StringObject.From(s));
        Value OptPath() => path is null ? Value.Box(0) : Value.Of(new CtorObject(1, [Str(path)]));
        static byte[] Code(uint c) => BitConverter.GetBytes(c);
        string details = e.Message;
        CtorObject err = e switch
        {
            FileNotFoundException or DirectoryNotFoundException => new CtorObject(11, [Str(path ?? ""), Str(details)], Code(2)),       // ENOENT
            UnauthorizedAccessException => new CtorObject(13, [OptPath(), Str(details)], Code(13)),                                     // EACCES
            IOException io when (io.HResult & 0xFFFF) is 80 or 183 || io.Message.Contains("exists", StringComparison.OrdinalIgnoreCase)
                => new CtorObject(0, [OptPath(), Str(details)], Code(17)),                                                               // EEXIST
            ArgumentException => new CtorObject(12, [OptPath(), Str(details)], Code(22)),                                                // EINVAL
            _ => new CtorObject(1, [Str(details)], Code(5)),                                                                             // EIO
        };
        return Error(Value.Of(err));
    }

    private static readonly Lazy<Value> s_stdout = new(() => Persistent(new HandleData("stdout", null)));
    private static readonly Lazy<Value> s_stderr = new(() => Persistent(new HandleData("stderr", null)));
    private static readonly Lazy<Value> s_stdin = new(() => Persistent(new HandleData("stdin", null)));

    private static Value Persistent(HandleData h) => Value.Of(new ExternalObject(h) { Rc = 0 });

    internal static HandleData H(Value v) => (HandleData)v.As<ExternalObject>().Payload;

    /// <summary>
    /// The process <c>IO.FS.Stream</c> for a std handle: a structure of closures, made (as the C runtime does with
    /// <c>lean_stream_of_handle</c>) by the Lean function <c>IO.FS.Stream.ofHandle</c>, once per program, persistent.
    /// </summary>
    private static Value ProcessStream(string key, Lazy<Value> handle)
    {
        lock (Host.State)
        {
            if (!Host.State.TryGetValue(key, out object? s))
            {
                Value v = Host.CallLean("IO.FS.Stream.ofHandle", handle.Value);
                Rc.MarkPersistent(v);
                Host.State[key] = s = v;
            }
            return (Value)s;
        }
    }

    /// <summary>
    /// Streams installed by <c>IO.setStdout</c> and friends. As in the C runtime (<c>MK_THREAD_LOCAL_GET</c> in io.cpp) they
    /// are per thread: each starts at the process stream, so tasks that swap their output (<c>withIsolatedStreams</c>) do not
    /// interfere.
    /// </summary>
    [ThreadStatic] private static Dictionary<string, Value>? t_streams;

    private static Value Stream(string key, Lazy<Value> handle) =>
        t_streams is { } d && d.TryGetValue(key, out Value v) ? v : ProcessStream(key, handle);

    /// <summary><c>lean_get_stdout</c> and friends: the current stream, owned.</summary>
    private static Value GetStream(string key, Lazy<Value> handle)
    {
        Value v = Stream(key, handle);
        Rc.Inc(v);
        return v;
    }

    /// <summary><c>IO.setStdout</c> and friends: install a new stream (owned) and return the old one (owned).</summary>
    private static Value SetStream(string key, Lazy<Value> handle, Value stream)
    {
        Value old = Stream(key, handle);
        (t_streams ??= [])[key] = stream;
        return old;
    }

    [LeanExtern("lean_get_stdout")] private static Value Stdout(ReadOnlySpan<Value> a) => GetStream("stdout", s_stdout);
    [LeanExtern("lean_get_stderr")] private static Value Stderr(ReadOnlySpan<Value> a) => GetStream("stderr", s_stderr);
    [LeanExtern("lean_get_stdin")] private static Value Stdin(ReadOnlySpan<Value> a) => GetStream("stdin", s_stdin);
    [LeanExtern("lean_get_set_stdout")] private static Value SetStdout(ReadOnlySpan<Value> a) => SetStream("stdout", s_stdout, a[0]);
    [LeanExtern("lean_get_set_stderr")] private static Value SetStderr(ReadOnlySpan<Value> a) => SetStream("stderr", s_stderr, a[0]);
    [LeanExtern("lean_get_set_stdin")] private static Value SetStdin(ReadOnlySpan<Value> a) => SetStream("stdin", s_stdin, a[0]);

    /// <summary>Std writers are looked up when written to, so tests can capture them.</summary>
    private static TextWriter? StdWriter(HandleData h) => h.Std switch
    {
        "stdout" => Host.Stdout,
        "stderr" => Host.Stderr,
        _ => null,
    };

    [LeanExtern("lean_io_prim_handle_put_str")]
    private static Value PutStr(ReadOnlySpan<Value> a)
    {
        HandleData h = H(a[0]);
        var s = a[1].As<StringObject>();
        try
        {
            if (h.File is { } f)
            {
                f.Write(s.Utf8, 0, s.ByteSize);
            }
            else if (StdWriter(h) is { } w)
            {
                w.Write(s.ToString());
            }
            else
            {
                return UserError("handle is not writable");
            }
            return Ok(Value.Unit);
        }
        catch (Exception e) when (e is IOException or NotSupportedException or ObjectDisposedException)
        {
            return IoError(e, null);
        }
    }

    /// <summary><c>IO.FS.Handle.write</c>: bytes; to a std writer they are decoded as UTF-8.</summary>
    [LeanExtern("lean_io_prim_handle_write")]
    private static Value Write(ReadOnlySpan<Value> a)
    {
        HandleData h = H(a[0]);
        var b = a[1].As<ByteArrayObject>();
        try
        {
            if (h.File is { } f)
            {
                f.Write(b.Data, 0, b.Size);
            }
            else if (StdWriter(h) is { } w)
            {
                w.Write(Encoding.UTF8.GetString(b.Data, 0, b.Size));
            }
            else
            {
                return UserError("handle is not writable");
            }
            return Ok(Value.Unit);
        }
        catch (Exception e) when (e is IOException or NotSupportedException or ObjectDisposedException)
        {
            return IoError(e, null);
        }
    }

    [LeanExtern("lean_io_prim_handle_flush")]
    private static Value Flush(ReadOnlySpan<Value> a)
    {
        HandleData h = H(a[0]);
        h.File?.Flush();
        StdWriter(h)?.Flush();
        return Ok(Value.Unit);
    }

    /// <summary><c>IO.FS.Handle.getLine</c>: the next line including its <c>\n</c>; empty at end of file.</summary>
    [LeanExtern("lean_io_prim_handle_get_line")]
    private static Value GetLine(ReadOnlySpan<Value> a)
    {
        HandleData h = H(a[0]);
        if (h.File is { } f)
        {
            var bytes = new List<byte>();
            int c;
            while ((c = f.ReadByte()) >= 0)
            {
                bytes.Add((byte)c);
                if (c == '\n')
                {
                    break;
                }
            }
            return Ok(Value.Of(StringObject.From(Encoding.UTF8.GetString(bytes.ToArray()))));
        }
        string? line = h.Std == "stdin" ? Host.Stdin.ReadLine() : null;
        return Ok(Value.Of(StringObject.From(line is null ? "" : line + "\n")));
    }

    /// <summary><c>IO.FS.Handle.read h n</c>: up to <c>n</c> bytes; empty at end of file.</summary>
    [LeanExtern("lean_io_prim_handle_read")]
    private static Value Read(ReadOnlySpan<Value> a)
    {
        HandleData h = H(a[0]);
        int n = (int)Math.Min(a[1].Bits, 1 << 30);
        if (h.File is { } f)
        {
            var buf = new byte[n];
            int got = f.ReadAtLeast(buf, n, throwOnEndOfStream: false); // fread: n bytes unless the stream ends first
            return Ok(Value.Of(new ByteArrayObject(buf, got)));
        }
        if (h.Std == "stdin")
        {
            var chars = new char[n];
            int got = Host.Stdin.Read(chars, 0, n);
            byte[] bytes = Encoding.UTF8.GetBytes(chars, 0, got);
            return Ok(Value.Of(new ByteArrayObject(bytes, bytes.Length)));
        }
        return UserError("handle is not readable");
    }

    /// <summary><c>IO.FS.Handle.mk path mode</c>: modes read 0, write 1, writeNew 2, readWrite 3, append 4.</summary>
    [LeanExtern("lean_io_prim_handle_mk")]
    private static Value Mk(ReadOnlySpan<Value> a)
    {
        string path = a[0].As<StringObject>().ToString();
        try
        {
            // Writable streams are unbuffered: a handle is closed when its last reference goes, but a program that keeps
            // one (or a count that over-approximates) must still have its writes visible to a reader of the same file.
            const FileShare share = FileShare.ReadWrite | FileShare.Delete;
            FileStream f = a[1].Bits switch
            {
                0 => new FileStream(path, FileMode.Open, FileAccess.Read, share),
                1 => new FileStream(path, FileMode.Create, FileAccess.Write, share, bufferSize: 0),
                2 => new FileStream(path, FileMode.CreateNew, FileAccess.Write, share, bufferSize: 0),
                3 => new FileStream(path, FileMode.Open, FileAccess.ReadWrite, share, bufferSize: 0),
                _ => new FileStream(path, FileMode.Append, FileAccess.Write, share, bufferSize: 0),
            };
            return Ok(Value.Of(new ExternalObject(new HandleData(null, f))));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return IoError(e, path);
        }
    }

    [LeanExtern("lean_io_prim_handle_rewind")]
    private static Value Rewind(ReadOnlySpan<Value> a)
    {
        if (H(a[0]).File is { CanSeek: true } f)
        {
            f.Seek(0, SeekOrigin.Begin);
        }
        return Ok(Value.Unit);
    }

    [LeanExtern("lean_io_prim_handle_truncate")]
    private static Value Truncate(ReadOnlySpan<Value> a)
    {
        if (H(a[0]).File is { CanSeek: true } f)
        {
            f.SetLength(f.Position);
        }
        return Ok(Value.Unit);
    }

    // ---- advisory locks: flock semantics, which belong to the open handle (two handles on one file conflict even in
    // one process); kept in a table of this process's handles by path, released when a handle is unlocked or closed

    private static readonly Dictionary<string, List<HandleData>> s_locks = new(StringComparer.Ordinal);

    private static string? LockKey(HandleData h) => h.File is FileStream f ? Path.GetFullPath(f.Name) : null;

    /// <summary>Take (or convert) <paramref name="h"/>'s lock if no other handle's lock conflicts; whether it was taken.</summary>
    private static bool TryTake(HandleData h, bool exclusive)
    {
        if (LockKey(h) is not { } key)
        {
            return true;
        }
        lock (s_locks)
        {
            List<HandleData> holders = s_locks.TryGetValue(key, out var l) ? l : s_locks[key] = [];
            if (holders.Any(o => o != h && (exclusive || o.Lock == true)))
            {
                return false;
            }
            h.Lock = exclusive;
            if (!holders.Contains(h))
            {
                holders.Add(h);
            }
            return true;
        }
    }

    private static void ReleaseLock(HandleData h)
    {
        if (h.Lock is null || LockKey(h) is not { } key)
        {
            return;
        }
        lock (s_locks)
        {
            h.Lock = null;
            if (s_locks.TryGetValue(key, out var holders) && holders.Remove(h) && holders.Count == 0)
            {
                s_locks.Remove(key);
            }
        }
    }

    /// <summary><c>Handle.lock (exclusive := true)</c>: blocks in Lean; here no other thread of the program could release a conflicting lock in time, so a conflict is an error (EWOULDBLOCK) rather than a hang.</summary>
    [LeanExtern("lean_io_prim_handle_lock")]
    private static Value Lock(ReadOnlySpan<Value> a) =>
        TryTake(H(a[0]), a[1].AsBool) ? Ok(Value.Unit) : UserError("resource temporarily unavailable (the file is locked by another handle)");

    [LeanExtern("lean_io_prim_handle_try_lock")]
    private static Value TryLock(ReadOnlySpan<Value> a) => Ok(Value.Bool(TryTake(H(a[0]), a[1].AsBool)));

    [LeanExtern("lean_io_prim_handle_unlock")]
    private static Value Unlock(ReadOnlySpan<Value> a)
    {
        ReleaseLock(H(a[0]));
        return Ok(Value.Unit);
    }

    [LeanExtern("lean_io_prim_handle_is_tty")]
    private static Value IsTty(ReadOnlySpan<Value> a) => Ok(Value.Bool(false));

    [LeanExtern("lean_io_mono_ms_now")]
    private static Value MonoMs(ReadOnlySpan<Value> a) => Value.Nat(System.Diagnostics.Stopwatch.GetTimestamp() * 1000 / System.Diagnostics.Stopwatch.Frequency);

    [LeanExtern("lean_io_mono_nanos_now")]
    private static Value MonoNanos(ReadOnlySpan<Value> a) => Value.Nat(new System.Numerics.BigInteger(System.Diagnostics.Stopwatch.GetTimestamp()) * 1_000_000_000 / System.Diagnostics.Stopwatch.Frequency);

    /// <summary><c>IO.getEnv</c>: <c>Option String</c>.</summary>
    [LeanExtern("lean_io_getenv")]
    private static Value GetEnv(ReadOnlySpan<Value> a) =>
        Environment.GetEnvironmentVariable(a[0].As<StringObject>().ToString()) is { } v
            ? Value.Of(new CtorObject(1, [Value.Of(StringObject.From(v))]))
            : Value.Box(0);

    /// <summary>A Lean program exiting is reported to the host rather than ending the process.</summary>
    [LeanExtern("lean_io_exit")]
    private static Value Exit(ReadOnlySpan<Value> a) => throw new LeanExitException((byte)a[0].Bits);

    [LeanExtern("lean_io_initializing")]
    private static Value Initializing(ReadOnlySpan<Value> a) => Value.Bool(Host.Initializing);

    [LeanExtern("lean_dbg_trace")]
    private static Value DbgTrace(ReadOnlySpan<Value> a)
    {
        // as object.cpp does: through Lean's `lean_io_eprintln`, so the line goes to the thread's current stderr stream
        // (which `#eval` captures into a message), not straight to the process's
        Host.CallLean("_private.Init.System.IO.0.IO.eprintlnAux", a[0], Value.Unit);
        return Host.ApplyClosure(a[1], Value.Unit);
    }

    [LeanExtern("lean_dbg_trace_if_shared")]
    private static Value DbgTraceIfShared(ReadOnlySpan<Value> a)
    {
        Rc.Inc(a[1]);
        return a[1];
    }

    /// <summary><c>ptrAddrUnsafe</c>: a unique, stable address per object (see <see cref="LeanObject.Address"/>).</summary>
    [LeanExtern("lean_ptr_addr")]
    private static Value PtrAddr(ReadOnlySpan<Value> a) => Value.Box(a[^1].Obj is { } o ? o.Address : a[^1].Bits << 1 | 1); // a boxed scalar is odd, as lean_box makes it

    [LeanExtern("lean_runtime_mark_persistent")]
    private static Value MarkPersistent(ReadOnlySpan<Value> a)
    {
        Rc.MarkPersistent(a[^2]);
        return a[^2];
    }

    [LeanExtern("lean_runtime_mark_multi_threaded")]
    private static Value MarkMt(ReadOnlySpan<Value> a) => a[^2];
}

/// <summary>The Lean program called <c>IO.Process.exit</c>.</summary>
public sealed class LeanExitException(byte code) : Exception($"Lean program exited with code {code}")
{
    public byte Code { get; } = code;
}
