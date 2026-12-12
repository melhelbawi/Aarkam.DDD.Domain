namespace Aarkam.Exceptions;

/// <summary>
/// What kind of failure an exception represents, independent of any transport.
/// </summary>
/// <remarks>
/// Map a kind to a transport code once, in one place (for example an ASP.NET Core exception handler),
/// instead of switching on concrete exception types. Custom exceptions pick a kind by overriding
/// <see cref="AarkamException.Kind"/>. Values are explicit and stable.
/// </remarks>
public enum ErrorKind
{
    /// <summary>An unexpected failure. Typically HTTP 500.</summary>
    Failure = 0,

    /// <summary>Input or state failed validation. Typically HTTP 400 or 422.</summary>
    Validation = 1,

    /// <summary>The requested resource does not exist. Typically HTTP 404.</summary>
    NotFound = 2,

    /// <summary>The request conflicts with the current state. Typically HTTP 409.</summary>
    Conflict = 3,

    /// <summary>The caller is known but not allowed to do this. Typically HTTP 403.</summary>
    Forbidden = 4,

    /// <summary>The caller is not authenticated. Typically HTTP 401.</summary>
    Unauthorized = 5,

    /// <summary>The operation is not valid in the current state. Typically HTTP 400.</summary>
    InvalidOperation = 6,

    /// <summary>Another writer changed the resource first (optimistic concurrency). Typically HTTP 409 or 412.</summary>
    Concurrency = 7,
}
