using ScipSharp.Indexer.Abap.Lexer.Tokens;

namespace ScipSharp.Indexer.Abap.Rap;

/// <summary>A name in a token list of the CDS lexer: one token, or <c>/ns/name</c> spread over four tokens.</summary>
internal readonly record struct CdsTokenName(string Text, AbstractToken First, AbstractToken Last);

/// <summary>Helpers for the hand-written readers of DCLS and SRVD sources, which use the CDS lexer.</summary>
internal static class CdsTokens
{
    public static bool IsWord(AbstractToken t) => t.GetStr().Length > 0 && t.GetStr().All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '$' or '#');

    /// <summary>Reads a name at <paramref name="i"/> and moves past it; null (and <paramref name="i"/> unchanged) if there is none.</summary>
    public static CdsTokenName? ReadName(IReadOnlyList<AbstractToken> tokens, ref int i)
    {
        if (i >= tokens.Count)
        {
            return null;
        }

        var t = tokens[i];
        if (t.GetStr() == "/" && i + 3 < tokens.Count && IsWord(tokens[i + 1]) && tokens[i + 2].GetStr() == "/" && IsWord(tokens[i + 3])
            && Adjacent(tokens[i], tokens[i + 1]) && Adjacent(tokens[i + 1], tokens[i + 2]) && Adjacent(tokens[i + 2], tokens[i + 3]))
        {
            var name = new CdsTokenName("/" + tokens[i + 1].GetStr() + "/" + tokens[i + 3].GetStr(), t, tokens[i + 3]);
            i += 4;
            return name;
        }

        if (IsWord(t))
        {
            i++;
            return new CdsTokenName(t.GetStr(), t, t);
        }

        return null;
    }

    /// <summary>The tokens touch, as in <c>/DMO/I_TRAVEL</c>.</summary>
    public static bool Adjacent(AbstractToken a, AbstractToken b) =>
        a.GetRow() == b.GetRow() && a.GetCol() + a.GetStr().Length == b.GetCol();

    public static bool IsString(AbstractToken t) => t.GetStr().Length >= 2 && t.GetStr()[0] == '\'' && t.GetStr()[^1] == '\'';

    /// <summary>Index after the bracket group that opens at <paramref name="i"/> (one of <c>( [ {</c>), or the end.</summary>
    public static int SkipGroup(IReadOnlyList<AbstractToken> tokens, int i)
    {
        var depth = 0;
        for (; i < tokens.Count; i++)
        {
            switch (tokens[i].GetStr())
            {
                case "(" or "[" or "{":
                    depth++;
                    break;
                case ")" or "]" or "}":
                    depth--;
                    if (depth <= 0)
                    {
                        return i + 1;
                    }

                    break;
            }
        }

        return i;
    }

    /// <summary>Index after the annotation starting at <paramref name="i"/> (a token <c>@Name</c>, its dotted name and its value).</summary>
    public static int SkipAnnotation(IReadOnlyList<AbstractToken> tokens, int i)
    {
        i++;
        while (i + 1 < tokens.Count && tokens[i].GetStr() == "." && IsWord(tokens[i + 1]))
        {
            i += 2;
        }

        if (i < tokens.Count && tokens[i].GetStr() == ":")
        {
            i++;
            if (i < tokens.Count && tokens[i].GetStr() is "{" or "[" or "(")
            {
                return SkipGroup(tokens, i);
            }

            if (i < tokens.Count && tokens[i].GetStr() == "#" && i + 1 < tokens.Count && tokens[i + 1].GetStr() == "(")
            {
                return SkipGroup(tokens, i + 1);
            }

            if (i < tokens.Count && tokens[i].GetStr() == "-")
            {
                i++;
            }

            if (i < tokens.Count)
            {
                i++;
            }

            // decimals, eg. 0.90
            while (i + 1 < tokens.Count && tokens[i].GetStr() == "." && tokens[i + 1].GetStr().All(char.IsAsciiDigit))
            {
                i += 2;
            }
        }

        return i;
    }
}
