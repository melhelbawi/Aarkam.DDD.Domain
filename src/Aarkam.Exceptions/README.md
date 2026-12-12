# Aarkam.Exceptions

[![NuGet](https://img.shields.io/nuget/v/Aarkam.Exceptions.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Aarkam.Exceptions/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)

Structured exceptions for .NET. Every exception carries:

| Property | What it is | Example |
| --- | --- | --- |
| `ErrorCode` | A stable, machine-readable code | `ERR_ENTITY_NOT_FOUND` |
| `Severity` | How serious it is for operations | `Warning`, `Error`, `Critical` |
| `Kind` | What kind of failure it is, independent of HTTP | `NotFound`, `Conflict`, `Validation` |
| `Details` | Contextual values, also mirrored into `Exception.Data` | `EntityId`, `TenantId` |

It also ships domain exceptions, business rules and guard clauses.

- **No dependencies.** Targets `netstandard2.1`, `net8.0` and `net10.0`.
- **Native AOT and trimming compatible.** No reflection anywhere; verified by a `PublishAot` smoke app with warnings as errors.
- **Allocation-free guards.** Passing guards allocate nothing, including guards with interpolated messages (.NET 6+).

## Install

```bash
dotnet add package Aarkam.Exceptions
```

All types are in one namespace:

```csharp
using Aarkam.Exceptions;
```

## Hierarchy

```text
AarkamException                      AARKAM_ERROR          Kind: Failure
├── DomainException                  DOMAIN_ERROR
│   ├── AggregateConcurrencyException ERR_CONCURRENCY_CONFLICT      Critical  Concurrency
│   ├── BusinessRuleValidationException  (from the rule)            (rule)    Validation
│   ├── DomainConflictException       ERR_DOMAIN_CONFLICT           Error     Conflict
│   ├── DomainEventIsNullException    ERR_DOMAIN_EVENT_NULL         Critical  Failure
│   ├── DomainForbiddenException      ERR_DOMAIN_FORBIDDEN          Warning   Forbidden
│   ├── DomainInvalidOperationException ERR_DOMAIN_INVALID_OPERATION Error    InvalidOperation
│   ├── DomainValidationException     ERR_DOMAIN_VALIDATION         Warning   Validation
│   └── EntityNotFoundException       ERR_ENTITY_NOT_FOUND          Warning   NotFound
├── AarkamApplicationException       APPLICATION_ERROR     (abstract base for your use-case errors)
└── InfrastructureException          INFRASTRUCTURE_ERROR  (abstract base for database, storage, messaging errors)
```

Every code is a constant in `AarkamErrorCodes`. Codes are public API: never change a published value.

## Throwing

```csharp
throw new DomainConflictException("This voucher was already used.")
    .WithDetail("VoucherId", voucherId)
    .WithDetail("TenantId", tenantId);

throw EntityNotFoundException.For<Order>(orderId);          // "Order '42' was not found."
throw AggregateConcurrencyException.For<Order>(orderId);    // Kind = Concurrency

throw new DomainValidationException(
[
    new DomainValidationError("Email", "Email is required.", "ERR_EMAIL_REQUIRED"),
    new DomainValidationError("Age", "Must be at least 18."),
]);
```

`WithDetail` returns the concrete exception type, so it chains before `throw`. Keep detail values to strings, numbers, booleans, GUIDs and dates: they serialize everywhere, including Native AOT apps with source-generated JSON. Never attach secrets or personal data.

Every exception has the standard constructors `()`, `(string message)`, `(string message, Exception inner)`, plus `(message, errorCode, severity, inner)`. A null or blank `errorCode` falls back to the type's default.

## Custom exceptions

Derive from the layer base, pick a code and a kind:

```csharp
public static class OrderErrorCodes
{
    public const string OrderLocked = "ERR_ORDER_LOCKED";
}

public sealed class OrderLockedException : DomainException
{
    public OrderLockedException(Guid orderId)
        : base($"Order '{orderId}' is locked.", OrderErrorCodes.OrderLocked)
    {
        this.WithDetail("OrderId", orderId);
    }

    public override ErrorKind Kind => ErrorKind.Conflict;
}

public sealed class StorageException : InfrastructureException
{
    public StorageException(string message, Exception inner)
        : base(message, "ERR_STORAGE_FAILURE", ExceptionSeverity.Critical, inner)
    {
    }
}
```

## Business rules

```csharp
public sealed class OrderMustBePendingRule(Order order) : IBusinessRule
{
    public bool IsBroken() => order.Status != OrderStatus.Pending;
    public string Message => "Only pending orders can be changed.";
    public string ErrorCode => "ERR_ORDER_NOT_PENDING";
    // Severity is optional and defaults to Error.
}

Guard.CheckRule(new OrderMustBePendingRule(order));   // throws BusinessRuleValidationException
```

`ErrorCode` is required on purpose: a code derived from the class name would change whenever the class is renamed.

## Guards

```csharp
_name    = Guard.AgainstNullOrWhiteSpace(name);    // ArgumentNullException / ArgumentException, ParamName = "name"
_items   = Guard.AgainstNull(items);               // returns the value, parameter name captured automatically
_amount  = Guard.AgainstNegative(amount);          // int, long, decimal, double
_qty     = Guard.AgainstNegativeOrZero(qty);
_percent = Guard.AgainstOutOfRange(percent, 0, 100); // any IComparable<T>

Guard.Against(order.IsShipped, $"Order {order.Id} has already shipped."); // DomainInvalidOperationException
Guard.Against(order.IsLocked, static () => new DomainConflictException("Order is locked.")); // any exception
Guard.Against(order.IsLocked, order.Id, static id => new OrderLockedException(id));          // with state, no closure
```

Argument guards throw the standard `ArgumentException` family because a bad argument is a caller bug. State guards throw domain exceptions because a broken invariant is a business outcome.

On .NET 6+, an interpolated message passed to `Guard.Against` is only formatted when the guard fails. Use `static` lambdas with the factory overloads so a passing guard allocates nothing.

## ASP.NET Core

Map `Kind` once and every current and future exception is handled, with no list of concrete types:

```csharp
public sealed class AarkamExceptionHandler(ILogger<AarkamExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not AarkamException ex)
        {
            return false; // let the default handler produce a 500
        }

        logger.Log(ex.Severity switch
        {
            ExceptionSeverity.Warning => LogLevel.Warning,
            ExceptionSeverity.Critical => LogLevel.Critical,
            _ => LogLevel.Error,
        }, ex, "Request failed with {ErrorCode}", ex.ErrorCode);

        var status = ex.Kind switch
        {
            ErrorKind.Validation => StatusCodes.Status422UnprocessableEntity,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Conflict or ErrorKind.Concurrency => StatusCodes.Status409Conflict,
            ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
            ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorKind.InvalidOperation => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError,
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = ex.ErrorCode,
            // Never expose infrastructure messages to clients.
            Detail = status >= 500 ? "An unexpected error occurred." : ex.Message,
            Extensions = { ["errorCode"] = ex.ErrorCode, ["details"] = ex.Details },
        }, ct);

        return true;
    }
}

builder.Services.AddExceptionHandler<AarkamExceptionHandler>();
builder.Services.AddProblemDetails();
app.UseExceptionHandler();
```

In a Native AOT app, add the detail value types you use (for example `string`, `int`, `Guid`) to your `JsonSerializerContext`.

## Observability

`Details` are mirrored into `Exception.Data`, so Serilog exception enrichers, Sentry, Application Insights and OpenTelemetry exporters that read `Data` pick them up without extra code. Log `ErrorCode` as a structured property to group and alert on failures.

## Authors

- Eng. Mohamed ElHelbawi ([GitHub](https://github.com/melhelbawi))
- Aarkam Team ([aarkam.io](https://aarkam.io/))

## License

MIT. See [LICENSE](LICENSE).
