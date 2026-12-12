namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when a domain event that must be present is null. This signals a programming error.
/// </summary>
/// <remarks>
/// Default code <see cref="AarkamErrorCodes.DomainEventNull"/>, kind <see cref="ErrorKind.Failure"/>, severity <see cref="ExceptionSeverity.Critical"/>.
/// </remarks>
public class DomainEventIsNullException : DomainException
{
    private const string DefaultMessage = "A domain event cannot be null.";

    /// <summary>Initializes a new instance with the default message.</summary>
    public DomainEventIsNullException()
        : this(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    public DomainEventIsNullException(string message)
        : this(message, AarkamErrorCodes.DomainEventNull)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public DomainEventIsNullException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.DomainEventNull, ExceptionSeverity.Critical, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.DomainEventNull"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public DomainEventIsNullException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Critical,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.DomainEventNull), severity, innerException)
    {
    }
}
