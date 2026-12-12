using Aarkam.Exceptions;

var failures = 0;

void Expect<TException>(Action action, Func<TException, bool> check, string name)
    where TException : Exception
{
    try
    {
        action();
        Console.WriteLine($"FAIL {name}: nothing thrown");
        failures++;
    }
    catch (TException ex) when (check(ex))
    {
        Console.WriteLine($"ok   {name}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FAIL {name}: {ex.GetType().Name} {ex.Message}");
        failures++;
    }
}

var orderId = 42;
Expect<DomainInvalidOperationException>(() => Guard.Against(true, $"Order {orderId} is locked."), e => e.Message == "Order 42 is locked.", "Guard.Against interpolated");
Expect<DomainConflictException>(() => Guard.Against(true, static () => new DomainConflictException("taken")), e => e.Kind == ErrorKind.Conflict, "Guard.Against factory");
Expect<EntityNotFoundException>(() => Guard.Against(true, orderId, static id => EntityNotFoundException.For<Order>(id)), e => e.Details[AarkamDetailKeys.EntityId] as string == "42", "Guard.Against state factory");
Expect<BusinessRuleValidationException>(() => Guard.CheckRule(new AlwaysBroken()), e => e.ErrorCode == "ERR_ALWAYS" && e.Details[AarkamDetailKeys.BrokenRuleType] as string == typeof(AlwaysBroken).FullName, "Guard.CheckRule");
string? missing = null;
Expect<ArgumentNullException>(() => Guard.AgainstNull(missing), e => e.ParamName == "missing", "Guard.AgainstNull");
Expect<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace(" "), e => e.ParamName == "\" \"", "Guard.AgainstNullOrWhiteSpace");
Expect<ArgumentOutOfRangeException>(() => Guard.AgainstOutOfRange(11, 0, 10), e => (int)e.ActualValue! == 11, "Guard.AgainstOutOfRange");
Expect<AggregateConcurrencyException>(() => throw AggregateConcurrencyException.For<Order>("o-1"), e => e.Kind == ErrorKind.Concurrency, "AggregateConcurrencyException");
Expect<DomainValidationException>(() => throw new DomainValidationException([new("Email", "Required")]), e => e.Errors.Count == 1, "DomainValidationException");
Expect<DomainForbiddenException>(() => throw new DomainForbiddenException("no").WithDetail("UserId", "u-1"), e => (string?)e.Data["UserId"] == "u-1", "WithDetail mirrors Data");

Console.WriteLine(failures == 0 ? "AOT smoke test passed." : $"AOT smoke test FAILED ({failures}).");
return failures == 0 ? 0 : 1;

internal sealed class Order;

internal sealed class AlwaysBroken : IBusinessRule
{
    public string Message => "Always broken.";
    public string ErrorCode => "ERR_ALWAYS";
    public bool IsBroken() => true;
}
