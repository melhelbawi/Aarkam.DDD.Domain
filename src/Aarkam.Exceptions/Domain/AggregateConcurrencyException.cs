namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when an optimistic concurrency check fails: another writer changed the aggregate after it was read.
/// </summary>
/// <remarks>
/// The usual response is to reload the aggregate and retry the command.
/// Default code <see cref="AarkamErrorCodes.ConcurrencyConflict"/>, kind <see cref="ErrorKind.Concurrency"/>, severity <see cref="ExceptionSeverity.Critical"/>.
/// </remarks>
#pragma warning disable CA1032 // The aggregate type and ID are required context; a message-only constructor would hide them.
public class AggregateConcurrencyException : DomainException
#pragma warning restore CA1032
{
    /// <summary>Initializes a new instance with the message "<c>{Type} '{id}' was modified by another operation.</c>"</summary>
    /// <param name="aggregateType">The type of the aggregate.</param>
    /// <param name="aggregateId">The ID of the aggregate.</param>
    /// <exception cref="ArgumentNullException"><paramref name="aggregateType"/> or <paramref name="aggregateId"/> is null.</exception>
    public AggregateConcurrencyException(Type aggregateType, string aggregateId)
        : this(BuildMessage(aggregateType, aggregateId), aggregateType, aggregateId)
    {
    }

    /// <summary>Initializes a new instance with a custom message and every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="aggregateType">The type of the aggregate.</param>
    /// <param name="aggregateId">The ID of the aggregate.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.ConcurrencyConflict"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any, such as a store's concurrency exception.</param>
    /// <exception cref="ArgumentNullException"><paramref name="aggregateType"/> or <paramref name="aggregateId"/> is null.</exception>
    public AggregateConcurrencyException(
        string message,
        Type aggregateType,
        string aggregateId,
        string? errorCode = AarkamErrorCodes.ConcurrencyConflict,
        ExceptionSeverity severity = ExceptionSeverity.Critical,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.ConcurrencyConflict), severity, innerException)
    {
        AggregateType = Guard.AgainstNull(aggregateType);
        AggregateId = Guard.AgainstNull(aggregateId);
        this.WithDetail(AarkamDetailKeys.AggregateType, aggregateType.FullName)
            .WithDetail(AarkamDetailKeys.AggregateId, aggregateId);
    }

    /// <summary>Gets the type of the aggregate.</summary>
    public Type AggregateType { get; }

    /// <summary>Gets the ID of the aggregate.</summary>
    public string AggregateId { get; }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.Concurrency;

    /// <summary>Creates an exception for a <typeparamref name="TAggregate"/> with the given ID.</summary>
    /// <typeparam name="TAggregate">The type of the aggregate.</typeparam>
    /// <param name="aggregateId">The ID of the aggregate.</param>
    /// <returns>A new <see cref="AggregateConcurrencyException"/>.</returns>
    public static AggregateConcurrencyException For<TAggregate>(string aggregateId) => new(typeof(TAggregate), aggregateId);

    private static string BuildMessage(Type aggregateType, string aggregateId)
    {
        Guard.AgainstNull(aggregateType);
        Guard.AgainstNull(aggregateId);
        return $"{aggregateType.Name} '{aggregateId}' was modified by another operation. Reload it and try again.";
    }
}
