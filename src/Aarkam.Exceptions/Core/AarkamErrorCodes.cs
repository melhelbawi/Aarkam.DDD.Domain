namespace Aarkam.Exceptions;

/// <summary>
/// The error codes used by this package. Codes are public API: never change a published value.
/// </summary>
/// <remarks>
/// Define your own codes the same way, in your own static class (for example <c>OrderErrorCodes</c>).
/// </remarks>
public static class AarkamErrorCodes
{
    /// <summary>Default code of <see cref="AarkamException"/>.</summary>
    public const string General = "AARKAM_ERROR";

    /// <summary>Default code of <see cref="DomainException"/>.</summary>
    public const string Domain = "DOMAIN_ERROR";

    /// <summary>Default code of <see cref="AarkamApplicationException"/>.</summary>
    public const string Application = "APPLICATION_ERROR";

    /// <summary>Default code of <see cref="InfrastructureException"/>.</summary>
    public const string Infrastructure = "INFRASTRUCTURE_ERROR";

    /// <summary>Default code of <see cref="DomainConflictException"/>.</summary>
    public const string DomainConflict = "ERR_DOMAIN_CONFLICT";

    /// <summary>Default code of <see cref="DomainForbiddenException"/>.</summary>
    public const string DomainForbidden = "ERR_DOMAIN_FORBIDDEN";

    /// <summary>Default code of <see cref="DomainInvalidOperationException"/>.</summary>
    public const string DomainInvalidOperation = "ERR_DOMAIN_INVALID_OPERATION";

    /// <summary>Default code of <see cref="DomainEventIsNullException"/>.</summary>
    public const string DomainEventNull = "ERR_DOMAIN_EVENT_NULL";

    /// <summary>Default code of <see cref="DomainValidationException"/>.</summary>
    public const string DomainValidation = "ERR_DOMAIN_VALIDATION";

    /// <summary>Default code of <see cref="AggregateConcurrencyException"/>.</summary>
    public const string ConcurrencyConflict = "ERR_CONCURRENCY_CONFLICT";

    /// <summary>Fallback code of <see cref="BusinessRuleValidationException"/> when the rule has none.</summary>
    public const string BusinessRuleViolation = "ERR_BUSINESS_RULE_VIOLATION";

    /// <summary>Default code of <see cref="EntityNotFoundException"/>.</summary>
    public const string EntityNotFound = "ERR_ENTITY_NOT_FOUND";

    /// <summary>Default code of <see cref="Guard.Against(bool, string, string, ExceptionSeverity)"/>.</summary>
    public const string GuardViolation = "ERR_GUARD_VIOLATION";
}

internal static class ErrorCodeDefaults
{
    public static string OrDefault(string? errorCode, string fallback) =>
        string.IsNullOrWhiteSpace(errorCode) ? fallback : errorCode!;
}
