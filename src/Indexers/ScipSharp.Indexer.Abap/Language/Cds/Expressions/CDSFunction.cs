// Ported from abaplint packages/core/src/cds/expressions/cds_function.ts (MIT, see THIRD-PARTY-NOTICES.md in this project)
using ScipSharp.Indexer.Abap.Statements;
using static ScipSharp.Indexer.Abap.Statements.Combi;

namespace ScipSharp.Indexer.Abap.Cds.Expressions;

public class CDSFunction : Expression
{
    public override IStatementRunnable GetRunnable()
    {
        var coalesce = Seq("COALESCE", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var concat = Seq("CONCAT", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var concat_with_space = Seq("CONCAT_WITH_SPACE", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var dats_add_days = Seq("DATS_ADD_DAYS", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var dats_add_months = Seq("DATS_ADD_MONTHS", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var dats_days_between = Seq("DATS_DAYS_BETWEEN", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var dats_is_valid = Seq("DATS_IS_VALID", "(", Expr<CDSFunctionInput>(), ")");
        var tims_is_valid = Seq("TIMS_IS_VALID", "(", Expr<CDSFunctionInput>(), ")");
        var substring = Seq("SUBSTRING", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var bintohex = Seq("BINTOHEX", "(", Expr<CDSFunctionInput>(), ")");
        var hextobin = Seq("HEXTOBIN", "(", Expr<CDSFunctionInput>(), ")");

        var upper = Seq("UPPER", "(", Expr<CDSFunctionInput>(), ")");
        var lower = Seq("LOWER", "(", Expr<CDSFunctionInput>(), ")");

        var abs = Seq("ABS", "(", Expr<CDSFunctionInput>(), ")");
        var ceil = Seq("CEIL", "(", Expr<CDSFunctionInput>(), ")");
        var floor = Seq("FLOOR", "(", Expr<CDSFunctionInput>(), ")");
        var round = Seq("ROUND", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var div = Seq("DIV", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var division = Seq("DIVISION", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var tstmp_to_dats = Seq("TSTMP_TO_DATS", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var tstmp_to_tims = Seq("TSTMP_TO_TIMS", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var tstmp_to_dst = Seq("TSTMP_TO_DST", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var dats_tims_to_tstmp = Seq("DATS_TIMS_TO_TSTMP", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var tstmp_is_valid = Seq("TSTMP_IS_VALID", "(", Expr<CDSFunctionInput>(), ")");
        var tstmp_current_utctimestamp = Seq("TSTMP_CURRENT_UTCTIMESTAMP", "(", ")");
        var utcl_current = Seq("UTCL_CURRENT", "(", ")");
        var tstmp_seconds_between = Seq("TSTMP_SECONDS_BETWEEN", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var tstmp_add_seconds = Seq("TSTMP_ADD_SECONDS", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var abap_system_timezone = Seq("ABAP_SYSTEM_TIMEZONE", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var abap_user_timezone = Seq("ABAP_USER_TIMEZONE", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var mod = Seq("MOD", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var replace = Seq("REPLACE", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var lpad = Seq("LPAD", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var rpad = Seq("RPAD", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var instr = Seq("INSTR", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var length = Seq("LENGTH", "(", Expr<CDSFunctionInput>(), ")");

        var ltrim = Seq("LTRIM", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var rtrim = Seq("RTRIM", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var left = Seq("LEFT", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");
        var right = Seq("RIGHT", "(", Expr<CDSFunctionInput>(), ",", Expr<CDSFunctionInput>(), ")");

        var fltp_to_dec = Seq("FLTP_TO_DEC", "(", Expr<CDSFunctionInput>(), "AS", Expr<CDSType>(), ")");

        var curr_to_decfloat_amount = Seq("CURR_TO_DECFLOAT_AMOUNT", "(", Expr<CDSFunctionInput>(), ")");

        var conversionInput = Seq(Expr<CDSName>(), "=", ">", Expr<CDSFunctionInput>());
        var conversionInputs = Seq(conversionInput, StarPrio(Seq(",", conversionInput)));
        var unitConversion = Seq("UNIT_CONVERSION", "(", conversionInputs, ")");
        var currencyConversion = Seq("CURRENCY_CONVERSION", "(", conversionInputs, ")");
        var decimalShift = Seq("DECIMAL_SHIFT", "(", conversionInputs, ")");
        var ratioOf = Seq("RATIO_OF", "(", conversionInputs, ")");
        var replaceRegexpr = Seq("REPLACE_REGEXPR", "(", conversionInputs, ")");
        var matchesRegexpr = Seq("MATCHES_REGEXPR", "(", conversionInputs, ")");
        var occurrencesRegexpr = Seq("OCCURRENCES_REGEXPR", "(", conversionInputs, ")");
        var substrRegexpr = Seq("SUBSTR_REGEXPR", "(", conversionInputs, ")");
        var locateRegexpr = Seq("LOCATE_REGEXPR", "(", conversionInputs, ")");


        var sqrt = Seq("SQRT", "(", Expr<CDSFunctionInput>(), ")");
        var extFuncName = Regex(@"^[A-Z][A-Z0-9]*(?:_[A-Z0-9]+)+$", "i");
        var genericArgs = Seq(Expr<CDSFunctionInput>(), StarPrio(Seq(",", Expr<CDSFunctionInput>())));
        var namedArgValue = AltPrio(Seq("INTERVAL", Expr<CDSFunctionInput>(), Expr<CDSName>()), Expr<CDSFunctionInput>(), Expr<CDSName>());
        var namedArgArrow = Seq(Expr<CDSName>(), "=", ">", namedArgValue);
        var namedArgColon = Seq(Expr<CDSName>(), ":", namedArgValue);
        var namedArgs = Seq(AltPrio(namedArgArrow, namedArgColon), StarPrio(Seq(",", AltPrio(namedArgArrow, namedArgColon))));
        var genericFunc = Seq(extFuncName, "(", OptPrio(AltPrio(namedArgs, genericArgs)), ")");

        return AltPrio(substring, coalesce, tstmp_to_dats, concat, tstmp_to_tims,
                       upper, lower, abs, ceil, floor, round, div, division,
                       concat_with_space, dats_is_valid, tims_is_valid, dats_days_between, tstmp_add_seconds,
                       tstmp_seconds_between, tstmp_current_utctimestamp, tstmp_is_valid, utcl_current,
                       abap_system_timezone, abap_user_timezone, bintohex, hextobin,
                       dats_add_days, dats_add_months, tstmp_to_dst, dats_tims_to_tstmp, mod,
                       left, right, lpad, rpad, instr, length, ltrim, rtrim, replace,
                       unitConversion, currencyConversion, decimalShift, fltp_to_dec, ratioOf,
                       replaceRegexpr, matchesRegexpr, occurrencesRegexpr, substrRegexpr, locateRegexpr,
                       curr_to_decfloat_amount,
                       sqrt,
                       genericFunc);
    }
}
