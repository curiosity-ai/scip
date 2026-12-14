using ScipSharp.Lean.Runtime;

namespace ScipSharp.Lean.Interpreter.Compiler;

/// <summary>
/// The entry compiled code calls a function through (one per function and interpreter): <see cref="Direct"/> is a typed
/// delegate (<c>LeanFn<i>n</i></c>, arguments as parameters, no array). Until the function is compiled it is a thunk that
/// packs the arguments and calls the interpreter; once compiled it is the compiled body, so callers compiled earlier
/// pick it up without being recompiled.
/// </summary>
public sealed class FuncStub
{
    internal FuncStub(IrInterpreter interp, object target, int arity)
    {
        Interp = interp;
        Target = target;
        Arity = arity;
        Direct = global::ScipSharp.Lean.Interpreter.Compiler.Arity.Thunk(this, arity);
    }

    /// <summary>What a call does: a <c>LeanFn<i>n</i></c> delegate.</summary>
    public Delegate Direct;

    internal readonly IrInterpreter Interp;

    /// <summary>The callable the thunk interprets (redirected when the name is overridden).</summary>
    internal object Target;

    public int Arity { get; }

    /// <summary>The thunk's body: an ordinary call through the interpreter.</summary>
    public Value Interpret(Value[] args) => Interp.InvokeObject(Target, args);
}
