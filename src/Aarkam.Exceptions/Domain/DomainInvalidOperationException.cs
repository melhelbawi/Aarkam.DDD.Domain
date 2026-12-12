namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when a command is not valid for the current state of an aggregate.
/// </summary>
/// <remarks>
/// Example: cancelling an order that has already shipped.
/// Default code <see cref="AarkamErrorCodes.DomainInvalidOperation"/>, kind <see cref="ErrorKind.InvalidOperation"/>, severity <see cref="ExceptionSeverity.Error"/>.
/// </remarks>
public class DomainInvalidOperationException : DomainException
{
    private const string DefaultMessage = "The operation is not valid in the current state.";

    /// <summary>Initializes a new instance with the default message.</summary>
    public DomainInvalidOperationException()
        : this(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    public DomainInvalidOperationException(string message)
        : this(message, AarkamErrorCodes.DomainInvalidOperation)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public DomainInvalidOperationException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.DomainInvalidOperation, ExceptionSeverity.Error, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.DomainInvalidOperation"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public DomainInvalidOperationException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Error,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.DomainInvalidOperation), severity, innerException)
    {
    }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.InvalidOperation;
}
