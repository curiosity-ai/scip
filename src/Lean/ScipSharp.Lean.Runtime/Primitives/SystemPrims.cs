using System.Diagnostics;
using System.Globalization;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>
/// The rest of the runtime surface: version and build constants, heartbeats, timing and profiling, mutexes and
/// condition variables (on the single-threaded scheduler), <c>ShareCommon</c>, object introspection, and the
/// <c>String.Slice</c>/<c>Substring</c>/<c>ByteSlice</c> primitives that were left.
/// </summary>
internal static class SystemPrims
{
    private static Value Str(string s) => Value.Of(StringObject.From(s));

    // ------------------------------------------------------------------ version and build constants

    [LeanExtern("lean_version_get_major")]
    private static Value Major(ReadOnlySpan<Value> a) => Value.Box((ulong)Host.LeanVersion.Major);

    [LeanExtern("lean_version_get_minor")]
    private static Value Minor(ReadOnlySpan<Value> a) => Value.Box((ulong)Host.LeanVersion.Minor);

    [LeanExtern("lean_version_get_patch")]
    private static Value Patch(ReadOnlySpan<Value> a) => Value.Box((ulong)Math.Max(Host.LeanVersion.Build, 0));

    [LeanExtern("lean_version_get_is_release")]
    private static Value IsRelease(ReadOnlySpan<Value> a) => Value.Bool(true);

    [LeanExtern("lean_version_get_special_desc")]
    private static Value SpecialDesc(ReadOnlySpan<Value> a) => Str("");

    [LeanExtern("lean_get_githash")]
    private static Value GitHash(ReadOnlySpan<Value> a) => Str("");

    [LeanExtern("lean_manual_get_root")]
    private static Value ManualRoot(ReadOnlySpan<Value> a) => Str(Environment.GetEnvironmentVariable("LEAN_MANUAL_ROOT") ?? "");

    /// <summary><c>LEAN_CLOSURE_MAX_ARGS</c>, <c>LeanMaxCtorTag</c>, <c>LEAN_MAX_CTOR_FIELDS</c>, <c>LEAN_MAX_CTOR_SCALARS_SIZE</c> (lean.h).</summary>
    [LeanExtern("lean_closure_max_args")]
    private static Value ClosureMaxArgs(ReadOnlySpan<Value> a) => Value.Box(16);

    [LeanExtern("lean_get_max_ctor_tag")]
    private static Value MaxCtorTag(ReadOnlySpan<Value> a) => Value.Box(243);

    /// <summary>4.36 calls it <c>lean_get_max_ctor_num_objs</c>; 4.35 <c>lean_get_max_ctor_fields</c>.</summary>
    [LeanExtern("lean_get_max_ctor_num_objs")]
    [LeanExtern("lean_get_max_ctor_fields")]
    private static Value MaxCtorObjs(ReadOnlySpan<Value> a) => Value.Box(256);

    [LeanExtern("lean_get_max_ctor_scalars_size")]
    private static Value MaxCtorScalars(ReadOnlySpan<Value> a) => Value.Box(1024);

    /// <summary>libuv/OpenSSL versions (<c>(major &lt;&lt; 16) | (minor &lt;&lt; 8) | patch</c>): neither library is linked, so 0.</summary>
    [LeanExtern("lean_libuv_version")]
    [LeanExtern("lean_openssl_version")]
    private static Value NoLibraryVersion(ReadOnlySpan<Value> a) => Value.Box(0);

    /// <summary>The C compiler and linker flags the <c>leanc</c> driver adds: there is no C toolchain behind this runtime.</summary>
    [LeanExtern("lean_get_linker_flags")]
    [LeanExtern("lean_get_internal_linker_flags")]
    [LeanExtern("lean_get_leanc_extra_flags")]
    [LeanExtern("lean_get_leanc_internal_flags")]
    private static Value NoFlags(ReadOnlySpan<Value> a) => Str("");

    /// <summary><c>IO.Process.forceExit</c>: reported to the host like <c>IO.Process.exit</c>.</summary>
    [LeanExtern("lean_io_force_exit")]
    private static Value ForceExit(ReadOnlySpan<Value> a) => throw new LeanExitException((byte)a[0].Bits);

    // ------------------------------------------------------------------ what the C++ shell reports about its build (Lean/Shell.lean)

    [LeanExtern("lean_internal_has_address_sanitizer")]
    [LeanExtern("lean_internal_is_debug")]
    [LeanExtern("lean_internal_is_stage0")]
    [LeanExtern("lean_internal_has_llvm_backend")]
    private static Value False(ReadOnlySpan<Value> a) => Value.Bool(false);

    /// <summary>Tasks run on the single-threaded scheduler.</summary>
    [LeanExtern("lean_internal_is_multi_thread")]
    private static Value IsMultiThread(ReadOnlySpan<Value> a) => Value.Bool(false);

    [LeanExtern("lean_internal_get_build_type")]
    private static Value BuildType(ReadOnlySpan<Value> a) => Str("Release");

    /// <summary><c>LEAN_DEFAULT_MAX_MEMORY</c>/<c>LEAN_DEFAULT_MAX_HEARTBEAT</c>: 0, no limit.</summary>
    [LeanExtern("lean_internal_get_default_max_memory")]
    [LeanExtern("lean_internal_get_default_max_heartbeat")]
    private static Value NoLimit(ReadOnlySpan<Value> a) => Value.Box(0);

    [LeanExtern("lean_internal_get_default_verbose")]
    private static Value DefaultVerbose(ReadOnlySpan<Value> a) => Value.Bool(true);

    /// <summary><c>LEAN_BELIEVER_TRUST_LEVEL</c> (lean/config.h).</summary>
    [LeanExtern("lean_internal_get_believer_trust_level")]
    private static Value BelieverTrustLevel(ReadOnlySpan<Value> a) => Value.Box(1024);

    /// <summary>The options the toolchain was built with (<c>stdlib_flags.h</c>): none.</summary>
    [LeanExtern("lean_internal_get_option_overrides")]
    private static Value OptionOverrides(ReadOnlySpan<Value> a) => Host.CallLean("Lean.Options.empty");

    [LeanExtern("lean_internal_get_hardware_concurrency")]
    private static Value HardwareConcurrency(ReadOnlySpan<Value> a) => Value.Box((ulong)Environment.ProcessorCount);

    [LeanExtern("lean_internal_set_max_memory")]
    [LeanExtern("lean_internal_set_max_heartbeat")]
    [LeanExtern("lean_internal_set_exit_on_panic")]
    [LeanExtern("lean_internal_set_thread_stack_size")]
    [LeanExtern("lean_internal_enable_debug")]
    private static Value IgnoredSetting(ReadOnlySpan<Value> a) => Value.Unit;

    // ------------------------------------------------------------------ heartbeats, timing, profiling

    [LeanExtern("lean_io_get_num_heartbeats")]
    private static Value GetHeartbeats(ReadOnlySpan<Value> a) => Value.Nat((ulong)Host.Heartbeats);

    [LeanExtern("lean_io_set_heartbeats")]
    private static Value SetHeartbeats(ReadOnlySpan<Value> a)
    {
        Host.Heartbeats = (long)(ulong)a[0].AsNat;
        return Value.Unit;
    }

    /// <summary><c>timeit msg act</c>: runs the action and prints <c>msg 12.3ms</c> (or seconds) to stderr.</summary>
    [LeanExtern("lean_io_timeit")]
    private static Value TimeIt(ReadOnlySpan<Value> a)
    {
        string msg = a[0].As<StringObject>().ToString();
        long start = Stopwatch.GetTimestamp();
        Value r = Host.ApplyClosure(a[1], Value.Unit);
        TimeSpan t = Stopwatch.GetElapsedTime(start);
        Host.Stderr.WriteLine(t.TotalSeconds < 1
            ? $"{msg} {t.TotalMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)}ms"
            : $"{msg} {t.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)}s");
        return r;
    }

    /// <summary><c>profileitIOUnsafe</c>'s primitive: profiling is not collected, the function just runs.</summary>
    [LeanExtern("lean_profileit")]
    private static Value ProfileIt(ReadOnlySpan<Value> a)
    {
        Rc.Dec(a[^1]); // decl name
        return Host.ApplyClosure(a[^2], Value.Unit);
    }

    [LeanExtern("lean_display_cumulative_profiling_times")]
    private static Value DisplayProfiling(ReadOnlySpan<Value> a) => Value.Unit;

    [LeanExtern("lean_dbg_sleep")]
    private static Value DbgSleep(ReadOnlySpan<Value> a)
    {
        Thread.Sleep((int)Math.Min(a[0].Bits, int.MaxValue));
        return Host.ApplyClosure(a[1], Value.Unit);
    }

    [LeanExtern("lean_dbg_stack_trace")]
    private static Value DbgStackTrace(ReadOnlySpan<Value> a)
    {
        Host.Stderr.WriteLine(Environment.StackTrace);
        return Host.ApplyClosure(a[0], Value.Unit);
    }

    // ------------------------------------------------------------------ mutexes and condition variables

    /// <summary>
    /// Mutexes on the single-threaded scheduler: nothing else can hold one, so locking a free mutex always succeeds and
    /// locking a held (non-recursive) one would block forever, which is reported instead.
    /// </summary>
    private sealed class MutexState(bool recursive)
    {
        public bool Recursive { get; } = recursive;

        public int Holds { get; set; }

        public int Readers { get; set; }
    }

    private static MutexState M(Value v) => (MutexState)v.As<ExternalObject>().Payload;

    [LeanExtern("lean_io_basemutex_new")]
    [LeanExtern("lean_io_basesharedmutex_new")]
    private static Value NewMutex(ReadOnlySpan<Value> a) => Value.Of(new ExternalObject(new MutexState(false)));

    [LeanExtern("lean_io_baserecmutex_new")]
    private static Value NewRecMutex(ReadOnlySpan<Value> a) => Value.Of(new ExternalObject(new MutexState(true)));

    [LeanExtern("lean_io_basemutex_lock")]
    [LeanExtern("lean_io_baserecmutex_lock")]
    [LeanExtern("lean_io_basesharedmutex_write")]
    private static Value Lock(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        if ((m.Holds > 0 && !m.Recursive) || m.Readers > 0)
        {
            throw new InvalidOperationException("deadlock: locking a mutex that is already held, with no other thread to release it");
        }
        m.Holds++;
        return Value.Unit;
    }

    [LeanExtern("lean_io_basemutex_try_lock")]
    [LeanExtern("lean_io_baserecmutex_try_lock")]
    [LeanExtern("lean_io_basesharedmutex_try_write")]
    private static Value TryLock(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        if ((m.Holds > 0 && !m.Recursive) || m.Readers > 0)
        {
            return Value.Bool(false);
        }
        m.Holds++;
        return Value.Bool(true);
    }

    [LeanExtern("lean_io_basemutex_unlock")]
    [LeanExtern("lean_io_baserecmutex_unlock")]
    [LeanExtern("lean_io_basesharedmutex_unlock_write")]
    private static Value Unlock(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        m.Holds = Math.Max(0, m.Holds - 1);
        return Value.Unit;
    }

    [LeanExtern("lean_io_basesharedmutex_read")]
    private static Value Read(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        if (m.Holds > 0)
        {
            throw new InvalidOperationException("deadlock: read-locking a shared mutex that is write-locked, with no other thread to release it");
        }
        m.Readers++;
        return Value.Unit;
    }

    [LeanExtern("lean_io_basesharedmutex_try_read")]
    private static Value TryRead(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        if (m.Holds > 0)
        {
            return Value.Bool(false);
        }
        m.Readers++;
        return Value.Bool(true);
    }

    [LeanExtern("lean_io_basesharedmutex_unlock_read")]
    private static Value UnlockRead(ReadOnlySpan<Value> a)
    {
        MutexState m = M(a[0]);
        m.Readers = Math.Max(0, m.Readers - 1);
        return Value.Unit;
    }

    [LeanExtern("lean_io_condvar_new")]
    private static Value NewCondvar(ReadOnlySpan<Value> a) => Value.Of(new ExternalObject(new object()));

    [LeanExtern("lean_io_condvar_notify_one")]
    [LeanExtern("lean_io_condvar_notify_all")]
    private static Value Notify(ReadOnlySpan<Value> a) => Value.Unit;

    /// <summary>Waiting on a condition variable with no other thread to signal it would never return.</summary>
    [LeanExtern("lean_io_condvar_wait")]
    private static Value Wait(ReadOnlySpan<Value> a) =>
        throw new InvalidOperationException("deadlock: waiting on a condition variable with no other thread to signal it");

    // ------------------------------------------------------------------ ShareCommon (maximal sharing is an optimization; identity is correct)

    [LeanExtern("lean_sharecommon_eq")]
    private static Value ShareEq(ReadOnlySpan<Value> a) => Value.Bool(a[0].Obj is { } x ? ReferenceEquals(x, a[1].Obj) : a[1].IsScalar && a[0].Bits == a[1].Bits);

    [LeanExtern("lean_sharecommon_hash")]
    private static Value ShareHash(ReadOnlySpan<Value> a) =>
        Value.Box(a[0].Obj is { } o ? (ulong)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o) : a[0].Bits);

    [LeanExtern("lean_sharecommon_quick")]
    private static Value ShareQuick(ReadOnlySpan<Value> a)
    {
        Rc.Inc(a[^1]);
        return a[^1];
    }

    /// <summary><c>ShareCommon.State.shareCommon s a</c> = <c>(a, s)</c>.</summary>
    [LeanExtern("lean_state_sharecommon")]
    private static Value StateShareCommon(ReadOnlySpan<Value> a) => Value.Of(new CtorObject(0, [a[^1], a[^2]]));

    // ------------------------------------------------------------------ objects and Booleans

    [LeanExtern("lean_strict_and")]
    private static Value StrictAnd(ReadOnlySpan<Value> a) => Value.Bool(a[0].AsBool & a[1].AsBool);

    [LeanExtern("lean_strict_or")]
    private static Value StrictOr(ReadOnlySpan<Value> a) => Value.Bool(a[0].AsBool | a[1].AsBool);

    [LeanExtern("lean_is_scalar")]
    private static Value IsScalar(ReadOnlySpan<Value> a)
    {
        bool r = a[^1].IsScalar;
        Rc.Dec(a[^1]);
        return Value.Bool(r);
    }

    [LeanExtern("lean_is_exclusive_obj")]
    private static Value IsExclusive(ReadOnlySpan<Value> a) => Value.Bool(Rc.IsExclusive(a[^1]));

    /// <summary><c>getObjTagNat</c>: a scalar's value, a constructor's tag, otherwise the object kind (<c>lean_ptr_tag</c>).</summary>
    [LeanExtern("lean_obj_tag_nat")]
    private static Value ObjTag(ReadOnlySpan<Value> a) => Value.Box(a[^1].Obj switch
    {
        null => a[^1].Bits,
        CtorObject c => (ulong)c.Tag,
        var o => (ulong)o.ObjTag,
    });

    [LeanExtern("lean_runtime_hold")]
    private static Value Hold(ReadOnlySpan<Value> a) => Value.Unit;

    [LeanExtern("lean_runtime_forget")]
    private static Value Forget(ReadOnlySpan<Value> a) => Value.Unit;

    [LeanExtern("lean_sorry")]
    private static Value Sorry(ReadOnlySpan<Value> a) => throw new InvalidOperationException("executed 'sorry'");

    /// <summary><c>Void.mk</c>: makes the world token (<c>runST</c> uses it); the token is the scalar 0.</summary>
    [LeanExtern("lean_void_mk")]
    private static Value VoidMk(ReadOnlySpan<Value> a)
    {
        Rc.Dec(a[^1]);
        return Value.Box(0);
    }

    /// <summary><c>IO.Option.getOrBlock!</c>: the value of <c>some a</c>; <c>none</c> would block forever.</summary>
    [LeanExtern("lean_option_get_or_block")]
    private static Value OptionGetOrBlock(ReadOnlySpan<Value> a)
    {
        if (a[^1].Obj is CtorObject { Tag: 1 } some)
        {
            Value v = some.Objs[0];
            Rc.Inc(v);
            Rc.Dec(a[^1]);
            return v;
        }
        throw new InvalidOperationException("deadlock: blocking on a promise that nothing will resolve");
    }

    /// <summary><c>Int64.toInt</c> (the C symbol says "sint": the bits are signed).</summary>
    [LeanExtern("lean_int64_to_int_sint")]
    private static Value Int64ToInt(ReadOnlySpan<Value> a) => IntPrims.Make((long)a[0].Bits);

    // ------------------------------------------------------------------ slices

    /// <summary>A <c>String.Slice</c>: <c>[str, startInclusive, endExclusive]</c> (byte positions; the proof is erased).</summary>
    private static ReadOnlySpan<byte> SliceBytes(Value v)
    {
        var c = v.As<CtorObject>();
        var s = c.Objs[0].As<StringObject>();
        int start = (int)Math.Min(c.Objs[1].Bits, (ulong)s.ByteSize), end = (int)Math.Min(c.Objs[2].Bits, (ulong)s.ByteSize);
        return s.Utf8.AsSpan(start, Math.Max(0, end - start));
    }

    [LeanExtern("lean_slice_hash")]
    private static Value SliceHash(ReadOnlySpan<Value> a) => Value.Box(ScipSharp.Lean.Kernel.Export.LeanHash.Murmur64A(SliceBytes(a[0]), 11));

    [LeanExtern("lean_slice_dec_lt")]
    private static Value SliceLt(ReadOnlySpan<Value> a) => Value.Bool(SliceBytes(a[0]).SequenceCompareTo(SliceBytes(a[1])) < 0);

    /// <summary><c>ByteSlice</c> is its data structure <c>[byteArray, start, stop]</c> (the <c>Std.Slice</c> wrapper is unboxed).</summary>
    private static ReadOnlySpan<byte> ByteSliceBytes(Value v)
    {
        var c = v.As<CtorObject>();
        var b = c.Objs[0].As<ByteArrayObject>();
        int start = (int)Math.Min(c.Objs[1].Bits, (ulong)b.Size), stop = (int)Math.Min(c.Objs[2].Bits, (ulong)b.Size);
        return b.Data.AsSpan(start, Math.Max(0, stop - start));
    }

    [LeanExtern("lean_byteslice_beq")]
    private static Value ByteSliceEq(ReadOnlySpan<Value> a) => Value.Bool(ByteSliceBytes(a[0]).SequenceEqual(ByteSliceBytes(a[1])));

    /// <summary>
    /// <c>String.set s p c</c>: replace the character starting at byte <c>p</c>; unchanged when <c>p</c> is not the start
    /// of a character.
    /// </summary>
    [LeanExtern("lean_string_utf8_set")]
    private static Value Utf8Set(ReadOnlySpan<Value> a)
    {
        var s = a[0].As<StringObject>();
        if (!a[1].IsScalar || a[1].Bits >= (ulong)s.ByteSize || (s.Utf8[(int)a[1].Bits] & 0xC0) == 0x80)
        {
            return a[0];
        }
        int p = (int)a[1].Bits;
        System.Text.Rune.DecodeFromUtf8(s.Utf8.AsSpan(p, s.ByteSize - p), out _, out int oldLen);
        Span<byte> enc = stackalloc byte[4];
        int newLen = new System.Text.Rune((int)a[2].Bits).EncodeToUtf8(enc);
        var bytes = new byte[s.ByteSize - oldLen + newLen];
        s.Utf8.AsSpan(0, p).CopyTo(bytes);
        enc[..newLen].CopyTo(bytes.AsSpan(p));
        s.Utf8.AsSpan(p + oldLen, s.ByteSize - p - oldLen).CopyTo(bytes.AsSpan(p + newLen));
        Rc.Dec(a[0]);
        return Value.Of(new StringObject(bytes, bytes.Length, s.Length));
    }
}
