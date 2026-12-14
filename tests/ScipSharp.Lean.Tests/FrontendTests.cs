using ScipSharp.Lean.Interpreter;
using ScipSharp.Lean.Interpreter.IR;
using ScipSharp.Lean.Runtime;
using ScipSharp.Lean.Kernel.Olean;
using static ScipSharp.Lean.Tests.LeanToolchain;
using Name = ScipSharp.Lean.Kernel.Name;

namespace ScipSharp.Lean.Tests;

/// <summary>
/// Milestone M3: Lean's frontend set up on the interpreter: core's builtin initializers, <c>importModules</c> from
/// <c>.olean</c> files, and Lean's parser run on source text. One session is shared (initialization and importing
/// <c>Init</c> take about half a minute).
/// </summary>
[NotInParallel(Serial)]
public class FrontendTests
{
    internal static readonly Lazy<(LeanSession Session, Value Init, TimeSpan ImportTime)?> s_session = new(() =>
    {
        if (Lib is not { } lib)
        {
            return null;
        }
        return OnBigStack(() =>
        {
            LeanSession session = LeanSession.Start(Path.GetFullPath(Path.Combine(lib, "..", "..")));
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Value env = session.ImportModules("Init");
            return ((LeanSession, Value, TimeSpan)?)(session, env, sw.Elapsed);
        });
    });

    internal static (LeanSession Session, Value Init, TimeSpan ImportTime) Session()
    {
        RequireLib("4.36.0");
        return s_session.Value!.Value;
    }

    /// <summary>Every builtin initializer of core runs, in the order the native module initializers would.</summary>
    [Test]
    public async Task CoreInitializes()
    {
        InitReport init = Session().Session.Initialization;
        Console.WriteLine($"initialized {init.Modules} modules, {init.Initializers} initializers, in {init.Elapsed.TotalSeconds:F1} s ({init.Calls:N0} calls); import Init took {Session().ImportTime.TotalSeconds:F1} s");
        await Assert.That(init.Failures).IsEmpty();
        await Assert.That(init.Modules).IsEqualTo(2_419);
        await Assert.That(init.Initializers).IsEqualTo(5_173);
    }

    /// <summary>
    /// <c>importModules #[`Init]</c> builds an environment with exactly the distinct constants the kernel's reader reads from the same
    /// files (auxiliary lemmas such as <c>dite.congr_simp</c> are realized in several modules and stored once).
    /// </summary>
    [Test]
    public async Task ImportingInitYieldsTheKernelReadersConstants()
    {
        var (session, env, _) = Session();
        long count = OnBigStack(() => session.ConstantCount(env));
        var init = new ModuleInitializer(session.Interpreter);
        var kernel = new HashSet<Name>();
        foreach (Name m in init.ModuleOrder([Name.Of("Init")]))
        {
            using var module = new OleanModule(ModuleFiles.PathOf(session.Library.LibRoot, m, ".olean"), includePrivate: true);
            kernel.UnionWith(module.ConstantNames);
        }
        await Assert.That(count).IsEqualTo(kernel.Count);
        await Assert.That(count).IsGreaterThan(60_000);
    }

    /// <summary>A file parsed by Lean's own parser (with <c>Init</c>'s notations) prints back exactly, comments and all.</summary>
    [Test]
    public async Task AParsedModuleReprintsExactly()
    {
        var (session, env, _) = Session();
        const string src = "/-- A number. -/\ndef x : Nat := 1 + 2 -- comment\n\ntheorem foo (a : Nat) : a = a := by\n  rfl\n\n#check fun (y : Nat) => y * x\n";
        string? back = OnBigStack(() => session.Reprint(session.ParseModule(env, "test.lean", src)));
        await Assert.That(back).IsEqualTo(src);
    }

    [Test]
    [Arguments("term", "fun x => x + 1")]
    [Arguments("term", "∀ (n : Nat), n ≤ n * 2")]
    [Arguments("command", "instance : Inhabited Nat := ⟨0⟩")]
    public async Task ACategoryParses(string category, string input)
    {
        var (session, env, _) = Session();
        string? back = OnBigStack(() => session.Reprint(session.ParseCategory(env, category, input)));
        await Assert.That(back?.Trim()).IsEqualTo(input);
    }

    [Test]
    public async Task ASyntaxErrorIsReported()
    {
        var (session, env, _) = Session();
        string message = OnBigStack(() =>
        {
            try
            {
                session.ParseCategory(env, "term", "fun x =>");
                return "";
            }
            catch (LeanException e)
            {
                return e.Message;
            }
        });
        await Assert.That(message).IsEqualTo("<input>:1:8: unexpected end of input");
    }
}
