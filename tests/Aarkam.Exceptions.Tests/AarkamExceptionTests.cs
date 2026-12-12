namespace Aarkam.Exceptions.Tests;

public class AarkamExceptionTests
{
    [Fact]
    public void Root_defaults_to_general_code_error_severity_and_failure_kind()
    {
        var ex = new PlainAarkamException("boom");

        Assert.Equal("boom", ex.Message);
        Assert.Equal(AarkamErrorCodes.General, ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Error, ex.Severity);
        Assert.Equal(ErrorKind.Failure, ex.Kind);
        Assert.Empty(ex.Details);
        Assert.Null(ex.InnerException);
    }

    [Fact]
    public void Parameterless_constructor_uses_general_code()
    {
        var ex = new PlainAarkamException();
        Assert.Equal(AarkamErrorCodes.General, ex.ErrorCode);
        Assert.False(string.IsNullOrEmpty(ex.Message));
    }

    [Fact]
    public void Inner_exception_is_kept()
    {
        var inner = new TimeoutException();
        var ex = new PlainAarkamException("boom", inner);
        Assert.Same(inner, ex.InnerException);
        Assert.Equal(AarkamErrorCodes.General, ex.ErrorCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_code_falls_back_to_general(string? code)
    {
        Assert.Equal(AarkamErrorCodes.General, new PlainAarkamException("m", code).ErrorCode);
    }

    [Fact]
    public void Full_constructor_sets_everything()
    {
        var inner = new InvalidOperationException();
        var ex = new PlainAarkamException("m", "ERR_X", ExceptionSeverity.Critical, inner);

        Assert.Equal("ERR_X", ex.ErrorCode);
        Assert.Equal(ExceptionSeverity.Critical, ex.Severity);
        Assert.Same(inner, ex.InnerException);
    }

    [Fact]
    public void Domain_base_defaults_to_domain_code_and_blank_code_falls_back_to_it()
    {
        Assert.Equal(AarkamErrorCodes.Domain, new CustomDomainException("m").ErrorCode);
        Assert.Equal(AarkamErrorCodes.Domain, new CustomDomainException("m", " ").ErrorCode);
        Assert.Equal(ErrorKind.Conflict, new CustomDomainException("m").Kind);
    }

    [Fact]
    public void Layer_bases_use_their_own_default_codes()
    {
        var storage = new StorageException("disk", new IOException());
        var rejected = new RequestRejectedException("no");

        Assert.Equal("ERR_STORAGE", storage.ErrorCode);
        Assert.Equal(ExceptionSeverity.Critical, storage.Severity);
        Assert.IsType<IOException>(storage.InnerException);
        Assert.Equal(AarkamErrorCodes.Application, rejected.ErrorCode);
    }

    [Fact]
    public void WithDetail_keeps_concrete_type_and_chains()
    {
        DomainConflictException ex = new DomainConflictException("taken")
            .WithDetail("UserId", "u-1")
            .WithDetail("Attempt", 3);

        Assert.Equal(2, ex.Details.Count);
        Assert.Equal("u-1", ex.Details["UserId"]);
        Assert.Equal(3, ex.Details["Attempt"]);
    }

    [Fact]
    public void WithDetail_overwrites_existing_key_and_allows_null_value()
    {
        var ex = new DomainConflictException("x").WithDetail("k", 1).WithDetail("k", null);
        Assert.Single(ex.Details);
        Assert.Null(ex.Details["k"]);
    }

    [Fact]
    public void WithDetail_mirrors_into_exception_data()
    {
        var value = new NotSerializable(7);
        var ex = new DomainConflictException("x").WithDetail("TenantId", "t-1").WithDetail("Obj", value);

        Assert.Equal("t-1", ex.Data["TenantId"]);
        Assert.Same(value, ex.Data["Obj"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void WithDetail_rejects_blank_key(string? key)
    {
        var ex = new DomainConflictException("x");
        Assert.ThrowsAny<ArgumentException>(() => ex.WithDetail(key!, 1));
    }

    [Fact]
    public void WithDetail_rejects_null_exception()
    {
        DomainConflictException? ex = null;
        var thrown = Assert.Throws<ArgumentNullException>(() => ex!.WithDetail("k", 1));
        Assert.Equal("exception", thrown.ParamName);
    }

    [Fact]
    public void Details_is_exposed_as_read_only_dictionary()
    {
        var details = new DomainConflictException("x").WithDetail("k", 1).Details;
        Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(details);
    }

    [Fact]
    public void Enum_values_are_stable()
    {
        Assert.Equal(0, (int)ExceptionSeverity.Warning);
        Assert.Equal(1, (int)ExceptionSeverity.Error);
        Assert.Equal(2, (int)ExceptionSeverity.Critical);
        Assert.Equal(0, (int)ErrorKind.Failure);
        Assert.Equal(7, (int)ErrorKind.Concurrency);
    }
}
