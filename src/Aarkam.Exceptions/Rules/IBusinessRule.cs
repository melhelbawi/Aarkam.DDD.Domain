namespace Aarkam.Exceptions;

/// <summary>
/// A single business rule, kept in its own small, testable class instead of inline <c>if</c> checks.
/// </summary>
/// <remarks>
/// Check a rule with <see cref="Guard.CheckRule(IBusinessRule)"/>. A broken rule throws
/// <see cref="BusinessRuleValidationException"/> carrying this rule's <see cref="ErrorCode"/> and <see cref="Severity"/>.
/// </remarks>
/// <example>
/// <code>
/// public sealed class OrderMustBePendingRule(Order order) : IBusinessRule
/// {
///     public bool IsBroken() => order.Status != OrderStatus.Pending;
///     public string Message => "Only pending orders can be changed.";
///     public string ErrorCode => OrderErrorCodes.OrderNotPending;
/// }
/// </code>
/// </example>
public interface IBusinessRule
{
    /// <summary>Gets why the rule is broken, in plain words.</summary>
    string Message { get; }

    /// <summary>Gets the stable, machine-readable code for this rule, for example <c>ERR_ORDER_NOT_PENDING</c>.</summary>
    /// <remarks>Required on purpose: deriving it from the class name would change the public code whenever the class is renamed.</remarks>
    string ErrorCode { get; }

    /// <summary>Gets how serious a violation is. Defaults to <see cref="ExceptionSeverity.Error"/>.</summary>
    ExceptionSeverity Severity => ExceptionSeverity.Error;

    /// <summary>Evaluates the rule against the current state.</summary>
    /// <returns><see langword="true"/> if the rule is broken; otherwise <see langword="false"/>.</returns>
    bool IsBroken();
}
