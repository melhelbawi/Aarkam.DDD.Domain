namespace Aarkam.Exceptions;

/// <summary>
/// One validation failure on a property or part of an aggregate.
/// </summary>
/// <param name="PropertyName">The property or component that failed validation.</param>
/// <param name="ErrorMessage">Why it failed, in plain words.</param>
/// <param name="ErrorCode">An optional stable code, for example for client-side localization.</param>
public sealed record DomainValidationError(string PropertyName, string ErrorMessage, string? ErrorCode = null);
