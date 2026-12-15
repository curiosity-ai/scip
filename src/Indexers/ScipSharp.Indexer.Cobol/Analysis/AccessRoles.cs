using ScipSharp.Indexer.Cobol.Syntax;

namespace ScipSharp.Indexer.Cobol.Analysis;

/// <summary>
/// What each token of the procedure division does to the data item it names, read off the statement it is in: the receiving
/// operands of <c>MOVE … TO</c>, <c>COMPUTE … =</c>, the arithmetic verbs, <c>INITIALIZE</c>, <c>SET</c>, <c>ACCEPT</c>, <c>READ / RETURN … INTO</c>,
/// <c>STRING / UNSTRING … INTO</c>, <c>INSPECT</c>, <c>PERFORM VARYING</c> and <c>CALL … RETURNING</c> are written (both read and written where
/// the old value is used: <c>ADD a TO b</c>, <c>SET x UP BY</c>, <c>WITH POINTER</c>), their sending operands and the operands of conditions and
/// <c>DISPLAY</c> are read. A statement this pass does not know (OPEN, SORT, a CALL's BY REFERENCE arguments, …) leaves its operands without
/// an access role. In <c>EXEC SQL</c> a host variable after <c>INTO</c> of <c>SELECT</c> / <c>FETCH</c> is written, one of <c>SELECT</c>,
/// <c>FETCH</c>, <c>INSERT</c>, <c>UPDATE</c>, <c>DELETE</c>, <c>DECLARE</c> and <c>OPEN</c> otherwise read; in <c>EXEC CICS</c> the operand of
/// <c>INTO( )</c>, <c>SET( )</c>, <c>RESP( )</c> and <c>RESP2( )</c> is written, of <c>FROM( )</c> read.
/// </summary>
internal sealed class AccessRoles
{
    private const SymbolRole Read = SymbolRole.ReadAccess;
    private const SymbolRole Write = SymbolRole.WriteAccess;
    private const SymbolRole ReadWrite = SymbolRole.ReadAccess | SymbolRole.WriteAccess;
    private const SymbolRole None = SymbolRole.UnspecifiedSymbolRole;

    private static readonly HashSet<string> Verbs = new(StringComparer.Ordinal)
    {
        "ACCEPT", "ADD", "ALLOCATE", "ALTER", "CALL", "CANCEL", "CLOSE", "COMPUTE", "CONTINUE", "DELETE", "DISABLE", "DISPLAY", "DIVIDE",
        "ELSE", "ENABLE", "ENTRY", "EVALUATE", "EXHIBIT", "EXIT", "FREE", "GENERATE", "GO", "GOBACK", "IF", "INITIALIZE", "INITIATE", "INSPECT",
        "INVOKE", "JSON", "MERGE", "MOVE", "MULTIPLY", "OPEN", "PERFORM", "PURGE", "RAISE", "READ", "RECEIVE", "RELEASE", "RESUME", "RETURN",
        "REWRITE", "SEARCH", "SEND", "SET", "SORT", "START", "STOP", "STRING", "SUBTRACT", "SUPPRESS", "TERMINATE", "THEN", "TRANSFORM",
        "UNLOCK", "UNSTRING", "USE", "VALIDATE", "WHEN", "WRITE", "XML",
    };

    /// <summary>Words that do not start a phrase: a qualifier, <c>ROUNDED</c>, <c>KEY IS</c>, <c>DELIMITER IN</c>, …</summary>
    private static readonly HashSet<string> Noise = new(StringComparer.Ordinal)
    {
        "OF", "IN", "IS", "ARE", "ROUNDED", "CORRESPONDING", "CORR", "THAN",
    };

    private readonly List<Token> _t;
    private readonly ParsedSource _src;

    private AccessRoles(ParsedSource source)
    {
        _src = source;
        _t = source.Tokens;
        Access = new SymbolRole[_t.Count];
        CallSite = new bool[_t.Count];
    }

    /// <summary>The access of the data item named at each token (only for a token that names one).</summary>
    public SymbolRole[] Access { get; }

    /// <summary>The literal at the token names the program called: <c>CALL 'PROG'</c>, <c>EXEC CICS LINK / XCTL PROGRAM('PROG')</c>.</summary>
    public bool[] CallSite { get; }

    public static AccessRoles Compute(ParsedSource source)
    {
        var roles = new AccessRoles(source);
        roles.Run();
        return roles;
    }

    private void Run()
    {
        string? verb = null;
        var phrase = "";
        var depth = 0;
        var giving = false;
        var hasFrom = false;
        var changes = false;
        var upDown = false;
        var callMode = "REFERENCE";
        var afterEquals = false;
        for (var i = 0; i < _t.Count; i++)
        {
            var t = _t[i];
            var region = _src.RegionOf[i];
            if (region == Region.Exec)
            {
                i = Exec(i) - 1;
                continue;
            }

            if (region != Region.Procedure)
            {
                verb = null;
                continue;
            }

            switch (t.Kind)
            {
                case TokenKind.Period:
                    verb = null;
                    depth = 0;
                    continue;
                case TokenKind.LParen:
                    depth++;
                    continue;
                case TokenKind.RParen:
                    depth = Math.Max(0, depth - 1);
                    continue;
                case TokenKind.Operator when t.Text == "=":
                    afterEquals = true;
                    continue;
                case TokenKind.Literal:
                    if (verb == "CALL" && phrase == "" && depth == 0)
                    {
                        CallSite[i] = true;
                    }

                    continue;
                case not TokenKind.Word:
                    continue;
            }

            if (depth == 0 && (Verbs.Contains(t.Upper) || t.Upper.StartsWith("END-", StringComparison.Ordinal)))
            {
                verb = t.Upper.StartsWith("END-", StringComparison.Ordinal) || t.Upper is "ELSE" or "THEN" or "CONTINUE" ? null : t.Upper;
                phrase = "";
                afterEquals = false;
                callMode = "REFERENCE";
                if (verb is "ADD" or "SUBTRACT" or "MULTIPLY" or "DIVIDE" or "WRITE" or "REWRITE" or "RELEASE" or "INSPECT" or "SET")
                {
                    (giving, hasFrom, changes, upDown) = Lookahead(i);
                }

                continue;
            }

            if (verb is null || !t.IsUserWordShape)
            {
                continue;
            }

            if (Keywords.IsReserved(t.Upper))
            {
                afterEquals |= t.Is("EQUAL");
                if (depth == 0 && !Noise.Contains(t.Upper))
                {
                    phrase = t.Upper;
                    if (verb == "CALL" && t.Upper is "REFERENCE" or "CONTENT" or "VALUE")
                    {
                        callMode = t.Upper;
                    }
                }

                continue;
            }

            if (i >= 2 && _t[i - 1].Is("OF") && (_t[i - 2].Is("ADDRESS") || _t[i - 2].Is("LENGTH")))
            {
                continue;
            }

            if (depth > 0)
            {
                Access[i] = Read;
                continue;
            }

            Access[i] = verb switch
            {
                "MOVE" => phrase == "TO" ? Write : Read,
                "COMPUTE" => afterEquals || phrase == "EQUAL" ? Read : Write,
                "ADD" => phrase switch { "TO" => giving ? Read : ReadWrite, "GIVING" => Write, _ => Read },
                "SUBTRACT" => phrase switch { "FROM" => giving ? Read : ReadWrite, "GIVING" => Write, _ => Read },
                "MULTIPLY" => phrase switch { "BY" => giving ? Read : ReadWrite, "GIVING" => Write, _ => Read },
                "DIVIDE" => phrase switch { "INTO" => giving ? Read : ReadWrite, "GIVING" or "REMAINDER" => Write, _ => Read },
                "INITIALIZE" => phrase == "" ? Write : Read,
                "SET" => phrase switch { "" => upDown ? ReadWrite : Write, "TO" or "BY" => Read, _ => None },
                "ACCEPT" => phrase == "" ? Write : None,
                "DISPLAY" or "EXHIBIT" => phrase is "" or "NAMED" or "CHANGED" ? Read : None,
                "READ" or "RETURN" => phrase switch { "INTO" => Write, "KEY" => Read, _ => None },
                "WRITE" or "REWRITE" or "RELEASE" => phrase switch { "" => hasFrom ? Write : Read, "FROM" or "ADVANCING" or "BEFORE" or "AFTER" => Read, _ => None },
                "STRING" => phrase switch { "INTO" => Write, "POINTER" => ReadWrite, "ON" or "OVERFLOW" => None, _ => Read },
                "UNSTRING" => phrase switch { "" or "BY" or "ALL" or "OR" => Read, "INTO" or "IN" or "DELIMITER" or "COUNT" => Write, "POINTER" or "TALLYING" => ReadWrite, _ => None },
                "INSPECT" => phrase == "" ? changes ? ReadWrite : Read
                    : phrase == "TALLYING" || (i + 1 < _t.Count && _t[i + 1].Is("FOR")) ? ReadWrite : Read,
                "IF" or "EVALUATE" or "WHEN" => Read,
                "PERFORM" => phrase is "VARYING" or "AFTER" ? ReadWrite : Read,
                "GO" => phrase is "ON" or "DEPENDING" ? Read : None,
                "CALL" => phrase switch { "" => Read, "RETURNING" or "GIVING" => Write, _ when callMode is "CONTENT" or "VALUE" => Read, _ => None },
                _ => None,
            };

            // the counter of INSPECT … TALLYING and the variable of PERFORM VARYING are named once, what follows is read
            if (verb is "INSPECT" or "PERFORM" && phrase is "TALLYING" or "VARYING" or "AFTER")
            {
                phrase = verb == "INSPECT" ? "TALLYING-ARGUMENT" : "FROM";
            }
        }
    }

    /// <summary>What the statement starting at the verb <paramref name="i"/> contains further on (it ends at a period or the next verb).</summary>
    private (bool Giving, bool From, bool Changes, bool UpDown) Lookahead(int i)
    {
        bool giving = false, from = false, changes = false, upDown = false;
        var depth = 0;
        for (var k = i + 1; k < _t.Count && _src.RegionOf[k] == Region.Procedure && _t[k].Kind != TokenKind.Period; k++)
        {
            var t = _t[k];
            depth += t.Kind == TokenKind.LParen ? 1 : t.Kind == TokenKind.RParen ? -1 : 0;
            if (depth > 0 || !t.IsWord)
            {
                continue;
            }

            if (Verbs.Contains(t.Upper) || t.Upper.StartsWith("END-", StringComparison.Ordinal) || t.Upper is "ON" or "NOT" or "INVALID" or "AT")
            {
                break;
            }

            giving |= t.Is("GIVING");
            from |= t.Is("FROM");
            changes |= t.Is("REPLACING") || t.Is("CONVERTING");
            upDown |= t.Is("UP") || t.Is("DOWN");
        }

        return (giving, from, changes, upDown);
    }

    /// <summary>Marks the host variables and operands of one EXEC … END-EXEC block; returns the index after its END-EXEC.</summary>
    private int Exec(int i)
    {
        var end = i;
        while (end < _t.Count && _src.RegionOf[end] == Region.Exec && !(_t[end].Is("END-EXEC") && end > i))
        {
            end++;
        }

        var kind = _src.ExecOf[i];
        var command = i + 2 < _t.Count && _t[i + 2].IsWord ? _t[i + 2].Upper : "";
        if (kind == ExecKind.Sql)
        {
            var into = false;
            for (var k = i + 2; k < end; k++)
            {
                var t = _t[k];
                if (t.Is("INTO"))
                {
                    into = command is "SELECT" or "FETCH";
                }
                else if (t.Is("FROM") || t.Is("WHERE") || t.Is("USING"))
                {
                    into = false;
                }
                else if (t.IsUserWordShape && _t[k - 1].Kind == TokenKind.Colon && !t.SpaceBefore)
                {
                    Access[k] = into ? Write
                        : command is "SELECT" or "FETCH" or "INSERT" or "UPDATE" or "DELETE" or "DECLARE" or "OPEN" ? Read
                        : None;
                }
            }
        }
        else if (kind == ExecKind.Cics)
        {
            var callable = command is "LINK" or "XCTL";
            for (var k = i + 3; k < end; k++)
            {
                if (_t[k - 1].Kind != TokenKind.LParen || !_t[k - 2].IsWord || k + 1 >= _t.Count)
                {
                    continue;
                }

                var option = _t[k - 2].Upper;
                if (_t[k].Kind == TokenKind.Literal && option == "PROGRAM" && callable)
                {
                    CallSite[k] = true;
                }
                else if (_t[k].IsUserWordShape && (_t[k + 1].Kind == TokenKind.RParen || _t[k + 1].Is("OF") || _t[k + 1].Is("IN")))
                {
                    Access[k] = option switch
                    {
                        "INTO" or "SET" or "RESP" or "RESP2" => Write,
                        "FROM" => Read,
                        _ => None,
                    };
                }
            }
        }

        return end < _t.Count && _t[end].Is("END-EXEC") ? end + 1 : Math.Max(end, i + 1);
    }
}
