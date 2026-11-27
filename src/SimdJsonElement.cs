using System.Buffers;
using System.Buffers.Text;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

namespace IsraelLot.SimdJson;

/// <summary>The numeric type determined during parsing.</summary>
public enum SimdJsonNumberKind
{
    /// <summary>An integer representable as a signed 64-bit value.</summary>
    Int64,
    /// <summary>A nonnegative integer greater than <see cref="long.MaxValue"/>.</summary>
    UInt64,
    /// <summary>A binary64 value from a number with a fraction or exponent.</summary>
    Double
}

/// <summary>A read-only JSON value. Elements of a borrowed document are valid until its disposal.</summary>
public readonly struct SimdJsonElement
{
    private readonly SimdJsonDocument? _document;
    private readonly int _index;

    internal SimdJsonElement(SimdJsonDocument document, int index)
    {
        _document = document;
        _index = index;
    }

    private SimdJsonDocument Document =>
        _document ?? throw new InvalidOperationException("This JSON element is undefined.");

    /// <summary>The kind of JSON value, or <see cref="JsonValueKind.Undefined"/> for a default element.</summary>
    public JsonValueKind ValueKind => _document is null ? JsonValueKind.Undefined : _document.Entry(_index).Kind switch
    {
        TapeKind.Object => JsonValueKind.Object,
        TapeKind.Array => JsonValueKind.Array,
        TapeKind.String => JsonValueKind.String,
        TapeKind.Int64 or TapeKind.UInt64 or TapeKind.Double or
            TapeKind.BorrowedInt64 or TapeKind.BorrowedUInt64 or TapeKind.BorrowedDouble => JsonValueKind.Number,
        TapeKind.True => JsonValueKind.True,
        TapeKind.False => JsonValueKind.False,
        TapeKind.Null => JsonValueKind.Null,
        _ => throw new InvalidOperationException()
    };

    /// <summary>The numeric type of this element. Reading it does not convert a borrowed number.</summary>
    public SimdJsonNumberKind NumberKind => Document.Entry(_index).Kind switch
    {
        TapeKind.Int64 or TapeKind.BorrowedInt64 => SimdJsonNumberKind.Int64,
        TapeKind.UInt64 or TapeKind.BorrowedUInt64 => SimdJsonNumberKind.UInt64,
        TapeKind.Double or TapeKind.BorrowedDouble => SimdJsonNumberKind.Double,
        _ => throw UnexpectedKind("a number")
    };

    /// <summary>Gets a JSON integer representable as a signed 64-bit value.</summary>
    public long GetInt64()
    {
        var document = Document;
        ref readonly var entry = ref document.Entry(_index);
        return entry.Kind switch
        {
            TapeKind.Int64 => entry.Data,
            TapeKind.UInt64 => checked((long)unchecked((ulong)entry.Data)),
            TapeKind.BorrowedInt64 => ReadInt64(document, entry),
            TapeKind.BorrowedUInt64 => throw new OverflowException(),
            _ => throw UnexpectedKind("an integer")
        };
    }

    /// <summary>Gets a JSON integer representable as an unsigned 64-bit value.</summary>
    public ulong GetUInt64()
    {
        var document = Document;
        ref readonly var entry = ref document.Entry(_index);
        return entry.Kind switch
        {
            TapeKind.Int64 => checked((ulong)entry.Data),
            TapeKind.UInt64 => unchecked((ulong)entry.Data),
            TapeKind.BorrowedInt64 => checked((ulong)ReadInt64(document, entry)),
            TapeKind.BorrowedUInt64 => ReadUInt64(document, entry),
            _ => throw UnexpectedKind("an integer")
        };
    }

    /// <summary>Gets any JSON number as a double. Large integers may round to the nearest representable double.</summary>
    public double GetDouble()
    {
        var document = Document;
        ref readonly var entry = ref document.Entry(_index);
        return entry.Kind switch
        {
            TapeKind.Int64 => entry.Data,
            TapeKind.UInt64 => unchecked((ulong)entry.Data),
            TapeKind.Double => BitConverter.Int64BitsToDouble(entry.Data),
            TapeKind.BorrowedInt64 => ReadInt64(document, entry),
            TapeKind.BorrowedUInt64 => ReadUInt64(document, entry),
            TapeKind.BorrowedDouble => ReadDouble(document, entry),
            _ => throw UnexpectedKind("a number")
        };
    }

    private static long ReadInt64(SimdJsonDocument document, TapeEntry entry)
    {
        var bytes = ((BorrowedSimdJsonDocument)document).NumberBytes(entry);
        if (Utf8Parser.TryParse(bytes, out long value, out int consumed) && consumed == bytes.Length)
            return value;
        throw InvalidBorrowedNumber();
    }

    private static ulong ReadUInt64(SimdJsonDocument document, TapeEntry entry)
    {
        var bytes = ((BorrowedSimdJsonDocument)document).NumberBytes(entry);
        if (Utf8Parser.TryParse(bytes, out ulong value, out int consumed) && consumed == bytes.Length)
            return value;
        throw InvalidBorrowedNumber();
    }

    private static double ReadDouble(SimdJsonDocument document, TapeEntry entry)
    {
        var bytes = ((BorrowedSimdJsonDocument)document).NumberBytes(entry);
        if (Utf8Parser.TryParse(bytes, out double value, out int consumed) && consumed == bytes.Length && double.IsFinite(value))
            return value;
        throw InvalidBorrowedNumber();
    }

    private static FormatException InvalidBorrowedNumber() => new("The borrowed input no longer contains its validated number.");

    /// <summary>Gets the value of a JSON boolean.</summary>
    public bool GetBoolean() => Document.Entry(_index).Kind switch
    {
        TapeKind.True => true,
        TapeKind.False => false,
        _ => throw UnexpectedKind("a boolean")
    };

    /// <summary>Decodes a JSON string into a .NET string.</summary>
    public string GetString()
    {
        RequireKind(TapeKind.String, "a string");
        return Encoding.UTF8.GetString(Document.StringBytes(_index));
    }

    /// <summary>Gets a view of the unescaped UTF-8 bytes of a JSON string.</summary>
    /// <remarks>A borrowed document snapshots decoded text on the first UTF-8 view of an escaped string or name.</remarks>
    public ReadOnlySpan<byte> GetUtf8String()
    {
        RequireKind(TapeKind.String, "a string");
        return Document.StringBytes(_index, exposeSpan: true);
    }

    /// <summary>Iterates the immediate children of an array in source order.</summary>
    public SimdJsonArrayEnumerator EnumerateArray()
    {
        RequireKind(TapeKind.Array, "an array");
        return new SimdJsonArrayEnumerator(Document, _index);
    }

    /// <summary>Iterates an object's properties in source order, including duplicate names.</summary>
    public SimdJsonObjectEnumerator EnumerateObject()
    {
        RequireKind(TapeKind.Object, "an object");
        return new SimdJsonObjectEnumerator(Document, _index);
    }

    /// <summary>Gets the first property with an ordinally matching name.</summary>
    public SimdJsonElement GetProperty(string name) =>
        TryGetProperty(name, out var value) ? value : throw new KeyNotFoundException("The object has no matching property.");

    /// <summary>Gets the first property whose decoded name matches the UTF-8 key.</summary>
    public SimdJsonElement GetProperty(ReadOnlySpan<byte> utf8Name) =>
        TryGetProperty(utf8Name, out var value) ? value : throw new KeyNotFoundException("The object has no matching property.");

    /// <summary>Looks up the first property with an ordinally matching name.</summary>
    public bool TryGetProperty(string name, out SimdJsonElement value)
    {
        ArgumentNullException.ThrowIfNull(name);
        RequireKind(TapeKind.Object, "an object");
        int byteCount = Encoding.UTF8.GetByteCount(name);
        Span<byte> utf8 = byteCount <= 256 ? stackalloc byte[byteCount] : new byte[byteCount];
        if (Utf8.FromUtf16(name, utf8, out _, out int written, replaceInvalidSequences: false) == OperationStatus.Done)
            return FindProperty(utf8[..written], out value);
        value = default;
        return false;
    }

    /// <summary>Looks up the first property whose decoded name matches the UTF-8 key.</summary>
    public bool TryGetProperty(ReadOnlySpan<byte> utf8Name, out SimdJsonElement value)
    {
        RequireKind(TapeKind.Object, "an object");
        return FindProperty(utf8Name, out value);
    }

    private bool FindProperty(ReadOnlySpan<byte> name, out SimdJsonElement value)
    {
        var document = Document;
        int end = document.Entry(_index).End;
        for (int key = _index + 1; key < end; key = document.Next(key + 1))
        {
            if (document.StringBytes(key).SequenceEqual(name))
            {
                value = new SimdJsonElement(document, key + 1);
                return true;
            }
        }
        value = default;
        return false;
    }

    /// <summary>Writes this subtree through the supplied writer, preserving property order and duplicates.</summary>
    public void WriteTo(Utf8JsonWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        var document = Document;
        Span<TapeEntry> parents = stackalloc TapeEntry[16];
        int depth = 0;
        int index = _index;
        int end = document.Next(index);
        while (index < end || depth > 0)
        {
            if (depth > 0)
            {
                var parent = parents[depth - 1];
                if (index == parent.End)
                {
                    if (parent.Kind == TapeKind.Object)
                        writer.WriteEndObject();
                    else
                        writer.WriteEndArray();
                    depth--;
                    continue;
                }
                if (parent.Kind == TapeKind.Object)
                    writer.WritePropertyName(document.StringBytes(index++, exposeSpan: true));
            }
            // The writer's buffer or encoder can run caller code. Keep a value copy
            // across those calls and only pass text backed by stable storage.
            var entry = document.Entry(index);
            switch (entry.Kind)
            {
                case TapeKind.Object:
                case TapeKind.Array:
                    if (entry.Kind == TapeKind.Object)
                        writer.WriteStartObject();
                    else
                        writer.WriteStartArray();
                    if (depth == parents.Length)
                    {
                        var larger = new TapeEntry[checked(depth * 2)];
                        parents.CopyTo(larger);
                        parents = larger;
                    }
                    parents[depth++] = entry;
                    break;
                case TapeKind.String: writer.WriteStringValue(document.StringBytes(index, exposeSpan: true)); break;
                case TapeKind.Int64: writer.WriteNumberValue(entry.Data); break;
                case TapeKind.UInt64: writer.WriteNumberValue(unchecked((ulong)entry.Data)); break;
                case TapeKind.Double: WriteDouble(writer, BitConverter.Int64BitsToDouble(entry.Data)); break;
                case TapeKind.BorrowedInt64: writer.WriteNumberValue(ReadInt64(document, entry)); break;
                case TapeKind.BorrowedUInt64: writer.WriteNumberValue(ReadUInt64(document, entry)); break;
                case TapeKind.BorrowedDouble: WriteDouble(writer, ReadDouble(document, entry)); break;
                case TapeKind.True: writer.WriteBooleanValue(true); break;
                case TapeKind.False: writer.WriteBooleanValue(false); break;
                case TapeKind.Null: writer.WriteNullValue(); break;
                default: throw new InvalidOperationException();
            }
            index++;
        }
    }

    private static void WriteDouble(Utf8JsonWriter writer, double value)
    {
        // Binary64 round-trip formatting uses at most 24 bytes for finite
        // numbers. Keep a decimal point on integral doubles, including -0.0,
        // so a subsequent parse preserves their bits and numeric kind.
        Span<byte> formatted = stackalloc byte[32];
        if (!value.TryFormat(formatted, out int written, "R", CultureInfo.InvariantCulture))
            throw new InvalidOperationException("Could not format a JSON number.");
        if (formatted[..written].IndexOfAny((byte)'.', (byte)'E', (byte)'e') < 0)
        {
            formatted[written++] = (byte)'.';
            formatted[written++] = (byte)'0';
        }
        writer.WriteRawValue(formatted[..written], skipInputValidation: true);
    }

    private void RequireKind(TapeKind kind, string expected)
    {
        if (Document.Entry(_index).Kind != kind)
            throw UnexpectedKind(expected);
    }

    private InvalidOperationException UnexpectedKind(string expected) =>
        new($"The JSON value is {ValueKind}. This operation requires {expected}.");
}
