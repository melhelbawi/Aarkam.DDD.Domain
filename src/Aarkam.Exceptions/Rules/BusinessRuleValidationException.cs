namespace Aarkam.Exceptions;

/// <summary>
/// Thrown when an <see cref="IBusinessRule"/> is broken. Takes its message, code and severity from the rule.
/// </summary>
/// <remarks>
/// Throw it through <see cref="Guard.CheckRule(IBusinessRule)"/>. Kind <see cref="ErrorKind.Validation"/>.
/// </remarks>
#pragma warning disable CA1032 // The broken rule is required context; a message-only constructor would hide it.
public class BusinessRuleValidationException : DomainException
#pragma warning restore CA1032
{
    private const string FallbackMessage = "A business rule was broken.";

    /// <summary>Initializes a new instance from a broken rule.</summary>
    /// <param name="brokenRule">The rule that is broken.</param>
    /// <exception cref="ArgumentNullException"><paramref name="brokenRule"/> is null.</exception>
    public BusinessRuleValidationException(IBusinessRule brokenRule)
        : base(
            MessageOf(brokenRule),
            ErrorCodeDefaults.OrDefault(brokenRule.ErrorCode, AarkamErrorCodes.BusinessRuleViolation),
            brokenRule.Severity)
    {
        BrokenRule = brokenRule;
        this.WithDetail(AarkamDetailKeys.BrokenRuleType, brokenRule.GetType().FullName);
    }

    /// <summary>Gets the rule that is broken.</summary>
    public IBusinessRule BrokenRule { get; }

    /// <inheritdoc />
    public override ErrorKind Kind => ErrorKind.Validation;

    // Runs first in the base(...) argument list, so a null rule throws ArgumentNullException, not NullReferenceException.
    private static string MessageOf(IBusinessRule brokenRule)
    {
        Guard.AgainstNull(brokenRule);
        return string.IsNullOrWhiteSpace(brokenRule.Message) ? FallbackMessage : brokenRule.Message;
    }
}
