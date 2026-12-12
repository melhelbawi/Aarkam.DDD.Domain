namespace Aarkam.Exceptions;

/// <summary>
/// Base class for technical failures outside the domain: databases, storage, messaging and external services.
/// </summary>
/// <remarks>
/// Wrap the original exception as <see cref="Exception.InnerException"/> so the root cause is kept.
/// <see cref="AarkamException.Kind"/> is <see cref="ErrorKind.Failure"/>, so handlers treat these as server errors
/// and should not expose <see cref="Exception.Message"/> to clients.
/// </remarks>
public abstract class InfrastructureException : AarkamException
{
    /// <summary>Initializes a new instance with the default message and <see cref="AarkamErrorCodes.Infrastructure"/>.</summary>
    protected InfrastructureException()
        : base(DefaultMessage, AarkamErrorCodes.Infrastructure)
    {
    }

    /// <summary>Initializes a new instance with a message and <see cref="AarkamErrorCodes.Infrastructure"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    protected InfrastructureException(string message)
        : base(message, AarkamErrorCodes.Infrastructure)
    {
    }

    /// <summary>Initializes a new instance with a message, an inner exception and <see cref="AarkamErrorCodes.Infrastructure"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    protected InfrastructureException(string message, Exception? innerException)
        : base(message, AarkamErrorCodes.Infrastructure, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.Infrastructure"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    protected InfrastructureException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, string.IsNullOrWhiteSpace(errorCode) ? AarkamErrorCodes.Infrastructure : errorCode, severity, innerException)
    {
    }

    private const string DefaultMessage = "A technical failure occurred.";
}
