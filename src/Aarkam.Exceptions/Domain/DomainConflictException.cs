namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when an operation clashes with existing business state.
/// </summary>
/// <remarks>
/// Examples: claiming a voucher that is already used, or booking an overlapping time slot.
/// Default code <see cref="AarkamErrorCodes.DomainConflict"/>, kind <see cref="ErrorKind.Conflict"/>, severity <see cref="ExceptionSeverity.Error"/>.
/// </remarks>
public class DomainConflictException : DomainException
{
    private const string DefaultMessage = "The operation conflicts with the current state.";

    /// <summary>Initializes a new instance with the default message.</summary>
    public DomainConflictException()
        : this(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    public DomainConflictException(string message)
        : this(message, AarkamErrorCodes.DomainConflict)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public DomainConflictException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.DomainConflict, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.DomainConflict"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public DomainConflictException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.DomainConflict), severity, innerException)
    {
    }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.Conflict;
}
