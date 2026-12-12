namespace Aarkam.Exceptions;

/// <summary>
/// Base class for failures in the application layer (use cases, command and query handlers),
/// such as a rejected request or a missing precondition that is not a domain rule.
/// </summary>
/// <remarks>
/// Named with the <c>Aarkam</c> prefix to avoid confusion with <see cref="System.ApplicationException"/>.
/// </remarks>
public abstract class AarkamApplicationException : AarkamException
{
    /// <summary>Initializes a new instance with the default message and <see cref="AarkamErrorCodes.Application"/>.</summary>
    protected AarkamApplicationException()
        : base(DefaultMessage, AarkamErrorCodes.Application)
    {
    }

    /// <summary>Initializes a new instance with a message and <see cref="AarkamErrorCodes.Application"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    protected AarkamApplicationException(string message)
        : base(message, AarkamErrorCodes.Application)
    {
    }

    /// <summary>Initializes a new instance with a message, an inner exception and <see cref="AarkamErrorCodes.Application"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    protected AarkamApplicationException(string message, Exception? innerException)
        : base(message, AarkamErrorCodes.Application, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.Application"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    protected AarkamApplicationException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, string.IsNullOrWhiteSpace(errorCode) ? AarkamErrorCodes.Application : errorCode, severity, innerException)
    {
    }

    private const string DefaultMessage = "The request could not be completed.";
}
