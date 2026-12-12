namespace Aarkam.Exceptions;

/// <summary>
/// The root of every Aarkam exception. Carries a machine-readable <see cref="ErrorCode"/>,
/// a <see cref="Severity"/>, an <see cref="ErrorKind"/> and contextual <see cref="Details"/>.
/// </summary>
/// <remarks>
/// Derive from a layer base instead of this class when one fits:
/// <see cref="DomainException"/>, <see cref="AarkamApplicationException"/> or <see cref="InfrastructureException"/>.
/// </remarks>
public abstract class AarkamException : Exception
{
    private static readonly IReadOnlyDictionary<string, object?> NoDetails = new Dictionary<string, object?>(0);

    private Dictionary<string, object?>? _details;

    /// <summary>Initializes a new instance with the default message and <see cref="AarkamErrorCodes.General"/>.</summary>
    protected AarkamException()
    {
        ErrorCode = AarkamErrorCodes.General;
        Severity = ExceptionSeverity.Error;
    }

    /// <summary>Initializes a new instance with a message and <see cref="AarkamErrorCodes.General"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    protected AarkamException(string message)
        : this(message, AarkamErrorCodes.General, ExceptionSeverity.Error, innerException: null)
    {
    }

    /// <summary>Initializes a new instance with a message, an inner exception and <see cref="AarkamErrorCodes.General"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    protected AarkamException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.General, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.General"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    protected AarkamException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? AarkamErrorCodes.General : errorCode!;
        Severity = severity;
    }

    /// <summary>Gets the stable, machine-readable error code, for example <c>ERR_ENTITY_NOT_FOUND</c>.</summary>
    public string ErrorCode { get; }

    /// <summary>Gets how serious the failure is.</summary>
    public ExceptionSeverity Severity { get; }

    /// <summary>Gets what kind of failure this is. Override it in a derived type; the default is <see cref="ErrorKind.Failure"/>.</summary>
    public virtual ErrorKind Kind => ErrorKind.Failure;

    /// <summary>Gets the contextual values attached with <see cref="AarkamExceptionExtensions.WithDetail{TException}"/>.</summary>
    /// <remarks>
    /// The same values are mirrored into <see cref="Exception.Data"/>, so loggers and APM tools that read
    /// <c>Data</c> see them without extra code. Keep values to strings, numbers, booleans, GUIDs and dates:
    /// they serialize everywhere, including Native AOT apps with source-generated JSON.
    /// Never attach secrets or personal data.
    /// </remarks>
    public IReadOnlyDictionary<string, object?> Details => _details ?? NoDetails;

    internal void SetDetail(string key, object? value)
    {
        (_details ??= new Dictionary<string, object?>(StringComparer.Ordinal))[key] = value;
        Data[key] = value;
    }
}
