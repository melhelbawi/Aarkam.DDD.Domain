namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when a requested entity does not exist.
/// </summary>
/// <remarks>
/// Default code <see cref="AarkamErrorCodes.EntityNotFound"/>, kind <see cref="ErrorKind.NotFound"/>, severity <see cref="ExceptionSeverity.Warning"/>.
/// </remarks>
public class EntityNotFoundException : DomainException
{
    private const string DefaultMessage = "The requested entity was not found.";

    /// <summary>Initializes a new instance with the default message.</summary>
    public EntityNotFoundException()
        : this(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    public EntityNotFoundException(string message)
        : this(message, AarkamErrorCodes.EntityNotFound)
    {
    }

    /// <summary>Initializes a new instance with a message and the exception that caused it.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public EntityNotFoundException(string message, Exception? innerException)
        : this(message, AarkamErrorCodes.EntityNotFound, ExceptionSeverity.Warning, innerException)
    {
    }

    /// <summary>Initializes a new instance with every structured value.</summary>
    /// <param name="message">What went wrong, in plain words.</param>
    /// <param name="errorCode">A stable, machine-readable code. Null or blank falls back to <see cref="AarkamErrorCodes.EntityNotFound"/>.</param>
    /// <param name="severity">How serious the failure is.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public EntityNotFoundException(
        string message,
        string? errorCode,
        ExceptionSeverity severity = ExceptionSeverity.Warning,
        Exception? innerException = null)
        : base(message, ErrorCodeDefaults.OrDefault(errorCode, AarkamErrorCodes.EntityNotFound), severity, innerException)
    {
    }

    /// <summary>Initializes a new instance for an entity type and ID, with the message "<c>{Type} '{id}' was not found.</c>"</summary>
    /// <param name="entityType">The type of the missing entity.</param>
    /// <param name="entityId">The ID that was looked up.</param>
    /// <exception cref="ArgumentNullException"><paramref name="entityType"/> or <paramref name="entityId"/> is null.</exception>
    public EntityNotFoundException(Type entityType, object entityId)
        : this(BuildMessage(entityType, entityId))
    {
        EntityType = entityType;
        EntityId = entityId;
        this.WithDetail(AarkamDetailKeys.EntityType, entityType.FullName)
            .WithDetail(AarkamDetailKeys.EntityId, entityId.ToString());
    }

    /// <summary>Gets the type of the missing entity, when known.</summary>
    public Type? EntityType { get; }

    /// <summary>Gets the ID that was looked up, when known.</summary>
    public object? EntityId { get; }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.NotFound;

    /// <summary>Creates an exception for a missing <typeparamref name="TEntity"/>.</summary>
    /// <typeparam name="TEntity">The type of the missing entity.</typeparam>
    /// <param name="entityId">The ID that was looked up.</param>
    /// <returns>A new <see cref="EntityNotFoundException"/>.</returns>
    public static EntityNotFoundException For<TEntity>(object entityId) => new(typeof(TEntity), entityId);

    private static string BuildMessage(Type entityType, object entityId)
    {
        Guard.AgainstNull(entityType);
        Guard.AgainstNull(entityId);
        return $"{entityType.Name} '{entityId}' was not found.";
    }
}
