using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace IsraelLot.SimdJson;

internal enum TapeKind : byte
{
    Object, Array, String, Int64, UInt64, Double, True, False, Null,
    BorrowedInt64, BorrowedUInt64, BorrowedDouble
}

// End points just past the subtree of a container. String data packs the UTF-8
// offset into its low 32 bits and the byte length into its high 32 bits.
// A complemented offset identifies an unescaped slice of borrowed input.
// For a deferred number Data is the source offset and End is its byte length.
internal readonly record struct TapeEntry(TapeKind Kind, int End, long Data);

/// <summary>A validated, read-only UTF-8 JSON document. Parse owns its data and ParseBorrowed borrows its input.</summary>
public class SimdJsonDocument
{
    private protected TapeEntry[]? _tape;
    private protected byte[] _strings;

    internal SimdJsonDocument(TapeEntry[] tape, byte[] strings)
    {
        _tape = tape;
        _strings = strings;
    }

    /// <summary>The document's single root value.</summary>
    public SimdJsonElement Root
    {
        get
        {
            ThrowIfDisposed();
            return new(this, 0);
        }
    }

    /// <summary>Parses a complete UTF-8 JSON value. The caller may reuse the input buffer after the call.</summary>
    /// <param name="utf8">The bytes containing one JSON value.</param>
    /// <param name="maxDepth">Maximum number of nested arrays and objects, counting the root container.</param>
    /// <exception cref="SimdJsonException">The input cannot be parsed.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The maximum depth is less than one.</exception>
    public static SimdJsonDocument Parse(ReadOnlySpan<byte> utf8, int maxDepth = 1024)
    {
        if (TryParse(utf8, out var document, out var error, maxDepth))
            return document;
        throw new SimdJsonException(error);
    }

    /// <summary>Parses a complete UTF-8 JSON value, returning the error code and byte offset on failure.</summary>
    /// <param name="utf8">The bytes containing one JSON value.</param>
    /// <param name="document">The immutable document on success, or null on failure.</param>
    /// <param name="error">The diagnostic on failure, or the default value on success.</param>
    /// <param name="maxDepth">Maximum number of nested arrays and objects, counting the root container.</param>
    /// <exception cref="ArgumentOutOfRangeException">The maximum depth is less than one.</exception>
    public static bool TryParse(ReadOnlySpan<byte> utf8, [NotNullWhen(true)] out SimdJsonDocument? document,
        out SimdJsonError error, int maxDepth = 1024)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);
        return DomParser.TryParse(utf8, maxDepth, out document, out error);
    }

    /// <summary>Parses one complete JSON value and borrows the caller's UTF-8 buffer until disposal.</summary>
    /// <remarks>
    /// Keep the input valid and unchanged. Number syntax and range are checked during parsing.
    /// Ordinary numeric values are converted from the input each time they are read.
    /// Dispose the result after all readers have finished.
    /// </remarks>
    /// <exception cref="SimdJsonException">The input cannot be parsed.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The maximum depth is less than one.</exception>
    public static BorrowedSimdJsonDocument ParseBorrowed(ReadOnlyMemory<byte> utf8, int maxDepth = 1024)
    {
        if (TryParseBorrowed(utf8, out var document, out var error, maxDepth))
            return document;
        throw new SimdJsonException(error);
    }

    /// <summary>Parses one value while borrowing the input, returning the error code and byte offset on failure.</summary>
    /// <remarks>On success, keep the input valid and unchanged until the returned document has been disposed.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The maximum depth is less than one.</exception>
    public static bool TryParseBorrowed(ReadOnlyMemory<byte> utf8, [NotNullWhen(true)] out BorrowedSimdJsonDocument? document,
        out SimdJsonError error, int maxDepth = 1024)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);
        return DomParser.TryParseBorrowed(utf8, maxDepth, out document, out error);
    }

    /// <summary>Writes the document through the supplied writer, preserving property order and duplicates.</summary>
    public void WriteTo(Utf8JsonWriter writer) => Root.WriteTo(writer);

    internal void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_tape is null, this);

    internal ref readonly TapeEntry Entry(int index)
    {
        var tape = _tape;
        ObjectDisposedException.ThrowIf(tape is null, this);
        return ref tape[index];
    }

    internal int Next(int index)
    {
        ref readonly var entry = ref Entry(index);
        return entry.Kind is TapeKind.Object or TapeKind.Array ? entry.End : index + 1;
    }

    internal ReadOnlySpan<byte> StringBytes(int index, bool exposeSpan = false)
    {
        long data = Entry(index).Data;
        int offset = unchecked((int)data);
        int length = (int)(data >> 32);
        if (offset < 0)
            return ((BorrowedSimdJsonDocument)this).Source.Span.Slice(~offset, length);
        if (exposeSpan && length > 0 && this is BorrowedSimdJsonDocument borrowed)
            return borrowed.ExposedStrings().AsSpan(offset, length);
        return _strings.AsSpan(offset, length);
    }
}
