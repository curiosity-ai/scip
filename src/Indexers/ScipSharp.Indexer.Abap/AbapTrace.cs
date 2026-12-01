using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using ScipSharp.Indexing;

namespace ScipSharp.Indexer.Abap;

/// <summary>
/// Not in abaplint. Optional run tracing for the ABAP indexer: where the run is right now (phase, object, file and source row),
/// written cheaply from the indexing code and read by a watchdog thread that reports steps running longer than a threshold,
/// so a run that hangs shows what it hangs on.
/// </summary>
/// <remarks>
/// Off unless a run starts it (<see cref="Start"/>, from <see cref="AbapIndexerSettings.Trace"/> /
/// <see cref="AbapIndexerSettings.Watchdog"/>, the CLI's <c>--trace</c> / <c>--watchdog=&lt;seconds&gt;</c>, or the environment
/// variables <c>SCIP_ABAP_TRACE=1</c> / <c>SCIP_ABAP_WATCHDOG=&lt;seconds&gt;</c>). While off, the static reporting methods are
/// no-ops. The tracer of a run flows with its execution context, so concurrent runs each report their own position.
/// Every step is logged at <see cref="LogLevel.Debug"/> when verbose; slow and stuck steps at <see cref="LogLevel.Warning"/>.
/// </remarks>
public sealed partial class AbapTrace : IDisposable
{
    private static readonly AsyncLocal<AbapTrace?> CurrentTrace = new();

    private readonly ILogger _logger;
    private readonly bool _verbose;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly AbapTrace? _previous;
    private readonly ManualResetEventSlim? _stop;
    private readonly Thread? _watchdog;
    private volatile string _phase = "";
    private volatile string _item = "";
    private volatile string _file = "";
    private volatile string _detail = "";
    private volatile int _index;
    private volatile int _total;
    private volatile int _row;
    private long _stepStart;
    private long _stepId;

    private AbapTrace(ILogger logger, bool verbose, TimeSpan? slow)
    {
        _logger = logger;
        _verbose = verbose;
        _previous = CurrentTrace.Value;
        CurrentTrace.Value = this;
        if (slow is { } threshold && threshold > TimeSpan.Zero)
        {
            _stop = new ManualResetEventSlim();
            _watchdog = new Thread(() => Watch(threshold)) { IsBackground = true, Name = "scip-abap watchdog" };
            _watchdog.Start();
        }
    }

    /// <summary>
    /// Starts tracing the current run when <paramref name="verbose"/> is set or a <paramref name="watchdog"/> threshold is given
    /// (verbose without a threshold watches with 10 seconds); returns null, and traces nothing, otherwise. Dispose to stop.
    /// </summary>
    /// <param name="logger">Where trace output goes.</param>
    /// <param name="verbose">Log every phase, object and file as it starts (at <see cref="LogLevel.Debug"/>).</param>
    /// <param name="watchdog">Report any step that runs longer than this (at <see cref="LogLevel.Warning"/>).</param>
    public static AbapTrace? Start(ILogger logger, bool verbose, TimeSpan? watchdog)
    {
        ArgumentNullException.ThrowIfNull(logger);
        if (!verbose && watchdog is null)
        {
            return null;
        }

        return new AbapTrace(logger, verbose, watchdog ?? TimeSpan.FromSeconds(10));
    }

    /// <summary>Whether the current run is traced (callers can skip building descriptions when not).</summary>
    public static bool Enabled => CurrentTrace.Value != null;

    /// <summary>Whether the current run logs every step.</summary>
    public static bool Verbose => CurrentTrace.Value?._verbose ?? false;

    /// <summary>Whether <c>SCIP_ABAP_TRACE</c> asks for verbose tracing.</summary>
    public static bool VerboseFromEnvironment =>
        Environment.GetEnvironmentVariable("SCIP_ABAP_TRACE") is "1" or "true";

    /// <summary>The watchdog threshold from <c>SCIP_ABAP_WATCHDOG</c> (seconds), if set.</summary>
    public static TimeSpan? WatchdogFromEnvironment =>
        int.TryParse(Environment.GetEnvironmentVariable("SCIP_ABAP_WATCHDOG"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var s) && s > 0
            ? TimeSpan.FromSeconds(s)
            : null;

    /// <summary>A new top-level phase; clears item, file and row.</summary>
    public static void Phase(string phase)
    {
        if (CurrentTrace.Value is { } t)
        {
            t.SetPhase(phase);
        }
    }

    /// <summary>
    /// A new top-level phase, from an interpolated string (<c>$"read files ({count})"</c>) that is only formatted, and whose
    /// arguments are only evaluated, while the run is traced.
    /// </summary>
    public static void Phase(ref AbapTraceText phase)
    {
        if (phase.Enabled && CurrentTrace.Value is { } t)
        {
            t.SetPhase(phase.ToStringAndClear());
        }
    }

    /// <summary>The item (e.g. <c>CLAS ZCL_FOO</c>) the current phase works on, at <paramref name="index"/> of <paramref name="total"/>; clears file and row.</summary>
    public static void Item(string item, int index = 0, int total = 0)
    {
        if (CurrentTrace.Value is { } t)
        {
            t.SetItem(item, index, total);
        }
    }

    /// <summary>
    /// The item the current phase works on, from an interpolated string (<c>$"{type} {name}"</c>) that is only formatted, and
    /// whose arguments are only evaluated, while the run is traced; at <paramref name="index"/> of <paramref name="total"/>.
    /// </summary>
    public static void Item(ref AbapTraceText item, int index = 0, int total = 0)
    {
        if (item.Enabled && CurrentTrace.Value is { } t)
        {
            t.SetItem(item.ToStringAndClear(), index, total);
        }
    }

    /// <summary>The file within the current item; clears the row.</summary>
    public static void File(string file)
    {
        if (CurrentTrace.Value is not { } t)
        {
            return;
        }

        t._file = file;
        t._detail = "";
        t._row = 0;
        t.NewStep();
        t.StepStarted();
    }

    /// <summary>A sub-step (lexing, statements, structure, …) of the current file or item; reported, not logged.</summary>
    public static void Detail(string detail)
    {
        if (CurrentTrace.Value is { } t)
        {
            t._detail = detail;
        }
    }

    /// <summary>The source row being worked on: hot path, a volatile write when tracing.</summary>
    public static void Row(int row)
    {
        if (CurrentTrace.Value is { } t)
        {
            t._row = row;
        }
    }

    /// <summary>Describes where the run is right now: <c>phase | item (i/n) | file f:row | detail</c>.</summary>
    public string Current()
    {
        var text = new DefaultInterpolatedStringHandler(0, 0, CultureInfo.InvariantCulture);
        text.AppendLiteral(_phase);
        if (_item.Length > 0)
        {
            text.AppendLiteral(" | ");
            AppendItem(ref text);
        }

        var row = _row;
        if (_file.Length > 0)
        {
            text.AppendLiteral(" | file ");
            text.AppendLiteral(_file);
            if (row > 0)
            {
                text.AppendLiteral(":");
                text.AppendFormatted(row);
            }
        }
        else if (row > 0)
        {
            text.AppendLiteral(" | row ");
            text.AppendFormatted(row);
        }

        if (_detail.Length > 0)
        {
            text.AppendLiteral(" | ");
            text.AppendLiteral(_detail);
        }

        return text.ToStringAndClear();
    }

    /// <summary>Stops the watchdog and ends tracing of this run.</summary>
    public void Dispose()
    {
        if (CurrentTrace.Value == this)
        {
            CurrentTrace.Value = _previous;
        }

        if (_stop != null)
        {
            _stop.Set();
            _watchdog!.Join();
            _stop.Dispose();
        }
    }

    // Reports a step once it has run longer than slow, then again each time its run time doubles: SLOW while it still moves
    // on to other rows, STILL when it is on the same row as at the last report.
    private void Watch(TimeSpan slow)
    {
        var tick = TimeSpan.FromSeconds(Math.Clamp(slow.TotalSeconds / 2, 0.5, 5));
        long seenId = -1;
        var reportedRow = -1;
        var next = slow;
        while (!_stop!.Wait(tick))
        {
            var id = Interlocked.Read(ref _stepId);
            if (id != seenId)
            {
                seenId = id;
                reportedRow = -1;
                next = slow;
                continue;
            }

            var running = TimeSpan.FromTicks(_clock.Elapsed.Ticks - Interlocked.Read(ref _stepStart));
            if (running < next)
            {
                continue;
            }

            var row = _row;
            LogSlow(_logger, Elapsed(), row == reportedRow ? "STILL" : "SLOW", running.TotalSeconds, Current());
            reportedRow = row;
            next = running * 2;
        }
    }

    private void SetPhase(string phase)
    {
        _phase = phase;
        _item = _file = _detail = "";
        _index = _total = _row = 0;
        NewStep();
        StepStarted();
    }

    private void SetItem(string item, int index, int total)
    {
        _item = item;
        _index = index;
        _total = total;
        _file = _detail = "";
        _row = 0;
        NewStep();
        StepStarted();
    }

    private void NewStep()
    {
        Interlocked.Exchange(ref _stepStart, _clock.Elapsed.Ticks);
        Interlocked.Increment(ref _stepId);
    }

    // "item" or "item (index/total)", formatted into the caller's buffer
    private void AppendItem(ref DefaultInterpolatedStringHandler text)
    {
        text.AppendLiteral(_item);
        var total = _total;
        if (total > 0)
        {
            text.AppendLiteral(" (");
            text.AppendFormatted(_index);
            text.AppendLiteral("/");
            text.AppendFormatted(total);
            text.AppendLiteral(")");
        }
    }

    // verbose: the step that just started, as "phase", "phase: item (i/n)" or "phase: item (i/n) file f", built in one buffer
    private void StepStarted()
    {
        if (!_verbose || !_logger.IsEnabled(LogLevel.Debug))
        {
            return;
        }

        var elapsed = Elapsed();
        var text = new DefaultInterpolatedStringHandler(0, 0, CultureInfo.InvariantCulture);
        text.AppendLiteral(_phase);
        if (_item.Length > 0)
        {
            text.AppendLiteral(": ");
            AppendItem(ref text);
            if (_file.Length > 0)
            {
                text.AppendLiteral(" file ");
                text.AppendLiteral(_file);
            }
        }

        var step = text.ToStringAndClear();
        LogStep(_logger, elapsed, step);
    }

    private string Elapsed() => _clock.Elapsed.ToString(@"hh\:mm\:ss\.f", CultureInfo.InvariantCulture);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[abap-trace {Elapsed}] {Step}")]
    private static partial void LogStep(ILogger logger, string elapsed, string step);

    [LoggerMessage(Level = LogLevel.Warning, Message = "[abap-trace {Elapsed}] {Kind} for {Seconds:F0}s: {Where}")]
    private static partial void LogSlow(ILogger logger, string elapsed, string kind, double seconds, string where);
}

/// <summary>
/// Interpolated string handler for <see cref="AbapTrace.Phase(ref AbapTraceText)"/> and <see cref="AbapTrace.Item(ref AbapTraceText, int, int)"/>:
/// while the current run is not traced the compiler skips every append, so neither the text nor its arguments are evaluated
/// and nothing is allocated; while it is, the text is formatted once into a pooled buffer, without intermediate strings.
/// </summary>
[InterpolatedStringHandler]
public ref struct AbapTraceText
{
    private DefaultInterpolatedStringHandler _text;

    /// <summary>Called by the compiler; <paramref name="enabled"/> tells it whether to append the parts at all.</summary>
    public AbapTraceText(int literalLength, int formattedCount, out bool enabled)
    {
        enabled = AbapTrace.Enabled;
        Enabled = enabled;
        _text = enabled ? new DefaultInterpolatedStringHandler(literalLength, formattedCount, CultureInfo.InvariantCulture) : default;
    }

    /// <summary>Whether the run is traced, i.e. the text was formatted.</summary>
    public bool Enabled { get; }

    /// <summary>Called by the compiler for the literal parts.</summary>
    public void AppendLiteral(string value) => _text.AppendLiteral(value);

    /// <summary>Called by the compiler for a hole.</summary>
    public void AppendFormatted<T>(T value) => _text.AppendFormatted(value);

    /// <summary>Called by the compiler for a hole with a format (<c>{x:F2}</c>).</summary>
    public void AppendFormatted<T>(T value, string? format) => _text.AppendFormatted(value, format);

    /// <summary>Called by the compiler for a string hole (no boxing, no copy).</summary>
    public void AppendFormatted(string? value) => _text.AppendFormatted(value);

    /// <summary>Called by the compiler for a span hole.</summary>
    public void AppendFormatted(ReadOnlySpan<char> value) => _text.AppendFormatted(value);

    /// <summary>The formatted text; returns the pooled buffer.</summary>
    internal string ToStringAndClear() => Enabled ? _text.ToStringAndClear() : "";
}

/// <summary>An <see cref="ILogger"/> that writes every message to a <see cref="TextWriter"/> (stderr for the CLI).</summary>
internal sealed class TextWriterLogger(TextWriter writer, LogLevel minimum = LogLevel.Trace) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= minimum && logLevel != LogLevel.None;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(formatter);
        writer.WriteLine(exception == null ? formatter(state, exception) : formatter(state, exception) + Environment.NewLine + exception);
    }
}

/// <summary>Hands each log line to <see cref="IIndexingProgress.Message"/>: the default when the host passed no logger, so trace output reaches the host's log.</summary>
internal sealed class ProgressLogger(IIndexingProgress progress) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(formatter);
        var message = formatter(state, exception);

        progress.Message(exception is null ? message : message + ": " + exception.Message);
    }
}
