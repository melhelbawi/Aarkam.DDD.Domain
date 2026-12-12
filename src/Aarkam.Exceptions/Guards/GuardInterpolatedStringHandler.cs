#if NET6_0_OR_GREATER
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Aarkam.Exceptions;

/// <summary>
/// Builds a <see cref="Guard"/> message only when the guard fails. The compiler uses it for you; do not create it directly.
/// </summary>
[InterpolatedStringHandler]
[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct GuardInterpolatedStringHandler
{
    private DefaultInterpolatedStringHandler _builder;

    /// <summary>Called by the compiler. Formatting is skipped when <paramref name="assertion"/> is false.</summary>
    /// <param name="literalLength">The number of literal characters.</param>
    /// <param name="formattedCount">The number of interpolation holes.</param>
    /// <param name="assertion">The guard condition.</param>
    /// <param name="shouldAppend">Set to <paramref name="assertion"/>.</param>
    public GuardInterpolatedStringHandler(int literalLength, int formattedCount, bool assertion, out bool shouldAppend)
    {
        _builder = assertion ? new DefaultInterpolatedStringHandler(literalLength, formattedCount) : default;
        shouldAppend = assertion;
    }

    /// <summary>Called by the compiler.</summary>
    /// <param name="value">The literal text.</param>
    public void AppendLiteral(string value) => _builder.AppendLiteral(value);

    /// <summary>Called by the compiler.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    public void AppendFormatted<T>(T value) => _builder.AppendFormatted(value);

    /// <summary>Called by the compiler.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="format">The format string.</param>
    public void AppendFormatted<T>(T value, string? format) => _builder.AppendFormatted(value, format);

    /// <summary>Called by the compiler.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The alignment.</param>
    public void AppendFormatted<T>(T value, int alignment) => _builder.AppendFormatted(value, alignment);

    /// <summary>Called by the compiler.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="alignment">The alignment.</param>
    /// <param name="format">The format string.</param>
    public void AppendFormatted<T>(T value, int alignment, string? format) => _builder.AppendFormatted(value, alignment, format);

    /// <summary>Called by the compiler.</summary>
    /// <param name="value">The characters.</param>
    public void AppendFormatted(ReadOnlySpan<char> value) => _builder.AppendFormatted(value);

    /// <summary>Called by the compiler.</summary>
    /// <param name="value">The string.</param>
    public void AppendFormatted(string? value) => _builder.AppendFormatted(value);

    internal string ToStringAndClear() => _builder.ToStringAndClear();
}
#endif
