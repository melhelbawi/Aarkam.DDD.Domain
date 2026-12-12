namespace Aarkam.Exceptions;

/// <summary>
/// Base class for failures of business rules inside the domain model.
/// </summary>
/// <remarks>
/// Domain exceptions describe business outcomes, not technical faults: they are safe to map to a
/// client response. Technical faults belong in <see cref="InfrastructureException"/>.
/// </remarks>
public abstract class DomainException : AarkamException
{
    /// <summary>Initializes a new instance with the default message and <see cref="AarkamErrorCodes.Domain"/>.</summary>
    protected DomainException()
        : base(DefaultMessage, AarkamErrorCodes.Domain)
    {
    }

    /// <summary>Initializes a new instance with a message and <see cref="AarkamErrorCodes.Domain"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    protected DomainException(string message)
        : base(message, AarkamErrorCodes.Domain)
    {
    }

    /// <summary>Initializes a new instance with a message, an inner exception and <see cref="AarkamErrorCodes.Domain"/>.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    protected DomainException(string message, Exception? innerException)
        : base(message, AarkamErrorCodes.Domain, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.Domain"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    protected DomainException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, string.IsNullOrWhiteSpace(errorCode) ? AarkamErrorCodes.Domain : errorCode, severity, innerException)
    {
    }

    private const string DefaultMessage = "A domain rule was violated.";
}
