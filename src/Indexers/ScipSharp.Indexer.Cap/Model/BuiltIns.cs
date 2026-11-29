namespace ScipSharp.Indexer.Cap.Model;

/// <summary>
/// Built-in CDS types and a stand-in for <c>@sap/cds/common</c>, used when the real <c>@sap/cds</c> package is not
/// installed below <c>node_modules</c>. The stand-in only declares the documented public names and elements
/// (see https://cap.cloud.sap/docs/cds/common); it is written for this indexer and contains no code of <c>@sap/cds</c>.
/// </summary>
internal static class BuiltIns
{
    /// <summary>The virtual path of the stand-in for <c>@sap/cds/common</c>.</summary>
    public const string CommonPath = "@sap/cds/common.cds";

    /// <summary>Built-in scalar types (documented at https://cap.cloud.sap/docs/cds/types); referenced as <c>cds.X</c> or <c>X</c>.</summary>
    public static readonly IReadOnlyDictionary<string, string> Types = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["UUID"] = "UUID (36 characters string)",
        ["Boolean"] = "Boolean",
        ["UInt8"] = "Unsigned 8-bit integer",
        ["Int16"] = "Signed 16-bit integer",
        ["Int32"] = "Signed 32-bit integer",
        ["Integer"] = "Signed 32-bit integer",
        ["Int64"] = "Signed 64-bit integer",
        ["Integer64"] = "Signed 64-bit integer",
        ["Decimal"] = "Decimal with precision and scale",
        ["DecimalFloat"] = "Decimal floating point number",
        ["Double"] = "Double precision floating point number",
        ["Date"] = "Date (year, month, day)",
        ["Time"] = "Time (hours, minutes, seconds)",
        ["DateTime"] = "Timestamp with seconds precision",
        ["Timestamp"] = "Timestamp with microseconds precision",
        ["String"] = "Unicode string with optional length",
        ["LargeString"] = "Unlimited Unicode string",
        ["Binary"] = "Binary data with optional length",
        ["LargeBinary"] = "Unlimited binary data",
        ["Vector"] = "Vector of floating point numbers",
        ["Map"] = "Unstructured map (JSON object)",
        ["Association"] = "Association",
        ["Composition"] = "Composition",
    };

    /// <summary>SAP HANA specific types (<c>cds.hana.X</c>).</summary>
    public static readonly IReadOnlyList<string> HanaTypes = ["SMALLINT", "TINYINT", "SMALLDECIMAL", "REAL", "CHAR", "NCHAR", "VARCHAR", "CLOB", "BINARY", "ST_POINT", "ST_GEOMETRY"];

    /// <summary>The public declarations of <c>@sap/cds/common</c> (names and elements as documented in capire).</summary>
    public const string CommonDeclarations = """
        /** Type for references to languages (an association to sap.common.Languages). */
        type Language : Association to sap.common.Languages;

        /** Type for references to currencies (an association to sap.common.Currencies). */
        type Currency : Association to sap.common.Currencies;

        /** Type for references to countries (an association to sap.common.Countries). */
        type Country : Association to sap.common.Countries;

        /** Type for references to time zones (an association to sap.common.Timezones). */
        type Timezone : Association to sap.common.Timezones;

        /** Canonical user IDs. */
        type User : String(255);

        /** Aspect for entities with canonical universal IDs. */
        aspect cuid {
          key ID : UUID;
        }

        /** Aspect to capture changes by user and name. */
        aspect managed {
          createdAt  : Timestamp;
          createdBy  : User;
          modifiedAt : Timestamp;
          modifiedBy : User;
        }

        /** Aspect for entities with temporal data (time slices). */
        aspect temporal {
          validFrom : Timestamp;
          validTo   : Timestamp;
        }

        /** Aspect for extensible entities. */
        aspect extensible {
          extensions__ : String;
        }

        context sap.common {
          /** Type for a language code. */
          type Locale : String(14);

          /** Aspect for code lists with name and descriptions. */
          @cds.autoexpose
          aspect CodeList {
            name  : localized String(255);
            descr : localized String(1000);
          }

          /** Code list for languages. */
          entity Languages : CodeList {
            key code : Locale;
          }

          /** Code list for countries. */
          entity Countries : CodeList {
            key code : String(3);
          }

          /** Code list for currencies. */
          entity Currencies : CodeList {
            key code      : String(3);
                symbol    : String(5);
                minorUnit : Int16;
          }

          /** Code list for time zones. */
          entity Timezones : CodeList {
            key code : String(100);
          }
        }
        """;
}
