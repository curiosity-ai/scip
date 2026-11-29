// Ported from abaplint packages/core/src/cds/cds_lexer.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
// The Stream class of upstream (substring per character, quadratic) is an index into the buffer here.
using System.Text;
using ScipSharp.Indexer.Abap.Files;
using ScipSharp.Indexer.Abap.Lexer.Tokens;

namespace ScipSharp.Indexer.Abap.Cds;

// todo: Keywords must be all uppercase, all lowercase, or in lowercase with an
// uppercase initial letter. Other mixes of uppercase and lowercase are not allowed

public static class CDSLexer
{
    private enum Mode
    {
        Default,
        String,
        DoubleQuoteString,
        SingleLineComment,
        MultiLineComment,
    }

    private sealed class Result
    {
        private readonly List<AbstractToken> result = new();

        /** row and col are the position of the first character of the text */
        public void Add(string text, int row, int col, Mode mode)
        {
            if (text.Length > 0)
            {
                if (mode == Mode.SingleLineComment
                    && (text.StartsWith("--", StringComparison.Ordinal) || text.StartsWith("//", StringComparison.Ordinal)))
                {
                    this.result.Add(new Comment(new Position(row, col), text));
                }
                else
                {
                    this.result.Add(new Identifier(new Position(row, col), text));
                }
            }
        }

        public List<AbstractToken> Get() => this.result;
    }

    public static List<AbstractToken> Run(IFile file) => Run(file.GetRaw());

    public static List<AbstractToken> Run(string raw)
    {
        var result = new Result();
        var mode = Mode.Default;
        // position of the character "next", 1-based
        var row = 1;
        var col = 0;
        var build = new StringBuilder();
        // position of the first character in build
        var startRow = 1;
        var startCol = 1;
        void Append(char text)
        {
            if (build.Length == 0)
            {
                startRow = row;
                startCol = col;
            }
            build.Append(text);
        }
        void Flush()
        {
            result.Add(build.ToString(), startRow, startCol, mode);
            build.Clear();
        }

        var buffer = raw.Replace("\r", "", StringComparison.Ordinal).Replace(' ', ' ').Replace('\u000b', ' ');
        var pos = 0;

        var next = '\0';
        while (pos < buffer.Length)
        {
            var prev = next;
            next = buffer[pos++];
            var nextNext = pos < buffer.Length ? buffer[pos] : '\0';
            col++;

            // string handling
            if (mode == Mode.String)
            {
                Append(next);
                if (next == '\n')
                {
                    row++;
                    col = 0;
                }
                else if (next == '\'' && nextNext == '\'')
                {
                    // escaped single quote (doubled), continue string
                    build.Append(buffer[pos++]);
                    col++;
                }
                else if (next == '\\' && nextNext == '\\')
                {
                    // escaped backslash (e.g. '\\' in ltrim/rtrim calls), consume both chars
                    build.Append(buffer[pos++]);
                    col++;
                }
                else if (next == '\\' && nextNext == '\'')
                {
                    // backslash-escaped single quote, continue string
                    build.Append(buffer[pos++]);
                    col++;
                }
                else if (next == '\'')
                {
                    Flush();
                    mode = Mode.Default;
                }
                continue;
            }

            // double-quote string handling
            if (mode == Mode.DoubleQuoteString)
            {
                Append(next);
                if (next == '\n')
                {
                    row++;
                    col = 0;
                }
                else if (next == '\\' && nextNext == '"')
                {
                    build.Append(buffer[pos++]);
                    col++;
                }
                else if (next == '"' && nextNext == '"')
                {
                    build.Append(buffer[pos++]);
                    col++;
                }
                else if (next == '"')
                {
                    Flush();
                    mode = Mode.Default;
                }
                continue;
            }

            // single line comment handling
            if (mode == Mode.SingleLineComment)
            {
                if (next == '\n')
                {
                    Flush();
                    mode = Mode.Default;
                }
                else
                {
                    Append(next);
                    continue;
                }
            }
            else if (mode == Mode.Default && next == '/' && nextNext == '/')
            {
                mode = Mode.SingleLineComment;
                Flush();
                Append(next);
                continue;
            }
            else if (mode == Mode.Default && next == '-' && nextNext == '-')
            {
                mode = Mode.SingleLineComment;
                Flush();
                Append(next);
                continue;
            }

            // multi line comment handling
            if (mode == Mode.MultiLineComment)
            {
                if (next == '\n')
                {
                    row++;
                    col = 0;
                }
                else if (prev == '*' && next == '/')
                {
                    mode = Mode.Default;
                }
                continue;
            }
            else if (mode == Mode.Default && next == '/' && nextNext == '*')
            {
                mode = Mode.MultiLineComment;
                Flush();
                pos++; // consume the '*' so it doesn't become prev for '*/' detection
                col++;
                continue;
            }

            switch (next)
            {
                case '\'':
                    Flush();
                    mode = Mode.String;
                    Append(next);
                    break;
                case '"':
                    Flush();
                    mode = Mode.DoubleQuoteString;
                    Append(next);
                    break;
                case ' ':
                case '\t':
                    Flush();
                    break;
                case '\n':
                    Flush();
                    row++;
                    col = 0;
                    break;
                case ';':
                case ':':
                case ',':
                case '.':
                case '{':
                case '}':
                case '(':
                case ')':
                case '[':
                case ']':
                case '!':
                case '=':
                case '<':
                case '>':
                case '+':
                case '-':
                case '*':
                case '/':
                    Flush();
                    result.Add(next.ToString(), row, col, mode);
                    break;
                case '@':
                    // @ starts a new annotation; flush current token and start building with @
                    Flush();
                    Append(next);
                    break;
                default:
                    Append(next);
                    break;
            }
        }

        Flush();
        return result.Get();
    }
}
