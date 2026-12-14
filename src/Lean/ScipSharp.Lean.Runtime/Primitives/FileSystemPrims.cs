using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ScipSharp.Lean.Runtime.Primitives;

/// <summary>Files and directories (<c>IO.FS</c>, <c>System.FilePath</c>), the working directory, and other process facts.</summary>
internal static class FileSystemPrims
{
    private static string P(Value v) => v.As<StringObject>().ToString();

    private static Value Str(string s) => Value.Of(StringObject.From(s));

    private static Value Ok(Value v) => IoPrims.Ok(v);

    private static Value Unit() => IoPrims.Ok(Value.Unit);

    private static bool IsIoFailure(Exception e) => e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;

    private static Value Guard(string path, Func<Value> action)
    {
        try
        {
            return action();
        }
        catch (Exception e) when (IsIoFailure(e))
        {
            return IoPrims.IoError(e, path);
        }
    }

    private static FileNotFoundException NotFound(string path) => new($"no such file or directory: {path}", path);

    [LeanExtern("lean_io_create_dir")]
    private static Value CreateDir(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        return Guard(p, () =>
        {
            if (Directory.Exists(p) || File.Exists(p))
            {
                throw new IOException($"already exists: {p}", 183);
            }
            Directory.CreateDirectory(p);
            return Unit();
        });
    }

    [LeanExtern("lean_io_remove_dir")]
    private static Value RemoveDir(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        return Guard(p, () =>
        {
            if (!Directory.Exists(p))
            {
                throw NotFound(p);
            }
            Directory.Delete(p, recursive: false);
            return Unit();
        });
    }

    [LeanExtern("lean_io_remove_file")]
    private static Value RemoveFile(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        return Guard(p, () =>
        {
            if (!File.Exists(p) && new FileInfo(p).LinkTarget is null)
            {
                throw NotFound(p);
            }
            File.Delete(p);
            return Unit();
        });
    }

    /// <summary><c>IO.FS.rename</c>: like POSIX <c>rename</c>, an existing target file is replaced.</summary>
    [LeanExtern("lean_io_rename")]
    private static Value Rename(ReadOnlySpan<Value> a)
    {
        string from = P(a[0]), to = P(a[1]);
        return Guard(from, () =>
        {
            if (Directory.Exists(from))
            {
                Directory.Move(from, to);
            }
            else if (File.Exists(from))
            {
                File.Move(from, to, overwrite: true);
            }
            else
            {
                throw NotFound(from);
            }
            return Unit();
        });
    }

    [LeanExtern("lean_io_hard_link")]
    private static Value HardLink(ReadOnlySpan<Value> a)
    {
        string from = P(a[0]), to = P(a[1]);
        return Guard(from, () =>
        {
            // .NET has no hard links; a copy is observably the same until either file is written.
            File.Copy(from, to);
            return Unit();
        });
    }

    [LeanExtern("lean_chmod")]
    private static Value Chmod(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        var mode = (UnixFileMode)(a[1].Bits & 0xFFF);
        return Guard(p, () =>
        {
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(p, mode);
            }
            return Unit();
        });
    }

    /// <summary><c>IO.FS.realPath</c>: absolute, with symbolic links resolved; the path must exist.</summary>
    [LeanExtern("lean_io_realpath")]
    private static Value RealPath(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        return Guard(p, () =>
        {
            string full = Path.GetFullPath(p);
            FileSystemInfo info = Directory.Exists(full) ? new DirectoryInfo(full) : new FileInfo(full);
            if (!info.Exists)
            {
                throw NotFound(p);
            }
            string resolved = info.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? full;
            return Ok(Str(Path.TrimEndingDirectorySeparator(resolved)));
        });
    }

    /// <summary><c>System.FilePath.readDir</c>: <c>Array IO.FS.DirEntry</c> (<c>root</c>, <c>fileName</c>), without <c>.</c> and <c>..</c>.</summary>
    [LeanExtern("lean_io_read_dir")]
    private static Value ReadDir(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        Value root = a[0];
        return Guard(p, () =>
        {
            if (!Directory.Exists(p))
            {
                throw File.Exists(p) ? new IOException($"not a directory: {p}") : new DirectoryNotFoundException($"no such directory: {p}");
            }
            var entries = new List<Value>();
            foreach (string e in Directory.EnumerateFileSystemEntries(p))
            {
                Rc.Inc(root);
                entries.Add(Value.Of(new CtorObject(0, [root, Str(Path.GetFileName(e))])));
            }
            return Ok(Value.Of(new ArrayObject(entries.ToArray(), entries.Count)));
        });
    }

    [LeanExtern("lean_io_metadata")]
    private static Value Metadata(ReadOnlySpan<Value> a) => MetadataOf(P(a[0]), followLinks: true);

    [LeanExtern("lean_io_symlink_metadata")]
    private static Value SymlinkMetadata(ReadOnlySpan<Value> a) => MetadataOf(P(a[0]), followLinks: false);

    /// <summary>
    /// <c>IO.FS.Metadata</c>: objects <c>accessed</c>, <c>modified</c> (<c>SystemTime</c>: <c>sec : Int</c> and a 4-byte
    /// <c>nsec</c>), then scalars by size: <c>byteSize</c>, <c>numLinks</c> (8 bytes each), <c>type</c> (1 byte:
    /// dir 0, file 1, symlink 2, other 3).
    /// </summary>
    private static Value MetadataOf(string p, bool followLinks)
    {
        return Guard(p, () =>
        {
            // one stat per path, and a missing path answered without throwing: the module search probes every
            // directory of the search path for every import, and most probes miss
            FileSystemInfo info = new FileInfo(p);
            if (!info.Exists)
            {
                var dir = new DirectoryInfo(p);
                if (dir.Exists)
                {
                    info = dir;
                }
                else if ((info.Attributes & FileAttributes.ReparsePoint) == 0 || info.LinkTarget is null)
                {
                    return IoPrims.IoError(NotFound(p), p); // nothing there (a dangling link still has metadata)
                }
            }
            bool link = (info.Attributes & FileAttributes.ReparsePoint) != 0 && info.LinkTarget is not null;
            byte type;
            if (!followLinks && link)
            {
                type = 2;
            }
            else
            {
                if (followLinks && link)
                {
                    info = info.ResolveLinkTarget(returnFinalTarget: true) ?? info;
                }
                type = info is DirectoryInfo ? (byte)0 : (byte)1;
            }
            long size = info is FileInfo fi && type == 1 ? fi.Length : 0;
            var scalars = new byte[17];
            BitConverter.TryWriteBytes(scalars.AsSpan(0), (ulong)size);
            BitConverter.TryWriteBytes(scalars.AsSpan(8), 1UL);
            scalars[16] = type;
            return Ok(Value.Of(new CtorObject(0, [SystemTime(info.LastAccessTimeUtc), SystemTime(info.LastWriteTimeUtc)], scalars)));
        });
    }

    private static Value SystemTime(DateTime utc)
    {
        long ticks = (utc - DateTime.UnixEpoch).Ticks;
        long sec = Math.DivRem(ticks, TimeSpan.TicksPerSecond, out long rem);
        if (rem < 0)
        {
            sec--;
            rem += TimeSpan.TicksPerSecond;
        }
        return Value.Of(new CtorObject(0, [IntPrims.Make(sec)], BitConverter.GetBytes((uint)(rem * 100))));
    }

    [LeanExtern("lean_io_current_dir")]
    [LeanExtern("lean_io_process_get_current_dir")]
    private static Value CurrentDir(ReadOnlySpan<Value> a) => Ok(Str(Environment.CurrentDirectory));

    [LeanExtern("lean_io_process_set_current_dir")]
    private static Value SetCurrentDir(ReadOnlySpan<Value> a)
    {
        string p = P(a[0]);
        return Guard(p, () =>
        {
            Environment.CurrentDirectory = p;
            return Unit();
        });
    }

    /// <summary><c>IO.appPath</c>: the Lean executable; the frontend finds its <c>lib/lean</c> from it, so it is the host's to say.</summary>
    [LeanExtern("lean_io_app_path")]
    private static Value AppPath(ReadOnlySpan<Value> a) => Ok(Str(Host.AppPath));

    [LeanExtern("lean_io_create_tempfile")]
    private static Value CreateTempFile(ReadOnlySpan<Value> a)
    {
        string path = Path.GetTempFileName();
        var f = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete, bufferSize: 0);
        Value handle = Value.Of(new ExternalObject(new IoPrims.HandleData(null, f)));
        return Ok(Value.Of(new CtorObject(0, [handle, Str(path)])));
    }

    [LeanExtern("lean_io_create_tempdir")]
    private static Value CreateTempDir(ReadOnlySpan<Value> a) => Ok(Str(Directory.CreateTempSubdirectory("lean").FullName));

    [LeanExtern("lean_io_get_random_bytes")]
    private static Value RandomBytes(ReadOnlySpan<Value> a)
    {
        byte[] b = RandomNumberGenerator.GetBytes((int)Math.Min(a[0].Bits, int.MaxValue));
        return Ok(Value.Of(new ByteArrayObject(b, b.Length)));
    }

    [LeanExtern("lean_io_process_get_pid")]
    private static Value Pid(ReadOnlySpan<Value> a) => Value.Box((uint)Environment.ProcessId);

    [LeanExtern("lean_system_platform_windows")]
    private static Value IsWindows(ReadOnlySpan<Value> a) => Value.Bool(OperatingSystem.IsWindows());

    [LeanExtern("lean_system_platform_osx")]
    private static Value IsOsx(ReadOnlySpan<Value> a) => Value.Bool(OperatingSystem.IsMacOS());

    [LeanExtern("lean_system_platform_linux")]
    private static Value IsLinux(ReadOnlySpan<Value> a) => Value.Bool(OperatingSystem.IsLinux());

    [LeanExtern("lean_system_platform_emscripten")]
    private static Value IsEmscripten(ReadOnlySpan<Value> a) => Value.Bool(OperatingSystem.IsBrowser());

    /// <summary><c>System.Platform.target</c>: an LLVM target triple, e.g. <c>x86_64-unknown-linux-gnu</c>.</summary>
    [LeanExtern("lean_system_platform_target")]
    private static Value Target(ReadOnlySpan<Value> a)
    {
        string arch = RuntimeInformation.OSArchitecture switch
        {
            Architecture.Arm64 => OperatingSystem.IsMacOS() ? "arm64" : "aarch64",
            Architecture.X86 => "i686",
            _ => "x86_64",
        };
        string os = OperatingSystem.IsWindows() ? "w64-windows-gnu" : OperatingSystem.IsMacOS() ? "apple-darwin" : "unknown-linux-gnu";
        return Str($"{arch}-{os}");
    }
}
