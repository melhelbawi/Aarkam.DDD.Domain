namespace Aarkam.Exceptions.Tests;

internal sealed class PlainAarkamException : AarkamException
{
    public PlainAarkamException() { }
    public PlainAarkamException(string message) : base(message) { }
    public PlainAarkamException(string message, Exception? inner) : base(message, inner) { }
    public PlainAarkamException(string message, string? code, ExceptionSeverity severity = ExceptionSeverity.Error, Exception? inner = null)
        : base(message, code, severity, inner) { }
}

internal sealed class CustomDomainException : DomainException
{
    public CustomDomainException(string message) : base(message) { }
    public CustomDomainException(string message, string? code, ExceptionSeverity severity = ExceptionSeverity.Error) : base(message, code, severity) { }
    public override ErrorKind Kind => ErrorKind.Conflict;
}

internal sealed class StorageException : InfrastructureException
{
    public StorageException(string message, Exception inner) : base(message, "ERR_STORAGE", ExceptionSeverity.Critical, inner) { }
}

internal sealed class RequestRejectedException : AarkamApplicationException
{
    public RequestRejectedException(string message) : base(message) { }
}

internal sealed class Rule(bool broken, string code = "ERR_RULE", string message = "Rule broken.") : IBusinessRule
{
    public string Message => message;
    public string ErrorCode => code;
    public bool IsBroken() => broken;
}

internal sealed class CriticalRule : IBusinessRule
{
    public string Message => "Critical rule broken.";
    public string ErrorCode => "ERR_CRITICAL";
    public ExceptionSeverity Severity => ExceptionSeverity.Critical;
    public bool IsBroken() => true;
}

internal sealed class Order;

internal sealed class NotSerializable(int value)
{
    public int Value { get; } = value;
}
