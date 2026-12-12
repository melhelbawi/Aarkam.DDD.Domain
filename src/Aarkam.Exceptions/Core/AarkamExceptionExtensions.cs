namespace Aarkam.Exceptions;

/// <summary>
/// Fluent helpers for <see cref="AarkamException"/>.
/// </summary>
public static class AarkamExceptionExtensions
{
    /// <summary>
    /// Attaches a contextual value to <see cref="AarkamException.Details"/> and returns the same
    /// exception with its concrete type, so calls can be chained before <c>throw</c>.
    /// </summary>
    /// <typeparam name="TException">The concrete exception type.</typeparam>
    /// <param name="exception">The exception to enrich.</param>
    /// <param name="key">The detail name. An existing key is overwritten.</param>
    /// <param name="value">The detail value. Prefer primitives and strings.</param>
    /// <returns><paramref name="exception"/>.</returns>
    /// <example>
    /// <code>throw new DomainConflictException("Voucher already used.").WithDetail("VoucherId", id);</code>
    /// </example>
    public static TException WithDetail<TException>(this TException exception, string key, object? value)
        where TException : AarkamException
    {
        if (exception is null)
        {
            ThrowHelper.ArgumentNull(nameof(exception));
        }

        Guard.AgainstNullOrWhiteSpace(key);
        exception.SetDetail(key, value);
        return exception;
    }
}
