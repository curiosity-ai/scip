namespace ScipSharp.Indexer.Lean.Syntax;

using ScipSharp.Indexer.Lean.Semantics;

/// <summary>
/// Splits a token stream into top-level commands. Lean's parser ends a command where the next command parser succeeds;
/// without the dynamic grammar, a command starts at a line-initial command keyword (or a doc comment / attribute /
/// modifier chain leading to one). Keywords that also occur inside proofs (<c>open … in</c>, <c>set_option … in</c>)
/// start a command only when they are not indented relative to the command in progress.
/// </summary>
internal static class CommandSplitter
{
    /// <summary>Keywords that introduce a declaration (after the modifiers).</summary>
    public static readonly HashSet<string> DeclKeywords = new(StringComparer.Ordinal)
    {
        "def", "theorem", "lemma", "abbrev", "instance", "axiom", "example", "inductive", "coinductive", "structure", "opaque",
        "class", "irreducible_def",
    };

    private static readonly HashSet<string> StrongKeywords = new(StringComparer.Ordinal)
    {
        "namespace", "section", "end", "mutual", "variable", "universe", "import", "notation", "notation3", "infix", "infixl",
        "infixr", "prefix", "postfix", "macro", "macro_rules", "syntax", "elab", "elab_rules", "attribute", "export",
        "initialize", "builtin_initialize", "include", "omit", "alias", "add_decl_doc", "declare_syntax_cat",
        "binder_predicate", "run_cmd", "recall", "module", "prelude",
    };

    private static readonly HashSet<string> WeakKeywords = new(StringComparer.Ordinal) { "open", "set_option" };

    public static readonly HashSet<string> Modifiers = new(StringComparer.Ordinal)
    {
        "private", "protected", "public", "noncomputable", "partial", "unsafe", "nonrec", "meta", "local", "scoped",
    };

    /// <summary>What may follow <c>local</c> / <c>scoped</c> / <c>noncomputable</c> as a command.</summary>
    private static readonly HashSet<string> AfterModifier = new(StringComparer.Ordinal)
    {
        "notation", "notation3", "infix", "infixl", "infixr", "prefix", "postfix", "macro", "macro_rules", "syntax", "elab",
        "elab_rules", "attribute", "instance", "open", "section", "binder_predicate",
    };

    public static List<Command> Split(List<Token> tokens)
    {
        var commands = new List<Command>();
        Command? current = null;
        var i = 0;
        while (i < tokens.Count)
        {
            if (TryStart(tokens, i, current, out var command))
            {
                if (current is not null)
                {
                    current.End = i;
                }

                commands.Add(command);
                current = command;

                // a doc comment / attribute / modifier chain belongs to this command: do not re-split inside it
                i = command.KeywordIndex + 1;
                continue;
            }

            i++;
        }

        if (current is not null)
        {
            current.End = tokens.Count;
        }

        return commands;
    }

    private static bool IsKeyword(Token t, HashSet<string> set) => t.Kind == TokenKind.Keyword && set.Contains(t.Text);

    private static bool TryStart(List<Token> tokens, int i, Command? current, out Command command)
    {
        command = null!;
        var t = tokens[i];
        var startCol = current is null ? int.MaxValue : tokens[current.Start].Column;
        var afterIn = i > 0 && tokens[i - 1].Is("in") && current is not null && tokens[current.KeywordIndex].Text is "open" or "set_option";
        if (!t.FirstOnLine && !afterIn)
        {
            return false;
        }

        if (t.Kind == TokenKind.Keyword && t.Text.StartsWith('#'))
        {
            command = new Command { Start = i, KeywordIndex = i, Keyword = t.Text };
            return true;
        }

        if (IsKeyword(t, StrongKeywords) || (IsKeyword(t, DeclKeywords) && !(t.Text == "instance" && i > 0 && tokens[i - 1].Is("deriving"))))
        {
            command = new Command { Start = i, KeywordIndex = i, Keyword = t.Text };
            return true;
        }

        if (IsKeyword(t, WeakKeywords) && (t.Column <= startCol || afterIn))
        {
            command = new Command { Start = i, KeywordIndex = i, Keyword = t.Text };
            return true;
        }

        if (t.Is("deriving") && i + 1 < tokens.Count && tokens[i + 1].Is("instance"))
        {
            command = new Command { Start = i, KeywordIndex = i, Keyword = t.Text };
            return true;
        }

        // doc comment / attributes / modifiers leading to a command keyword
        if (t.Kind != TokenKind.DocComment && !t.Is("@[") && !IsKeyword(t, Modifiers))
        {
            return false;
        }

        Token? doc = null;
        bool isPrivate = false, isProtected = false, isLocal = false, isScoped = false;
        var j = i;
        while (j < tokens.Count)
        {
            var u = tokens[j];
            if (u.Kind == TokenKind.DocComment)
            {
                doc = u;
                j++;
            }
            else if (u.Is("@["))
            {
                j = u.Match >= 0 ? u.Match + 1 : j + 1;
            }
            else if (IsKeyword(u, Modifiers))
            {
                isPrivate |= u.Text == "private";
                isProtected |= u.Text == "protected";
                isLocal |= u.Text == "local";
                isScoped |= u.Text == "scoped";
                j++;

                // Mathlib's `scoped[NS] attribute [...]` / `scoped[NS] notation ...`
                if (u.Text == "scoped" && j < tokens.Count && tokens[j].Is("[") && tokens[j].Match > j && !tokens[j].SpaceBefore)
                {
                    j = tokens[j].Match + 1;
                }
            }
            else
            {
                break;
            }
        }

        if (j >= tokens.Count)
        {
            return false;
        }

        var k = tokens[j];
        var ok = IsKeyword(k, DeclKeywords) || (k.Kind == TokenKind.Keyword && (AfterModifier.Contains(k.Text) || StrongKeywords.Contains(k.Text)));
        if (!ok)
        {
            return false;
        }

        command = new Command
        {
            Start = i,
            KeywordIndex = j,
            Keyword = k.Text,
            Doc = doc,
            Private = isPrivate,
            Protected = isProtected,
            Local = isLocal,
            Scoped = isScoped,
        };
        return true;
    }
}
