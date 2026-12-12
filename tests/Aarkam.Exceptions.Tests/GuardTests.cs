namespace Aarkam.Exceptions.Tests;

public class GuardTests
{
    [Fact]
    public void Against_true_throws_invalid_operation_with_defaults()
    {
        var ex = Assert.Throws<DomainInvalidOperationException>(() => Guard.Against(true, "Invalid."));
        Assert.Equal("Invalid.", ex.Message);
        Assert.Equal(AarkamErrorCodes.GuardViolation, ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Error, ex.Severity);
    }

    [Theory]
    [InlineData("ERR_A", ExceptionSeverity.Warning)]
    [InlineData("ERR_B", ExceptionSeverity.Critical)]
    public void Against_true_passes_code_and_severity(string code, ExceptionSeverity severity)
    {
        var ex = Assert.Throws<DomainInvalidOperationException>(() => Guard.Against(true, "m", code, severity));
        Assert.Equal(code, ex.ErrorCode);
        Assert.Equal(severity, ex.Severity);
    }

    [Fact]
    public void Against_false_does_not_throw()
    {
        Guard.Against(false, "never");
    }

    [Fact]
    public void Against_interpolated_message_is_formatted_on_failure()
    {
        var id = 42;
        var ex = Assert.Throws<DomainInvalidOperationException>(() => Guard.Against(true, $"Order {id} is locked."));
        Assert.Equal("Order 42 is locked.", ex.Message);
    }

#if !TESTS_NETSTANDARD_BUILD
    [Fact]
    public void Against_interpolated_message_is_not_evaluated_when_passing()
    {
        var calls = 0;
        int Count() => ++calls;

        Guard.Against(false, $"value {Count()}");

        Assert.Equal(0, calls);
    }
#endif

    [Fact]
    public void Against_factory_throws_the_created_exception()
    {
        var ex = Assert.Throws<DomainConflictException>(() =>
            Guard.Against(true, static () => new DomainConflictException("taken")));
        Assert.Equal("taken", ex.Message);

        Guard.Against(false, static () => new DomainConflictException("never"));
    }

    [Fact]
    public void Against_state_factory_passes_state()
    {
        var ex = Assert.Throws<EntityNotFoundException>(() =>
            Guard.Against(true, 7, static id => EntityNotFoundException.For<Order>(id)));
        Assert.Equal(7, ex.EntityId);
    }

    [Fact]
    public void Against_factory_null_throws_ArgumentNullException_only_on_failure()
    {
        Guard.Against<Exception>(false, null!);
        Assert.Throws<ArgumentNullException>(() => Guard.Against<Exception>(true, null!));
    }

    [Fact]
    public void CheckRule_broken_throws_with_rule_metadata()
    {
        var rule = new CriticalRule();
        var ex = Assert.Throws<BusinessRuleValidationException>(() => Guard.CheckRule(rule));
        Assert.Same(rule, ex.BrokenRule);
        Assert.Equal("ERR_CRITICAL", ex.ErrorCode);
    }

    [Fact]
    public void CheckRule_valid_does_not_throw_and_null_throws()
    {
        Guard.CheckRule(new Rule(false));
        Assert.Equal("rule", Assert.Throws<ArgumentNullException>(() => Guard.CheckRule(null!)).ParamName);
    }

    [Fact]
    public void AgainstNull_captures_parameter_name_and_returns_value()
    {
        object? customerName = null;
        var ex = Assert.Throws<ArgumentNullException>(() => Guard.AgainstNull(customerName));
        Assert.Equal("customerName", ex.ParamName);

        var value = new object();
        Assert.Same(value, Guard.AgainstNull(value));
        Assert.Equal(5, Guard.AgainstNull<int?>(5));
    }

    [Fact]
    public void AgainstNull_explicit_name_wins()
    {
        Assert.Equal("custom", Assert.Throws<ArgumentNullException>(() => Guard.AgainstNull<string>(null, "custom")).ParamName);
    }

    [Theory]
    [InlineData("")]
    public void AgainstNullOrEmpty_rejects_empty(string value)
    {
        Assert.Equal("value", Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrEmpty(value)).ParamName);
    }

    [Fact]
    public void AgainstNullOrEmpty_rejects_null_and_allows_white_space()
    {
        Assert.Throws<ArgumentNullException>(() => Guard.AgainstNullOrEmpty(null));
        Assert.Equal("  ", Guard.AgainstNullOrEmpty("  "));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void AgainstNullOrWhiteSpace_rejects_blank(string value)
    {
        Assert.Equal("value", Assert.Throws<ArgumentException>(() => Guard.AgainstNullOrWhiteSpace(value)).ParamName);
    }

    [Fact]
    public void AgainstNullOrWhiteSpace_rejects_null_and_returns_value()
    {
        Assert.Throws<ArgumentNullException>(() => Guard.AgainstNullOrWhiteSpace(null));
        Assert.Equal(" a ", Guard.AgainstNullOrWhiteSpace(" a "));
    }

    [Fact]
    public void AgainstNegative_covers_all_overloads()
    {
        var amount = -1;
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(amount));
        Assert.Equal("amount", ex.ParamName);
        Assert.Equal(-1, ex.ActualValue);

        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(long.MinValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-0.01m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegative(-0.5d));

        Assert.Equal(0, Guard.AgainstNegative(0));
        Assert.Equal(0L, Guard.AgainstNegative(0L));
        Assert.Equal(0m, Guard.AgainstNegative(0m));
        Assert.Equal(0d, Guard.AgainstNegative(0d));
    }

    [Fact]
    public void AgainstNegativeOrZero_covers_all_overloads()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegativeOrZero(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegativeOrZero(0L));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegativeOrZero(0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstNegativeOrZero(-1d));

        Assert.Equal(1, Guard.AgainstNegativeOrZero(1));
        Assert.Equal(long.MaxValue, Guard.AgainstNegativeOrZero(long.MaxValue));
        Assert.Equal(0.01m, Guard.AgainstNegativeOrZero(0.01m));
        Assert.Equal(0.5d, Guard.AgainstNegativeOrZero(0.5d));
    }

    [Theory]
    [InlineData(-1, 0, 10)]
    [InlineData(11, 0, 10)]
    [InlineData(int.MinValue, 0, 100)]
    public void AgainstOutOfRange_rejects_outside(int value, int min, int max)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstOutOfRange(value, min, max));
        Assert.Equal("value", ex.ParamName);
        Assert.Equal(value, ex.ActualValue);
        Assert.Contains($"between {min} and {max}", ex.Message);
    }

    [Theory]
    [InlineData(0, 0, 10)]
    [InlineData(10, 0, 10)]
    [InlineData(-20, -20, 20)]
    public void AgainstOutOfRange_allows_inclusive_bounds(int value, int min, int max)
    {
        Assert.Equal(value, Guard.AgainstOutOfRange(value, min, max));
    }

    [Fact]
    public void AgainstOutOfRange_works_for_any_comparable()
    {
        var day = new DateTime(2026, 12, 12);
        Assert.Equal(day, Guard.AgainstOutOfRange(day, day.AddDays(-1), day.AddDays(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.AgainstOutOfRange(2.5m, 0m, 1m));
    }

    [Fact]
    public void Passing_guards_allocate_nothing()
    {
        var value = new object();
        const string text = "abc";
        var rule = new Rule(false);

        void RunAll(int i)
        {
            Guard.Against(false, "constant message");
#if !TESTS_NETSTANDARD_BUILD
            Guard.Against(false, $"interpolated {i} {value}");
#endif
            Guard.Against(false, static () => new DomainConflictException("never"));
            Guard.Against(false, i, static n => EntityNotFoundException.For<Order>(n));
            Guard.AgainstNull(value);
            Guard.AgainstNullOrWhiteSpace(text);
            Guard.AgainstNegative(i);
            Guard.AgainstNegativeOrZero(i + 1L);
            Guard.AgainstOutOfRange(i, 0, int.MaxValue);
            Guard.CheckRule(rule);
        }

        for (var i = 0; i < 1_000; i++)
        {
            RunAll(i); // warm up and let tiering settle
        }

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10_000; i++)
        {
            RunAll(i);
        }

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated);
    }
}
