namespace ScipSharp.Lean.Kernel;

/// <summary>Raised when a declaration or expression fails to check. The message is meant to be read by a person.</summary>
public class KernelException : Exception
{
    /// <summary>When true, every kernel error records the managed stack at the point it was raised (for debugging the checker itself).</summary>
    public static bool CaptureStacks { get; set; } = System.Environment.GetEnvironmentVariable("LEAN_KERNEL_DEBUG_THROW") is not null;

    public string? RaisedAt { get; }

    public KernelException(string message) : base(message)
    {
        if (CaptureStacks)
        {
            RaisedAt = System.Environment.StackTrace;
        }
    }

    public KernelException(string message, Exception inner) : base(message, inner) { }

    public KernelException(string message, KernelError error) : this(message) => Error = error;

    /// <summary>
    /// What went wrong, structured as Lean's <c>Kernel.Exception</c> constructors are, for a caller that reports errors as
    /// Lean does (Lean prints them itself, pretty-printing the terms in the local context); null for the other errors.
    /// </summary>
    public KernelError? Error { get; }
}

/// <summary>The kinds of kernel error Lean's <c>Kernel.Exception</c> distinguishes (in its constructor order).</summary>
public enum KernelErrorKind
{
    UnknownConstant, AlreadyDeclared, DeclTypeMismatch, DeclHasMVars, DeclHasFVars, FunExpected, TypeExpected,
    LetTypeMismatch, ExprTypeMismatch, AppTypeMismatch, InvalidProj, ThmTypeIsNotProp,
}

/// <summary>
/// A structured kernel error: the declaration name where Lean's constructor has one, the terms in its field order
/// (<c>givenType</c>; <c>expr</c>; <c>givenType, expectedType</c>; <c>app, funType, argType</c>; <c>proj</c>; <c>type</c>), and the
/// local context they live in (its free variables are the checker's).
/// </summary>
public sealed record KernelError(KernelErrorKind Kind, Name? Name, Expr[] Exprs, LocalContext? Lctx = null);

/// <summary>The checker gave up on a construct it does not support, as opposed to finding it wrong.</summary>
public sealed class UnsupportedException : KernelException
{
    public UnsupportedException(string message) : base(message) { }
}

/// <summary>
/// Recursion ran out of stack. Reported like any other rejection, and like a deterministic timeout it is never
/// re-checked in the faithful mode: the reference algorithm would recurse just as deep and run out just the same.
/// </summary>
public sealed class RecursionLimitException : KernelException
{
    public RecursionLimitException()
        : base("expression too deep: ran out of stack while reducing or traversing a term "
             + "(--stack-mb raises the limit; a term this deep usually means reduction is running away)")
    {
    }
}

/// <summary>
/// The per-declaration unfolding limit (<see cref="TypeChecker.MaxUnfolds"/>) was exceeded. Reported like any other
/// rejection, but never re-checked in the faithful mode: the reference algorithm without failure caching would only
/// repeat the work.
/// </summary>
public sealed class DeterministicTimeoutException : KernelException
{
    public DeterministicTimeoutException(long limit)
        : base($"deterministic timeout: more than {limit} definition unfoldings while checking one declaration (TypeChecker.MaxUnfolds)")
    {
    }
}
