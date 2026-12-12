using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Aarkam.Exceptions;

/// <summary>
/// Guard clauses that fail fast at the start of a method. Every guard is reflection-free and Native AOT safe,
/// and the passing path allocates nothing.
/// </summary>
/// <remarks>
/// <para>Argument guards (<c>AgainstNull</c>, <c>AgainstNegative</c>, ...) throw the standard
/// <see cref="ArgumentException"/> family, because a bad argument is a caller bug. They return the checked
/// value, so they can be used inline: <c>_name = Guard.AgainstNullOrWhiteSpace(name);</c></para>
/// <para>The parameter name is captured automatically with <see cref="CallerArgumentExpressionAttribute"/>;
/// pass it only to override.</para>
/// <para>State guards (<see cref="Against(bool, string, string, ExceptionSeverity)"/>, <see cref="CheckRule(IBusinessRule)"/>)
/// throw domain exceptions, because a broken invariant is a business outcome.</para>
/// </remarks>
public static class Guard
{
    /// <summary>Throws <see cref="DomainInvalidOperationException"/> when <paramref name="assertion"/> is true.</summary>
    /// <param name="assertion">The failure condition.</param>
    /// <param name="message">The exception message. Pass a constant, or use an interpolated string on .NET 6+ so it is built only on failure.</param>
    /// <param name="errorCode">The error code. Defaults to <see cref="AarkamErrorCodes.GuardViolation"/>.</param>
    /// <param name="severity">The severity. Defaults to <see cref="ExceptionSeverity.Error"/>.</param>
    /// <exception cref="DomainInvalidOperationException"><paramref name="assertion"/> is true.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Against(
        bool assertion,
        string message,
        string errorCode = AarkamErrorCodes.GuardViolation,
        ExceptionSeverity severity = ExceptionSeverity.Error)
    {
        if (assertion)
        {
            ThrowHelper.GuardViolation(message, errorCode, severity);
        }
    }

#if NET6_0_OR_GREATER
    /// <summary>
    /// Throws <see cref="DomainInvalidOperationException"/> when <paramref name="assertion"/> is true.
    /// The interpolated message is formatted only when the guard fails, so the passing path allocates nothing.
    /// </summary>
    /// <param name="assertion">The failure condition.</param>
    /// <param name="message">An interpolated message, for example <c>$"Order {id} is locked."</c>.</param>
    /// <param name="errorCode">The error code. Defaults to <see cref="AarkamErrorCodes.GuardViolation"/>.</param>
    /// <param name="severity">The severity. Defaults to <see cref="ExceptionSeverity.Error"/>.</param>
    /// <exception cref="DomainInvalidOperationException"><paramref name="assertion"/> is true.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Against(
        bool assertion,
        [InterpolatedStringHandlerArgument(nameof(assertion))] ref GuardInterpolatedStringHandler message,
        string errorCode = AarkamErrorCodes.GuardViolation,
        ExceptionSeverity severity = ExceptionSeverity.Error)
    {
        if (assertion)
        {
            ThrowHelper.GuardViolation(message.ToStringAndClear(), errorCode, severity);
        }
    }
#endif

    /// <summary>Throws the exception made by <paramref name="createException"/> when <paramref name="assertion"/> is true.</summary>
    /// <typeparam name="TException">The exception type to throw.</typeparam>
    /// <param name="assertion">The failure condition.</param>
    /// <param name="createException">Creates the exception. Use a <c>static</c> lambda so nothing is allocated when the guard passes.</param>
    /// <example><code>Guard.Against(order.IsLocked, static () => new OrderLockedException());</code></example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Against<TException>(bool assertion, Func<TException> createException)
        where TException : Exception
    {
        if (assertion)
        {
            throw Create(createException);
        }
    }

    /// <summary>
    /// Throws the exception made by <paramref name="createException"/> from <paramref name="state"/> when <paramref name="assertion"/> is true.
    /// Use this overload instead of a capturing lambda, so nothing is allocated when the guard passes.
    /// </summary>
    /// <typeparam name="TState">The type of the value passed to the factory.</typeparam>
    /// <typeparam name="TException">The exception type to throw.</typeparam>
    /// <param name="assertion">The failure condition.</param>
    /// <param name="state">The value passed to <paramref name="createException"/>.</param>
    /// <param name="createException">Creates the exception from <paramref name="state"/>. Use a <c>static</c> lambda.</param>
    /// <example><code>Guard.Against(order.IsLocked, order.Id, static id => EntityNotFoundException.For&lt;Order&gt;(id));</code></example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Against<TState, TException>(bool assertion, TState state, Func<TState, TException> createException)
        where TException : Exception
    {
        if (assertion)
        {
            throw Create(createException, state);
        }
    }

    /// <summary>Throws <see cref="BusinessRuleValidationException"/> when <paramref name="rule"/> is broken.</summary>
    /// <param name="rule">The rule to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="rule"/> is null.</exception>
    /// <exception cref="BusinessRuleValidationException">The rule is broken.</exception>
    public static void CheckRule(IBusinessRule rule)
    {
        if (rule is null)
        {
            ThrowHelper.ArgumentNull(nameof(rule));
        }

        if (rule.IsBroken())
        {
            ThrowHelper.BrokenRule(rule);
        }
    }

    /// <summary>Throws <see cref="ArgumentNullException"/> when <paramref name="value"/> is null.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>, known to be non-null.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T AgainstNull<T>(
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            ThrowHelper.ArgumentNull(parameterName);
        }

        return value;
    }

    /// <summary>Throws when <paramref name="value"/> is null or empty.</summary>
    /// <param name="value">The string to check.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string AgainstNullOrEmpty(
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            ThrowHelper.ArgumentNull(parameterName);
        }

        if (value.Length == 0)
        {
            ThrowHelper.ArgumentEmpty(parameterName);
        }

        return value;
    }

    /// <summary>Throws when <paramref name="value"/> is null, empty or only white space.</summary>
    /// <param name="value">The string to check.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only white space.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string AgainstNullOrWhiteSpace(
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            ThrowHelper.ArgumentNull(parameterName);
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            ThrowHelper.ArgumentWhiteSpace(parameterName);
        }

        return value;
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when <paramref name="value"/> is negative.</summary>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int AgainstNegative(int value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value < 0)
        {
            ThrowHelper.Negative(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegative(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long AgainstNegative(long value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value < 0)
        {
            ThrowHelper.Negative(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegative(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static decimal AgainstNegative(decimal value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value < 0m)
        {
            ThrowHelper.Negative(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegative(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double AgainstNegative(double value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value < 0d)
        {
            ThrowHelper.Negative(value, parameterName);
        }

        return value;
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when <paramref name="value"/> is zero or negative.</summary>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int AgainstNegativeOrZero(int value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= 0)
        {
            ThrowHelper.NegativeOrZero(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegativeOrZero(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long AgainstNegativeOrZero(long value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= 0)
        {
            ThrowHelper.NegativeOrZero(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegativeOrZero(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static decimal AgainstNegativeOrZero(decimal value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= 0m)
        {
            ThrowHelper.NegativeOrZero(value, parameterName);
        }

        return value;
    }

    /// <inheritdoc cref="AgainstNegativeOrZero(int, string?)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double AgainstNegativeOrZero(double value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= 0d)
        {
            ThrowHelper.NegativeOrZero(value, parameterName);
        }

        return value;
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when <paramref name="value"/> is outside [<paramref name="min"/>, <paramref name="max"/>].</summary>
    /// <typeparam name="T">A comparable type such as <see cref="int"/>, <see cref="decimal"/> or <see cref="DateTime"/>.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="min">The inclusive lower bound.</param>
    /// <param name="max">The inclusive upper bound.</param>
    /// <param name="parameterName">The parameter name. Captured automatically.</param>
    /// <returns><paramref name="value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T AgainstOutOfRange<T>(T value, T min, T max, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : IComparable<T>
    {
        if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
        {
            ThrowHelper.OutOfRange(value, min, max, parameterName);
        }

        return value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static TException Create<TException>(Func<TException> createException)
        where TException : Exception =>
        AgainstNull(createException)();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static TException Create<TState, TException>(Func<TState, TException> createException, TState state)
        where TException : Exception =>
        AgainstNull(createException)(state);
}
