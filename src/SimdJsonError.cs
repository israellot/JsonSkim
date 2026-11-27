namespace IsraelLot.SimdJson;

/// <summary>Describes why a UTF-8 JSON document could not be parsed.</summary>
public enum SimdJsonErrorCode
{
    /// <summary>Parsing succeeded.</summary>
    None,
    /// <summary>The input does not contain exactly one complete JSON value.</summary>
    InvalidSyntax,
    /// <summary>A byte sequence is invalid UTF-8.</summary>
    InvalidUtf8,
    /// <summary>A string contains an invalid character or escape.</summary>
    InvalidString,
    /// <summary>The number exceeds the supported integer or floating-point range.</summary>
    NumberOutOfRange,
    /// <summary>A container exceeds the configured maximum nesting depth.</summary>
    DepthExceeded
}

/// <summary>An error and its zero-based byte offset in the input span. At end of input the offset equals the input length.</summary>
public readonly record struct SimdJsonError(SimdJsonErrorCode Code, int ByteOffset);

/// <summary>An exception thrown by <see cref="SimdJsonDocument.Parse"/> when the input cannot be parsed.</summary>
public sealed class SimdJsonException : FormatException
{
    internal SimdJsonException(SimdJsonError error)
        : base($"JSON parsing failed at byte {error.ByteOffset} ({error.Code}).") => Error = error;

    /// <summary>The same diagnostic returned by <see cref="SimdJsonDocument.TryParse"/>.</summary>
    public SimdJsonError Error { get; }
}
