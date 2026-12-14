using System.Diagnostics;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using Name = ScipSharp.Tenet.Kernel.Name;

namespace ScipSharp.Lean.Interpreter;

/// <summary>A Lean program reported an error (an <c>IO.Error</c> or <c>Except</c> error), with Lean's own message.</summary>
public sealed class LeanException(string message) : Exception(message);

/// <summary>
/// Lean's frontend running on the interpreter, set up as the <c>lean</c> executable sets itself up: core's IR
/// (<c>Init</c>, <c>Std</c>, <c>Lean</c>) loaded, every builtin initializer run (<see cref="ModuleInitializer"/>), the
/// search path pointing at the toolchain's <c>lib/lean</c>, and initializer execution enabled for imports.
/// </summary>
public sealed class LeanSession : IDisposable
{
    private LeanSession(string sysroot, IrLibrary library, IrInterpreter interpreter, InitReport init)
    {
        Sysroot = sysroot;
        Library = library;
        Interpreter = interpreter;
        Initialization = init;
    }

    /// <summary>Environments already imported, by import list: importing is deterministic and environments are immutable.</summary>
    private readonly Dictionary<string, Value> _imports = new(StringComparer.Ordinal);

    /// <summary>Whether <c>importModules</c> results are reused within the session (default on).</summary>
    public bool CacheImports { get; set; } = true;

    /// <summary>
    /// Wrap <c>Lean.importModules</c> so the same imports are imported once per session, however they are reached
    /// (<c>runFrontend</c>, <c>processHeaderCore</c>, <see cref="ImportModules"/>): importing <c>Init</c> costs half a minute
    /// and gigabytes. Only plain imports are cached (no plugins, no import artifacts) and only successful ones.
    /// </summary>
    private void InstallImportCache()
    {
        Interpreter.Override(Name.Of("Lean", "importModules"), original => args =>
        {
            // [imports, opts, trustLevel, plugins, leakEnv, loadExts, level, arts, world]
            bool plain = args[3].As<ArrayObject>().Size == 0 && args[7].Obj is null;
            string key = string.Join(" ", args[0].As<ArrayObject>().Items.ToArray()
                    .Select(i => Marshal.ToName(i.As<CtorObject>().Objs[0]) + "/" + string.Join("", i.As<CtorObject>().Scalars.ToArray().Take(3)))) // importAll, isExported, isMeta
                + $" exts={args[5].Bits} level={args[6].Bits} trust={args[2].Bits}";
            if (CacheImports && plain && _imports.TryGetValue(key, out Value env))
            {
                return Value.Of(new CtorObject(0, [env]));
            }
            Value r = original(args);
            if (CacheImports && plain && r.Obj is CtorObject { Tag: 0 } ok)
            {
                Rc.MarkPersistent(ok.Objs[0]);
                _imports[key] = ok.Objs[0];
            }
            return r;
        });
    }

    /// <summary>The toolchain directory (the one with <c>bin</c> and <c>lib/lean</c>).</summary>
    public string Sysroot { get; }

    public IrLibrary Library { get; }

    public IrInterpreter Interpreter { get; }

    /// <summary>What initialization did (modules, initializers, failures, time).</summary>
    public InitReport Initialization { get; }

    /// <summary>
    /// Start a session over the toolchain at <paramref name="sysroot"/>. Call on a thread with a large stack (interpreted
    /// Lean recurses deeply). Throws if an initializer fails, as <c>lean_initialize</c> aborts. <paramref name="searchPath"/>
    /// lists more directories of <c>.olean</c> files (a Lake package's <c>.lake/build/lib/lean</c> and its dependencies'), as
    /// <c>LEAN_PATH</c> does for <c>lean</c>; their code (macros, elaborators, <c>initialize</c>) runs from the IR the
    /// <c>.olean</c> files carry.
    /// </summary>
    public static LeanSession Start(string sysroot, IEnumerable<string>? searchPath = null)
    {
        string lib = Path.Combine(sysroot, "lib", "lean");
        var library = new IrLibrary(lib, "Init", "Std", "Lean");
        try
        {
            var interpreter = new IrInterpreter(library);
            Host.AppPath = Path.Combine(sysroot, "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
            // every file imports Init: read it on the other cores while the initializers run
            ScipSharp.Lean.Runtime.Primitives.ImportPrefetch.Roots = [.. (searchPath ?? []).Select(Path.GetFullPath), lib];
            ScipSharp.Lean.Runtime.Primitives.ImportPrefetch.Prefetch("Init");
            var init = new ModuleInitializer(interpreter).Run([Name.Of("Init"), Name.Of("Std"), Name.Of("Lean")]);
            if (init.Failures.Count > 0)
            {
                throw new LeanException($"{init.Failures.Count} initializers failed, first: {init.Failures[0]}");
            }
            var session = new LeanSession(sysroot, library, interpreter, init);
            session.InstallImportCache();
            session.SetSearchPath(searchPath ?? []);
            return session;
        }
        catch
        {
            library.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Where imports are looked for: <paramref name="paths"/> (in order), then the toolchain's <c>lib/lean</c>
    /// (<c>Lean.initSearchPath</c>, as <c>lean</c> does with <c>LEAN_PATH</c>).
    /// </summary>
    public void SetSearchPath(IEnumerable<string> paths)
    {
        Interpreter.Activate();
        string[] full = [.. paths.Select(Path.GetFullPath)];
        ScipSharp.Lean.Runtime.Primitives.ImportPrefetch.Roots = [.. full, Path.Combine(Sysroot, "lib", "lean")];
        Value sp = Marshal.List(full.Select(p => Marshal.Str(p))); // SearchPath = List FilePath (FilePath is its String)
        Io(Interpreter.Call("Lean.initSearchPath", Marshal.Str(Sysroot), sp, Value.Unit));
    }

    /// <summary>The value of an IO result, or a <see cref="LeanException"/> with the error's <c>toString</c>.</summary>
    public Value Io(Value result)
    {
        Interpreter.Activate();
        var r = result.As<CtorObject>();
        if (r.Tag == 0)
        {
            return r.Objs[0];
        }
        Rc.Inc(r.Objs[0]);
        throw new LeanException(Marshal.ToStr(Interpreter.Call("IO.Error.toString", r.Objs[0])));
    }

    /// <summary>
    /// <c>Lean.importModules</c>: an <c>Environment</c> with <paramref name="modules"/> and their imports, environment
    /// extensions loaded (notations, attributes, …), all module data (<c>OLeanLevel.private</c>), as for a non-module file.
    /// </summary>
    public Value ImportModules(params string[] modules)
    {
        Interpreter.Activate();
        EnableInitializers();
        var imports = modules.Select(m => Value.Of(new CtorObject(0, [Marshal.Name(m)], [0, 1, 0, 0, 0, 0, 0, 0]))).ToArray(); // importAll false, isExported true, isMeta false
        return Io(Interpreter.Call("Lean.importModules",
            Value.Of(new ArrayObject(imports, imports.Length)),
            Interpreter.Call("Lean.Options.empty"),
            Value.Box(0),                                 // trust level
            Value.Of(new ArrayObject(0)),                 // plugins
            Value.Bool(false),                            // leakEnv
            Value.Bool(true),                             // loadExts
            Value.Box(2),                                 // OLeanLevel.private
            Interpreter.Call("Lean.mkNameMap", Value.Box(0)), // artifacts
            Value.Unit));
    }

    /// <summary>The number of constants in an environment (the size of both stages of its constant map).</summary>
    public long ConstantCount(Value env)
    {
        Interpreter.Activate();
        Rc.Inc(env);
        var map = Interpreter.Call("Lean.Environment.constants", env).As<CtorObject>(); // SMap: [map₁ : HashMap, map₂ : PHashMap] + stage₁
        long stage1 = (long)map.Objs[0].As<CtorObject>().Objs[0].AsNat;                 // Std.HashMap.Raw: [size, buckets]
        return stage1 + TrieSize(map.Objs[1]);
    }

    /// <summary>
    /// Entries of a <c>PersistentHashMap</c> (a structure with one field, <c>root : Node</c>, so the node itself):
    /// <c>Node.entries (Array Entry)</c> is constructor 0, <c>Node.collision keys vals _</c> 1; <c>Entry.entry k v</c> 0,
    /// <c>Entry.ref node</c> 1, <c>Entry.null</c> the scalar 2.
    /// </summary>
    private static long TrieSize(Value root)
    {
        long n = 0;
        var todo = new Stack<Value>();
        todo.Push(root);
        while (todo.Count > 0)
        {
            var node = todo.Pop().As<CtorObject>();
            if (node.Tag == 1)
            {
                n += node.Objs[0].As<ArrayObject>().Size;
                continue;
            }
            foreach (Value e in node.Objs[0].As<ArrayObject>().Items)
            {
                if (e.Obj is CtorObject { Tag: 0 })
                {
                    n++;
                }
                else if (e.Obj is CtorObject { Tag: 1 } r)
                {
                    todo.Push(r.Objs[0]);
                }
            }
        }
        return n;
    }

    /// <summary>Parse a whole file with <c>Lean.Parser.testParseModule</c> in <paramref name="env"/>; returns the module syntax.</summary>
    public Value ParseModule(Value env, string fileName, string contents)
    {
        Interpreter.Activate();
        Rc.Inc(env);
        return Io(Interpreter.Call("Lean.Parser.testParseModule", env, Marshal.Str(fileName), Marshal.Str(contents), Value.Unit));
    }

    /// <summary><c>Syntax.reprint</c>: the source text a syntax tree was parsed from, with its whitespace and comments.</summary>
    public string? Reprint(Value syntax)
    {
        Interpreter.Activate();
        Rc.Inc(syntax);
        Value r = Interpreter.Call("Lean.Syntax.reprint", syntax);
        return r.Obj is CtorObject { Tag: 1 } some ? Marshal.ToStr(some.Objs[0]) : null;
    }

    /// <summary>Parse <paramref name="input"/> in a syntax category (<c>term</c>, <c>command</c>, …) with <c>runParserCategory</c>.</summary>
    public Value ParseCategory(Value env, string category, string input)
    {
        Interpreter.Activate();
        Rc.Inc(env);
        var r = Interpreter.Call("Lean.Parser.runParserCategory", env, Marshal.Name(category), Marshal.Str(input), Marshal.Str("<input>")).As<CtorObject>();
        return r.Tag == 1 ? r.Objs[0] : throw new LeanException(Marshal.ToStr(r.Objs[0]));
    }

    /// <summary>
    /// Elaborate <paramref name="source"/> (commands only, no header) in <paramref name="env"/> with <c>Lean.Elab.process</c>:
    /// the resulting environment and the messages, each as <c>Message.toString</c> prints it (<c>file:line:col: severity: text</c>).
    /// </summary>
    public (Value Env, List<string> Messages) Elaborate(Value env, string source, string fileName = "<input>") =>
        Guarded(() => ElaborateCore(env, source, fileName));

    private (Value Env, List<string> Messages) ElaborateCore(Value env, string source, string fileName)
    {
        Interpreter.Activate();
        Rc.Inc(env);
        var some = Value.Of(new CtorObject(1, [Marshal.Str(fileName)]));
        var r = Io(Interpreter.Call("Lean.Elab.process", Marshal.Str(source), env, ElabOptions(), some, Value.Unit)).As<CtorObject>();
        Runtime.Primitives.TaskScheduler.Drain();
        return (r.Objs[0], Messages(r.Objs[1]));
    }

    /// <summary>
    /// Run one elaboration; if it fails, the tasks it left behind are abandoned (<c>TaskScheduler.Reset</c>), so the
    /// session can go on with the next file as a fresh <c>lean</c> process would.
    /// </summary>
    private static T Guarded<T>(Func<T> run)
    {
        try
        {
            return run();
        }
        catch
        {
            Runtime.Primitives.TaskScheduler.Reset();
            throw;
        }
    }

    /// <summary>
    /// <c>enableInitializersExecution</c>, needed before every import: <c>withImporting</c> turns it off again afterwards
    /// (a <c>lean</c> process imports once; a session imports for every file).
    /// </summary>
    private void EnableInitializers() => Interpreter.Call("Lean.enableInitializersExecution", Value.Unit);

    /// <summary>
    /// Run a file through <c>Lean.Elab.runFrontend</c>, as <c>lean file.lean</c> does (command-line snapshots, asynchronous
    /// elaboration, the shell's trust level and main module name), and return what it prints: the messages, in the order
    /// and format <c>lean</c> prints them. The working directory is taken as the file's directory, as for <c>lean</c>.
    /// </summary>
    public (string Output, Value? Env) RunFrontend(string source, string fileName) =>
        Guarded(() => RunFrontendCore(source, fileName));

    private (string Output, Value? Env) RunFrontendCore(string source, string fileName)
    {
        Interpreter.Activate();
        EnableInitializers();
        Value fname = Marshal.Str(fileName);
        Value mainModule;
        Rc.Inc(fname);
        Value modName = Interpreter.Call("Lean.moduleNameOfFileName", fname, Value.Box(0), Value.Unit);
        mainModule = modName.Obj is CtorObject { Tag: 0 } ok ? ok.Objs[0] : Marshal.Name("_stdin");
        var output = new StringWriter();
        TextWriter saved = Host.Stdout;
        Host.Stdout = output;
        Value result;
        try
        {
            Rc.Inc(fname);
            Value opts = Interpreter.Call("Lean.Options.setBool", Interpreter.Call("Lean.Options.empty"), Marshal.Name("Elab.async"), Value.Bool(Async));
            result = Interpreter.Call("Lean.Elab.runFrontend", Marshal.Str(source), opts, fname, mainModule,
                Value.Box(1025),                               // trust level: the shell's default (LEAN_BELIEVER_TRUST_LEVEL + 1)
                Value.Box(0), Value.Box(0),                    // no .olean / .ilean output
                Value.Bool(false),                             // json output
                Value.Of(new ArrayObject(0)), Value.Of(new ArrayObject(0)), // errorOnKinds, plugins
                Value.Bool(false),                             // printStats
                Value.Box(0), Value.Box(0), Value.Box(0), Value.Box(0), // setup?, incremental snapshot files
                Value.Unit);
            Runtime.Primitives.TaskScheduler.Drain();
        }
        finally
        {
            Host.Stdout = saved;
        }
        Value? env = result.Obj is CtorObject { Tag: 0 } r && r.Objs[0].Obj is CtorObject { Tag: 1 } some ? some.Objs[0] : null;
        if (result.Obj is CtorObject { Tag: 1 })
        {
            Io(result); // throws with the error
        }
        return (output.ToString(), env);
    }

    /// <summary>Each message of a <c>MessageLog</c> as <c>Message.toString</c> prints it.</summary>
    public List<string> Messages(Value log)
    {
        Rc.Inc(log);
        var messages = new List<string>();
        foreach (Value m in Marshal.FromList(Interpreter.Call("Lean.MessageLog.toList", log)))
        {
            Rc.Inc(m);
            messages.Add(Marshal.ToStr(Interpreter.Call("Lean.Message.toString", m, Value.Bool(false), Value.Unit))); // a BaseIO: the string itself
        }
        return messages;
    }

    /// <summary>
    /// Elaborate a whole file as <c>lean</c> does: its header (<c>import</c>s; <c>Init</c> unless <c>prelude</c>) is parsed and
    /// imported with <c>processHeaderCore</c>, then every command is elaborated with <c>IO.processCommands</c>. Returns the
    /// final environment and all messages (header errors included).
    /// </summary>
    public (Value Env, List<string> Messages) ElaborateFile(string source, string fileName = "<input>") =>
        Guarded(() => ElaborateFileCore(source, fileName));

    private (Value Env, List<string> Messages) ElaborateFileCore(string source, string fileName)
    {
        Interpreter.Activate();
        Value input = Marshal.Str(source);
        Value inputCtx = Interpreter.Call("Lean.Parser.mkInputContext", input, Marshal.Str(fileName), Value.Bool(true),
            Value.Nat(input.As<StringObject>().ByteSize), Value.Unit);
        Rc.Inc(inputCtx);
        var parsed = Io(Interpreter.Call("Lean.Parser.parseHeader", inputCtx, Value.Unit)).As<CtorObject>(); // (header, parserState, messages)
        Value header = parsed.Objs[0];
        var rest = parsed.Objs[1].As<CtorObject>();
        Value parserState = rest.Objs[0], headerMessages = rest.Objs[1];
        Rc.Inc(header);
        Value startPos = Interpreter.Call("Lean.Elab.HeaderSyntax.startPos", header);
        Rc.Inc(header);
        Value imports = Interpreter.Call("Lean.Elab.HeaderSyntax.imports", header, Value.Bool(true));
        bool isModule = Interpreter.Call("Lean.Elab.HeaderSyntax.isModule", header).AsBool;
        Value opts = ElabOptions();
        Rc.Inc(opts);
        Rc.Inc(inputCtx);
        EnableInitializers();
        var envAndLog = Io(Interpreter.Call("Lean.Elab.processHeaderCore", startPos, imports, Value.Bool(isModule), opts, headerMessages, inputCtx,
            Value.Box(0), Value.Of(new ArrayObject(0)), Value.Bool(false), Value.Box(0), Value.Box(0), Interpreter.Call("Lean.mkNameMap", Value.Box(0)),
            Value.Box(0), Value.Box(0), Value.Unit)).As<CtorObject>();
        Value env = envAndLog.Objs[0], log = envAndLog.Objs[1];
        Rc.Inc(opts);
        Value cmdState = Interpreter.Call("Lean.Elab.Command.mkState", env, log, opts);
        var state = Io(Interpreter.Call("Lean.Elab.IO.processCommands", inputCtx, parserState, cmdState, Value.Unit)).As<CtorObject>();
        Runtime.Primitives.TaskScheduler.Drain();
        var commandState = state.Objs[0].As<CtorObject>(); // Command.State: [env, messages, …]
        return (commandState.Objs[0], Messages(commandState.Objs[1]));
    }

    /// <summary>
    /// Whether elaboration runs proofs and other work as tasks (<c>Elab.async</c>, Lean's default, true). Tasks run on the
    /// deterministic cooperative scheduler (<see cref="Runtime.Primitives.TaskScheduler"/>); messages come out in the order
    /// <c>lean</c> reports them (the snapshot tree's), which differs from the synchronous order.
    /// </summary>
    public bool Async { get; set; } = true;

    /// <summary>The options elaboration runs with: Lean's defaults, with <c>Elab.async</c> as <see cref="Async"/> says.</summary>
    public Value ElabOptions()
    {
        Interpreter.Activate();
        Value opts = Interpreter.Call("Lean.Options.empty");
        return Async ? opts : Interpreter.Call("Lean.Options.setBool", opts, Marshal.Name("Elab.async"), Value.Bool(false));
    }

    public void Dispose() => Library.Dispose();
}
