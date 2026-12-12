namespace Aarkam.Exceptions.Tests;

public class DomainExceptionTests
{
    public static TheoryData<DomainException, string, ErrorKind, ExceptionSeverity> Defaults => new()
    {
        { new DomainConflictException("m"), AarkamErrorCodes.DomainConflict, ErrorKind.Conflict, ExceptionSeverity.Error },
        { new DomainForbiddenException("m"), AarkamErrorCodes.DomainForbidden, ErrorKind.Forbidden, ExceptionSeverity.Warning },
        { new DomainInvalidOperationException("m"), AarkamErrorCodes.DomainInvalidOperation, ErrorKind.InvalidOperation, ExceptionSeverity.Error },
        { new DomainEventIsNullException("m"), AarkamErrorCodes.DomainEventNull, ErrorKind.Failure, ExceptionSeverity.Critical },
        { new EntityNotFoundException("m"), AarkamErrorCodes.EntityNotFound, ErrorKind.NotFound, ExceptionSeverity.Warning },
        { new DomainValidationException("Name", "m"), AarkamErrorCodes.DomainValidation, ErrorKind.Validation, ExceptionSeverity.Warning },
        { new AggregateConcurrencyException(typeof(Order), "o-1"), AarkamErrorCodes.ConcurrencyConflict, ErrorKind.Concurrency, ExceptionSeverity.Critical },
        { new BusinessRuleValidationException(new Rule(true)), "ERR_RULE", ErrorKind.Validation, ExceptionSeverity.Error },
    };

    [Theory]
    [MemberData(nameof(Defaults))]
    public void Leaf_exceptions_have_documented_defaults(DomainException ex, string code, ErrorKind kind, ExceptionSeverity severity)
    {
        Assert.Equal(code, ex.ErrorCode);
        Assert.Equal(kind, ex.Kind);
        Assert.Equal(severity, ex.Severity);
    }

    [Fact]
    public void Standard_constructors_exist_and_blank_code_falls_back_to_leaf_default()
    {
        var inner = new InvalidOperationException();

        Assert.False(string.IsNullOrEmpty(new DomainConflictException().Message));
        Assert.Same(inner, new DomainForbiddenException("m", inner).InnerException);
        Assert.Equal(AarkamErrorCodes.DomainInvalidOperation, new DomainInvalidOperationException("m", " ").ErrorCode);
        Assert.Equal(AarkamErrorCodes.EntityNotFound, new EntityNotFoundException("m", null).ErrorCode);
        Assert.Equal("A domain event cannot be null.", new DomainEventIsNullException().Message);
    }

    [Fact]
    public void Custom_code_and_severity_are_kept()
    {
        var ex = new EntityNotFoundException("Customer 42 not found", "CUSTOMER_NOT_FOUND", ExceptionSeverity.Error);
        Assert.Equal("CUSTOMER_NOT_FOUND", ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Error, ex.Severity);
    }

    [Fact]
    public void EntityNotFound_from_type_and_id_sets_properties_message_and_details()
    {
        var id = Guid.NewGuid();
        var ex = new EntityNotFoundException(typeof(Order), id);

        Assert.Equal(typeof(Order), ex.EntityType);
        Assert.Equal(id, ex.EntityId);
        Assert.Equal($"Order '{id}' was not found.", ex.Message);
        Assert.Equal(typeof(Order).FullName, ex.Details[AarkamDetailKeys.EntityType]);
        Assert.Equal(id.ToString(), ex.Details[AarkamDetailKeys.EntityId]);
    }

    [Fact]
    public void EntityNotFound_For_matches_type_constructor()
    {
        var ex = EntityNotFoundException.For<Order>(42);
        Assert.Equal(typeof(Order), ex.EntityType);
        Assert.Equal("Order '42' was not found.", ex.Message);
    }

    [Fact]
    public void EntityNotFound_null_arguments_throw_ArgumentNullException_not_NullReference()
    {
        Assert.Equal("entityType", Assert.Throws<ArgumentNullException>(() => new EntityNotFoundException((Type)null!, 1)).ParamName);
        Assert.Equal("entityId", Assert.Throws<ArgumentNullException>(() => new EntityNotFoundException(typeof(Order), null!)).ParamName);
    }

    [Fact]
    public void AggregateConcurrency_sets_properties_and_details()
    {
        var ex = AggregateConcurrencyException.For<Order>("o-7");

        Assert.Equal(typeof(Order), ex.AggregateType);
        Assert.Equal("o-7", ex.AggregateId);
        Assert.StartsWith("Order 'o-7' was modified by another operation.", ex.Message);
        Assert.Equal(typeof(Order).FullName, ex.Details[AarkamDetailKeys.AggregateType]);
        Assert.Equal("o-7", ex.Details[AarkamDetailKeys.AggregateId]);
    }

    [Fact]
    public void AggregateConcurrency_custom_message_keeps_inner_and_code()
    {
        var inner = new InvalidOperationException("store");
        var ex = new AggregateConcurrencyException("stale", typeof(Order), "o-1", "ERR_STALE", ExceptionSeverity.Warning, inner);

        Assert.Equal("stale", ex.Message);
        Assert.Equal("ERR_STALE", ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Warning, ex.Severity);
        Assert.Same(inner, ex.InnerException);
    }

    [Fact]
    public void AggregateConcurrency_null_arguments_throw_ArgumentNullException_not_NullReference()
    {
        Assert.Equal("aggregateType", Assert.Throws<ArgumentNullException>(() => new AggregateConcurrencyException(null!, "1")).ParamName);
        Assert.Equal("aggregateId", Assert.Throws<ArgumentNullException>(() => new AggregateConcurrencyException(typeof(Order), null!)).ParamName);
        Assert.Throws<ArgumentNullException>(() => new AggregateConcurrencyException("m", null!, "1"));
    }

    [Fact]
    public void Validation_keeps_all_errors_and_copies_the_source()
    {
        var source = new List<DomainValidationError>
        {
            new("Email", "Email is required.", "ERR_EMAIL_REQUIRED"),
            new("Age", "Must be at least 18."),
        };

        var ex = new DomainValidationException(source);
        source.Clear();

        Assert.Equal(2, ex.Errors.Count);
        Assert.Equal("ERR_EMAIL_REQUIRED", ex.Errors[0].ErrorCode);
        Assert.Null(ex.Errors[1].ErrorCode);
        Assert.Equal(2, ex.Details[AarkamDetailKeys.ErrorsCount]);
        Assert.Equal("One or more validation errors occurred.", ex.Message);
    }

    [Fact]
    public void Validation_single_error_uses_its_message_and_code()
    {
        var ex = new DomainValidationException("Username", "Username is taken.", "ERR_USER_EXISTS");

        var error = Assert.Single(ex.Errors);
        Assert.Equal(new DomainValidationError("Username", "Username is taken.", "ERR_USER_EXISTS"), error);
        Assert.Equal("Username is taken.", ex.Message);
        Assert.Equal("ERR_USER_EXISTS", ex.ErrorCode);
    }

    [Fact]
    public void Validation_null_errors_throw()
    {
        Assert.Throws<ArgumentNullException>(() => new DomainValidationException((IEnumerable<DomainValidationError>)null!));
    }

    [Fact]
    public void BusinessRule_takes_message_code_severity_and_type_from_rule()
    {
        var rule = new CriticalRule();
        var ex = new BusinessRuleValidationException(rule);

        Assert.Same(rule, ex.BrokenRule);
        Assert.Equal(rule.Message, ex.Message);
        Assert.Equal("ERR_CRITICAL", ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Critical, ex.Severity);
        Assert.Equal(typeof(CriticalRule).FullName, ex.Details[AarkamDetailKeys.BrokenRuleType]);
    }

    [Fact]
    public void BusinessRule_blank_code_and_message_fall_back()
    {
        var ex = new BusinessRuleValidationException(new Rule(true, code: " ", message: ""));
        Assert.Equal(AarkamErrorCodes.BusinessRuleViolation, ex.ErrorCode);
        Assert.Equal("A business rule was broken.", ex.Message);
    }

    [Fact]
    public void BusinessRule_null_rule_throws_ArgumentNullException()
    {
        Assert.Equal("brokenRule", Assert.Throws<ArgumentNullException>(() => new BusinessRuleValidationException(null!)).ParamName);
    }

    [Fact]
    public void Kind_maps_to_status_without_type_switches()
    {
        static int Status(AarkamException ex) => ex.Kind switch
        {
            ErrorKind.Validation => 422,
            ErrorKind.NotFound => 404,
            ErrorKind.Conflict or ErrorKind.Concurrency => 409,
            ErrorKind.Forbidden => 403,
            ErrorKind.Unauthorized => 401,
            ErrorKind.InvalidOperation => 400,
            _ => 500,
        };

        Assert.Equal(404, Status(EntityNotFoundException.For<Order>(1)));
        Assert.Equal(409, Status(new CustomDomainException("m")));
        Assert.Equal(500, Status(new StorageException("x", new IOException())));
    }
}
