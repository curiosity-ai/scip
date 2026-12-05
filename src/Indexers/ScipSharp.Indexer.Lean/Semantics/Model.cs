using ScipSharp.Indexer.Lean.Syntax;

namespace ScipSharp.Indexer.Lean.Semantics;

internal enum DeclKind
{
    Def,
    Theorem,
    Lemma,
    Abbrev,
    Opaque,
    Axiom,
    Instance,
    Structure,
    Class,
    Inductive,
    Constructor,
    Field,
    Notation,
    Macro,
    Syntax,
    Alias,
}

/// <summary>A project declaration: its full Lean name and where it is written.</summary>
internal sealed class Decl
{
    public required string FullName { get; init; }

    public required DeclKind Kind { get; init; }

    public required LeanFile File { get; init; }

    /// <summary>Span of the name as written (UTF-16 offsets); an anonymous instance spans its <c>instance</c> keyword.</summary>
    public int NameStart { get; init; }

    public int NameEnd { get; init; }

    /// <summary>Offsets of the whole declaration (modifiers and doc comment included).</summary>
    public int EnclosingStart { get; init; }

    public int EnclosingEnd { get; set; }

    public bool Protected { get; init; }

    public bool Private { get; init; }

    public string Signature { get; set; } = "";

    public string? Doc { get; set; }

    public Decl? Parent { get; init; }

    /// <summary>Generated declarations (a structure's <c>mk</c>, <c>toParent</c>) have no definition occurrence of their own.</summary>
    public bool Implicit { get; init; }

    public string? Symbol { get; set; }

    public bool IsType => Kind is DeclKind.Structure or DeclKind.Class or DeclKind.Inductive;

    public bool IsNotation => Kind is DeclKind.Notation or DeclKind.Macro or DeclKind.Syntax;

    public override string ToString() => $"{Kind} {FullName}";
}

/// <summary>A Lake package: name, version and source directories.</summary>
internal sealed class LeanPackage
{
    public required string Root { get; init; }

    public required string Name { get; init; }

    public required string Version { get; init; }

    public required string Manager { get; init; }

    public List<string> SourceDirs { get; } = [];

    public bool AutoImplicit { get; init; } = true;
}

/// <summary>A <c>.lean</c> source file of the project.</summary>
internal sealed class LeanFile
{
    public required string AbsolutePath { get; init; }

    /// <summary>Project-relative, <c>/</c>-separated.</summary>
    public required string RelativePath { get; init; }

    public required string Text { get; init; }

    public required LeanPackage Package { get; init; }

    /// <summary>The module name (<c>Mathlib.Data.Nat.Basic</c>), relative to the deepest source directory holding the file.</summary>
    public required string Module { get; init; }

    public List<Token> Tokens { get; set; } = [];

    public List<Command> Commands { get; set; } = [];

    /// <summary>Declarations registered in pass 1, by the offset of their name (or keyword), found again in pass 2.</summary>
    public Dictionary<int, Decl> DeclAt { get; } = [];

    /// <summary>Atoms declared by <c>local</c>/<c>scoped</c> notations of this file (lexed as tokens here only).</summary>
    public HashSet<string> LocalAtoms { get; } = new(StringComparer.Ordinal);

    private int[]? _lineStarts;

    public (int Line, int Column) Position(int offset)
    {
        _lineStarts ??= LineStarts(Text);
        var line = Array.BinarySearch(_lineStarts, offset);
        if (line < 0)
        {
            line = ~line - 1;
        }

        return (line, offset - _lineStarts[line]);
    }

    private static int[] LineStarts(string text)
    {
        var starts = new List<int> { 0 };
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n')
            {
                starts.Add(i + 1);
            }
        }

        return [.. starts];
    }
}

/// <summary>A top-level command: a token range starting at its doc comment / attributes / modifiers.</summary>
internal sealed class Command
{
    /// <summary>First token (doc comment, attribute, modifier or keyword).</summary>
    public required int Start { get; init; }

    /// <summary>One past the last token.</summary>
    public int End { get; set; }

    /// <summary>The command keyword (<c>def</c>, <c>namespace</c>, <c>#check</c>, ...), after doc comment and modifiers.</summary>
    public required int KeywordIndex { get; init; }

    public string Keyword { get; init; } = "";

    public Token? Doc { get; init; }

    public bool Private { get; init; }

    public bool Protected { get; init; }

    /// <summary><c>local</c> or <c>scoped</c> (notations, instances, attributes).</summary>
    public bool Local { get; init; }

    public bool Scoped { get; init; }

    public override string ToString() => $"{Keyword} [{Start}, {End})";
}

/// <summary>An <c>open</c> declaration in scope.</summary>
internal sealed record OpenDecl(string Namespace, HashSet<string>? Hiding, string? OpenedId, string? Target)
{
    public static OpenDecl Simple(string ns, HashSet<string>? hiding = null) => new(ns, hiding, null, null);

    public static OpenDecl Explicit(string openedId, string target) => new("", null, openedId, target);

    public bool IsExplicit => OpenedId is not null;
}

/// <summary>A local variable: a binder, a <c>variable</c>, a universe or an auto-bound implicit.</summary>
internal sealed class LocalVar(string name, string symbol)
{
    public string Name { get; } = name;

    public string Symbol { get; } = symbol;
}
