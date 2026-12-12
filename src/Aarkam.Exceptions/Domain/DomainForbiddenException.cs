namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when a domain policy forbids the caller from performing an operation.
/// </summary>
/// <remarks>
/// Example: an invoice author trying to approve their own invoice. Authentication failures do not belong here.
/// Default code <see cref="AarkamErrorCodes.DomainForbidden"/>, kind <see cref="ErrorKind.Forbidden"/>, severity <see cref="ExceptionSeverity.Warning"/>.
/// </remarks>
public class DomainForbiddenException : DomainException
{
    private const string DefaultMessage = "This operation is not allowed by domain policy.";

    /// <summary>Initializes a new instance with the default message.</summary>
    public DomainForbiddenException()
        : this(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    public DomainForbiddenException(string message)
        : this(message, AarkamErrorCodes.DomainForbidden)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public DomainForbiddenException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.DomainForbidden, ExceptionSeverity.Warning, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.DomainForbidden"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public DomainForbiddenException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Warning,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.DomainForbidden), severity, innerException)
    {
    }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.Forbidden;
}
