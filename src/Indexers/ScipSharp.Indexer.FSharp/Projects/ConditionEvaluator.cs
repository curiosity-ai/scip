namespace ScipSharp.Indexer.FSharp.Projects;

/// <summary>
/// The part of MSBuild's condition language project files use to pick a configuration: <c>'a' == 'b'</c>, <c>!=</c>,
/// <c>and</c>, <c>or</c>, <c>!</c>, parentheses and <c>Exists('path')</c>, on a condition whose properties are already
/// expanded. Anything else is false, so an element this cannot read is left out rather than guessed in.
/// (The .NET indexer's evaluator; indexer projects cannot reference each other.)
/// </summary>
internal static class ConditionEvaluator
{
    public static bool Evaluate(string condition, Func<string, bool> exists)
    {
        var parser = new Parser(condition, exists);

        try
        {
            var value = parser.Or();

            return parser.AtEnd && value;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private sealed class Parser(string text, Func<string, bool> exists)
    {
        private int _position;

        public bool AtEnd
        {
            get
            {
                SkipSpaces();
                return _position >= text.Length;
            }
        }

        public bool Or()
        {
            var value = And();

            while (Keyword("or")) value = And() | value;

            return value;
        }

        private bool And()
        {
            var value = Unary();

            while (Keyword("and")) value = Unary() & value;

            return value;
        }

        private bool Unary()
        {
            SkipSpaces();

            if (Peek('!') && !Peek("!=")) { _position++; return !Unary(); }

            if (Peek('('))
            {
                _position++;
                var value = Or();
                Expect(')');
                return value;
            }

            if (Keyword("exists"))
            {
                Expect('(');
                var path = Operand();
                Expect(')');
                return path.Length > 0 && exists(path);
            }

            var left = Operand();
            SkipSpaces();

            if (Peek("==")) { _position += 2; return string.Equals(left, Operand(), StringComparison.OrdinalIgnoreCase); }
            if (Peek("!=")) { _position += 2; return !string.Equals(left, Operand(), StringComparison.OrdinalIgnoreCase); }

            return left.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private string Operand()
        {
            SkipSpaces();

            if (Peek('\''))
            {
                var end = text.IndexOf('\'', _position + 1);

                if (end < 0) throw new FormatException("unterminated string");

                var value = text[(_position + 1)..end];
                _position = end + 1;
                return value.Trim();
            }

            var start = _position;

            while (_position < text.Length && (char.IsLetterOrDigit(text[_position]) || text[_position] is '.' or '_' or '-')) _position++;

            if (start == _position) throw new FormatException("expected a value");

            return text[start.._position];
        }

        private bool Keyword(string word)
        {
            SkipSpaces();

            if (_position + word.Length > text.Length || string.Compare(text, _position, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) != 0) return false;

            var after = _position + word.Length;

            if (after < text.Length && char.IsLetterOrDigit(text[after])) return false;

            _position = after;
            return true;
        }

        private void Expect(char c)
        {
            SkipSpaces();

            if (!Peek(c)) throw new FormatException($"expected '{c}'");

            _position++;
        }

        private bool Peek(char c) => _position < text.Length && text[_position] == c;

        private bool Peek(string s) => string.CompareOrdinal(text, _position, s, 0, s.Length) == 0;

        private void SkipSpaces()
        {
            while (_position < text.Length && char.IsWhiteSpace(text[_position])) _position++;
        }
    }
}
