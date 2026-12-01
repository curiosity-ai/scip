using System.Text;
using System.Text.Json;
using System.Xml;
using ScipSharp.Indexer.Abap.Objects;
using Kind = ScipSharp.SymbolInformation.Types.Kind;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// The contents of database tables kept in the repository: abapGit's data feature writes the rows of a table <c>T</c> as
/// <c>data/t.tabu.json</c> (lower case, <c>/</c> of a namespace as <c>#</c>; a JSON array of objects, one per row, keyed by the lower-case
/// field names), and BC Sets (<c>.scp1.xml</c>) hold rows as <c>SCPRVALS</c>/<c>SCPRVALL</c> entries (table, record number, field,
/// value). The values are possible targets of the dynamic statements whose operand comes from a column (see
/// <c>AbapProjectIndexer.Provenance.cs</c>).
/// </summary>
/// <remarks>
/// Bounded: a file larger than <see cref="MaxContentFileBytes"/> is not read, at most <see cref="MaxContentRows"/> rows of a
/// table are kept, and malformed JSON or XML is skipped (the rows of that file are dropped, nothing throws).
/// </remarks>
internal sealed partial class AbapProjectIndexer
{
    private const long MaxContentFileBytes = 16L * 1024 * 1024;
    private const int MaxContentRows = 10_000;
    private const int MaxContentDepth = 16;

    private readonly Dictionary<string, TableContents> _tableContents = new(StringComparer.Ordinal);
    private readonly List<string> _contentFiles = [];

    /// <summary>A value in a row and where it is spelled (<see cref="Length"/> -1 when it cannot be pointed at exactly).</summary>
    private readonly record struct Cell(string Value, string File, int Line, int Column, int Length);

    /// <summary>The rows of a table found in the repository, by upper-case field name.</summary>
    private sealed class TableContents
    {
        public List<Dictionary<string, Cell>> Rows { get; } = [];
    }

    private static bool IsTableContents(string path) => path.EndsWith(".tabu.json", StringComparison.OrdinalIgnoreCase);

    /// <summary>Reads the table contents of the repository (<c>*.tabu.json</c> and BC Sets), indexing the JSON files as documents.</summary>
    private void LoadTableContents(IEnumerable<string> contentFiles)
    {
        foreach (var path in contentFiles)
        {
            var name = Path.GetFileName(path);
            var table = AbapSymbols.Upper(name[..^".tabu.json".Length].Replace('#', '/'));
            if (table.Length == 0)
            {
                continue;
            }

            var full = Path.Combine(_root, path);
            try
            {
                if (new FileInfo(full).Length > MaxContentFileBytes)
                {
                    _log($"{path}: larger than {MaxContentFileBytes} bytes, its rows are not read");
                    continue;
                }

                var bytes = File.ReadAllBytes(full);
                var keys = new List<Cell>();
                var rows = ReadTabuJson(bytes, path, keys);
                if (rows == null)
                {
                    _log($"{path}: not a JSON array of rows, skipped");
                    continue;
                }

                var text = new UTF8Encoding(false, false).GetString(bytes);
                var file = new FileState(path, text);
                _files[path] = file;
                AddRows(table, rows);

                // the field names of the first row are references to the columns
                foreach (var key in keys)
                {
                    if (ColumnSymbol(table, key.Value) is { } column && key.Length == key.Value.Length)
                    {
                        EnsureExternal(column, Kind.Field);
                        file.Add([key.Line, key.Column, key.Column + key.Length], column, SymbolRole.UnspecifiedSymbolRole);
                    }
                }
            }
            catch (IOException e)
            {
                _log($"{path}: {e.Message}");
            }
            catch (UnauthorizedAccessException e)
            {
                _log($"{path}: {e.Message}");
            }
        }

        foreach (var f in _files.Values.Where(f => f.Path.EndsWith(".scp1.xml", StringComparison.OrdinalIgnoreCase)).ToList())
        {
            if (ReadBcSet(f) is { } rows)
            {
                foreach (var (table, tableRows) in rows)
                {
                    AddRows(table, tableRows);
                }
            }
        }
    }

    private void AddRows(string table, List<Dictionary<string, Cell>> rows)
    {
        if (!_tableContents.TryGetValue(table, out var contents))
        {
            _tableContents[table] = contents = new TableContents();
        }

        foreach (var row in rows)
        {
            if (contents.Rows.Count >= MaxContentRows)
            {
                return;
            }

            contents.Rows.Add(row);
        }
    }

    /// <summary>The rows of a <c>.tabu.json</c>: an array of objects of scalars; null when it is not that.</summary>
    private static List<Dictionary<string, Cell>>? ReadTabuJson(byte[] bytes, string path, List<Cell> keys)
    {
        var rows = new List<Dictionary<string, Cell>>();
        var positions = new Utf8Positions(bytes);
        try
        {
            var reader = new Utf8JsonReader(bytes, new JsonReaderOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip, MaxDepth = MaxContentDepth });
            if (!reader.Read() || reader.TokenType != JsonTokenType.StartArray)
            {
                return null;
            }

            Dictionary<string, Cell>? row = null;
            string? key = null;
            while (reader.Read())
            {
                switch (reader.TokenType)
                {
                    case JsonTokenType.StartObject when row == null && reader.CurrentDepth == 1:
                        row = new Dictionary<string, Cell>(StringComparer.Ordinal);
                        break;
                    case JsonTokenType.EndObject when row != null && reader.CurrentDepth == 1:
                        if (rows.Count < MaxContentRows)
                        {
                            rows.Add(row);
                        }

                        row = null;
                        break;
                    case JsonTokenType.PropertyName when row != null && reader.CurrentDepth == 2:
                        key = AbapSymbols.Upper(reader.GetString() ?? "");
                        if (rows.Count == 0 && !reader.ValueIsEscaped && keys.Count < 1024)
                        {
                            var (keyLine, keyColumn) = positions.At(reader.TokenStartIndex + 1);
                            keys.Add(new Cell(key, path, keyLine, keyColumn, reader.ValueSpan.Length));
                        }

                        break;
                    case JsonTokenType.String or JsonTokenType.Number or JsonTokenType.True or JsonTokenType.False when row != null && key != null && reader.CurrentDepth == 2:
                    {
                        var isString = reader.TokenType == JsonTokenType.String;
                        var value = isString ? reader.GetString() ?? "" : Encoding.UTF8.GetString(reader.ValueSpan);
                        var (line, column) = positions.At(reader.TokenStartIndex + (isString ? 1 : 0));

                        // a value written without escapes can be pointed at
                        var exact = !reader.ValueIsEscaped && !reader.HasValueSequence;
                        row.TryAdd(key, new Cell(value, path, line, column, isString && exact ? value.Length : -1));
                        key = null;
                        break;
                    }

                    case JsonTokenType.Null when row != null && reader.CurrentDepth == 2:
                        key = null;
                        break;
                    case JsonTokenType.EndArray when reader.CurrentDepth == 0:
                        return rows;
                    case JsonTokenType.StartObject or JsonTokenType.StartArray when reader.CurrentDepth >= 2:
                        reader.Skip(); // a nested value is not a field of the table
                        key = null;
                        break;
                    default:
                        if (reader.CurrentDepth <= 1 && reader.TokenType is not (JsonTokenType.StartObject or JsonTokenType.EndObject))
                        {
                            return null; // an array of something else
                        }

                        break;
                }
            }

            return null; // not closed
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>The rows of the BC Set's <c>SCPRVALS</c> and <c>SCPRVALL</c> entries by table: one per record number.</summary>
    private Dictionary<string, List<Dictionary<string, Cell>>>? ReadBcSet(FileState f)
    {
        var records = new Dictionary<(string Table, string Record), Dictionary<string, Cell>>();
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = MaxContentFileBytes,
            IgnoreComments = true,
        };
        try
        {
            using var reader = XmlReader.Create(new StringReader(f.Text), settings);
            var info = (IXmlLineInfo)reader;
            var depth = -1;
            Dictionary<string, (string Value, int Line, int Column)>? entry = null;
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.LocalName is "SCPRVALS" or "SCPRVALL" && entry == null && depth >= 0 && reader.Depth == depth + 1)
                {
                    entry = [];
                }
                else if (reader.NodeType == XmlNodeType.Element && reader.LocalName is "SCPRVALS" or "SCPRVALL" && entry == null)
                {
                    depth = reader.Depth; // the table of entries
                }
                else if (reader.NodeType == XmlNodeType.Element && entry != null && reader.Depth == depth + 2 && !reader.IsEmptyElement)
                {
                    var field = reader.LocalName;
                    if (reader.Read() && reader.NodeType is XmlNodeType.Text)
                    {
                        // 1-based line and position of the text
                        entry[field] = (reader.Value, info.LineNumber - 1, info.LinePosition - 1);
                    }
                }
                else if (reader.NodeType == XmlNodeType.EndElement && entry != null && reader.Depth == depth + 1)
                {
                    if (entry.TryGetValue("TABLENAME", out var table) && entry.TryGetValue("FIELDNAME", out var fieldName) && entry.TryGetValue("VALUE", out var value)
                        && IsName(table.Value.Trim()) && records.Count < MaxContentRows)
                    {
                        var record = entry.TryGetValue("RECNUMBER", out var n) ? n.Value.Trim() : "";
                        var tableName = AbapSymbols.Upper(table.Value.Trim());
                        if (!records.TryGetValue((tableName, record), out var row))
                        {
                            records[(tableName, record)] = row = new Dictionary<string, Cell>(StringComparer.Ordinal);
                        }

                        var exact = value.Value.Length > 0 && !value.Value.Contains('&', StringComparison.Ordinal) && !value.Value.Contains('\n', StringComparison.Ordinal);
                        row.TryAdd(AbapSymbols.Upper(fieldName.Value.Trim()), new Cell(value.Value, f.Path, value.Line, value.Column, exact ? value.Value.Length : -1));
                        AddBcSetNames(f, tableName, table, fieldName);
                    }

                    entry = null;
                }
            }
        }
        catch (XmlException)
        {
            return null;
        }

        var byTable = new Dictionary<string, List<Dictionary<string, Cell>>>(StringComparer.Ordinal);
        foreach (var ((table, _), row) in records)
        {
            if (!byTable.TryGetValue(table, out var list))
            {
                byTable[table] = list = [];
            }

            list.Add(row);
        }

        return byTable;
    }

    /// <summary>The table and the field named in a BC Set entry are references to them.</summary>
    private void AddBcSetNames(FileState f, string table, (string Value, int Line, int Column) tableName, (string Value, int Line, int Column) fieldName)
    {
        if (tableName.Value == tableName.Value.Trim() && IsName(tableName.Value))
        {
            var symbol = EntitySymbol(table);
            f.Add([tableName.Line, tableName.Column, tableName.Column + tableName.Value.Length], symbol, SymbolRole.UnspecifiedSymbolRole);
        }

        if (fieldName.Value == fieldName.Value.Trim() && IsName(fieldName.Value) && ColumnSymbol(table, fieldName.Value) is { } column)
        {
            EnsureExternal(column, Kind.Field);
            f.Add([fieldName.Line, fieldName.Column, fieldName.Column + fieldName.Value.Length], column, SymbolRole.UnspecifiedSymbolRole);
        }
    }

    /// <summary>The symbol of a column: a field of a table or an element of a CDS entity of the sources, or an external field.</summary>
    private string? ColumnSymbol(string table, string column)
    {
        if (!IsName(table) || !IsName(column))
        {
            return null;
        }

        return IsProjectEntity(table) ? MemberSymbol(table, column) : _symbols.External(AbapSymbols.Type(table), AbapSymbols.Term(column));
    }

    /// <summary>The key fields of a table of the sources (none for other entities).</summary>
    private HashSet<string> KeyFields(string table)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        if (_registry?.GetObject("TABL", table) is Table t)
        {
            try
            {
                foreach (var k in t.ListKeys(_registry))
                {
                    keys.Add(AbapSymbols.Upper(k));
                }
            }
#pragma warning disable CA1031 // a table the parser cannot read has no keys here
            catch (Exception)
#pragma warning restore CA1031
            {
                keys.Clear();
            }
        }

        return keys;
    }

    /// <summary>Line and UTF-16 column of byte offsets of a UTF-8 text, for offsets asked in increasing order (linear overall).</summary>
    private sealed class Utf8Positions(byte[] bytes)
    {
        private long _offset;
        private int _line;
        private int _column;

        public (int Line, int Column) At(long offset)
        {
            if (offset < _offset)
            {
                (_offset, _line, _column) = (0, 0, 0);
            }

            while (_offset < offset && _offset < bytes.Length)
            {
                var b = bytes[_offset];
                if (b == (byte)'\n')
                {
                    _line++;
                    _column = 0;
                    _offset++;
                    continue;
                }

                // a lead byte starts a character: 4-byte sequences are two UTF-16 units; continuation bytes count nothing
                if ((b & 0xC0) != 0x80)
                {
                    _column += b >= 0xF0 ? 2 : 1;
                }

                _offset++;
            }

            return (_line, _column);
        }
    }
}
