namespace Aarkam.Exceptions;

/// <summary>
/// How serious an error is for operations. Use it to pick a log level or decide whether to alert.
/// </summary>
/// <remarks>
/// Values are explicit and stable: they may be stored or sent over the wire. Severity says nothing
/// about the HTTP status; use <see cref="ErrorKind"/> for that.
/// </remarks>
public enum ExceptionSeverity
{
    /// <summary>An expected failure such as invalid input. Log as a warning; do not alert.</summary>
    Warning = 0,

    /// <summary>A normal business or application failure. Log as an error.</summary>
    Error = 1,

    /// <summary>A failure that needs attention now, such as a concurrency race or corrupt state. Log as critical and alert.</summary>
    Critical = 2,
}
