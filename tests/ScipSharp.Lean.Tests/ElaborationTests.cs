using ScipSharp.Lean.Interpreter;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Runtime.Compacted;
using ScipSharp.Lean.Runtime.Primitives;
using static ScipSharp.Lean.Tests.LeanToolchain;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// Milestone M4: the C++ term helpers ported to C#, ScipSharp.Lean.Kernel as the kernel, and Lean files elaborated by Lean's own frontend
/// on the interpreter, compared with what <c>lean</c> 4.36 prints.
/// </summary>
[NotInParallel(Serial)]
public class ElaborationTests
{
    private static (LeanSession Session, Value Init, TimeSpan ImportTime) Session() => FrontendTests.Session();

    private static IEnumerable<Value> CoreExpressions(string lib, params string[] modules)
    {
        foreach (string rel in modules)
        {
            var r = new CompactedRegion(Path.Combine(lib, rel + ".olean"), []);
            var md = r.Materialize(r.Root).As<CtorObject>(); // ModuleData: [imports, constNames, constants, …]
            foreach (Value ci in md.Objs[2].As<ArrayObject>().Items.ToArray())
            {
                var info = ci.As<CtorObject>();
                var val = info.Objs[0].As<CtorObject>();
                yield return val.Objs[0].As<CtorObject>().Objs[2]; // type
                if (info.Tag is 1 or 2 or 3)
                {
                    yield return val.Objs[1]; // value of definitions, theorems, opaques
                }
            }
        }
    }

    private static IEnumerable<Value> Nodes(IEnumerable<Value> roots)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var todo = new Stack<Value>(roots);
        while (todo.Count > 0)
        {
            Value v = todo.Pop();
            if (v.Obj is not CtorObject c || !seen.Add(c))
            {
                continue;
            }
            yield return v;
            foreach (Value k in Exprs.Children(v))
            {
                todo.Push(k);
            }
        }
    }

    private static Value Rebuild(Value v)
    {
        var c = v.As<CtorObject>();
        return c.Tag switch
        {
            ExprPrims.BVar => Exprs.BVar(c.Objs[0]),
            ExprPrims.Sort => Exprs.Sort(c.Objs[0]),
            ExprPrims.Const => Exprs.Const(c.Objs[0], c.Objs[1]),
            ExprPrims.App => Exprs.App(c.Objs[0], c.Objs[1]),
            ExprPrims.Lam => Exprs.Lam(c.Objs[0], c.Objs[1], c.Objs[2], c.Scalars![8]),
            ExprPrims.ForallE => Exprs.ForallE(c.Objs[0], c.Objs[1], c.Objs[2], c.Scalars![8]),
            ExprPrims.LetE => Exprs.LetE(c.Objs[0], c.Objs[1], c.Objs[2], c.Objs[3], c.Scalars![8] != 0),
            ExprPrims.Lit => Exprs.Lit(c.Objs[0]),
            ExprPrims.MData => Exprs.MData(c.Objs[0], c.Objs[1]),
            ExprPrims.Proj => Exprs.Proj(c.Objs[0], c.Objs[1], c.Objs[2]),
            _ => throw new InvalidOperationException("unexpected node " + c.Tag),
        };
    }

    /// <summary>Every expression node stored in these core modules has exactly the data <see cref="Exprs"/> computes for it.</summary>
    [Test]
    public async Task TheExprFactoryReproducesStoredData()
    {
        string lib = RequireLib("4.36.0");
        var (nodes, mismatched) = OnBigStack(() =>
        {
            int n = 0, bad = 0;
            foreach (Value v in Nodes(CoreExpressions(lib, "Init/Prelude", "Init/Core", "Lean/Expr")))
            {
                n++;
                bad += Exprs.Data(Rebuild(v)) == Exprs.Data(v) ? 0 : 1;
            }
            return (n, bad);
        });
        await Assert.That(nodes).IsGreaterThan(50_000);
        await Assert.That(mismatched).IsEqualTo(0);
    }

    /// <summary>Free variables, metavariables and level metavariables (absent from .olean files) against Lean's own constructors.</summary>
    [Test]
    public async Task TheExprFactoryMatchesLeansConstructors()
    {
        var (s, _, _) = Session();
        var pairs = OnBigStack(() =>
        {
            Value id = Marshal.Name("_uniq.42");
            var i = s.Interpreter;
            i.Activate();
            return new (ulong Ours, ulong Leans)[]
            {
                (Exprs.Data(Exprs.FVar(id)), Exprs.Data(i.Call("Lean.mkFVar", id))),
                (Exprs.Data(Exprs.MVar(id)), Exprs.Data(i.Call("Lean.mkMVar", id))),
                (Exprs.Data(Exprs.LevelMVar(id)), Exprs.Data(i.Call("Lean.mkLevelMVar", id))),
                (Exprs.Data(Exprs.App(Exprs.MVar(id), Exprs.BVar(3))), Exprs.Data(i.Call("Lean.mkApp", i.Call("Lean.mkMVar", id), i.Call("Lean.mkBVar", Value.Box(3))))),
            };
        });
        string[] kinds = ["fvar", "mvar", "level mvar", "app"];
        var wrong = pairs.Select((p, k) => p.Ours == p.Leans ? null : $"{kinds[k]}: {p.Ours:X} vs Lean's {p.Leans:X}").OfType<string>().ToList();
        await Assert.That(wrong).IsEmpty();
    }

    /// <summary>
    /// Opening every binder body of Init.Prelude whose only loose variable is the binder's own with a free variable, and
    /// abstracting it again, gives the body back (same term, same cached data).
    /// </summary>
    [Test]
    public async Task InstantiateThenAbstractIsTheIdentity()
    {
        string lib = RequireLib("4.36.0");
        var (checkedBodies, broken) = OnBigStack(() =>
        {
            Value x = Exprs.FVar(Marshal.Name("_test.x"));
            int n = 0, bad = 0;
            foreach (Value v in Nodes(CoreExpressions(lib, "Init/Prelude")))
            {
                if (Exprs.Kind(v) is not (ExprPrims.Lam or ExprPrims.ForallE))
                {
                    continue;
                }
                Value body = Exprs.Field(v, 2);
                if (Exprs.LooseBVarRange(body) > 1)
                {
                    continue; // instantiate lowers the outer binders' variables and abstract does not lift them back
                }
                Value opened = ExprHelpers.Instantiate(body, 1, _ => x);
                Value closed = ExprHelpers.Abstract(opened, 1, [x]);
                n++;
                bad += ExprPrims.ExprEqv(closed, body) && Exprs.Data(closed) == Exprs.Data(body) ? 0 : 1;
            }
            return (n, bad);
        });
        await Assert.That(checkedBodies).IsGreaterThan(4_000);
        await Assert.That(broken).IsEqualTo(0);
    }

    private static Value ConstantVal(string name, Value type) => Value.Of(new CtorObject(0, [Marshal.Name(name), Value.Box(0), type]));

    private static Value Theorem(string name, Value type, Value proof) =>
        Value.Of(new CtorObject(2, [Value.Of(new CtorObject(0, [ConstantVal(name, type), proof, Marshal.List([Marshal.Name(name)])]))]));

    private static Value Const(string name) => Exprs.Const(Marshal.Name(name), Value.Box(0));

    /// <summary>The kernel, behind <c>lean_add_decl</c>, accepts a theorem with a proof and rejects one without.</summary>
    [Test]
    public async Task TheKernelChecksDeclarations()
    {
        var (s, env, _) = Session();
        var (good, bad, found) = OnBigStack(() =>
        {
            var i = s.Interpreter;
            i.Activate();
            Rc.Inc(env);
            Value kenv = i.Call("Lean.Environment.toKernelEnv", env);
            Value ok = i.Kernel.AddDecl(kenv, Theorem("scipTest.ok", Const("True"), Const("True.intro")), check: true);
            Value rejected = i.Kernel.AddDecl(kenv, Theorem("scipTest.bad", Const("False"), Const("True.intro")), check: true);
            bool present = ok.Obj is CtorObject { Tag: 1 } r
                && i.Call("Lean.Kernel.Environment.find?", r.Objs[0], Marshal.Name("scipTest.ok")).Obj is CtorObject { Tag: 1 };
            return (ok.As<CtorObject>().Tag, rejected.As<CtorObject>().Tag, present);
        });
        await Assert.That(good).IsEqualTo(1); // Except.ok
        await Assert.That(bad).IsEqualTo(0);  // Except.error
        await Assert.That(found).IsTrue();
    }

    [Test]
    public async Task CommandsElaborate()
    {
        var (s, env, _) = Session();
        List<string> messages = OnBigStack(() => s.Elaborate(env, "def x := 1\n#eval x + 1\n#check x\ntheorem t : x = 1 := rfl\n#eval s!\"hello {x}\"\n").Messages);
        await Assert.That(string.Concat(messages)).IsEqualTo("2\nx : Nat\n\"hello 1\"\n");
    }

    /// <summary>
    /// A file through <c>runFrontend</c>, output compared with what <c>lean</c> 4.36 printed for it: inductive types and
    /// structures (with <c>casesOn</c>, recursors, <c>deriving</c>), structural and well-founded recursion, <c>decide</c>,
    /// <c>omega</c> and <c>simp</c>, classes and instances, <c>do</c> notation, user macros and notation, mutual inductives.
    /// </summary>
    [Test]
    public async Task AFileElaboratesAsLeanPrintsIt()
    {
        var (s, _, _) = Session();
        string output = OnBigStack(() => s.RunFrontend(Corpus.Basic, "basic.lean").Output);
        await Assert.That(output).IsEqualTo(Corpus.BasicExpected);
    }

    /// <summary>
    /// Small files whose output (from <c>lean</c> 4.36) once differed: macros and <c>#eval</c> of code the file itself
    /// compiles (looked up in the environment it was compiled in, also under asynchronous elaboration), and the kernel's
    /// <c>Nat</c> bitwise shortcuts under <c>decide</c>.
    /// </summary>
    [Test]
    [Arguments("syntax \"twice! \" term : term\nmacro_rules | `(twice! $x) => `($x + $x)\ndef test (n : Nat) := twice! n\n#eval test 21\n"
        + "macro \"thrice! \" x:term : term => `($x + $x + $x)\n#eval thrice! test 1\n", "42\n6\n")]
    [Arguments("example : Nat.land 1 (Nat.shiftRight 2 0) ≠ 1 := by decide\nexample : (12 &&& 10) = 8 := by decide\n"
        + "example : (5 ^^^ 3) ||| 1 = 7 := by decide\nexample : (1 <<< 70) >>> 69 = 2 := by decide\ntheorem bad : (12 &&& 10) = 9 := by decide\n",
        "t.lean:5:36: error: Tactic `decide` proved that the proposition\n  12 &&& 10 = 9\nis false\n")]
    public async Task SmallFilesElaborateAsLeanPrintsThem(string source, string expected)
    {
        var (s, _, _) = Session();
        string output = OnBigStack(() => s.RunFrontend(source, "t.lean").Output);
        await Assert.That(output).IsEqualTo(expected);
    }

    /// <summary>
    /// The C++ helpers Lean code calls on <c>Expr</c> (<c>import Lean.Expr</c>): <c>Expr.dbgToString</c> as library/print.cpp
    /// prints (binder names made fresh, arrows, universes, <c>have</c>), <c>Expr.eqv</c>/<c>Expr.lt</c> telling <c>let</c> from
    /// <c>have</c>, and <c>dbgTrace</c> going to the stream <c>#eval</c> captures. Expected output from <c>lean</c> 4.36.
    /// </summary>
    [Test]
    public async Task ExprHelpersPrintAndCompareAsLeansCpp()
    {
        const string source = """
            import Lean.Expr
            open Lean
            #eval (mkConst `List.map [Level.one, .param `u]).dbgToString
            #eval (Expr.forallE `x (.sort Level.zero) (.forallE `y (.bvar 0) (.app (.const `Nat.succ []) (.bvar 1)) .implicit) .default).dbgToString
            #eval (Expr.lam `a (.sort (.succ (.succ .zero))) (.lam `a (.const `Nat []) (.bvar 1) .instImplicit) .default).dbgToString
            #eval (Expr.forallE `x (.const `Nat []) (.const `Bool []) .default).dbgToString
            #eval (Expr.letE `x (.sort (.max (.param `u) (.succ (.param `v)))) (.lit (.natVal 3)) (.proj `Prod 0 (.bvar 0)) true).dbgToString
            #eval (Expr.mdata (KVMap.empty.insert `k (.ofNat 5)) (.lit (.strVal "a\"b"))).dbgToString
            #eval (Expr.mvar ⟨.num `_uniq 12⟩).dbgToString
            #eval (Expr.lam (.num `_x 1) (.sort (.imax (.param `u) (.max (.param `v) (.param `w)))) (.bvar 0) .strictImplicit).dbgToString
            #eval Expr.eqv (mkLet `n (.sort .zero) (.sort .zero) (.bvar 0)) (mkHave `n (.sort .zero) (.sort .zero) (.bvar 0))
            #eval Expr.lt (mkLet `n (.sort .zero) (.sort .zero) (.bvar 0)) (mkHave `n (.sort .zero) (.sort .zero) (.bvar 0))
            #eval dbgTrace "traced" fun _ => (1 : Nat)
            """;
        const string expected = """
            "List.map.{1, u}"
            "forall (x : Prop) {y : x}, Nat.succ x"
            "fun (a : Type.{1}) [a_1 : Nat] => a"
            "Nat -> Bool"
            "have x : Sort.{max u (succ v)} := 3; x.1"
            "[mdata k:5 \"a\\\"b\"]"
            "?_uniq.12"
            "fun {{_x.1 : Sort.{imax u (max v w)}}} => _x.1"
            false
            true
            traced
            1
            """;
        var (s, _, _) = Session();
        string output = OnBigStack(() => s.RunFrontend(source + "\n", "c.lean").Output);
        await Assert.That(output).IsEqualTo(expected + "\n");
    }

    /// <summary><c>Std.Net</c> address parsing and printing (libuv's <c>inet_pton</c>/<c>inet_ntop</c>); expected output from <c>lean</c> 4.36.</summary>
    [Test]
    public async Task NetworkAddressesParseAndPrintAsLibuv()
    {
        const string source = """
            import Std.Net.Addr
            open Std.Net
            #eval ["1.2.3.4", "255.255.255.255", "01.2.3.4", "1.2.3", "256.1.1.1", "1.2.3.4.5", ""].map (fun s => (IPv4Addr.ofString s).map toString)
            #eval ["::", "::1", "1::", "2001:db8::ff00:42:8329", "2001:0db8:0000:0000:0000:ff00:0042:8329", "::ffff:1.2.3.4", "::1.2.3.4", "1:0:0:2:0:0:0:3", "1:2:3:4:5:6:7:8", "fe80::1%eth0", "1:::2", ":1::2", "1:2:3:4:5:6:7:8:9", "::0:0:0:0:0:0:1"].map (fun s => (IPv6Addr.ofString s).map toString)
            """;
        const string expected = """
            [some "1.2.3.4", some "255.255.255.255", none, none, none, none, none]
            [some "::",
             some "::1",
             some "1::",
             some "2001:db8::ff00:42:8329",
             some "2001:db8::ff00:42:8329",
             some "::ffff:1.2.3.4",
             some "::1.2.3.4",
             some "1:0:0:2::3",
             some "1:2:3:4:5:6:7:8",
             some "fe80::1",
             none,
             none,
             none,
             some "::1"]
            """;
        var (s, _, _) = Session();
        string output = OnBigStack(() => s.RunFrontend(source + "\n", "d.lean").Output);
        await Assert.That(output).IsEqualTo(expected + "\n");
    }

    /// <summary>
    /// Child processes (<c>IO.Process.output</c>, a piped <c>cat</c> whose stdin closes when its handle is dropped, exit codes,
    /// environment) and the wall clock (<c>Std.Time</c>); expected output from <c>lean</c> 4.36. Needs a Unix shell.
    /// </summary>
    [Test]
    public async Task ProcessesAndClocksWork()
    {
        if (OperatingSystem.IsWindows())
        {
            Skip.Test("uses sh, cat and echo");
            return;
        }
        const string processes = """
            #eval do
              let out ← IO.Process.output { cmd := "echo", args := #["hello", "world"] }
              IO.println s!"{out.exitCode} {out.stdout.trimAscii.copy}"
            #eval do
              let child ← IO.Process.spawn { cmd := "cat", stdin := .piped, stdout := .piped }
              let (stdin, child) ← child.takeStdin
              stdin.putStr "piped text\n"
              stdin.flush
              let _ ← (pure () : IO Unit)
              let child := child
              -- dropping stdin closes it
              let out ← child.stdout.readToEnd
              let code ← child.wait
              IO.println s!"{code} {out.trimAscii.copy}"
            #eval do
              let out ← IO.Process.output { cmd := "sh", args := #["-c", "exit 3"] }
              IO.println out.exitCode
            #eval do
              let out ← IO.Process.output { cmd := "sh", args := #["-c", "echo $FOO"], env := #[("FOO", some "bar")] }
              IO.println out.stdout.trimAscii.copy
            """;
        const string clock = """
            import Std.Time
            #eval do
              let t ← Std.Time.Timestamp.now
              IO.println (decide (t.toSecondsSinceUnixEpoch.val > 1700000000))
            """;
        var (s, _, _) = Session();
        var (p, c) = OnBigStack(() => (s.RunFrontend(processes + "\n", "e.lean").Output, s.RunFrontend(clock + "\n", "f.lean").Output));
        await Assert.That(p).IsEqualTo("0 hello world\n0 piped text\n3\nbar\n");
        await Assert.That(c).IsEqualTo("true\n");
    }

    /// <summary>
    /// A file importing a user library (a Lake package's modules), found on the session's search path: its macro, its
    /// <c>@[macro]</c> handler and its <c>initialize</c> run from the IR in its <c>.olean</c>. The library is compiled with the
    /// toolchain's <c>lean</c> for the test (expected output from <c>lean</c> 4.36 too).
    /// </summary>
    [Test]
    public async Task UserLibrariesOnTheSearchPathRun()
    {
        string lib = RequireLib("4.36.0");
        string lean = Path.Combine(lib, "..", "..", "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
        string dir = Directory.CreateTempSubdirectory("scip-lean-userlib").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(dir, "src", "MyLib"));
            Directory.CreateDirectory(Path.Combine(dir, "build", "MyLib"));
            File.WriteAllText(Path.Combine(dir, "src", "MyLib", "Basic.lean"), """
            namespace MyLib
            def triple (n : Nat) : Nat := 3 * n
            macro "triple! " x:term : term => `(MyLib.triple $x)
            syntax (name := shout) "shout! " str : term
            end MyLib
            open Lean in
            @[macro MyLib.shout] def shoutImpl : Macro
              | `(shout! $s:str) => pure (Syntax.mkStrLit (s.getString.toUpper))
              | _ => Macro.throwUnsupported
            initialize myCounter : IO.Ref Nat ← IO.mkRef 41
            """ + "\n");
            File.WriteAllText(Path.Combine(dir, "src", "MyLib.lean"), "import MyLib.Basic\n");
            foreach (var (src, olean) in new[] { ("MyLib/Basic.lean", "MyLib/Basic.olean"), ("MyLib.lean", "MyLib.olean") })
            {
                var psi = new System.Diagnostics.ProcessStartInfo(lean, ["-R", ".", "-o", Path.Combine(dir, "build", olean), src])
                {
                    WorkingDirectory = Path.Combine(dir, "src"),
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                psi.Environment["LEAN_PATH"] = Path.Combine(dir, "build");
                using var p = System.Diagnostics.Process.Start(psi)!;
                p.WaitForExit();
                await Assert.That(p.ExitCode).IsEqualTo(0);
            }
            var (s, _, _) = Session();
            string output = OnBigStack(() =>
            {
                s.SetSearchPath([Path.Combine(dir, "build")]);
                try
                {
                    return s.RunFrontend("import MyLib\n#eval triple! 14\n#eval shout! \"hello\"\n#eval do return (← myCounter.get) + 1\nexample : MyLib.triple 2 = 6 := rfl\n", "use.lean").Output;
                }
                finally
                {
                    s.SetSearchPath([]);
                }
            });
            await Assert.That(output).IsEqualTo("42\n\"HELLO\"\n42\n");
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    /// <summary>A file that fails inside the runtime (a primitive that is not implemented) leaves the session usable.</summary>
    [Test]
    public async Task AFailedRunDoesNotBreakTheNextOne()
    {
        var (s, _, _) = Session();
        Exception? failure = null;
        string next = OnBigStack(() =>
        {
            try
            {
                s.RunFrontend("import Std.Internal.UV.TCP\n#eval (Std.Internal.UV.TCP.Socket.new : IO _) *> pure ()\n", "fails.lean");
            }
            catch (Exception e)
            {
                failure = e;
            }
            return s.RunFrontend("#eval 1 + 1\n", "next.lean").Output;
        });
        await Assert.That(failure).IsNotNull();
        await Assert.That(next).IsEqualTo("2\n");
    }

    /// <summary>
    /// The IR compiler (tier 1) with every function compiled on its first call: the corpus file elaborates exactly as
    /// <c>lean</c> printed it, as it does interpreted.
    /// </summary>
    [Test]
    public async Task CompiledCodeElaboratesAsLeanPrintsIt()
    {
        string lib = RequireLib("4.36.0");
        var (output, compiled) = OnBigStack(() =>
        {
            using var s = LeanSession.Start(Path.GetFullPath(Path.Combine(lib, "..", "..")));
            s.Interpreter.CompileThreshold = 1;
            string o = s.RunFrontend(Corpus.Basic, "basic.lean").Output;
            return (o, s.Interpreter.CompiledCount);
        });
        await Assert.That(compiled).IsGreaterThan(1_000);
        await Assert.That(output).IsEqualTo(Corpus.BasicExpected);
    }

    /// <summary>
    /// Opt-in differential test: every <c>.lean</c> file of <c>LEAN_DIFF_DIR</c> through <c>runFrontend</c> and through the
    /// toolchain's own <c>lean</c>, outputs compared (files whose <c>lean</c> output is not stable, such as timings, belong
    /// elsewhere).
    /// </summary>
    [Test]
    public async Task FilesElaborateAsLeanDoes()
    {
        string lib = RequireLib("4.36.0");
        if (Environment.GetEnvironmentVariable("LEAN_DIFF_DIR") is not { Length: > 0 } dir)
        {
            Skip.Test("set LEAN_DIFF_DIR to a directory of .lean files to compare with the toolchain's lean");
            return;
        }
        string lean = Path.Combine(lib, "..", "..", "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
        var (s, _, _) = Session();
        var differ = new List<string>();
        foreach (string file in Directory.EnumerateFiles(dir, "*.lean").Order())
        {
            var psi = new System.Diagnostics.ProcessStartInfo(lean, Path.GetFileName(file))
            {
                WorkingDirectory = dir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using var p = System.Diagnostics.Process.Start(psi)!;
            string expected = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();
            Environment.CurrentDirectory = dir;
            string ours = OnBigStack(() => s.RunFrontend(File.ReadAllText(file), Path.GetFileName(file)).Output);
            if (ours != expected)
            {
                differ.Add(Path.GetFileName(file));
            }
        }
        await Assert.That(differ).IsEmpty();
    }

    /// <summary>
    /// Opt-in differential test for a built project such as Mathlib: every <c>.lean</c> file of
    /// <c>LEAN_PROJECT_DIFF_DIR</c>, importing modules found on <c>LEAN_PROJECT_PATH</c> (directories separated as in
    /// <c>LEAN_PATH</c>), through <c>runFrontend</c> and through the toolchain's <c>lean</c>; <c>LEAN_SYSROOT</c> must be
    /// the toolchain the project was built with (Mathlib's cache: 4.35.0).
    /// </summary>
    [Test]
    public async Task ProjectFilesElaborateAsLeanDoes()
    {
        string lib = RequireLib();
        if (Environment.GetEnvironmentVariable("LEAN_PROJECT_DIFF_DIR") is not { Length: > 0 } dir
            || Environment.GetEnvironmentVariable("LEAN_PROJECT_PATH") is not { Length: > 0 } path)
        {
            Skip.Test("set LEAN_PROJECT_DIFF_DIR (.lean files) and LEAN_PROJECT_PATH (the project's build directories) to compare with lean");
            return;
        }
        string sysroot = Path.GetFullPath(Path.Combine(lib, "..", ".."));
        string lean = Path.Combine(sysroot, "bin", OperatingSystem.IsWindows() ? "lean.exe" : "lean");
        string[] searchPath = path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        var differ = OnBigStack(() =>
        {
            using var s = LeanSession.Start(sysroot, searchPath);
            var differ = new List<string>();
            foreach (string file in Directory.EnumerateFiles(dir, "*.lean").Order())
            {
                var psi = new System.Diagnostics.ProcessStartInfo(lean, Path.GetFileName(file))
                {
                    WorkingDirectory = dir,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                psi.Environment["LEAN_PATH"] = path;
                using var p = System.Diagnostics.Process.Start(psi)!;
                string expected = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                p.WaitForExit();
                Environment.CurrentDirectory = dir;
                if (s.RunFrontend(File.ReadAllText(file), Path.GetFileName(file)).Output != expected)
                {
                    differ.Add(Path.GetFileName(file));
                }
            }
            return differ;
        });
        await Assert.That(differ).IsEmpty();
    }
}

/// <summary>Lean sources used by the tests, with the output <c>lean</c> 4.36.0 printed for them.</summary>
internal static class Corpus
{
    public const string Basic = """
        inductive Color where
          | red | green | blue
          deriving Repr, DecidableEq

        def Color.next : Color → Color
          | .red => .green
          | .green => .blue
          | .blue => .red

        #eval Color.red.next.next

        structure Point where
          x : Nat
          y : Nat
          deriving Repr

        def Point.add (p q : Point) : Point := ⟨p.x + q.x, p.y + q.y⟩

        #eval (Point.add ⟨1, 2⟩ ⟨3, 4⟩)

        inductive Tree (α : Type) where
          | leaf : Tree α
          | node : Tree α → α → Tree α → Tree α

        def Tree.size {α} : Tree α → Nat
          | .leaf => 0
          | .node l _ r => l.size + 1 + r.size

        #eval (Tree.node .leaf 3 (.node .leaf 4 .leaf)).size

        def fib : Nat → Nat
          | 0 => 0
          | 1 => 1
          | n + 2 => fib n + fib (n + 1)

        #eval fib 20

        theorem fib_pos : fib 5 = 5 := by decide

        theorem add_comm' (a b : Nat) : a + b = b + a := by
          omega

        theorem two_mul' (n : Nat) : 2 * n = n + n := by
          simp [Nat.two_mul]

        class Shape (α : Type) where
          area : α → Nat

        instance : Shape Point where
          area p := p.x * p.y

        #eval Shape.area (Point.mk 3 5)

        def sumTo (n : Nat) : Nat := Id.run do
          let mut s := 0
          for i in [0:n+1] do
            s := s + i
          return s

        #eval sumTo 100

        macro "twice! " e:term : term => `($e + $e)
        #eval twice! 21

        notation:65 a " ⊕⊕ " b => a * 10 + b
        #eval 4 ⊕⊕ 2

        def ack : Nat → Nat → Nat
          | 0, n => n + 1
          | m + 1, 0 => ack m 1
          | m + 1, n + 1 => ack m (ack (m + 1) n)
        termination_by m n => (m, n)

        #eval ack 2 3

        example : ∀ n : Nat, n ≤ n * 2 := by
          intro n
          omega

        mutual
          inductive Even : Nat → Prop
            | zero : Even 0
            | succ : Odd n → Even (n + 1)
          inductive Odd : Nat → Prop
            | succ : Even n → Odd (n + 1)
        end

        #check @Even.casesOn
        #check @List.map
        #print axioms add_comm'

        """;

    public const string BasicExpected = """
        Color.blue
        { x := 4, y := 6 }
        2
        6765
        15
        5050
        42
        42
        9
        @Even.casesOn : ∀ {motive_1 : (a : Nat) → Even a → Prop} {a : Nat} (t : Even a),
          motive_1 0 Even.zero → (∀ {n : Nat} (a : Odd n), motive_1 (n + 1) ⋯) → motive_1 a t
        @List.map : {α : Type u_1} → {β : Type u_2} → (α → β) → List α → List β
        'add_comm'' depends on axioms: [propext, Quot.sound]

        """;
}
