using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Aarkam.Exceptions;

// Throw sites live here, out of line, so the guard methods stay small enough for the JIT to inline
// and the happy path carries no message-building code. [StackTraceHidden] keeps these frames out of stack traces.
internal static class ThrowHelper
{
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void ArgumentNull(string? parameterName) =>
        throw new ArgumentNullException(parameterName);

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void ArgumentEmpty(string? parameterName) =>
        throw new ArgumentException("The value cannot be an empty string.", parameterName);

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void ArgumentWhiteSpace(string? parameterName) =>
        throw new ArgumentException("The value cannot be an empty string or consist only of white-space characters.", parameterName);

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void Negative<T>(T value, string? parameterName) =>
        throw new ArgumentOutOfRangeException(parameterName, value, "The value must not be negative.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void NegativeOrZero<T>(T value, string? parameterName) =>
        throw new ArgumentOutOfRangeException(parameterName, value, "The value must be greater than zero.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void OutOfRange<T>(T value, T min, T max, string? parameterName) =>
        throw new ArgumentOutOfRangeException(parameterName, value, $"The value must be between {min} and {max} (inclusive).");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void GuardViolation(string message, string errorCode, ExceptionSeverity severity) =>
        throw new DomainInvalidOperationException(message, errorCode, severity);

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
#if NET6_0_OR_GREATER
    [StackTraceHidden]
#endif
    public static void BrokenRule(IBusinessRule rule) =>
        throw new BusinessRuleValidationException(rule);
}
