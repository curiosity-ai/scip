using ScipSharp.Indexer.Abap.Lexer.Tokens;
using ScipSharp.Indexer.Abap.Syntax;
using ScipSharp.Indexer.Abap.Types;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Calls of methods of classes and interfaces outside the sources (<c>cl_salv_table=&gt;factory( )</c>, <c>lo_alv-&gt;display( )</c>,
/// an inherited method of an external super class): the syntax check records them as method references without a target, with the
/// name of the class it looked the method up in. They become external symbols (<c>CL_SALV_TABLE#FACTORY().</c>) when that class is
/// certainly the receiver's: a class named before <c>=&gt;</c>, a variable, attribute or field symbol declared <c>TYPE REF TO</c> that
/// class (or <c>DATA(x) = NEW cls( )</c>), <c>me-&gt;</c>, <c>super-&gt;</c> or the implicit receiver. A call on the result of another
/// external call or on a component of a void structure is not linked: the syntax check reuses the class of the receiver there.
/// </summary>
internal sealed partial class AbapProjectIndexer
{
    private readonly List<(FileState File, IReference Reference, AbstractToken Token)> _externalMethodCalls = [];
    private readonly Dictionary<string, FileTokens> _tokensByFile = new(StringComparer.Ordinal);

    /// <summary>The tokens of a file in order, with the statement each belongs to, and the index of each by its position.</summary>
    private sealed class FileTokens
    {
        public List<AbstractToken> Tokens { get; } = [];

        public List<int> Statement { get; } = [];

        public Dictionary<(int Row, int Col), int> IndexAt { get; } = [];
    }

    private FileTokens TokensOf(FileState f)
    {
        if (_tokensByFile.TryGetValue(f.Path, out var tokens))
        {
            return tokens;
        }

        tokens = new FileTokens();
        var statement = 0;
        foreach (var s in f.Abap?.GetStatements() ?? [])
        {
            foreach (var t in s.GetTokens())
            {
                if (t.GetStart() is not VirtualPosition)
                {
                    tokens.IndexAt.TryAdd((t.GetRow(), t.GetCol()), tokens.Tokens.Count);
                }

                tokens.Tokens.Add(t);
                tokens.Statement.Add(statement);
            }

            statement++;
        }

        _tokensByFile[f.Path] = tokens;
        return tokens;
    }

    /// <summary>The token <paramref name="back"/> places before the one at <paramref name="at"/> in the same statement.</summary>
    private static string? Before(FileTokens tokens, int at, int back)
    {
        var i = at - back;
        return i >= 0 && tokens.Statement[i] == tokens.Statement[at] ? tokens.Tokens[i].GetStr() : null;
    }

    /// <summary>Links the method calls recorded without a target, once every reference is known.</summary>
    private void ExternalMethodCalls()
    {
        foreach (var (f, r, token) in _externalMethodCalls)
        {
            if (ExternalMethod(f, r, token) is { } symbol)
            {
                EnsureExternal(symbol, Kind.Method);
                var range = FileState.RangeOf(token);
                var tilde = token.GetStr().IndexOf('~', StringComparison.Ordinal);
                if (tilde > 0 && range.Length == 3)
                {
                    range = [range[0], range[1] + tilde + 1, range[2]];
                }

                f.Add(range, symbol, SymbolRole.UnspecifiedSymbolRole, IsCall(f, token) ? OccurrenceRole.Call : OccurrenceRole.UnspecifiedOccurrenceRole);
            }
        }
    }

    private string? ExternalMethod(FileState f, IReference r, AbstractToken token)
    {
        var className = r.Extra?.OoName;
        var name = token.GetStr();
        if (className == null || !IsName(className) || className == SyntaxInput.CheckSyntaxKey || name.Length == 0)
        {
            return null;
        }

        var tokens = TokensOf(f);
        if (!tokens.IndexAt.TryGetValue((token.GetRow(), token.GetCol()), out var at))
        {
            return null;
        }

        var cls = ResolveOo(className, f.Path);
        var arrow = Before(tokens, at, 1);
        if (arrow is "=>" or "->")
        {
            var receiver = Before(tokens, at, 2);
            if (receiver == null || !IsName(receiver))
            {
                return null; // a call on the result of a call, a table expression, …
            }

            var upper = AbapSymbols.Upper(receiver);
            if (arrow == "=>")
            {
                if (upper != AbapSymbols.Upper(className) || Before(tokens, at, 3) is "-" or "->" or "=>")
                {
                    return null;
                }
            }
            else
            {
                var outer = Before(tokens, at, 3);
                if (outer is "-" or "=>" or "~"
                    || (outer == "->" && (Before(tokens, at, 4)?.ToUpperInvariant() != "ME" || Before(tokens, at, 5) is "-" or "->" or "=>" or "~")))
                {
                    return null; // a component of a structure, an attribute of an attribute, …
                }

                if (upper is "ME" or "SUPER" && outer != "->")
                {
                    return AbapSymbols.IsExternal(cls) && upper == "ME" ? null : MethodOf(f, cls, name);
                }

                // obj->meth, me->attr->meth: the declaration of obj names the class
                var receiverToken = tokens.Tokens[at - 2];
                if (receiverToken.GetStart() is VirtualPosition
                    || !_resolvedAt.TryGetValue((f.Path, receiverToken.GetRow(), receiverToken.GetCol()), out var id)
                    || id is not TypedIdentifier typed
                    || !DeclaredAsReferenceTo(typed, className))
                {
                    return null;
                }
            }
        }
        else if (AbapSymbols.IsExternal(cls))
        {
            return null; // the implicit receiver is a class of the sources
        }

        return MethodOf(f, cls, name);
    }

    /// <summary>The external method <paramref name="name"/> (or <c>zif_x~name</c>) of <paramref name="cls"/>, also inherited from an external super class.</summary>
    private string? MethodOf(FileState f, string cls, string name)
    {
        var tilde = name.IndexOf('~', StringComparison.Ordinal);
        if (tilde >= 0)
        {
            if (tilde == 0 || tilde == name.Length - 1)
            {
                return null;
            }

            var intf = ResolveOo(name[..tilde], f.Path);
            return AbapSymbols.IsExternal(intf) ? AbapSymbols.Child(intf, AbapSymbols.Method(name[(tilde + 1)..])) : null;
        }

        if (!IsName(name))
        {
            return null;
        }

        // a class of the sources: the method is inherited from a super class outside them
        var symbol = AbapSymbols.IsExternal(cls) ? AbapSymbols.Child(cls, AbapSymbols.Method(name)) : RedefinedMethod(cls, name);
        return symbol != null && AbapSymbols.IsExternal(symbol) ? symbol : null;
    }

    /// <summary>
    /// Whether the declaration of <paramref name="id"/> is <c>x TYPE REF TO cls</c> or <c>DATA(x) = NEW cls( )</c>: the syntax check
    /// gives a variable of a void type the void name of its type, which is a class only then.
    /// </summary>
    private bool DeclaredAsReferenceTo(TypedIdentifier id, string className)
    {
        if (!_files.TryGetValue(id.GetFilename(), out var df) || df.Abap == null || id.GetToken().GetStart() is VirtualPosition)
        {
            return false;
        }

        var tokens = TokensOf(df);
        if (!tokens.IndexAt.TryGetValue((id.GetToken().GetRow(), id.GetToken().GetCol()), out var at))
        {
            return false;
        }

        string? After(int n) => at + n < tokens.Tokens.Count && tokens.Statement[at + n] == tokens.Statement[at] ? tokens.Tokens[at + n].GetStr() : null;
        var upper = AbapSymbols.Upper(className);
        return (After(1)?.ToUpperInvariant() == "TYPE" && After(2)?.ToUpperInvariant() == "REF" && After(3)?.ToUpperInvariant() == "TO"
                && After(4) is { } typed && AbapSymbols.Upper(typed) == upper)
               || (After(1) == ")" && After(2) == "=" && After(3)?.ToUpperInvariant() == "NEW" && After(4) is { } created && AbapSymbols.Upper(created) == upper);
    }
}
