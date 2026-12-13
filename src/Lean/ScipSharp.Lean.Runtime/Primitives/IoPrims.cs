using System.Text;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// IO basics. A fallible IO action returns <c>EStateM</c>-free results since Lean 4.33: <c>ok a</c> (tag 0) or
/// <c>error e</c> (tag 1), one field each (<c>lean_io_result_mk_ok</c>). Handles wrap .NET writers/readers.
/// </summary>
internal static class IoPrims
{
    private sealed record HandleData(TextWriter? Writer, TextReader? Reader, bool IsTty);

    internal static Value Ok(Value v) => Value.Of(new CtorObject(0, [v]));

    /// <summary><c>IO.Error.userError msg</c> (constructor 7 of <c>IO.Error</c> in Lean 4.36: … <c>userError (msg : String)</c>).</summary>
    internal static Value UserError(string msg) => Value.Of(new CtorObject(1, [Value.Of(new CtorObject(7, [Value.Of(StringObject.From(msg))]))]));

    private static readonly Lazy<Value> s_stdout = new(() => Persistent(new HandleData(Host.Stdout, null, false)));
    private static readonly Lazy<Value> s_stderr = new(() => Persistent(new HandleData(Host.Stderr, null, false)));
    private static readonly Lazy<Value> s_stdin = new(() => Persistent(new HandleData(null, Host.Stdin, false)));

    private static Value Persistent(HandleData h) => Value.Of(new ExternalObject(h) { Rc = 0 });

    private static HandleData H(Value v) => (HandleData)v.As<ExternalObject>().Payload;

    /// <summary>
    /// The current <c>IO.FS.Stream</c> for a std handle: a structure of closures, made (as the C runtime does with
    /// <c>lean_stream_of_handle</c>) by the Lean function <c>IO.FS.Stream.ofHandle</c>, once per program, persistent.
    /// </summary>
    private static Value Stream(string key, Lazy<Value> handle)
    {
        if (!Host.State.TryGetValue(key, out object? s))
        {
            Value v = Host.CallLean("IO.FS.Stream.ofHandle", handle.Value);
            Rc.MarkPersistent(v);
            Host.State[key] = s = v;
        }
        return (Value)s;
    }

    /// <summary><c>IO.setStdout</c> and friends: install a new stream (owned) and return the old one (owned).</summary>
    private static Value SetStream(string key, Lazy<Value> handle, Value stream)
    {
        Value old = Stream(key, handle);
        Host.State[key] = stream;
        return old;
    }

    [LeanExtern("lean_get_stdout")] private static Value Stdout(ReadOnlySpan<Value> a) => Stream("stdout", s_stdout);
    [LeanExtern("lean_get_stderr")] private static Value Stderr(ReadOnlySpan<Value> a) => Stream("stderr", s_stderr);
    [LeanExtern("lean_get_stdin")] private static Value Stdin(ReadOnlySpan<Value> a) => Stream("stdin", s_stdin);
    [LeanExtern("lean_get_set_stdout")] private static Value SetStdout(ReadOnlySpan<Value> a) => SetStream("stdout", s_stdout, a[0]);
    [LeanExtern("lean_get_set_stderr")] private static Value SetStderr(ReadOnlySpan<Value> a) => SetStream("stderr", s_stderr, a[0]);
    [LeanExtern("lean_get_set_stdin")] private static Value SetStdin(ReadOnlySpan<Value> a) => SetStream("stdin", s_stdin, a[0]);

    /// <summary>Writes go to <see cref="Host.Stdout"/>/<see cref="Host.Stderr"/> as they are when written, so tests can capture them.</summary>
    private static TextWriter? WriterOf(Value h)
    {
        if (ReferenceEquals(h.Obj, s_stdout.Value.Obj))
        {
            return Host.Stdout;
        }
        if (ReferenceEquals(h.Obj, s_stderr.Value.Obj))
        {
            return Host.Stderr;
        }
        return H(h).Writer;
    }

    [LeanExtern("lean_io_prim_handle_put_str")]
    private static Value PutStr(ReadOnlySpan<Value> a)
    {
        TextWriter? w = WriterOf(a[0]);
        if (w is null)
        {
            return UserError("handle is not writable");
        }
        w.Write(a[1].As<StringObject>().ToString());
        return Ok(Value.Unit);
    }

    [LeanExtern("lean_io_prim_handle_flush")]
    private static Value Flush(ReadOnlySpan<Value> a)
    {
        WriterOf(a[0])?.Flush();
        return Ok(Value.Unit);
    }

    [LeanExtern("lean_io_prim_handle_get_line")]
    private static Value GetLine(ReadOnlySpan<Value> a)
    {
        TextReader? r = ReferenceEquals(a[0].Obj, s_stdin.Value.Obj) ? Host.Stdin : H(a[0]).Reader;
        string? line = r?.ReadLine();
        return Ok(Value.Of(StringObject.From(line is null ? "" : line + "\n")));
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
        Host.Stderr.WriteLine(a[0].As<StringObject>().ToString());
        return Host.ApplyClosure(a[1], Value.Unit);
    }

    [LeanExtern("lean_dbg_trace_if_shared")]
    private static Value DbgTraceIfShared(ReadOnlySpan<Value> a)
    {
        Rc.Inc(a[1]);
        return a[1];
    }

    /// <summary><c>ptrAddrUnsafe</c>: a stable identity per object (scalars: their bits).</summary>
    [LeanExtern("lean_ptr_addr")]
    private static Value PtrAddr(ReadOnlySpan<Value> a) => Value.Box(a[^1].Obj is { } o ? (ulong)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o) << 3 : a[^1].Bits);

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
