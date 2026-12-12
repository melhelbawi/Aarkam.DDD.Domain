namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when one or more validation rules fail. Reports every failure at once.
/// </summary>
/// <remarks>
/// Default code <see cref="AarkamErrorCodes.DomainValidation"/>, kind <see cref="ErrorKind.Validation"/>, severity <see cref="ExceptionSeverity.Warning"/>.
/// </remarks>
#pragma warning disable CA1032 // Errors are the point of this exception; every constructor requires them.
public class DomainValidationException : DomainException
#pragma warning restore CA1032
{
    private const string DefaultMessage = "One or more validation errors occurred.";

    /// <summary>Initializes a new instance with a set of validation failures.</summary>
    /// <param name="errors">The failures. Copied, so later changes to the source do not leak in.</param>
    /// <param name="message">A summary message.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.DomainValidation"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <exception cref="ArgumentNullException"><paramref name="errors"/> is null.</exception>
    public DomainValidationException(
        IEnumerable<DomainValidationError> errors,
        string message = DefaultMessage,
        string? errorCode = AarkamErrorCodes.DomainValidation,
        ExceptionSeverity severity = ExceptionSeverity.Warning)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.DomainValidation), severity)
    {
        Errors = Guard.AgainstNull(errors).ToArray();
        this.WithDetail(AarkamDetailKeys.ErrorsCount, Errors.Count);
    }

    /// <summary>Initializes a new instance with a single validation failure.</summary>
    /// <param name="propertyName">The property that failed validation.</param>
    /// <param name="errorMessage">Why it failed. Also used as the exception message.</param>
    /// <param name="errorCode">A stable code for both the failure and the exception. Null falls back to <see cref="AarkamErrorCodes.DomainValidation"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    public DomainValidationException(
        string propertyName,
        string errorMessage,
        string? errorCode = null,
        ExceptionSeverity severity = ExceptionSeverity.Warning)
        : this([new DomainValidationError(propertyName, errorMessage, errorCode)], errorMessage, errorCode, severity)
    {
    }

    /// <summary>Gets the validation failures.</summary>
    public IReadOnlyList<DomainValidationError> Errors { get; }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.Validation;
}
