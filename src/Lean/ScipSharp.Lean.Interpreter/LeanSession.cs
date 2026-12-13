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

    /// <summary>The toolchain directory (the one with <c>bin</c> and <c>lib/lean</c>).</summary>
    public string Sysroot { get; }

    public IrLibrary Library { get; }

    public IrInterpreter Interpreter { get; }

    /// <summary>What initialization did (modules, initializers, failures, time).</summary>
    public InitReport Initialization { get; }

    /// <summary>
    /// Start a session over the toolchain at <paramref name="sysroot"/>. Call on a thread with a large stack (interpreted
    /// Lean recurses deeply). Throws if an initializer fails, as <c>lean_initialize</c> aborts.
    /// </summary>
    public static LeanSession Start(string sysroot)
    {
        string lib = Path.Combine(sysroot, "lib", "lean");
        var library = new IrLibrary(lib, "Init", "Std", "Lean");
        try
        {
            var interpreter = new IrInterpreter(library);
            Host.AppPath = Path.Combine(sysroot, "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
            var init = new ModuleInitializer(interpreter).Run([Name.Of("Init"), Name.Of("Std"), Name.Of("Lean")]);
            if (init.Failures.Count > 0)
            {
                throw new LeanException($"{init.Failures.Count} initializers failed, first: {init.Failures[0]}");
            }
            var session = new LeanSession(sysroot, library, interpreter, init);
            session.Io(interpreter.Call("Lean.initSearchPath", Marshal.Str(sysroot), Value.Box(0), Value.Unit));
            interpreter.Call("Lean.enableInitializersExecution", Value.Unit);
            return session;
        }
        catch
        {
            library.Dispose();
            throw;
        }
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
    public (Value Env, List<string> Messages) Elaborate(Value env, string source, string fileName = "<input>")
    {
        Interpreter.Activate();
        Rc.Inc(env);
        var some = Value.Of(new CtorObject(1, [Marshal.Str(fileName)]));
        var r = Io(Interpreter.Call("Lean.Elab.process", Marshal.Str(source), env, ElabOptions(), some, Value.Unit)).As<CtorObject>();
        Value newEnv = r.Objs[0];
        Rc.Inc(r.Objs[1]);
        var messages = new List<string>();
        foreach (Value m in Marshal.FromList(Interpreter.Call("Lean.MessageLog.toList", r.Objs[1])))
        {
            Rc.Inc(m);
            messages.Add(Marshal.ToStr(Interpreter.Call("Lean.Message.toString", m, Value.Bool(false), Value.Unit))); // a BaseIO: the string itself
        }
        return (newEnv, messages);
    }

    /// <summary>
    /// The options elaboration runs with: <c>Elab.async false</c>, since tasks run on a deterministic single-threaded
    /// scheduler, where waiting for a promise that later sequential code resolves would never return.
    /// </summary>
    public Value ElabOptions()
    {
        Interpreter.Activate();
        return Interpreter.Call("Lean.Options.setBool", Interpreter.Call("Lean.Options.empty"), Marshal.Name("Elab.async"), Value.Bool(false));
    }

    public void Dispose() => Library.Dispose();
}
