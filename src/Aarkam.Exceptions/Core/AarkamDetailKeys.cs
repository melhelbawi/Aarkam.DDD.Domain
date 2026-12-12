namespace Aarkam.Exceptions;

/// <summary>
/// Keys this package writes into <see cref="AarkamException.Details"/>.
/// </summary>
public static class AarkamDetailKeys
{
    /// <summary>Full name of the entity type, written by <see cref="EntityNotFoundException"/>.</summary>
    public const string EntityType = "EntityType";

    /// <summary>The entity ID as a string, written by <see cref="EntityNotFoundException"/>.</summary>
    public const string EntityId = "EntityId";

    /// <summary>Full name of the aggregate type, written by <see cref="AggregateConcurrencyException"/>.</summary>
    public const string AggregateType = "AggregateType";

    /// <summary>The aggregate ID, written by <see cref="AggregateConcurrencyException"/>.</summary>
    public const string AggregateId = "AggregateId";

    /// <summary>Full name of the broken rule type, written by <see cref="BusinessRuleValidationException"/>.</summary>
    public const string BrokenRuleType = "BrokenRuleType";

    /// <summary>Number of validation errors, written by <see cref="DomainValidationException"/>.</summary>
    public const string ErrorsCount = "ErrorsCount";
}
